using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class MilkingsViewModel : EntityListViewModel<Milking>
{
    public MilkingsViewModel(IGenericRepository<Milking> repository, IDialogService dialogService)
        : base(repository, dialogService, "Дойки")
    {
    }
}
