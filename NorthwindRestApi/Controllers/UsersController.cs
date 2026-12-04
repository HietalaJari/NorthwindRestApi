using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NorthwindRestApi.Models;

namespace NorthwindRestApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly NorthwindOriginalContext db;

        public UsersController(NorthwindOriginalContext dbparametri)
        {
            db = dbparametri;
        }

        [HttpGet]

        public ActionResult GetAll()
        {
            var users = db.Users;

            foreach (var user in users)
            {
                user.Password = null;
            }
            return Ok(users);

        }

        [HttpPost]
        public ActionResult PostCreateNew([FromBody] User u)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                db.Users.Add(u);
                db.SaveChanges();
                return Ok(new { message = "Lisättiin käyttäjä " + u.UserName });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lisääminen ei onnistunut: " + ex.Message });
            }
        }

        [HttpPut("{id}")]
        public ActionResult PutEdit(int id, [FromBody] UserEditDto u)
        {
            try
            {
                var user = db.Users.Find(id);

                if (user == null)
                {
                    return NotFound();
                }

                user.FirstName = u.FirstName;
                user.LastName = u.LastName;
                user.Email = u.Email;
                user.UserName = u.UserName;
                user.AccesslevelId = u.AccesslevelId;

                db.SaveChanges();

                return Ok(new { message = "Muokattiin käyttäjää " + user.UserName });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Muokkaaminen ei onnistunut: " + ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                var user = db.Users.Find(id);

                if (user == null)
                {
                    return NotFound();
                }

                db.Users.Remove(user);
                db.SaveChanges();

                return Ok(new { message = "Poistettiin käyttäjä " + user.UserName });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Poistaminen ei onnistunut: " + ex.Message });
            }
        }
    }
}
