using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transacciones.MODELS
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Marca { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public int UnidadesStock { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int? IdProveedor { get; set; }
        public string CantidadPorPieza { get; set; } = string.Empty;
        public bool Descontinuado { get; set; }
    }
}
