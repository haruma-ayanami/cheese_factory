using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class MilkBatchesViewModel : EntityListViewModel<MilkBatch>
{
    public MilkBatchesViewModel(IGenericRepository<MilkBatch> repository, IDialogService dialogService)
        : base(repository, dialogService, "Партии молока")
    {
    }
}
