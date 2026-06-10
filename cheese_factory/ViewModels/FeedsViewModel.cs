using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class FeedsViewModel : EntityListViewModel<Feed>
{
    public FeedsViewModel(IGenericRepository<Feed> repository, IDialogService dialogService)
        : base(repository, dialogService, "Корма")
    {
    }
}
