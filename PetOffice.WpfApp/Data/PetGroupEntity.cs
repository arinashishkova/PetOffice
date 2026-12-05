namespace PetOffice.WpfApp.Data
{
    // Represents an office group stored in the database.
    public sealed class PetGroupEntity
    {
        public string Name { get; private set; }

        public PetGroupEntity(string name)
        {
            Name = name;
        }
    }
}