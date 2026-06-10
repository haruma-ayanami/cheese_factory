using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class CheeseSortsViewModel : EntityListViewModel<CheeseSort>
{
    public CheeseSortsViewModel(IGenericRepository<CheeseSort> repository, IDialogService dialogService)
        : base(repository, dialogService, "Сорта сыра")
    {
    }
}
