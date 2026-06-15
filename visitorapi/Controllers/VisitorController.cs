using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace visitorapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitorController : ControllerBase
    {

        private readonly IConfiguration _config;

        public VisitorController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var list = new List<visitormodel>();
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand("SELECT * FROM visitortbl", con);
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                list.Add(new visitormodel
                {
                    visitorid = rdr.GetInt32(0),
                    name = rdr.GetString(1),
                    company = rdr.GetString(2)
                });
            }
            return Ok(list);
        }
    }
}
