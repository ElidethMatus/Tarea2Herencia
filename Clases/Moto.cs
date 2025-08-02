using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auto;

namespace Motocicleta
{
    using System;

    public class Moto : Vehiculo
    {
        public int Cilindrada { get; set; }
        public bool TieneMaletero { get; set; }

        public Moto(string marca, string modelo, int año, int cilindrada, bool maletero)
            : base(marca, modelo, año)
        {
            Cilindrada = cilindrada;
            TieneMaletero = maletero;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            string maleteroTexto = TieneMaletero ? "Sí" : "No";
            Console.WriteLine($"Cilindrada: {Cilindrada}cc, Tiene Maletero: {maleteroTexto}\n");
        }
    }
}
