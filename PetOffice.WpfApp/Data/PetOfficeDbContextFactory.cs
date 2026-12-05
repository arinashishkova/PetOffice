
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PetOffice.WpfApp.Data
{
    // Creates the database context for design-time migration commands.
    public sealed class PetOfficeDbContextFactory
        : IDesignTimeDbContextFactory<PetOfficeDbContext>
    {
        public PetOfficeDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<PetOfficeDbContext>()
                .UseSqlServer(DatabaseSettings.EfConnectionString)
                .Options;

            return new PetOfficeDbContext(options);
        }
    }
}
