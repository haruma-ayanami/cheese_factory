using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class AnimalMovementsViewModel : EntityListViewModel<AnimalMovement>
{
    public AnimalMovementsViewModel(IGenericRepository<AnimalMovement> repository, IDialogService dialogService)
        : base(repository, dialogService, "Перемещения животных")
    {
    }
}
