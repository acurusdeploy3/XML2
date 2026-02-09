using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class Facility_Library_Arc
    {
        public string Name { get; set; }
        public string Primary_IP { get; set; }
        public string Secondary_IP { get; set; }
        public string Start_Time { get; set; }
        public string End_Time { get; set; }
        public string City { get; set; }
        public string Slot_Length { get; set; }
        public string Facility_NPI { get; set; }
        public string Taxonomy_Code { get; set; }
        public string Taxonomy_Description { get; set; }
        public string Facility_Fax { get; set; }
        public string Legal_Org { get; set; }
    }

    public class Facility_Library_ArcList
    {
        public Facility_Library_ArcList()
        {
            FacilityArcList = new List<Facility_Library_Arc>();
        }
        public List<Facility_Library_Arc> FacilityArcList { get; set; }
    }
}