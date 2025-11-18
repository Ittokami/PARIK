using DynamicData;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PARIK.Models
{
    public class Setores
    {     
        public Setores(string patrimonio, string nome, string setor) 
        {
            Id = patrimonio;
            Patrimonio = patrimonio;
            Nome = nome;
            Setor = setor;
        }
        public string Id { get; set; } 

        public string Patrimonio { get; set; }

        public string Nome { get; set; }

        public string Setor { get; set; }
    }
}
