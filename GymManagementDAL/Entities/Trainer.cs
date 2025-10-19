using GYMMANGMENTDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMMANGMENTDAL.Entities
{
    public class Trainer:GymUser
    {
      // HireDate == CreatedAt of BaseEntity
      public Specialties Specialties { get; set; }

        public ICollection<Session> TrainerSession { get; set; } = null!;
    }
}
