namespace SwiftLite.TripService.Application.Interfaces;

public interface IOutboxService
{
    Task SaveAsync<T>(string type, T message);
}