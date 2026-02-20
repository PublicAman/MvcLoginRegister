using Microsoft.AspNetCore.Mvc;
using MvcLoginRegister.Dtos;
using MvcLoginRegister.Servies.IRegisterServies;

namespace MvcLoginRegister.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthServies _authServies;

        public AuthController(IAuthServies authServies)
        {
            _authServies = authServies;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _authServies.GetAllUsers();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
                return View(registerDto);

            await _authServies.CreateNewData(registerDto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _authServies.GetDataById(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
       // [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            await _authServies.DeleteData(id);
            return RedirectToAction("Index");
        }
    }
}
