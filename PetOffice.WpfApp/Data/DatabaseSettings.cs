namespace PetOffice.WpfApp.Data
{
    // Central database configuration for EF Core.
    public static class DatabaseSettings
    {
        public const string EfConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;" +
            "Database=PetOfficeEfDb;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";
    }
}