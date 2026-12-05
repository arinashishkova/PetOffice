using PetOffice.Core.Models;
using PetOffice.Core.Persistence;
using PetOffice.Core.Persistence.Dto;
using PetOffice.WpfApp.Services;
using System.IO;

namespace PetOffice.WpfApp.ViewModels
{
    public partial class MainViewModel
    {
        private readonly IWorldStorage jsonStorage;
        private readonly IWorldStorage xmlStorage;
        private readonly IWorldStorage localDbStorage;
        private readonly IFileDialogService fileDialogService;
        private readonly DatabaseStorageInfo databaseStorageInfo;

        public string DatabaseStorageDescription => databaseStorageInfo.Description;
        private string storageStatus = "No storage operation yet.";

        public AsyncCommand SaveJsonCommand { get; private set; } = null!;
        public AsyncCommand LoadJsonCommand { get; private set; } = null!;

        public AsyncCommand SaveXmlCommand { get; private set; } = null!;
        public AsyncCommand LoadXmlCommand { get; private set; } = null!;

        public AsyncCommand SaveLocalDbCommand { get; private set; } = null!;
        public AsyncCommand LoadLocalDbCommand { get; private set; } = null!;

        public IReadOnlyList<StorageCardItem> StorageCards { get; private set; } =
            Array.Empty<StorageCardItem>();

        public string StorageStatus
        {
            get => storageStatus;
            private set => SetProperty(ref storageStatus, value);
        }

        // Configure each storage provider and connect it to the UI commands.
        private void InitializeStorage()
        {
            StorageOption json = new(
                "JSON",
                jsonStorage,
                "JSON files (*.json)|*.json",
                ".json");

            StorageOption xml = new(
                "XML",
                xmlStorage,
                "XML files (*.xml)|*.xml",
                ".xml");

            StorageOption localDb = new(
                $"LocalDB ({databaseStorageInfo.ProviderName})",
                localDbStorage);

            SaveJsonCommand = new AsyncCommand(() => SaveAsync(json));
            LoadJsonCommand = new AsyncCommand(() => LoadAsync(json));

            SaveXmlCommand = new AsyncCommand(() => SaveAsync(xml));
            LoadXmlCommand = new AsyncCommand(() => LoadAsync(xml));

            SaveLocalDbCommand = new AsyncCommand(() => SaveAsync(localDb));
            LoadLocalDbCommand = new AsyncCommand(() => LoadAsync(localDb));

            // Reuse the existing commands in a single card template.
            StorageCards = Array.AsReadOnly(new StorageCardItem[]
            {
                new(
                    "JSON",
                    "Save the complete office state to a JSON file or restore it later.",
                    "/PetOffice.WpfApp;component/Assets/storage_json.png",
                    "#FFF7EC",
                    "Save JSON", "Load JSON",
                    SaveJsonCommand, LoadJsonCommand),
                new(
                    "XML",
                    "Save the complete office state to an XML file or restore it later.",
                    "/PetOffice.WpfApp;component/Assets/storage_xml.png",
                    "#F4F1FF",
                    "Save XML", "Load XML",
                    SaveXmlCommand, LoadXmlCommand),
                new(
                    "LocalDB",
                    "Save or restore the complete office state using SQL Server LocalDB.",
                    "/PetOffice.WpfApp;component/Assets/storage_localdb.png",
                    "#EEF7FA",
                    "Save to LocalDB", "Load from LocalDB",
                    SaveLocalDbCommand, LoadLocalDbCommand,
                    ProviderDescription: DatabaseStorageDescription,
                    SaveMinWidth: 160,
                    LoadMinWidth: 170)
            });
        }

        // Save the current world using the selected storage implementation.
        private async Task SaveAsync(StorageOption option)
        {
            try
            {
                string? path = GetStoragePath(option, isSaving: true);

                if (path is null)
                {
                    StorageStatus = $"{option.Name} save cancelled.";
                    return;
                }

                WorldDto world = CreateWorldDto();

                await option.Storage.SaveAsync(world, path);

                StorageStatus = GetSuccessMessage(
                    option, "saved", path);
            }
            catch (Exception ex)
            {
                StorageStatus = $"{option.Name} save failed: {ex.Message}";
            }
        }

        // Load and validate the world before replacing the current office.
        private async Task LoadAsync(StorageOption option)
        {
            try
            {
                string? path = GetStoragePath(option, isSaving: false);

                if (path is null)
                {
                    StorageStatus = $"{option.Name} load cancelled.";
                    return;
                }

                WorldDto world = await option.Storage.LoadAsync(path);

                ApplyWorldDto(world);

                StorageStatus = GetSuccessMessage(
                    option, "loaded", path);
            }
            catch (Exception ex)
            {
                StorageStatus = $"{option.Name} load failed: {ex.Message}";
            }
        }

        // Database storage does not require a file dialog.
        private string? GetStoragePath(StorageOption option, bool isSaving)
        {
            if (!option.RequiresFile)
            {
                return string.Empty;
            }

            return isSaving
                ? fileDialogService.GetSaveFilePath(
                    option.Filter!,
                    option.Extension!)
                : fileDialogService.GetOpenFilePath(
                    option.Filter!);
        }

        // Include the file name only for file-based storage.
        private static string GetSuccessMessage(
            StorageOption option,
            string operation,
            string path)
        {
            return option.RequiresFile
                ? $"{option.Name} {operation} successfully: {Path.GetFileName(path)}"
                : $"{option.Name} {operation} successfully.";
        }

        // Create a snapshot of the current office for storage.
        private WorldDto CreateWorldDto()
        {
            return WorldDtoMapper.ToDto(GetAllPets());
        }

        // Validate the complete snapshot before replacing the current world.
        private void ApplyWorldDto(WorldDto world)
        {
            IReadOnlyList<OfficePet> restoredPets =
                WorldDtoMapper.RestorePets(world);

            officeWorld.ReplaceAll(restoredPets);

            // Refresh the UI after restoring the world.
            SelectedPet = null;

            RefreshWorldCollections();

            UpdateSelectedPetState();
            UpdateCommandStates();
        }
    }
}
