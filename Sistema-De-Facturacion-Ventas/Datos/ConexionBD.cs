using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Sistema_De_Facturacion_Ventas.Datos {
    public static class ConexionBD {
        public static string ObtenerCadenaConexion() {
            string modo = ConfigurationManager.AppSettings["ModoBD"] ?? "Local";
            string nombreConexion = string.Equals(modo, "Nube", StringComparison.OrdinalIgnoreCase)
                ? "ConexionNube"
                : "ConexionLocal";

            ConnectionStringSettings config = ConfigurationManager.ConnectionStrings[nombreConexion];
            if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString)) {
                throw new InvalidOperationException(
                    "No se encontró la cadena de conexión '" + nombreConexion + "' en App.config.");
            }

            return config.ConnectionString;
        }

        public static SqlConnection CrearConexion() {
            return new SqlConnection(ObtenerCadenaConexion());
        }
    }
}
