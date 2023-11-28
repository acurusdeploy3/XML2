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
            Console.WriteLine("\n1 -- User table\r\n\n2 -- Lab List\r\n\n3 -- Lab Location\r\n\n4 -- Master Vitals\r\n\n5 -- Physician POV\r\n\n6 -- Physician Address Details\r\n\n7 -- Questionarie Lookup\r\n\n8 -- Dynamic Screen\r\n\n9 -- Doctype\r\n\n10 -- Facility_name\r\n\n11 -- Room In lookup\r\n\n12 -- machine_technician\r\n\n13 -- Insurance Plan\r\n\n14 -- Physician Review Protocols\r\n\n15 -- Speciality\r\n\n16 -- ICD 9 To 10 Mapping -- Speciality\r\n\n17 -- Physician Facility mapping\r\n\n18 -- CapellaScribeLookupList\r\n\n19 -- AssessmentVitalsLookup\r\n\n20 -- Vaccine_Procedure_Mapping\r\n\n21 -- pqri\r\n\n22 -- AllUser Table");

            int choice = -1;
            while (choice != 0)
            {

                choice = Convert.ToInt32(Console.ReadLine());

                switch_method(choice);
            }



            Console.Read();
            goto Menu;
        }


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
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<UserList>" + "\r\n");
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
                                "\" />\r\n");
                        }
                        sbr.Append("\r\n" + @"</UserList>");
                        dbInstance.CreateFile(sbr, @"User.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("User.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<User User_Name="RAJESH" Default_Facility="1904 N OG AVE" Physician_Library_ID="0" Role="Front Office" person_name="Rajesh" />

                        break;
                    }
                #endregion

                #region "lablist table"


                case 2:
                    {
                        Console.WriteLine("Reading-labList table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Lab_ID,Lab_Name,Lab_Type,Sort_order FROM `lab`;");
                        Console.WriteLine("Processsing-lab table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<LabList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<Lab id=""" + item["Lab_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" name=""" + item["Lab_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" type=""" + item["Lab_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" sort_order=""" + item["Sort_order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"  />\r\n");
                        }
                        sbr.Append("\r\n" + @"</LabList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"LabList.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("LabList.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />
                        //					<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />

                        break;
                    }
                #endregion

                #region "lab location table"
                case 3:
                    {
                        Console.WriteLine("Reading-lab location table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Lab_location_Id,Location_name,Lab_Id,City,Fax_No FROM `lab_location`;");
                        Console.WriteLine("Processsing-lab table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<LabLocationList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<LabLocation id=""" + item["Lab_location_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" locationname=""" + item["Location_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" labid=""" + item["Lab_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" city=""" + item["City"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" fax_no=""" + item["Fax_No"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"/>\r\n");
                        }
                        sbr.Append("\r\n" + @"</LabLocationList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"LabLocationList.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("LabLocationList.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<Lab id="4" name="CentreLake Imaging &amp; Oncology" type="IMAGE" />

                        break;
                    }

                #endregion

                #region "Master Vitals table"


                case 4:
                    {
                        Console.WriteLine("Reading-Master Vitals table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT master_vitals_Id,Vital_Name,Vital_Unit,Vital_Type,Sort_Order FROM `master_vitals`;");
                        Console.WriteLine("Processsing-Master Vitals table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<MasterVitalsList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<MasterVitals Id=""" + item["master_vitals_Id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Vital_Name=""" + item["Vital_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Vital_Unit=""" + item["Vital_Unit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Vital_Type=""" + item["Vital_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Sort_Order=""" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"/>\r\n");
                        }
                        sbr.Append("\r\n" + @"</MasterVitalsList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Master_Vitals.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Master_Vitals.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<MasterVitals Id="1" Vital_Name="Height" Vital_Unit="Ft Inch" Vital_Type="Standard" Sort_Order="2" />

                        break;

                    }
                #endregion

                #region "Physician POV table"


                case 5:
                    {
                        Console.WriteLine("Reading-Physician POV table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT  Physician_ID, Purpose_of_Visit, Duration, Sort_Order, Default_Value, Description,Legal_Org FROM physician_pov");
                        Console.WriteLine("Processsing-Physician POV table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhyList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<P" + item["Physician_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                " Purpose_of_Visit=\"" + item["Purpose_of_Visit"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Duration=""" + item["Duration"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Sort_Order=""" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Description=""" + item["Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Default_Value=""" + item["Default_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Legal_Org=""" + item["Legal_Org"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"/>\r\n");
                        }
                        sbr.Append("\r\n" + @"</PhyList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Physician_POV.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Physician_POV.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<P100 Purpose_of_Visit="Ancillary visit" Duration="10" Sort_Order="1" Description="X-ray, ECG, Echo, Ultrasound visit" Default_Value="Established patient"/>

                        break;

                    }
                #endregion

                #region "Physician Address"
                case 6:
                    {
                        //comment by saravanan
                        //Console.WriteLine("Reading-Physician Address table data");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id) group by pl.Physician_Library_ID");
                        //Console.WriteLine("Processsing-Physician Address table data");
                        //StringBuilder sbr = new StringBuilder();
                        //sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhysicianAddress>" + "\r\n");
                        ////string tempSpec;
                        //foreach (DataRow item in dsReturn.Tables[0].Rows)
                        //{

                        //    sbr.Append(@"<p" + item["Physician_Library_ID"] + " Physician_Address1=\"" + item["Physician_Address1"] + "\"" + @" Physician_Address2=""" + item["Physician_Address2"] + "\"" + @" Physician_City=""" + item["Physician_City"] + "\"" + @" Physician_State=""" + item["Physician_State"] + "\"" + @" Physician_Zip=""" + item["Physician_Zip"] + "\"" + @" Physician_Telephone=""" + item["Physician_Telephone"] + "\"" + @" Physician_Fax=""" + item["Physician_Fax"] + "\"" + @" Specialties=""" + item["Specialties"] + "\"" + @" Physician_NPI=""" + item["Physician_NPI"] + "\"" + @" Physician_EMail=""" + item["Physician_EMail"] + "\"" + @" Physician_prefix=""" + item["Physician_prefix"] + "\"" + @" Physician_First_Name=""" + item["Physician_First_Name"] + "\"" + @" Physician_Last_Name=""" + item["Physician_Last_Name"] + "\"" + @" Physician_Type=""" + item["Physician_Type"] + "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"] + "\" />\r\n");
                        //}

                        //sbr.Append("\r\n" + @"</PhysicianAddress>");
                        //sbr.Replace(@"&", "&amp;");
                        //dbInstance.CreateFile(sbr, @"PhysicianAddressDetails.xml");
                        //Console.ForegroundColor = ConsoleColor.Red;
                        //Console.WriteLine("PhysicianAddressDetails.xml Exported");
                        //Console.ForegroundColor = ConsoleColor.White;
                        
                        //Modified bY Saravanan.

                        Console.WriteLine("Reading-Physician Address table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT pl.Physician_Library_ID,pl.Physician_Address1, pl.Physician_Address2, pl.Physician_City, pl.Physician_State, pl.Physician_Zip,pl.Physician_Telephone, pl.Physician_Fax ,group_concat(distinct ps.Specialty separator ',') as Specialties,pl.Physician_NPI,pl.Physician_EMail as Physician_EMail,pl.Physician_prefix as Physician_prefix,pl.Physician_First_Name as Physician_First_Name,pl.Physician_Last_Name as Physician_Last_Name,pl.Physician_Type as Physician_Type,pl.Physician_Library_ID as Physician_Library_ID,group_concat(distinct m.Facility_Name separator '|') as Facility_Name,pl.Company,pl.Category,pl.Physician_Middle_Name,pl.Physician_Suffix FROM physician_library pl left join physician_specialty ps on (pl.Physician_Library_ID = ps.physician_id)  left join map_facility_physician m on (pl.Physician_Library_ID= m.Physician_ID) group by pl.Physician_Library_ID");
                        Console.WriteLine("Processsing-Physician Address table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhysicianAddress>" + "\r\n");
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
                                "\"" + @" Physician_Suffix=""" + item["Physician_Suffix"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\r\n");
                        }

                        sbr.Append("\r\n" + @"</PhysicianAddress>");
                       // sbr;
                        dbInstance.CreateFile(sbr, @"PhysicianAddressDetails.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("PhysicianAddressDetails.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;

                        break;

                    }
                #endregion

                #region "Questionarie Lookup"
                case 7:
                    {
                        Console.WriteLine("Reading-Questionarielookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT User_Name,Questionnaire_Category,is_ros_type FROM `questionnaire_lookup` group by user_name,Questionnaire_Category;");
                        Console.WriteLine("Processsing-Questionarielookup table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<questionnairelookuplist>" + "\r\n");
                        string tempSpec = string.Empty;
                        string category = string.Empty;
                        int k = dsReturn.Tables[0].Rows.Count;
                        int i = 0;
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            i++;
                            if (tempSpec == string.Empty || tempSpec == item["User_Name"].ToString())
                            {
                                tempSpec = item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;");
                                category += item["Questionnaire_Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "|" + item["is_ros_type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + ",";
                            }
                            else
                            {
                                //category.Remove(category.LastIndexOf(",") - 2);
                                sbr.Append(@"<questionnaire" + " user_name=\"" + tempSpec + "\"" + @" Questionnaire_category=""" + category.Remove(category.LastIndexOf(",")) + "\" />\r\n");
                                category = string.Empty;
                                tempSpec = string.Empty;
                                tempSpec = item["User_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;");
                                category += item["Questionnaire_Category"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "|" + item["is_ros_type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + ",";

                            }
                            if (k == i)
                            {
                                sbr.Append(@"<questionnaire" + " user_name=\"" + tempSpec + "\"" + @" Questionnaire_category=""" + category.Remove(category.LastIndexOf(",")) + "\" />\r\n");
                                category = string.Empty;
                                tempSpec = string.Empty;
                            }
                        }
                        sbr.Append("\r\n" + @"</questionnairelookuplist>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"QuestionnaireTab_Lookup.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("QuestionnaireTab_Lookup.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<P100 Purpose_of_Visit="Ancillary visit" Duration="10" Sort_Order="1" Description="X-ray, ECG, Echo, Ultrasound visit" Default_Value="Established patient"/>

                        break;


                    }
                #endregion

                #region "Dynamic Lookup"

                case 8:
                    {
                        Console.WriteLine("Reading-Dynamic_Screen table data");
                        DataSet dsReturn = dbInstance.ReadData("select Dynamic_Screen_ID,SCN_ID,Master_Vitals_ID,Control_Name,Control_Type,Display_Text,LookUp_Field,Table_Name,Column_Name,Mandatory,Minimum_Value,Maximum_Value,Column_Span,Is_Editable,LookUp_Method,Utility_Method,Parent_Control_ID,Maximum_Length,Allow_Decimal,Sort_Order,Control_Content_Type,Loinc_Identifier,Acurus_Result_Code,Acurus_Result_Description,Is_Flow_Sheet_Required,Control_Name_Thin_Client,Column_Span_Thin_Client,LookUp_Method_Thin_Client,Snomed_Code,Is_Macra_Field from dynamic_screen ");
                        Console.WriteLine("Processsing-Dynamic_Screen table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<DynamicScreenList>" + "\r\n");

                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<DynamicScreen" + " Dynamic_Screen_ID=\"" + item["Dynamic_Screen_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + " Screen_ID=\"" + item["SCN_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + " Master_Vitals_ID=\"" + item["Master_Vitals_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + " Control_Name=\"" + item["Control_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + " Control_Type=\"" + item["Control_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + " Display_Text=\"" + item["Display_Text"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LookUp_Field=\"" + item["LookUp_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Table_Name=\"" + item["Table_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Column_Name=\"" + item["Column_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Mandatory=\"" + item["Mandatory"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Minimum_Value=\"" + item["Minimum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Maximum_Value=\"" + item["Maximum_Value"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Column_Span=\"" + item["Column_Span"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Editable=\"" + item["Is_Editable"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LookUp_Method=\"" + item["LookUp_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Utility_Method=\"" + item["Utility_Method"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Parent_Control_ID=\"" + item["Parent_Control_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Maximum_Length=\"" + item["Maximum_Length"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Allow_Decimal=\"" + item["Allow_Decimal"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Sort_Order=\"" + item["Sort_Order"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Control_Content_Type=\"" + item["Control_Content_Type"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Loinc_Identifier=\"" + item["Loinc_Identifier"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Acurus_Result_Code=\"" + item["Acurus_Result_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Acurus_Result_Description=\"" + item["Acurus_Result_Description"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Flow_Sheet_Required=\"" + item["Is_Flow_Sheet_Required"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Control_Name_Thin_Client=\"" + item["Control_Name_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Column_Span_Thin_Client=\"" + item["Column_Span_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " LookUp_Method_Thin_Client=\"" + item["LookUp_Method_Thin_Client"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Snomed_Code=\"" + item["Snomed_Code"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + " Is_Macra_Field=\"" + item["Is_Macra_Field"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\"" + "/>" + "\r\n");
                        }
                        sbr.Append("\r\n" + @"</DynamicScreenList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Dynamic_Screen.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Dynamic_Screen.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<DynamicScreen Dynamic_Screen_ID="707" Screen_ID="2000" Master_Vitals_ID="124" Control_Name="Urobilinogen statusRemove" Control_Type="StatusLabel" Display_Text="" LookUp_Field="No" Table_Name="" Column_Name="" Mandatory="" Minimum_Value="" Maximum_Value="" Column_Span="128" Is_Editable="" LookUp_Method="" Utility_Method="" 
                        //Parent_Control_ID="0" Maximum_Length="0" Allow_Decimal="N" Sort_Order="590" Control_Content_Type="" Loinc_Identifier="" Acurus_Result_Code="" Acurus_Result_Description="" Is_Flow_Sheet_Required="N" Control_Name_Thin_Client="UrobilinogenstatusRemove" Column_Span_Thin_Client="128" LookUp_Method_Thin_Client="" />

                        break;
                    }

                  #endregion

                #region DocType
                case 9:
                    {
                        Console.WriteLine("Reading-DocType table data");
                        DataSet dsReturn = dbInstance.ReadData("select field_name,value,sort_order from static_lookup where field_name in ('Encounters','History and Physical','Hospital Reports','Insurance','Legal Documents','Medication','Miscellaneous','Orders','Patient Documents','Referral/Consultation','Results','Procedures','Forms');");
                        Console.WriteLine("Processsing-DocType table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<Root>" + "\r\n");

                        /*<DocElement name="Encounters" Sort="1">
                        <subDoc  name="Encounter Forms"></subDoc>
                        <subDoc  name="Health Questionnaire"></subDoc>
                        <subDoc  name="Instruction"></subDoc>
                        <subDoc  name="Patient Log"></subDoc>
                        <subDoc  name="Physical Examination"></subDoc>
                        <subDoc  name="Progress Notes"></subDoc>
                        <subDoc  name="Procedure Notes"></subDoc>
                        <subDoc  name="Urgent Care Notes"></subDoc>
                        </DocElement>*/


                        //					foreach (DataRow item in dsReturn.Tables[0].Rows) {
                        //						sbr.Append (@"<DynamicScreen" + " Dynamic_Screen_ID=\"" + item ["Dynamic_Screen_ID"] + "\"" + " Screen_ID=\"" + item ["SCN_ID"] + "\"" + " Master_Vitals_ID=\"" + item ["Master_Vitals_ID"] + "\"" + " Control_Name=\"" + item ["Control_Name"] + "\"" + " Control_Type=\"" + item ["Control_Type"] + "\"" + " Display_Text=\"" + item ["Display_Text"] + "\"" + " LookUp_Field=\"" + item ["LookUp_Field"] + "\"" + " Table_Name=\"" + item ["Table_Name"] + "\"" + " Column_Name=\"" + item ["Column_Name"] + "\"" + " Mandatory=\"" + item ["Mandatory"] + "\"" + " Minimum_Value=\"" + item ["Minimum_Value"] + "\"" + " Maximum_Value=\"" + item ["Maximum_Value"] + "\"" + " Column_Span=\"" + item ["Column_Span"] + "\"" + " Is_Editable=\"" + item ["Is_Editable"] + "\"" + " LookUp_Method=\"" + item ["LookUp_Method"] + "\"" + " Utility_Method=\"" + item ["Utility_Method"] + "\"" + " Parent_Control_ID=\"" + item ["Parent_Control_ID"] + "\"" + " Maximum_Length=\"" + item ["Maximum_Length"] + "\"" + " Allow_Decimal=\"" + item ["Allow_Decimal"] + "\"" + " Sort_Order=\"" + item ["Sort_Order"] + "\"" + " Control_Content_Type=\"" + item ["Control_Content_Type"] + "\"" + " Loinc_Identifier=\"" + item ["Loinc_Identifier"] + "\"" + " Acurus_Result_Code=\"" + item ["Acurus_Result_Code"] + "\"" + " Acurus_Result_Description=\"" + item ["Acurus_Result_Description"] + "\"" + " Is_Flow_Sheet_Required=\"" + item ["Is_Flow_Sheet_Required"] + "\"" + " Control_Name_Thin_Client=\"" + item ["Control_Name_Thin_Client"] + "\"" + " Column_Span_Thin_Client=\"" + item ["Column_Span_Thin_Client"] + "\"" + " LookUp_Method_Thin_Client=\"" + item ["LookUp_Method_Thin_Client"] + "\"" + "/>" + "\r\n");
                        //					}
                        sbr.Append("\r\n" + @"</Root>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Doctype.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Doctype.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;

                        break;
                    }

                    #endregion

                #region Facility Library
                case 10:
                    {
                        Console.WriteLine("Reading-Facility_Library table data");
                        DataSet dsReturn = dbInstance.ReadData("select facility_name,start_time,end_time,facility_city,slot_length,facility_npi,Taxonomy_Code,Taxonomy_Description,Facility_Fax,Legal_Org from facility_library");
                        Console.WriteLine("Processsing-Facility_Library table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<FacilityList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<Facility Name =" + "\"" + item["facility_name"].ToString() + "\"" + " Primary_IP =" + "\"" + "\"" + " Secondary_IP=" + "\"" + "\"" + " Start_Time=" + "\"" + item["start_time"] + "\"" + " End_Time=" + "\"" + item["end_time"] + "\"" + " City=" + "\"" + item["facility_city"] + "\"" + " Slot_Length=" + "\"" + item["slot_length"] + "\"" + " Facility_NPI=" + "\"" + item["facility_npi"] + "\"" + " Taxonomy_Code=" + "\"" + item["Taxonomy_Code"] + "\"" + " Taxonomy_Description=" + "\"" + item["Taxonomy_Description"] + "\"" + " Facility_Fax=" + "\"" + item["Facility_Fax"] + "\"" + " Legal_Org=" + "\"" + item["Legal_Org"] + "\"" + "/>" + "\r\n");
                        }
                        sbr.Append("\r\n" + @"</FacilityList>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Facility_Library.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Facility_Library.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;

                        break;
                    }
                #endregion

                #region Room In lookup
                case 11:
                    {
                        Console.WriteLine("Reading-Room In lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("select * from room_in_lookup");
                        Console.WriteLine("Processsing-Room In lookup  table data");
                        StringBuilder sbr = new StringBuilder();
                        List<DataTable> list;
                        list = (from myRow in dsReturn.Tables[0].AsEnumerable()
                                //where myRow.Field<string>("Category") == "General With Specialty"
                                group myRow by myRow.Field<string>("facility_name")
                                    into g
                                    select g.CopyToDataTable<DataRow>()).ToList<DataTable>();

                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<root>" + "\r\n");
                        for (int i = 0; i < list.Count; i++)
                        {
                            //sbr.Append (@"<Facility Name ="+"\""+item ["facility_name"]+"\"" +" Primary_IP ="+"\""+"\""+" Secondary_IP="+"\""+"\""+" Start_Time="+"\""+item ["start_time"]+ "\""+" End_Time="+"\""+item ["end_time"] +"\""+ " City="+"\""+item ["facility_city"]+"\"" + " Slot_Length="+"\""+item ["slot_length"]+"\"" + "/>"+"\r\n");
                            //						var list3 = list[i].AsEnumerable().Select(row => new
                            //							{
                            //								room_Name = row.Field<string>("Exam_room"),
                            //								//sort_order= row.Field<Int16>("sort_order")
                            //
                            //							}).ToList();
                            string facility = list[i].Rows[0].ItemArray[1].ToString();
                            sbr.Append(@"<facility name=" + "\"" + facility + "\"" + ">\r\n");
                            for (int j = 0; j < list[i].Rows.Count; j++)
                            {

                                sbr.Append(@"<exam_room Name=" + "\"" + list[i].Rows[j].ItemArray[2].ToString() + "\"" + " sortorder=" + "\"" + list[i].Rows[j].ItemArray[9].ToString() + "\"" + "/>\r\n");
                            }
                            sbr.Append(@"</facility>" + "\r\n");
                        }
                        sbr.Append("\r\n" + @"</root>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"room_in_lookup.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Room_in_lookup.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;

                        break;
                    }


                #endregion

                #region "Machine Technician"
                case 12:
                    {
                        Console.WriteLine("machine technician table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Machine_Technician_Library_ID, Machine_Name, Physician_Library_ID, Status FROM `machine_technician_library`;");
                        Console.WriteLine("Processsing-machine technician table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<MachineTechnician>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {

                            sbr.Append(@"<MachineTechnician" + item["Machine_Technician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                " machine_technician_library_id=\"" + item["Machine_Technician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" machine_name=""" + item["Machine_Name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" Physician_Library_ID=""" + item["Physician_Library_ID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" status=""" + item["Status"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\" />\r\n");
                        }
                        sbr.Append("\r\n" + @"</MachineTechnician>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"machine_technician.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("machine_technician.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Insurance Plan"
                case 13:
                    {
                        Console.WriteLine("Insurance Plan data");
                        DataSet dsReturn = dbInstance.ReadData("select insurance_plan_id,insurance_plan_name,carrier_id,active from insurance_plan ;");
                        Console.WriteLine("Processsing-Insurance Plan table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<InsurancePlanList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<insuranceplan" + " " + " insurance_plan_id=\"" + item["insurance_plan_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" insurance_plan_name=""" + item["insurance_plan_name"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" carrier_id=""" + item["carrier_id"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" active=""" + item["active"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\" />\r\n");
                        }
                        sbr.Append("\r\n" + @"</InsurancePlanList>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Insurance_Plan.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Insurance_Plan.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Physician Review Protocols"
                case 14:
                    {
                        Console.WriteLine("Physician Review Protocols");
                        DataSet dsReturn = dbInstance.ReadData("SELECT p.phy_asst_user_name as phy_asst_user_name ,p.Provider_User_Name as Provider_User_Name,p.Rule as Rule,u.Physician_Library_ID as Physician_Library_ID,u.Person_Name as Person_Name FROM provider_review_rule_master p left join user u on (u.user_name =p.phy_asst_user_name)  group by  p.phy_asst_user_name;");
                        //DataSet dsReturn = dbInstance.ReadData("SELECT p.phy_asst_user_name as phy_asst_user_name ,p.Provider_User_Name as Provider_User_Name,p.Rule as Rule,u.Physician_Library_ID as Physician_Library_ID,u.Person_Name as Person_Name FROM provider_review_rule_master p left join user u on (u.user_name =p.phy_asst_user_name)  group by  p.phy_asst_user_name,p.Provider_User_Name;");
                        Console.WriteLine("Physician Review Protocols data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<PhyAsstSpecificProtocolsList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<PhyAsstSpecificProtocol id=""" + item["Physician_Library_ID"] + "\"" + @" value=""" + item["Person_Name"] + "\" >\r\n");
                            DataSet dsPhysicianReturn = dbInstance.ReadData("select Physician_Library_ID as PhysicianLibraryID,Person_Name as PersonName from user where user_name='" + item["Provider_User_Name"] + "';");
                            sbr.Append(@"<PhysicianList>" + "\r\n");
                            foreach (DataRow item2 in dsPhysicianReturn.Tables[0].Rows)
                            {
                                sbr.Append(@"<Physician id=""" + item2["PhysicianLibraryID"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                    "\"" + @" value=""" + item2["PersonName"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                    "\"" + @" rule=""" + item["Rule"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                    "\" />\r\n");
                            }
                            sbr.Append(@"</PhysicianList>" + "\r\n");
                            sbr.Append(@"</PhyAsstSpecificProtocol>" + "\r\n");
                        }
                        sbr.Append(@"</PhyAsstSpecificProtocolsList>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"PhysicianReviewProtocols.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("PhysicianReviewProtocols.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Speciality"
                case 15:
                    {
                        Console.WriteLine("Speciality Protocols");
                        DataSet dsReturn = dbInstance.ReadData("select ucase(specialty) as specialty from physician_specialty where specialty <>'' group by specialty;");
                        Console.WriteLine("Speciality data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<specialitylist>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<speciality name=""" + item["specialty"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + "\" />\r\n"); 

                           // sbr.Append(@"</speciality>" + "\r\n");
                        }
                        sbr.Append(@"</specialitylist>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"Speciality.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Speciality.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                //<Facility Name ="1866 N OG AVE # 202"  Primary_IP = "100.32.24.34" Secondary_IP="66.3.60.34" Start_Time="08:00:00" End_Time="17:00:00" City="Pomona" Slot_Length="5"/>
                #region "ICD 9 To 10 Mapping"
                case 16:
                    {
                        Console.WriteLine("ICD 9 To 10 Mapping");
                        DataSet dsReturn = dbInstance.ReadData("SELECT ICD_9,concat(group_concat( concat('-',ICD_10,'-',Mapping_rule,'-',ICD_10_description) separator '|,'),'|') as icd_choices FROM `icd_9_10_mapping` where mapping_rule =10000 group by icd_9 ;");
                        Console.WriteLine("ICD 9 To 10 Mapping data Progress...");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<icd_9_10_mappinglist>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<icd_9_10_mapping icd_9=""" + item["ICD_9"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") +
                                "\"" + @" icd_choices=""" + item["icd_choices"].ToString().Replace(@"&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("'", "&apos;").Replace("\"", "&quot;") + 
                                "\" />\r\n"); 
                        }
                        sbr.Append(@"</icd_9_10_mappinglist>");
                        //sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"icd_9_10_mapping.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("icd_9_10_mapping.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "Physician Facility Mapping"
                case 17:
                    {
                        Console.WriteLine("Physician Facility Mapping");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Facility_Name,group_concat(Physician_ID) as phyid FROM `map_default_fac_phy` group by Facility_Name");
                        Console.WriteLine("Processsing-Physician Facility Mapping ....");
                        StringBuilder sbr = new StringBuilder();
                        //List<DataTable> list;                    

                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<ROOT>" + "\r\n" + "<PhyList>" + "\r\n");
                        for (int i = 0; i < dsReturn.Tables[0].Rows.Count; i++)
                        {

                            //sbr.Append(@"<Facility name=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "\"" + " default-physician-id=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("phyid").ToString() + "\"" + ">\r\n");

                            DataSet dsphy = dbInstance.ReadData("SELECT p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,m.physician_id as ID,m.status as status,m.Legal_Org as legalorg,p.Physician_NPI as npi,if(t.Machine_Technician_Library_ID is null,'0',Machine_Technician_Library_ID) as machine_technician_id,m.Facility_name FROM `map_facility_physician` m left join physician_library p on (m.physician_id =p.physician_library_id) left join user u on (m.physician_id = u.physician_library_id) left join machine_technician_library t on (m.physician_id =t.physician_library_id  and t.facility_name=m.facility_name)  where m.facility_name ='" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "' and  m.status ='Y' and u.status='A' ;");
                            if (dsphy.Tables[0].Rows.Count > 0)
                            {
                                sbr.Append(@"<Facility name=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("Facility_Name").ToString() + "\"" + " default-physician-id=" + "\"" + dsReturn.Tables[0].Rows[i].Field<string>("phyid").ToString() + "\"" + " Legal_Org=" + "\"" + dsphy.Tables[0].Rows[0].Field<string>("legalorg").ToString() + "\"" + ">\r\n");

                                for (int j = 0; j < dsphy.Tables[0].Rows.Count; j++)
                                {

                                    sbr.Append(@"<Physician prefix=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("prefix") + "\"" + " firstname=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("firstname") + "\"" + " middlename=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("middlename") + "\"" + " lastname=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("lastname") + "\"" + " suffix=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("suffix") + "\"" + " username=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("username") + "\"" + " ID=" + "\"" + dsphy.Tables[0].Rows[j].ItemArray[6] + "\"" + " status=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("status").ToString() + "\"" + " npi=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("npi") + "\"" + " machine_technician_id=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("machine_technician_id").ToString() + "\"" + " Legal_Org=" + "\"" + dsphy.Tables[0].Rows[j].Field<string>("legalorg").ToString() + "\"" + "/>\r\n");
                                }
                                sbr.Append(@"</Facility>" + "\r\n");
                            }
                        }
                        DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,p.physician_library_id as ID,'Y' as status,p.Physician_NPI as npi from physician_library p left join user u on (p.physician_library_id = u.physician_library_id) where p.physician_library_id not in (select physician_id from map_facility_physician ) ;");
                        //DataSet dsunmapped = dbInstance.ReadData("select  p.Physician_Prefix as prefix,p.Physician_First_Name as firstname,p.Physician_Middle_Name as middlename,p.Physician_Last_Name as lastname,p.Physician_Suffix as suffix,u.user_name as username,u.physician_library_id as ID,u.status as status,p.Physician_NPI as npi from physician_library p left join user u on (p.physician_library_id = u.physician_library_id) where p.physician_library_id not in (select physician_id from map_physician_phy_assistant where physician_id) and u.status='A';");
                        sbr.Append(@"</PhyList>" + "\r\n");
                        sbr.Append(@"<UnMappedPhyList>" + "\r\n");
                        for (int j = 0; j < dsunmapped.Tables[0].Rows.Count; j++)
                        {
                            sbr.Append(@"<Physician prefix=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("prefix") + "\"" + " firstname=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("firstname") + "\"" + " middlename=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("middlename") + "\"" + " lastname=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("lastname") + "\"" + " suffix=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("suffix") + "\"" + " username=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("username") + "\"" + " ID=" + "\"" + dsunmapped.Tables[0].Rows[j].ItemArray[6] + "\"" + " status=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("status").ToString() + "\"" + " npi=" + "\"" + dsunmapped.Tables[0].Rows[j].Field<string>("npi") + "\"" + "/>\r\n");
                        }
                        sbr.Append(@"</UnMappedPhyList>" + "\r\n");

                        DataSet dsPhyAsstList = dbInstance.ReadData("SELECT  Physician_Asst_ID,Physician_ID,Default_Physician,Facility_Name FROM `map_physician_phy_assistant` where Status ='A';");
                        sbr.Append(@"<PhyAsstList>" + "\r\n");
                        for (int i = 0; i < dsPhyAsstList.Tables[0].Rows.Count; i++)
                        {
                            sbr.Append(@"<PhysicianAssistant ID=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[0] + "\"" + " Physician_ID=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[1] + "\"" + " Default_Physician=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[2] + "\"" + " Facility_Name=" + "\"" + dsPhyAsstList.Tables[0].Rows[i].ItemArray[3] + "\"" + "/>\r\n");
                        }
                        sbr.Append(@"</PhyAsstList>" + "\r\n");

                        sbr.Append("\r\n" + @"</ROOT>");
                        sbr.Replace(@"&", "&amp;");
                        dbInstance.CreateFile(sbr, @"PhysicianFacilityMapping.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("PhysicianFacilityMapping.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }

                #endregion



                #region "CapellaScribeLookupList"
                case 18:
                    {
                        Console.WriteLine("Reading-capella_scribe_lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Provider_User_Name, Provider_ID, Scribe_User_Name, Scribe_ID, Legal_Org FROM capella_scribe_lookup");
                        Console.WriteLine("Processsing-capella_scribe_lookup table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<CapellaScribeLookupList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<CapellaScribeLookup ProviderUserName=" + "\"" + item["Provider_User_Name"] + "\"" + " ProviderID=" + "\"" + item["Provider_ID"] + "\"" + " ScribeUserName=" + "\"" + item["Scribe_User_Name"] + "\"" + " ScribeID=" + "\"" + item["Scribe_ID"] + "\"" + " Legal_Org=" + "\"" + item["Legal_Org"] + "\"" + "/>\r\n");
                        }
                        sbr.Append("\r\n" + @"</CapellaScribeLookupList>");
                        dbInstance.CreateFile(sbr, @"CapellaScribeLookupList.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("CapellaScribeLookupList.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion 
                
                #region "AssessmentVitalsLookup"
                case 19:
                    {
                        Console.WriteLine("Reading-Assessment_vitals_lookup table data");
                        DataSet dsReturn = dbInstance.ReadData("SELECT Assessment_Vitals_Lookup_ID, Field_Name, Description, Value, ICD, Sort_Order, ICD_10, ICD_10_Description, Entity_Name, Hirarrchy, Is_Current_Encounter, Is_Current_Encounter, Is_Mutually_Exclusive, Is_Macra_Field FROM assessment_vitals_lookup");
                        Console.WriteLine("Processsing-Assessment_vitals_lookup data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<Assessment_vitals_lookupList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<Assessment_vitals_lookup Id=" + "\"" + item["Assessment_Vitals_Lookup_ID"] + "\"" + " Field_Name=" + "\"" + item["Field_Name"] + "\"" + " Description=" + "\"" + item["Description"] + "\"" + " Value=" + "\"" + item["Value"] + "\"" + " ICD=" + "\"" + item["ICD"] + "\"" + " Sort_Order=" + "\"" + item["Sort_Order"] + "\"" + " ICD_10=" + "\"" + item["ICD_10"] + "\"" + " ICD_10_Description=" + "\"" + item["ICD_10_Description"] + "\"" + " Entity_Name=" + "\"" + item["Entity_Name"] + "\"" + " Hirarrchy=" + "\"" + item["Hirarrchy"] + "\"" + " Is_Current_Encounter=" + "\"" + item["Is_Current_Encounter"] + "\"" + " Is_Mutually_Exclusive=" + "\"" + item["Is_Mutually_Exclusive"] + "\"" + " Is_Macra_Field=" + "\"" + item["Is_Macra_Field"] + "\"" + "/>\r\n");
                        }
                        sbr.Append("\r\n" + @"</Assessment_vitals_lookupList>");
                        dbInstance.CreateFile(sbr, @"AssessmentVitalsLookup.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("AssessmentVitalsLookup.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion
               
                #region "Vaccine_Procedure_Mapping"
                case 20:
                    {
                        Console.WriteLine("Reading-Vaccine_Procedure_Mapping table data");
                        DataSet dsReturn = dbInstance.ReadData("select group_concat(Vaccine_Procedure_Code) as Vaccine_code,Admin_Procedure_Code,Modifier from vaccine_admin_procedure_mapping group by Admin_Procedure_Code");
                        Console.WriteLine("Processsing-Vaccine_Procedure_Mapping data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<Vaccine_Procedure_MappingList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<Vaccine_Procedure_Mapping Vaccine_Procedure_Code=" + "\"" + item["Vaccine_code"] + "\"" + " Admin_Procedure_Code=" + "\"" + item["Admin_Procedure_Code"] + "\"" + " Modifier=" + "\"" + item["Modifier"] + "\"" + " />\r\n");
                        }
                        sbr.Append("\r\n" + @"</Vaccine_Procedure_MappingList>");
                        dbInstance.CreateFile(sbr, @"Vaccine_Procedure_Mapping.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vaccine_Procedure_Mapping.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "pqri"
                case 21:
                    {
                        Console.WriteLine("Reading-pqri table data");
                        DataSet dsReturn = dbInstance.ReadData("select PQRI_ID,Measure_Name,Description,Numerator,Denominator,Exclusion,Measure_No,Sort_Order from pqri_measure");
                        Console.WriteLine("Processsing-pqri data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""utf-8"" ?>" + "\r\n" + "<pqriList>" + "\r\n");
                        foreach (DataRow item in dsReturn.Tables[0].Rows)
                        {
                            sbr.Append(@"<pqri PQRI_ID=" + "\"" + item["PQRI_ID"] + "\"" + " Measure_Name=" + "\"" + item["Measure_Name"] + "\"" + " Description=" + "\"" + item["Description"] + "\"" + " Numerator=" + "\"" + item["Numerator"] + "\"" + " Denominator=" + "\"" + item["Denominator"] + "\"" + " Exclusion=" + "\"" + item["Exclusion"] + "\"" + " Measure_No=" + "\"" + item["Measure_No"] + "\"" + " Sort_Order=" + "\"" + item["Sort_Order"] + "\"" + " />\r\n");
                        }
                        sbr.Append("\r\n" + @"</pqriList>");
                        dbInstance.CreateFile(sbr, @"pqri.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("pqri.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                #endregion

                #region "All User table"
                case 22:
                    {
                        Console.WriteLine("Reading-All User table data");
                        DataSet dsReturn = dbInstance.ReadData("select User_Name,Default_Facility,Physician_Library_ID,person_name,role,Default_MyQ_Days,Legal_Org,Is_All_Facilities from user");
                        Console.WriteLine("Processsing-All User table data");
                        StringBuilder sbr = new StringBuilder();
                        sbr.Append(@"<?xml version=""1.0"" encoding=""UTF-8""?>" + "\r\n" + "<UserList>" + "\r\n");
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
                                "\" />\r\n");
                        }
                        sbr.Append("\r\n" + @"</UserList>");
                        dbInstance.CreateFile(sbr, @"AllUser.xml");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("AllUser.xml Exported");
                        Console.ForegroundColor = ConsoleColor.White;
                        //<User User_Name="RAJESH" Default_Facility="1904 N OG AVE" Physician_Library_ID="0" Role="Front Office" person_name="Rajesh" />

                        break;
                    }
                #endregion
                default:

                    Console.WriteLine("You are Completed Now");
                    break;



            }
        }

    }

    public class DBConnector
    {
        MySqlDataAdapter MyDataAdap = null;

        private string ReadConnection()
        {
            string ConnectionData;
            ConnectionData = ConfigurationManager.ConnectionStrings["local"].ConnectionString;
            return ConnectionData;
        }

        public DataSet ReadData(string Query)
        {
            DataSet DsReturn = new DataSet();
            MyDataAdap = new MySqlDataAdapter(Query, ReadConnection());
            MyDataAdap.Fill(DsReturn);
            return DsReturn;
        }

        public bool CreateFile(StringBuilder sbrContent, string FileName)
        {
            bool status = false;


            string OutputDir = ConfigurationManager.AppSettings["Output"];

            if (!Directory.Exists(OutputDir))
            {
                Directory.CreateDirectory(OutputDir);

            }

            string OutputFile = ConfigurationManager.AppSettings["Output"] + FileName;

            System.IO.File.WriteAllText(OutputFile, sbrContent.ToString());

            return status;

        }

    }
}
