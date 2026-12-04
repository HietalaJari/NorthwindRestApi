using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;

namespace NorthwindRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //Dependency Injectionillä välitetty tietokantayhteys
        private NorthwindOriginalContext db;

        public ProductController(NorthwindOriginalContext dbparametri)
        {
            db = dbparametri;
        }

        //Kaikkien haku
        [HttpGet]
        public ActionResult GetAllProducts()
        {
            try
            {
                var products = db.Products.ToList();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex.InnerException);
            }
        }

        //Haku Id:llä
        [HttpGet("{id}")]
        public ActionResult GetOneProductsById(int id)
        {
            try
            {
                var tuote = db.Products.Find(id);
                if (tuote != null)
                {
                    return Ok(tuote);
                }
                else
                {
                    
                    return NotFound($"Tuotetta id:llä {id} ei löydy");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex);
            }
        }

        //Haku nimellä tai nimenosalla
        [HttpGet("productname/{cname}")]
        public ActionResult GetByName(string cname)
        {
            try
            {
                var cust = db.Products.Where(c => c.ProductName.Contains(cname));
                return Ok(cust);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Uuden lisäys
        [HttpPost]
        public ActionResult AddNew([FromBody] Product prod)
        {
            try
            {
                db.Products.Add(prod);
                db.SaveChanges();
                return Ok($"Tuote lisätty tietokantaan {prod.ProductName}");
            }
            catch (Exception e)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
            }

        }

        //Päivitys
        [HttpPut("{id}")]
        public ActionResult EditProduct(int id, [FromBody] Product product)
        {
            var tuotteet = db.Products.Find(id);
            if (tuotteet != null)
            {
                try
                {
                    tuotteet.ProductName = product.ProductName;
                    tuotteet.SupplierId = product.SupplierId;
                    tuotteet.CategoryId = product.CategoryId;
                    tuotteet.QuantityPerUnit = product.QuantityPerUnit;
                    tuotteet.UnitPrice = product.UnitPrice;
                    tuotteet.UnitsInStock = product.UnitsInStock;
                    tuotteet.UnitsOnOrder = product.UnitsOnOrder;
                    tuotteet.ReorderLevel = product.ReorderLevel;
                    tuotteet.Discontinued = product.Discontinued;
                    db.SaveChanges();
                    return Ok($"Tuote id:llä {id} tiedot päivitetty");
                }
                catch (Exception e)
                {
                    return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
                }
            }
            else
            {
                return NotFound($"Tuotetta id:llä {id} ei löydy");
            }
        }

        // Poistaa tuotteen id:n perusteella
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var tuoteet = db.Products.Find(id);

            if (tuoteet != null) //jos id:llä löytyy tuote
            {
                try
                {
                    db.Products.Remove(tuoteet);
                    db.SaveChanges();
                    return Ok($"Tuote id:llä {id} poistettu tietokannasta");
                }
                catch (Exception e)
                {
                    return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
                }
            }
            else
            {
                return NotFound($"Tuotetta id:llä {id} ei löydy");
            }
        }


    }
}
