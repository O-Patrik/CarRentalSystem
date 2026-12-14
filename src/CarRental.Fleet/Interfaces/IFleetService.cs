using CarRental.Fleet.Models;

namespace CarRental.Fleet.Interfaces;

public interface IFleetService
{
    IReadOnlyList<CarSummary> GetAll();

    CarSummary GetById(Guid id);

    CarSummary AddCar(
        string plateNumber,
        string brand,
        string model,
        int year,
        string categoryName,
        int kilometers);

    void UpdateCar(
        Guid id,
        string plateNumber,
        string brand,
        string model,
        int year,
        string categoryName);

    void DeleteCar(Guid id);

    void EnterService(Guid id);

    void ExitService(Guid id);
}
