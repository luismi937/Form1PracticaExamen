using System;
using System.Collections.Generic;
using System.Text;

namespace Form1PracticaExamen.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Precio { get; set; }
        public int? Stock { get; set; }
    }
}
