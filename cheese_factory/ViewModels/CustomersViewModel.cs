using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class CustomersViewModel : EntityListViewModel<Customer>
{
    public CustomersViewModel(IGenericRepository<Customer> repository, IDialogService dialogService)
        : base(repository, dialogService, "Покупатели")
    {
    }
}
