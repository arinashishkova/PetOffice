using PetOffice.Core.Persistence;
using PetOffice.Core.Persistence.Dto;
using System.IO;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace PetOffice.WpfApp.Services.Storage
{
    public class XmlWorldStorage : IWorldStorage
    {
        private readonly XmlSerializer serializer =
            new(typeof(WorldDto));

        // Run synchronous XML serialization outside the UI thread.
        public async Task SaveAsync(
            WorldDto world,
            string path,
            CancellationToken token = default)
        {
            ArgumentNullException.ThrowIfNull(world);
            FileStorageHelper.PrepareSavePath(path);

            await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                using FileStream stream = File.Create(path);
                serializer.Serialize(stream, world);
            }, token);
        }

        // Load and validate the XML structure before deserialization.
        public async Task<WorldDto> LoadAsync(
            string path,
            CancellationToken token = default)
        {
            FileStorageHelper.ValidatePath(path);

            return await Task.Run(() =>
            {
                token.ThrowIfCancellationRequested();

                using FileStream stream = File.OpenRead(path);
                XDocument document = XDocument.Load(stream);

                // Distinguish invalid XML from a valid empty world.
                if (document.Root?.Element(nameof(WorldDto.Pets)) is null)
                {
                    throw new InvalidDataException(
                        "The XML file is missing the required Pets element.");
                }

                token.ThrowIfCancellationRequested();

                using var reader = document.CreateReader();

                if (serializer.Deserialize(reader) is not WorldDto world)
                {
                    throw new InvalidDataException(
                        "The XML file does not contain a valid world.");
                }

                return world;
            }, token);
        }
    }
}