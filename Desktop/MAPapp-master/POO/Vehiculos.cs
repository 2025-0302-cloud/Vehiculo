using System;

namespace POO
{
    public class Vehiculos
    {
        public string marca;
        public string modelo;
        public string color;
        public string placa;

        private bool estado = false;
        private bool lucesEncendidas = false;

        public Vehiculos() { }

        public void encender()
        {
            estado = true;
            Console.WriteLine("Auto encendido.");
        }

        public void apagar()
        {
            estado = false;
            Console.WriteLine("Auto apagado.");
        }

        public string getEstado()
        {
            if (estado)
            {
                return "Encendido";
            }

            return "Apagado";
        }

        public void encenderLuces()
        {
            lucesEncendidas = true;
            Console.WriteLine("Luces encendidas.");
        }

        public void apagarLuces()
        {
            lucesEncendidas = false;
            Console.WriteLine("Luces apagadas.");
        }
    }

    public class Automovil : Vehiculos
    {
        public int puertas;
        public string tipoCombustible;

        private int velocidad = 0;
        private int kilometros = 0;

        public Automovil(string marcaCarro)
        {
            marca = marcaCarro;
        }

        public void acelerar(int aumento)
        {
            if (getEstado() == "Encendido")
            {
                velocidad += aumento;

                Console.WriteLine("El autom acelero.");
                Console.WriteLine("Velocidad actual: " + velocidad + " km/h");
            }
            else
            {
                Console.WriteLine("El carro está apagado.");
            }
        }

        public void frenar(int disminucion)
        {
            velocidad -= disminucion;

            if (velocidad < 0)
            {
                velocidad = 0;
            }

            Console.WriteLine("El auto freno.");
            Console.WriteLine("Velocidad actual: " + velocidad + " km/h");
        }

        public void mover(int tiempo)
        {
            if (getEstado() == "Encendido")
            {
                kilometros += velocidad * tiempo;

                Console.WriteLine("El auto se movio.");
                Console.WriteLine("Kilómetros recorridos: " + kilometros);
            }
            else
            {
                Console.WriteLine("El auto está apagado.");
            }
        }

        public int getKilometros()
        {
            return kilometros;
        }
    }
}