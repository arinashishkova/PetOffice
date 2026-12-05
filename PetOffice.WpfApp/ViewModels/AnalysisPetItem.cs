using PetOffice.Core.Models;
using PetOffice.WpfApp.Presentation;

namespace PetOffice.WpfApp.ViewModels
{
    public class AnalysisPetItem : ViewModelBase
    {
        private bool isSelected;

        public OfficePet Pet { get; }

        public bool IsSelected
        {
            get => isSelected;
            set => SetProperty(ref isSelected, value);
        }

        public string DisplayName => Pet.DisplayName;
        public string Name => Pet.Name;

        public string Role =>
            PetVisuals.Find(Pet.GetType())?.Role ?? Pet.GetType().Name;

        public string? IconPath => PetVisuals.Find(Pet.GetType())?.IconPath;

        public AnalysisPetItem(OfficePet pet)
        {
            Pet = pet;
        }
    }
}
