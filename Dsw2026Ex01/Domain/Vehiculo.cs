using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dsw2026Ex01.Domain;

public abstract class Vehiculo : IValidate
{
    public string Patente { get; init; }
    public string Marca { get; init; }
    public string Modelo { get; init; }
    public int Anio { get; init; }
    public double CapacidadCarga { get; init; }
    public Sucursal Sucursal { get; init; }
    public VehiculoTipo Tipo { get; init; }

    protected Vehiculo(VehiculoTipo tipo, string patente, string marca, string modelo, int anio, double capacidadCarga, Sucursal sucursal)
    {
        Patente = patente;
        Marca = marca;
        Modelo = modelo;
        Anio = anio;
        CapacidadCarga = capacidadCarga;
        Sucursal = sucursal;
        Tipo = tipo;
    }

    public abstract double CalcularConsumo(double kilometros);

    public bool EsDe(VehiculoTipo tipo)
    {
        return Tipo == tipo;
    }

    public override string ToString()
    {
        return $"{Marca} {Modelo}";
    }
    public List<string> Validar() 
    {
        var errores = new List<string>();

        if (string.IsNullOrWhiteSpace(Patente))
        {
            errores.Add("Patente no puede estar vacía");
        }
        else if (Patente.Length < 6)
        {
            errores.Add("Patente debe tener al menos 6 caracteres");
        }

        if (Anio < 1950 || Anio > DateTime.Now.Year + 1)
        {
            errores.Add($"Año inválido: {Anio} (debe estar entre 1950 y {DateTime.Now.Year + 1})");
        }

        if (CapacidadCarga <= 0)
        {
            errores.Add($"Capacidad de carga debe ser mayor a 0");
        }

        if (string.IsNullOrWhiteSpace(Marca))
        {
            errores.Add("Marca no puede estar vacía");
        }

        if (string.IsNullOrWhiteSpace(Modelo))
        {
            errores.Add("Modelo no puede estar vacío");
        }
        if (errores.Count > 0) errores.Insert(0, $"[Vehiculo {Patente}]");
        return errores;
    }
}
