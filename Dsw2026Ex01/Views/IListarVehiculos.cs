using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ex01.Views
{
    public interface IListarVehiculos
    {
        void ListarVehiculos(List<VehiculoViewModel> vehiculos);
        void MostrarConsumos(double electricos, double combustible);
    }
}
