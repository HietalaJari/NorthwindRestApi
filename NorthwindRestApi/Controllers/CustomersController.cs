using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;
using System.Diagnostics.CodeAnalysis;

namespace NorthwindRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        //Alustetaan tietokantayhteys
        NorthwindOriginalContext db = new NorthwindOriginalContext();
        //NorthwindOriginalContext db = new(); = sama asia

        // Hakee kaikki asiakkaat tietokannasta
        [HttpGet]
        public ActionResult GetAllCustomers()
        {
            try
            {
                var customers = db.Customers.ToList();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex.InnerException);
            }
        }

        // Hakee yhden asiakkaan id:n perusteella
        [HttpGet("{id}")]
        //[Route("{id}")] //Vaihtoehtoinen tapa määritellä reitti
        public ActionResult GetOneCustomersById(string id)
        {
            try
            {
                var asiakas = db.Customers.Find(id);
                if (asiakas != null)
                {
                    return Ok(asiakas);
                }
                else
                {
                    //return BadRequest("Asiakasta id:llä" + id + "ei löydy");
                    return NotFound($"Asiakasta id:llä {id} ei löydy"); //string interpolation
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex);
            }
        }

        // Lisää uuden asiakkaan tietokantaan
        [HttpPost]
        public ActionResult AddNew([FromBody] Customer cust)
        {
            try
            {
                db.Customers.Add(cust);
                db.SaveChanges();
                return Ok($"Asiakas lisätty tietokantaan {cust.CompanyName} paikasta {cust.City}");
            }
            catch (Exception e)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
            }

        }

        // Poistaa asiakkaan id:n perusteella
        [HttpDelete("{id}")]
        public ActionResult Delete(string id) 
        {
            var asiakas = db.Customers.Find(id);

            if(asiakas != null) //jos id:llä löytyy asiakas
            {
                try
                {
                    db.Customers.Remove(asiakas);
                    db.SaveChanges();
                    return Ok($"Asiakas id:llä {id} poistettu tietokannasta");
                }
                catch (Exception e)
                {
                    return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
                }
            }
            else
            {
                return NotFound($"Asiakasta id:llä {id} ei löydy");
            }
        }


    }
}
