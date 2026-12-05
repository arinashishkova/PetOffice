
using PetOffice.Core.Interfaces;

namespace PetOffice.Core.Models
{
    // Manages all typed repositories and the current office world.
    public sealed class OfficeWorld
    {
        private readonly Dictionary<Type, IPetRepository> repositories;

        public event EventHandler<ReactionEventArgs>? ReactionOccurred;

        public OfficeWorld()
        {
            // Create one typed repository for each registered pet type.
            repositories = PetTypes.All.ToDictionary(
                type => type.ClrType,
                type => type.CreateRepository());

            // Forward repository reactions through a single event.
            foreach (IPetRepository repository in repositories.Values)
            {
                repository.ReactionOccurred += OnReactionOccurred;
            }
        }

        public OfficePet Add(string typeName, string name)
        {
            PetTypeInfo petType = PetTypes.Find(typeName)
                ?? throw new ArgumentException(
                    $"Unknown pet type: {typeName}",
                    nameof(typeName));

            OfficePet pet = petType.Create(name);

            GetRepository(pet.GetType()).Add(pet);

            return pet;
        }

        public bool Remove(OfficePet pet)
        {
            ArgumentNullException.ThrowIfNull(pet);

            return GetRepository(pet.GetType()).Remove(pet);
        }

        public string PerformCrazyAction(OfficePet pet)
        {
            ArgumentNullException.ThrowIfNull(pet);

            return GetRepository(pet.GetType())
                .PerformCrazyAction(pet);
        }

        public IEnumerable<OfficePet> GetAll()
        {
            return repositories.Values
                .SelectMany(repository => repository.GetAll());
        }

        // Replace the world without triggering welcome reactions.
        public void ReplaceAll(IEnumerable<OfficePet> pets)
        {
            ArgumentNullException.ThrowIfNull(pets);

            List<OfficePet> replacement = pets.ToList();

            // Validate repository availability before modifying the world.
            foreach (OfficePet pet in replacement)
            {
                ArgumentNullException.ThrowIfNull(pet);
                GetRepository(pet.GetType());
            }

            // Group restored pets by their concrete types.
            var groupedPets = replacement.ToLookup(
                pet => pet.GetType());

            foreach (var entry in repositories)
            {
                entry.Value.ReplaceAll(groupedPets[entry.Key]);
            }
        }

        private IPetRepository GetRepository(Type petType)
        {
            if (!repositories.TryGetValue(petType, out var repository))
            {
                throw new InvalidOperationException(
                    $"Repository not found for type: {petType.Name}");
            }

            return repository;
        }

        private void OnReactionOccurred(
            object? sender,
            ReactionEventArgs e)
        {
            ReactionOccurred?.Invoke(this, e);
        }
    }
}
