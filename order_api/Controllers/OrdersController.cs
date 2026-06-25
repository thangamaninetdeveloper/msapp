using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using order_api.Model;
using System.Reflection;

namespace order_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly string constr;
        private readonly ILogger<OrdersController> logger;

        public OrdersController(IConfiguration? config, ILogger<OrdersController> log)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            constr = config.GetConnectionString("DevConnection")
                ?? throw new InvalidOperationException("Database configuration is missing");
            logger = log;
        }

        //http get 
        [HttpGet]
        public ActionResult<IEnumerable<Order>> Get()
        {
            try
            {
                List<Order> orders = new List<Order>();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * from tbl_order";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    orders.Add(new Order
                    {
                        Id = Convert.ToInt32(sdr["Id"]),
                        ProductId = Convert.ToInt32(sdr["ProductId"]),
                        Quantity = Convert.ToInt32(sdr["Quantity"].ToString()),
                        TotalPrice = Convert.ToInt32(sdr["TotalPrice"].ToString())
                    });
                }
                con.Close();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }


        }

        [HttpPost]
        public ActionResult Post([FromBody] Order Order)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "INSERT INTO tbl_order VALUES(@ProductId,@Quantity,@TotalPrice)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductId", Order.ProductId);
                    cmd.Parameters.AddWithValue("@Quantity", Order.Quantity);
                    cmd.Parameters.AddWithValue("@TotalPrice", Order.TotalPrice);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return Ok();
                }
                else
                {
                    return BadRequest(ModelState);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Order Order)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "UPDATE tbl_order SET ProductId=@ProductId,Quantity=@Quantity,TotalPrice=@TotalPrice WHERE Id=@Id;";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@ProductId", Order.ProductId);
                    cmd.Parameters.AddWithValue("@Quantity", Order.Quantity);
                    cmd.Parameters.AddWithValue("@TotalPrice", Order.TotalPrice);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return Ok();
                }
                else
                {
                    return BadRequest(ModelState);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "DELETE FROM tbl_order WHERE Id=@Id;";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    return Ok();
                }
                else
                {
                    return BadRequest(ModelState);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            try
            {
                Order orders = new Order();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * from tbl_order Where Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {
                    orders = new Order
                    {
                        Id = Convert.ToInt32(sdr["Id"]),
                        ProductId = Convert.ToInt32(sdr["ProductId"]),
                        Quantity = Convert.ToInt32(sdr["Quantity"].ToString()),
                        TotalPrice = Convert.ToInt32(sdr["TotalPrice"].ToString())
                    };
                }
                con.Close();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }
        }
    }
}
