using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{
    public class Doctype
    {
        public List<SubDoc> subDoc { get; set; }
        public string name { get; set; }
        public string Sort { get; set; }
        public string Default_Value { get; set; }
    }
    public class SubDoc
    {
        public string name { get; set; }
        public string Default_Value { get; set; }
    }
    public class doctypeList
    {
        public doctypeList()
        {
            DocType = new List<Doctype>();
        }
        public List<Doctype> DocType { get; set; }
    }
}
