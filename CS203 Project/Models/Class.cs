using MySqlConnector;
using System.Data.SqlClient;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Data.Common;
using Microsoft.JSInterop;
using System.Reflection;

namespace CS203_Project.Models
{
    public class Class
    {
        public int id { get; set; }

        public string term { get; set; }

        public string code { get; set; }

        public string title { get; set; }

        public string days { get; set; }

        public string time { get; set; }

        public string professor { get; set; }

        public int schedule { get; set; }

        public int block1 { get; set; }

        public int block2 { get; set; }

        public string color { get; set; }


    }

}
