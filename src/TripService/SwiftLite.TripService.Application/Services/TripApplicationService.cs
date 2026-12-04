
using SwiftLite.TripService.Application.DTOs;
using SwiftLite.TripService.Application.Interfaces;
using SwiftLite.TripService.Domain.Entities;

namespace SwiftLite.TripService.Application.Services;

public class TripApplicationService
{
    private readonly ITripRepository _tripRepository;

    public TripApplicationService(ITripRepository tripRepository)
    {
        _tripRepository = tripRepository;
    }

    // Create a new trip
    public async Task<Trip> CreateTripAsync(CreateTripRequest request)
    {
        var trip = new Trip(
            request.PickupAddress,
            request.DestinationAddress
        );

        await _tripRepository.AddAsync(trip);

        return trip;
    }

    // Get trip by ID
    public async Task<Trip?> GetTripByIdAsync(Guid id)
    {
        return await _tripRepository.GetByIdAsync(id);
    }

    // Update trip status
    public async Task<Trip?> UpdateTripStatusAsync(
        Guid id,
        UpdateTripStatusRequest request)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
        {
            return null;
        }

        trip.UpdateStatus(request.Status);

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    public async Task<Trip?> AcceptPriceAsync(Guid id)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        trip.AcceptPrice();

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }

    public async Task<Trip?> RejectPriceAsync(Guid id)
    {
        var trip = await _tripRepository.GetByIdAsync(id);

        if (trip == null)
            return null;

        trip.RejectPrice();

        await _tripRepository.UpdateAsync(trip);

        return trip;
    }
}
