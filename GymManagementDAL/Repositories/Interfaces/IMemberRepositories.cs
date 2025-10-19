using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    internal interface IMemberRepositories
    {
        //GETALL
        IEnumerable<Member> GetAll();

        //GET BY ID

        Member? GetById(int Id);

        //ADD
        int Add (Member member);

        //DELETE
        int Delete (int Id);
        //UPDATE
        int Update (Member member);
    }
}
