using Microsoft.AspNetCore.Mvc;
using MvcNetCoreCryptography.Models;
using MvcNetCoreCryptography.Repositories;

namespace MvcNetCoreCryptography.Controllers
{
    public class UsuariosController : Controller
    {
        private RepositoryUsuarios repo;
        public UsuariosController(RepositoryUsuarios repo)
        {
            this.repo = repo;
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(string nombre, string email, string imagen, string password)
        {
            await this.repo.RegisterUserAsync(nombre, email, imagen, password);
            ViewData["MENSAJE"] = "Usuario registrado correctamente";
            return View();
        }
/*-----------------------------------------------------------*/
        public IActionResult LogIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> LogIn(string email, string password)
        {
            Usuario user = await this.repo.LogInUserAsync(email, password);
            if (user == null)
            {
                ViewData["MENSAJE"] = "Usuario o contraseña incorrectos";
                return View();
            }
            else
            {
                return View(user);
            }
        }
    }
}
