using System;

class Program
{
    static void Main()
    {
        string[] lista = new string[5];

        Console.WriteLine("Ingresa 5 productos para tu lista de supermercado:");

        for (int i = 0; i < lista.Length; i++)
        {
            Console.Write("Producto " + (i + 1) + ": ");
            lista[i] = Console.ReadLine();
        }

        Console.WriteLine("\nTu lista de productos es:");
        for (int i = 0; i < lista.Length; i++)
        {
            Console.WriteLine("- " + lista[i]);
        }
    }
}
