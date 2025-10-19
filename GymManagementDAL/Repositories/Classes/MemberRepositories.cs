using GymManagementDAL.Repositories.Interfaces;
using GYMMANGMENTDAL.Data.Contexts;
using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    internal class MemberRepositories : IMemberRepositories
    {
        private readonly GymDbContext _dbcontext;

        //ask clr to inject object from GymDbContext
        //DBCONTEXT OBJECT IS INJECTED , NOT CREATED MANUALLY
        public MemberRepositories (GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Member member)
        {
            _dbcontext.Members.Add(member);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var member = _dbcontext.Members.Find(Id);
            if(member is null) return 0;
            _dbcontext.Members.Remove(member);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Member> GetAll() => _dbcontext.Members.ToList();
        

        public Member? GetById(int Id) => _dbcontext.Members.Find(Id);
       

        public int Update(Member member)
        {
           _dbcontext.Members.Update(member);
            return _dbcontext.SaveChanges();
        }
    }
}
