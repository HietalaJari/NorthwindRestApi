using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;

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
            var customers = db.Customers.ToList();
            return Ok(customers);
        }
    }
}
