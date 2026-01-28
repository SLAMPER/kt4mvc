using Microsoft.AspNetCore.Mvc;

namespace kt4mvc.Controllers
{ 
    public class EchoController : Controller
    {
        [HttpGet]
        public IActionResult Get()
        {
            Response.ContentType = "text/plain";
            return Content("GET");
        }
 
        [HttpPost]
        public IActionResult Post()
        {
            Response.ContentType = "text/plain";
            return Content("POST");
        }

        [HttpGet]
        public IActionResult Headers()
        {
            Response.ContentType = "application/json";
            return Json(Request.Headers);
        }

        [HttpGet]
        public IActionResult Query()
        {
            Response.ContentType = "application/json";
            return Json(Request.Query);
        }

        [HttpPost]
        public async Task<IActionResult> Body()
        {
            Response.ContentType = "text/plain";

            string bodymes = await new StreamReader(Request.Body).ReadToEndAsync();

            return Content(bodymes);
        }
    }
}