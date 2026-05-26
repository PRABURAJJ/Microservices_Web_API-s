using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Product_Api.Models;

namespace Product_Api.Controllers
{
    [Route("Api/[Controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly string constr;
        private readonly ILogger<ProductController> logger;

        public ProductController(IConfiguration? config, ILogger<ProductController> log)
        {
            if (config == null)
            {
                throw new ArgumentNullException("config");
            }
            constr = config.GetConnectionString("DatabaseConnection") ?? throw new InvalidOperationException("Database connection is missinng");
            logger = log;
        }
        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            try
            {
                List<Product> products = new List<Product>();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * FROM tbl_product1";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {

                    products.Add(new Product
                    {

                        Id = Convert.ToInt32(sdr["id"]),
                        Name = sdr["Name"].ToString() ?? "",
                        Price = Convert.ToInt32(sdr["Price"].ToString()),
                        Stock = Convert.ToInt32(sdr["Stock"].ToString())
                    });
                }
                con.Close();
                return products;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, new { error = "Internal server Error" });


            }
        }
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            try
            {
                Product orders = new Product();
                SqlConnection con = new SqlConnection(constr);
                string query = "SELECT * FROM tbl_product1 WHERE  Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                if (sdr.Read())
                {

                    orders = new Product
                    {

                        Id = Convert.ToInt32(sdr["id"]),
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
                return StatusCode(500, new { error = "Internal server Error" });


            }
        }

        [HttpPost]
        public ActionResult Post([FromBody] Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "INSERT INTO tbl_product1 VALUES (@name,@Price,@Stock)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("Name", product.Name);
                    cmd.Parameters.AddWithValue("Price", product.Price);
                    cmd.Parameters.AddWithValue("Stock", product.Stock);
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
        public ActionResult Put(int id, [FromBody] Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    SqlConnection con = new SqlConnection(constr);
                    string query = "UPDATE tbl_product1 SET Name = @Name, Price = @Price, Stock = @Stock WHERE Id = @Id;";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("Id", id);
                    cmd.Parameters.AddWithValue("Name", product.Name);
                    cmd.Parameters.AddWithValue("Price", product.Price);
                    cmd.Parameters.AddWithValue("Stock", product.Stock);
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
                    string query = "DELETE FROM tbl_product1  WHERE Id = @Id;";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("Id", id);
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
