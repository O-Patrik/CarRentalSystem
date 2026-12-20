using EquipmentRental.Demo.Controllers;
using EquipmentRental.Demo.Models;
using EquipmentRental.Demo.Services;
using EquipmentRental.Demo.Views;
using RentalFramework.Core.Repositories;
using RentalFramework.Core.Wrappers;
using RentalFramework.Core.MVC;

var repository =
    new InMemoryRepository<Equipment, Guid>(
        equipment => equipment.Id);

var inventory = new[]
{
    new Equipment(Guid.NewGuid(),
        "DJI Mini 4 Pro", "Drones", 180m),

    new Equipment(Guid.NewGuid(),
        "Sony Alpha A7 IV", "Photography", 250m),

    new Equipment(Guid.NewGuid(),
        "Canon EOS R6", "Photography", 220m),

    new Equipment(Guid.NewGuid(),
        "Bosch Professional Drill", "Power Tools", 45m),

    new Equipment(Guid.NewGuid(),
        "Makita Circular Saw", "Power Tools", 65m),

    new Equipment(Guid.NewGuid(),
        "Epson Projector", "Electronics", 120m),

    new Equipment(Guid.NewGuid(),
        "Fluke Digital Multimeter", "Measurement", 55m),

    new Equipment(Guid.NewGuid(),
        "GoPro HERO13", "Photography", 90m)
};

foreach (var equipment in inventory)
{
    repository.Add(equipment);
}

var console = new ConsoleWrapper();
var menu = new ConsoleMenu(console);

var service = new EquipmentService(repository);
var view = new EquipmentView(console);

var controller = new EquipmentController(
    service, view, menu);

console.WriteLine(
    "Powered by RentalFramework.Core");

controller.Run();
