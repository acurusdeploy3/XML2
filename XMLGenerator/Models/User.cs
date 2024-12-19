using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator.Models
{
    public class User
    {
        public string User_Name { get; set; }
        public string Default_Facility { get; set; }
        public string Role { get; set; }
        public string Physician_Library_ID { get; set; }
        public string person_name { get; set; }
        public string Default_MyQ_Days { get; set; }
        public string Legal_Org { get; set; }
        public string Is_All_Facilities { get; set; }
    }
    public class userList
    {
        public userList()
        {
            User = new List<User>();
        }
        public List<User> User { get; set; }
    }

}
