using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quaso
{
    internal class Pan
    {
        public string Nombre { get; set; }

        public int Cantidad { get; set; }

        public Pan(string nombre, int cantidad)
        {
            this.Nombre = Nombre;
            this.Cantidad = cantidad;
        }
        public void Comerse(int Cuantocomio)
        {
            this.Cantidad -= Cuantocomio;
        }
    }
}
