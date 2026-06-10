using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class ProductionBatchesViewModel : EntityListViewModel<ProductionBatch>
{
    public ProductionBatchesViewModel(IGenericRepository<ProductionBatch> repository, IDialogService dialogService)
        : base(repository, dialogService, "Производственные партии")
    {
    }
}
