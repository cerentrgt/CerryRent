using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactMessageService _contactMessageService;

        public ContactController(IContactMessageService contactMessageService)
        {
            _contactMessageService = contactMessageService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _contactMessageService.GetAll();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [AllowAnonymous]
        [EnableRateLimiting("sensitive")]
        [HttpPost("add")]
        public IActionResult Add(ContactMessage message)
        {
            var result = _contactMessageService.Add(message);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("delete")]
        public IActionResult Delete(ContactMessage message)
        {
            var result = _contactMessageService.Delete(message);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
