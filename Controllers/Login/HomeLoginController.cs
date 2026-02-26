using Microsoft.AspNetCore.Mvc;

using System.Data;
using System.Net;
using System.Text;


namespace travelexpensemanagement.Controllers.Login
{
    public class HomeLoginController : Controller
    {

     
        

       

        public IActionResult Index()
        {
            return View("~/Views/HomeLogin/Index.cshtml");
        }

        
    }
}
