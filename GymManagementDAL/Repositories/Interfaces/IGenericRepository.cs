using GYMMANGMENTDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Interfaces
{
    // 2BL MA 27OT AL NEW() FE AL CONDITION KAN MOMKEN AB3T Entity MN AL BaseEntity nfso 2w
    // mn GymUser W KAN HE2BLO 3ADI BS DA FE BUSSINES LOGIC BTA3I ANA MSH 3EZA 2BLO 3LSHAN ANA ASLN 3AMLHOM 
    // ABSTRACT CLASS W MSH HA7WLHOM 3ANDI KA TABLES ASLN 
    // FA 3LSHAN KDA ANA 7ATEET New() leeh 3lshan m3ndesh 7aga 2w condition aktbo direct emn3 al abstract class 2no etb3t hena
    // fa lma ha7ot new() *Constructor constraint* al abstract class m3ndosh *Constructor* 
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity , new()
    {
        TEntity? GetById(int Id);
        IEnumerable<TEntity> GetAll(Func<TEntity , bool>? Condition = null); // I can send parameter or not 
        void Add (TEntity entity);
        void Update (TEntity entity);
        void Delete (TEntity entity);
        bool Exists(Func<TEntity, bool> predicate);
    }
}
