using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{    
    public class PhyAsstSpecificProtocol
    {       
        public List<Physician> Physician { get; set; }
        public string Physician_Assiatant_id { get; set; }
        public string Physician_Assiatant_value { get; set; }
    }
    public class Physician
    {
        public string id { get; set; }
        public string value { get; set; }
        public string rule { get; set; }
    }   
    public class PhyAsstSpecificProtocoList
    {
        public PhyAsstSpecificProtocoList()
        {
            PhyAsstSpecificProtocols = new List<PhyAsstSpecificProtocol>();
        }
        public List<PhyAsstSpecificProtocol> PhyAsstSpecificProtocols { get; set; }
    }
}
