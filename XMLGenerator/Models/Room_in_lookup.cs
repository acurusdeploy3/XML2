using System.Collections.Generic;

namespace XMLGenerator.Models
{
    public class ExamRoom
    {
        public string Name { get; set; }
        public string sortorder { get; set; }
    }

    public class Facility
    {
        public string name { get; set; }
        public List<ExamRoom> exam_room { get; set; }
    }

    public class ExamRoomList
    {
        public ExamRoomList()
        {
            facility = new List<Facility>();
        }
        public List<Facility> facility { get; set; }
    }
}
