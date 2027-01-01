using Business.Abstract;
using Entities.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _rentalService;

        public RentalsController(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        [HttpGet("getrentaldetails")]
        public IActionResult GetRentalDetails()
        {
            var result = _rentalService.GetRentalDetails();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("getmine")]
        public IActionResult GetMine()
        {
            var result = _rentalService.GetMine();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // Kayıt oluşturmaz, sadece fiyatı ve uygunluğu hesaplar.
        [AllowAnonymous]
        [HttpPost("quote")]
        public IActionResult Quote(RentalQuoteRequestDto request)
        {
            var result = _rentalService.GetQuote(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("reserve")]
        public IActionResult Reserve(RentalRequestDto request)
        {
            var result = _rentalService.Reserve(request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("cancel")]
        public IActionResult Cancel(int rentalId)
        {
            var result = _rentalService.Cancel(rentalId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("complete")]
        public IActionResult Complete(int rentalId)
        {
            var result = _rentalService.Complete(rentalId);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
