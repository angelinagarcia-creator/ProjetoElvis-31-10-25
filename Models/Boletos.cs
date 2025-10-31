using System;
using System.ComponentModel.DataAnnotations;

namespace ProjetoDoElvis.Models
{
    public class Boleto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Código de pagamento é obrigatório")]
        public string CodigoPagamento { get; set; }

        [Required(ErrorMessage = "Valor é obrigatório")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "Vencimento é obrigatório")]
        public DateTime Vencimento { get; set; }
    }
}
