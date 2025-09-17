
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE FACTURACIÓN ===");

        // Ingreso de datos
        Console.Write("Ingrese el nombre del producto: ");
        string nombreProducto = Console.ReadLine();

        Console.Write("Ingrese el precio base del producto: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal precioBase))
        {
            Console.WriteLine("Error: El precio ingresado no es válido.");
            return;
        }

        Console.WriteLine("Tipo de cliente: 1=Frecuente, 2=Nuevo, 3=Corporativo");
        Console.Write("Ingrese el tipo de cliente: ");
        if (!int.TryParse(Console.ReadLine(), out int tipoCliente))
        {
            Console.WriteLine("Error: El tipo de cliente ingresado no es válido.");
            return;
        }

        // Variables
        decimal descuento = 0m;
        decimal porcentajeDescuento = 0m;

        // Reglas de negocio
        switch (tipoCliente)
        {
            case 1: // Frecuente
                porcentajeDescuento = 0.10m;
                break;
            case 2: // Nuevo
                porcentajeDescuento = 0.00m;
                break;
            case 3: // Corporativo
                porcentajeDescuento = 0.15m;
                break;
            default:
                Console.WriteLine("Error: Tipo de cliente no válido.");
                return;
        }

        // Cálculos
        descuento = precioBase * porcentajeDescuento;
        decimal subtotal = precioBase - descuento;
        decimal igv = subtotal * 0.18m;
        decimal precioFinal = subtotal + igv;

        // Mostrar resultados
        Console.WriteLine("\n=== RESUMEN DE COMPRA ===");
        Console.WriteLine($"Producto: {nombreProducto}");
        Console.WriteLine($"Precio base: S/ {precioBase:F2}");
        Console.WriteLine($"Descuento aplicado: {porcentajeDescuento * 100}%");
        Console.WriteLine($"Precio con descuento: S/ {subtotal:F2}");
        Console.WriteLine($"IGV (18%): S/ {igv:F2}");
        Console.WriteLine($"Precio final a pagar: S/ {precioFinal:F2}");
    }
}