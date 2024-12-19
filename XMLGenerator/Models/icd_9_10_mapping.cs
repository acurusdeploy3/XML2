using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class icd_9_10_mapping
    {
        public string icd_9 { get; set; }
        public string icd_choices { get; set; }
    }

    public class Icd910MappingList
    {
        public Icd910MappingList()
        {
            icd_9_10_mapping = new List<icd_9_10_mapping>();
        }
        public List<icd_9_10_mapping> icd_9_10_mapping { get; set; }
    }
}
