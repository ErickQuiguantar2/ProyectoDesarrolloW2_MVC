using System.Diagnostics;
using CRUDCORE2026_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CRUDCORE2026_MVC.Models.ViewModels;

namespace CRUDCORE2026_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly RegistroUsuariosContext _DBContext;

        public HomeController(RegistroUsuariosContext contexto)
        {
            _DBContext = contexto;
        }

        public IActionResult Index()
        {
            List<Usuario> ListaUsuarios = _DBContext.Usuarios.Include(c => c.oCargo).ToList();
            return View(ListaUsuarios);
        }

        [HttpGet]
        public IActionResult Usuario_Detalle(int idUsuario)
        {
            UsuarioVM oUsuarioVM = new UsuarioVM()
            {
                oUsuario = new Usuario(),
                oListaCargo = _DBContext.Cargos.Select(cargo => new SelectListItem()
                {
                    Text = cargo.Descripcion,
                    Value = cargo.IdCargo.ToString()
                }).ToList()
            };

            if (idUsuario != 0)
            {
                oUsuarioVM.oUsuario = _DBContext.Usuarios.Find(idUsuario);
            }
            return View(oUsuarioVM);
        }
        [HttpPost]
        public IActionResult Usuario_Detalle(UsuarioVM oUsuarioVM)
        {
            if (oUsuarioVM.oUsuario.IdUsuario == 0)
            {
                _DBContext.Usuarios.Add(oUsuarioVM.oUsuario);
            }
            else
            {
                _DBContext.Usuarios.Update(oUsuarioVM.oUsuario);
            }

            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Eliminar(int idUsuario)
        {
            Usuario oUsuario = _DBContext.Usuarios.Include(c => c.oCargo).Where(u => u.IdUsuario == idUsuario).FirstOrDefault();

            return View(oUsuario);
        }

        [HttpPost]
        public IActionResult Eliminar(Usuario oUsuario)
        {
            _DBContext.Usuarios.Remove(oUsuario);
            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}

