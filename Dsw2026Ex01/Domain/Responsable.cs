namespace Dsw2026Ex01.Domain;

public class Responsable : IValidate
{
    public string Nombre { get; init; }
    public string Documento { get; init; }
    public string Telefono { get; init; }

    public Responsable(string nombre, string documento, string telefono)
    {
        Nombre = nombre;
        Documento = documento;
        Telefono = telefono;
    }
    public List<string> Validar()
    {
        bool EsDocumentoValido(string documento) => documento.All(char.IsDigit) && documento.Length >= 7 && documento.Length <= 8;
        var errores = new List<string>();

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            errores.Add("Nombre no puede estar vacío");
        }

        if (string.IsNullOrWhiteSpace(Documento))
        {
            errores.Add("Documento no puede estar vacío");
        }
        else if (!EsDocumentoValido(Documento))
        {
            errores.Add($"Documento inválido: {Documento} (debe ser numérico y entre 7-8 dígitos)");
        }

        if (string.IsNullOrWhiteSpace(Telefono))
        {
            errores.Add("Teléfono no puede estar vacío");
        }
        else if (Telefono.Length < 10)
        {
            errores.Add("Teléfono debe tener al menos 10 dígitos");
        }
        if(errores.Count>0) errores.Insert(0, $"[Responsable {Nombre}]");
        return errores;
    }
    
    
}
