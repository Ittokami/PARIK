using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PARIK.Models
{
    public class Invite
    {
        public string Token { get; set; } = Guid.NewGuid().ToString("N"); // token curto
        public string EmpresaId { get; set; }
        public string Email { get; set; } // opcional: email convidado
        public bool Used { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; } // opcional
        public string CreatedByUserId { get; set; } // quem gerou
    }
}
