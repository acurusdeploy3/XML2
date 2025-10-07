using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{
    public class machine_technician
    {
        public string machine_technician_library_id { get; set; }
        public string machine_name { get; set; }
        public string Physician_Library_ID { get; set; }
        public string status { get; set; }
        public string Is_General_Queue_Appoinment { get; set; }
        public string Facility_Name { get; set; }
    }
    public class machine_technicianList
    {
        public machine_technicianList()
        {
            MachineTechnician = new List<machine_technician>();
        }
        public List<machine_technician> MachineTechnician { get; set; }
    }
}
