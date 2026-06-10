using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class ContractsViewModel : EntityListViewModel<Contract>
{
    public ContractsViewModel(IGenericRepository<Contract> repository, IDialogService dialogService)
        : base(repository, dialogService, "Договоры")
    {
    }
}
