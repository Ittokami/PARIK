using DynamicData;
using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace PARIK.Models
{
    public class Atividade
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Prioridade { get; set; }

        // 🔹 Controle de andamento
        public string Status { get; set; } = "Em andamento";
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataConclusao { get; set; }
        public string Responsavel { get; set; }
        public DateTime Prazo { get; set; }
        public string HorarioChamado { get; set; }
        public string TipoServico { get; set; }
        public string EquipamentoId { get; set; }
        // opcional:
        public string EquipamentoNome { get; set; }

        // 🔹 Controle de usuários e permissões
        public string UsuarioId { get; set; }
        public string EmpresaId { get; set; }
        public bool Editavel { get; set; } = true;  // false quando finalizada

        // 🔹 Campo opcional para conclusão
        public string ObservacaoFinal { get; set; }

    }
    
}
