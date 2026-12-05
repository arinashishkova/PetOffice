
using PetOffice.Core.Models;

namespace PetOffice.Core.Interfaces
{
    // Provides common access to repositories of different pet types.
    public interface IPetRepository
    {
        event EventHandler<ReactionEventArgs>? ReactionOccurred;

        void Add(OfficePet pet);

        bool Remove(OfficePet pet);

        IEnumerable<OfficePet> GetAll();

        void ReplaceAll(IEnumerable<OfficePet> pets);

        string PerformCrazyAction(OfficePet pet);
    }
}
