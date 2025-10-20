using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMMANGMENTDAL.Entities
{
    // StartDate - CreatedAt of BaseEntity
    public class Membership : BaseEntity
    {
        public DateTime EndDate { get; set; }

        //read only property
        public string Status
        {
            get 
            {
                if (EndDate >= DateTime.Now)
                    return "Expired";
                else
                    return "Active";
            }
        }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan plan { get; set; } = null!;
    }
}
