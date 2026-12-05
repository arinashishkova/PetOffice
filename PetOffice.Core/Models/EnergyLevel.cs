
namespace PetOffice.Core.Models
{
    // Immutable value object representing a valid pet energy level.
    public readonly record struct EnergyLevel
    {
        public const int MinValue = 0;
        public const int MaxValue = 100;

        public int Value { get; }

        public EnergyLevel(int value)
        {
            if (value < MinValue || value > MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Energy must be between 0 and 100.");
            }

            Value = value;
        }
    }
}
