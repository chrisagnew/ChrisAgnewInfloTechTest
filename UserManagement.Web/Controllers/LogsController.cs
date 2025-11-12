using Microsoft.AspNetCore.Mvc;

namespace UserManagement.WebMS.Controllers;

public class LogsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}
