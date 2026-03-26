using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IConfiguration _config;

        public StudentController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Student> list = new List<Student>();

            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                string query = "SELECT * FROM Students_Data";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Student
                    {
                        Id = (int)dr["Id"],
                        Name = dr["Name"].ToString(),
                        Age = (int)dr["Age"],
                        Course = dr["Course"].ToString()
                    });
                }
            }

            return Ok(list);
        }
    }
}