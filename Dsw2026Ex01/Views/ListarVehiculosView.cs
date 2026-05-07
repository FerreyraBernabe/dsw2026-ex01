namespace Dsw2026Ex01.Views
{
    public partial class ListarVehiculosView : Form, IListarVehiculos
    {
        private Controlador? _controlador = null;
        public ListarVehiculosView()
        {
            InitializeComponent();
            _controlador = new Controlador(this);
            _controlador.ListarVehiculos();
        }

        public void ListarVehiculos(List<VehiculoViewModel> vehiculos)
        {
            vehiculoViewModelBindingSource.DataSource = vehiculos;
        }

        public void MostrarConsumos(double electricos, double combustible)
        {
            lblTotalElectricos.Text = $"{electricos:N2} kWh";
            lblTotalCombustible.Text = $"{combustible:N2} Litros";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            var vehiculos = vehiculoViewModelBindingSource.List as List<VehiculoViewModel> ?? [];
            var vehiculosDict = new Dictionary<string, double>();
            foreach (var vehiculo in vehiculos)
            {
                vehiculosDict.Add(vehiculo.Patente, vehiculo.KmARecorrer);
            }
            _controlador.CalcularConsumos(vehiculosDict);
        }
    }
}
