using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class OrderItemsViewModel : EntityListViewModel<OrderItem>
{
    public OrderItemsViewModel(IGenericRepository<OrderItem> repository, IDialogService dialogService)
        : base(repository, dialogService, "Позиции заказов")
    {
    }
}
