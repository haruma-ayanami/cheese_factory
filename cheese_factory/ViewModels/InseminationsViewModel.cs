using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class InseminationsViewModel : EntityListViewModel<Insemination>
{
    public InseminationsViewModel(IGenericRepository<Insemination> repository, IDialogService dialogService)
        : base(repository, dialogService, "Осеменение")
    {
    }
}
