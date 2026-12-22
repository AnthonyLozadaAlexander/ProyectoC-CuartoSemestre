using Sistema_De_Facturacion_Ventas.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Sistema_De_Facturacion_Ventas.Datos {
    public class RepositorioDatos {
        public const decimal IvaPorDefecto = 15m;

        // ==================== USUARIOS ====================

        public static Usuario ValidarUsuario(string username, string password) {
            const string sql = @"
                SELECT Username, PasswordHash, NombreCompleto, Rol
                FROM dbo.Usuarios
                WHERE Username = @Username AND PasswordHash = @Password AND Activo = 1";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();

                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    if (rd.Read()) {
                        return new Usuario(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetString(2),
                            rd.GetString(3));
                    }
                }
            }
            return null;
        }

        // ==================== CATEGORÍAS ====================

        public static List<Categoria> ListarCategorias() {
            List<Categoria> lista = new List<Categoria>();
            const string sql = "SELECT IdCategoria, Nombre, ISNULL(Descripcion, '') FROM dbo.Categorias ORDER BY IdCategoria";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    while (rd.Read()) {
                        lista.Add(new Categoria(
                            rd.GetInt32(0),
                            rd.GetString(1),
                            rd.GetString(2)));
                    }
                }
            }
            return lista;
        }

        public static Categoria BuscarCategoria(int idCategoria) {
            const string sql = "SELECT IdCategoria, Nombre, ISNULL(Descripcion, '') FROM dbo.Categorias WHERE IdCategoria = @Id";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Id", idCategoria);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    if (rd.Read()) {
                        return new Categoria(rd.GetInt32(0), rd.GetString(1), rd.GetString(2));
                    }
                }
            }
            return null;
        }

        // ==================== CLIENTES ====================

        public static List<Cliente> ListarClientes() {
            List<Cliente> lista = new List<Cliente>();
            const string sql = @"
                SELECT CedulaRuc, Nombres, Apellidos, ISNULL(Direccion, ''), ISNULL(Telefono, ''), ISNULL(Email, '')
                FROM dbo.Clientes
                WHERE Activo = 1
                ORDER BY Apellidos, Nombres";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    while (rd.Read()) {
                        lista.Add(new Cliente(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetString(2),
                            rd.GetString(3),
                            rd.GetString(4),
                            rd.GetString(5)));
                    }
                }
            }
            return lista;
        }

        public static Cliente BuscarCliente(string cedulaRuc) {
            const string sql = @"
                SELECT CedulaRuc, Nombres, Apellidos, ISNULL(Direccion, ''), ISNULL(Telefono, ''), ISNULL(Email, '')
                FROM dbo.Clientes
                WHERE CedulaRuc = @Cedula AND Activo = 1";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Cedula", cedulaRuc);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    if (rd.Read()) {
                        return new Cliente(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetString(2),
                            rd.GetString(3),
                            rd.GetString(4),
                            rd.GetString(5));
                    }
                }
            }
            return null;
        }

        public static bool ExisteCedulaCliente(string cedulaRuc) {
            const string sql = "SELECT COUNT(1) FROM dbo.Clientes WHERE CedulaRuc = @Cedula";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Cedula", cedulaRuc);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static Cliente BuscarClientePorTelefono(string telefono) {
            if (string.IsNullOrWhiteSpace(telefono)) return null;

            const string sql = @"
                SELECT CedulaRuc, Nombres, Apellidos, ISNULL(Direccion, ''), ISNULL(Telefono, ''), ISNULL(Email, '')
                FROM dbo.Clientes
                WHERE Telefono = @Telefono";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    if (rd.Read()) {
                        return new Cliente(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetString(2),
                            rd.GetString(3),
                            rd.GetString(4),
                            rd.GetString(5));
                    }
                }
            }
            return null;
        }

        public static void InsertarCliente(Cliente c) {
            const string sql = @"
                INSERT INTO dbo.Clientes (CedulaRuc, Nombres, Apellidos, Direccion, Telefono, Email, Activo)
                VALUES (@Cedula, @Nombres, @Apellidos, @Direccion, @Telefono, @Email, 1)";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Cedula", c.CedulaRuc);
                cmd.Parameters.AddWithValue("@Nombres", c.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", c.Apellidos);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(c.Telefono) ? (object)DBNull.Value : c.Telefono);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(c.Email) ? (object)DBNull.Value : c.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarCliente(Cliente c) {
            const string sql = @"
                UPDATE dbo.Clientes
                SET Nombres = @Nombres,
                    Apellidos = @Apellidos,
                    Direccion = @Direccion,
                    Telefono = @Telefono,
                    Email = @Email
                WHERE CedulaRuc = @Cedula AND Activo = 1";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Cedula", c.CedulaRuc);
                cmd.Parameters.AddWithValue("@Nombres", c.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", c.Apellidos);
                cmd.Parameters.AddWithValue("@Direccion", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(c.Telefono) ? (object)DBNull.Value : c.Telefono);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(c.Email) ? (object)DBNull.Value : c.Email);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Eliminación lógica para preservar integridad referencial con Facturas
        public static void EliminarCliente(string cedulaRuc) {
            const string sql = "UPDATE dbo.Clientes SET Activo = 0 WHERE CedulaRuc = @Cedula";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Cedula", cedulaRuc);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== PRODUCTOS ====================

        public static List<Producto> ListarProductos() {
            List<Producto> lista = new List<Producto>();
            const string sql = @"
                SELECT Codigo, Nombre, PrecioUnitario, Stock, IdCategoria
                FROM dbo.Productos
                WHERE Activo = 1
                ORDER BY Codigo";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    while (rd.Read()) {
                        lista.Add(new Producto(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetDecimal(2),
                            rd.GetInt32(3),
                            rd.GetInt32(4)));
                    }
                }
            }
            return lista;
        }

        public static Producto BuscarProducto(string codigo) {
            const string sql = @"
                SELECT Codigo, Nombre, PrecioUnitario, Stock, IdCategoria
                FROM dbo.Productos
                WHERE Codigo = @Codigo AND Activo = 1";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Codigo", codigo);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    if (rd.Read()) {
                        return new Producto(
                            rd.GetString(0),
                            rd.GetString(1),
                            rd.GetDecimal(2),
                            rd.GetInt32(3),
                            rd.GetInt32(4));
                    }
                }
            }
            return null;
        }

        public static bool ExisteCodigoProducto(string codigo) {
            const string sql = "SELECT COUNT(1) FROM dbo.Productos WHERE Codigo = @Codigo";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Codigo", codigo);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static void InsertarProducto(Producto p) {
            const string sql = @"
                INSERT INTO dbo.Productos (Codigo, Nombre, PrecioUnitario, Stock, IdCategoria, Activo)
                VALUES (@Codigo, @Nombre, @Precio, @Stock, @IdCategoria, 1)";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.PrecioUnitario);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@IdCategoria", p.IdCategoria);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarProducto(Producto p) {
            const string sql = @"
                UPDATE dbo.Productos
                SET Nombre = @Nombre,
                    PrecioUnitario = @Precio,
                    Stock = @Stock,
                    IdCategoria = @IdCategoria
                WHERE Codigo = @Codigo AND Activo = 1";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Codigo", p.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Precio", p.PrecioUnitario);
                cmd.Parameters.AddWithValue("@Stock", p.Stock);
                cmd.Parameters.AddWithValue("@IdCategoria", p.IdCategoria);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Eliminación lógica para preservar integridad referencial con DetalleFacturas
        public static void EliminarProducto(string codigo) {
            const string sql = "UPDATE dbo.Productos SET Activo = 0 WHERE Codigo = @Codigo";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                cmd.Parameters.AddWithValue("@Codigo", codigo);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== DASHBOARD ====================

        public static int ContarProductosActivos() {
            const string sql = "SELECT COUNT(1) FROM dbo.Productos WHERE Activo = 1";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static int ContarClientesActivos() {
            const string sql = "SELECT COUNT(1) FROM dbo.Clientes WHERE Activo = 1";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static decimal ObtenerVentasHoy() {
            const string sql = @"
                SELECT ISNULL(SUM(Total), 0)
                FROM dbo.Facturas
                WHERE Estado = 'Activa'
                  AND CAST(FechaEmision AS DATE) = CAST(GETDATE() AS DATE)";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        // ==================== FACTURACIÓN ====================

        public static string GenerarNumeroFactura() {
            const string sql = "SELECT COUNT(1) FROM dbo.Facturas";
            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                conn.Open();
                int total = Convert.ToInt32(cmd.ExecuteScalar());
                return "FAC-" + (total + 1).ToString("D4");
            }
        }

        public static void RegistrarFactura(Factura factura) {
            if (factura == null) throw new ArgumentNullException("factura");
            if (factura.Detalles.Count == 0)
                throw new InvalidOperationException("La factura no tiene productos.");
            if (factura.ClienteAsociado == null)
                throw new InvalidOperationException("La factura no tiene un cliente asociado.");

            using (SqlConnection conn = ConexionBD.CrearConexion()) {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction()) {
                    try {
                        // 1) Validar stock actual en BD para todos los productos antes de descontar
                        foreach (DetalleFactura d in factura.Detalles) {
                            const string sqlStock = "SELECT Stock FROM dbo.Productos WHERE Codigo = @Codigo AND Activo = 1";
                            using (SqlCommand cmdStock = new SqlCommand(sqlStock, conn, tx)) {
                                cmdStock.Parameters.AddWithValue("@Codigo", d.CodigoProducto);
                                object resultado = cmdStock.ExecuteScalar();
                                if (resultado == null || Convert.ToInt32(resultado) < d.Cantidad) {
                                    throw new InvalidOperationException("Stock insuficiente para " + d.NombreProducto);
                                }
                            }
                        }

                        // 2) Calcular totales y asegurar número único
                        factura.CalcularTotales();
                        factura.Estado = "Activa";

                        // 3) Insertar cabecera de factura
                        const string sqlFactura = @"
                            INSERT INTO dbo.Facturas
                                (NumeroFactura, FechaEmision, CedulaCliente, UsernameVendedor, Subtotal, PorcentajeIva, ValorIva, Total, Estado)
                            VALUES
                                (@Numero, @Fecha, @CedulaCliente, @Vendedor, @Subtotal, @PorcentajeIva, @ValorIva, @Total, @Estado)";

                        using (SqlCommand cmdFac = new SqlCommand(sqlFactura, conn, tx)) {
                            cmdFac.Parameters.AddWithValue("@Numero", factura.NumeroFactura);
                            cmdFac.Parameters.AddWithValue("@Fecha", factura.FechaEmision);
                            cmdFac.Parameters.AddWithValue("@CedulaCliente", factura.ClienteAsociado.CedulaRuc);
                            cmdFac.Parameters.AddWithValue("@Vendedor",
                                Sesion.UsuarioActual != null ? (object)Sesion.UsuarioActual.Username : DBNull.Value);
                            cmdFac.Parameters.AddWithValue("@Subtotal", factura.Subtotal);
                            cmdFac.Parameters.AddWithValue("@PorcentajeIva", factura.PorcentajeIva);
                            cmdFac.Parameters.AddWithValue("@ValorIva", factura.ValorIva);
                            cmdFac.Parameters.AddWithValue("@Total", factura.Total);
                            cmdFac.Parameters.AddWithValue("@Estado", factura.Estado);
                            cmdFac.ExecuteNonQuery();
                        }

                        // 4) Insertar detalles y descontar stock
                        const string sqlDetalle = @"
                            INSERT INTO dbo.DetalleFacturas
                                (NumeroFactura, CodigoProducto, NombreProducto, PrecioUnitario, Cantidad, SubtotalLinea)
                            VALUES
                                (@Numero, @Codigo, @Nombre, @Precio, @Cantidad, @SubtotalLinea)";

                        const string sqlDescontar = @"
                            UPDATE dbo.Productos
                            SET Stock = Stock - @Cantidad
                            WHERE Codigo = @Codigo";

                        foreach (DetalleFactura d in factura.Detalles) {
                            using (SqlCommand cmdDet = new SqlCommand(sqlDetalle, conn, tx)) {
                                cmdDet.Parameters.AddWithValue("@Numero", factura.NumeroFactura);
                                cmdDet.Parameters.AddWithValue("@Codigo", d.CodigoProducto);
                                cmdDet.Parameters.AddWithValue("@Nombre", d.NombreProducto);
                                cmdDet.Parameters.AddWithValue("@Precio", d.PrecioUnitario);
                                cmdDet.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                                cmdDet.Parameters.AddWithValue("@SubtotalLinea", d.SubtotalLinea);
                                cmdDet.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdDesc = new SqlCommand(sqlDescontar, conn, tx)) {
                                cmdDesc.Parameters.AddWithValue("@Cantidad", d.Cantidad);
                                cmdDesc.Parameters.AddWithValue("@Codigo", d.CodigoProducto);
                                cmdDesc.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void AnularFactura(string numeroFactura) {
            using (SqlConnection conn = ConexionBD.CrearConexion()) {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction()) {
                    try {
                        // 1) Verificar existencia y estado
                        const string sqlEstado = "SELECT Estado FROM dbo.Facturas WHERE NumeroFactura = @Numero";
                        string estadoActual;
                        using (SqlCommand cmdEst = new SqlCommand(sqlEstado, conn, tx)) {
                            cmdEst.Parameters.AddWithValue("@Numero", numeroFactura);
                            object res = cmdEst.ExecuteScalar();
                            if (res == null)
                                throw new InvalidOperationException("La factura no existe.");
                            estadoActual = res.ToString();
                        }

                        if (estadoActual == "Anulada")
                            throw new InvalidOperationException("La factura ya está anulada.");

                        // 2) Leer detalles para reintegrar stock
                        List<Tuple<string, int>> items = new List<Tuple<string, int>>();
                        const string sqlDet = "SELECT CodigoProducto, Cantidad FROM dbo.DetalleFacturas WHERE NumeroFactura = @Numero";
                        using (SqlCommand cmdDet = new SqlCommand(sqlDet, conn, tx)) {
                            cmdDet.Parameters.AddWithValue("@Numero", numeroFactura);
                            using (SqlDataReader rd = cmdDet.ExecuteReader()) {
                                while (rd.Read()) {
                                    items.Add(Tuple.Create(rd.GetString(0), rd.GetInt32(1)));
                                }
                            }
                        }

                        // 3) Reintegrar stock
                        const string sqlReintegrar = "UPDATE dbo.Productos SET Stock = Stock + @Cantidad WHERE Codigo = @Codigo";
                        foreach (Tuple<string, int> item in items) {
                            using (SqlCommand cmdReint = new SqlCommand(sqlReintegrar, conn, tx)) {
                                cmdReint.Parameters.AddWithValue("@Cantidad", item.Item2);
                                cmdReint.Parameters.AddWithValue("@Codigo", item.Item1);
                                cmdReint.ExecuteNonQuery();
                            }
                        }

                        // 4) Marcar como Anulada
                        const string sqlAnular = "UPDATE dbo.Facturas SET Estado = 'Anulada' WHERE NumeroFactura = @Numero";
                        using (SqlCommand cmdAnular = new SqlCommand(sqlAnular, conn, tx)) {
                            cmdAnular.Parameters.AddWithValue("@Numero", numeroFactura);
                            cmdAnular.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static List<Factura> ListarFacturas(DateTime desde, DateTime hasta, string texto, string estado) {
            List<Factura> lista = new List<Factura>();

            const string sql = @"
                SELECT f.NumeroFactura, f.FechaEmision, f.Subtotal, f.PorcentajeIva, f.ValorIva, f.Total, f.Estado,
                       c.CedulaRuc, c.Nombres, c.Apellidos, ISNULL(c.Direccion, ''), ISNULL(c.Telefono, ''), ISNULL(c.Email, '')
                FROM dbo.Facturas f
                INNER JOIN dbo.Clientes c ON f.CedulaCliente = c.CedulaRuc
                WHERE f.FechaEmision >= @Desde AND f.FechaEmision <= @Hasta
                  AND (@Texto = '' OR f.NumeroFactura LIKE @Patron OR c.CedulaRuc LIKE @Patron)
                  AND (@Estado = 'Todas'
                       OR (@Estado = 'Activas' AND f.Estado = 'Activa')
                       OR (@Estado = 'Anuladas' AND f.Estado = 'Anulada'))
                ORDER BY f.FechaEmision DESC";

            using (SqlConnection conn = ConexionBD.CrearConexion())
            using (SqlCommand cmd = new SqlCommand(sql, conn)) {
                string t = (texto ?? "").Trim();
                cmd.Parameters.AddWithValue("@Desde", desde);
                cmd.Parameters.AddWithValue("@Hasta", hasta);
                cmd.Parameters.AddWithValue("@Texto", t);
                cmd.Parameters.AddWithValue("@Patron", "%" + t + "%");
                cmd.Parameters.AddWithValue("@Estado", estado ?? "Todas");

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) {
                    while (rd.Read()) {
                        Cliente cli = new Cliente(
                            rd.GetString(7),
                            rd.GetString(8),
                            rd.GetString(9),
                            rd.GetString(10),
                            rd.GetString(11),
                            rd.GetString(12));

                        Factura f = new Factura {
                            NumeroFactura = rd.GetString(0),
                            FechaEmision = rd.GetDateTime(1),
                            Subtotal = rd.GetDecimal(2),
                            PorcentajeIva = rd.GetDecimal(3),
                            ValorIva = rd.GetDecimal(4),
                            Total = rd.GetDecimal(5),
                            Estado = rd.GetString(6),
                            ClienteAsociado = cli
                        };
                        lista.Add(f);
                    }
                }
            }
            return lista;
        }

        public static Factura BuscarFactura(string numeroFactura) {
            Factura factura = null;

            const string sqlCab = @"
                SELECT f.NumeroFactura, f.FechaEmision, f.Subtotal, f.PorcentajeIva, f.ValorIva, f.Total, f.Estado,
                       c.CedulaRuc, c.Nombres, c.Apellidos, ISNULL(c.Direccion, ''), ISNULL(c.Telefono, ''), ISNULL(c.Email, '')
                FROM dbo.Facturas f
                INNER JOIN dbo.Clientes c ON f.CedulaCliente = c.CedulaRuc
                WHERE f.NumeroFactura = @Numero";

            const string sqlDet = @"
                SELECT IdDetalle, CodigoProducto, NombreProducto, PrecioUnitario, Cantidad
                FROM dbo.DetalleFacturas
                WHERE NumeroFactura = @Numero
                ORDER BY IdDetalle";

            using (SqlConnection conn = ConexionBD.CrearConexion()) {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sqlCab, conn)) {
                    cmd.Parameters.AddWithValue("@Numero", numeroFactura);
                    using (SqlDataReader rd = cmd.ExecuteReader()) {
                        if (rd.Read()) {
                            Cliente cli = new Cliente(
                                rd.GetString(7),
                                rd.GetString(8),
                                rd.GetString(9),
                                rd.GetString(10),
                                rd.GetString(11),
                                rd.GetString(12));

                            factura = new Factura {
                                NumeroFactura = rd.GetString(0),
                                FechaEmision = rd.GetDateTime(1),
                                Subtotal = rd.GetDecimal(2),
                                PorcentajeIva = rd.GetDecimal(3),
                                ValorIva = rd.GetDecimal(4),
                                Total = rd.GetDecimal(5),
                                Estado = rd.GetString(6),
                                ClienteAsociado = cli
                            };
                        }
                    }
                }

                if (factura != null) {
                    using (SqlCommand cmdDet = new SqlCommand(sqlDet, conn)) {
                        cmdDet.Parameters.AddWithValue("@Numero", numeroFactura);
                        using (SqlDataReader rd = cmdDet.ExecuteReader()) {
                            while (rd.Read()) {
                                factura.Detalles.Add(new DetalleFactura(
                                    rd.GetInt32(0),
                                    rd.GetString(1),
                                    rd.GetString(2),
                                    rd.GetDecimal(3),
                                    rd.GetInt32(4)));
                            }
                        }
                    }
                }
            }

            return factura;
        }
    }
}
