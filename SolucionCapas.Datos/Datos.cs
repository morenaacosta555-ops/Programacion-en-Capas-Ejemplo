using System.Collections.Generic;
using System.Linq;

namespace SolucionCapas.Datos
{
    public class PersonaDatos
    {
        // Simulamos la BD con una lista de datos
        private List<(string Dni, string Nombre, string Telefono, string Direccion, string Ciudad)> _tablaPersonas =
            new List<(string, string, string, string, string)>
        {
            ("23269431", "Alberto", "1123456789", "Av. Corrientes 1234", "Buenos Aires"),
            ("27576691", "Noemi", "1134567890", "Av. Rivadavia 5678", "Buenos Aires")
        };

        // Devuelve los datos de la persona o null
        public (string Dni, string Nombre, string Telefono, string Direccion, string Ciudad)? BuscarPorDni(string dni)
        {
            var resultado = _tablaPersonas.FirstOrDefault(p => p.Dni == dni);

            if (resultado.Dni == null) return null;

            return resultado;
        }
    }
}