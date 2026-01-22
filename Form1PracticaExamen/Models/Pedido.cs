using System;
using System.Collections.Generic;
using System.Text;

namespace Form1PracticaExamen.Models
{
    public class Pedido
    {
        public string CodigoPedido { get; set; }
        public string CodigoCliente { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string FormaEnvio { get; set; }
        public int? Importe { get; set; }
    }
}
