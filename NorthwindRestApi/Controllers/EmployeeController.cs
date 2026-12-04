using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;

namespace NorthwindRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        //Dependency Injectionillä välitetty tietokantayhteys
        private NorthwindOriginalContext db;

        public EmployeeController(NorthwindOriginalContext dbparametri)
        {
            db = dbparametri;
        }
       
        //Kaiken haku
        [HttpGet]
        public ActionResult GetAllEmployees()
        {
            try
            {
                var employee = db.Employees.ToList();
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex.InnerException);
            }
        }

        //Haku Id:llä
        [HttpGet("{id}")]
        public ActionResult GetOneEmployeeById(int id)
        {
            try
            {
                var employee = db.Employees.Find(id);
                if (employee != null)
                {
                    return Ok(employee);
                }
                else
                {

                    return NotFound($"Työntekijää id:llä {id} ei löydy");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + ex);
            }
        }

        //Haku nimellä tai nimenosalla
        [HttpGet("employeename/{cname}")]
        public ActionResult GetByName(string cname)
        {
            try
            {
                var employees = db.Employees
                    .Where(e =>
                        e.FirstName.Contains(cname) ||
                        e.LastName.Contains(cname))
                    .Select(e => new
                    {
                        e.FirstName,
                        e.LastName,
                        e.Title
                    })
                    .ToList();

                return Ok(employees);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Uuden lisäys
        [HttpPost]
        public ActionResult AddNew([FromBody] Employee emplo)
        {
            try
            {
                db.Employees.Add(emplo);
                db.SaveChanges();
                return Ok($"Työntekijä lisätty: {emplo.FirstName} {emplo.LastName}");
            }
            catch (Exception e)
            {
                return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
            }
        }

        //Poisto
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var employee = db.Employees.Find(id);

            if (employee != null)
            {
                try
                {
                    db.Employees.Remove(employee);
                    db.SaveChanges();
                    return Ok($"Työntekijä id:llä {id} poistettu tietokannasta");
                }
                catch (Exception e)
                {
                    return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
                }
            }
            else
            {
                return NotFound($"Työntekijää id:llä {id} ei löydy");
            }
        }

        //Päivitys
        [HttpPut("{id}")]
        public ActionResult EditEmployee(int id, [FromBody] Employee emplo)
        {
            var employee = db.Employees.Find(id);

            if (employee != null)
            {
                try
                {
                    employee.FirstName = emplo.FirstName;
                    employee.LastName = emplo.LastName;
                    employee.Title = emplo.Title;
                    employee.TitleOfCourtesy = emplo.TitleOfCourtesy;
                    employee.BirthDate = emplo.BirthDate;
                    employee.HireDate = emplo.HireDate;
                    employee.Address = emplo.Address;
                    employee.City = emplo.City;
                    employee.Region = emplo.Region;
                    employee.PostalCode = emplo.PostalCode;
                    employee.Country = emplo.Country;
                    employee.HomePhone = emplo.HomePhone;
                    employee.Extension = emplo.Extension;
                    employee.Notes = emplo.Notes;
                    employee.Photo = null;
                    employee.ReportsTo = null;

                    db.SaveChanges();

                    return Ok($"Työntekijän id:llä {id} tiedot päivitetty");
                }
                catch (Exception e)
                {
                    return BadRequest("Tapahtui virhe. Lue lisää: " + e.InnerException);
                }
            }
            else
            {
                return NotFound($"Työntekijää id:llä {id} ei löydy");
            }
        }

    }
}
