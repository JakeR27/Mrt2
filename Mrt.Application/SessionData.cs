using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mrt.Domain.Entities;

namespace Mrt.Application
{
    public class SessionData
    {
        private List<Session> _sessions = [];

        public IReadOnlyCollection<Session> Sessions => _sessions.AsReadOnly();

        public void AddSession(Session session)
        {
            _sessions.Add(session);
        }
    }
}
