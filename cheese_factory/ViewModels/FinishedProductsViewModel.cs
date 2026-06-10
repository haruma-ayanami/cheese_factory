using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class FinishedProductsViewModel : EntityListViewModel<FinishedProduct>
{
    public FinishedProductsViewModel(IGenericRepository<FinishedProduct> repository, IDialogService dialogService)
        : base(repository, dialogService, "Готовая продукция")
    {
    }
}
