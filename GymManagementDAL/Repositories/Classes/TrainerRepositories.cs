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
    internal class TrainerRepositories :ITrainerRepositories
    {
        private readonly GymDbContext _dbcontext;

        public TrainerRepositories(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(Trainer trainer)
        {
            _dbcontext.Trainers.Add(trainer);
            return _dbcontext.SaveChanges();
        }

        public int Delete(Trainer trainer)
        {
            _dbcontext.Trainers.Remove(trainer);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Trainer> GetAll() => _dbcontext.Trainers.ToList();


        public Trainer? GetById(int Id) => _dbcontext.Trainers.Find(Id);


        public int Update(Trainer trainer)
        {
            _dbcontext.Trainers.Update(trainer);
            return _dbcontext.SaveChanges();
        }
    }
}
