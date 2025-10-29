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
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Membership> GetAllMembershipsWithMemberAndPlan(Func<Membership, bool> predicate)
        {
            return _dbContext.Memberships.Include(X => X.plan).Include(X => X.Member).Where(predicate).ToList();
        }
    }
}

