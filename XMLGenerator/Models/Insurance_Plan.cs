using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{
    public class InsurancePlan
    {
        public string insurance_plan_id { get; set; }
        public string insurance_plan_name { get; set; }
        public string carrier_id { get; set; }
        public string active { get; set; }
    }
    public class InsuranceplanList
    {
        public InsuranceplanList()
        {
            InsurancePlan = new List<InsurancePlan>();
        }
        public List<InsurancePlan> InsurancePlan { get; set; }
    }
}
