using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskerFullStack.Client.Models;
using TaskerFullStack.Data;
using TaskerFullStack.Models;

namespace TaskerFullStack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskerItemController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public TaskerItemController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //get: api/TaskerItem
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskerItem>>> GetTaskerItems()
        {
            string userId = _userManager.GetUserId(User);

            List<DBTaskerItem> items = await _context.TaskerItems.Where(t => t.UserId == userId).ToListAsync();

            return items;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskerItem>> GetTaskerItem([FromRoute] Guid id)
        {
            string userId = _userManager.GetUserId(User);

            DBTaskerItem? dBTaskerItem = await _context.TaskerItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (dBTaskerItem is null)
            {
                return NotFound();
            }

            return dBTaskerItem;
        }

        //put: api/TaskerItem/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskerItem>> PutDbTaskerItem([FromRoute] Guid id, [FromBody] TaskerItem taskerItem)
        {
            if (id != taskerItem.Id)
            {
                return BadRequest();
            }

            string userId = _userManager.GetUserId(User);

            DBTaskerItem? dBTaskerItem = await _context.TaskerItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (dBTaskerItem is null)
            {
                return NotFound();
            }
            else
            {
                dBTaskerItem.Name = taskerItem.Name;
                dBTaskerItem.IsComplete = taskerItem.IsComplete;

                _context.TaskerItems.Update(dBTaskerItem);
                await _context.SaveChangesAsync();

                return NoContent();
            }
        }

        //Post: api/TaskerItem
        [HttpPost]
        public async Task<ActionResult<TaskerItem>> PostDbTaskerItem([FromBody] TaskerItem taskerItem)
        {

            DBTaskerItem dBTaskerItem = new();
            //dBTaskerItem.Id = taskerItem.Id;
            dBTaskerItem.Name = taskerItem.Name;
            dBTaskerItem.IsComplete = taskerItem.IsComplete;
            dBTaskerItem.UserId = _userManager.GetUserId(User);

            _context.TaskerItems.Add(dBTaskerItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTaskerItem", new { id = dBTaskerItem.Id }, dBTaskerItem);
        }

        //Delete: api/TaskerItem/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDbTaskerItem([FromRoute] Guid id)
        {
            string userId = _userManager.GetUserId(User);
            DBTaskerItem? dBTaskerItem = await _context.TaskerItems.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (dBTaskerItem is null)
            {
                return NotFound();
            }
            else
            {
                _context.TaskerItems.Remove(dBTaskerItem);
                await _context.SaveChangesAsync();
                return NoContent();
            }

        }
    }
}
