using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class FeedingFactsViewModel : EntityListViewModel<FeedingFact>
{
    public FeedingFactsViewModel(IGenericRepository<FeedingFact> repository, IDialogService dialogService)
        : base(repository, dialogService, "Факты кормления")
    {
    }
}
