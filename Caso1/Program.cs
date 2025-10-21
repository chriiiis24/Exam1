using System;
using System.Collections.Generic;

class Producto
{
    public string Codigo = "";
    public string Nombre = "";
    public decimal Precio; // >= 0
    public int Cantidad; // >= 0
}

class Program
{
    static List<Producto> productos = new List<Producto>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== ElectroPlus ===");
            Console.WriteLine("1) Agregar");
            Console.WriteLine("2) Listar");
            Console.WriteLine("3) Buscar por código");
            Console.WriteLine("4) Mostrar con cantidad = 0");
            Console.WriteLine("5) Salir");
            Console.Write("> ");
            string op = (Console.ReadLine() ?? "").Trim();
            if (op == "1") Agregar();
            else if (op == "2") Listar();
            else if (op == "3") Buscar();
            else if (op == "4") MostrarSinStock();
            else if (op == "5") return;
            else Console.WriteLine("Opción no válida.");
        }
    }

    static void Agregar()
    {
        Producto p = new Producto();
        Console.Write("Código: "); p.Codigo = (Console.ReadLine() ?? "").Trim();
        Console.Write("Nombre: "); p.Nombre = (Console.ReadLine() ?? "").Trim();
        if (p.Codigo == "" || p.Nombre == "") { Console.WriteLine("Código y Nombre obligatorios."); return; }

        Console.Write("Precio (decimal): ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal precio) || precio < 0)
        { Console.WriteLine("Precio inválido."); return; }
        p.Precio = precio;

        Console.Write("Cantidad (entero): ");
        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad < 0)
        { Console.WriteLine("Cantidad inválida."); return; }
        p.Cantidad = cantidad;

        // evitar códigos duplicados
        foreach (var x in productos)
            if (string.Equals(x.Codigo, p.Codigo, StringComparison.OrdinalIgnoreCase))
            { Console.WriteLine("Código ya existente."); return; }

        productos.Add(p);
        Console.WriteLine("Producto agregado.");
    }

    static void Listar()
    {
        if (productos.Count == 0) { Console.WriteLine("(Sin productos)"); return; }
        foreach (var p in productos)
            Console.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio:0.00}|{p.Cantidad}");
    }

    static void Buscar()
    {
        Console.Write("Código a buscar: ");
        string cod = (Console.ReadLine() ?? "").Trim();
        foreach (var p in productos)
        {
            if (string.Equals(p.Codigo, cod, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio:0.00}|{p.Cantidad}");
                return;
            }
        }
        Console.WriteLine("No existe.");
    }

    static void MostrarSinStock()
    {
        bool alguno = false;
        foreach (var p in productos)
        {
            if (p.Cantidad == 0)
            {
                Console.WriteLine($"{p.Codigo}|{p.Nombre}|{p.Precio:0.00}|{p.Cantidad}");
                alguno = true;
            }
        }
        if (!alguno) Console.WriteLine("No hay productos con cantidad = 0.");
    }
}