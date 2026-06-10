using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class SectorsViewModel : EntityListViewModel<Sector>
{
    public SectorsViewModel(IGenericRepository<Sector> repository, IDialogService dialogService)
        : base(repository, dialogService, "Секторы")
    {
    }
}
