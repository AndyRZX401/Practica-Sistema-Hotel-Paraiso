using System;
using System.Collections.Generic;
using System.Linq;

public class Hotel
{
    public List<Cliente> Clientes { get; set; } = new List<Cliente>();
    public List<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();

    public void RegistrarCliente()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Cédula: ");
        string cedula = Console.ReadLine();

        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine();

        Clientes.Add(new Cliente { Nombre = nombre, Cedula = cedula, Telefono = telefono });

        Console.WriteLine("Cliente registrado.");
    }

    public void ListarClientes()
    {
        Console.WriteLine("===================================================================");
        Console.WriteLine("                LISTA DE CLIENTES");
        Console.WriteLine("===================================================================");

        if (Clientes == null || Clientes.Count == 0)
        {
            Console.WriteLine("No hay clientes registrados.");
            return;
        }

        
        Console.WriteLine($"{"NOMBRE",-20} {"CEDULA",-15} {"TELEFONO",-15} {"HABITACION",-15}");
        Console.WriteLine("-------------------------------------------------------------------");

        foreach (var c in Clientes)
        {
            var reserva = Reservas.FirstOrDefault(r => r.Cliente.Cedula == c.Cedula);

            string habitacionInfo = reserva != null
                ? $"Hab {reserva.Habitacion.Numero}"
                : "Por asignar";

            
            Console.WriteLine($"{c.Nombre,-20} {c.Cedula,-15} {c.Telefono,-15} {habitacionInfo,-15}");
        }
    }
    public void ListarReservas()
    {
        Console.WriteLine("==========================================================================");
        Console.WriteLine("                    LISTA DE RESERVAS");
        Console.WriteLine("==========================================================================");

        if (Reservas == null || Reservas.Count == 0)
        {
            Console.WriteLine("No hay reservas registradas.");
            return;
        }

       
        Console.WriteLine($"{"CLIENTE",-20} {"CEDULA",-15} {"HAB",-5} {"ENTRADA",-12} {"SALIDA",-13}");
        Console.WriteLine("--------------------------------------------------------------------------");

        foreach (var r in Reservas)
        {
            string entrada = r.FechaEntrada.ToString("dd/MM/yyyy");
            string salida = r.FechaSalida.ToString("dd/MM/yyyy");
            Console.WriteLine(


            $"{r.Cliente.Nombre,-20} " +
            $"{r.Cliente.Cedula,-15} " +
            $"{r.Habitacion.Numero,-5} " +
            $"{entrada,-12} " +
            $"{salida,-12}"
            );
        }

        Console.WriteLine("\nTotal reservas: " + Reservas.Count);
    }

    public void RegistrarHabitacion()
    {
        Console.Write("Número: ");
        int numero = int.Parse(Console.ReadLine());

        Console.Write("Tipo (1=Estandar, 2=Suite, 3=Familiar): ");
        int tipo = int.Parse(Console.ReadLine());

        Console.Write("Precio: ");
        double precio = double.Parse(Console.ReadLine());

        Habitacion h;

        if (tipo == 1)
            h = new HabitacionEstandar();
        else if (tipo == 2)
            h = new HabitacionSuite();
        else
            h = new HabitacionFamiliar();

        h.Numero = numero;
        h.PrecioPorNoche = precio;
        h.Ocupada = false;

        Habitaciones.Add(h);

        Console.WriteLine("Habitación registrada.");
    }
    public void MostrarDisponibilidad()
    {
        Console.WriteLine("=================================================");
        Console.WriteLine("              DISPONIBILIDAD");
        Console.WriteLine("=================================================");

        if (Habitaciones == null || Habitaciones.Count == 0)
        {
            Console.WriteLine("No hay habitaciones registradas.");
            return;
        }

       
        Console.WriteLine($"{"NUMERO",-10} {"TIPO",-15} {"ESTADO",-15}");
        Console.WriteLine("-------------------------------------------------");

        int disponibles = 0;
        int ocupadas = 0;

        foreach (var h in Habitaciones)
        {
            string estado = h.Ocupada ? "Ocupada" : "Disponible";

            Console.WriteLine($"{h.Numero,-10} {h.Tipo(),-15} {estado,-15}");

            if (h.Ocupada)
                ocupadas++;
            else
                disponibles++;
        }

        Console.WriteLine("\n-------------------------------------------------");
        Console.WriteLine($"Disponibles: {disponibles}");
        Console.WriteLine($"Ocupadas: {ocupadas}");
    }
    public void GuardarDatos()
    {
        PersistenciaJson.Guardar("datos.json", this);
    }

    public void CrearReserva()
    {
        Console.Write("Cédula cliente: ");
        string cedula = Console.ReadLine();

        var cliente = Clientes.FirstOrDefault(c => c.Cedula == cedula);

        if (cliente == null)
        {
            Console.WriteLine("Cliente no encontrado.");
            return;
        }

        Console.Write("Número habitación: ");
        int num = int.Parse(Console.ReadLine());

        var habitacion = Habitaciones.FirstOrDefault(h => h.Numero == num && !h.Ocupada);

        if (habitacion == null)
        {
            Console.WriteLine("Habitación no disponible.");
            return;
        }
        Console.Write("Fecha (dd/mm/yyyy): ");
        Console.Write("Fecha entrada: ");
        DateTime entrada = DateTime.Parse(Console.ReadLine());

        Console.Write("Fecha (dd/mm/yyyy): ");
        Console.Write("Fecha salida: ");
        DateTime salida = DateTime.Parse(Console.ReadLine());

        Reserva r = new Reserva
        {
            Cliente = cliente,
            Habitacion = habitacion,
            FechaEntrada = entrada,
            FechaSalida = salida
        };

        habitacion.Ocupada = true;
        Reservas.Add(r);

        Console.WriteLine($"Reserva creada. Total: {r.CalcularTotal()}");
    }
}