using System;
using System.Collections.Generic;

class Persona
{
    public int Id;
    public string Nombre = "";
    public string Telefono = "";

    public Persona(int id, string nombre, string telefono)
    { Id = id; Nombre = nombre; Telefono = telefono; }
}

class Cita
{
    public int PersonaId;
    public DateTime Fecha;
    public string Descripcion = "";
}

class Program
{
    static List<Persona> personas = new List<Persona>();
    static List<Cita> citas = new List<Cita>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== AgendaPro (LITE) ===");
            Console.WriteLine("1) Registrar persona");
            Console.WriteLine("2) Listar personas");
            Console.WriteLine("3) Crear cita");
            Console.WriteLine("4) Listar citas por PersonaId");
            Console.WriteLine("5) Mostrar todas las citas");
            Console.WriteLine("6) Salir");
            Console.Write("> ");

            string op = Console.ReadLine() ?? "";
            if (op == "1") RegistrarPersona();
            else if (op == "2") ListarPersonas();
            else if (op == "3") CrearCita();
            else if (op == "4") ListarCitasPorPersona();
            else if (op == "5") ListarTodasLasCitas();
            else if (op == "6") return;
            else Console.WriteLine("Opción no válida.");
        }
    }

    static void RegistrarPersona()
    {
        Console.Write("Id (entero): ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        { Console.WriteLine("Id inválido."); return; }

        // Id único
        foreach (var p in personas)
            if (p.Id == id) { Console.WriteLine("Id duplicado."); return; }

        Console.Write("Nombre: ");
        string nombre = (Console.ReadLine() ?? "").Trim();
        Console.Write("Teléfono: ");
        string tel = (Console.ReadLine() ?? "").Trim();
        if (nombre == "" || tel == "")
        { Console.WriteLine("Nombre y Teléfono obligatorios."); return; }

        personas.Add(new Persona(id, nombre, tel));
        Console.WriteLine("Persona registrada.");
    }

    static void ListarPersonas()
    {
        if (personas.Count == 0) { Console.WriteLine("(Sin personas)"); return; }
        foreach (var p in personas)
            Console.WriteLine($"{p.Id}|{p.Nombre}|{p.Telefono}");
    }

    static void CrearCita()
    {
        Console.Write("PersonaId (entero): ");
        if (!int.TryParse(Console.ReadLine(), out int pid))
        { Console.WriteLine("PersonaId inválido."); return; }

        // Validar existencia
        Persona per = null;
        foreach (var p in personas) if (p.Id == pid) { per = p; break; }
        if (per == null) { Console.WriteLine("No existe esa persona."); return; }

        Console.Write("Fecha (ej: 2025-10-21 14:30): ");
        if (!DateTime.TryParse(Console.ReadLine(), out DateTime fecha))
        { Console.WriteLine("Fecha inválida."); return; }

        Console.Write("Descripción: ");
        string desc = (Console.ReadLine() ?? "").Trim();
        if (desc == "") { Console.WriteLine("Descripción obligatoria."); return; }

        citas.Add(new Cita { PersonaId = pid, Fecha = fecha, Descripcion = desc });
        Console.WriteLine("Cita creada.");
    }

    static void ListarCitasPorPersona()
    {
        Console.Write("PersonaId (entero): ");
        if (!int.TryParse(Console.ReadLine(), out int pid))
        { Console.WriteLine("PersonaId inválido."); return; }

        bool alguno = false;
        foreach (var c in citas)
        {
            if (c.PersonaId == pid)
            {
                Console.WriteLine($"{c.PersonaId}|{c.Fecha:yyyy-MM-dd HH:mm}|{c.Descripcion}");
                alguno = true;
            }
        }
        if (!alguno) Console.WriteLine("(Sin citas para ese PersonaId)");
    }

    static void ListarTodasLasCitas()
    {
        if (citas.Count == 0) { Console.WriteLine("(No hay citas)"); return; }
        foreach (var c in citas)
            Console.WriteLine($"{c.PersonaId}|{c.Fecha:yyyy-MM-dd HH:mm}|{c.Descripcion}");
    }
} 

