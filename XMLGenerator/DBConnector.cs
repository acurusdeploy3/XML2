using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLGenerator
{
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
        public bool CreateFileXSLT(StringBuilder sbrContent, string FileName)
        {
            bool status = false;


            string OutputDir = ConfigurationManager.AppSettings["OutputXSLT"];

            if (!Directory.Exists(OutputDir))
            {
                Directory.CreateDirectory(OutputDir);

            }

            string OutputFile = ConfigurationManager.AppSettings["OutputXSLT"] + FileName;

            System.IO.File.WriteAllText(OutputFile, sbrContent.ToString());

            return status;

        }
    }
}
