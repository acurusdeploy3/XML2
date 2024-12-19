using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class LabLocation
    {
        public string id { get; set; }
        public string locationname { get; set; }
        public string labid { get; set; }
        public string city { get; set; }
        public string fax_no { get; set; }
    }

    public class LabLocationList
    {
        public LabLocationList()
        {
            LabLocation = new List<LabLocation>();
        }
        public List<LabLocation> LabLocation { get; set; }
    }
}
