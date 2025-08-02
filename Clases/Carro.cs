using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auto;

namespace Carrito
{
    using System;

    public class Carro : Vehiculo
    {
        public int NumeroPuertas { get; set; }
        public string TipoCombustible { get; set; }

        public Carro(string marca, string modelo, int año, int puertas, string combustible)
            : base(marca, modelo, año)
        {
            NumeroPuertas = puertas;
            TipoCombustible = combustible;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Puertas: {NumeroPuertas}, Combustible: {TipoCombustible}\n");
        }
    }
}
