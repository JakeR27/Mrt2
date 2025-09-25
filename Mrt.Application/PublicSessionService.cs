using Mrt.Domain.Entities;
using Mrt.Domain.Entities.Views;

namespace Mrt.Application
{
    public interface IPublicSessionService
    {
        public Task<Session?> FindSessionByIdAsync(Guid id);

        public Task<IReadOnlyCollection<SessionResultsLine>> GetSessionResultsGridAsync(Guid sessionId);
    }
}
