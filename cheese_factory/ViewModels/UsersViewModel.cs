using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class UsersViewModel : EntityListViewModel<User>
{
    public UsersViewModel(IGenericRepository<User> repository, IDialogService dialogService)
        : base(repository, dialogService, "Пользователи")
    {
    }
}
