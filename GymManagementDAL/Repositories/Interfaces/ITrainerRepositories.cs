using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    internal interface ITrainerRepositories
    {
        //GETALL
        IEnumerable<Trainer> GetAll();

        //GET BY ID

        Trainer? GetById(int Id);

        //ADD
        int Add(Trainer trainer);

        //DELETE
        int Delete(Trainer trainer);
        //UPDATE
        int Update(Trainer trainer);
    }
}
