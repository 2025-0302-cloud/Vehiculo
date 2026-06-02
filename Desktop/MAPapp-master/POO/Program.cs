using System;

namespace POO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Automovil carro = new Automovil("Toyota");

            carro.encender();

            carro.encenderLuces();

            carro.acelerar(60);

            carro.mover(2);

            carro.frenar(20);

            Console.WriteLine("total recorrido: " + carro.getKilometros() + " km");

            carro.apagarLuces();

            carro.apagar();

            Console.ReadKey();
        }
    }
}