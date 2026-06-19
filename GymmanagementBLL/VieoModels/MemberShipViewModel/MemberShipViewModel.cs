using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymmanagementBLL.VieoModels.MemberShipViewModel
{
    public class MemberShipViewModel
    {
        public int Id { get; set; }
        public string MemberName { get; set; }=null!;
        public string PlanName { get; set; }=null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Staues { get; set; }=null!;
    }
}
