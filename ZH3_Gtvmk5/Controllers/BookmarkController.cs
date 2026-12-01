using ZH3_Gtvmk5.JokeModels;
using Microsoft.AspNetCore.Mvc;

namespace ZH3_Gtvmk5.Controllers
{
    [Route("api/bookmarks")]
    [ApiController]
    public class BookmarkController : ControllerBase
    {
        // GET api/bookmarks - teljes tartalom
        [HttpGet]
        public IActionResult Get()
        {
            FunnyDatabaseContext context = new FunnyDatabaseContext();
            return Ok(context.Bookmarks.ToList());
        }

        // GET api/bookmarks/5 - egy rekord
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            FunnyDatabaseContext context = new FunnyDatabaseContext();
            var keresett = context.Bookmarks.Find(id);
            if (keresett == null)
            {
                return NotFound();
            }
            return Ok(keresett);
        }

        // POST api/bookmarks - új rekord
        [HttpPost]
        public IActionResult Post([FromBody] Bookmark uj)
        {
            FunnyDatabaseContext context = new FunnyDatabaseContext();
            context.Bookmarks.Add(uj);
            context.SaveChanges();
            return Ok(uj);
        }

        // POST api/bookmarks/5 - módosítás
        [HttpPost("{id}")]
        public IActionResult Post(int id, [FromBody] Bookmark uj)
        {
            FunnyDatabaseContext context = new FunnyDatabaseContext();
            var regi = context.Bookmarks.Find(id);
            if (regi == null)
            {
                return NotFound();
            }
            regi.Title = uj.Title;
            regi.Url = uj.Url;
            regi.Category = uj.Category;
            regi.CreatedAt = uj.CreatedAt;
            context.SaveChanges();
            return Ok(regi);
        }

        // DELETE api/bookmarks/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            FunnyDatabaseContext context = new FunnyDatabaseContext();
            var torlendo = context.Bookmarks.Find(id);
            if (torlendo == null)
            {
                return NotFound();
            }
            context.Bookmarks.Remove(torlendo);
            context.SaveChanges();
            return Ok();
        }
    }
}
