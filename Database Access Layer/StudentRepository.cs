using Student_Application.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Student_Application.Database_Access_Layer
{
    public class StudentRepository
    {
        private readonly string conString = "Server = DELL; Database = CRUD; Trusted_Connection = True; TrustServerCertificate = True";

        private string query;
        public bool AddStudent( Student s)
        {
            query = "insert into tblStudent(StuName,marks) values(@n,@m)";

            SqlConnection con = new SqlConnection(conString);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@n", SqlDbType.VarChar).Value = s.StuName;
            cmd.Parameters.Add("@m", SqlDbType.Decimal).Value = s.Marks;

           int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }
        public bool UpdateStudent(int id,Student s)
        {
            query = "update  tblStudent set StuName=@n ,marks=@m where id =@id";

            SqlConnection con = new SqlConnection(conString);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@n", SqlDbType.VarChar).Value = s.StuName;
            cmd.Parameters.Add("@m", SqlDbType.Decimal).Value = s.Marks;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }
        public bool RemoveStudent(int id)
        {
            query = "delete from tblStudent where id = @id";

            SqlConnection con = new SqlConnection(conString);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

            int res = cmd.ExecuteNonQuery();
            con.Close();
            return res > 0;
        }

        public IList<Student> GetAllStudent()
        {
            List<Student> students = new List<Student>();

            query = "Select * from tblStudent";

            SqlConnection con = new SqlConnection(conString);

            con.Open();
            SqlCommand cmd = new SqlCommand (query, con);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = (int)reader["Id"];
                string name = (string)reader["stuName"];
                decimal marks = reader.GetDecimal(2);

                Student s = new Student()
                {
                    Id = id,
                    StuName = name,
                    Marks = marks,
                };
                students.Add(s);
            }
            con.Close();
            return students;
        }

        public Student GetStudentById(int id)
        {
            return this.GetAllStudent().ToList().FirstOrDefault(ob => ob.Id == id);
        }
    }
}
