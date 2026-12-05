using System.Windows.Media;
using PetOffice.Core.Models;

namespace PetOffice.WpfApp.Presentation
{
    // Visual metadata belongs to the WPF presentation layer.
    public sealed record PetVisualInfo(
        string Role, string FilterName, string IconPath,
        Brush Background, string AccentColor);

    public static class PetVisuals
    {
        private static readonly IReadOnlyDictionary<Type, PetVisualInfo> Pets =
            new Dictionary<Type, PetVisualInfo>
            {
                [typeof(CatManager)] = new("Cat Manager", "Cats", AppIconPaths.Cat, ColorBrush("#FFF4E8"), "#9A5B27"),
                [typeof(DogIntern)] = new("Dog Intern", "Dogs", AppIconPaths.Dog, ColorBrush("#F5F0FA"), "#70568F"),
                [typeof(HamsterIT)] = new("Hamster IT", "Hamsters", AppIconPaths.Hamster, ColorBrush("#FFF8EC"), "#9B6A18"),
                [typeof(ParrotReceptionist)] = new("Parrot Receptionist", "Parrots", AppIconPaths.Parrot, ColorBrush("#EFF8F2"), "#3E7653"),
                [typeof(RabbitAccountant)] = new("Rabbit Accountant", "Rabbits", AppIconPaths.Rabbit, ColorBrush("#FDEFF5"), "#A65376"),
                [typeof(RaccoonBarista)] = new("Raccoon Barista", "Raccoons", AppIconPaths.Raccoon, ColorBrush("#FBEFE3"), "#7A5C40"),
                [typeof(OwlSysAdmin)] = new("Owl SysAdmin", "Owls", AppIconPaths.Owl, ColorBrush("#EEF0F8"), "#56638C")
            };

        public const string DefaultAccentColor = "#4F5F58";

        public static PetVisualInfo? Find(Type? type)
        {
            return type is not null && Pets.TryGetValue(type, out var visual)
                ? visual : null;
        }

        public static PetVisualInfo? FindByName(string typeName) =>
            Find(PetTypes.Find(typeName)?.ClrType);

        // Shared immutable brushes can safely be reused by WPF bindings.
        private static Brush ColorBrush(string color)
        {
            Brush brush = (Brush)new BrushConverter().ConvertFromString(color)!;
            brush.Freeze();
            return brush;
        }
    }
}
