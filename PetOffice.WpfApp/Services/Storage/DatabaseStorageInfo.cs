namespace PetOffice.WpfApp.Services
{
    // Provides information about the active database storage.
    public sealed record DatabaseStorageInfo(
        string ProviderName,
        string DatabaseName)
    {
        public string Description =>
            $"Active provider: {ProviderName} | Database: {DatabaseName}";
    }
}