using Microsoft.AspNetCore.Mvc;
using MvcLoginRegister.Dtos;
using MvcLoginRegister.Servies.IRegisterServies;

namespace MvcLoginRegister.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAuthServies _authServies;
        public LoginController(IAuthServies authServies)
        {
            _authServies = authServies;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _authServies.LoginAsync(loginDto);

            if (result.User != null)
            {
                TempData["SuccessMessage"] = "Login Successfully Completed!";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        [HttpPost]
        public IActionResult Logout()
        {
            return View("Logout Successfully....");
        }
        
    }
}
