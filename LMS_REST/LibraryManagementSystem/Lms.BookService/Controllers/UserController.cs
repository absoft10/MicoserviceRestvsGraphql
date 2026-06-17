using Lms.BookService.Models;
using Microsoft.AspNetCore.Mvc;
using TheDotNetFactory.Framework.ClassLibrary;

namespace Lms.BookService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        [HttpPost]
        public async Task<ActionResult<User>> AddUser([FromBody]  User user)
        {
            Console.WriteLine("SF Manager Info:");
            Console.WriteLine($"ManagerName: {user.Manager_Name__c}");
            Console.WriteLine($"ManagerEmail: {user.Manager_Email_Address__c}");

            return Ok(user);
        }


    }
}
