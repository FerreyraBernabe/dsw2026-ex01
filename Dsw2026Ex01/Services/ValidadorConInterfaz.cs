using Dsw2026Ex01.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ex01.Services
{
    internal class ValidadorConInterfaz
    {
        public List<string> ValidarMultiplesObjetos(params object[] objetos)
        {
            var errores = new List<string>();
            if (objetos == null || objetos.Length == 0)
            {
                errores.Add("No se proporcionaron objetos para validar");
                return errores;
            }
            foreach (var obj in objetos)
            {
                if (obj is IValidate objValido) errores.AddRange(objValido.Validar());
                else errores.Add($"Tipo no soportado: {obj.GetType().Name}");
            }
            return errores;
        }
       
        public string GenerarReporte(List<string> errores)
        {
            if (errores.Count == 0)
            {
                return "TODOS LOS OBJETOS SON VÁLIDOS";
            }

            string reporte = $"SE ENCONTRARON {errores.Count} ERROR(ES)\n\n";
            foreach (var error in errores)
            {
                reporte += $"{error}\n";
            }
            return reporte;
        }
    }
}
