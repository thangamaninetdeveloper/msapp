using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using product_api.Models;
using System.Collections;

namespace product_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly string constr;
        private readonly ILogger<ProductsController> logger;

        public ProductsController(IConfiguration? config , ILogger<ProductsController>log)
        {
            if(config==null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            constr = config.GetConnectionString("DevConnection")
                ?? throw new InvalidOperationException("Database configuration is missing");
                logger = log;
        }


        //http get 
        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            try
            {
                List<Product> products = new List<Product>();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * from tbl_product";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    products.Add(new Product
                    {
                        Id = Convert.ToInt32(sdr["Id"]),
                        Name = sdr["Name"].ToString()??"",
                        Price = Convert.ToInt32(sdr["Price"].ToString()),
                        Stock = Convert.ToInt32(sdr["Stock"].ToString())
                    });
                }
                con.Close();
                return Ok(products);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal Server Error." });
            }
        }



        //GET api/<ProductControls>/5
        //get_by_id

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            try
            {
                Product orders = new Product();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * from tbl_product Where Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {
                    orders=new Product
                    {
                        Id = Convert.ToInt32(sdr["Id"]),
                        Name = sdr["Name"].ToString() ?? "",
                        Price = Convert.ToInt32(sdr["Price"].ToString()),
                        Stock = Convert.ToInt32(sdr["Stock"].ToString())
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

        //POST api /<ProductsController>
        [HttpPost]
        public ActionResult Post([FromBody] Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                   
                    SqlConnection con = new SqlConnection(constr);
                    string query = "INSERT INTO tbl_product VALUES(@Name,@Price,@Stock);";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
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




        //PUT api /<ProductsController>
        [HttpPut("{id}")]
        public ActionResult Put(int id,[FromBody] Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    SqlConnection con = new SqlConnection(constr);
                    string query = "UPDATE tbl_product SET Name=@Name,Price=@Price,Stock=@Stock Where Id=@Id;";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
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






        //DELETE api /<ProductsController>
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "DELETE FROM tbl_product WHERE Id=@Id;";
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


    }
}
