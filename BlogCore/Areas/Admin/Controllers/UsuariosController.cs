using BlogCore.AccesoDatos.Data.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BlogCore.Areas.Admin.Controllers
{
    [Authorize]//Agrega la autorización para que solo los que son del Area lo puedan ver
    [Area("Admin")]
    public class UsuariosController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        public UsuariosController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }
        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)this.User.Identity;//recuperamos el usuario autenticado
            var usuarioActual = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            return View(_contenedorTrabajo.Usuario.GetAll(u => u.Id != usuarioActual.Value));//recupero todos los usuarios a excepción del autenticado
        }

        public IActionResult Bloquear(string id)
        {
            if (id == null) return NotFound();
            _contenedorTrabajo.Usuario.BloquearUsuario(id);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Desbloquear(string id)
        {
            if (id == null) return NotFound();
            _contenedorTrabajo.Usuario.DesbloquerUsuario(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
