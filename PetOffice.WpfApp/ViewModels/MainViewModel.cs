
using System.Collections.ObjectModel;
using Microsoft.Extensions.DependencyInjection;
using PetOffice.Core.Interfaces;
using PetOffice.Core.Models;
using PetOffice.Core.Persistence;
using PetOffice.WpfApp.Services;
using PetOffice.WpfApp.Presentation;

namespace PetOffice.WpfApp.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        // Manage all typed repositories through the office world.
        private readonly OfficeWorld officeWorld = new();

        private string selectedRepository = PetTypes.All[0].Name;
        private OfficePet? selectedPet;
        private string newPetName = "";
        private string searchText = "";
        private string selectedSortOption = "Name A-Z";


        // Populate the pet type selector from the central registry.
        public ObservableCollection<string> RepositoryNames { get; } =
            new(PetTypes.All.Select(type => type.Name));

        public ObservableCollection<string> SortOptions { get; } = new()
        {
            "Name A-Z", "Name Z-A",
            "Energy high to low", "Energy low to high"
        };

        public IReadOnlyList<OfficeGroupOption> OfficeGroupOptions { get; } =
            new List<OfficeGroupOption>
            {
                new(OfficeGroups.PawformanceHub, AppIconPaths.PawformanceHub),
                new(OfficeGroups.CreativeCorner, AppIconPaths.CreativeCorner),
                new(OfficeGroups.TechDen, AppIconPaths.TechDen)
            };

        // Pets currently shown in the UI.
        public ObservableCollection<OfficePet> VisiblePets { get; } = new();

        public LogEntryCollection Log { get; } = new();

        // Summary of pets grouped by type.
        public ObservableCollection<string> Summary { get; } = new();


        public RelayCommand AddCommand { get; }
        public RelayCommand RemoveCommand { get; }
        public RelayCommand WorkCommand { get; }
        public RelayCommand CrazyCommand { get; }
        public RelayCommand RestoreEnergyCommand { get; }
        public RelayCommand CommunicateCommand { get; }
        public RelayCommand CoffeeCommand { get; }
        public RelayCommand FixCommand { get; }


        public string SelectedRepository
        {
            get => selectedRepository;
            set
            {
                if (selectedRepository == value) return;

                selectedRepository = value;
                OnPropertyChanged();
            }
        }

        public OfficePet? SelectedPet
        {
            get => selectedPet;
            set
            {
                if (selectedPet == value) return;

                selectedPet = value;
                OnPropertyChanged();

                UpdateSelectedPetState();
                UpdateCommandStates();
            }
        }

        public string NewPetName
        {
            get => newPetName;
            set
            {
                if (newPetName == value) return;

                newPetName = value;
                OnPropertyChanged();

                AddCommand.RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText == value) return;

                searchText = value;
                OnPropertyChanged();

                RefreshVisiblePets();
            }
        }

        public string SelectedSortOption
        {
            get => selectedSortOption;
            set
            {
                if (selectedSortOption == value) return;

                selectedSortOption = value;
                OnPropertyChanged();

                RefreshVisiblePets();
            }
        }

        public string? SelectedPetGroup
        {
            get => SelectedPet?.GroupName;
            set
            {
                if (SelectedPet is null ||
                    string.IsNullOrWhiteSpace(value) ||
                    SelectedPet.GroupName == value)
                {
                    return;
                }

                OfficePet pet = SelectedPet;
                string oldGroup = pet.GroupName;

                pet.ChangeGroup(value);

                OnPropertyChanged();

                Log.Insert(
                    0,
                    $"{pet.DisplayName} moved from {oldGroup} to {value}.",
                    pet);

                RefreshOfficeGroupFilters();
                filteredPetsView?.Refresh();
            }
        }


        // Selected pet information displayed in the details panel.
        public string SelectedPetDisplayName =>
            SelectedPet?.DisplayName ?? "No pet selected";

        public string SelectedPetName =>
            SelectedPet?.Name ?? "No pet selected";

        public string SelectedPetType => SelectedPet switch
        {
            CatManager => "Cat Manager",
            DogIntern => "Dog Intern",
            HamsterIT => "Hamster IT",
            ParrotReceptionist => "Parrot Receptionist",
            RabbitAccountant => "Rabbit Accountant",
            RaccoonBarista => "Raccoon Barista",
            OwlSysAdmin => "Owl SysAdmin",
            _ => ""
        };

        public string SelectedPetIdText =>
            SelectedPet is null ? "" : $"ID: {SelectedPet.Id:D}";

        public string? SelectedPetIconPath => SelectedPet switch
        {
            CatManager => AppIconPaths.Cat,
            DogIntern => AppIconPaths.Dog,
            HamsterIT => AppIconPaths.Hamster,
            ParrotReceptionist => AppIconPaths.Parrot,
            RabbitAccountant => AppIconPaths.Rabbit,
            RaccoonBarista => AppIconPaths.Raccoon,
            OwlSysAdmin => AppIconPaths.Owl,
            _ => null
        };

        public int SelectedPetEnergy =>
            SelectedPet?.Energy ?? 0;

        public string SelectedPetEnergyText =>
            $"{SelectedPet?.Energy ?? 0} / 100";

        public string SelectedPetTasksText =>
            $"Tasks completed: {SelectedPet?.TasksCompleted ?? 0}";

        public string SelectedPetReactionsText =>
            $"Reactions: {SelectedPet?.ReactionsCount ?? 0}";


        public MainViewModel(
            [FromKeyedServices("json")] IWorldStorage jsonStorage,
            [FromKeyedServices("xml")] IWorldStorage xmlStorage,
            [FromKeyedServices("localdb")] IWorldStorage localDbStorage,
            IFileDialogService fileDialogService,
            DatabaseStorageInfo databaseStorageInfo)
        {
            // Receive storage dependencies through Dependency Injection.
            this.jsonStorage = jsonStorage;
            this.xmlStorage = xmlStorage;
            this.localDbStorage = localDbStorage;
            this.fileDialogService = fileDialogService;
            this.databaseStorageInfo = databaseStorageInfo;

            // Initialize the main pet commands.
            AddCommand = new RelayCommand(
                AddPet,
                CanAddPet);

            RemoveCommand = new RelayCommand(
                RemoveSelectedPet,
                () => SelectedPet is not null);

            WorkCommand = new RelayCommand(
                Work,
                () => SelectedPet is not null);

            CrazyCommand = new RelayCommand(
                PerformCrazyAction,
                () => SelectedPet is not null);

            RestoreEnergyCommand = new RelayCommand(
                RestoreSelectedPetEnergy,
                () => SelectedPet is not null &&
                      SelectedPet.Energy < EnergyLevel.MaxValue);

            CommunicateCommand = new RelayCommand(
                Communicate,
                () => SelectedPet is ICommunicate);

            CoffeeCommand = new RelayCommand(
                MakeCoffee,
                () => SelectedPet is IMakeCoffee);

            FixCommand = new RelayCommand(
                FixComputer,
                () => SelectedPet is ITechSupport);

            InitializeAnalysis();
            InitializeStorage();

            // Listen for reactions from all typed repositories.
            officeWorld.ReactionOccurred += Repository_ReactionOccurred;

            // Create the initial office pets.
            officeWorld.Add(nameof(RabbitAccountant), "Bunny");
            officeWorld.Add(nameof(RaccoonBarista), "Rocky");
            officeWorld.Add(nameof(OwlSysAdmin), "Hoot");

            RefreshVisiblePets();
            RefreshSummary();
            RefreshAnalysisPets();
        }


        // Display grouped reactions received from the office world.
        private void Repository_ReactionOccurred(
            object? sender,
            ReactionEventArgs e)
        {
            Log.InsertReactionGroup(
                0,
                e.Source,
                e.Reactors,
                e.Kind);

            UpdateSelectedPetState();
        }


        private bool CanAddPet() =>
            !string.IsNullOrWhiteSpace(NewPetName);


        // Create a pet through the central office world.
        private void AddPet()
        {
            try
            {
                OfficePet pet = officeWorld.Add(
                    SelectedRepository,
                    NewPetName);

                Log.Insert(0, $"Added: {pet.DisplayName}", pet);

                RefreshVisiblePets();
                RefreshSummary();
                RefreshAnalysisPets();

                SelectedPet = pet;
                NewPetName = "";
            }
            catch (ArgumentException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        // Remove the selected pet from its corresponding repository.
        private void RemoveSelectedPet()
        {
            if (SelectedPet is null) return;

            OfficePet pet = SelectedPet;

            if (!officeWorld.Remove(pet)) return;

            Log.Insert(0, $"Removed: {pet.DisplayName}", pet);

            SelectedPet = null;

            RefreshVisiblePets();
            RefreshSummary();
            RefreshAnalysisPets();
        }


        private void Work()
        {
            if (SelectedPet is null) return;

            OfficePet pet = SelectedPet;

            try
            {
                string message = pet.Work();

                Log.Insert(0, message, pet);

                RefreshAfterAction(pet);
            }
            catch (InvalidOperationException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        // Perform the action through the repository to preserve reactions.
        private void PerformCrazyAction()
        {
            if (SelectedPet is null) return;

            OfficePet pet = SelectedPet;

            try
            {
                string message =
                    officeWorld.PerformCrazyAction(pet);

                if (!string.IsNullOrWhiteSpace(message))
                {
                    Log.Insert(0, message, pet);
                }

                RefreshAfterAction(pet);
            }
            catch (InvalidOperationException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        private void RestoreSelectedPetEnergy()
        {
            if (SelectedPet is null) return;

            OfficePet pet = SelectedPet;

            string message = pet.RestoreToFullEnergy();

            Log.Insert(0, message, pet);

            RefreshAfterAction(pet);
        }


        private void Communicate()
        {
            if (SelectedPet is not ICommunicate communicator) return;

            OfficePet pet = SelectedPet;

            try
            {
                string message = communicator.Communicate();

                Log.Insert(0, message, pet);

                RefreshAfterAction(pet);
            }
            catch (InvalidOperationException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        private void MakeCoffee()
        {
            if (SelectedPet is not IMakeCoffee coffeeMaker) return;

            OfficePet pet = SelectedPet;

            try
            {
                string message = coffeeMaker.MakeCoffee();

                Log.Insert(0, message, pet);

                RefreshAfterAction(pet);
            }
            catch (InvalidOperationException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        private void FixComputer()
        {
            if (SelectedPet is not ITechSupport techSupport) return;

            OfficePet pet = SelectedPet;

            try
            {
                string message = techSupport.FixComputer();

                Log.Insert(0, message, pet);

                RefreshAfterAction(pet);
            }
            catch (InvalidOperationException ex)
            {
                Log.Insert(0, ex.Message);
            }
        }


        // Refresh the displayed state after a successful pet action.
        private void RefreshAfterAction(OfficePet pet)
        {
            RefreshVisiblePets();

            SelectedPet = pet;

            UpdateSelectedPetState();
            UpdateCommandStates();

            RefreshSummary();
            RefreshAnalysisPets();
        }


        // Apply search and sorting to the current office pets.
        private void RefreshVisiblePets()
        {
            VisiblePets.Clear();

            IEnumerable<OfficePet> pets = GetAllPets();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string search = SearchText.Trim();

                pets = pets.Where(pet =>
                    pet.Name.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase));
            }

            pets = SelectedSortOption switch
            {
                "Name Z-A" =>
                    pets.OrderByDescending(pet => pet.Name),

                "Energy high to low" =>
                    pets.OrderByDescending(pet => pet.Energy),

                "Energy low to high" =>
                    pets.OrderBy(pet => pet.Energy),

                _ => pets.OrderBy(pet => pet.Name)
            };

            foreach (OfficePet pet in pets)
            {
                VisiblePets.Add(pet);
            }
        }


        // Retrieve pets from all repositories through OfficeWorld.
        private IEnumerable<OfficePet> GetAllPets()
        {
            return officeWorld.GetAll();
        }


        // Update the summary of pets grouped by their concrete types.
        private void RefreshSummary()
        {
            Summary.Clear();

            var groups = GetAllPets()
                .GroupBy(pet => pet.GetType().Name)
                .OrderBy(group => group.Key);

            foreach (var group in groups)
            {
                Summary.Add($"{group.Key}: {group.Count()}");
            }

            if (Summary.Count == 0)
            {
                Summary.Add("No pets");
            }
        }


        // Notify the UI about changes in the selected pet.
        private void UpdateSelectedPetState()
        {
            OnPropertyChanged(nameof(SelectedPetDisplayName));
            OnPropertyChanged(nameof(SelectedPetGroup));
            OnPropertyChanged(nameof(SelectedPetIconPath));
            OnPropertyChanged(nameof(SelectedPetEnergy));
            OnPropertyChanged(nameof(SelectedPetEnergyText));
            OnPropertyChanged(nameof(SelectedPetTasksText));
            OnPropertyChanged(nameof(SelectedPetReactionsText));
            OnPropertyChanged(nameof(SelectedPetIdText));
            OnPropertyChanged(nameof(SelectedPetName));
            OnPropertyChanged(nameof(SelectedPetType));
        }


        // Update command availability according to the selected pet.
        private void UpdateCommandStates()
        {
            RemoveCommand.RaiseCanExecuteChanged();
            WorkCommand.RaiseCanExecuteChanged();
            CrazyCommand.RaiseCanExecuteChanged();
            RestoreEnergyCommand.RaiseCanExecuteChanged();
            CommunicateCommand.RaiseCanExecuteChanged();
            CoffeeCommand.RaiseCanExecuteChanged();
            FixCommand.RaiseCanExecuteChanged();
        }
    }
}
