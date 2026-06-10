using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class PeopleViewModel : EntityListViewModel<Person>
{
    public PeopleViewModel(IGenericRepository<Person> repository, IDialogService dialogService)
        : base(repository, dialogService, "Люди")
    {
    }
}
