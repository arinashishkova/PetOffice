
using PetOffice.Core.Models;
using PetOffice.Core.Persistence.Dto;

namespace PetOffice.Core.Persistence
{
    public static class WorldDtoMapper
    {
        public static WorldDto ToDto(IEnumerable<OfficePet> pets)
        {
            ArgumentNullException.ThrowIfNull(pets);

            WorldDto world = new();

            foreach (OfficePet pet in pets)
            {
                string repositoryName = pet.GetType().Name;
                world.Pets.Add(PetDtoMapper.ToDto(pet, repositoryName));
            }

            return world;
        }

        // Validate and restore all pets without modifying repositories.
        public static IReadOnlyList<OfficePet> RestorePets(WorldDto world)
        {
            ArgumentNullException.ThrowIfNull(world);

            if (world.Pets is null)
            {
                throw new InvalidDataException(
                    "World does not contain a pets collection.");
            }

            List<OfficePet> pets = new();
            HashSet<Guid> ids = new();

            foreach (PetDto dto in world.Pets)
            {
                if (dto is null)
                {
                    throw new InvalidDataException("Pet data is missing.");
                }

                if (!ids.Add(dto.Id))
                {
                    throw new InvalidDataException(
                        $"Duplicate pet ID: {dto.Id}");
                }

                OfficePet pet = PetDtoMapper.FromDto(dto);

                EnsureRepository(dto, pet.GetType().Name);

                pets.Add(pet);
            }

            return pets;
        }

        // Restore the world and distribute pets into typed collections.
        public static RestoredWorld FromDto(WorldDto world)
        {
            RestoredWorld result = new();

            foreach (OfficePet pet in RestorePets(world))
            {
                switch (pet)
                {
                    case CatManager cat:
                        result.Cats.Add(cat);
                        break;

                    case DogIntern dog:
                        result.Dogs.Add(dog);
                        break;

                    case HamsterIT hamster:
                        result.Hamsters.Add(hamster);
                        break;

                    case ParrotReceptionist parrot:
                        result.Parrots.Add(parrot);
                        break;

                    case RabbitAccountant rabbit:
                        result.Rabbits.Add(rabbit);
                        break;

                    case RaccoonBarista raccoon:
                        result.Raccoons.Add(raccoon);
                        break;

                    case OwlSysAdmin owl:
                        result.Owls.Add(owl);
                        break;

                    default:
                        throw new InvalidDataException(
                            $"Unsupported pet type: {pet.GetType().Name}");
                }
            }

            return result;
        }

        // Ensure that the persisted repository matches the pet type.
        private static void EnsureRepository(
            PetDto dto,
            string expectedRepository)
        {
            if (!string.Equals(
                dto.RepositoryName,
                expectedRepository,
                StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"Pet '{dto.Name}' belongs to an invalid repository.");
            }
        }
    }
}
