using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dsw2026Ex01.Domain;

public class Sucursal : IValidate
{
    public string Codigo { get; init; }
    public string Direccion { get; init; }
    public string Ciudad { get; init; }
    public Responsable Responsable { get; init; }

    public Sucursal(string codigo, string direccion, string ciudad, Responsable responsable)
    {
        Codigo = codigo;
        Direccion = direccion;
        Ciudad = ciudad;
        Responsable = responsable;
    }
    public List<string> Validar()
    {
        var errores = new List<string>();

        if (string.IsNullOrWhiteSpace(Codigo))
        {
            errores.Add("Código no puede estar vacío");
        }
        else if (Codigo.Length < 5)
        {
            errores.Add("Código debe tener al menos 5 caracteres");
        }

        if (string.IsNullOrWhiteSpace(Direccion))
        {
            errores.Add("Dirección no puede estar vacía");
        }

        if (string.IsNullOrWhiteSpace(Ciudad))
        {
            errores.Add("Ciudad no puede estar vacía");
        }

        if (Responsable == null)
        {
            errores.Add("La sucursal debe tener un responsable asignado");
        }
        if (errores.Count > 0) errores.Insert(0, $"[Sucursal {Codigo}]");
        return errores;
    }
}
