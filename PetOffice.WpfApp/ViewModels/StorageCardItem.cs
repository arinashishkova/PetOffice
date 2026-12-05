namespace PetOffice.WpfApp.ViewModels
{
    // Describes the visual content and commands of one storage card.
    public sealed record StorageCardItem(
        string Title,
        string Description,
        string IconPath,
        string Background,
        string SaveText,
        string LoadText,
        AsyncCommand SaveCommand,
        AsyncCommand LoadCommand,
        string ProviderDescription = "",
        double SaveMinWidth = 132,
        double LoadMinWidth = 132)
    {
        public bool HasProviderDescription =>
            !string.IsNullOrWhiteSpace(ProviderDescription);
    }
}
