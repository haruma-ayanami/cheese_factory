using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class MilkYieldsViewModel : EntityListViewModel<MilkYield>
{
    public MilkYieldsViewModel(IGenericRepository<MilkYield> repository, IDialogService dialogService)
        : base(repository, dialogService, "Удои")
    {
    }
}
