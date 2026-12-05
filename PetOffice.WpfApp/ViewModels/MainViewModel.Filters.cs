using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using PetOffice.Core.Models;
using PetOffice.WpfApp.Presentation;

namespace PetOffice.WpfApp.ViewModels
{
    public class PetGroupFilterItem
    {
        public PetGroupFilterItem(
            string typeName, string displayName,
            string iconPath, int count, bool isSelected)
        {
            TypeName = typeName;
            DisplayName = displayName;
            IconPath = iconPath;
            Count = count;
            IsSelected = isSelected;
        }

        public string TypeName { get; }
        public string DisplayName { get; }
        public string IconPath { get; }
        public int Count { get; }
        public bool IsSelected { get; }
    }

    public sealed record OfficeGroupFilterItem(
        string Name,
        string IconPath,
        int Count,
        bool IsSelected);

    public partial class MainViewModel
    {
        private readonly ObservableCollection<PetGroupFilterItem> groupFilters = new();
        private readonly HashSet<string> selectedGroupFilters = new();

        private readonly ObservableCollection<OfficeGroupFilterItem> officeGroupFilters = new();
        private readonly HashSet<string> selectedOfficeGroupFilters = new();

        private RelayCommand<PetGroupFilterItem>? toggleGroupFilterCommand;
        private RelayCommand<OfficeGroupFilterItem>? toggleOfficeGroupFilterCommand;

        private ICollectionView? filteredPetsView;
        private bool petFiltersInitialized;

        public ObservableCollection<PetGroupFilterItem> GroupFilters
        {
            get
            {
                EnsurePetFiltersInitialized();
                return groupFilters;
            }
        }

        public ObservableCollection<OfficeGroupFilterItem> OfficeGroupFilters
        {
            get
            {
                EnsurePetFiltersInitialized();
                return officeGroupFilters;
            }
        }

        public ICollectionView FilteredPetsView
        {
            get
            {
                EnsurePetFiltersInitialized();
                return filteredPetsView!;
            }
        }

        public int TotalPetsCount => GetAllPets().Count();

        public RelayCommand<PetGroupFilterItem> ToggleGroupFilterCommand =>
            toggleGroupFilterCommand ??= new RelayCommand<PetGroupFilterItem>(ToggleGroupFilter);

        public RelayCommand<OfficeGroupFilterItem> ToggleOfficeGroupFilterCommand =>
            toggleOfficeGroupFilterCommand ??= new RelayCommand<OfficeGroupFilterItem>(ToggleOfficeGroupFilter);

        private void EnsurePetFiltersInitialized()
        {
            if (petFiltersInitialized) return;
            petFiltersInitialized = true;

            filteredPetsView = CollectionViewSource.GetDefaultView(VisiblePets);
            filteredPetsView.Filter = PetMatchesFilters;

            RefreshGroupFilters();
            RefreshOfficeGroupFilters();
        }

        private bool PetMatchesFilters(object item)
        {
            if (item is not OfficePet pet) return false;

            bool matchesType =
                selectedGroupFilters.Count == 0 ||
                selectedGroupFilters.Contains(pet.GetType().Name);

            bool matchesOfficeGroup =
                selectedOfficeGroupFilters.Count == 0 ||
                selectedOfficeGroupFilters.Contains(pet.GroupName);

            return matchesType && matchesOfficeGroup;
        }

        private void ToggleGroupFilter(PetGroupFilterItem? item)
        {
            if (item is null) return;

            if (!selectedGroupFilters.Add(item.TypeName))
            {
                selectedGroupFilters.Remove(item.TypeName);
            }

            SelectedPet = null;
            RefreshGroupFilters();
            filteredPetsView?.Refresh();
        }

        private void ToggleOfficeGroupFilter(OfficeGroupFilterItem? item)
        {
            if (item is null) return;

            if (!selectedOfficeGroupFilters.Add(item.Name))
            {
                selectedOfficeGroupFilters.Remove(item.Name);
            }

            SelectedPet = null;
            RefreshOfficeGroupFilters();
            filteredPetsView?.Refresh();
        }

        // Rebuild filter counts only when the world membership changes.
        private void RefreshWorldFilters()
        {
            if (petFiltersInitialized)
            {
                RefreshGroupFilters();
                RefreshOfficeGroupFilters();
            }
            else
            {
                OnPropertyChanged(nameof(TotalPetsCount));
            }
        }

        private void RefreshGroupFilters()
        {
            Dictionary<string, int> counts = GetAllPets()
                .GroupBy(pet => pet.GetType().Name)
                .ToDictionary(group => group.Key, group => group.Count());

            selectedGroupFilters.RemoveWhere(typeName => !counts.ContainsKey(typeName));
            groupFilters.Clear();

            // Use the central type order and shared visual metadata.
            foreach (PetTypeInfo type in PetTypes.All)
            {
                if (!counts.TryGetValue(type.Name, out int count) ||
                    PetVisuals.Find(type.ClrType) is not PetVisualInfo visual)
                {
                    continue;
                }

                groupFilters.Add(new PetGroupFilterItem(
                    type.Name,
                    visual.FilterName,
                    visual.IconPath,
                    count,
                    selectedGroupFilters.Contains(type.Name)));
            }

            OnPropertyChanged(nameof(TotalPetsCount));
        }

        private void RefreshOfficeGroupFilters()
        {
            Dictionary<string, int> counts = GetAllPets()
                .GroupBy(pet => pet.GroupName)
                .ToDictionary(group => group.Key, group => group.Count());

            officeGroupFilters.Clear();

            foreach (OfficeGroupOption option in OfficeGroupOptions)
            {
                counts.TryGetValue(option.Name, out int count);

                officeGroupFilters.Add(new OfficeGroupFilterItem(
                    option.Name,
                    option.IconPath,
                    count,
                    selectedOfficeGroupFilters.Contains(option.Name)));
            }
        }
    }
}
