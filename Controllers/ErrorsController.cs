using Microsoft.AspNetCore.Mvc;

namespace EMS.Controllers
{
    public class ErrorsController : Controller
    {
        [Route("Errors/{statusCode}")]
        public IActionResult HandleErrorCode(int statusCode)
        {
            var result = statusCode switch
            {
                404 => View("NotFound"),
                500 => View("ServerError"),
                _ => View("Error")
            };

            return result;
        }
    }
}
