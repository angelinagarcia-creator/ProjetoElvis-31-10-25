using System.ComponentModel.DataAnnotations;

namespace ProjetoDoElvis.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Required]
        [Display(Name = "Tipo de Usuário")]
        public string TipoUsuario { get; set; }
    }
}
