using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class AnimalsViewModel : EntityListViewModel<Animal>
{
    public AnimalsViewModel(IGenericRepository<Animal> repository, IDialogService dialogService)
        : base(repository, dialogService, "Животные")
    {
    }
}
