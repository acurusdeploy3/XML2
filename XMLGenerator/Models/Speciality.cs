using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class Speciality
    {
        public string name { get; set; }
    }

    public class SpecialityList
    {
        public SpecialityList()
        {
            speciality = new List<Speciality>();
        }
        public List<Speciality> speciality { get; set; }
    }
}
