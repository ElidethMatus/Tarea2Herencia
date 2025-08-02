using System;
using Auto;
using Bici;
using Carrito;
using Motocicleta;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--------- Vehículos Registrados ---------\n");

        // Carros
        Carro carro1 = new Carro("Toyota", "Corolla", 2020, 4, "Gasolina");
        Carro carro2 = new Carro("Tesla", "Model 3", 2023, 4, "Eléctrico");

        // Motos
        Moto moto1 = new Moto("Yamaha", "FZ25", 2021, 250, true);
        Moto moto2 = new Moto("Honda", "CBR500R", 2022, 500, false);

        // Bicicletas
        Bicicleta bici1 = new Bicicleta("Giant", "Escape 3", 2021, false);
        Bicicleta bici2 = new Bicicleta("Specialized", "Turbo Vado", 2022, true);

        // Mostrar información
        carro1.MostrarInformacion();
        carro2.MostrarInformacion();

        moto1.MostrarInformacion();
        moto2.MostrarInformacion();

        bici1.MostrarInformacion();
        bici2.MostrarInformacion();

    }
}