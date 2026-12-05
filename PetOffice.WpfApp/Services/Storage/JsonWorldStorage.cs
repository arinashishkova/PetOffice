using PetOffice.Core.Persistence;
using PetOffice.Core.Persistence.Dto;
using System.IO;
using System.Text.Json;

namespace PetOffice.WpfApp.Services.Storage
{
    public class JsonWorldStorage : IWorldStorage
    {
        private readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        // Serialize the world into a JSON file.
        public async Task SaveAsync(
            WorldDto world,
            string path,
            CancellationToken token = default)
        {
            ArgumentNullException.ThrowIfNull(world);
            FileStorageHelper.PrepareSavePath(path);

            await using FileStream stream = File.Create(path);

            await JsonSerializer.SerializeAsync(
                stream, world, options, token);
        }

        // Deserialize and validate the saved world.
        public async Task<WorldDto> LoadAsync(
            string path,
            CancellationToken token = default)
        {
            FileStorageHelper.ValidatePath(path);

            await using FileStream stream = File.OpenRead(path);

            WorldDto? world =
                await JsonSerializer.DeserializeAsync<WorldDto>(
                    stream, options, token);

            return world ?? throw new InvalidDataException(
                "The JSON file does not contain a valid world.");
        }
    }
}