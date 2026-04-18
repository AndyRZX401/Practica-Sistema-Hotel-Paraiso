public class Habitacion
{
    public int Numero { get; set; }
    public double PrecioPorNoche { get; set; }
    public bool Ocupada { get; set; }

    public string TipoHabitacion { get; set; }

    public virtual string Tipo()
    {
        return TipoHabitacion;
    }
}