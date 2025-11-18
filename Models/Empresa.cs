using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARIK.Models
{
    public class Empresa
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nome { get; set; }
        public string CodigoAcesso { get; set; }
        public string SenhaAcesso { get; set; }
        public string CriadaPorUserId { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public bool Ativo { get; set; } = false;
        public DateTime? DataExpiracao { get; set; }
        public bool PrimeiroAcesso { get; set; } = true;
        public string LogoUrl { get; set; } = "";
        public Dictionary<string, Equipamento> Equipamentos { get; set; }
    }
}
