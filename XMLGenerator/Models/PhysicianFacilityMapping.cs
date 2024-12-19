using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{
    public class PhysicianFacilityMapping
    {
        //public PhyList PhyList { get; set; }
        public List<facility> PhysicianFacility { get; set; }
        public List<physician> UnmappedPhysician { get; set; }        
        public List<PhysicianAssistant> PhysicianAssistant { get; set; }
    }    
   
    public class PhysicianAssistant
    {
        public string ID { get; set; }
        public string Physician_ID { get; set; }
        public string Default_Physician { get; set; }
        public string Facility_Name { get; set; }
    }
        
    public class facility
    {
        public List<physician> Physician { get; set; }        
        public string name { get; set; }
        
        public string defaultphysicianid { get; set; }
        public string Legal_Org { get; set; }
    }
    public class physician
    {
        public string prefix { get; set; }
        public string firstname { get; set; }
        public string middlename { get; set; }
        public string lastname { get; set; }
        public string suffix { get; set; }
        public string username { get; set; }
        public string ID { get; set; }
        public string status { get; set; }
        public string npi { get; set; }
        public string machine_technician_id { get; set; }
        public string Legal_Org { get; set; }
    }
}    

