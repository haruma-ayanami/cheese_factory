using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class OrderAssembliesViewModel : EntityListViewModel<OrderAssembly>
{
    public OrderAssembliesViewModel(IGenericRepository<OrderAssembly> repository, IDialogService dialogService)
        : base(repository, dialogService, "Сборка заказов")
    {
    }
}
