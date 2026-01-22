using System;
using System.Collections.Generic;
using System.Text;

namespace Form1PracticaExamen.Models
{
    public class Cliente
    {
        public string CodigoCliente { get; set; }
        public string Empresa { get; set; }
        public string Contacto { get; set; }
        public string Cargo { get; set; }
        public string Ciudad { get; set; }
        public int? Telefono { get; set; }
    }
}
