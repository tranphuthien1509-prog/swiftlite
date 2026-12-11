
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Domain.Entities;
using SwiftLite.TripService.Domain.Enums;

namespace SwiftLite.TripService.Application.Services;

public class TripApplicationService
{
    private readonly ITripRepository _tripRepository;
    private readonly IMatchingService _matchingService;
    private readonly ITripPricingService _pricingService;
    private readonly IOutboxService _outboxService;

    public TripApplicationService(
        ITripRepository tripRepository,
        IMatchingService matchingService,
        ITripPricingService pricingService,
        IOutboxService outboxService)
    {
        _tripRepository = tripRepository;
        _matchingService = matchingService;
        _pricingService = pricingService;
        _outboxService = outboxService;
    }

    // Create a new trip and calculate its estimated fare
    public async Task<Trip> CreateTripAsync(CreateTripRequest request)
    {
        var trip = new Trip(
            request.PickupAddress,
            request.DestinationAddress,
            request.PickupLatitude,
            request.PickupLongitude,
            request.DestinationLatitude,
            request.DestinationLongitude
        );

        var distanceKm = CalculateDistanceKm(
            request.PickupLatitude,
            request.PickupLongitude,
            request.DestinationLatitude,
            request.DestinationLongitude
        );

        if (distanceKm <= 0)
        {
            throw new ArgumentException(
                "Pickup and destination coordinates must be different.");
        }

        // Estimate travel time using an average speed of 30 km/h
        var estimatedTimeMinutes = distanceKm / 30.0 * 60.0;

        // Calculate estimated fare through Pricing Service
        var estimatedFare = await _pricingService.CalculateQuoteAsync(
            distanceKm,
            estimatedTimeMinutes
        );

        // Store quote in Trip
        trip.SetQuote(
            distanceKm,
            estimatedTimeMinutes,
            estimatedFare
        );

        await _tripRepository.AddAsync(trip);

        return trip;
    }

    // Calculate distance using the Haversine formula
    private static double CalculateDistanceKm(
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2)
    {
        const double earthRadiusKm = 6371.0;

        var lat1 = ToRadians(latitude1);
        var lat2 = ToRadians(latitude2);
        var deltaLat = ToRadians(latitude2 - latitude1);
        var deltaLon = ToRadians(longitude2 - longitude1);

        var a =
            Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
            Math.Cos(lat1) * Math.Cos(lat2) *
            Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return earthRadiusKm * c;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }

    // Get trip by ID
    public async Task<Trip?> GetTripByIdAsync(Guid id)
    {
        return await _tripRepository.GetByIdAsync(id);
    }

    // Update trip status and create payment request through Outbox
    public async Task<Trip?> UpdateTripStatusAsync(
        Guid id,
        UpdateTripStatusRequest request)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        var previousStatus = trip.Status;

        // Update trip status using State Pattern
        trip.UpdateStatus(request.Status);

        // Create payment request when trip reaches DroppedOff
        if (previousStatus != TripStatus.DroppedOff &&
            trip.Status == TripStatus.DroppedOff)
        {
            var paymentEvent = new TripPaymentRequestedEvent
            {
                TripId = trip.Id,
                Amount = trip.EstimatedFare,
                Currency = "VND",
                IdempotencyKey = $"trip-payment-{trip.Id:N}",
                OccurredAt = DateTime.UtcNow
            };

            await _outboxService.SaveAsync(
                "ride.payment.requested",
                paymentEvent);

            // Move trip to PaymentPending
            trip.UpdateStatus(TripStatus.PaymentPending);
        }

        // Save updated trip
        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    // Accept trip price and find a driver
    public async Task<Trip?> AcceptPriceAsync(Guid id)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        trip.AcceptPrice();

        var drivers = await _matchingService.FindNearestDriversAsync(
            trip.PickupLatitude,
            trip.PickupLongitude,
            5
        );

        foreach (var driver in drivers)
        {
            if (string.IsNullOrWhiteSpace(driver.Id))
                continue;

            var reserved = await _matchingService.TryReserveDriverAsync(
                driver.Id
            );

            if (!reserved)
                continue;

            trip.AssignDriver(driver.Id, driver.FullName);

            await _tripRepository.UpdateAsync(trip);

            return trip;
        }

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    // Driver accepts assigned trip
    public async Task<Trip?> DriverAcceptTripAsync(Guid id)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        trip.UpdateStatus(TripStatus.DriverAccepted);

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    // Handle driver rejection and find a replacement driver
    public async Task<Trip?> RejectDriverAsync(
        Guid id,
        int maxRejections = 3)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        var rejectedDriverId = trip.DriverId;

        if (string.IsNullOrWhiteSpace(rejectedDriverId))
        {
            throw new InvalidOperationException(
                "There is no assigned driver to reject this trip.");
        }

        // Release the rejected driver
        await _matchingService.ReleaseDriverAsync(rejectedDriverId);

        // Record rejection and remember this driver
        trip.RegisterDriverRejection(maxRejections);

        // Stop matching when rejection limit is exceeded
        if (trip.Status == TripStatus.Failed)
        {
            await _tripRepository.UpdateAsync(trip);
            return trip;
        }

        // Find replacement drivers
        var drivers = await _matchingService.FindNearestDriversAsync(
            trip.PickupLatitude,
            trip.PickupLongitude,
            5
        );

        foreach (var driver in drivers)
        {
            if (string.IsNullOrWhiteSpace(driver.Id))
                continue;

            // Never assign a driver who has rejected this trip before
            if (trip.HasRejectedDriver(driver.Id))
                continue;

            var reserved = await _matchingService.TryReserveDriverAsync(
                driver.Id
            );

            if (!reserved)
                continue;

            // Assign replacement driver
            trip.AssignDriver(driver.Id, driver.FullName);

            await _tripRepository.UpdateAsync(trip);

            return trip;
        }

        // No replacement driver is currently available
        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    // Reject trip price
    public async Task<Trip?> RejectPriceAsync(Guid id)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        trip.RejectPrice();

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    // Handle successful payment event
    public async Task<Trip?> MarkPaymentSucceededAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetByIdAsync(tripId);

        if (trip == null)
            return null;

        // Idempotency: ignore duplicate payment events
        if (trip.Status == TripStatus.Paid)
            return trip;

        if (trip.Status != TripStatus.PaymentPending)
        {
            throw new InvalidOperationException(
                $"Trip must be PaymentPending before marking as Paid. Current status: {trip.Status}."
            );
        }

        trip.UpdateStatus(TripStatus.Paid);

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }
}
