using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Program
{
    public static double n1, n2, n3, n4, n5 = 0, n6 = 0, n7 = 0, n8, n9;
    public static string t1 = "", t2 = "", t3 = "";

    public static void INFORMACION()
    {
        Console.WriteLine("INGRESE LA CANTIDAD DE PRODUCTOS QUE VA COMPRAR: ");
        n1 = double.Parse(Console.ReadLine()); // CANTIDAD DE PRODUCTOS
        for (int i = 1; i <= n1; i++)
        {
            Console.WriteLine("***PRODUCTO_" + i + "*** ");
            Console.WriteLine("INGRESE EL NOMBRE DEL PRODUCTO: ");
            t1 = Console.ReadLine();
            Console.WriteLine("INGRESE EL PRECIO DEL PRODUCTO: ");
            n2 = double.Parse(Console.ReadLine()); // PRECIO UNITARIO
            Console.WriteLine("INGRESE LA CANTIDAD DE PRODUCTOS QUE DESEA COMPRAR: ");
            n3 = double.Parse(Console.ReadLine()); // CANTIDAD COMPRADA
            n4 = n2 * n3; // TOTAL DE PRODUCTOS
            n5 += n4;    
            if (n2 > n6)
            {
                n6 = n2;
                t2 = t1;
            }
            else
            {
                if (n3 > n7)
                {
                    n7 = n3;
                    t3 = t1;
                }
            }
        }
        if (n5 >= 500)
        {
            n8 = n5 * 0.90;
        }
        else
        {
            if (n5 >= 200)
            {
                n8 = n5 * 0.95;
            }
            else
            {
                n8 = n5;
            }
        }
        n9 = Math.Round(n8 / 3.50, 2);
        Console.WriteLine("REGISTRO COMPLETO ");
    }
    public static void RESUMEN()
    {
        Console.WriteLine("***RESUMEN***");
        Console.WriteLine("0) CANTIDAD DE PRODUCTOS: " + n1);
        Console.WriteLine("1) TOTAL ANTES DEL DESCUENTO: S/" + n5);
        Console.WriteLine("2) TOTAL DESPUÉS DEL DESCUENTO: S/" + n8);
        Console.WriteLine("3) MONTO FINAL EN DÓLARES: $" + n9);
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("4) PRODUCTO MÁS CARO: " + t2 + " CON S/ " + n6);
        Console.WriteLine("5) PRODUCTO MÁS VENDIDO: " + t3 + " (CANTIDAD: " + n7 + ")");
    }
    static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.WriteLine("***MENU DE OPCIONES*** ");
            Console.WriteLine("1. INGRESAR DATOS ");
            Console.WriteLine("2. MOSTRAR RESUMEN ");
            Console.WriteLine("3. SALIR");
            opcion = int.Parse(Console.ReadLine());
            switch (opcion)
            {
                case 1:
                    INFORMACION();
                    break;
                case 2:
                    RESUMEN();
                    break;
                case 3:
                    Console.WriteLine("SALIENDO DEL SISTEMA :)");
                    break;
                default:
                    Console.WriteLine("ERROR: INGRESASTE UNA OPCIÓN INVÁLIDA ");
                    break;
            }
        }
        while (opcion != 3);
    }
}