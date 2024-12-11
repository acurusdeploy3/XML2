using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class CapellaScribeLookup
    {
        public string ProviderUserName { get; set; }
        public string ProviderID { get; set; }
        public string ScribeUserName { get; set; }
        public string ScribeID { get; set; }
        public string Legal_Org { get; set; }
    }

    public class CapellaScribeLookupList
    {
        public CapellaScribeLookupList()
        {
            CapellaScribeLookup = new List<CapellaScribeLookup>();
        }
        public List<CapellaScribeLookup> CapellaScribeLookup { get; set; }
    }
}
