
using System.IO;
using PetOffice.Core.Persistence;
using PetOffice.Core.Persistence.Dto;
using PetOffice.WpfApp.Services;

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

        public string StorageStatus
        {
            get => storageStatus;

            private set
            {
                if (storageStatus == value)
                {
                    return;
                }

                storageStatus = value;
                OnPropertyChanged();
            }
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

        // Validate the entire world before replacing existing repositories.
        private void ApplyWorldDto(WorldDto world)
        {
            RestoredWorld restored = WorldDtoMapper.FromDto(world);

            // Replace repositories only after successful validation.
            catRepository.ReplaceAll(restored.Cats);
            dogRepository.ReplaceAll(restored.Dogs);
            hamsterRepository.ReplaceAll(restored.Hamsters);
            parrotRepository.ReplaceAll(restored.Parrots);
            rabbitRepository.ReplaceAll(restored.Rabbits);
            raccoonRepository.ReplaceAll(restored.Raccoons);
            owlRepository.ReplaceAll(restored.Owls);

            // Refresh the UI after restoring the world.
            SelectedPet = null;

            RefreshVisiblePets();
            RefreshSummary();
            RefreshAnalysisPets();

            UpdateSelectedPetState();
            UpdateCommandStates();
        }
    }
}
