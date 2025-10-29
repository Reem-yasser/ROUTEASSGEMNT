using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Data.Contexts;
using GYMMANGMENTDAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    // lma ktbt de GenericRepository<Session> da 3lshan m3dsh al immplementation bta3 al operation 2li already ana 3amllholm immplement fe GenericRepository
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory(Func<Session, bool>? condition = null)
        {
            if (condition is null)
                return _dbContext.Sessions.Include(X => X.Trainer)
                    .Include(X => X.Category)
                    .ToList();
            else
                return _dbContext.Sessions.Include(X => X.Trainer)
                    .Include(X => X.Category)
                    .Where(condition).ToList();
        }

        public int GetCountOfBookedSlots(int SessionId)
        {
            return _dbContext.MemberSessions.Count(x=>x.SessionId == SessionId);
        }

        public Session? GetSessionWithTrainerAndCategory(int SessionId)
        {
            return _dbContext.Sessions.Include(x => x.Trainer)
                                      .Include(x => x.Category)
                                      .FirstOrDefault(x=>x.Id == SessionId);
        }
    }
}
