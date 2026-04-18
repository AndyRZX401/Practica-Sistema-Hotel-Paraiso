public class Reserva
{
    public Cliente Cliente { get; set; }
    public Habitacion Habitacion { get; set; }
    public DateTime FechaEntrada { get; set; }
    public DateTime FechaSalida { get; set; }

    public int CalcularNoches()
    {
        return (FechaSalida - FechaEntrada).Days;
    }

    public double CalcularTotal()
    {
        return CalcularNoches() * Habitacion.PrecioPorNoche;
    }
}
