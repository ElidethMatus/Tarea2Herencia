using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auto;

namespace Bici
{
    public class Bicicleta : Vehiculo
    {
        public bool EsElectrica { get; set; }

        public Bicicleta(string marca, string modelo, int año, bool electrica)
            : base(marca, modelo, año)
        {
            EsElectrica = electrica;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            string tipo = EsElectrica ? "Eléctrica" : "Convencional";
            Console.WriteLine($"Tipo: {tipo}\n");
        }
    }
}
