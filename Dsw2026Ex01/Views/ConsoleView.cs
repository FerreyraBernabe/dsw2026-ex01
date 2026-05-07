namespace Dsw2026Ex01.Views;

public class ConsoleView : IListarVehiculos
{
    private Controlador _controlador;

    public ConsoleView()
    {
        //_controlador = new Controlador(this);
    }

    public void DibujarMenu()
    {
        string? opcion = null;
        do
        {
            DibujarEncabezado();
            Console.WriteLine("Elija una opción: \n");
            Console.WriteLine("1. Listar vehículos");
            Console.WriteLine("2. Salir");
            Console.WriteLine("\n");
            Console.WriteLine("Ingrese su opción: ");
            opcion = Console.ReadLine();
            if (opcion == "1")
            {
                Console.WriteLine("Listando vehículos...");
                _controlador.ListarVehiculos();
            }
        }
        while (opcion != "2");
    }

    public void ListarVehiculos(List<VehiculoViewModel> vehiculos)
    {
        LimpiarPantalla();
        string[] columnas = { "Patente", "Vehículo", "Tipo", "Cap. Carga", "Km/l", "Año", "L.Extra", "Kms a recorrer" };
        DibujarEncabezado(columnas);

        DibjuarDatos(columnas.Length, vehiculos);

        DibujarLinea();

        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para calcular el total de consumos...");
        Console.ReadLine();
        Dictionary<string, double> vehiculosDict = [];
        foreach (VehiculoViewModel vehiculo in vehiculos)
        {
            vehiculosDict.Add(vehiculo.Patente, vehiculo.KmARecorrer);
        }
        _controlador.CalcularConsumos(vehiculosDict);
    }

    public void MostrarConsumos (double electricos, double combustible)
    {
        DibujarLinea();
        Console.WriteLine($"Total consumo Vehículos Eléctricos: {electricos:N2} kWh");
        Console.WriteLine($"Total consumo Vehículos Combustible: {combustible:N2} Litros");
        DibujarLinea();
        Console.Write("\n");
        Console.Write("\n");
        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadLine();
    }

    private void DibjuarDatos(int columnas, List<VehiculoViewModel> vehiculos)
    {
        int ancho = Console.WindowWidth / columnas;
        foreach (var vehiculo in vehiculos)
        {
            Console.Write("|");
            CentrarTexto(vehiculo.Patente, out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.Vehiculo, out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.Tipo, out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.CapacidadCarga.ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.KmPorLitro.ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.Anio.ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.LitrosExtra.ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
            Console.Write("|");
            CentrarTexto(vehiculo.KmARecorrer.ToString(), out l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
    }

    #region Util
    private static void DibujarEncabezado()
    {
        LimpiarPantalla();
        DibujarLinea();
        CentrarTexto("Menú Principal - Empresa de Transporte", out int _);
        DibujarLinea();
    }

    private static void CentrarTexto(string? texto, out int usado, int? ancho = null, bool salto = true)
    {
        texto ??= string.Empty;
        ancho ??= Console.WindowWidth;
        int largo = texto.Length;
        if (largo > ancho)
        {
            largo = ancho.Value;
            texto = texto.Substring(0, ancho.Value);
        }
        int espacios = (ancho.Value - largo) / 2;
        espacios = espacios % 2 == 0 ? espacios : espacios + 1;
        string fin = salto ? "\n" : string.Empty;
        string final = new string(' ', espacios) + texto + fin;
        Console.Write(final);
        usado = final.Length;
    }
    private static void LimpiarPantalla()
    {
        Console.Clear();
    }
    private static void DibujarLinea()
    {
        var with = Console.WindowWidth;
        for (int i = 0; i < with; i++)
        {
            Console.Write("-");
        }
    }
    private static void DibujarEncabezado(params string[] columnas)
    {
        DibujarLinea();
        int ancho = Console.WindowWidth / columnas.Length;

        foreach (var columna in columnas)
        {
            Console.Write("|");
            CentrarTexto(columna, out int l, ancho - 1, false);
            Console.Write("".PadRight(ancho - 1 - l));
        }
        Console.Write("\n");
        DibujarLinea();
    }
    #endregion
    
}
