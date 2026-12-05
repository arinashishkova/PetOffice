
namespace PetOffice.Core.Models
{
    // Describes a supported pet type and its creation method.
    public sealed record PetTypeInfo(
        Type ClrType,
        Func<string, OfficePet> Create)
    {
        public string Name => ClrType.Name;

        public static PetTypeInfo Of<T>(Func<string, T> create)
            where T : OfficePet
        {
            return new PetTypeInfo(
                typeof(T),
                name => create(name));
        }
    }

    // Central registry of all supported pet types.
    public static class PetTypes
    {
        public static IReadOnlyList<PetTypeInfo> All { get; } =
            Array.AsReadOnly(new[]
            {
                PetTypeInfo.Of<CatManager>(name => new CatManager(name)),
                PetTypeInfo.Of<DogIntern>(name => new DogIntern(name)),
                PetTypeInfo.Of<HamsterIT>(name => new HamsterIT(name)),
                PetTypeInfo.Of<ParrotReceptionist>(name => new ParrotReceptionist(name)),
                PetTypeInfo.Of<RabbitAccountant>(name => new RabbitAccountant(name)),
                PetTypeInfo.Of<RaccoonBarista>(name => new RaccoonBarista(name)),
                PetTypeInfo.Of<OwlSysAdmin>(name => new OwlSysAdmin(name))
            });

        // Find a registered type by its persisted name.
        public static PetTypeInfo? Find(string typeName)
        {
            return All.FirstOrDefault(type =>
                string.Equals(
                    type.Name,
                    typeName,
                    StringComparison.Ordinal));
        }
    }
}
