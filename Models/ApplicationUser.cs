using Microsoft.AspNetCore.Identity;

namespace ProjetoDoElvis.Models
{
    // Essa classe representa o usuário no banco de dados do Identity
    public class ApplicationUser : IdentityUser
    {
        public string Nome { get; set; }
        public string TipoUsuario { get; set; } // Morador, Síndico ou Gestor
    }
}
