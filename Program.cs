using System;
using System.IO;

class Program
{
    // Contadores generales
    static int contadorValidas = 0;
    static int contadorInvalidas = 0;

    // Contadores por franquicia
    static int totalVisa = 0;
    static int totalMasterCard = 0;
    static int totalAmex = 0;
    static int totalDiscover = 0;

    static void Main()
    {
        int opcionSeleccionada;

        do
        {
            ImprimirMenu();

            Console.Write("\nSeleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcionSeleccionada))
            {
                opcionSeleccionada = -1;
            }

            Console.WriteLine();

            switch (opcionSeleccionada)
            {
                case 1:
                    ProcesarTarjeta();
                    break;

                case 2:
                    LeerArchivo();
                    break;

                case 3:

                    string tarjetaGenerada = CrearTarjetaValida();

                    Console.WriteLine("==================================");
                    Console.WriteLine("TARJETA GENERADA");
                    Console.WriteLine("==================================");
                    Console.WriteLine($"Número : {tarjetaGenerada}");
                    Console.WriteLine($"Marca  : {ObtenerMarca(tarjetaGenerada)}");
                    Console.WriteLine("Resultado : TARJETA VÁLIDA");
                    break;

                case 4:
                    VerEstadisticas();
                    break;

                case 5:
                    Console.WriteLine("Gracias por utilizar el programa.");
                    break;

                default:
                    Console.WriteLine("La opción ingresada no existe.");
                    break;
            }

        } while (opcionSeleccionada != 5);
    }

    static void ImprimirMenu()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("   SISTEMA DE VALIDACIÓN DE TARJETAS");
        Console.WriteLine("==================================");
        Console.WriteLine("1. Revisar una tarjeta");
        Console.WriteLine("2. Leer tarjetas desde un archivo");
        Console.WriteLine("3. Crear una tarjeta válida");
        Console.WriteLine("4. Consultar estadísticas");
        Console.WriteLine("5. Salir");
    }

    static void ProcesarTarjeta()
    {
        Console.Write("Digite el número de la tarjeta: ");

        string numeroIngresado = Console.ReadLine().Trim();

        bool resultado = EsTarjetaValida(numeroIngresado);

        string franquicia = ObtenerMarca(numeroIngresado);

        Console.WriteLine();
        Console.WriteLine("------------ RESULTADO ------------");
        Console.WriteLine($"Tarjeta : {numeroIngresado}");
        Console.WriteLine($"Marca   : {franquicia}");

        if (resultado)
        {
            Console.WriteLine("Estado  : TARJETA VÁLIDA");
            contadorValidas++;
        }
        else
        {
            Console.WriteLine("Estado  : TARJETA INVÁLIDA");
            contadorInvalidas++;
        }

        RegistrarMarca(franquicia);
    }

    static void VerEstadisticas()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("ESTADÍSTICAS GENERALES");
        Console.WriteLine("==================================");

        Console.WriteLine($"Tarjetas válidas   : {contadorValidas}");
        Console.WriteLine($"Tarjetas inválidas : {contadorInvalidas}");

        Console.WriteLine();

        Console.WriteLine("Distribución por marca");

        Console.WriteLine($"Visa               : {totalVisa}");
        Console.WriteLine($"MasterCard         : {totalMasterCard}");
        Console.WriteLine($"American Express   : {totalAmex}");
        Console.WriteLine($"Discover           : {totalDiscover}");
    }

    static void LeerArchivo()
    {
        try
        {
            Console.Write("Ingrese la ubicación del archivo: ");

            string rutaArchivo = Console.ReadLine();

            string[] listaTarjetas = File.ReadAllLines(rutaArchivo);

            int validasArchivo = 0;
            int invalidasArchivo = 0;

            foreach (string linea in listaTarjetas)
            {
                string numero = linea.Trim();

                bool valida = EsTarjetaValida(numero);

                string marca = ObtenerMarca(numero);

                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Número : {numero}");
                Console.WriteLine($"Marca  : {marca}");

                if (valida)
                {
                    Console.WriteLine("Resultado : TARJETA VÁLIDA");

                    contadorValidas++;
                    validasArchivo++;
                }
                else
                {
                    Console.WriteLine("Resultado : TARJETA INVÁLIDA");

                    contadorInvalidas++;
                    invalidasArchivo++;
                }

                RegistrarMarca(marca);
            }

            Console.WriteLine("----------------------------------");
            Console.WriteLine("RESUMEN DEL ARCHIVO");
            Console.WriteLine($"Procesadas : {listaTarjetas.Length}");
            Console.WriteLine($"Válidas    : {validasArchivo}");
            Console.WriteLine($"Inválidas  : {invalidasArchivo}");
        }
        catch (Exception error)
        {
            Console.WriteLine("No fue posible leer el archivo.");
            Console.WriteLine(error.Message);
        }
    }

    static string CrearTarjetaValida()
    {
        Random generador = new Random();

        string baseTarjeta = "4";

        for (int i = 0; i < 14; i++)
        {
            baseTarjeta += generador.Next(10);
        }

        // Se prueba el último dígito hasta obtener un número válido.
        for (int digitoFinal = 0; digitoFinal <= 9; digitoFinal++)
        {
            string numeroCompleto = baseTarjeta + digitoFinal;

            if (EsTarjetaValida(numeroCompleto))
            {
                return numeroCompleto;
            }
        }

        return string.Empty;
    }

    static bool EsTarjetaValida(string numeroTarjeta)
    {
        if (string.IsNullOrWhiteSpace(numeroTarjeta))
        {
            return false;
        }

        int total = 0;
        bool duplicar = false;

        // Implementación del algoritmo de Luhn.
        for (int posicion = numeroTarjeta.Length - 1; posicion >= 0; posicion--)
        {
            if (!char.IsDigit(numeroTarjeta[posicion]))
            {
                return false;
            }

            int valor = numeroTarjeta[posicion] - '0';

            if (duplicar)
            {
                valor *= 2;

                if (valor > 9)
                {
                    valor -= 9;
                }
            }

            total += valor;
            duplicar = !duplicar;
        }

        return total % 10 == 0;
    }

    static string ObtenerMarca(string numeroTarjeta)
    {
        if (string.IsNullOrWhiteSpace(numeroTarjeta))
        {
            return "Desconocida";
        }

        if (!long.TryParse(numeroTarjeta, out _))
        {
            return "Desconocida";
        }

        // Si no pasa Luhn, no pertenece a ninguna marca reconocida.
        if (!EsTarjetaValida(numeroTarjeta))
        {
            return "Desconocida";
        }

        if (numeroTarjeta.StartsWith("4") &&
            (numeroTarjeta.Length == 13 || numeroTarjeta.Length == 16))
        {
            return "Visa";
        }

        if (numeroTarjeta.Length == 16)
        {
            if (int.TryParse(numeroTarjeta.Substring(0, 2), out int prefijoDos))
            {
                if (prefijoDos >= 51 && prefijoDos <= 55)
                {
                    return "Mastercard";
                }
            }
        }

        if (numeroTarjeta.Length == 15 &&
            (numeroTarjeta.StartsWith("34") ||
             numeroTarjeta.StartsWith("37")))
        {
            return "American Express";
        }

        if (numeroTarjeta.Length >= 16 &&
            numeroTarjeta.Length <= 19)
        {
            if (numeroTarjeta.StartsWith("6011") ||
                numeroTarjeta.StartsWith("65"))
            {
                return "Discover";
            }

            if (numeroTarjeta.Length >= 3)
            {
                if (int.TryParse(numeroTarjeta.Substring(0, 3), out int prefijoTres))
                {
                    if (prefijoTres >= 644 && prefijoTres <= 649)
                    {
                        return "Discover";
                    }
                }
            }

            if (numeroTarjeta.Length >= 6)
            {
                if (int.TryParse(numeroTarjeta.Substring(0, 6), out int prefijoSeis))
                {
                    if (prefijoSeis >= 622126 && prefijoSeis <= 622925)
                    {
                        return "Discover";
                    }
                }
            }
        }

        return "No identificada";
    }

    static void RegistrarMarca(string marca)
    {
        switch (marca)
        {
            case "Visa":
                totalVisa++;
                break;

            case "Mastercard":
                totalMasterCard++;
                break;

            case "American Express":
                totalAmex++;
                break;

            case "Discover":
                totalDiscover++;
                break;
        }
    }
}