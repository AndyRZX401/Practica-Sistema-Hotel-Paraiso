class Program
{
    static void Main()
    {
        Hotel hotel = PersistenciaJson.Cargar("datos.json");

        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("=======================================");
            Console.WriteLine("   SISTEMA DE RESERVAS - PARAISO");
            Console.WriteLine("=======================================");
            Console.WriteLine("1. Registrar Cliente");
            Console.WriteLine("2. Listar Clientes");
            Console.WriteLine("3. Registrar Habitacion");
            Console.WriteLine("4. Crear Reserva");
            Console.WriteLine("5. Listar Reservas");
            Console.WriteLine("6. Mostrar Disponibilidad");
            Console.WriteLine("7. Guardar y Salir");
            Console.WriteLine("---------------------------------------");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    hotel.RegistrarCliente();
                    hotel.GuardarDatos();
                    break;

                case 2:
                    hotel.ListarClientes();
                    break;

                case 3:
                    hotel.RegistrarHabitacion();
                    hotel.GuardarDatos();
                    break;

                case 4:
                    hotel.CrearReserva();
                    hotel.GuardarDatos();
                    break;

                case 5:
                    hotel.ListarReservas();
                    break;

                case 6:
                    hotel.MostrarDisponibilidad();
                    break;

                case 7:
                    hotel.GuardarDatos();
                    Console.WriteLine("Datos guardados correctamente. Saliendo...");
                    return;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 7);
    }
}