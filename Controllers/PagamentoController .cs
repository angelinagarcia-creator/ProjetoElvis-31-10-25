using Microsoft.AspNetCore.Mvc;
using ProjetoDoElvis.Data;
using ProjetoDoElvis.Models;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace ProjetoDoElvis.Controllers
{
    public class PagamentoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PagamentoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lista boletos
        public IActionResult Index()
        {
            var boletos = _context.Boletos.ToList();
            return View(boletos);
        }

        // Formulário de cadastro
        public IActionResult Criar()
        {
            return View();
        }

        // Salvar boleto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Criar(Boleto boleto)
        {
            if (ModelState.IsValid)
            {
                _context.Boletos.Add(boleto);      // adiciona no contexto
                _context.SaveChanges();            // salva no banco
                return RedirectToAction(nameof(Index));
            }
            return View(boleto);
        }

        // Detalhes do boleto
        public IActionResult Detalhes(int id)
        {
            var boleto = _context.Boletos.Find(id);
            if (boleto == null) return NotFound();

            return View(boleto);
        }

        // Gera QR Code
        public IActionResult GerarQRCode(string codigoPagamento)
        {
            if (string.IsNullOrEmpty(codigoPagamento))
                return BadRequest("Código de pagamento inválido.");

            using (var qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(codigoPagamento, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap bitmap = qrCode.GetGraphic(20))
                    {
                        using (var stream = new MemoryStream())
                        {
                            bitmap.Save(stream, ImageFormat.Png);
                            return File(stream.ToArray(), "image/png");
                        }
                    }
                }
            }
        }
    }
}
