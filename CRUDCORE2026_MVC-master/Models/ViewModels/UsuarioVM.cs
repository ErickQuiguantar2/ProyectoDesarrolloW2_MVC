using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRUDCORE2026_MVC.Models.ViewModels
{
    public class UsuarioVM
    {
        public Usuario oUsuario {  get; set; }

        public List<SelectListItem> oListaCargo { get; set; }
    }
}
