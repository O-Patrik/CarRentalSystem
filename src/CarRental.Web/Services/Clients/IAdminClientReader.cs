using CarRental.Web.ViewModels.AdminClients;

namespace CarRental.Web.Services.Clients;

public interface IAdminClientReader
{
    IReadOnlyList<ClientSummary> GetClients();

    ClientDetailsViewModel? GetClient(Guid id);
}
