using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class MilkBatchCompositionsViewModel : EntityListViewModel<MilkBatchComposition>
{
    public MilkBatchCompositionsViewModel(IGenericRepository<MilkBatchComposition> repository, IDialogService dialogService)
        : base(repository, dialogService, "Состав партий молока")
    {
    }
}
