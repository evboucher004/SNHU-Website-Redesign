using CS203_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop;
using MySqlConnector;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace CS203_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Classes()
        {
            return View();
        }
        public IActionResult Help()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //have main take inputs from search bars, then filter through classes database
        [JSInvokable]
        public static string Main(string term, string classCode, string name)
        {
            //System.Diagnostics.Debug.WriteLine("CS203 Project");


            return "2343";
        }

        public IActionResult ClassResults(string term, string cCode, string cName, string professor, string day, string time, string adv)
        {
            List<Class> SearchList = new List<Class>();


            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;

            conn.Open();

            //MySQL query creation for searching for classes
            query = "SELECT* FROM  running_classes where term like '%" + term + "%'";
            if (cCode != null)
            {
                query = query + " AND class_code LIKE '%" + cCode + "%'";
            }
            if (cName != null)
            {
                query = query + " AND class_name LIKE '%" + cName + "%'";
            }
            if (professor != null)
            {
                query = query + " AND professor LIKE '%" + professor + "%'";
            }
            if (day != null)
            {
                query = query + " AND days LIKE '%" + day + "%'";
            }
            if (time != null && time != "Any")
            {
                query = query + " AND time LIKE '%" + time + "%'";
            } // block probably better

            // if using block add block calendar to help page so users know what blocks are--------

            // Sending query to database
            cmd = new MySqlCommand(query, conn);
            reader = cmd.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader.Read())
            {

                Class ClassController = new Class();

                ClassController.id = reader.GetInt32(0);
                ClassController.term = reader.GetString(1);
                ClassController.code = reader.GetString(2);
                ClassController.title = reader.GetString(3);
                ClassController.days = reader.GetString(4);
                ClassController.time = reader.GetString(5);
                ClassController.professor = reader.GetString(6);
                //ClassController.block1 = reader.GetInt32(6);
                //ClassController.block2 = reader.GetInt32(7);
                SearchList.Add(ClassController);
            } // end query for searching for classes

            conn.Close();

            conn.Open(); // query for saved class id's

            query = "SELECT class_id FROM saved_classes;";

            // Sending query to database
            cmd = new MySqlCommand(query, conn);
            reader = cmd.ExecuteReader();

            List<int> sClassInfo = new List<int>();

            while (reader.Read())
            {

                sClassInfo.Add(reader.GetInt32(0));


            } // end query for finding saved classes

            conn.Close();

            //for (int i = 0; i < sClassInfo.Count; i++)
            //{
            //    Debug.WriteLine(sClassInfo[i]);
            //}


            for (int i = 0; i < SearchList.Count(); i++)
            {
                Console.WriteLine(SearchList[i].title);
            }

            //send old and new data to page after reload
            ViewData["Classes"] = SearchList;
            ViewData["term"] = term;
            ViewData["cCode"] = cCode;
            ViewData["cName"] = cName;
            ViewData["professor"] = professor;
            ViewData["day"] = day;
            ViewData["time"] = time;
            ViewData["adv"] = adv;
            ViewData["sClassInfo"] = sClassInfo;
            return View(SearchList);
        }

        [HttpPost]
        public async Task<IActionResult> SaveClass(int id, string termS, string cCodeS, string cNameS, string professorS, string dayS, string timeS, string advS)
        {
            //var stu = await _db.Students.FindAsync(id);
            //_db.Students.Remove(stu);
            //await _db.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));

            string term = termS;
            string cCode = cCodeS;
            string cName = cNameS;
            string professor = professorS;
            string day = dayS;
            string time = timeS;
            string adv = advS;

            //System.Diagnostics.Debug.WriteLine(cNameS);
            //System.Diagnostics.Debug.WriteLine(cCodeS);

            // save class to database
            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;
            string query2;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;

            conn.Open();

            query2 = "INSERT INTO saved_classes (student_id,  class_id, color) values (2011401, " + id + ", 'black');";
            cmd = new MySqlCommand(query2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query2, conn);
            adapter.InsertCommand.ExecuteNonQuery();
            System.Diagnostics.Debug.WriteLine(query2);

            conn.Close();


            return RedirectToAction("ClassResults", new { term, cCode, cName, professor, day, time, adv });
            // when class is saved make it not search using new inputs, use old inputs
        }
        public IActionResult Schedules()
        {
            List<Class> SearchList = new List<Class>();
            List<Class> SearchList2 = new List<Class>();
            bool colors = true;


            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;
            string query2;
            string query3;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlCommand cmd2;
            MySqlDataReader reader;
            MySqlDataReader reader2;

            conn.Open();

            // Query to get all saved classes
            int studentID = 2011401;
            query = "SELECT * FROM running_classes a INNER JOIN saved_classes b ON a.id = b.class_id WHERE student_id = " + studentID + ";";

            // Sending query to database
            cmd = new MySqlCommand(query, conn);
            reader = cmd.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader.Read())
            {

                Class ClassController = new Class();

                ClassController.id = reader.GetInt32(0);
                ClassController.term = reader.GetString(1);
                ClassController.code = reader.GetString(2);
                ClassController.title = reader.GetString(3);
                ClassController.days = reader.GetString(4);
                ClassController.time = reader.GetString(5);
                ClassController.professor = reader.GetString(6);
                ClassController.color = reader.GetString(12);
                //ClassController.block1 = reader.GetInt32(6);
                //ClassController.block2 = reader.GetInt32(7);
                SearchList.Add(ClassController);
            }

            for (int i = 0; i < SearchList.Count(); i++)
            {
                Console.WriteLine(SearchList[i].title);
            }

            conn.Close();
            conn.Open();


            query2 = "SELECT * FROM regDB.running_classes a INNER JOIN regDB.saved_classes b ON a.id = b.class_id INNER JOIN regDB.schedules c ON b.class_id = c.class_id WHERE b.student_id = " + studentID + ";";

            // Sending query to database
            cmd2 = new MySqlCommand(query2, conn);
            reader2 = cmd2.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader2.Read())
            {

                Class ClassController = new Class();

                ClassController.id = reader2.GetInt32(0);
                ClassController.term = reader2.GetString(1);
                ClassController.code = reader2.GetString(2);
                ClassController.title = reader2.GetString(3);
                ClassController.days = reader2.GetString(4);
                ClassController.time = reader2.GetString(5);
                ClassController.professor = reader2.GetString(6);
                ClassController.block1 = reader2.GetInt32(7);
                ClassController.block2 = reader2.GetInt32(8);
                ClassController.color = reader2.GetString(12);
                ClassController.schedule = reader2.GetInt32(15);
                SearchList2.Add(ClassController);
            }

            conn.Close(); 
            
            MySqlCommand cmd3;
            MySqlDataReader reader3;
            conn.Open();

            query3 = "SELECT * FROM settings WHERE student_id = 2011401;";

            // Sending query to database
            cmd3 = new MySqlCommand(query3, conn);
            reader3 = cmd3.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader3.Read())
            {
                colors = reader3.GetBoolean(2);
                //System.Diagnostics.Debug.WriteLine(reader3.GetString(2));
            }

            conn.Close();

            if (!colors)
            {
                ViewData["Colors"] = "false";
            }
            else
            {
                ViewData["Colors"] = "true";
            }

            ViewData["Classes"] = SearchList;
            ViewData["Schedule_Classes"] = SearchList2;

            return View();
        }

        public async Task<IActionResult> RemoveClass(int idD)
        {

            //System.Diagnostics.Debug.WriteLine(cNameS);
            //System.Diagnostics.Debug.WriteLine(cCodeS);

            // save class to database
            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query2;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;

            conn.Open();

            //query2 = "INSERT INTO saved_classes (student_id,  class_id) values (2011401, " + id + ");";
            query2 = "DELETE from saved_classes where student_id = 2011401 and class_id = " + idD + ";";
            cmd = new MySqlCommand(query2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query2, conn);
            adapter.InsertCommand.ExecuteNonQuery();

            conn.Close();


            return RedirectToAction("Schedules");
            // when class is saved make it not search using new inputs, use old inputs
        }

        public async Task<IActionResult> RemoveSavedClass(int idR, string termR, string cCodeR, string cNameR, string professorR, string dayR, string timeR, string advR)
        {

            string term = termR;
            string cCode = cCodeR;
            string cName = cNameR;
            string professor = professorR;
            string day = dayR;
            string time = timeR;
            string adv = advR;


            // save class to database
            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query2;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;

            conn.Open();

            //query2 = "INSERT INTO saved_classes (student_id,  class_id) values (2011401, " + id + ");";
            query2 = "DELETE from saved_classes where student_id = 2011401 and class_id = " + idR + ";";
            cmd = new MySqlCommand(query2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query2, conn);
            adapter.InsertCommand.ExecuteNonQuery();

            conn.Close();


            return RedirectToAction("ClassResults", new { term, cCode, cName, professor, day, time, adv });
            // when class is saved make it not search using new inputs, use old inputs
        }

        public async Task<IActionResult> AddClassSchedule(int id, int s_id)
        {


            // save class to database
            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;
            string query2;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;

            conn.Open();

            query2 = "INSERT INTO schedules (student_id, schedule_id,  class_id) values (2011401, " + s_id + ", " + id + ");";
            //query2 = "INSERT INTO schedules (student_id, schedule_id,  class_id, color) values (2011401, " + s_id + ", " + id + ", " + color + ");";
            cmd = new MySqlCommand(query2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query2, conn);
            adapter.InsertCommand.ExecuteNonQuery();

            conn.Close();


            return RedirectToAction("Schedules");
        }

        public async Task<IActionResult> RemoveClassSchedule(int idR, int s_idR)
        {


            // save class to database
            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;
            string query2;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;

            conn.Open();

            query2 = "DELETE FROM schedules WHERE student_id = 2011401 AND schedule_id = " + s_idR + " AND class_id = " + idR + ";";
            cmd = new MySqlCommand(query2, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query2, conn);
            adapter.InsertCommand.ExecuteNonQuery();

            conn.Close();


            return RedirectToAction("Schedules");
        }

        public IActionResult Register()
        {
            List<Class> SearchList = new List<Class>();
            List<Class> SearchList2 = new List<Class>();


            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";
            bool colors = true;


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;
            string query2;
            string query3;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlCommand cmd2;
            MySqlDataReader reader;
            MySqlDataReader reader2;

            conn.Open();

            // Query to get all saved classes
            int studentID = 2011401;
            query = "SELECT * FROM running_classes a INNER JOIN saved_classes b ON a.id = b.class_id WHERE student_id = " + studentID + ";";

            // Sending query to database
            cmd = new MySqlCommand(query, conn);
            reader = cmd.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader.Read())
            {

                Class ClassController = new Class();

                ClassController.id = reader.GetInt32(0);
                ClassController.term = reader.GetString(1);
                ClassController.code = reader.GetString(2);
                ClassController.title = reader.GetString(3);
                ClassController.days = reader.GetString(4);
                ClassController.time = reader.GetString(5);
                ClassController.professor = reader.GetString(6);
                ClassController.color = reader.GetString(12);
                //ClassController.block1 = reader.GetInt32(6);
                //ClassController.block2 = reader.GetInt32(7);
                SearchList.Add(ClassController);
            }

            for (int i = 0; i < SearchList.Count(); i++)
            {
                Console.WriteLine(SearchList[i].title);
            }

            conn.Close();
            conn.Open();


            query2 = "SELECT * FROM regDB.running_classes a INNER JOIN regDB.saved_classes b ON a.id = b.class_id INNER JOIN regDB.schedules c ON b.class_id = c.class_id WHERE b.student_id = " + studentID + ";";

            // Sending query to database
            cmd2 = new MySqlCommand(query2, conn);
            reader2 = cmd2.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader2.Read())
            {

                Class ClassController = new Class();

                ClassController.id = reader2.GetInt32(0);
                ClassController.term = reader2.GetString(1);
                ClassController.code = reader2.GetString(2);
                ClassController.title = reader2.GetString(3);
                ClassController.days = reader2.GetString(4);
                ClassController.time = reader2.GetString(5);
                ClassController.professor = reader2.GetString(6);
                ClassController.block1 = reader2.GetInt32(7);
                ClassController.block2 = reader2.GetInt32(8);
                ClassController.color = reader2.GetString(12);
                ClassController.schedule = reader2.GetInt32(15);
                SearchList2.Add(ClassController);
            }

            conn.Close();

            MySqlCommand cmd3;
            MySqlDataReader reader3;
            conn.Open();

            query3 = "SELECT * FROM settings WHERE student_id = 2011401;";

            // Sending query to database
            cmd3 = new MySqlCommand(query3, conn);
            reader3 = cmd3.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader3.Read())
            {
                colors = reader3.GetBoolean(2);
                //System.Diagnostics.Debug.WriteLine(reader3.GetString(2));
            }

            conn.Close();

            if (!colors)
            {
                ViewData["Colors"] = "false";
            }
            else
            {
                ViewData["Colors"] = "true";
            }

            ViewData["Classes"] = SearchList;
            ViewData["Schedule_Classes"] = SearchList2;
            ViewData["select"] = TempData["select"] as string;

            return View();
        }

        public IActionResult viewSchedule(string schedulePick)
        {

            TempData["select"] = schedulePick;

            return RedirectToAction("Register");
        }

        public IActionResult ColorChange(string colorC, int idC)
        {
            //open connection, change color saved in schedules database for class --- table UPDATE??
            // update all classes with class_id not just one

            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;

            conn.Open();

            query = "UPDATE saved_classes SET color = '" + colorC + "' WHERE class_id = " + idC + ";";
            cmd = new MySqlCommand(query, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query, conn);
            adapter.InsertCommand.ExecuteNonQuery();

            conn.Close();


            return RedirectToAction("Schedules");
        }
        public IActionResult Settings()
        {
            bool colors = true;
            string color;

            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;
            conn.Open();

            query = "SELECT * FROM settings WHERE student_id = 2011401;";

            // Sending query to database
            cmd = new MySqlCommand(query, conn);
            reader = cmd.ExecuteReader();

            // Getting results from MySQL and creating objects from data
            while (reader.Read())
            {
                colors = reader.GetBoolean(2);
            }

            conn.Close();

            if(!colors)
            {
                ViewData["Colors"] = "false";
            }
            else
            {
                ViewData["Colors"] = "true";
            }

            return View();
        }

        public IActionResult SettingsChange(string colorCheck2)
        {

            string server = "localhost";
            string database = "regDB";
            string username = "root";
            string password = "Password123";


            string connstring = "SERVER=" + server + ";" + "DATABASE=" + database + ";" + "UID=" + username + ";" + "PASSWORD=" + password + ";";
            string query;

            MySqlConnection conn = new MySqlConnection(connstring);
            MySqlCommand cmd;
            MySqlDataReader reader;
            conn.Open();

            query = "UPDATE settings SET colors = " + colorCheck2 + " WHERE student_id = 2011401;";
            cmd = new MySqlCommand(query, conn);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            adapter.InsertCommand = new MySqlCommand(query, conn);
            adapter.InsertCommand.ExecuteNonQuery();
            System.Diagnostics.Debug.WriteLine(colorCheck2);
            conn.Close();

            return RedirectToAction("Settings");
        }
    }
}