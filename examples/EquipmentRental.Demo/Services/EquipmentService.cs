using EquipmentRental.Demo.Models;
using RentalFramework.Core.Repositories;

namespace EquipmentRental.Demo.Services;

public sealed class EquipmentService
{
    private readonly IRepository<Equipment, Guid> _repository;

    public EquipmentService(
        IRepository<Equipment, Guid> repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<EquipmentSummary> GetAll(
        bool availableOnly = false)
    {
        return _repository.GetAll()
            .Where(e => !availableOnly || !e.IsRented)
            .OrderBy(e => e.Category)
            .ThenBy(e => e.Name)
            .Select(e => new EquipmentSummary(
                e.Id,
                e.Name,
                e.Category,
                e.DailyRate,
                e.IsRented))
            .ToList()
            .AsReadOnly();
    }

    public EquipmentRentalReceipt Rent(Guid id, int days)
    {
        var equipment = Find(id);

        decimal total = equipment.Rent(days);

        _repository.Update(equipment);

        return new EquipmentRentalReceipt(
            equipment.Name,
            days,
            total);
    }

    public void Return(Guid id)
    {
        var equipment = Find(id);

        equipment.Return();

        _repository.Update(equipment);
    }

    private Equipment Find(Guid id)
    {
        return _repository.FindById(id)
            ?? throw new KeyNotFoundException(
                "Equipment not found.");
    }
}
