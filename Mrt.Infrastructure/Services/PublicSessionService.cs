using Microsoft.EntityFrameworkCore;
using Mrt.Application;
using Mrt.Domain.Entities;
using Mrt.Domain.Entities.Primitives;
using Mrt.Domain.Entities.Views;
using Mrt.Infrastructure.Data;

namespace Mrt.Infrastructure.Services
{
    internal class PublicSessionService : IPublicSessionService
    {
        private readonly MrtDbContext _context;

        public PublicSessionService(MrtDbContext context)
        {
            _context = context;
        }

        public async Task<Session?> FindSessionByIdAsync(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException("Id cannot be empty.", nameof(id));

            return await _context.Sessions
                .Include(s => s.Layout)
                .ThenInclude(l => l.Track)
                .Include(s => s.Grids)
                .Include(s => s.Results)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IReadOnlyCollection<SessionResultsLine>> GetSessionResultsGridAsync(Guid sessionId)
        {
            if (sessionId == Guid.Empty) throw new ArgumentException("Id cannot be empty.", nameof(sessionId));

            var session = await _context.Sessions
                .Include(s => s.Competitors)
                .ThenInclude(c => c.Members)
                .ThenInclude(m => m.Driver)
                .Include(s => s.Competitors)
                .ThenInclude(c => c.Team)
                .Include(s => s.Grids)
                .Include(s => s.Laps)
                .Include(s => s.Results)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) throw new InvalidOperationException("Session does not exist!");

            var lines = new List<SessionResultsLine>();
            foreach (var result in session.Results)
            {
                var competitor = session.Competitors.FirstOrDefault(c => c.CompetitorNumber == result.CompetitorNumber);
                var grid = session.Grids.FirstOrDefault(g => g.CompetitorNumber == result.CompetitorNumber);
                var laps = session.Laps.Where(l => l.CompetitorNumber == result.CompetitorNumber).ToList();
                var haveLaps = laps.Any();
                var line = new SessionResultsLine()
                {
                    Status = result.Status,
                    Position = result.Position,
                    CompetitorNumber = result.CompetitorNumber,
                    Drivers = competitor?.Members.Select(m => m.Driver).ToList() ?? [],
                    Team = competitor?.Team,
                    PositionChangeAmount = grid != null ? grid.GridPosition - result.Position : null,
                    GridPosition = grid?.GridPosition,
                    FastestLap = haveLaps ? new FastestLap(laps) : null,
                    AverageLap = haveLaps ? TimeSpan.FromMilliseconds(laps.Average(l => l.Laptime.TotalMilliseconds)) : null,
                    LapCount = haveLaps ? laps.Count() : null,
                    TotalTime = haveLaps ? TimeSpan.FromMilliseconds(laps.Sum(l => l.Laptime.TotalMilliseconds)) : null
                };
                lines.Add(line);
            }
            return lines.OrderBy(l => l.Position).ToList();

        }
    }
}
