using System;

namespace ConvertidorMonedas
{
    // Clase que representa una moneda
    public class Moneda
    {
        // Propiedades privadas (encapsulamiento)
        private string nombre;
        private string simbolo;
        private double tasaCambio; // Tasa de cambio respecto al dólar

        // Constructor
        public Moneda(string nombre, string simbolo, double tasaCambio)
        {
            this.nombre = nombre;
            this.simbolo = simbolo;
            this.tasaCambio = tasaCambio;
        }

        // Métodos getter (propiedades públicas)
        public string GetNombre()
        {
            return nombre;
        }

        public string GetSimbolo()
        {
            return simbolo;
        }

        public double GetTasaCambio()
        {
            return tasaCambio;
        }

        // Método para actualizar la tasa de cambio
        public void SetTasaCambio(double nuevaTasa)
        {
            if (nuevaTasa > 0)
            {
                tasaCambio = nuevaTasa;
            }
            else
            {
                Console.WriteLine("Error: La tasa de cambio debe ser positiva");
            }
        }

        // Método para mostrar información de la moneda
        public void MostrarInfo()
        {
            Console.WriteLine("Moneda: " + nombre);
            Console.WriteLine("Simbolo: " + simbolo);
            Console.WriteLine("Tasa de cambio: " + tasaCambio.ToString("F2"));
        }
    }

    // Clase que realiza las conversiones entre monedas
    public class ConvertidorMoneda
    {
        private Moneda monedaOrigen;
        private Moneda monedaDestino;

        // Constructor
        public ConvertidorMoneda(Moneda origen, Moneda destino)
        {
            monedaOrigen = origen;
            monedaDestino = destino;
        }

        // Método para convertir de moneda origen a destino
        public double Convertir(double cantidad)
        {
            // Primero convertimos a dólares (moneda base)
            double enDolares = cantidad / monedaOrigen.GetTasaCambio();
            
            // Luego convertimos de dólares a la moneda destino
            double resultado = enDolares * monedaDestino.GetTasaCambio();
            
            return resultado;
        }

        // Método para mostrar el resultado de la conversión
        public void MostrarConversion(double cantidad)
        {
            double resultado = Convertir(cantidad);
            
            Console.WriteLine("");
            Console.WriteLine("Resultado de conversion:");
            Console.WriteLine(cantidad.ToString("F2") + " " + monedaOrigen.GetSimbolo() + " = " + resultado.ToString("F2") + " " + monedaDestino.GetSimbolo());
            Console.WriteLine("Tasa de cambio: 1 " + monedaOrigen.GetNombre() + " = " + (monedaDestino.GetTasaCambio() / monedaOrigen.GetTasaCambio()).ToString("F4") + " " + monedaDestino.GetNombre());
        }

        // Método para intercambiar las monedas
        public void IntercambiarMonedas()
        {
            Moneda temp = monedaOrigen;
            monedaOrigen = monedaDestino;
            monedaDestino = temp;
            Console.WriteLine("Monedas intercambiadas");
        }
    }

    // Clase principal del programa
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CONVERTIDOR DE PESOS A DOLARES");
            Console.WriteLine("");

            // Creando objetos de tipo Moneda
            // Nota: La tasa de cambio es aproximada (20 pesos = 1 dólar)
            Moneda pesoMexicano = new Moneda("Peso Mexicano", "MXN", 20.0);
            Moneda dolarEstadounidense = new Moneda("Dólar Estadounidense", "USD", 1.0);

            // Creando el objeto convertidor
            ConvertidorMoneda convertidor = new ConvertidorMoneda(pesoMexicano, dolarEstadounidense);

            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("");
                Console.WriteLine("MENU:");
                Console.WriteLine("1. Convertir Pesos a Dolares");
                Console.WriteLine("2. Convertir Dolares a Pesos");
                Console.WriteLine("3. Actualizar tasa de cambio");
                Console.WriteLine("4. Ver informacion de monedas");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opcion: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese la cantidad en Pesos Mexicanos: ");
                        try
                        {
                            double cantidadPesos = Convert.ToDouble(Console.ReadLine());
                            if (cantidadPesos < 0)
                            {
                                Console.WriteLine("Error: La cantidad no puede ser negativa");
                            }
                            else
                            {
                                convertidor.MostrarConversion(cantidadPesos);
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Ingrese un numero valido");
                        }
                        break;

                    case "2":
                        convertidor.IntercambiarMonedas();
                        Console.Write("Ingrese la cantidad en Dolares: ");
                        try
                        {
                            double cantidadDolares = Convert.ToDouble(Console.ReadLine());
                            if (cantidadDolares < 0)
                            {
                                Console.WriteLine("Error: La cantidad no puede ser negativa");
                            }
                            else
                            {
                                convertidor.MostrarConversion(cantidadDolares);
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Ingrese un numero valido");
                        }
                        convertidor.IntercambiarMonedas();
                        break;

                    case "3":
                        Console.Write("Ingrese la nueva tasa de cambio (Pesos por 1 Dolar): ");
                        try
                        {
                            double nuevaTasa = Convert.ToDouble(Console.ReadLine());
                            pesoMexicano.SetTasaCambio(nuevaTasa);
                            Console.WriteLine("Tasa actualizada correctamente a: " + nuevaTasa.ToString("F2"));
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Ingrese un numero valido");
                        }
                        break;

                    case "4":
                        Console.WriteLine("");
                        pesoMexicano.MostrarInfo();
                        Console.WriteLine("");
                        dolarEstadounidense.MostrarInfo();
                        break;

                    case "5":
                        continuar = false;
                        Console.WriteLine("Gracias por usar el convertidor");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }

                if (continuar && opcion != "5")
                {
                    Console.WriteLine("");
                }
            }
        }
    }
}
