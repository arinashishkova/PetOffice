
using PetOffice.Core.Persistence;

namespace PetOffice.WpfApp.ViewModels
{
    // Describes a storage implementation and its file dialog settings.
    public sealed record StorageOption(
        string Name,
        IWorldStorage Storage,
        string? Filter = null,
        string? Extension = null)
    {
        public bool RequiresFile => Filter is not null;
    }
}
