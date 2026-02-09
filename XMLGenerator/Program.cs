using System;

//using System.Data.DataSetExtension;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data;
using System.Xml;
using System.IO;
using XMLGenerator.Models;
using Newtonsoft.Json;

namespace XMLGenerator
{
    class MainClass
    {
        static void Main(string[] args)
        {
            Console.Title = "Generate Deployment Files";

        Menu:
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Config XML File List");
            //Console.WriteLine("\n1 -- User table\r\n\n2 -- Lab List\r\n\n3 -- Lab Location\r\n\n4 -- Master Vitals\r\n\n5 -- Physician POV\r\n\n6 -- Physician Address Details\r\n\n7 -- Questionarie Lookup\r\n\n8 -- Dynamic Screen\r\n\n9 -- Doctype\r\n\n10 -- Facility_name\r\n\n11 -- Room In lookup\r\n\n12 -- machine_technician\r\n\n13 -- Insurance Plan\r\n\n14 -- Physician Review Protocols\r\n\n15 -- Speciality\r\n\n16 -- ICD 9 To 10 Mapping -- Speciality\r\n\n17 -- Physician Facility mapping\r\n\n18 -- CapellaScribeLookupList\r\n\n19 -- AssessmentVitalsLookup\r\n\n20 -- Vaccine_Procedure_Mapping\r\n\n21 -- pqri\r\n\n22 -- User table -XSLT\r\n\n23 -- All User -XSLT\r\n\n24 -- Facility Library -XSLT\r\n\n25 -- Insurance Plan -XSLT\r\n\n26 -- Master Vitals -XSLT\r\n\n27 -- Physician Id -XSLT\r\n\n28 -- Physician Library -XSLT\r\n\n29 -- Physician Address Details -XSLT\r\n\n30 -- Procedure Code Library -XSLT\r\n\n31 -- Dynamic Screen -XSLT");
            Console.WriteLine("\n1 -- User table\r\n\n2 -- Lab List\r\n\n3 -- Lab Location\r\n\n4 -- Master Vitals\r\n\n5 -- Physician POV\r\n\n6 -- Physician Address Details\r\n\n7 -- Questionarie Lookup\r\n\n8 -- Dynamic Screen\r\n\n9 -- Doctype\r\n\n10 -- Facility_name\r\n\n11 -- Room In lookup\r\n\n12 -- machine_technician\r\n\n13 -- Insurance Plan\r\n\n14 -- Physician Review Protocols\r\n\n15 -- Speciality\r\n\n16 -- ICD 9 To 10 Mapping -- Speciality\r\n\n17 -- Physician Facility mapping\r\n\n18 -- CapellaScribeLookupList\r\n\n19 -- AssessmentVitalsLookup\r\n\n20 -- User table -XSLT\r\n\n21 -- All User -XSLT\r\n\n22 -- Facility Library -XSLT\r\n\n23 -- Insurance Plan -XSLT\r\n\n24 -- Physician Id -XSLT\r\n\n25 -- Physician Address Details -XSLT\r\n\n26 -- Vitals Height -XSLT\r\n\n27 -- Facility Library Arc -XSLT");
            int choice = -1;
            while (choice != 0)
            {

                choice = Convert.ToInt32(Console.ReadLine());

                switch_method(choice);
            }



            Console.Read();
            goto Menu;
        }


        //public static void switch_method(int choice)
        //{
        //    DBConnector dbInstance = new DBConnector();
        //    switch (choice)
        //    {

        //        #region "User table"
        //        case 1:
        //            {
        //                string stest = "85";
        //                ulong testu = Convert.ToUInt64(stest);

        //                Console.WriteLine("Reading-User table data");
        //                DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities from user where status='A'");
        //                Console.WriteLine("Processsing-User table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<UserList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<User User_Name=""" + item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_Facility=""" + item["Default_Facility"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Role=""" + item["Role"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" person_name=""" + item["person_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_MyQ_Days=""" + item["Default_MyQ_Days"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Is_All_Facilities=""" + item["Is_All_Facilities"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</UserList>");
        //                dbInstance.CreateFile(sbr, @"User.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("User.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<User User_Name="RAJESH" Default_Facility="1904 N OG AVE" Physician_Library_ID="0" Role="Front Office" person_name="Rajesh" />

        //                break;
        //            }
        //        #endregion

        //        #region "lablist table"


        //        case 2:
        //            {
        //                Console.WriteLine("Reading-labList table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Lab_ID,Lab_Name,Lab_Type,Sort_order FROM `lab`;");
        //                Console.WriteLine("Processsing-lab table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<LabList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<Lab id=""" + item["Lab_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" name=""" + item["Lab_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" type=""" + item["Lab_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" sort_order=""" + item["Sort_order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"  />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</LabList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"LabList.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("LabList.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />
        //                //					<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />

        //                break;
        //            }
        //        #endregion

        //        #region "lab location table"
        //        case 3:
        //            {
        //                Console.WriteLine("Reading-lab location table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Lab_location_Id,Location_name,Lab_Id,City,Fax_No FROM `lab_location`;");
        //                Console.WriteLine("Processsing-lab table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<LabLocationList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<LabLocation id=""" + item["Lab_location_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" locationname=""" + item["Location_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" labid=""" + item["Lab_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" city=""" + item["City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" fax_no=""" + item["Fax_No"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"/>\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</LabLocationList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"LabLocationList.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("LabLocationList.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />

        //                break;
        //            }

        //        #endregion

        //        #region "Master Vitals table"


        //        case 4:
        //            {
        //                Console.WriteLine("Reading-Master Vitals table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT master_vitals_Id,Vital_Name,Vital_Unit,Vital_Type,Sort_Order FROM `master_vitals`;");
        //                Console.WriteLine("Processsing-Master Vitals table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<MasterVitalsList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<MasterVitals Id=""" + item["master_vitals_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Vital_Name=""" + item["Vital_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Vital_Unit=""" + item["Vital_Unit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Vital_Type=""" + item["Vital_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Sort_Order=""" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"/>\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</MasterVitalsList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Master_Vitals.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Master_Vitals.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<MasterVitals Id="1" Vital_Name="Height" Vital_Unit="Ft Inch" Vital_Type="Standard" Sort_Order="2" />

        //                break;

        //            }
        //        #endregion

        //        #region "Physician POV table"


        //        case 5:
        //            {
        //                Console.WriteLine("Reading-Physician POV table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT  Physician_ID, Purpose_of_Visit, Duration, Sort_Order, Default_Value, Description,Legal_Org FROM physician_pov");
        //                Console.WriteLine("Processsing-Physician POV table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhyList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<P" + item["Physician_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        " Purpose_of_Visit=\"" + item["Purpose_of_Visit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Duration=""" + item["Duration"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Sort_Order=""" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Description=""" + item["Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_Value=""" + item["Default_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"/>\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</PhyList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Physician_POV.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Physician_POV.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<P100 Purpose_of_Visit="Ancillary visit" Duration="10" Sort_Order="1" Description="X-ray, ECG, Echo, Ultrasound visit" Default_Value="Established patient"/>

        //                break;

        //            }
        //        #endregion

        //        #region "Physician Address"
        //        case 6:
        //            {
        //                //comment by saravanan
        //                //Console.WriteLine("Reading-Physician Address table data");
        //                //DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id) group by pl.Physician_Library_ID");
        //                //Console.WriteLine("Processsing-Physician Address table data");
        //                //StringBuilder sbr = new StringBuilder();
        //                //sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhysicianAddress>" + "\r\n");
        //                ////string tempSpec;
        //                //foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                //{

        //                //    sbr.Append(@"<p" + item["Physician_Library_ID"] + " Physician_Address1=\"" + item["Physician_Address1"] + "\"" + @" Physician_Address2=""" + item["Physician_Address2"] + "\"" + @" Physician_City=""" + item["Physician_City"] + "\"" + @" Physician_State=""" + item["Physician_State"] + "\"" + @" Physician_Zip=""" + item["Physician_Zip"] + "\"" + @" Physician_Telephone=""" + item["Physician_Telephone"] + "\"" + @" Physician_Fax=""" + item["Physician_Fax"] + "\"" + @" Specialties=""" + item["Specialties"] + "\"" + @" Physician_NPI=""" + item["Physician_NPI"] + "\"" + @" Physician_EMail=""" + item["Physician_EMail"] + "\"" + @" Physician_prefix=""" + item["Physician_prefix"] + "\"" + @" Physician_First_Name=""" + item["Physician_First_Name"] + "\"" + @" Physician_Last_Name=""" + item["Physician_Last_Name"] + "\"" + @" Physician_Type=""" + item["Physician_Type"] + "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"] + "\" />\r\n");
        //                //}

        //                //sbr.Append("\r\n" + @"</PhysicianAddress>");
        //                //sbr.Replace(@"&", "&amp;");
        //                //dbInstance.CreateFile(sbr, @"PhysicianAddressDetails.xml");
        //                //Console.ForegroundColor = ConsoleColor.Red;
        //                //Console.WriteLine("PhysicianAddressDetails.xml Exported");
        //                //Console.ForegroundColor = ConsoleColor.White;

        //                //Modified bY Saravanan.

        //                Console.WriteLine("Reading-Physician Address table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id)  left join map_facility_physician m on (pl.Physician_Library_ID= m.Physician_ID) where pl.category not in ('NON CAPELLA USER','NON CAPELLA USER(Physician)','ORGANIZATION')  group by pl.Physician_Library_ID");
        //                Console.WriteLine("Processsing-Physician Address table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<PhysicianAddress>" + "\n");
        //                //string tempSpec;
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<p" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        " Physician_Address1=\"" + item["Physician_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Address2=""" + item["Physician_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_City=""" + item["Physician_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_State=""" + item["Physician_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Zip=""" + item["Physician_Zip"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Telephone=""" + item["Physician_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Fax=""" + item["Physician_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Specialties=""" + item["Specialties"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_NPI=""" + item["Physician_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_EMail=""" + item["Physician_EMail"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_prefix=""" + item["Physician_prefix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_First_Name=""" + item["Physician_First_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Last_Name=""" + item["Physician_Last_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Type=""" + item["Physician_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Facility_Name=""" + item["Facility_Name"].ToString().ToUpper().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Company=""" + item["Company"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Category=""" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Middle_Name=""" + item["Physician_Middle_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Suffix=""" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\n");
        //                }

        //                sbr.Append("\n" + @"</PhysicianAddress>");
        //                // sbr;
        //                dbInstance.CreateFile(sbr, @"PhysicianAddressDetails.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("PhysicianAddressDetails.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;

        //                break;

        //            }
        //        #endregion

        //        #region "Questionarie Lookup"
        //        case 7:
        //            {
        //                Console.WriteLine("Reading-Questionarielookup table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT User_Name,Questionnaire_Category,is_ros_type FROM `questionnaire_lookup` group by user_name,Questionnaire_Category;");
        //                Console.WriteLine("Processsing-Questionarielookup table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<questionnairelookuplist>" + "\r\n");
        //                string tempSpec = string.Empty;
        //                string category = string.Empty;
        //                int k = dsReturn.Tables[0].Rows.Count;
        //                int i = 0;
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    i++;
        //                    if (tempSpec == string.Empty || tempSpec == item["User_Name"].ToString())
        //                    {
        //                        tempSpec = item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;");
        //                        category += item["Questionnaire_Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "|" + item["is_ros_type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + ",";
        //                    }
        //                    else
        //                    {
        //                        //category.Remove(category.LastIndexOf(",") - 2);
        //                        sbr.Append(@"<questionnaire" + " user_name=\"" + tempSpec + "\"" + @" Questionnaire_category=""" + category.Remove(category.LastIndexOf(",")) + "\" />\r\n");
        //                        category = string.Empty;
        //                        tempSpec = string.Empty;
        //                        tempSpec = item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;");
        //                        category += item["Questionnaire_Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "|" + item["is_ros_type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + ",";

        //                    }
        //                    if (k == i)
        //                    {
        //                        sbr.Append(@"<questionnaire" + " user_name=\"" + tempSpec + "\"" + @" Questionnaire_category=""" + category.Remove(category.LastIndexOf(",")) + "\" />\r\n");
        //                        category = string.Empty;
        //                        tempSpec = string.Empty;
        //                    }
        //                }
        //                sbr.Append("\r\n" + @"</questionnairelookuplist>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"QuestionnaireTab_Lookup.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("QuestionnaireTab_Lookup.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<P100 Purpose_of_Visit="Ancillary visit" Duration="10" Sort_Order="1" Description="X-ray, ECG, Echo, Ultrasound visit" Default_Value="Established patient"/>

        //                break;


        //            }
        //        #endregion

        //        #region "Dynamic Lookup"

        //        case 8:
        //            {
        //                Console.WriteLine("Reading-Dynamic_Screen table data");
        //                DataSet dsReturn = dbInstance.ReadData("select Dynamic_Screen_ID,SCN_ID,Master_Vitals_ID,Control_Name,Control_Type,Display_Text,LookUp_Field,Table_Name,Column_Name,Mandatory,Minimum_Value,Maximum_Value,Column_Span,Is_Editable,LookUp_Method,Utility_Method,Parent_Control_ID,Maximum_Length,Allow_Decimal,Sort_Order,Control_Content_Type,Loinc_Identifier,Acurus_Result_Code,Acurus_Result_Description,Is_Flow_Sheet_Required,Control_Name_Thin_Client,Column_Span_Thin_Client,LookUp_Method_Thin_Client,Snomed_Code,Is_Macra_Field from dynamic_screen ");
        //                Console.WriteLine("Processsing-Dynamic_Screen table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<DynamicScreenList>" + "\r\n");

        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<DynamicScreen" + " Dynamic_Screen_ID=\"" + item["Dynamic_Screen_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Screen_ID=\"" + item["SCN_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Master_Vitals_ID=\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Control_Name=\"" + item["Control_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Control_Type=\"" + item["Control_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Display_Text=\"" + item["Display_Text"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LookUp_Field=\"" + item["LookUp_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Table_Name=\"" + item["Table_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Column_Name=\"" + item["Column_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Mandatory=\"" + item["Mandatory"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Minimum_Value=\"" + item["Minimum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Maximum_Value=\"" + item["Maximum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Column_Span=\"" + item["Column_Span"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Editable=\"" + item["Is_Editable"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LookUp_Method=\"" + item["LookUp_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Utility_Method=\"" + item["Utility_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Parent_Control_ID=\"" + item["Parent_Control_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Maximum_Length=\"" + item["Maximum_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Allow_Decimal=\"" + item["Allow_Decimal"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order=\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Control_Content_Type=\"" + item["Control_Content_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Loinc_Identifier=\"" + item["Loinc_Identifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Acurus_Result_Code=\"" + item["Acurus_Result_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Acurus_Result_Description=\"" + item["Acurus_Result_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Flow_Sheet_Required=\"" + item["Is_Flow_Sheet_Required"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Control_Name_Thin_Client=\"" + item["Control_Name_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Column_Span_Thin_Client=\"" + item["Column_Span_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LookUp_Method_Thin_Client=\"" + item["LookUp_Method_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Snomed_Code=\"" + item["Snomed_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Macra_Field=\"" + item["Is_Macra_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + "/>" + "\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</DynamicScreenList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Dynamic_Screen.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Dynamic_Screen.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                //<DynamicScreen Dynamic_Screen_ID="707" Screen_ID="2000" Master_Vitals_ID="124" Control_Name="Urobilinogen statusRemove" Control_Type="StatusLabel" Display_Text="" LookUp_Field="No" Table_Name="" Column_Name="" Mandatory="" Minimum_Value="" Maximum_Value="" Column_Span="128" Is_Editable="" LookUp_Method="" Utility_Method="" 
        //                //Parent_Control_ID="0" Maximum_Length="0" Allow_Decimal="N" Sort_Order="590" Control_Content_Type="" Loinc_Identifier="" Acurus_Result_Code="" Acurus_Result_Description="" Is_Flow_Sheet_Required="N" Control_Name_Thin_Client="UrobilinogenstatusRemove" Column_Span_Thin_Client="128" LookUp_Method_Thin_Client="" />

        //                break;
        //            }

        //        #endregion

        //        #region DocType
        //        case 9:
        //            {
        //                Console.WriteLine("Reading-DocType table data");
        //                DataSet dsReturn = dbInstance.ReadData("select value,Sort_Order,Default_Value from static_lookup where Field_Name='document type' order by sort_order");
        //                Console.WriteLine("Processsing-DocType table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<Root>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<DocElement name=" + "\"" + item["value"].ToString() + "\"" + " Sort=" + "\"" + item["Sort_Order"].ToString() + "\"" + " Default_Value=" + "\"" + item["Default_Value"].ToString() + "\"" + ">\r\n");
        //                    DataSet dsSubReturn = dbInstance.ReadData("select value,Default_Value from static_lookup where Field_Name='" + item["value"].ToString() + "' order by sort_order");


        //                    foreach (DataRow Value in dsSubReturn.Tables[0].Rows)
        //                    {
        //                        sbr.Append(@"<subDoc name=" + "\"" + Value["value"].ToString() + "\"" + " Default_Value=" + "\"" + Value["Default_Value"].ToString() + "\"" + ">");
        //                        sbr.Append(@"</subDoc >" + "\r\n");
        //                    }
        //                    sbr.Append(@"</DocElement >" + "\r\n");
        //                }

        //                sbr.Append("\r\n" + @"</Root>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Doctype.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Doctype.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;

        //                break;
        //            }

        //        #endregion

        //        #region Facility Library
        //        case 10:
        //            {
        //                Console.WriteLine("Reading-Facility_Library table data");
        //                DataSet dsReturn = dbInstance.ReadData("select facility_name,start_time,end_time,facility_city,slot_length,facility_npi,Taxonomy_Code,Taxonomy_Description,Facility_Fax,Legal_Org from facility_library");
        //                Console.WriteLine("Processsing-Facility_Library table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<FacilityList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<Facility Name =" + "\"" + item["facility_name"].ToString() + "\"" + " Primary_IP =" + "\"" + "\"" + " Secondary_IP=" + "\"" + "\"" + " Start_Time=" + "\"" + item["start_time"] + "\"" + " End_Time=" + "\"" + item["end_time"] + "\"" + " City=" + "\"" + item["facility_city"] + "\"" + " Slot_Length=" + "\"" + item["slot_length"] + "\"" + " Facility_NPI=" + "\"" + item["facility_npi"] + "\"" + " Taxonomy_Code=" + "\"" + item["Taxonomy_Code"] + "\"" + " Taxonomy_Description=" + "\"" + item["Taxonomy_Description"] + "\"" + " Facility_Fax=" + "\"" + item["Facility_Fax"] + "\"" + " Legal_Org=" + "\"" + item["Legal_Org"] + "\"" + "/>" + "\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</FacilityList>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Facility_Library.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Facility_Library.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;

        //                break;
        //            }
        //        #endregion

        //        #region Room In lookup
        //        case 11:
        //            {
        //                Console.WriteLine("Reading-Room In lookup table data");
        //                DataSet dsReturn = dbInstance.ReadData("select * from room_in_lookup");
        //                Console.WriteLine("Processsing-Room In lookup  table data");
        //                StringBuilder sbr = new StringBuilder();
        //                List<DataTable> list;
        //                list = (from myRow in dsReturn.Tables[0].AsEnumerable()
        //                            //where myRow.Field<string>("Category") == "General With Specialty"
        //                        group myRow by myRow.Field<string>("facility_name")
        //                            into g
        //                        select g.CopyToDataTable<DataRow>()).ToList<DataTable>();

        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<root>" + "\r\n");
        //                for (int i = 0; i < list.Count; i++)
        //                {
        //                    //sbr.Append (@"<Facility Name ="+"\""+item ["facility_name"]+"\"" +" Primary_IP ="+"\""+"\""+" Secondary_IP="+"\""+"\""+" Start_Time="+"\""+item ["start_time"]+ "\""+" End_Time="+"\""+item ["end_time"] +"\""+ " City="+"\""+item ["facility_city"]+"\"" + " Slot_Length="+"\""+item ["slot_length"]+"\"" + "/>"+"\r\n");
        //                    //						var list3 = list[i].AsEnumerable().Select(row => new
        //                    //							{
        //                    //								room_Name = row.Field<string>("Exam_room"),
        //                    //								//sort_order= row.Field<Int16>("sort_order")
        //                    //
        //                    //							}).ToList();
        //                    string facility = list[i].Rows[0].ItemArray[1].ToString();
        //                    sbr.Append(@"<facility name=" + "\"" + facility + "\"" + ">\r\n");
        //                    for (int j = 0; j < list[i].Rows.Count; j++)
        //                    {

        //                        sbr.Append(@"<exam_room Name=" + "\"" + list[i].Rows[j].ItemArray[2].ToString() + "\"" + " sortorder=" + "\"" + list[i].Rows[j].ItemArray[9].ToString() + "\"" + "/>\r\n");
        //                    }
        //                    sbr.Append(@"</facility>" + "\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</root>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"room_in_lookup.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Room_in_lookup.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;

        //                break;
        //            }


        //        #endregion

        //        #region "Machine Technician"
        //        case 12:
        //            {
        //                Console.WriteLine("machine technician table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Machine_Technician_Library_ID, Machine_Name, Physician_Library_ID, Status FROM `machine_technician_library`;");
        //                Console.WriteLine("Processsing-machine technician table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<MachineTechnician>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<MachineTechnician" + item["Machine_Technician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        " machine_technician_library_id=\"" + item["Machine_Technician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" machine_name=""" + item["Machine_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" status=""" + item["Status"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</MachineTechnician>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"machine_technician.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("machine_technician.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Insurance Plan"
        //        case 13:
        //            {
        //                Console.WriteLine("Insurance Plan data");
        //                DataSet dsReturn = dbInstance.ReadData("select insurance_plan_id,insurance_plan_name,carrier_id,active from insurance_plan ;");
        //                Console.WriteLine("Processsing-Insurance Plan table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<InsurancePlanList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<insuranceplan" + " " + " insurance_plan_id=\"" + item["insurance_plan_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" insurance_plan_name=""" + item["insurance_plan_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" carrier_id=""" + item["carrier_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" active=""" + item["active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</InsurancePlanList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Insurance_Plan.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Insurance_Plan.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Physician Review Protocols"
        //        case 14:
        //            {
        //                Console.WriteLine("Physician Review Protocols");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT p.phy_asst_user_name as phy_asst_user_name ,p.Provider_User_Name as Provider_User_Name,p.Rule as Rule,u.Physician_Library_ID as Physician_Library_ID,u.Person_Name as Person_Name FROM provider_review_rule_master p left join user u on (u.user_name =p.phy_asst_user_name)  group by  p.phy_asst_user_name;");
        //                //DataSet dsReturn = dbInstance.ReadData("SELECT p.phy_asst_user_name as phy_asst_user_name ,p.Provider_User_Name as Provider_User_Name,p.Rule as Rule,u.Physician_Library_ID as Physician_Library_ID,u.Person_Name as Person_Name FROM provider_review_rule_master p left join user u on (u.user_name =p.phy_asst_user_name)  group by  p.phy_asst_user_name,p.Provider_User_Name;");
        //                Console.WriteLine("Physician Review Protocols data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhyAsstSpecificProtocolsList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<PhyAsstSpecificProtocol id=""" + item["Physician_Library_ID"] + "\"" + @" value=""" + item["Person_Name"] + "\" >\r\n");
        //                    DataSet dsPhysicianReturn = dbInstance.ReadData("select Physician_Library_ID as PhysicianLibraryID,Person_Name as PersonName from user where user_name='" + item["Provider_User_Name"] + "';");
        //                    sbr.Append(@"<PhysicianList>" + "\r\n");
        //                    foreach (DataRow item2 in dsPhysicianReturn.Tables[0].Rows)
        //                    {
        //                        sbr.Append(@"<Physician id=""" + item2["PhysicianLibraryID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                            "\"" + @" value=""" + item2["PersonName"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                            "\"" + @" rule=""" + item["Rule"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                            "\" />\r\n");
        //                    }
        //                    sbr.Append(@"</PhysicianList>" + "\r\n");
        //                    sbr.Append(@"</PhyAsstSpecificProtocol>" + "\r\n");
        //                }
        //                sbr.Append(@"</PhyAsstSpecificProtocolsList>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"PhysicianReviewProtocols.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("PhysicianReviewProtocols.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Speciality"
        //        case 15:
        //            {
        //                Console.WriteLine("Speciality Protocols");
        //                DataSet dsReturn = dbInstance.ReadData("select ucase(specialty) as specialty from physician_specialty where specialty <>'' group by specialty order by Specialty;");
        //                Console.WriteLine("Speciality data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<specialitylist>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<speciality name=""" + item["specialty"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\r\n");

        //                    // sbr.Append(@"</speciality>" + "\r\n");
        //                }
        //                sbr.Append(@"</specialitylist>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"Speciality.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Speciality.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "ICD 9 To 10 Mapping"
        //        case 16:
        //            {
        //                Console.WriteLine("ICD 9 To 10 Mapping");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT ICD_9,concat(group_concat( concat('-',ICD_10,'-',Mapping_rule,'-',ICD_10_description) separator '|,'),'|') as icd_choices FROM `icd_9_10_mapping` where mapping_rule =10000 group by icd_9 ;");
        //                Console.WriteLine("ICD 9 To 10 Mapping data Progress...");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<icd_9_10_mappinglist>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<icd_9_10_mapping icd_9=""" + item["ICD_9"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" icd_choices=""" + item["icd_choices"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\r\n");
        //                }
        //                sbr.Append(@"</icd_9_10_mappinglist>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"icd_9_10_mapping.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("icd_9_10_mapping.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Physician Facility Mapping"
        //        case 17:
        //            {
        //                Console.WriteLine("Physician Facility Mapping");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Facility_Name,group_concat(Physician_ID) as phyid FROM `map_default_fac_phy` group by Facility_Name");
        //                Console.WriteLine("Processsing-Physician Facility Mapping ....");
        //                StringBuilder sbr = new StringBuilder();
        //                //List<DataTable> list;                    

        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<ROOT>" + "\r\n" + "<PhyList>" + "\r\n");
        //                for (int i = 0; i < dsReturn.Tables[0].Rows.Count; i++)
        //                {

        //                    //sbr.Append(@"<Facility name=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "\"" + " default-physician-id=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("phyid").ToString() + "\"" + ">\r\n");

        //                    DataSet dsphy = dbInstance.ReadData("SELECT p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,m.physician_id as ID,m.status as status,m.Legal_Org as legalorg,p.Physician_NPI as npi,if(t.Machine_Technician_Library_ID is null,'0',Machine_Technician_Library_ID) as machine_technician_id,m.Facility_name FROM `map_facility_physician` m left join physician_library p on (m.physician_id =p.physician_library_id) left join user u on (m.physician_id = u.physician_library_id) left join machine_technician_library t on (m.physician_id =t.physician_library_id  and t.facility_name=m.facility_name)  where m.facility_name ='" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "' and  m.status ='Y' and u.status='A' ;");
        //                    if (dsphy.Tables[0].Rows.Count > 0)
        //                    {
        //                        sbr.Append(@"<Facility name=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "\"" + " default-physician-id=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("phyid").ToString() + "\"" + " Legal_Org=" + "\"" + dsphy.Tables[0].Rows[0].Field<string>("legalorg").ToString() + "\"" + ">\r\n");

        //                        for (int j = 0; j < dsphy.Tables[0].Rows.Count; j++)
        //                        {

        //                            sbr.Append(@"<Physician prefix=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("prefix") + "\"" + " firstname=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("firstname") + "\"" + " middlename=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("middlename") + "\"" + " lastname=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("lastname") + "\"" + " suffix=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("suffix") + "\"" + " username=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("username") + "\"" + " ID=" + "\"" + dsphy.Tables[0].Rows[j].ItemArray[6] + "\"" + " status=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("status").ToString() + "\"" + " npi=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("npi") + "\"" + " machine_technician_id=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("machine_technician_id").ToString() + "\"" + " Legal_Org=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("legalorg").ToString() + "\"" + "/>\r\n");
        //                        }
        //                        sbr.Append(@"</Facility>" + "\r\n");
        //                    }
        //                }
        //                DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,p.physician_library_id as ID,'Y' as status,p.Physician_NPI as npi from physician_library p left join user u on (p.physician_library_id = u.physician_library_id) where p.physician_library_id not in (select physician_id from map_facility_physician ) ;");
        //                //DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,u.physician_library_id as ID,u.status as status,p.Physician_NPI as npi from physician_library p left join user u on (p.physician_library_id = u.physician_library_id) where p.physician_library_id not in (select physician_id from map_physician_phy_assistant where physician_id) and u.status='A';");
        //                sbr.Append(@"</PhyList>" + "\r\n");
        //                sbr.Append(@"<UnMappedPhyList>" + "\r\n");
        //                for (int j = 0; j < dsunmapped.Tables[0].Rows.Count; j++)
        //                {
        //                    sbr.Append(@"<Physician prefix=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("prefix") + "\"" + " firstname=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("firstname") + "\"" + " middlename=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("middlename") + "\"" + " lastname=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("lastname") + "\"" + " suffix=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("suffix") + "\"" + " username=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("username") + "\"" + " ID=" + "\"" + dsunmapped.Tables[0].Rows[j].ItemArray[6] + "\"" + " status=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("status").ToString() + "\"" + " npi=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("npi") + "\"" + "/>\r\n");
        //                }
        //                sbr.Append(@"</UnMappedPhyList>" + "\r\n");

        //                DataSet dsPhyAsstList = dbInstance.ReadData("SELECT  Physician_Asst_ID,Physician_ID,Default_Physician,Facility_Name FROM `map_physician_phy_assistant` where Status ='A';");
        //                sbr.Append(@"<PhyAsstList>" + "\r\n");
        //                for (int i = 0; i < dsPhyAsstList.Tables[0].Rows.Count; i++)
        //                {
        //                    sbr.Append(@"<PhysicianAssistant ID=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[0] + "\"" + " Physician_ID=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[1] + "\"" + " Default_Physician=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[2] + "\"" + " Facility_Name=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[3] + "\"" + "/>\r\n");
        //                }
        //                sbr.Append(@"</PhyAsstList>" + "\r\n");

        //                sbr.Append("\r\n" + @"</ROOT>");
        //                sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFile(sbr, @"PhysicianFacilityMapping.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("PhysicianFacilityMapping.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }

        //        #endregion

        //        #region "CapellaScribeLookupList"
        //        case 18:
        //            {
        //                Console.WriteLine("Reading-capella_scribe_lookup table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Provider_User_Name, Provider_ID, Scribe_User_Name, Scribe_ID, Legal_Org FROM capella_scribe_lookup");
        //                Console.WriteLine("Processsing-capella_scribe_lookup table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<CapellaScribeLookupList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<CapellaScribeLookup ProviderUserName=" + "\"" + item["Provider_User_Name"] + "\"" + " ProviderID=" + "\"" + item["Provider_ID"] + "\"" + " ScribeUserName=" + "\"" + item["Scribe_User_Name"] + "\"" + " ScribeID=" + "\"" + item["Scribe_ID"] + "\"" + " Legal_Org=" + "\"" + item["Legal_Org"] + "\"" + "/>\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</CapellaScribeLookupList>");
        //                dbInstance.CreateFile(sbr, @"CapellaScribeLookupList.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("CapellaScribeLookupList.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "AssessmentVitalsLookup"
        //        case 19:
        //            {
        //                Console.WriteLine("Reading-Assessment_vitals_lookup table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT Assessment_Vitals_Lookup_ID, Field_Name, Description, Value, ICD, Sort_Order, ICD_10, ICD_10_Description, Entity_Name, Hirarrchy, Is_Current_Encounter, Is_Current_Encounter, Is_Mutually_Exclusive, Is_Macra_Field FROM assessment_vitals_lookup");
        //                Console.WriteLine("Processsing-Assessment_vitals_lookup data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<Assessment_vitals_lookupList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<Assessment_vitals_lookup Id=" + "\"" + item["Assessment_Vitals_Lookup_ID"] + "\"" + " Field_Name=" + "\"" + item["Field_Name"] + "\"" + " Description=" + "\"" + item["Description"] + "\"" + " Value=" + "\"" + item["Value"] + "\"" + " ICD=" + "\"" + item["ICD"] + "\"" + " Sort_Order=" + "\"" + item["Sort_Order"] + "\"" + " ICD_10=" + "\"" + item["ICD_10"] + "\"" + " ICD_10_Description=" + "\"" + item["ICD_10_Description"] + "\"" + " Entity_Name=" + "\"" + item["Entity_Name"] + "\"" + " Hirarrchy=" + "\"" + item["Hirarrchy"] + "\"" + " Is_Current_Encounter=" + "\"" + item["Is_Current_Encounter"] + "\"" + " Is_Mutually_Exclusive=" + "\"" + item["Is_Mutually_Exclusive"] + "\"" + " Is_Macra_Field=" + "\"" + item["Is_Macra_Field"] + "\"" + "/>\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</Assessment_vitals_lookupList>");
        //                dbInstance.CreateFile(sbr, @"AssessmentVitalsLookup.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("AssessmentVitalsLookup.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Vaccine_Procedure_Mapping"
        //        case 20:
        //            {
        //                Console.WriteLine("Reading-Vaccine_Procedure_Mapping table data");
        //                DataSet dsReturn = dbInstance.ReadData("select group_concat(Vaccine_Procedure_Code) as Vaccine_code,Admin_Procedure_Code,Modifier from vaccine_admin_procedure_mapping group by Admin_Procedure_Code");
        //                Console.WriteLine("Processsing-Vaccine_Procedure_Mapping data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<Vaccine_Procedure_MappingList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<Vaccine_Procedure_Mapping Vaccine_Procedure_Code=" + "\"" + item["Vaccine_code"] + "\"" + " Admin_Procedure_Code=" + "\"" + item["Admin_Procedure_Code"] + "\"" + " Modifier=" + "\"" + item["Modifier"] + "\"" + " />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</Vaccine_Procedure_MappingList>");
        //                dbInstance.CreateFile(sbr, @"Vaccine_Procedure_Mapping.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Vaccine_Procedure_Mapping.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "pqri"
        //        case 21:
        //            {
        //                Console.WriteLine("Reading-pqri table data");
        //                DataSet dsReturn = dbInstance.ReadData("select PQRI_ID,Measure_Name,Description,Numerator,Denominator,Exclusion,Measure_No,Sort_Order from pqri_measure");
        //                Console.WriteLine("Processsing-pqri data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<pqriList>" + "\r\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<pqri PQRI_ID=" + "\"" + item["PQRI_ID"] + "\"" + " Measure_Name=" + "\"" + item["Measure_Name"] + "\"" + " Description=" + "\"" + item["Description"] + "\"" + " Numerator=" + "\"" + item["Numerator"] + "\"" + " Denominator=" + "\"" + item["Denominator"] + "\"" + " Exclusion=" + "\"" + item["Exclusion"] + "\"" + " Measure_No=" + "\"" + item["Measure_No"] + "\"" + " Sort_Order=" + "\"" + item["Sort_Order"] + "\"" + " />\r\n");
        //                }
        //                sbr.Append("\r\n" + @"</pqriList>");
        //                dbInstance.CreateFile(sbr, @"pqri.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("pqri.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion                

        //        #region "User table - XSLT"
        //        case 23:
        //            {
        //                string stest = "85";
        //                ulong testu = Convert.ToUInt64(stest);

        //                Console.WriteLine("Reading-User table data");
        //                DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities from user where status='A'");
        //                Console.WriteLine("Processsing-User table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<UserList>" + "\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<User User_Name=""" + item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_Facility=""" + item["Default_Facility"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Role=""" + item["Role"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" person_name=""" + item["person_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_MyQ_Days=""" + item["Default_MyQ_Days"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Is_All_Facilities=""" + item["Is_All_Facilities"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                }
        //                sbr.Append(@"</UserList>");
        //                dbInstance.CreateFileXSLT(sbr, @"User.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("User.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "All User - XSLT"

        //        case 24:
        //            {
        //                Console.WriteLine("Reading-All User table data");
        //                DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities,Email_Address from user");
        //                Console.WriteLine("Processsing-All User table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<UserList>" + "\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<User User_Name=""" + item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_Facility=""" + item["Default_Facility"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Role=""" + item["Role"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" person_name=""" + item["person_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Default_MyQ_Days=""" + item["Default_MyQ_Days"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Is_All_Facilities=""" + item["Is_All_Facilities"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Email_Address=""" + item["Email_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                }
        //                sbr.Append(@"</UserList>");
        //                dbInstance.CreateFileXSLT(sbr, @"AllUser.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("AllUser.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Facility Library - XSLT"
        //        case 25:
        //            {
        //                Console.WriteLine("Reading-All Facility Library table data");
        //                DataSet dsReturn = dbInstance.ReadData("Select Facility_Name, Facility_Primary_Code_Type, Facility_Primary_ID_Code, Facility_Address1, Facility_Address2, Facility_City, Facility_State, Facility_Zip, Facility_Specality_Code, Facility_Telephone, Facility_Fax, Facility_Email, Facility_Type, Facility_Notes, Facility_NPI, Facility_Qual, Facility_Other_ID, Slot_Length, Start_Time, End_Time, Time_Zone, Is_Room_In_Needed, POS, POS_Description, Created_By,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time, Modified_By,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Modified_Date_And_Time, Version, LabCorp_Account_Number, Quest_Account_Number, HosporClinic, County, Sort_Order, Short_Name, Fac_Type_Abbr, Taxonomy_Code, Taxonomy_Description, Healthcare_Service_Location_Code, Is_Ancillary, Legal_Org from facility_library");
        //                Console.WriteLine("Processsing-All Facility Library table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<FacilityLibrary>" + "\n");
        //                sbr.Append(@"<FacilityLibraryFirstList>" + "\n");

        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<FacilityLibrary Facility_Name=" + "\"" + item["Facility_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_Code_Type=" + "\"" + item["Facility_Primary_Code_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_ID_Code=" + "\"" + item["Facility_Primary_ID_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1=" + "\"" + item["Facility_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2=" + "\"" + item["Facility_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City=" + "\"" + item["Facility_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State=" + "\"" + item["Facility_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip=" + "\"" + item["Facility_Zip"].ToString().Trim().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code=" + "\"" + item["Facility_Specality_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone=" + "\"" + item["Facility_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax=" + "\"" + item["Facility_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Email=" + "\"" + item["Facility_Email"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Type=" + "\"" + item["Facility_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Notes=" + "\"" + item["Facility_Notes"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_NPI=" + "\"" + item["Facility_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Qual=" + "\"" + item["Facility_Qual"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Other_ID=" + "\"" + item["Facility_Other_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Slot_Length=" + "\"" + item["Slot_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Start_Time=" + "\"" + item["Start_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " End_Time=" + "\"" + item["End_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Time_Zone=" + "\"" + item["Time_Zone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Room_In_Needed=" + "\"" + item["Is_Room_In_Needed"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS=" + "\"" + item["POS"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS_Description=" + "\"" + item["POS_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LabCorp_Account_Number=" + "\"" + item["LabCorp_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Quest_Account_Number=" + "\"" + item["Quest_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " HosporClinic=" + "\"" + item["HosporClinic"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " County=" + "\"" + item["County"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Short_Name=" + "\"" + item["Short_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Fac_Type_Abbr=" + "\"" + item["Fac_Type_Abbr"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code=" + "\"" + item["Taxonomy_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description=" + "\"" + item["Taxonomy_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Healthcare_Service_Location_Code=" + "\"" + item["Healthcare_Service_Location_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Ancillary=" + "\"" + item["Is_Ancillary"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Legal_Org=" + "\"" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                }
        //                sbr.Append(@"</FacilityLibraryFirstList>" + "\n");

        //                sbr.Append(@"<FacilityLibrarySecondList>" + "\n");
        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909)581-6736").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909)581-6737").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Avenue - Pulmonary").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-6900").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 865-6300").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1880 N. ORANGE GROVE AVENUE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("1880 N. Orange Grove Avenue").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 630-7158").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 630-7983").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("520 E FOOTHILL").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("520 E. Foothill Blvd., Unit # C").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 622-3065").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 784-3399").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"</FacilityLibrarySecondList>");

        //                sbr.Append("\n" + @"<FacilityLibraryThirdList>" + "\n");
        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Ave. - Cardiothoracic").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-9099").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 865-8439").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 527-8110").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 581-6738").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                sbr.Append(@"</FacilityLibraryThirdList>" + "\n");

        //                sbr.Append(@"<FacilityLibraryFourthList>" + "\n");
        //                sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Primary_ID_Code =" + "\"" + ("HAV 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Ave Suite# 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Telephone =" + "\"" + ("(909) 981-0989").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Fax =" + "\"" + ("(909) 949-6214").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_NPI =" + "\"" + ("1093777666").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Created_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Modified_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " LabCorp_Account_Number =" + "\"" + ("04544790").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");

        //                sbr.Append(@"</FacilityLibraryFourthList>" + "\n");
        //                sbr.Append(@"</FacilityLibrary>");
        //                dbInstance.CreateFileXSLT(sbr, @"Facility_Library.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("FacilityLibrary.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }

        //        #endregion

        //        #region "Insurance Plan - XSLT"
        //        case 26:
        //            {
        //                Console.WriteLine("Insurance Plan data");
        //                DataSet dsReturn = dbInstance.ReadData("select insurance_plan_id,insurance_plan_name,carrier_id,active from insurance_plan ;");
        //                Console.WriteLine("Processsing-Insurance Plan table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<InsurancePlanList>" + "\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {
        //                    sbr.Append(@"<insuranceplan insurance_plan_id =" + "\"" + item["insurance_plan_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" insurance_plan_name=" + "\"" + item["insurance_plan_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" carrier_id=" + "\"" + item["carrier_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" active=" + "\"" + item["active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                }
        //                sbr.Append(@"</InsurancePlanList>");
        //                //sbr.Replace(@"&", "&amp;");
        //                dbInstance.CreateFileXSLT(sbr, @"Insurance_Plan.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Insurance_Plan.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Master Vitals - XSLT"

        //        //case 26:
        //        //    {
        //        //        Console.WriteLine("Reading-All Master Vitals table data");
        //        //        DataSet dsReturn = dbInstance.ReadData("select Master_Vitals_ID, Vital_Name, Vital_Unit, Vital_Type, Sort_Order from master_vitals");
        //        //        Console.WriteLine("Processsing-All Master Vitals table data");
        //        //        StringBuilder sbr = new StringBuilder();
        //        //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<MasterVitalsList>" + "\n");
        //        //        foreach (DataRow item in dsReturn.Tables[0].Rows)
        //        //        {

        //        //            sbr.Append(@"<MasterVitals Id=" + "\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Vital_Name=" + "\"" + item["Vital_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Vital_Unit=" + "\"" + item["Vital_Unit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Vital_Type=" + "\"" + item["Vital_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\" />\n");
        //        //        }
        //        //        sbr.Append(@"</MasterVitalsList>");
        //        //        dbInstance.CreateFileXSLT(sbr, @"Master_Vitals.xml");
        //        //        Console.ForegroundColor = ConsoleColor.Red;
        //        //        Console.WriteLine("Master Vitals.xml Exported");
        //        //        Console.ForegroundColor = ConsoleColor.White;
        //        //        break;
        //        //    }
        //        #endregion

        //        #region "Physician Id - XSLT"

        //        case 27:
        //            {
        //                Console.WriteLine("Reading-All Physician Id table data");
        //                //DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_ID,concat(if(p.Physician_Prefix !='',concat(p.Physician_Prefix,' '),''),if(p.Physician_First_Name !='',concat(p.Physician_First_Name,' '),''),if(p.Physician_Middle_Name !='',concat(p.Physician_Middle_Name,' '),''),if(p.Physician_Last_Name !='',concat(p.Physician_Last_Name,' '),''),if(p.Physician_Suffix !='',concat(p.Physician_Suffix,' '),'')) as Physician_Name,group_concat(s.Specialty separator ', ') as Specialties  FROM physician_library p left join physician_specialty s on (p.Physician_Library_ID = s.Physician_ID) group by  Physician_ID,Physician_Name  order by Physician_ID");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_ID,concat(p.Physician_Prefix,' ',p.Physician_First_Name,' ',p.Physician_Middle_Name,' ',p.Physician_Last_Name,' ',p.Physician_Suffix) as Physician_Name,group_concat(s.Specialty ORDER BY s.Physician_Specialty_ID separator ', ') as Specialties  FROM physician_library p left join physician_specialty s on (p.Physician_Library_ID = s.Physician_ID)  left join user u on (p.Physician_Library_ID = u.Physician_Library_ID ) where  u.Physician_Library_ID !=0   group by  Physician_ID,Physician_Name  order by Physician_ID");
        //                Console.WriteLine("Processsing-All Physician Id table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<rootTag>" + "\n");
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<Physician Physician_ID=" + "\"" + item["Physician_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Name=" + "\"" + item["Physician_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Specialties=" + "\"" + item["Specialties"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\" />\n");
        //                }
        //                sbr.Append(@"</rootTag>");
        //                dbInstance.CreateFileXSLT(sbr, @"Physician_Id.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Physician Id.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion

        //        #region "Physician Library - XSLT"

        //        //case 28:
        //        //    {
        //        //        Console.WriteLine("Reading-All Physician Library table data");
        //        //        //DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_Library_ID, Physician_Prefix, Physician_First_Name, Physician_Middle_Name, Physician_Last_Name, Physician_Suffix, Physician_Primary_Code_Type, Physician_Primary_ID_Code, Physician_Address1, Physician_Address2, Physician_City, Physician_State, Physician_Zip, Physician_Telephone, Physician_Fax, Physician_EMail, Physician_Type, Physician_Notes, Physician_NPI, Physician_Qual, Physician_Other_ID, Physician_Color, Physician_Template, State_License_Number, Group_TaxID_Number, Medicare_Provider_Number_or_CCN_Number, Medical_Provider_Number, Medical_Submitter_Number, Physician_SSN_Number, Physician_Number1, Physician_Number2, Physician_Number3, Physician_Number4,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as  Modified_Date_And_Time, Version, Sort_Order, Category, Encounter_Mode, Is_Active, Physician_Password, Taxonomy_Code, Taxonomy_Description, Physician_EMail_Password, Physician_EMail_Port, Physician_Other_EMail_Username, Physician_Other_EMail_Password, Physician_Other_EMail_Port, Company, Created_By, Modified_By, Mail_Server_Address, Physician_MDoffice_EMail_Username, Physician_MDoffice_EMail_Password, Physician_Other_EMail_Server_Address FROM physician_library as p left join user u on (u.Physician_Library_ID = p.Physician_Library_ID) where u.Role in ('Physician','Physician Assistant','Technician','Scribe')  order by p.Physician_Library_ID");
        //        //        DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_Library_ID, Physician_Prefix, Physician_First_Name, Physician_Middle_Name, Physician_Last_Name, Physician_Suffix, Physician_Primary_Code_Type, Physician_Primary_ID_Code, Physician_Address1, Physician_Address2, Physician_City, Physician_State, Physician_Zip, Physician_Telephone, Physician_Fax, Physician_EMail, Physician_Type, Physician_Notes, Physician_NPI, Physician_Qual, Physician_Other_ID, Physician_Color, Physician_Template, State_License_Number, Group_TaxID_Number, Medicare_Provider_Number_or_CCN_Number, Medical_Provider_Number, Medical_Submitter_Number, Physician_SSN_Number, Physician_Number1, Physician_Number2, Physician_Number3, Physician_Number4,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as  Modified_Date_And_Time, Version, Sort_Order, Category, Encounter_Mode, Is_Active, Physician_Password, Taxonomy_Code, Taxonomy_Description, Physician_EMail_Password, Physician_EMail_Port, Physician_Other_EMail_Username, Physician_Other_EMail_Password, Physician_Other_EMail_Port, Company, Created_By, Modified_By, Mail_Server_Address, Physician_MDoffice_EMail_Username, Physician_MDoffice_EMail_Password, Physician_Other_EMail_Server_Address FROM physician_library as p left join user u on (u.Physician_Library_ID = p.Physician_Library_ID) where u.Role in ('Physician','Physician Assistant')  order by p.Physician_Library_ID");
        //        //        Console.WriteLine("Processsing-All Physician Library table data");
        //        //        StringBuilder sbr = new StringBuilder();
        //        //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<rootTag>" + "\n");
        //        //        foreach (DataRow item in dsReturn.Tables[0].Rows)
        //        //        {

        //        //            sbr.Append(@"<Physician_Library Physician_Library_ID=" + "\"" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Prefix=" + "\"" + item["Physician_Prefix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_First_Name=" + "\"" + item["Physician_First_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Middle_Name=" + "\"" + item["Physician_Middle_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Last_Name=" + "\"" + item["Physician_Last_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Suffix=" + "\"" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Primary_Code_Type=" + "\"" + item["Physician_Primary_Code_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Primary_ID_Code=" + "\"" + item["Physician_Primary_ID_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Address1=" + "\"" + item["Physician_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Address2=" + "\"" + item["Physician_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_City=" + "\"" + item["Physician_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_State=" + "\"" + item["Physician_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Zip=" + "\"" + item["Physician_Zip"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Telephone=" + "\"" + item["Physician_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Fax=" + "\"" + item["Physician_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_EMail=" + "\"" + item["Physician_EMail"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Type=" + "\"" + item["Physician_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Notes=" + "\"" + item["Physician_Notes"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_NPI=" + "\"" + item["Physician_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Qual=" + "\"" + item["Physician_Qual"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Other_ID=" + "\"" + item["Physician_Other_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Color=" + "\"" + item["Physician_Color"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Template=" + "\"" + item["Physician_Template"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" State_License_Number=" + "\"" + item["State_License_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Group_TaxID_Number=" + "\"" + item["Group_TaxID_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Medicare_Provider_Number_or_CCN_Number=" + "\"" + item["Medicare_Provider_Number_or_CCN_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Medical_Provider_Number=" + "\"" + item["Medical_Provider_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Medical_Submitter_Number=" + "\"" + item["Medical_Submitter_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_SSN_Number=" + "\"" + item["Physician_SSN_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Number1=" + "\"" + item["Physician_Number1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Number2=" + "\"" + item["Physician_Number2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Number3=" + "\"" + item["Physician_Number3"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Number4=" + "\"" + item["Physician_Number4"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Category=" + "\"" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Encounter_Mode=" + "\"" + item["Encounter_Mode"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Is_Active=" + "\"" + item["Is_Active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Password=" + "\"" + item["Physician_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Taxonomy_Code=" + "\"" + item["Taxonomy_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Taxonomy_Description=" + "\"" + item["Taxonomy_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_EMail_Password=" + "\"" + item["Physician_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_EMail_Port=" + "\"" + item["Physician_EMail_Port"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Other_EMail_Username=" + "\"" + item["Physician_Other_EMail_Username"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Other_EMail_Password=" + "\"" + item["Physician_Other_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Other_EMail_Port=" + "\"" + item["Physician_Other_EMail_Port"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Company=" + "\"" + item["Company"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Mail_Server_Address=" + "\"" + item["Mail_Server_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_MDoffice_EMail_Username=" + "\"" + item["Physician_MDoffice_EMail_Username"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_MDoffice_EMail_Password=" + "\"" + item["Physician_MDoffice_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Physician_Other_EMail_Server_Address=" + "\"" + item["Physician_Other_EMail_Server_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\" />\n");
        //        //        }
        //        //        sbr.Append(@"</rootTag>");
        //        //        dbInstance.CreateFileXSLT(sbr, @"Physician_Library.xml");
        //        //        Console.ForegroundColor = ConsoleColor.Red;
        //        //        Console.WriteLine("Physician Library.xml Exported");
        //        //        Console.ForegroundColor = ConsoleColor.White;
        //        //        break;
        //        //    }
        //        #endregion

        //        #region "Physician Address - XSLT"
        //        case 28:
        //            {
        //                Console.WriteLine("Reading-Physician Address table data");
        //                DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id)  left join map_facility_physician m on (pl.Physician_Library_ID= m.Physician_ID) group by pl.Physician_Library_ID");
        //                Console.WriteLine("Processsing-Physician Address table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<PhysicianAddress>" + "\n");
        //                //string tempSpec;
        //                foreach (DataRow item in dsReturn.Tables[0].Rows)
        //                {

        //                    sbr.Append(@"<p" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        " Physician_Address1=\"" + item["Physician_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Address2=""" + item["Physician_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_City=""" + item["Physician_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_State=""" + item["Physician_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Zip=""" + item["Physician_Zip"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Telephone=""" + item["Physician_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Fax=""" + item["Physician_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Specialties=""" + item["Specialties"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_NPI=""" + item["Physician_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_EMail=""" + item["Physician_EMail"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_prefix=""" + item["Physician_prefix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_First_Name=""" + item["Physician_First_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Last_Name=""" + item["Physician_Last_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Type=""" + item["Physician_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Facility_Name=""" + item["Facility_Name"].ToString().ToUpper().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Company=""" + item["Company"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Category=""" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Middle_Name=""" + item["Physician_Middle_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //                        "\"" + @" Physician_Suffix=""" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\n");
        //                }

        //                sbr.Append(@"</PhysicianAddress>");
        //                dbInstance.CreateFileXSLT(sbr, @"PhysicianAddressDetails.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("PhysicianAddressDetails.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;

        //            }
        //        #endregion

        //        #region "Procedure Code Library - XSLT"
        //        //case 29:
        //        //    {
        //        //        Console.WriteLine("Reading-Procedure Code Library table data");
        //        //        DataSet dsReturn = dbInstance.ReadData("SELECT Procedure_Code, Modifier, Procedure_Charge, Procedure_Allowed, Procedure_Adjust, Procedure_Code_Description, Procedure_Contract_ID, Procedure_CMN_Req, Procedure_Type, Procedure_Product_Code, CVX_Code, CVX_Code_Description,Created_By,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time, Modified_By,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Modified_Date_And_Time, Version, Order_Group_Name, Sort_Order, Short_Description, Is_Active,cast(date_format(From_Date,'%Y-%m-%d %h:%i:%s') as char(100)) as  From_Date,cast(date_format(To_Date,'%Y-%m-%d %h:%i:%s') as char(100)) as  To_Date, Category, Default_Dose FROM procedure_code_library");
        //        //        Console.WriteLine("Processsing-Procedure Code Library table data");
        //        //        StringBuilder sbr = new StringBuilder();
        //        //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<rootTag>" + "\n");
        //        //        //string tempSpec;
        //        //        foreach (DataRow item in dsReturn.Tables[0].Rows)
        //        //        {

        //        //            sbr.Append(@"<ProcedureCode Procedure_Code=" + "\"" + item["Procedure_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Modifier=" + "\"" + item["Modifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Charge=" + "\"" + item["Procedure_Charge"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Allowed=" + "\"" + item["Procedure_Allowed"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Adjust=" + "\"" + item["Procedure_Adjust"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Code_Description=" + "\"" + item["Procedure_Code_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Contract_ID=" + "\"" + item["Procedure_Contract_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_CMN_Req=" + "\"" + item["Procedure_CMN_Req"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Type=" + "\"" + item["Procedure_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Procedure_Product_Code=" + "\"" + item["Procedure_Product_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" CVX_Code=" + "\"" + item["CVX_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" CVX_Code_Description=" + "\"" + item["CVX_Code_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Order_Group_Name=" + "\"" + item["Order_Group_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Short_Description=" + "\"" + item["Short_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Is_Active=" + "\"" + item["Is_Active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" From_Date=" + "\"" + item["From_Date"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" To_Date=" + "\"" + item["To_Date"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Category=" + "\"" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + @" Default_Dose=" + "\"" + item["Default_Dose"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\n");
        //        //        }

        //        //        sbr.Append(@"</rootTag>");                        
        //        //        dbInstance.CreateFileXSLT(sbr, @"Procedure_Code_Library.xml");
        //        //        Console.ForegroundColor = ConsoleColor.Red;
        //        //        Console.WriteLine("Procedure_Code_Library.xml Exported");
        //        //        Console.ForegroundColor = ConsoleColor.White;

        //        //        break;

        //        //    }
        //        #endregion

        //        #region "Dynamic Screen - XSLT"

        //        //case 31:
        //        //    {
        //        //        Console.WriteLine("Reading-Dynamic Screen table data");
        //        //        DataSet dsReturn = dbInstance.ReadData("select Dynamic_Screen_ID,SCN_ID,Master_Vitals_ID,Control_Name,Control_Type,Display_Text,LookUp_Field,Table_Name,Column_Name,Mandatory,Minimum_Value,Maximum_Value,Column_Span,Is_Editable,LookUp_Method,Utility_Method,Parent_Control_ID,Maximum_Length,Allow_Decimal,Sort_Order,Control_Content_Type,Loinc_Identifier,Acurus_Result_Code,Acurus_Result_Description,Is_Flow_Sheet_Required,Control_Name_Thin_Client,Column_Span_Thin_Client,LookUp_Method_Thin_Client,Snomed_Code,Is_Macra_Field from dynamic_screen ");
        //        //        Console.WriteLine("Processsing-Dynamic Screen table data");
        //        //        StringBuilder sbr = new StringBuilder();
        //        //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<DynamicScreenList>" + "\n");

        //        //        foreach (DataRow item in dsReturn.Tables[0].Rows)
        //        //        {
        //        //            sbr.Append(@"<DynamicScreen" + " Dynamic_Screen_ID=\"" + item["Dynamic_Screen_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Screen_ID=\"" + item["SCN_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Master_Vitals_ID=\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Control_Name=\"" + item["Control_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Control_Type=\"" + item["Control_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Display_Text=\"" + item["Display_Text"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " LookUp_Field=\"" + item["LookUp_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Table_Name=\"" + item["Table_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Column_Name=\"" + item["Column_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Mandatory=\"" + item["Mandatory"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Minimum_Value=\"" + item["Minimum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Maximum_Value=\"" + item["Maximum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Column_Span=\"" + item["Column_Span"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Is_Editable=\"" + item["Is_Editable"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " LookUp_Method=\"" + item["LookUp_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Utility_Method=\"" + item["Utility_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Parent_Control_ID=\"" + item["Parent_Control_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Maximum_Length=\"" + item["Maximum_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Allow_Decimal=\"" + item["Allow_Decimal"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Sort_Order=\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Control_Content_Type=\"" + item["Control_Content_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Loinc_Identifier=\"" + item["Loinc_Identifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Acurus_Result_Code=\"" + item["Acurus_Result_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Acurus_Result_Description=\"" + item["Acurus_Result_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Is_Flow_Sheet_Required=\"" + item["Is_Flow_Sheet_Required"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Control_Name_Thin_Client=\"" + item["Control_Name_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Column_Span_Thin_Client=\"" + item["Column_Span_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " LookUp_Method_Thin_Client=\"" + item["LookUp_Method_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Snomed_Code=\"" + item["Snomed_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + " Is_Macra_Field=\"" + item["Is_Macra_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
        //        //                "\"" + "/>" + "\n");
        //        //        }
        //        //        sbr.Append(@"</DynamicScreenList>");
        //        //        dbInstance.CreateFileXSLT(sbr, @"Dynamic_Screen.xml");
        //        //        Console.ForegroundColor = ConsoleColor.Red;
        //        //        Console.WriteLine("Dynamic_Screen.xml Exported");
        //        //        Console.ForegroundColor = ConsoleColor.White;
        //        //        break;
        //        //    }

        //        #endregion

        //        #region "Vitals Height - XSLT"

        //        case 29:
        //            {
        //                Console.WriteLine("Reading-All Vitals Height table data");
        //                Console.WriteLine("Processsing-All Vitals Height table data");
        //                StringBuilder sbr = new StringBuilder();
        //                sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<VitalTable>" + "\n" + "<Vitals>" + "\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("1") + "\"" + " display=" + "\"" + ("0 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("2") + "\"" + " display=" + "\"" + ("0 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("3") + "\"" + " display=" + "\"" + ("0 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("4") + "\"" + " display=" + "\"" + ("0 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("5") + "\"" + " display=" + "\"" + ("0 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("6") + "\"" + " display=" + "\"" + ("0 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("7") + "\"" + " display=" + "\"" + ("0 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("8") + "\"" + " display=" + "\"" + ("0 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("9") + "\"" + " display=" + "\"" + ("0 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("10") + "\"" + " display=" + "\"" + ("0 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("11") + "\"" + " display=" + "\"" + ("0 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("12") + "\"" + " display=" + "\"" + ("1 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("13") + "\"" + " display=" + "\"" + ("1 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("14") + "\"" + " display=" + "\"" + ("1 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("15") + "\"" + " display=" + "\"" + ("1 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("16") + "\"" + " display=" + "\"" + ("1 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("17") + "\"" + " display=" + "\"" + ("1 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("18") + "\"" + " display=" + "\"" + ("1 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("19") + "\"" + " display=" + "\"" + ("1 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("20") + "\"" + " display=" + "\"" + ("1 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("21") + "\"" + " display=" + "\"" + ("1 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("22") + "\"" + " display=" + "\"" + ("1 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("23") + "\"" + " display=" + "\"" + ("1 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("24") + "\"" + " display=" + "\"" + ("2 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("25") + "\"" + " display=" + "\"" + ("2 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("26") + "\"" + " display=" + "\"" + ("2 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("27") + "\"" + " display=" + "\"" + ("2 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("28") + "\"" + " display=" + "\"" + ("2 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("29") + "\"" + " display=" + "\"" + ("2 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("30") + "\"" + " display=" + "\"" + ("2 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("31") + "\"" + " display=" + "\"" + ("2 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("32") + "\"" + " display=" + "\"" + ("2 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("33") + "\"" + " display=" + "\"" + ("2 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("34") + "\"" + " display=" + "\"" + ("2 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("35") + "\"" + " display=" + "\"" + ("2 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("36") + "\"" + " display=" + "\"" + ("3 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("37") + "\"" + " display=" + "\"" + ("3 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("38") + "\"" + " display=" + "\"" + ("3 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("39") + "\"" + " display=" + "\"" + ("3 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("40") + "\"" + " display=" + "\"" + ("3 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("41") + "\"" + " display=" + "\"" + ("3 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("42") + "\"" + " display=" + "\"" + ("3 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("43") + "\"" + " display=" + "\"" + ("3 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("44") + "\"" + " display=" + "\"" + ("3 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("45") + "\"" + " display=" + "\"" + ("3 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("46") + "\"" + " display=" + "\"" + ("3 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("47") + "\"" + " display=" + "\"" + ("3 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("48") + "\"" + " display=" + "\"" + ("4 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("49") + "\"" + " display=" + "\"" + ("4 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("50") + "\"" + " display=" + "\"" + ("4 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("51") + "\"" + " display=" + "\"" + ("4 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("52") + "\"" + " display=" + "\"" + ("4 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("53") + "\"" + " display=" + "\"" + ("4 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("54") + "\"" + " display=" + "\"" + ("4 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("55") + "\"" + " display=" + "\"" + ("4 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("56") + "\"" + " display=" + "\"" + ("4 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("57") + "\"" + " display=" + "\"" + ("4 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("58") + "\"" + " display=" + "\"" + ("4 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("59") + "\"" + " display=" + "\"" + ("4 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("60") + "\"" + " display=" + "\"" + ("5 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("61") + "\"" + " display=" + "\"" + ("5 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("62") + "\"" + " display=" + "\"" + ("5 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("63") + "\"" + " display=" + "\"" + ("5 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("64") + "\"" + " display=" + "\"" + ("5 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("65") + "\"" + " display=" + "\"" + ("5 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("66") + "\"" + " display=" + "\"" + ("5 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("67") + "\"" + " display=" + "\"" + ("5 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("68") + "\"" + " display=" + "\"" + ("5 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("69") + "\"" + " display=" + "\"" + ("5 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("70") + "\"" + " display=" + "\"" + ("5 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("71") + "\"" + " display=" + "\"" + ("5 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("72") + "\"" + " display=" + "\"" + ("6 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("73") + "\"" + " display=" + "\"" + ("6 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("74") + "\"" + " display=" + "\"" + ("6 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("75") + "\"" + " display=" + "\"" + ("6 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("76") + "\"" + " display=" + "\"" + ("6 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("77") + "\"" + " display=" + "\"" + ("6 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("78") + "\"" + " display=" + "\"" + ("6 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("79") + "\"" + " display=" + "\"" + ("6 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("80") + "\"" + " display=" + "\"" + ("6 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("81") + "\"" + " display=" + "\"" + ("6 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("82") + "\"" + " display=" + "\"" + ("6 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("83") + "\"" + " display=" + "\"" + ("6 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("84") + "\"" + " display=" + "\"" + ("7 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("85") + "\"" + " display=" + "\"" + ("7 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("86") + "\"" + " display=" + "\"" + ("7 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("87") + "\"" + " display=" + "\"" + ("7 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("88") + "\"" + " display=" + "\"" + ("7 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("89") + "\"" + " display=" + "\"" + ("7 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("90") + "\"" + " display=" + "\"" + ("7 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("91") + "\"" + " display=" + "\"" + ("7 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("92") + "\"" + " display=" + "\"" + ("7 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("93") + "\"" + " display=" + "\"" + ("7 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("94") + "\"" + " display=" + "\"" + ("7 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("95") + "\"" + " display=" + "\"" + ("7 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("96") + "\"" + " display=" + "\"" + ("8 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("97") + "\"" + " display=" + "\"" + ("8 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("98") + "\"" + " display=" + "\"" + ("8 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("99") + "\"" + " display=" + "\"" + ("8 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("100") + "\"" + " display=" + "\"" + ("8 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("101") + "\"" + " display=" + "\"" + ("8 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("102") + "\"" + " display=" + "\"" + ("8 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("103") + "\"" + " display=" + "\"" + ("8 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("104") + "\"" + " display=" + "\"" + ("8 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("105") + "\"" + " display=" + "\"" + ("8 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("106") + "\"" + " display=" + "\"" + ("8 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("107") + "\"" + " display=" + "\"" + ("8 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("108") + "\"" + " display=" + "\"" + ("9 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("109") + "\"" + " display=" + "\"" + ("9 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("110") + "\"" + " display=" + "\"" + ("9 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("111") + "\"" + " display=" + "\"" + ("9 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("112") + "\"" + " display=" + "\"" + ("9 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("113") + "\"" + " display=" + "\"" + ("9 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("114") + "\"" + " display=" + "\"" + ("9 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("115") + "\"" + " display=" + "\"" + ("9 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("116") + "\"" + " display=" + "\"" + ("9 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("117") + "\"" + " display=" + "\"" + ("9 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("118") + "\"" + " display=" + "\"" + ("9 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("119") + "\"" + " display=" + "\"" + ("9 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("120") + "\"" + " display=" + "\"" + ("10 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("121") + "\"" + " display=" + "\"" + ("10 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("122") + "\"" + " display=" + "\"" + ("10 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("123") + "\"" + " display=" + "\"" + ("10 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("124") + "\"" + " display=" + "\"" + ("10 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("125") + "\"" + " display=" + "\"" + ("10 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("126") + "\"" + " display=" + "\"" + ("10 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("127") + "\"" + " display=" + "\"" + ("10 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("128") + "\"" + " display=" + "\"" + ("10 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("129") + "\"" + " display=" + "\"" + ("10 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("130") + "\"" + " display=" + "\"" + ("10 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("131") + "\"" + " display=" + "\"" + ("10 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("132") + "\"" + " display=" + "\"" + ("11 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("133") + "\"" + " display=" + "\"" + ("11 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("134") + "\"" + " display=" + "\"" + ("11 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("135") + "\"" + " display=" + "\"" + ("11 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("136") + "\"" + " display=" + "\"" + ("11 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("137") + "\"" + " display=" + "\"" + ("11 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("138") + "\"" + " display=" + "\"" + ("11 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("139") + "\"" + " display=" + "\"" + ("11 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("140") + "\"" + " display=" + "\"" + ("11 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("141") + "\"" + " display=" + "\"" + ("11 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("142") + "\"" + " display=" + "\"" + ("11 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("143") + "\"" + " display=" + "\"" + ("11 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("144") + "\"" + " display=" + "\"" + ("12 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("145") + "\"" + " display=" + "\"" + ("12 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("146") + "\"" + " display=" + "\"" + ("12 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("147") + "\"" + " display=" + "\"" + ("12 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("148") + "\"" + " display=" + "\"" + ("12 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("149") + "\"" + " display=" + "\"" + ("12 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("150") + "\"" + " display=" + "\"" + ("12 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("151") + "\"" + " display=" + "\"" + ("12 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("152") + "\"" + " display=" + "\"" + ("12 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("153") + "\"" + " display=" + "\"" + ("12 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("154") + "\"" + " display=" + "\"" + ("12 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
        //                sbr.Append(@"<Height Value=" + "\"" + ("155") + "\"" + " display=" + "\"" + ("12 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");

        //                sbr.Append(@"</Vitals>" + "\n" + "</VitalTable>");
        //                dbInstance.CreateFileXSLT(sbr, @"Vitals_Height.xml");
        //                Console.ForegroundColor = ConsoleColor.Red;
        //                Console.WriteLine("Vitals_Height.xml Exported");
        //                Console.ForegroundColor = ConsoleColor.White;
        //                break;
        //            }
        //        #endregion
        //        default:

        //            Console.WriteLine("You are Completed Now");
        //            break;



        //    }
        //}

        public static void switch_method(int choice)
        {
            DBConnector dbInstance = new DBConnector();
            switch (choice)
            {

                #region "User table"
                case 1:
                    {                                               
                        Console.WriteLine("Reading-User table data");
                        DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities from user where status='A'");
                        Console.WriteLine("Processsing-User table data");
                        userList objuser = new userList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objuser.User.Add(new User()
                            {
                                User_Name = item["User_Name"]?.ToString(),
                                Default_Facility = item["Default_Facility"]?.ToString(),
                                Role = item["Role"]?.ToString(),
                                Physician_Library_ID = item["Physician_Library_ID"]?.ToString(),
                                person_name = item["person_name"]?.ToString(),
                                Default_MyQ_Days = item["Default_MyQ_Days"]?.ToString(),
                                Legal_Org = item["Legal_Org"]?.ToString(),
                                Is_All_Facilities = item["Is_All_Facilities"]?.ToString()
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objuser, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("User.json", jsonText);
                        break;
                    }
                #endregion

                #region "lablist table"


                case 2:
                    {
                        Console.WriteLine("Reading-labList table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Lab_ID,Lab_Name,Lab_Type,Sort_order FROM `lab`;");
                        Console.WriteLine("Processsing-lab table data");
                        Lablist objlab = new Lablist();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objlab.Lab.Add(new Labs()
                            {
                                id = item["Lab_ID"]?.ToString(),
                                name = item["Lab_Name"]?.ToString(),
                                type = item["Lab_Type"]?.ToString(),
                                sort_order = item["Sort_order"]?.ToString()
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objlab, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("LabList.json", jsonText);
                        break;
                    }
                #endregion

                #region "lab location table"
                case 3:
                    {
                        Console.WriteLine("Reading-lab location table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Lab_location_Id,Location_name,Lab_Id,City,Fax_No FROM `lab_location`;");
                        Console.WriteLine("Processsing-lab table data");
                        LabLocationList labLocationList = new LabLocationList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            labLocationList.LabLocation.Add(new LabLocations()
                            {
                                city = item["City"].ToString(),
                                fax_no = item["Fax_No"].ToString(),
                                id = item["Lab_location_Id"].ToString(),
                                labid = item["Lab_Id"].ToString(),
                                locationname = item["Location_name"].ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(labLocationList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("LabLocationList.json", jsonText);
                        break;
                    }

                #endregion

                #region "Master Vitals table"
                case 4:
                    {
                        Console.WriteLine("Reading-Master Vitals table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT master_vitals_Id,Vital_Name,Vital_Unit,Vital_Type,Sort_Order FROM `master_vitals`;");
                        Console.WriteLine("Processsing-Master Vitals table data");
                        Master_VitalList masterVitalRoot = new Master_VitalList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            masterVitalRoot.MasterVitals.Add(new Master_Vital()
                            {
                                Id = item["master_vitals_Id"].ToString(),
                                Sort_Order = item["Sort_Order"].ToString(),
                                Vital_Name = item["Vital_Name"].ToString(),
                                Vital_Type = item["Vital_Type"].ToString(),
                                Vital_Unit = item["Vital_Unit"].ToString(),
                            });
                        }

                        string jsonText = JsonConvert.SerializeObject(masterVitalRoot, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Master_Vitals.json", jsonText);
                        break;
                    }
                #endregion

                #region "Physician POV table"


                case 5:
                    {
                        Console.WriteLine("Reading-Physician POV table data");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT  Physician_ID, Purpose_of_Visit, Duration, Sort_Order, Default_Value, Description,Legal_Org FROM physician_pov");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org FROM physician_pov p , user u where p.Physician_ID = u.Physician_Library_ID and u.Status ='A';");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org FROM physician_pov p , user u where p.Physician_ID = u.Physician_Library_ID and u.Status ='A' union all SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org from user u , machine_technician_library mtl  , physician_pov p where u.Role = 'Technician' and u.Status='A' and u.Physician_Library_ID = mtl.Physician_Library_ID and mtl.Machine_Technician_Library_ID=p.Physician_ID;");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org \r\nFROM physician_pov p , user u where p.Physician_ID = u.Physician_Library_ID and u.Status ='A' union all SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org FROM physician_pov p where p.Physician_ID in(select machine_technician_library_id from machine_technician_library where Status='A')");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org FROM physician_pov p , user u where p.Physician_ID = u.Physician_Library_ID and (u.Status ='A' or u.Physician_Library_ID=4420) union all SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org from user u , machine_technician_library mtl  , physician_pov p where u.Role = 'Technician' and (u.Status='A' or u.Physician_Library_ID in (10295,2875,10299,4933,4972,4420)) and u.Physician_Library_ID = mtl.Physician_Library_ID and mtl.Machine_Technician_Library_ID=p.Physician_ID");
                        //Cap - 3907
                        DataSet dsReturn = dbInstance.ReadData("SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org FROM physician_pov p , user u where p.Physician_ID = u.Physician_Library_ID and (u.Status ='A' or u.Physician_Library_ID=4420) union all SELECT  p.Physician_ID, p.Purpose_of_Visit, p.Duration, p.Sort_Order, p.Default_Value, p.Description,p.Legal_Org from user u , machine_technician_library mtl  , physician_pov p where u.Role = 'Technician' and (u.Status='A' or u.Physician_Library_ID in (10295,2875,10299,4933,4972,4420)) and u.Physician_Library_ID = mtl.Physician_Library_ID and mtl.Machine_Technician_Library_ID=p.Physician_ID order by Sort_Order");
                        Console.WriteLine("Processsing-Physician POV table data");
                        Physician_POVList objPOVList = new Physician_POVList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objPOVList.Physician_POV.Add(new Physician_POV()
                            {
                                Physician_Library_ID = item["Physician_ID"]?.ToString(),
                                Purpose_of_Visit = item["Purpose_of_Visit"]?.ToString(),
                                Duration = item["Duration"]?.ToString(),
                                Sort_Order = item["Sort_Order"]?.ToString(),
                                Description = item["Description"]?.ToString(),
                                Default_Value = item["Default_Value"]?.ToString(),
                                Legal_Org = item["Legal_Org"]?.ToString()
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objPOVList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Physician_POV.json", jsonText);

                        break;

                    }
                #endregion

                #region "Physician Address"
                case 6:
                    {
                        Console.WriteLine("Reading-Physician Address table data");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id)  left join map_facility_physician m on (pl.Physician_Library_ID= m.Physician_ID) where pl.category not in ('NON CAPELLA USER','NON CAPELLA USER(Physician)','ORGANIZATION')  group by pl.Physician_Library_ID");
                        DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl, physician_specialty ps, map_facility_physician m  where pl.category not in ('NON CAPELLA USER','NON CAPELLA USER(Physician)','ORGANIZATION') and pl.Physician_Library_ID = ps.physician_id and pl.Physician_Library_ID= m.Physician_ID  group by pl.Physician_Library_ID;");
                        Console.WriteLine("Processsing-Physician Address table data");
                        PhysicianAddressList physicianAddressList = new PhysicianAddressList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            physicianAddressList.PhysicianAddress.Add(new PhysicianAddress()
                            {
                                Category = item["Category"].ToString(),
                                Company = item["Company"].ToString(),
                                Facility_Name = item["Facility_Name"].ToString(),
                                Physician_Address1 = item["Physician_Address1"].ToString(),
                                Physician_Address2 = item["Physician_Address2"].ToString(),
                                Physician_City = item["Physician_City"].ToString(),
                                Physician_EMail = item["Physician_EMail"].ToString(),
                                Physician_Fax = item["Physician_Fax"].ToString(),
                                Physician_First_Name = item["Physician_First_Name"].ToString(),
                                Physician_Last_Name = item["Physician_Last_Name"].ToString(),
                                Physician_Library_ID = item["Physician_Library_ID"].ToString(),
                                Physician_Middle_Name = item["Physician_Middle_Name"].ToString(),
                                Physician_NPI = item["Physician_NPI"].ToString(),
                                Physician_prefix = item["Physician_prefix"].ToString(),
                                Physician_State = item["Physician_State"].ToString(),
                                Physician_Suffix = item["Physician_Suffix"].ToString(),
                                Physician_Telephone = item["Physician_Telephone"].ToString(),
                                Physician_Type = item["Physician_Type"].ToString(),
                                Physician_Zip = item["Physician_Zip"].ToString(),
                                Specialties = item["Specialties"].ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(physicianAddressList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("PhysicianAddressDetails.json", jsonText);
                        break;
                    }
                #endregion

                #region "Questionarie Lookup"
                case 7:
                    {
                        Console.WriteLine("Reading-Questionarielookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT User_Name,Questionnaire_Category,is_ros_type FROM `questionnaire_lookup` group by user_name,Questionnaire_Category;");
                        Console.WriteLine("Processsing-Questionarielookup table data");
                        string tempSpec = string.Empty;
                        string category = string.Empty;
                        int k = dsReturn.Tables[0].Rows.Count;
                        int i = 0;
                        QuestionnaireList questionnaireRoot = new QuestionnaireList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            i++;
                            if (tempSpec == string.Empty || tempSpec == item["User_Name"].ToString())
                            {
                                tempSpec = item["User_Name"].ToString();
                                category += item["Questionnaire_Category"].ToString() + "|" + item["is_ros_type"].ToString() + ",";
                            }
                            else
                            {
                                questionnaireRoot.questionnaire.Add(new Questionnaire()
                                {
                                    user_name = tempSpec,
                                    Questionnaire_category = category.Remove(category.LastIndexOf(","))
                                });
                                category = string.Empty;
                                tempSpec = string.Empty;
                                tempSpec = item["User_Name"].ToString();
                                category += item["Questionnaire_Category"].ToString() + "|" + item["is_ros_type"].ToString() + ",";
                            }
                            if (k == i)
                            {
                                questionnaireRoot.questionnaire.Add(new Questionnaire()
                                {
                                    user_name = tempSpec,
                                    Questionnaire_category = category.Remove(category.LastIndexOf(","))
                                });
                                category = string.Empty;
                                tempSpec = string.Empty;
                            }
                        }

                        string jsonText = JsonConvert.SerializeObject(questionnaireRoot, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("QuestionnaireTab_Lookup.json", jsonText);
                        break;
                    }
                #endregion

                #region "Dynamic Lookup"

                case 8:
                    {
                        Console.WriteLine("Reading-Dynamic_Screen table data");
                        DataSet dsReturn = dbInstance.ReadData("select Dynamic_Screen_ID,SCN_ID,Master_Vitals_ID,Control_Name,Control_Type,Display_Text,LookUp_Field,Table_Name,Column_Name,Mandatory,Minimum_Value,Maximum_Value,Column_Span,Is_Editable,LookUp_Method,Utility_Method,Parent_Control_ID,Maximum_Length,Allow_Decimal,Sort_Order,Control_Content_Type,Loinc_Identifier,Acurus_Result_Code,Acurus_Result_Description,Is_Flow_Sheet_Required,Control_Name_Thin_Client,Column_Span_Thin_Client,LookUp_Method_Thin_Client,Snomed_Code,Is_Macra_Field from dynamic_screen ");
                        Console.WriteLine("Processsing-Dynamic_Screen table data");
                        Dynamic_ScreenList dynamic_ScreenList = new Dynamic_ScreenList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            dynamic_ScreenList.DynamicScreen.Add(new Dynamic_Screen()
                            {
                                Acurus_Result_Code = item["Acurus_Result_Code"].ToString(),
                                Acurus_Result_Description = item["Acurus_Result_Description"].ToString(),
                                Allow_Decimal = item["Allow_Decimal"].ToString(),
                                Column_Name = item["Column_Name"].ToString(),
                                Column_Span = item["Column_Span"].ToString(),
                                Column_Span_Thin_Client = item["Column_Span_Thin_Client"].ToString(),
                                Control_Content_Type = item["Control_Content_Type"].ToString(),
                                Control_Name = item["Control_Name"].ToString(),
                                Control_Name_Thin_Client = item["Control_Name_Thin_Client"].ToString(),
                                Control_Type = item["Control_Type"].ToString(),
                                Display_Text = item["Display_Text"].ToString(),
                                Dynamic_Screen_ID = item["Dynamic_Screen_ID"].ToString(),
                                Is_Editable = item["Is_Editable"].ToString(),
                                Is_Flow_Sheet_Required = item["Is_Flow_Sheet_Required"].ToString(),
                                Is_Macra_Field = item["Is_Macra_Field"].ToString(),
                                Loinc_Identifier = item["Loinc_Identifier"].ToString(),
                                LookUp_Field = item["LookUp_Field"].ToString(),
                                LookUp_Method = item["LookUp_Method"].ToString(),
                                LookUp_Method_Thin_Client = item["LookUp_Method_Thin_Client"].ToString(),
                                Mandatory = item["Mandatory"].ToString(),
                                Master_Vitals_ID = item["Master_Vitals_ID"].ToString(),
                                Maximum_Length = item["Maximum_Length"].ToString(),
                                Maximum_Value = item["Maximum_Value"].ToString(),
                                Minimum_Value = item["Minimum_Value"].ToString(),
                                Parent_Control_ID = item["Parent_Control_ID"].ToString(),
                                Screen_ID = item["SCN_ID"].ToString(),
                                Snomed_Code = item["Snomed_Code"].ToString(),
                                Sort_Order = item["Sort_Order"].ToString(),
                                Table_Name = item["Table_Name"].ToString(),
                                Utility_Method = item["Utility_Method"].ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(dynamic_ScreenList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Dynamic_Screen.json", jsonText);
                        break;
                    }

                #endregion

                #region DocType
                case 9:
                    {                        
                        Console.WriteLine("Reading-DocType table data");
                        DataSet dsReturn = dbInstance.ReadData("select value,Sort_Order,Default_Value from static_lookup where Field_Name='document type' order by sort_order");                        
                        doctypeList objdoctype = new doctypeList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            DataSet dsSubReturn = dbInstance.ReadData("select value,Default_Value from static_lookup where Field_Name='" + item["value"].ToString() + "' order by sort_order");
                            List<SubDoc> lstsubDoc = new List<SubDoc>();
                            foreach (DataRow Value in dsSubReturn.Tables[0].Rows)
                            {
                                lstsubDoc.Add(new SubDoc()
                                {
                                    name = Value["value"]?.ToString(),
                                    Default_Value = Value["Default_Value"]?.ToString()
                                });
                            }

                            objdoctype.DocType.Add(new Doctype()
                            {
                                name = item["value"]?.ToString(),
                                Sort = item["Sort_Order"]?.ToString(),
                                Default_Value = item["Default_Value"]?.ToString(),
                                subDoc = lstsubDoc,
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objdoctype, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Doctype.json", jsonText);

                        break;
                    }

                #endregion

                #region Facility Library
                case 10:
                    {
                        Console.WriteLine("Reading-Facility_Library table data");
                        DataSet dsReturn = dbInstance.ReadData("select facility_name,start_time,end_time,facility_city,slot_length,facility_npi,Taxonomy_Code,Taxonomy_Description,Facility_Fax,Legal_Org from facility_library");
                        Console.WriteLine("Processsing-Facility_Library table data");
                        Facility_LibraryList facility_LibraryList = new Facility_LibraryList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            facility_LibraryList.FacilityList.Add(new Facility_Library()
                            {
                                Name = item["facility_name"].ToString(),
                                City = item["facility_city"].ToString(),
                                End_Time = item["end_time"].ToString(),
                                Facility_Fax = item["Facility_Fax"].ToString(),
                                Facility_NPI = item["facility_npi"].ToString(),
                                Legal_Org = item["Legal_Org"].ToString(),
                                Primary_IP = string.Empty,
                                Secondary_IP = string.Empty,
                                Slot_Length = item["slot_length"].ToString(),
                                Start_Time = item["start_time"].ToString(),
                                Taxonomy_Code = item["Taxonomy_Code"].ToString(),
                                Taxonomy_Description = item["Taxonomy_Description"].ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(facility_LibraryList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Facility_Library.json", jsonText);
                        break;
                    }
                #endregion

                #region Room In lookup
                case 11:
                    {
                        Console.WriteLine("Reading-Room In lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("select * from room_in_lookup");
                        Console.WriteLine("Processsing-Room In lookup  table data");
                        List<DataTable> list = (from myRow in dsReturn.Tables[0].AsEnumerable()
                                                group myRow by myRow.Field<string>("facility_name")
                                    into g
                                                select g.CopyToDataTable<DataRow>()).ToList<DataTable>();

                        ExamRoomList examRoomRoot = new ExamRoomList();
                        for (int i = 0; i < list.Count; i++)
                        {
                            string facility = list[i].Rows[0].ItemArray[1].ToString();
                            List<ExamRoom> lstExamRoom = new List<ExamRoom>();
                            for (int j = 0; j < list[i].Rows.Count; j++)
                            {
                                lstExamRoom.Add(new ExamRoom()
                                {
                                    Name = list[i].Rows[j].ItemArray[2].ToString(),
                                    sortorder = list[i].Rows[j].ItemArray[9].ToString()
                                });
                            }
                            examRoomRoot.facility.Add(new Facility()
                            {
                                exam_room = lstExamRoom,
                                name = facility,
                            });
                        }

                        string jsonText = JsonConvert.SerializeObject(examRoomRoot, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Room_in_lookup.json", jsonText);
                        break;
                    }
                #endregion

                #region "Machine Technician"
                case 12:
                    {
                        Console.WriteLine("machine technician table data");
                        //CAP-3423
                        //DataSet dsReturn = dbInstance.ReadData("SELECT Machine_Technician_Library_ID, Machine_Name, Physician_Library_ID, Status, Is_General_Queue_Appoinment FROM `machine_technician_library`;");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Machine_Technician_Library_ID, Machine_Name, Physician_Library_ID, Status, Is_General_Queue_Appoinment FROM `machine_technician_library` WHERE Status = 'A';");
                        Console.WriteLine("Processsing-machine technician table data");                        
                        machine_technicianList objmachinetec = new machine_technicianList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objmachinetec.MachineTechnician.Add(new machine_technician()
                            {
                                machine_technician_library_id = item["Machine_Technician_Library_ID"]?.ToString(),
                                machine_name = item["Machine_Name"]?.ToString(),
                                Physician_Library_ID = item["Physician_Library_ID"]?.ToString(),
                                status = item["status"]?.ToString(),
                                Is_General_Queue_Appoinment = item["Is_General_Queue_Appoinment"]?.ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objmachinetec, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("machine_technician.json", jsonText);
                        break;
                    }
                #endregion

                #region "Insurance Plan"
                case 13:
                    {
                        Console.WriteLine("Insurance Plan data");
                        DataSet dsReturn = dbInstance.ReadData("select insurance_plan_id,insurance_plan_name,carrier_id,active from insurance_plan ;");
                        InsuranceplanList objinsurancePlanList = new InsuranceplanList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objinsurancePlanList.InsurancePlan.Add(new InsurancePlan()
                            {
                                insurance_plan_id = item["insurance_plan_id"]?.ToString(),
                                insurance_plan_name = item["insurance_plan_name"]?.ToString(),
                                carrier_id = item["carrier_id"]?.ToString(),
                                active = item["active"]?.ToString()
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objinsurancePlanList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Insurance_Plan.json", jsonText);                        
                        break;
                    }
                #endregion

                #region "Physician Review Protocols"
                case 14:
                    {
                        Console.WriteLine("Physician Review Protocols");
                        DataSet dsReturn = dbInstance.ReadData("SELECT p.phy_asst_user_name as phy_asst_user_name ,p.Provider_User_Name as Provider_User_Name,p.Rule as Rule,u.Physician_Library_ID as Physician_Library_ID,u.Person_Name as Person_Name FROM provider_review_rule_master p left join user u on (u.user_name =p.phy_asst_user_name)  group by  p.phy_asst_user_name;");
                        PhyAsstSpecificProtocoList objPhyAsstSpecificProtocol = new PhyAsstSpecificProtocoList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            DataSet dsPhysicianReturn = dbInstance.ReadData("select Physician_Library_ID as PhysicianLibraryID,Person_Name as PersonName from user where user_name='" + item["Provider_User_Name"] + "';");
                            List<Physician> lstPhysician = new List<Physician>();
                            foreach (DataRow item2 in dsPhysicianReturn.Tables[0].Rows)
                            {
                                lstPhysician.Add(new Physician()
                                {
                                    id = item2["PhysicianLibraryID"]?.ToString(),
                                    value = item2["PersonName"]?.ToString(),
                                    rule = item["Rule"]?.ToString()
                                });
                            }                            
                            objPhyAsstSpecificProtocol.PhyAsstSpecificProtocols.Add(new PhyAsstSpecificProtocol()
                            {
                                Physician_Assiatant_id = item["Physician_Library_ID"]?.ToString(),
                                Physician_Assiatant_value = item["Person_Name"]?.ToString(),
                                Physician = lstPhysician                                
                            });

                        }
                        string jsonText = JsonConvert.SerializeObject(objPhyAsstSpecificProtocol, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("PhysicianReviewProtocols.json", jsonText);
                        break;
                    }
                #endregion

                #region "Speciality"
                case 15:
                    {
                        Console.WriteLine("Speciality Protocols");
                        DataSet dsReturn = dbInstance.ReadData("select ucase(specialty) as specialty from physician_specialty where specialty <>'' group by specialty order by Specialty;");
                        Console.WriteLine("Speciality data");
                        SpecialityList specialityRoot = new SpecialityList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            specialityRoot.speciality.Add(new Speciality()
                            {
                                name = item["specialty"].ToString()
                            });
                        }

                        string jsonText = JsonConvert.SerializeObject(specialityRoot, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("Speciality.json", jsonText);
                        break;
                    }
                #endregion

                #region "ICD 9 To 10 Mapping"
                case 16:
                    {
                        Console.WriteLine("ICD 9 To 10 Mapping");
                        DataSet dsReturn = dbInstance.ReadData("SELECT ICD_9,concat(group_concat( concat('-',ICD_10,'-',Mapping_rule,'-',ICD_10_description) separator '|,'),'|') as icd_choices FROM `icd_9_10_mapping` where mapping_rule =10000 group by icd_9 ;");
                        Console.WriteLine("ICD 9 To 10 Mapping data Progress...");
                        Icd910MappingList icd910MappingRoot = new Icd910MappingList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            icd910MappingRoot.icd_9_10_mapping.Add(new icd_9_10_mapping()
                            {
                                icd_choices = item["icd_choices"].ToString(),
                                icd_9 = item["ICD_9"].ToString()
                            });
                        }

                        string jsonText = JsonConvert.SerializeObject(icd910MappingRoot, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("icd_9_10_mapping.json", jsonText);
                        break;
                    }
                #endregion

                #region "Physician Facility Mapping"
                case 17:
                    {
                        Console.WriteLine("Physician Facility Mapping");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Facility_Name,group_concat(Physician_ID) as phyid FROM `map_default_fac_phy` group by Facility_Name");
                        Console.WriteLine("Processsing-Physician Facility Mapping ....");                        
                        PhysicianFacilityMapping objphyMapping = new PhysicianFacilityMapping();
                        List<facility> lstfacility = new List<facility>();
                        for (int i = 0; i < dsReturn.Tables[0].Rows.Count; i++)
                        {
                            DataSet dsphy = dbInstance.ReadData("SELECT p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,m.physician_id as ID,m.status as status,m.Legal_Org as legalorg,p.Physician_NPI as npi,if(t.Machine_Technician_Library_ID is null,'0',Machine_Technician_Library_ID) as machine_technician_id,m.Facility_name FROM `map_facility_physician` m left join physician_library p on (m.physician_id =p.physician_library_id) left join user u on (m.physician_id = u.physician_library_id) left join machine_technician_library t on (m.physician_id =t.physician_library_id  and t.facility_name=m.facility_name)  where m.facility_name ='" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "' and  m.status ='Y' and u.status='A';");
                            if (dsphy.Tables[0].Rows.Count > 0)
                            {
                                List<physician> lstPhysician = new List<physician>();
                                for (int j = 0; j < dsphy.Tables[0].Rows.Count; j++)
                                {
                                    lstPhysician.Add(new physician()
                                    {
                                        prefix = dsphy.Tables[0].Rows[j].Field<string>("prefix").ToString(),
                                        firstname = dsphy.Tables[0].Rows[j].Field<string>("firstname").ToString(),
                                        middlename = dsphy.Tables[0].Rows[j].Field<string>("middlename").ToString(),
                                        lastname = dsphy.Tables[0].Rows[j].Field<string>("lastname").ToString(),
                                        suffix = dsphy.Tables[0].Rows[j].Field<string>("suffix").ToString(),
                                        username = dsphy.Tables[0].Rows[j].Field<string>("username").ToString(),
                                        ID = dsphy.Tables[0].Rows[j].ItemArray[6].ToString(),
                                        status = dsphy.Tables[0].Rows[j].Field<string>("status").ToString(),
                                        npi = dsphy.Tables[0].Rows[j].Field<string>("npi").ToString(),
                                        machine_technician_id = dsphy.Tables[0].Rows[j].Field<string>("machine_technician_id").ToString(),
                                        Legal_Org = dsphy.Tables[0].Rows[j].Field<string>("legalorg").ToString()

                                    });
                                }
                                lstfacility.Add(new facility()
                                {
                                    Physician = lstPhysician,
                                    name = dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString(),
                                    defaultphysicianid = dsReturn.Tables[0].Rows[i].Field<string>("phyid").ToString(),
                                    Legal_Org = dsphy.Tables[0].Rows[0].Field<string>("legalorg").ToString()
                                });
                            }
                        }


                        //DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,p.physician_library_id as ID,'Y' as status,p.Physician_NPI as npi from physician_library p left join user u on (p.physician_library_id = u.physician_library_id) where p.physician_library_id not in (select physician_id from map_facility_physician ) ;");
                        DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix, u.user_name as username,p.physician_library_id as ID,'Y' as status,p.Physician_NPI as npi,u.status,u.Role,u.Physician_Library_ID from physician_library p, user u where p.physician_library_id not in (select physician_id from map_facility_physician ) and p.physician_library_id = u.physician_library_id;");
                        List<physician> lstunmappedPhysician = new List<physician>();
                        for (int j = 0; j < dsunmapped.Tables[0].Rows.Count; j++)
                        {
                            lstunmappedPhysician.Add(new physician()
                            {
                                prefix = dsunmapped.Tables[0].Rows[j].Field<string>("prefix").ToString(),
                                firstname = dsunmapped.Tables[0].Rows[j].Field<string>("firstname").ToString(),
                                middlename = dsunmapped.Tables[0].Rows[j].Field<string>("middlename").ToString(),
                                lastname = dsunmapped.Tables[0].Rows[j].Field<string>("lastname").ToString(),
                                suffix = dsunmapped.Tables[0].Rows[j].Field<string>("suffix").ToString(),
                                username = dsunmapped.Tables[0].Rows[j].Field<string>("username"),
                                ID = dsunmapped.Tables[0].Rows[j].ItemArray[6].ToString(),
                                status = dsunmapped.Tables[0].Rows[j].Field<string>("status").ToString(),
                                npi = dsunmapped.Tables[0].Rows[j].Field<string>("npi")
                            });
                        }
                        
                        DataSet dsPhyAsstList = dbInstance.ReadData("SELECT  Physician_Asst_ID,Physician_ID,Default_Physician,Facility_Name FROM `map_physician_phy_assistant` where Status ='A';");
                        List<PhysicianAssistant> lstphysicianAssistant = new List<PhysicianAssistant>();
                        for (int i = 0; i < dsPhyAsstList.Tables[0].Rows.Count; i++)
                        {
                            lstphysicianAssistant.Add(new PhysicianAssistant()
                            {
                                ID = dsPhyAsstList.Tables[0].Rows[i].ItemArray[0].ToString(),
                                Physician_ID = dsPhyAsstList.Tables[0].Rows[i].ItemArray[1].ToString(),
                                Default_Physician = dsPhyAsstList.Tables[0].Rows[i].ItemArray[2].ToString(),
                                Facility_Name = dsPhyAsstList.Tables[0].Rows[i].ItemArray[3].ToString(),
                            });
                        }
                        
                        objphyMapping.PhysicianFacility = lstfacility;
                        objphyMapping.UnmappedPhysician = lstunmappedPhysician;
                        objphyMapping.PhysicianAssistant = lstphysicianAssistant;

                        string jsonText = JsonConvert.SerializeObject(objphyMapping, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("PhysicianFacilityMapping.json", jsonText);
                        break;
                    }

                #endregion

                #region "CapellaScribeLookupList"
                case 18:
                    {
                        Console.WriteLine("Reading-capella_scribe_lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Provider_User_Name, Provider_ID, Scribe_User_Name, Scribe_ID, Legal_Org FROM capella_scribe_lookup");
                        Console.WriteLine("Processsing-capella_scribe_lookup table data");
                        CapellaScribeLookupList capellaScribeLookupList = new CapellaScribeLookupList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            capellaScribeLookupList.CapellaScribeLookup.Add(new CapellaScribeLookup()
                            {
                                Legal_Org = item["Legal_Org"]?.ToString(),
                                ProviderID = item["Provider_ID"]?.ToString(),
                                ProviderUserName = item["Provider_User_Name"]?.ToString(),
                                ScribeID = item["Scribe_ID"]?.ToString(),
                                ScribeUserName = item["Scribe_User_Name"]?.ToString()
                            });
                        }

                        string jsonText = JsonConvert.SerializeObject(capellaScribeLookupList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("CapellaScribeLookupList.json", jsonText);
                        break;
                    }
                #endregion

                #region "AssessmentVitalsLookup"
                case 19:
                    {                        
                        Console.WriteLine("Reading-Assessment_vitals_lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Assessment_Vitals_Lookup_ID, Field_Name, Description, Value, ICD, Sort_Order, ICD_10, ICD_10_Description, Entity_Name, Hirarrchy, Is_Current_Encounter, Is_Current_Encounter, Is_Mutually_Exclusive, Is_Macra_Field FROM assessment_vitals_lookup");
                        Console.WriteLine("Processsing-Assessment_vitals_lookup data");                        
                        AssessmentVitalslookupList objAssessmentVitalsLookupList = new AssessmentVitalslookupList();
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            objAssessmentVitalsLookupList.Assessment_vitals_lookup.Add(new AssessmentVitalsLookup()
                            {
                                Id = item["Assessment_Vitals_Lookup_ID"]?.ToString(),
                                Field_Name = item["Field_Name"]?.ToString(),
                                Description = item["Description"]?.ToString(),
                                Value = item["Value"]?.ToString(),
                                ICD = item["ICD"]?.ToString(),
                                Sort_Order = item["Sort_Order"]?.ToString(),
                                ICD_10 = item["ICD_10"]?.ToString(),
                                ICD_10_Description = item["ICD_10_Description"]?.ToString(),
                                Entity_Name = item["Entity_Name"]?.ToString(),
                                Hirarrchy = item["Hirarrchy"]?.ToString(),
                                Is_Current_Encounter = item["Is_Current_Encounter"]?.ToString(),
                                Is_Mutually_Exclusive = item["Is_Mutually_Exclusive"]?.ToString(),
                                Is_Macra_Field = item["Is_Macra_Field"]?.ToString(),
                            });
                        }
                        string jsonText = JsonConvert.SerializeObject(objAssessmentVitalsLookupList, Newtonsoft.Json.Formatting.None);
                        ConvertXmlToJson("AssessmentVitalsLookup.json", jsonText);

                        break;
                    }
                #endregion

                #region "Vaccine_Procedure_Mapping"
                //case 20:
                //    {
                //        Console.WriteLine("Reading-Vaccine_Procedure_Mapping table data");
                //        DataSet dsReturn = dbInstance.ReadData("select group_concat(Vaccine_Procedure_Code) as Vaccine_code,Admin_Procedure_Code,Modifier from vaccine_admin_procedure_mapping group by Admin_Procedure_Code");
                //        Console.WriteLine("Processsing-Vaccine_Procedure_Mapping data");
                //        StringBuilder sbr = new StringBuilder();
                //        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<Vaccine_Procedure_MappingList>" + "\r\n");
                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {
                //            sbr.Append(@"<Vaccine_Procedure_Mapping Vaccine_Procedure_Code=" + "\"" + item["Vaccine_code"] + "\"" + " Admin_Procedure_Code=" + "\"" + item["Admin_Procedure_Code"] + "\"" + " Modifier=" + "\"" + item["Modifier"] + "\"" + " />\r\n");
                //        }
                //        sbr.Append("\r\n" + @"</Vaccine_Procedure_MappingList>");
                //        dbInstance.CreateFile(sbr, @"Vaccine_Procedure_Mapping.xml");
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Vaccine_Procedure_Mapping.xml Exported");
                //        Console.ForegroundColor = ConsoleColor.White;
                //        break;
                //    }
                #endregion

                #region "pqri"
                //case 21:
                //    {
                //        Console.WriteLine("Reading-pqri table data");
                //        DataSet dsReturn = dbInstance.ReadData("select PQRI_ID,Measure_Name,Description,Numerator,Denominator,Exclusion,Measure_No,Sort_Order from pqri_measure");
                //        Console.WriteLine("Processsing-pqri data");
                //        PqriList pqriList = new PqriList();
                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {
                //            pqriList.pqri.Add(new Pqri()
                //            {
                //                Denominator = item["Denominator"].ToString(),
                //                Description = item["Description"].ToString(),
                //                Exclusion = item["Exclusion"].ToString(),
                //                Measure_Name = item["Measure_Name"].ToString(),
                //                Measure_No = item["Measure_No"].ToString(),
                //                Numerator = item["Numerator"].ToString(),
                //                PQRI_ID = item["PQRI_ID"].ToString(),
                //                Sort_Order = item["Sort_Order"].ToString(),
                //            });
                //        }
                //        string jsonText = JsonConvert.SerializeObject(pqriList, Newtonsoft.Json.Formatting.Indented);
                //        ConvertXmlToJson("pqri.json", jsonText);
                //        break;
                //    }
                #endregion

                #region "User table - XSLT"
                case 20:
                    {
                        string stest = "85";
                        ulong testu = Convert.ToUInt64(stest);

                        Console.WriteLine("Reading-User table data");
                        DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities from user where status='A'");
                        Console.WriteLine("Processsing-User table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<UserList>" + "\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {

                            sbr.Append(@"<User User_Name=""" + item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Default_Facility=""" + item["Default_Facility"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Role=""" + item["Role"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" person_name=""" + item["person_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Default_MyQ_Days=""" + item["Default_MyQ_Days"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Is_All_Facilities=""" + item["Is_All_Facilities"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</UserList>");
                        dbInstance.CreateFileXSLT(sbr, @"User.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("User.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "All User - XSLT"

                case 21:
                    {
                        Console.WriteLine("Reading-All User table data");
                        DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities,Email_Address from user");
                        Console.WriteLine("Processsing-All User table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<UserList>" + "\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {

                            sbr.Append(@"<User User_Name=""" + item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Default_Facility=""" + item["Default_Facility"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Role=""" + item["Role"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" person_name=""" + item["person_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Default_MyQ_Days=""" + item["Default_MyQ_Days"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Is_All_Facilities=""" + item["Is_All_Facilities"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Email_Address=""" + item["Email_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</UserList>");
                        dbInstance.CreateFileXSLT(sbr, @"AllUser.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("AllUser.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Facility Library - XSLT"
                case 22:
                    {
                        Console.WriteLine("Reading-All Facility Library table data");
                        DataSet dsReturn = dbInstance.ReadData("Select Facility_Name, Facility_Primary_Code_Type, Facility_Primary_ID_Code, Facility_Address1, Facility_Address2, Facility_City, Facility_State, Facility_Zip, Facility_Specality_Code, Facility_Telephone, Facility_Fax, Facility_Email, Facility_Type, Facility_Notes, Facility_NPI, Facility_Qual, Facility_Other_ID, Slot_Length, Start_Time, End_Time, Time_Zone, Is_Room_In_Needed, POS, POS_Description, Created_By,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time, Modified_By,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Modified_Date_And_Time, Version, LabCorp_Account_Number, Quest_Account_Number, HosporClinic, County, Sort_Order, Short_Name, Fac_Type_Abbr, Taxonomy_Code, Taxonomy_Description, Healthcare_Service_Location_Code, Is_Ancillary, Legal_Org from facility_library");
                        Console.WriteLine("Processsing-All Facility Library table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<FacilityLibrary>" + "\n");
                        sbr.Append(@"<FacilityLibraryFirstList>" + "\n");

                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<FacilityLibrary Facility_Name=" + "\"" + item["Facility_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type=" + "\"" + item["Facility_Primary_Code_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code=" + "\"" + item["Facility_Primary_ID_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1=" + "\"" + item["Facility_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2=" + "\"" + item["Facility_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City=" + "\"" + item["Facility_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State=" + "\"" + item["Facility_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip=" + "\"" + item["Facility_Zip"].ToString().Trim().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code=" + "\"" + item["Facility_Specality_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone=" + "\"" + item["Facility_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax=" + "\"" + item["Facility_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email=" + "\"" + item["Facility_Email"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type=" + "\"" + item["Facility_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes=" + "\"" + item["Facility_Notes"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI=" + "\"" + item["Facility_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual=" + "\"" + item["Facility_Qual"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID=" + "\"" + item["Facility_Other_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length=" + "\"" + item["Slot_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time=" + "\"" + item["Start_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time=" + "\"" + item["End_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone=" + "\"" + item["Time_Zone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed=" + "\"" + item["Is_Room_In_Needed"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS=" + "\"" + item["POS"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description=" + "\"" + item["POS_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number=" + "\"" + item["LabCorp_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number=" + "\"" + item["Quest_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic=" + "\"" + item["HosporClinic"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County=" + "\"" + item["County"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name=" + "\"" + item["Short_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr=" + "\"" + item["Fac_Type_Abbr"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code=" + "\"" + item["Taxonomy_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description=" + "\"" + item["Taxonomy_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Healthcare_Service_Location_Code=" + "\"" + item["Healthcare_Service_Location_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Ancillary=" + "\"" + item["Is_Ancillary"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Legal_Org=" + "\"" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</FacilityLibraryFirstList>" + "\n");

                        sbr.Append(@"<FacilityLibrarySecondList>" + "\n");
                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909)581-6736").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909)581-6737").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Avenue - Pulmonary").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-6900").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 865-6300").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1880 N. ORANGE GROVE AVENUE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1880 N. Orange Grove Avenue").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 630-7158").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 630-7983").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("520 E FOOTHILL").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("520 E. Foothill Blvd., Unit # C").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 622-3065").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 784-3399").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"</FacilityLibrarySecondList>");

                        sbr.Append("\n" + @"<FacilityLibraryThirdList>" + "\n");
                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Ave. - Cardiothoracic").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-9099").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 865-8439").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 527-8110").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 581-6738").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"</FacilityLibraryThirdList>" + "\n");

                        sbr.Append(@"<FacilityLibraryFourthList>" + "\n");
                        sbr.Append(@"<FacilityLibrary Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("HAV 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Ave Suite# 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 981-0989").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 949-6214").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("1093777666").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04544790").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"</FacilityLibraryFourthList>" + "\n");
                        sbr.Append(@"</FacilityLibrary>");
                        dbInstance.CreateFileXSLT(sbr, @"Facility_Library.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("FacilityLibrary.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }

                #endregion

                #region "Insurance Plan - XSLT"
                case 23:
                    {
                        Console.WriteLine("Insurance Plan data");
                        DataSet dsReturn = dbInstance.ReadData("select insurance_plan_id,insurance_plan_name,carrier_id,active from insurance_plan ;");
                        Console.WriteLine("Processsing-Insurance Plan table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<InsurancePlanList>" + "\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<insuranceplan insurance_plan_id =" + "\"" + item["insurance_plan_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" insurance_plan_name=" + "\"" + item["insurance_plan_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" carrier_id=" + "\"" + item["carrier_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" active=" + "\"" + item["active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</InsurancePlanList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFileXSLT(sbr, @"Insurance_Plan.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Insurance_Plan.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Master Vitals - XSLT"

                //case 26:
                //    {
                //        Console.WriteLine("Reading-All Master Vitals table data");
                //        DataSet dsReturn = dbInstance.ReadData("select Master_Vitals_ID, Vital_Name, Vital_Unit, Vital_Type, Sort_Order from master_vitals");
                //        Console.WriteLine("Processsing-All Master Vitals table data");
                //        StringBuilder sbr = new StringBuilder();
                //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<MasterVitalsList>" + "\n");
                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {

                //            sbr.Append(@"<MasterVitals Id=" + "\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Vital_Name=" + "\"" + item["Vital_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Vital_Unit=" + "\"" + item["Vital_Unit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Vital_Type=" + "\"" + item["Vital_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\" />\n");
                //        }
                //        sbr.Append(@"</MasterVitalsList>");
                //        dbInstance.CreateFileXSLT(sbr, @"Master_Vitals.xml");
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Master Vitals.xml Exported");
                //        Console.ForegroundColor = ConsoleColor.White;
                //        break;
                //    }
                #endregion

                #region "Physician Id - XSLT"

                case 24:
                    {
                        Console.WriteLine("Reading-All Physician Id table data");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_ID,concat(if(p.Physician_Prefix !='',concat(p.Physician_Prefix,' '),''),if(p.Physician_First_Name !='',concat(p.Physician_First_Name,' '),''),if(p.Physician_Middle_Name !='',concat(p.Physician_Middle_Name,' '),''),if(p.Physician_Last_Name !='',concat(p.Physician_Last_Name,' '),''),if(p.Physician_Suffix !='',concat(p.Physician_Suffix,' '),'')) as Physician_Name,group_concat(s.Specialty separator ', ') as Specialties  FROM physician_library p left join physician_specialty s on (p.Physician_Library_ID = s.Physician_ID) group by  Physician_ID,Physician_Name  order by Physician_ID");
                        DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_ID,concat(p.Physician_Prefix,' ',p.Physician_First_Name,' ',p.Physician_Middle_Name,' ',p.Physician_Last_Name,' ',p.Physician_Suffix) as Physician_Name,group_concat(s.Specialty ORDER BY s.Physician_Specialty_ID separator ', ') as Specialties  FROM physician_library p left join physician_specialty s on (p.Physician_Library_ID = s.Physician_ID)  left join user u on (p.Physician_Library_ID = u.Physician_Library_ID ) where  u.Physician_Library_ID !=0   group by  Physician_ID,Physician_Name  order by Physician_ID");
                        Console.WriteLine("Processsing-All Physician Id table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<rootTag>" + "\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {

                            sbr.Append(@"<Physician Physician_ID=" + "\"" + item["Physician_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Name=" + "\"" + item["Physician_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Specialties=" + "\"" + item["Specialties"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</rootTag>");
                        dbInstance.CreateFileXSLT(sbr, @"Physician_Id.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Physician Id.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Physician Library - XSLT"

                //case 28:
                //    {
                //        Console.WriteLine("Reading-All Physician Library table data");
                //        //DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_Library_ID, Physician_Prefix, Physician_First_Name, Physician_Middle_Name, Physician_Last_Name, Physician_Suffix, Physician_Primary_Code_Type, Physician_Primary_ID_Code, Physician_Address1, Physician_Address2, Physician_City, Physician_State, Physician_Zip, Physician_Telephone, Physician_Fax, Physician_EMail, Physician_Type, Physician_Notes, Physician_NPI, Physician_Qual, Physician_Other_ID, Physician_Color, Physician_Template, State_License_Number, Group_TaxID_Number, Medicare_Provider_Number_or_CCN_Number, Medical_Provider_Number, Medical_Submitter_Number, Physician_SSN_Number, Physician_Number1, Physician_Number2, Physician_Number3, Physician_Number4,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as  Modified_Date_And_Time, Version, Sort_Order, Category, Encounter_Mode, Is_Active, Physician_Password, Taxonomy_Code, Taxonomy_Description, Physician_EMail_Password, Physician_EMail_Port, Physician_Other_EMail_Username, Physician_Other_EMail_Password, Physician_Other_EMail_Port, Company, Created_By, Modified_By, Mail_Server_Address, Physician_MDoffice_EMail_Username, Physician_MDoffice_EMail_Password, Physician_Other_EMail_Server_Address FROM physician_library as p left join user u on (u.Physician_Library_ID = p.Physician_Library_ID) where u.Role in ('Physician','Physician Assistant','Technician','Scribe')  order by p.Physician_Library_ID");
                //        DataSet dsReturn = dbInstance.ReadData("SELECT p.Physician_Library_ID as Physician_Library_ID, Physician_Prefix, Physician_First_Name, Physician_Middle_Name, Physician_Last_Name, Physician_Suffix, Physician_Primary_Code_Type, Physician_Primary_ID_Code, Physician_Address1, Physician_Address2, Physician_City, Physician_State, Physician_Zip, Physician_Telephone, Physician_Fax, Physician_EMail, Physician_Type, Physician_Notes, Physician_NPI, Physician_Qual, Physician_Other_ID, Physician_Color, Physician_Template, State_License_Number, Group_TaxID_Number, Medicare_Provider_Number_or_CCN_Number, Medical_Provider_Number, Medical_Submitter_Number, Physician_SSN_Number, Physician_Number1, Physician_Number2, Physician_Number3, Physician_Number4,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as  Modified_Date_And_Time, Version, Sort_Order, Category, Encounter_Mode, Is_Active, Physician_Password, Taxonomy_Code, Taxonomy_Description, Physician_EMail_Password, Physician_EMail_Port, Physician_Other_EMail_Username, Physician_Other_EMail_Password, Physician_Other_EMail_Port, Company, Created_By, Modified_By, Mail_Server_Address, Physician_MDoffice_EMail_Username, Physician_MDoffice_EMail_Password, Physician_Other_EMail_Server_Address FROM physician_library as p left join user u on (u.Physician_Library_ID = p.Physician_Library_ID) where u.Role in ('Physician','Physician Assistant')  order by p.Physician_Library_ID");
                //        Console.WriteLine("Processsing-All Physician Library table data");
                //        StringBuilder sbr = new StringBuilder();
                //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<rootTag>" + "\n");
                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {

                //            sbr.Append(@"<Physician_Library Physician_Library_ID=" + "\"" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Prefix=" + "\"" + item["Physician_Prefix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_First_Name=" + "\"" + item["Physician_First_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Middle_Name=" + "\"" + item["Physician_Middle_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Last_Name=" + "\"" + item["Physician_Last_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Suffix=" + "\"" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Primary_Code_Type=" + "\"" + item["Physician_Primary_Code_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Primary_ID_Code=" + "\"" + item["Physician_Primary_ID_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Address1=" + "\"" + item["Physician_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Address2=" + "\"" + item["Physician_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_City=" + "\"" + item["Physician_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_State=" + "\"" + item["Physician_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Zip=" + "\"" + item["Physician_Zip"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Telephone=" + "\"" + item["Physician_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Fax=" + "\"" + item["Physician_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_EMail=" + "\"" + item["Physician_EMail"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Type=" + "\"" + item["Physician_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Notes=" + "\"" + item["Physician_Notes"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_NPI=" + "\"" + item["Physician_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Qual=" + "\"" + item["Physician_Qual"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Other_ID=" + "\"" + item["Physician_Other_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Color=" + "\"" + item["Physician_Color"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Template=" + "\"" + item["Physician_Template"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" State_License_Number=" + "\"" + item["State_License_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Group_TaxID_Number=" + "\"" + item["Group_TaxID_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Medicare_Provider_Number_or_CCN_Number=" + "\"" + item["Medicare_Provider_Number_or_CCN_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Medical_Provider_Number=" + "\"" + item["Medical_Provider_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Medical_Submitter_Number=" + "\"" + item["Medical_Submitter_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_SSN_Number=" + "\"" + item["Physician_SSN_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Number1=" + "\"" + item["Physician_Number1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Number2=" + "\"" + item["Physician_Number2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Number3=" + "\"" + item["Physician_Number3"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Number4=" + "\"" + item["Physician_Number4"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Category=" + "\"" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Encounter_Mode=" + "\"" + item["Encounter_Mode"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Is_Active=" + "\"" + item["Is_Active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Password=" + "\"" + item["Physician_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Taxonomy_Code=" + "\"" + item["Taxonomy_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Taxonomy_Description=" + "\"" + item["Taxonomy_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_EMail_Password=" + "\"" + item["Physician_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_EMail_Port=" + "\"" + item["Physician_EMail_Port"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Other_EMail_Username=" + "\"" + item["Physician_Other_EMail_Username"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Other_EMail_Password=" + "\"" + item["Physician_Other_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Other_EMail_Port=" + "\"" + item["Physician_Other_EMail_Port"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Company=" + "\"" + item["Company"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Mail_Server_Address=" + "\"" + item["Mail_Server_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_MDoffice_EMail_Username=" + "\"" + item["Physician_MDoffice_EMail_Username"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_MDoffice_EMail_Password=" + "\"" + item["Physician_MDoffice_EMail_Password"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Physician_Other_EMail_Server_Address=" + "\"" + item["Physician_Other_EMail_Server_Address"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\" />\n");
                //        }
                //        sbr.Append(@"</rootTag>");
                //        dbInstance.CreateFileXSLT(sbr, @"Physician_Library.xml");
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Physician Library.xml Exported");
                //        Console.ForegroundColor = ConsoleColor.White;
                //        break;
                //    }
                #endregion

                #region "Physician Address - XSLT"
                case 25:
                    {
                        Console.WriteLine("Reading-Physician Address table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id)  left join map_facility_physician m on (pl.Physician_Library_ID= m.Physician_ID) group by pl.Physician_Library_ID");
                        Console.WriteLine("Processsing-Physician Address table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<PhysicianAddress>" + "\n");
                        //string tempSpec;
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {

                            sbr.Append(@"<p" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                " Physician_Address1=\"" + item["Physician_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Address2=""" + item["Physician_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_City=""" + item["Physician_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_State=""" + item["Physician_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Zip=""" + item["Physician_Zip"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Telephone=""" + item["Physician_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Fax=""" + item["Physician_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Specialties=""" + item["Specialties"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_NPI=""" + item["Physician_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_EMail=""" + item["Physician_EMail"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_prefix=""" + item["Physician_prefix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_First_Name=""" + item["Physician_First_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Last_Name=""" + item["Physician_Last_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Type=""" + item["Physician_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Facility_Name=""" + item["Facility_Name"].ToString().ToUpper().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Company=""" + item["Company"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Category=""" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Middle_Name=""" + item["Physician_Middle_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Suffix=""" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\n");
                        }

                        sbr.Append(@"</PhysicianAddress>");
                        dbInstance.CreateFileXSLT(sbr, @"PhysicianAddressDetails.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("PhysicianAddressDetails.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;

                    }
                #endregion

                #region "Procedure Code Library - XSLT"
                //case 29:
                //    {
                //        Console.WriteLine("Reading-Procedure Code Library table data");
                //        DataSet dsReturn = dbInstance.ReadData("SELECT Procedure_Code, Modifier, Procedure_Charge, Procedure_Allowed, Procedure_Adjust, Procedure_Code_Description, Procedure_Contract_ID, Procedure_CMN_Req, Procedure_Type, Procedure_Product_Code, CVX_Code, CVX_Code_Description,Created_By,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time, Modified_By,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Modified_Date_And_Time, Version, Order_Group_Name, Sort_Order, Short_Description, Is_Active,cast(date_format(From_Date,'%Y-%m-%d %h:%i:%s') as char(100)) as  From_Date,cast(date_format(To_Date,'%Y-%m-%d %h:%i:%s') as char(100)) as  To_Date, Category, Default_Dose FROM procedure_code_library");
                //        Console.WriteLine("Processsing-Procedure Code Library table data");
                //        StringBuilder sbr = new StringBuilder();
                //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<rootTag>" + "\n");
                //        //string tempSpec;
                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {

                //            sbr.Append(@"<ProcedureCode Procedure_Code=" + "\"" + item["Procedure_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Modifier=" + "\"" + item["Modifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Charge=" + "\"" + item["Procedure_Charge"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Allowed=" + "\"" + item["Procedure_Allowed"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Adjust=" + "\"" + item["Procedure_Adjust"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Code_Description=" + "\"" + item["Procedure_Code_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Contract_ID=" + "\"" + item["Procedure_Contract_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_CMN_Req=" + "\"" + item["Procedure_CMN_Req"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Type=" + "\"" + item["Procedure_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Procedure_Product_Code=" + "\"" + item["Procedure_Product_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" CVX_Code=" + "\"" + item["CVX_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" CVX_Code_Description=" + "\"" + item["CVX_Code_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Order_Group_Name=" + "\"" + item["Order_Group_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Short_Description=" + "\"" + item["Short_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Is_Active=" + "\"" + item["Is_Active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" From_Date=" + "\"" + item["From_Date"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" To_Date=" + "\"" + item["To_Date"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Category=" + "\"" + item["Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + @" Default_Dose=" + "\"" + item["Default_Dose"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\n");
                //        }

                //        sbr.Append(@"</rootTag>");                        
                //        dbInstance.CreateFileXSLT(sbr, @"Procedure_Code_Library.xml");
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Procedure_Code_Library.xml Exported");
                //        Console.ForegroundColor = ConsoleColor.White;

                //        break;

                //    }
                #endregion

                #region "Dynamic Screen - XSLT"

                //case 31:
                //    {
                //        Console.WriteLine("Reading-Dynamic Screen table data");
                //        DataSet dsReturn = dbInstance.ReadData("select Dynamic_Screen_ID,SCN_ID,Master_Vitals_ID,Control_Name,Control_Type,Display_Text,LookUp_Field,Table_Name,Column_Name,Mandatory,Minimum_Value,Maximum_Value,Column_Span,Is_Editable,LookUp_Method,Utility_Method,Parent_Control_ID,Maximum_Length,Allow_Decimal,Sort_Order,Control_Content_Type,Loinc_Identifier,Acurus_Result_Code,Acurus_Result_Description,Is_Flow_Sheet_Required,Control_Name_Thin_Client,Column_Span_Thin_Client,LookUp_Method_Thin_Client,Snomed_Code,Is_Macra_Field from dynamic_screen ");
                //        Console.WriteLine("Processsing-Dynamic Screen table data");
                //        StringBuilder sbr = new StringBuilder();
                //        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\n" + "<DynamicScreenList>" + "\n");

                //        foreach (DataRow item in dsReturn.Tables[0].Rows)
                //        {
                //            sbr.Append(@"<DynamicScreen" + " Dynamic_Screen_ID=\"" + item["Dynamic_Screen_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Screen_ID=\"" + item["SCN_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Master_Vitals_ID=\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Control_Name=\"" + item["Control_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Control_Type=\"" + item["Control_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Display_Text=\"" + item["Display_Text"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " LookUp_Field=\"" + item["LookUp_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Table_Name=\"" + item["Table_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Column_Name=\"" + item["Column_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Mandatory=\"" + item["Mandatory"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Minimum_Value=\"" + item["Minimum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Maximum_Value=\"" + item["Maximum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Column_Span=\"" + item["Column_Span"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Is_Editable=\"" + item["Is_Editable"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " LookUp_Method=\"" + item["LookUp_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Utility_Method=\"" + item["Utility_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Parent_Control_ID=\"" + item["Parent_Control_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Maximum_Length=\"" + item["Maximum_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Allow_Decimal=\"" + item["Allow_Decimal"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Sort_Order=\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Control_Content_Type=\"" + item["Control_Content_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Loinc_Identifier=\"" + item["Loinc_Identifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Acurus_Result_Code=\"" + item["Acurus_Result_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Acurus_Result_Description=\"" + item["Acurus_Result_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Is_Flow_Sheet_Required=\"" + item["Is_Flow_Sheet_Required"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Control_Name_Thin_Client=\"" + item["Control_Name_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Column_Span_Thin_Client=\"" + item["Column_Span_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " LookUp_Method_Thin_Client=\"" + item["LookUp_Method_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Snomed_Code=\"" + item["Snomed_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + " Is_Macra_Field=\"" + item["Is_Macra_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                //                "\"" + "/>" + "\n");
                //        }
                //        sbr.Append(@"</DynamicScreenList>");
                //        dbInstance.CreateFileXSLT(sbr, @"Dynamic_Screen.xml");
                //        Console.ForegroundColor = ConsoleColor.Red;
                //        Console.WriteLine("Dynamic_Screen.xml Exported");
                //        Console.ForegroundColor = ConsoleColor.White;
                //        break;
                //    }

                #endregion

                #region "Vitals Height - XSLT"

                case 26:
                    {
                        Console.WriteLine("Reading-All Vitals Height table data");
                        Console.WriteLine("Processsing-All Vitals Height table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<VitalTable>" + "\n" + "<Vitals>" + "\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("1") + "\"" + " display=" + "\"" + ("0 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("2") + "\"" + " display=" + "\"" + ("0 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("3") + "\"" + " display=" + "\"" + ("0 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("4") + "\"" + " display=" + "\"" + ("0 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("5") + "\"" + " display=" + "\"" + ("0 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("6") + "\"" + " display=" + "\"" + ("0 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("7") + "\"" + " display=" + "\"" + ("0 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("8") + "\"" + " display=" + "\"" + ("0 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("9") + "\"" + " display=" + "\"" + ("0 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("10") + "\"" + " display=" + "\"" + ("0 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("11") + "\"" + " display=" + "\"" + ("0 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("12") + "\"" + " display=" + "\"" + ("1 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("13") + "\"" + " display=" + "\"" + ("1 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("14") + "\"" + " display=" + "\"" + ("1 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("15") + "\"" + " display=" + "\"" + ("1 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("16") + "\"" + " display=" + "\"" + ("1 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("17") + "\"" + " display=" + "\"" + ("1 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("18") + "\"" + " display=" + "\"" + ("1 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("19") + "\"" + " display=" + "\"" + ("1 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("20") + "\"" + " display=" + "\"" + ("1 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("21") + "\"" + " display=" + "\"" + ("1 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("22") + "\"" + " display=" + "\"" + ("1 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("23") + "\"" + " display=" + "\"" + ("1 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("24") + "\"" + " display=" + "\"" + ("2 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("25") + "\"" + " display=" + "\"" + ("2 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("26") + "\"" + " display=" + "\"" + ("2 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("27") + "\"" + " display=" + "\"" + ("2 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("28") + "\"" + " display=" + "\"" + ("2 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("29") + "\"" + " display=" + "\"" + ("2 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("30") + "\"" + " display=" + "\"" + ("2 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("31") + "\"" + " display=" + "\"" + ("2 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("32") + "\"" + " display=" + "\"" + ("2 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("33") + "\"" + " display=" + "\"" + ("2 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("34") + "\"" + " display=" + "\"" + ("2 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("35") + "\"" + " display=" + "\"" + ("2 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("36") + "\"" + " display=" + "\"" + ("3 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("37") + "\"" + " display=" + "\"" + ("3 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("38") + "\"" + " display=" + "\"" + ("3 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("39") + "\"" + " display=" + "\"" + ("3 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("40") + "\"" + " display=" + "\"" + ("3 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("41") + "\"" + " display=" + "\"" + ("3 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("42") + "\"" + " display=" + "\"" + ("3 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("43") + "\"" + " display=" + "\"" + ("3 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("44") + "\"" + " display=" + "\"" + ("3 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("45") + "\"" + " display=" + "\"" + ("3 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("46") + "\"" + " display=" + "\"" + ("3 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("47") + "\"" + " display=" + "\"" + ("3 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("48") + "\"" + " display=" + "\"" + ("4 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("49") + "\"" + " display=" + "\"" + ("4 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("50") + "\"" + " display=" + "\"" + ("4 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("51") + "\"" + " display=" + "\"" + ("4 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("52") + "\"" + " display=" + "\"" + ("4 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("53") + "\"" + " display=" + "\"" + ("4 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("54") + "\"" + " display=" + "\"" + ("4 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("55") + "\"" + " display=" + "\"" + ("4 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("56") + "\"" + " display=" + "\"" + ("4 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("57") + "\"" + " display=" + "\"" + ("4 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("58") + "\"" + " display=" + "\"" + ("4 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("59") + "\"" + " display=" + "\"" + ("4 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("60") + "\"" + " display=" + "\"" + ("5 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("61") + "\"" + " display=" + "\"" + ("5 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("62") + "\"" + " display=" + "\"" + ("5 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("63") + "\"" + " display=" + "\"" + ("5 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("64") + "\"" + " display=" + "\"" + ("5 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("65") + "\"" + " display=" + "\"" + ("5 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("66") + "\"" + " display=" + "\"" + ("5 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("67") + "\"" + " display=" + "\"" + ("5 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("68") + "\"" + " display=" + "\"" + ("5 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("69") + "\"" + " display=" + "\"" + ("5 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("70") + "\"" + " display=" + "\"" + ("5 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("71") + "\"" + " display=" + "\"" + ("5 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("72") + "\"" + " display=" + "\"" + ("6 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("73") + "\"" + " display=" + "\"" + ("6 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("74") + "\"" + " display=" + "\"" + ("6 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("75") + "\"" + " display=" + "\"" + ("6 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("76") + "\"" + " display=" + "\"" + ("6 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("77") + "\"" + " display=" + "\"" + ("6 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("78") + "\"" + " display=" + "\"" + ("6 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("79") + "\"" + " display=" + "\"" + ("6 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("80") + "\"" + " display=" + "\"" + ("6 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("81") + "\"" + " display=" + "\"" + ("6 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("82") + "\"" + " display=" + "\"" + ("6 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("83") + "\"" + " display=" + "\"" + ("6 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("84") + "\"" + " display=" + "\"" + ("7 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("85") + "\"" + " display=" + "\"" + ("7 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("86") + "\"" + " display=" + "\"" + ("7 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("87") + "\"" + " display=" + "\"" + ("7 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("88") + "\"" + " display=" + "\"" + ("7 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("89") + "\"" + " display=" + "\"" + ("7 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("90") + "\"" + " display=" + "\"" + ("7 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("91") + "\"" + " display=" + "\"" + ("7 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("92") + "\"" + " display=" + "\"" + ("7 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("93") + "\"" + " display=" + "\"" + ("7 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("94") + "\"" + " display=" + "\"" + ("7 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("95") + "\"" + " display=" + "\"" + ("7 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("96") + "\"" + " display=" + "\"" + ("8 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("97") + "\"" + " display=" + "\"" + ("8 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("98") + "\"" + " display=" + "\"" + ("8 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("99") + "\"" + " display=" + "\"" + ("8 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("100") + "\"" + " display=" + "\"" + ("8 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("101") + "\"" + " display=" + "\"" + ("8 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("102") + "\"" + " display=" + "\"" + ("8 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("103") + "\"" + " display=" + "\"" + ("8 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("104") + "\"" + " display=" + "\"" + ("8 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("105") + "\"" + " display=" + "\"" + ("8 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("106") + "\"" + " display=" + "\"" + ("8 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("107") + "\"" + " display=" + "\"" + ("8 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("108") + "\"" + " display=" + "\"" + ("9 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("109") + "\"" + " display=" + "\"" + ("9 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("110") + "\"" + " display=" + "\"" + ("9 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("111") + "\"" + " display=" + "\"" + ("9 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("112") + "\"" + " display=" + "\"" + ("9 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("113") + "\"" + " display=" + "\"" + ("9 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("114") + "\"" + " display=" + "\"" + ("9 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("115") + "\"" + " display=" + "\"" + ("9 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("116") + "\"" + " display=" + "\"" + ("9 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("117") + "\"" + " display=" + "\"" + ("9 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("118") + "\"" + " display=" + "\"" + ("9 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("119") + "\"" + " display=" + "\"" + ("9 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("120") + "\"" + " display=" + "\"" + ("10 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("121") + "\"" + " display=" + "\"" + ("10 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("122") + "\"" + " display=" + "\"" + ("10 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("123") + "\"" + " display=" + "\"" + ("10 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("124") + "\"" + " display=" + "\"" + ("10 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("125") + "\"" + " display=" + "\"" + ("10 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("126") + "\"" + " display=" + "\"" + ("10 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("127") + "\"" + " display=" + "\"" + ("10 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("128") + "\"" + " display=" + "\"" + ("10 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("129") + "\"" + " display=" + "\"" + ("10 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("130") + "\"" + " display=" + "\"" + ("10 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("131") + "\"" + " display=" + "\"" + ("10 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("132") + "\"" + " display=" + "\"" + ("11 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("133") + "\"" + " display=" + "\"" + ("11 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("134") + "\"" + " display=" + "\"" + ("11 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("135") + "\"" + " display=" + "\"" + ("11 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("136") + "\"" + " display=" + "\"" + ("11 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("137") + "\"" + " display=" + "\"" + ("11 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("138") + "\"" + " display=" + "\"" + ("11 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("139") + "\"" + " display=" + "\"" + ("11 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("140") + "\"" + " display=" + "\"" + ("11 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("141") + "\"" + " display=" + "\"" + ("11 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("142") + "\"" + " display=" + "\"" + ("11 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("143") + "\"" + " display=" + "\"" + ("11 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("144") + "\"" + " display=" + "\"" + ("12 feet 0") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("145") + "\"" + " display=" + "\"" + ("12 feet 1") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("146") + "\"" + " display=" + "\"" + ("12 feet 2") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("147") + "\"" + " display=" + "\"" + ("12 feet 3") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("148") + "\"" + " display=" + "\"" + ("12 feet 4") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("149") + "\"" + " display=" + "\"" + ("12 feet 5") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("150") + "\"" + " display=" + "\"" + ("12 feet 6") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("151") + "\"" + " display=" + "\"" + ("12 feet 7") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("152") + "\"" + " display=" + "\"" + ("12 feet 8") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("153") + "\"" + " display=" + "\"" + ("12 feet 9") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("154") + "\"" + " display=" + "\"" + ("12 feet 10") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");
                        sbr.Append(@"<Height Value=" + "\"" + ("155") + "\"" + " display=" + "\"" + ("12 feet 11") + "\"" + " unit=" + "\"" + ("inches") + "\" />\n");

                        sbr.Append(@"</Vitals>" + "\n" + "</VitalTable>");
                        dbInstance.CreateFileXSLT(sbr, @"Vitals_Height.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vitals_Height.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Facility Library Arc - XSLT"
                case 27:
                    {
                        Console.WriteLine("Reading-All Facility Library Arc table data");
                        DataSet dsReturn = dbInstance.ReadData("Select Facility_Name, Facility_Primary_Code_Type, Facility_Primary_ID_Code, Facility_Address1, Facility_Address2, Facility_City, Facility_State, Facility_Zip, Facility_Specality_Code, Facility_Telephone, Facility_Fax, Facility_Email, Facility_Type, Facility_Notes, Facility_NPI, Facility_Qual, Facility_Other_ID, Slot_Length, Start_Time, End_Time, Time_Zone, Is_Room_In_Needed, POS, POS_Description, Created_By,cast(date_format(Created_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Created_Date_And_Time, Modified_By,cast(date_format(Modified_Date_And_Time,'%Y-%m-%d %h:%i:%s') as char(100)) as Modified_Date_And_Time, Version, LabCorp_Account_Number, Quest_Account_Number, HosporClinic, County, Sort_Order, Short_Name, Fac_Type_Abbr, Taxonomy_Code, Taxonomy_Description, Healthcare_Service_Location_Code, Is_Ancillary, Legal_Org from Facility_Library_Arc");
                        Console.WriteLine("Processsing-All Facility Library Arc table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""ISO-8859-15""?>" + "\n" + "<FacilityLibraryArc>" + "\n");
                        sbr.Append(@"<FacilityLibraryArcFirstList>" + "\n");

                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<FacilityLibraryArc Facility_Name=" + "\"" + item["Facility_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type=" + "\"" + item["Facility_Primary_Code_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code=" + "\"" + item["Facility_Primary_ID_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1=" + "\"" + item["Facility_Address1"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2=" + "\"" + item["Facility_Address2"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City=" + "\"" + item["Facility_City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State=" + "\"" + item["Facility_State"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip=" + "\"" + item["Facility_Zip"].ToString().Trim().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code=" + "\"" + item["Facility_Specality_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone=" + "\"" + item["Facility_Telephone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax=" + "\"" + item["Facility_Fax"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email=" + "\"" + item["Facility_Email"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type=" + "\"" + item["Facility_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes=" + "\"" + item["Facility_Notes"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI=" + "\"" + item["Facility_NPI"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual=" + "\"" + item["Facility_Qual"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID=" + "\"" + item["Facility_Other_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length=" + "\"" + item["Slot_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time=" + "\"" + item["Start_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time=" + "\"" + item["End_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone=" + "\"" + item["Time_Zone"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed=" + "\"" + item["Is_Room_In_Needed"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS=" + "\"" + item["POS"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description=" + "\"" + item["POS_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By=" + "\"" + item["Created_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time=" + "\"" + item["Created_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By=" + "\"" + item["Modified_By"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time=" + "\"" + item["Modified_Date_And_Time"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version=" + "\"" + item["Version"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number=" + "\"" + item["LabCorp_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number=" + "\"" + item["Quest_Account_Number"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic=" + "\"" + item["HosporClinic"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County=" + "\"" + item["County"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order=" + "\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name=" + "\"" + item["Short_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr=" + "\"" + item["Fac_Type_Abbr"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code=" + "\"" + item["Taxonomy_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description=" + "\"" + item["Taxonomy_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Healthcare_Service_Location_Code=" + "\"" + item["Healthcare_Service_Location_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Ancillary=" + "\"" + item["Is_Ancillary"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Legal_Org=" + "\"" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        }
                        sbr.Append(@"</FacilityLibraryArcFirstList>" + "\n");

                        sbr.Append(@"<FacilityLibraryArcSecondList>" + "\n");
                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909)581-6736").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909)581-6737").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Avenue - Pulmonary").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-6900").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 865-6300").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("1880 N. ORANGE GROVE AVENUE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1880 N. Orange Grove Avenue").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 630-7158").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 630-7983").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("520 E FOOTHILL").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("520 E. Foothill Blvd., Unit # C").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 622-3065").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 784-3399").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"</FacilityLibraryArcSecondList>");

                        sbr.Append("\n" + @"<FacilityLibraryArcThirdList>" + "\n");
                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("1940 N ORANGE GROVE").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("1940 N. Orange Grove Ave. - Cardiothoracic").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("POMONA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91767-3008").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 865-9099").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 865-8439").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Avenue, Suite 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 527-8110").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 581-6738").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Slot_Length =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Start_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " End_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Time_Zone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Room_In_Needed =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " POS_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Created_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Modified_Date_And_Time =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Version =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " LabCorp_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Quest_Account_Number =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Sort_Order =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("9190 HAVEN AVE II FLOOR SUITE# 210").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 II Floor, Suite# 210, Haven Ave").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2018-01-23 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("0001-01-01 00:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04281070").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");
                        sbr.Append(@"</FacilityLibraryArcThirdList>" + "\n");

                        sbr.Append(@"<FacilityLibraryArcFourthList>" + "\n");
                        sbr.Append(@"<FacilityLibraryArc Facility_Name =" + "\"" + ("9190 HAVEN AVE 1ST FLR").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_Code_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Primary_ID_Code =" + "\"" + ("HAV 101").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address1 =" + "\"" + ("9190 Haven Ave Suite# 102").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Address2 =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_City =" + "\"" + ("RANCHO CUCAMONGA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_State =" + "\"" + ("CA").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Zip =" + "\"" + ("91730-5431").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Specality_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Telephone =" + "\"" + ("(909) 981-0989").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Fax =" + "\"" + ("(909) 949-6214").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Email =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Type =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Notes =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_NPI =" + "\"" + ("1093777666").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Qual =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Facility_Other_ID =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Slot_Length =" + "\"" + ("5").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Start_Time =" + "\"" + ("08:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " End_Time =" + "\"" + ("17:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Time_Zone =" + "\"" + ("(GMT-08:00) PACIFIC TIME (US & CANADA);TIJUANA").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Room_In_Needed =" + "\"" + ("Y").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS =" + "\"" + ("11").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " POS_Description =" + "\"" + ("OFFICE VISIT").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Created_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_By =" + "\"" + ("Acurus").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Modified_Date_And_Time =" + "\"" + ("2011-05-25 14:00:00").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Version =" + "\"" + ("1").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LabCorp_Account_Number =" + "\"" + ("04544790").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Quest_Account_Number =" + "\"" + ("91767810").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " HosporClinic =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " County =" + "\"" + ("").Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order =" + "\"" + ("9999").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Short_Name =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Fac_Type_Abbr =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Taxonomy_Description =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Healthcare_Service_Location_Code =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Is_Ancillary =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                //"\"" + " Legal_Org =" + "\"" + ("").ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\" />\n");

                        sbr.Append(@"</FacilityLibraryArcFourthList>" + "\n");
                        sbr.Append(@"</FacilityLibraryArc>");
                        dbInstance.CreateFileXSLT(sbr, @"Facility_Library_Arc.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("FacilityLibraryArc.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                default:

                    Console.WriteLine("You are Completed Now");
                    break;



            }
        }

        private static void ConvertXmlToJson(string fileName, string jsonText)
        {
            try
            {
                //CAP-3711
                //string IISServer1 = ConfigurationManager.AppSettings["IISServer1"];               
                //string IISServer2 = ConfigurationManager.AppSettings["IISServer2"];
                //if (!string.IsNullOrEmpty(IISServer1))
                //{
                //    string jsonFilePath = IISServer1 + fileName;
                //    if (!File.Exists(jsonFilePath))
                //    {
                //        File.WriteAllText(jsonFilePath, jsonText);
                //    }
                //    else
                //    {
                //        if (Directory.Exists(Path.Combine(IISServer1, "BK")))
                //        {
                //            File.Copy(jsonFilePath, Path.Combine(IISServer1, "BK", fileName), true);
                //        }
                //        string tempFilePath = IISServer1 + fileName + ".tmp";
                //        File.WriteAllText(tempFilePath, jsonText);

                //        File.Replace(tempFilePath, jsonFilePath, null);
                //    }
                //}
                //if (!string.IsNullOrEmpty(IISServer2))
                //{
                //    string jsonFilePath = IISServer2 + fileName;
                //    if (!File.Exists(jsonFilePath))
                //    {
                //        File.WriteAllText(jsonFilePath, jsonText);
                //    }
                //    else
                //    {
                //        if (Directory.Exists(Path.Combine(IISServer2, "BK")))
                //        {
                //            File.Copy(jsonFilePath, Path.Combine(IISServer2, "BK", fileName), true);
                //        }
                //        string tempFilePath = IISServer2 + fileName + ".tmp";
                //        File.WriteAllText(tempFilePath, jsonText);

                //        File.Replace(tempFilePath, jsonFilePath, null);
                //    }
                //}
                var iisServers = ConfigurationManager.AppSettings.AllKeys.Where(k => k.StartsWith("IISServer")).Select(k => ConfigurationManager.AppSettings[k]).ToList();
                foreach (var item in iisServers)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        string jsonFilePath = item + fileName;
                        if (!File.Exists(jsonFilePath))
                        {
                            File.WriteAllText(jsonFilePath, jsonText);
                        }
                        else
                        {
                            if (Directory.Exists(Path.Combine(item, "BK")))
                            {
                                File.Copy(jsonFilePath, Path.Combine(item, "BK", fileName), true);
                            }
                            string tempFilePath = item + fileName + ".tmp";
                            File.WriteAllText(tempFilePath, jsonText);

                            File.Replace(tempFilePath, jsonFilePath, null);
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(fileName + " Exported");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    //public class DBConnector
    //{
    //    MySqlDataAdapter MyDataAdap = null;

    //    private string ReadConnection()
    //    {
    //        string ConnectionData;
    //        ConnectionData = ConfigurationManager.ConnectionStrings["local"].ConnectionString;
    //        return ConnectionData;
    //    }

    //    public DataSet ReadData(string Query)
    //    {
    //        DataSet DsReturn = new DataSet();
    //        MyDataAdap = new MySqlDataAdapter(Query, ReadConnection());
    //        MyDataAdap.Fill(DsReturn);
    //        return DsReturn;
    //    }

    //    public bool CreateFile(StringBuilder sbrContent, string FileName)
    //    {
    //        bool status = false;


    //        string OutputDir = ConfigurationManager.AppSettings["Output"];

    //        if (!Directory.Exists(OutputDir))
    //        {
    //            Directory.CreateDirectory(OutputDir);

    //        }

    //        string OutputFile = ConfigurationManager.AppSettings["Output"] + FileName;

    //        System.IO.File.WriteAllText(OutputFile, sbrContent.ToString());

    //        return status;

    //    }

    //}
}
