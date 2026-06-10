using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class ShipmentsViewModel : EntityListViewModel<Shipment>
{
    public ShipmentsViewModel(IGenericRepository<Shipment> repository, IDialogService dialogService)
        : base(repository, dialogService, "Отгрузки")
    {
    }
}
