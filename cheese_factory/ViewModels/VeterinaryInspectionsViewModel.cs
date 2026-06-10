using cheese_factory.Models;
using cheese_factory.Repositories;
using cheese_factory.Services.Dialog;

namespace cheese_factory.ViewModels;

public class VeterinaryInspectionsViewModel : EntityListViewModel<VeterinaryInspection>
{
    public VeterinaryInspectionsViewModel(IGenericRepository<VeterinaryInspection> repository, IDialogService dialogService)
        : base(repository, dialogService, "Ветеринарные осмотры")
    {
    }
}
