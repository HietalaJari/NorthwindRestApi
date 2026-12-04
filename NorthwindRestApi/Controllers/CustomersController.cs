using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace NorthwindRestApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        //Alustetaan tietokantayhteys perinteinen
        //NorthwindOriginalContext db = new NorthwindOriginalContext();
        //NorthwindOriginalContext db = new(); = sama asia

        //Dependency Injectionillä välitetty tietokantayhteys
        private NorthwindOriginalContext db;

        public CustomersController(NorthwindOriginalContext dbparametri)
        {
            db = dbparametri;
        }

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

        // Päivittää asiakkaan tiedot id:n perusteella
        [HttpPut("{id}")]
        public ActionResult EditCustomer(string id, [FromBody] Customer customer)
        {
            var asiakas = db.Customers.Find(id);
            if (asiakas != null) //jos id:llä löytyy asiakas
            {
                try
                {
                    asiakas.CompanyName = customer.CompanyName;
                    asiakas.ContactName = customer.ContactName;
                    asiakas.ContactTitle = customer.ContactTitle;
                    asiakas.Address = customer.Address;
                    asiakas.City = customer.City;
                    asiakas.Region = customer.Region;
                    asiakas.PostalCode = customer.PostalCode;
                    asiakas.Country = customer.Country;
                    asiakas.Phone = customer.Phone;
                    asiakas.Fax = customer.Fax;
                    db.SaveChanges();
                    return Ok($"Asiakkaan id:llä {id} tiedot päivitetty");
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

        //Hakee nimen osan perusteella
        [HttpGet("companyname/{cname}")]
        public ActionResult GetByName(string cname)
        {
            try
            {
                var cust = db.Customers.Where(c => c.CompanyName.Contains(cname));
                // var cust = from c in db.Customers where c.CompanyName.Contains(cname) select c; <-- sama mutta traditionaalisemmalla syntaksilla
                // var cust = db.Customers.Where(c => c.CompanyName == cname); tarkka haku
                return Ok(cust);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
