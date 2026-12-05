using PetOffice.Core.Models;
using PetOffice.Core.Persistence.Dto;

namespace PetOffice.Core.Persistence
{
    public static class PetDtoMapper
    {
        public static PetDto ToDto(OfficePet pet, string repositoryName)
        {
            ArgumentNullException.ThrowIfNull(pet);

            if (string.IsNullOrWhiteSpace(repositoryName))
            {
                throw new ArgumentException("Repository name is required.", nameof(repositoryName));
            }

            return new PetDto
            {
                Id = pet.Id,
                Type = pet.GetType().Name,
                Name = pet.Name,
                GroupName = pet.GroupName,
                Energy = pet.Energy,
                TasksCompleted = pet.TasksCompleted,
                ReactionsCount = pet.ReactionsCount,
                RepositoryName = repositoryName
            };
        }

        public static OfficePet FromDto(PetDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (dto.Id == Guid.Empty)
            {
                throw new InvalidDataException("Pet ID is missing.");
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidDataException("Pet name is missing.");
            }

            if (string.IsNullOrWhiteSpace(dto.Type))
            {
                throw new InvalidDataException("Pet type is missing.");
            }

            if (string.IsNullOrWhiteSpace(dto.GroupName))
            {
                throw new InvalidDataException("Pet group name is missing.");
            }

            if (string.IsNullOrWhiteSpace(dto.RepositoryName))
            {
                throw new InvalidDataException("Repository name is missing.");
            }

            // Resolve the saved pet type using the central registry.
            PetTypeInfo petType = PetTypes.Find(dto.Type)
                ?? throw new InvalidDataException($"Unknown pet type: {dto.Type}");

            OfficePet pet = petType.Create(dto.Name);

            pet.RestoreState(
                dto.Id,
                dto.GroupName,
                dto.Energy,
                dto.TasksCompleted,
                dto.ReactionsCount);

            return pet;
        }
    }
}