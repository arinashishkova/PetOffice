
using Microsoft.EntityFrameworkCore;
using PetOffice.Core.Models;
using PetOffice.Core.Persistence;
using PetOffice.Core.Persistence.Dto;
using PetOffice.WpfApp.Data;

namespace PetOffice.WpfApp.Services.Storage
{
    // Stores and restores the complete office world using EF Core.
    public sealed class EfCoreWorldStorage : IWorldStorage
    {
        private readonly IDbContextFactory<PetOfficeDbContext> contextFactory;

        public EfCoreWorldStorage(
            IDbContextFactory<PetOfficeDbContext> contextFactory)
        {
            this.contextFactory = contextFactory;
        }

        public async Task SaveAsync(
            WorldDto world,
            string path,
            CancellationToken token = default)
        {
            // Validate the complete world before changing the database.
            IReadOnlyList<OfficePet> pets =
                WorldDtoMapper.RestorePets(world);

            // Create one database entity for each distinct office group.
            List<PetGroupEntity> groups = pets
                .Select(pet => pet.GroupName)
                .Distinct(StringComparer.Ordinal)
                .Select(name => new PetGroupEntity(name))
                .ToList();

            // Create a separate context for this storage operation.
            await using var db =
                await contextFactory.CreateDbContextAsync(token);

            // Replace the entire saved world within a single transaction.
            await using var transaction =
                await db.Database.BeginTransactionAsync(token);

            // Delete dependent rows before deleting their groups.
            await db.Pets.ExecuteDeleteAsync(token);
            await db.PetGroups.ExecuteDeleteAsync(token);

            // Register the new groups and pets for insertion.
            db.PetGroups.AddRange(groups);
            db.Pets.AddRange(pets);

            // Persist all new entities and commit the complete snapshot.
            await db.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
        }

        public async Task<WorldDto> LoadAsync(
            string path,
            CancellationToken token = default)
        {
            await using var db =
                await contextFactory.CreateDbContextAsync(token);

            // TPH mapping restores the concrete pet types automatically.
            List<OfficePet> pets = await db.Pets
                .AsNoTracking()
                .OrderBy(pet => pet.Name)
                .ThenBy(pet => pet.Id)
                .ToListAsync(token);

            // Return the common DTO used by all storage implementations.
            return WorldDtoMapper.ToDto(pets);
        }
    }
}
