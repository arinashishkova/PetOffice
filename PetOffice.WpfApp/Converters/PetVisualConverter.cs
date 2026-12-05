using System.Globalization;
using System.Windows;
using System.Windows.Data;
using PetOffice.Core.Models;
using PetOffice.WpfApp.Presentation;

namespace PetOffice.WpfApp.Converters
{
    public sealed class PetVisualConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string field = parameter as string ?? "";

            if (field == "GroupIcon")
            {
                return value switch
                {
                    OfficeGroups.PawformanceHub => AppIconPaths.PawformanceHub,
                    OfficeGroups.CreativeCorner => AppIconPaths.CreativeCorner,
                    OfficeGroups.TechDen => AppIconPaths.TechDen,
                    _ => null
                };
            }

            if (value is not OfficePet pet || PetVisuals.Find(pet.GetType()) is not PetVisualInfo visual)
            {
                return DependencyProperty.UnsetValue;
            }

            return field switch
            {
                "Icon" => visual.IconPath,
                "Role" => visual.Role,
                "Background" => visual.Background,
                _ => DependencyProperty.UnsetValue
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
