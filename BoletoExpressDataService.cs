using System;
using System.Data;
using System.Data.SqlClient;
using WindowsFormsApp2.Properties;

namespace WindowsFormsApp2
{
    internal class BoletoExpressDataService
    {
        private readonly string _connectionString;

        public BoletoExpressDataService()
        {
            _connectionString = Settings.Default.BoletoExpressDBConnectionString;
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("No se encontró la cadena de conexión BoletoExpressDB.");
            }
        }

        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

        private static object NullableString(string value) =>
            string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();

        private static object NullableValue<T>(T? value) where T : struct =>
            value.HasValue ? (object)value.Value : DBNull.Value;

        private DataTable ExecuteDataTable(string query, Action<SqlCommand> parameterize = null)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(query, connection))
            {
                if (parameterize != null)
                {
                    parameterize(command);
                }

                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        private void ExecuteNonQuery(string query, Action<SqlCommand> parameterize)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(query, connection))
            {
                parameterize?.Invoke(command);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        #region Pasajeros

        public DataTable GetPassengers()
        {
            const string sql = @"SELECT PasajeroId,
                                        Nombres,
                                        Apellidos,
                                        DNI,
                                        Telefono,
                                        Correo,
                                        FechaRegistro
                                 FROM cli.Pasajero
                                 ORDER BY PasajeroId DESC;";
            return ExecuteDataTable(sql);
        }

        public void AddPassenger(string nombres, string apellidos, string dni, string telefono, string correo)
        {
            const string sql = @"INSERT INTO cli.Pasajero (Nombres, Apellidos, DNI, Telefono, Correo, FechaRegistro)
                                 VALUES (@Nombres, @Apellidos, @DNI, @Telefono, @Correo, SYSDATETIME());";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Nombres", nombres.Trim());
                cmd.Parameters.AddWithValue("@Apellidos", apellidos.Trim());
                cmd.Parameters.AddWithValue("@DNI", NullableString(dni));
                cmd.Parameters.AddWithValue("@Telefono", NullableString(telefono));
                cmd.Parameters.AddWithValue("@Correo", NullableString(correo));
            });
        }

        public void UpdatePassenger(int pasajeroId, string nombres, string apellidos, string dni, string telefono, string correo)
        {
            const string sql = @"UPDATE cli.Pasajero
                                 SET Nombres = @Nombres,
                                     Apellidos = @Apellidos,
                                     DNI = @DNI,
                                     Telefono = @Telefono,
                                     Correo = @Correo
                                 WHERE PasajeroId = @PasajeroId;";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@PasajeroId", pasajeroId);
                cmd.Parameters.AddWithValue("@Nombres", nombres.Trim());
                cmd.Parameters.AddWithValue("@Apellidos", apellidos.Trim());
                cmd.Parameters.AddWithValue("@DNI", NullableString(dni));
                cmd.Parameters.AddWithValue("@Telefono", NullableString(telefono));
                cmd.Parameters.AddWithValue("@Correo", NullableString(correo));
            });
        }

        public void DeletePassenger(int pasajeroId)
        {
            const string sql = @"DELETE FROM cli.Pasajero WHERE PasajeroId = @PasajeroId;";
            ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@PasajeroId", pasajeroId));
        }

        public DataTable GetPassengerLookup()
        {
            const string sql = @"SELECT PasajeroId,
                                        LTRIM(RTRIM(COALESCE(Nombres,''))) + ' ' + LTRIM(RTRIM(COALESCE(Apellidos,''))) AS NombreCompleto
                                 FROM cli.Pasajero
                                 ORDER BY Nombres, Apellidos;";
            return ExecuteDataTable(sql);
        }

        #endregion

        #region Buses y asientos

        public DataTable GetBuses()
        {
            const string sql = @"SELECT BusId,
                                        Placa,
                                        NumeroUnidad,
                                        Capacidad,
                                        Estado
                                 FROM op.Bus
                                 ORDER BY BusId DESC;";
            return ExecuteDataTable(sql);
        }

        public void AddBus(string placa, string numeroUnidad, int capacidad, string estado)
        {
            const string sql = @"INSERT INTO op.Bus (Placa, NumeroUnidad, Capacidad, Estado)
                                 VALUES (@Placa, @NumeroUnidad, @Capacidad, @Estado);";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Placa", placa.Trim());
                cmd.Parameters.AddWithValue("@NumeroUnidad", numeroUnidad.Trim());
                cmd.Parameters.AddWithValue("@Capacidad", capacidad);
                cmd.Parameters.AddWithValue("@Estado", estado);
            });
        }

        public void UpdateBus(int busId, string placa, string numeroUnidad, int capacidad, string estado)
        {
            const string sql = @"UPDATE op.Bus
                                 SET Placa = @Placa,
                                     NumeroUnidad = @NumeroUnidad,
                                     Capacidad = @Capacidad,
                                     Estado = @Estado
                                 WHERE BusId = @BusId;";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@BusId", busId);
                cmd.Parameters.AddWithValue("@Placa", placa.Trim());
                cmd.Parameters.AddWithValue("@NumeroUnidad", numeroUnidad.Trim());
                cmd.Parameters.AddWithValue("@Capacidad", capacidad);
                cmd.Parameters.AddWithValue("@Estado", estado);
            });
        }

        public void DeleteBus(int busId)
        {
            const string sql = @"DELETE FROM op.Bus WHERE BusId = @BusId;";
            ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@BusId", busId));
        }

        public DataTable GetSeatsByBus(int busId)
        {
            const string sql = @"SELECT BusId,
                                        AsientoNumero,
                                        Tipo
                                 FROM op.BusAsiento
                                 WHERE BusId = @BusId
                                 ORDER BY AsientoNumero;";
            return ExecuteDataTable(sql, cmd => cmd.Parameters.AddWithValue("@BusId", busId));
        }

        public void AddSeat(int busId, int seatNumber, string tipo)
        {
            const string sql = @"INSERT INTO op.BusAsiento (BusId, AsientoNumero, Tipo)
                                 VALUES (@BusId, @AsientoNumero, @Tipo);";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@BusId", busId);
                cmd.Parameters.AddWithValue("@AsientoNumero", seatNumber);
                cmd.Parameters.AddWithValue("@Tipo", tipo);
            });
        }

        public void DeleteSeat(int busId, int seatNumber)
        {
            const string sql = @"DELETE FROM op.BusAsiento
                                 WHERE BusId = @BusId AND AsientoNumero = @AsientoNumero;";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@BusId", busId);
                cmd.Parameters.AddWithValue("@AsientoNumero", seatNumber);
            });
        }

        public DataTable GetBusLookup()
        {
            const string sql = @"SELECT BusId,
                                        NumeroUnidad + ' (' + Placa + ')' AS Descripcion
                                 FROM op.Bus
                                 WHERE Estado <> 'Inactivo'
                                 ORDER BY NumeroUnidad;";
            return ExecuteDataTable(sql);
        }

        #endregion

        #region Rutas

        public DataTable GetRoutes(bool onlyActive = false)
        {
            var sql = @"SELECT RutaId,
                               Origen,
                               Destino,
                               DistanciaKm,
                               DuracionMin,
                               PrecioBase,
                               Activo,
                               Origen + ' - ' + Destino AS Descripcion
                        FROM op.Ruta";

            if (onlyActive)
            {
                sql += " WHERE Activo = 1";
            }

            sql += " ORDER BY Origen, Destino;";
            return ExecuteDataTable(sql);
        }

        public void AddRoute(string origen, string destino, decimal? distanciaKm, int? duracionMin, decimal precioBase, bool activo)
        {
            const string sql = @"INSERT INTO op.Ruta (Origen, Destino, DistanciaKm, DuracionMin, PrecioBase, Activo)
                                 VALUES (@Origen, @Destino, @DistanciaKm, @DuracionMin, @PrecioBase, @Activo);";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Origen", origen.Trim());
                cmd.Parameters.AddWithValue("@Destino", destino.Trim());
                cmd.Parameters.AddWithValue("@DistanciaKm", NullableValue(distanciaKm));
                cmd.Parameters.AddWithValue("@DuracionMin", NullableValue(duracionMin));
                cmd.Parameters.AddWithValue("@PrecioBase", precioBase);
                cmd.Parameters.AddWithValue("@Activo", activo);
            });
        }

        public void UpdateRoute(int rutaId, string origen, string destino, decimal? distanciaKm, int? duracionMin, decimal precioBase, bool activo)
        {
            const string sql = @"UPDATE op.Ruta
                                 SET Origen = @Origen,
                                     Destino = @Destino,
                                     DistanciaKm = @DistanciaKm,
                                     DuracionMin = @DuracionMin,
                                     PrecioBase = @PrecioBase,
                                     Activo = @Activo
                                 WHERE RutaId = @RutaId;";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@RutaId", rutaId);
                cmd.Parameters.AddWithValue("@Origen", origen.Trim());
                cmd.Parameters.AddWithValue("@Destino", destino.Trim());
                cmd.Parameters.AddWithValue("@DistanciaKm", NullableValue(distanciaKm));
                cmd.Parameters.AddWithValue("@DuracionMin", NullableValue(duracionMin));
                cmd.Parameters.AddWithValue("@PrecioBase", precioBase);
                cmd.Parameters.AddWithValue("@Activo", activo);
            });
        }

        public void DeleteRoute(int rutaId)
        {
            const string sql = @"DELETE FROM op.Ruta WHERE RutaId = @RutaId;";
            ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@RutaId", rutaId));
        }

        #endregion

        #region Conductores y empleados

        public DataTable GetConductorLookup()
        {
            const string sql = @"SELECT EmpleadoId,
                                        LTRIM(RTRIM(COALESCE(Nombres,''))) + ' ' + LTRIM(RTRIM(COALESCE(Apellidos,''))) AS NombreCompleto
                                 FROM rh.Empleado
                                 WHERE Activo = 1 AND (Cargo LIKE '%Conductor%' OR Cargo LIKE '%Chofer%')
                                 ORDER BY Nombres, Apellidos;";
            return ExecuteDataTable(sql);
        }

        #endregion

        #region Viajes

        public DataTable GetTripSummaries()
        {
            const string sql = @"
                SELECT v.ViajeId,
                       v.RutaId,
                       r.Origen,
                       r.Destino,
                       v.BusId,
                       b.Placa,
                       v.ConductorId,
                       LTRIM(RTRIM(COALESCE(e.Nombres,''))) + ' ' + LTRIM(RTRIM(COALESCE(e.Apellidos,''))) AS Conductor,
                       v.SalidaProgramada,
                       v.LlegadaEstimada,
                       v.Estado,
                       v.PrecioBaseOverride,
                       ISNULL(v.PrecioBaseOverride, r.PrecioBase) AS PrecioCalculado
                FROM op.Viaje v
                INNER JOIN op.Ruta r ON r.RutaId = v.RutaId
                INNER JOIN op.Bus b ON b.BusId = v.BusId
                LEFT JOIN rh.Empleado e ON e.EmpleadoId = v.ConductorId
                ORDER BY v.SalidaProgramada DESC;";

            return ExecuteDataTable(sql);
        }

        public void AddTrip(int rutaId, int busId, int? conductorId, DateTime salidaProgramada, DateTime? llegadaEstimada, string estado, decimal? precioBaseOverride)
        {
            const string sql = @"INSERT INTO op.Viaje (RutaId, BusId, ConductorId, SalidaProgramada, LlegadaEstimada, Estado, PrecioBaseOverride)
                                 VALUES (@RutaId, @BusId, @ConductorId, @Salida, @Llegada, @Estado, @PrecioOverride);";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@RutaId", rutaId);
                cmd.Parameters.AddWithValue("@BusId", busId);
                cmd.Parameters.AddWithValue("@ConductorId", NullableValue(conductorId));
                cmd.Parameters.AddWithValue("@Salida", salidaProgramada);
                cmd.Parameters.AddWithValue("@Llegada", NullableValue(llegadaEstimada));
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@PrecioOverride", NullableValue(precioBaseOverride));
            });
        }

        public void UpdateTrip(int viajeId, int rutaId, int busId, int? conductorId, DateTime salidaProgramada, DateTime? llegadaEstimada, string estado, decimal? precioBaseOverride)
        {
            const string sql = @"UPDATE op.Viaje
                                 SET RutaId = @RutaId,
                                     BusId = @BusId,
                                     ConductorId = @ConductorId,
                                     SalidaProgramada = @Salida,
                                     LlegadaEstimada = @Llegada,
                                     Estado = @Estado,
                                     PrecioBaseOverride = @PrecioOverride
                                 WHERE ViajeId = @ViajeId;";
            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@ViajeId", viajeId);
                cmd.Parameters.AddWithValue("@RutaId", rutaId);
                cmd.Parameters.AddWithValue("@BusId", busId);
                cmd.Parameters.AddWithValue("@ConductorId", NullableValue(conductorId));
                cmd.Parameters.AddWithValue("@Salida", salidaProgramada);
                cmd.Parameters.AddWithValue("@Llegada", NullableValue(llegadaEstimada));
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@PrecioOverride", NullableValue(precioBaseOverride));
            });
        }

        public void DeleteTrip(int viajeId)
        {
            const string sql = @"DELETE FROM op.Viaje WHERE ViajeId = @ViajeId;";
            ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@ViajeId", viajeId));
        }

        public DataTable SearchTrips(DateTime? travelDate, string origen, string destino)
        {
            const string sql = @"
                SELECT v.ViajeId,
                       r.Origen,
                       r.Destino,
                       v.SalidaProgramada,
                       v.LlegadaEstimada,
                       ISNULL(v.PrecioBaseOverride, r.PrecioBase) AS Precio,
                       v.BusId,
                       b.Placa,
                       (SELECT COUNT(*) FROM op.BusAsiento s WHERE s.BusId = v.BusId)
                       -
                       (SELECT COUNT(*) FROM ven.Boleto bo
                        WHERE bo.ViajeId = v.ViajeId AND ISNULL(bo.Estado,'') <> 'Cancelado') AS AsientosDisponibles
                FROM op.Viaje v
                INNER JOIN op.Ruta r ON r.RutaId = v.RutaId
                INNER JOIN op.Bus b ON b.BusId = v.BusId
                WHERE (@Origen IS NULL OR r.Origen = @Origen)
                  AND (@Destino IS NULL OR r.Destino = @Destino)
                  AND (@Fecha IS NULL OR CONVERT(date, v.SalidaProgramada) = @Fecha)
                ORDER BY v.SalidaProgramada;";

            return ExecuteDataTable(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Origen", NullableString(origen));
                cmd.Parameters.AddWithValue("@Destino", NullableString(destino));
                if (travelDate.HasValue)
                {
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = travelDate.Value.Date;
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Fecha", DBNull.Value);
                }
            });
        }

        public DataTable GetAvailableSeatsForTrip(int viajeId)
        {
            const string sql = @"
                SELECT s.BusId,
                       s.AsientoNumero,
                       s.Tipo,
                       CASE WHEN b.BoletoId IS NULL THEN 1 ELSE 0 END AS Disponible
                FROM op.BusAsiento s
                INNER JOIN op.Viaje v ON v.BusId = s.BusId
                LEFT JOIN ven.Boleto b ON b.ViajeId = v.ViajeId
                                      AND b.AsientoNumero = s.AsientoNumero
                                      AND ISNULL(b.Estado,'') <> 'Cancelado'
                WHERE v.ViajeId = @ViajeId
                ORDER BY s.AsientoNumero;";
            return ExecuteDataTable(sql, cmd => cmd.Parameters.AddWithValue("@ViajeId", viajeId));
        }

        #endregion

        #region Ventas

        public void SellTicket(int viajeId, int pasajeroId, int asientoNumero, decimal precio, string estado, string codigoQr, int emitidoPorUsuarioId)
        {
            const string availabilitySql = @"SELECT COUNT(1)
                                             FROM ven.Boleto
                                             WHERE ViajeId = @ViajeId
                                               AND AsientoNumero = @AsientoNumero
                                               AND ISNULL(Estado,'') <> 'Cancelado';";

            const string insertSql = @"INSERT INTO ven.Boleto
                                       (ViajeId, PasajeroId, AsientoNumero, Precio, Estado, CodigoQR, EmitidoPor, FechaEmision)
                                       VALUES
                                       (@ViajeId, @PasajeroId, @AsientoNumero, @Precio, @Estado, @CodigoQR, @EmitidoPor, @FechaEmision);";

            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var checkCommand = new SqlCommand(availabilitySql, connection, transaction))
                    {
                        checkCommand.Parameters.AddWithValue("@ViajeId", viajeId);
                        checkCommand.Parameters.AddWithValue("@AsientoNumero", asientoNumero);

                        var existing = (int)checkCommand.ExecuteScalar();
                        if (existing > 0)
                        {
                            throw new InvalidOperationException("El asiento seleccionado ya fue vendido.");
                        }
                    }

                    using (var insertCommand = new SqlCommand(insertSql, connection, transaction))
                    {
                        insertCommand.Parameters.AddWithValue("@ViajeId", viajeId);
                        insertCommand.Parameters.AddWithValue("@PasajeroId", pasajeroId);
                        insertCommand.Parameters.AddWithValue("@AsientoNumero", asientoNumero);
                        insertCommand.Parameters.AddWithValue("@Precio", precio);
                        insertCommand.Parameters.AddWithValue("@Estado", estado);
                        insertCommand.Parameters.AddWithValue("@CodigoQR", NullableString(codigoQr));
                        insertCommand.Parameters.AddWithValue("@EmitidoPor", emitidoPorUsuarioId);
                        insertCommand.Parameters.AddWithValue("@FechaEmision", DateTime.UtcNow);

                        insertCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }

        public DataTable GetSalesReport(DateTime startDate, DateTime endDate)
        {
            const string sql = @"SELECT Fecha, BoletosPagados, Ingresos
                                 FROM rep.vw_VentasDiarias
                                 WHERE Fecha BETWEEN @Inicio AND @Fin
                                 ORDER BY Fecha;";
            return ExecuteDataTable(sql, cmd =>
            {
                cmd.Parameters.Add("@Inicio", SqlDbType.Date).Value = startDate.Date;
                cmd.Parameters.Add("@Fin", SqlDbType.Date).Value = endDate.Date;
            });
        }

        #endregion
    }
}
