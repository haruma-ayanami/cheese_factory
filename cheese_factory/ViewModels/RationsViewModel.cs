using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class RationsViewModel : EntityListViewModel<Ration>
{
    public RationsViewModel(IGenericRepository<Ration> repository, IDialogService dialogService)
        : base(repository, dialogService, "Рационы")
    {
    }
}
