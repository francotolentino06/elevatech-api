using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ElevaTech.Api.Controllers
{
    [ApiController]
    [Route("api/watson")]
    public class WatsonController : ControllerBase
    {
        private readonly SqlConnection _conexion;

        public WatsonController(SqlConnection conexion)
        {
            _conexion = conexion;
        }

        // 1. GET /api/watson/tecnicos-disponibles
        [HttpGet("tecnicos-disponibles")]
        public async Task<IActionResult> ObtenerTecnicosDisponibles()
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            const string sql = @"
                SELECT t.IdTecnico, t.Nombre, t.Especialidad,
                       COUNT(o.IdOrden) AS OrdenesActivas
                FROM Tecnico t
                LEFT JOIN OrdenTrabajo o
                       ON t.IdTecnico = o.IdTecnico
                      AND o.Estado IN (N'Pendiente', N'En proceso')
                GROUP BY t.IdTecnico, t.Nombre, t.Especialidad
                ORDER BY OrdenesActivas ASC, t.Nombre ASC;";

            var libres = new List<string>();
            var ocupados = new List<string>();

            await using var cmd = new SqlCommand(sql, _conexion);
            await using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                var idTecnico = lector.GetInt32(0);
                var nombre = lector.GetString(1);
                var especialidad = lector.IsDBNull(2) ? "General" : lector.GetString(2);
                var activas = lector.GetInt32(3);

                if (activas == 0)
                    libres.Add($"• {nombre} [ID: {idTecnico}] ({especialidad})");
                else
                    ocupados.Add($"• {nombre} [ID: {idTecnico}] ({especialidad}): {activas} orden(es) activa(s)");
            }

            var mensaje = libres.Count > 0
                ? $"👨‍🔧 Técnicos disponibles sin carga activa ({libres.Count}):\n" + string.Join("\n", libres)
                : "⚠️ Todos los técnicos tienen órdenes asignadas actualmente.";

            if (ocupados.Count > 0)
            {
                mensaje += "\n\n📋 Carga de técnicos ocupados:\n" + string.Join("\n", ocupados);
            }

            return Ok(new { respuesta = mensaje });
        }

        // 2. GET /api/watson/equipos-urgentes
        [HttpGet("equipos-urgentes")]
        public async Task<IActionResult> ObtenerEquiposUrgentes()
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            const string sql = @"
                SELECT TOP 5 e.CodigoSerie, e.Tipo, e.Ubicacion,
                       c.RazonSocial, i.Observaciones, i.FechaHoraReal
                FROM Inspeccion i
                INNER JOIN OrdenTrabajo o ON i.IdOrden = o.IdOrden
                INNER JOIN Equipo e ON o.IdEquipo = e.IdEquipo
                INNER JOIN Cliente c ON e.IdCliente = c.IdCliente
                WHERE i.EstadoGeneral = N'Malo'
                ORDER BY i.FechaHoraReal DESC;";

            var urgentes = new List<string>();

            await using var cmd = new SqlCommand(sql, _conexion);
            await using var lector = await cmd.ExecuteReaderAsync();
            while (await lector.ReadAsync())
            {
                var codigo = lector.GetString(0);
                var tipo = lector.GetString(1);
                var ubicacion = lector.IsDBNull(2) ? "Sin ubicación" : lector.GetString(2);
                var cliente = lector.GetString(3);
                var obs = lector.IsDBNull(4) ? "Sin detalle registrado" : lector.GetString(4);
                var fecha = lector.GetDateTime(5).ToString("dd/MM/yyyy HH:mm");

                urgentes.Add(
                    $"• {codigo} ({tipo}) — {cliente}\n" +
                    $"  Ubicación: {ubicacion} | Fecha: {fecha}\n" +
                    $"  Diagnóstico: {obs}");
            }

            if (urgentes.Count == 0)
                return Ok(new { respuesta = "✅ No se registran equipos en estado crítico (Malo)." });

            var mensaje = $"🚨 Equipos que requieren atención urgente ({urgentes.Count}):\n\n" +
                          string.Join("\n\n", urgentes);

            return Ok(new { respuesta = mensaje });
        }

        // 3. GET /api/watson/resumen-ordenes
        [HttpGet("resumen-ordenes")]
        public async Task<IActionResult> ObtenerResumenOrdenes()
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            const string sql = @"
                SELECT
                    ISNULL(SUM(CASE WHEN Estado = N'Pendiente'  THEN 1 ELSE 0 END), 0),
                    ISNULL(SUM(CASE WHEN Estado = N'En proceso' THEN 1 ELSE 0 END), 0),
                    ISNULL(SUM(CASE WHEN Estado = N'Completada' THEN 1 ELSE 0 END), 0)
                FROM OrdenTrabajo;";

            await using var cmd = new SqlCommand(sql, _conexion);
            await using var lector = await cmd.ExecuteReaderAsync();
            await lector.ReadAsync();

            var pendientes = lector.GetInt32(0);
            var enProceso = lector.GetInt32(1);
            var completadas = lector.GetInt32(2);

            var mensaje = "📊 Resumen operativo de ElevaTech:\n" +
                          $"• 🟡 Pendientes: {pendientes}\n" +
                          $"• 🔵 En proceso: {enProceso}\n" +
                          $"• 🟢 Completadas: {completadas}\n\n" +
                          "Puedes revisar el calendario diario desde la pestaña Órdenes.";

            return Ok(new { respuesta = mensaje });
        }

        // 4. GET /api/watson/equipos/{codigo}/historial
        [HttpGet("equipos/{codigo}/historial")]
        public async Task<IActionResult> ObtenerHistorialEquipo(string codigo, [FromQuery] int limite = 10)
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            var codigoNormalizado = codigo.Trim().ToUpper();
            limite = Math.Clamp(limite, 1, 30);

            const string sqlEquipo = @"
                SELECT TOP 1 e.IdEquipo, e.Tipo, e.CodigoSerie, e.Ubicacion, c.RazonSocial
                FROM Equipo e
                INNER JOIN Cliente c ON e.IdCliente = c.IdCliente
                WHERE UPPER(LTRIM(RTRIM(e.CodigoSerie))) = @Codigo;";

            int idEquipo = 0;
            string tipo = "", codigoSerie = "", ubicacion = "", cliente = "";

            await using (var cmdEq = new SqlCommand(sqlEquipo, _conexion))
            {
                cmdEq.Parameters.AddWithValue("@Codigo", codigoNormalizado);
                await using var r = await cmdEq.ExecuteReaderAsync();
                if (!await r.ReadAsync())
                {
                    return Ok(new { respuesta = $"⚠️ No se encontró ningún equipo con el código '{codigoNormalizado}' en ElevaTechDB." });
                }

                idEquipo = r.GetInt32(0);
                tipo = r.GetString(1);
                codigoSerie = r.GetString(2);
                ubicacion = r.IsDBNull(3) ? "Sin ubicación" : r.GetString(3);
                cliente = r.GetString(4);
            }

            const string sqlHistorial = @"
                SELECT TOP (@Limite)
                       i.IdInspeccion,
                       i.FechaHoraReal,
                       i.EstadoGeneral,
                       i.Observaciones,
                       (SELECT COUNT(*) FROM ItemChecklist ic WHERE ic.IdInspeccion = i.IdInspeccion AND ic.Resultado = N'Malo') AS ItemsMalos,
                       (SELECT COUNT(*) FROM Evidencia ev WHERE ev.IdInspeccion = i.IdInspeccion) AS TotalFotos
                FROM Inspeccion i
                INNER JOIN OrdenTrabajo o ON i.IdOrden = o.IdOrden
                WHERE o.IdEquipo = @IdEquipo
                ORDER BY i.FechaHoraReal DESC;";

            var lineas = new List<string>();
            int totalMalos = 0;
            int totalInspecciones = 0;

            await using (var cmdHist = new SqlCommand(sqlHistorial, _conexion))
            {
                cmdHist.Parameters.AddWithValue("@Limite", limite);
                cmdHist.Parameters.AddWithValue("@IdEquipo", idEquipo);
                await using var r = await cmdHist.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    totalInspecciones++;
                    var idInsp = r.GetInt32(0);
                    var fecha = r.GetDateTime(1).ToString("dd/MM/yyyy HH:mm");
                    var estado = r.GetString(2);
                    var obs = r.IsDBNull(3) ? "Sin observaciones" : r.GetString(3);
                    var itemsMalos = r.GetInt32(4);
                    var fotos = r.GetInt32(5);

                    if (estado == "Malo")
                        totalMalos++;

                    lineas.Add(
                        $"• Insp. #{idInsp} ({fecha}) — Estado: {estado} | Ítems Malos: {itemsMalos} | Fotos: {fotos}\n" +
                        $"  Obs.: {obs}");
                }
            }

            if (totalInspecciones == 0)
            {
                return Ok(new
                {
                    respuesta = $"ℹ️ El equipo {codigoSerie} ({tipo} — {cliente}, {ubicacion}) aún no tiene inspecciones registradas."
                });
            }

            var mensaje = $"🛠️ Historial del equipo {codigoSerie} ({tipo}) — {cliente}\n" +
                          $"Ubicación: {ubicacion}\n" +
                          $"Inspecciones revisadas: {totalInspecciones} | En estado Malo: {totalMalos}\n\n" +
                          string.Join("\n\n", lineas);

            return Ok(new { respuesta = mensaje });
        }

        // 5. GET /api/watson/clientes/{idCliente}/semaforo-activos
        [HttpGet("clientes/{idCliente:int}/semaforo-activos")]
        public async Task<IActionResult> ObtenerSemaforoCliente(int idCliente)
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            const string sqlCliente = @"
                SELECT TOP 1 RazonSocial
                FROM Cliente
                WHERE IdCliente = @IdCliente;";

            string? razonSocial;
            await using (var cmdCli = new SqlCommand(sqlCliente, _conexion))
            {
                cmdCli.Parameters.AddWithValue("@IdCliente", idCliente);
                razonSocial = await cmdCli.ExecuteScalarAsync() as string;
            }

            if (string.IsNullOrWhiteSpace(razonSocial))
            {
                return Ok(new { respuesta = $"⚠️ No se encontró un cliente con ID {idCliente}." });
            }

            const string sqlEquipos = @"
                SELECT e.IdEquipo, e.CodigoSerie, e.Tipo, e.Ubicacion,
                       ult.EstadoGeneral, ult.Observaciones, ult.TotalFotos
                FROM Equipo e
                OUTER APPLY (
                    SELECT TOP 1
                           i.EstadoGeneral,
                           i.Observaciones,
                           (SELECT COUNT(*) FROM Evidencia ev WHERE ev.IdInspeccion = i.IdInspeccion) AS TotalFotos
                    FROM Inspeccion i
                    INNER JOIN OrdenTrabajo o ON i.IdOrden = o.IdOrden
                    WHERE o.IdEquipo = e.IdEquipo
                    ORDER BY i.FechaHoraReal DESC
                ) ult
                WHERE e.IdCliente = @IdCliente
                ORDER BY e.CodigoSerie ASC;";

            int total = 0, malos = 0, regulares = 0, buenos = 0, sinInsp = 0;
            var alertas = new List<string>();
            var sinFoto = new List<string>();

            await using (var cmdEq = new SqlCommand(sqlEquipos, _conexion))
            {
                cmdEq.Parameters.AddWithValue("@IdCliente", idCliente);
                await using var r = await cmdEq.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    total++;
                    var cod = r.GetString(1);
                    var tip = r.GetString(2);
                    var ubi = r.IsDBNull(3) ? "Sin ubicación" : r.GetString(3);
                    var estado = r.IsDBNull(4) ? null : r.GetString(4);
                    var obs = r.IsDBNull(5) ? "Sin observación" : r.GetString(5);
                    var fotos = r.IsDBNull(6) ? 0 : r.GetInt32(6);

                    if (estado is null)
                    {
                        sinInsp++;
                    }
                    else if (estado == "Malo")
                    {
                        malos++;
                        alertas.Add($"• {cod} ({tip} — {ubi}): {obs}");
                    }
                    else if (estado == "Regular")
                    {
                        regulares++;
                    }
                    else if (estado == "Bien")
                    {
                        buenos++;
                    }

                    if (estado is "Malo" or "Regular" && fotos == 0)
                    {
                        sinFoto.Add($"• {cod} ({estado}) — {ubi}");
                    }
                }
            }

            var mensaje = $"🏢 Semáforo de activos — {razonSocial}\n" +
                          $"• Total de equipos: {total}\n" +
                          $"• 🔴 Malo: {malos}\n" +
                          $"• 🟡 Regular: {regulares}\n" +
                          $"• 🟢 Bien: {buenos}\n" +
                          $"• ⚪ Sin inspección: {sinInsp}";

            if (alertas.Count > 0)
            {
                mensaje += "\n\n🚨 Equipos críticos en estado Malo:\n" + string.Join("\n", alertas);
            }

            if (sinFoto.Count > 0)
            {
                mensaje += "\n\n📷 Inspecciones Malo/Regular sin foto adjunta:\n" + string.Join("\n", sinFoto);
            }

            return Ok(new { respuesta = mensaje });
        }

        // 6. GET /api/watson/briefing-diario
        [HttpGet("briefing-diario")]
        public async Task<IActionResult> ObtenerBriefingDiario()
        {
            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            const string sqlOrdenes = @"
                SELECT
                    ISNULL(SUM(CASE WHEN Estado = N'Pendiente'  THEN 1 ELSE 0 END), 0),
                    ISNULL(SUM(CASE WHEN Estado = N'En proceso' THEN 1 ELSE 0 END), 0),
                    ISNULL(SUM(CASE WHEN Estado = N'Completada' THEN 1 ELSE 0 END), 0)
                FROM OrdenTrabajo;";

            int pend = 0, proc = 0, comp = 0;
            await using (var cmdOrd = new SqlCommand(sqlOrdenes, _conexion))
            {
                await using var r = await cmdOrd.ExecuteReaderAsync();
                if (await r.ReadAsync())
                {
                    pend = r.GetInt32(0);
                    proc = r.GetInt32(1);
                    comp = r.GetInt32(2);
                }
            }

            const string sqlLibres = @"
                SELECT t.IdTecnico, t.Nombre, t.Especialidad
                FROM Tecnico t
                WHERE NOT EXISTS (
                    SELECT 1 FROM OrdenTrabajo o
                    WHERE o.IdTecnico = t.IdTecnico
                      AND o.Estado IN (N'Pendiente', N'En proceso')
                )
                ORDER BY t.Nombre ASC;";

            var libres = new List<string>();
            await using (var cmdLib = new SqlCommand(sqlLibres, _conexion))
            {
                await using var r = await cmdLib.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    var idTec = r.GetInt32(0);
                    var nom = r.GetString(1);
                    var esp = r.IsDBNull(2) ? "General" : r.GetString(2);
                    libres.Add($"• {nom} [ID: {idTec}] ({esp})");
                }
            }

            const string sqlCriticos = @"
                SELECT TOP 3 e.CodigoSerie, e.Tipo, c.RazonSocial, i.Observaciones
                FROM Inspeccion i
                INNER JOIN OrdenTrabajo o ON i.IdOrden = o.IdOrden
                INNER JOIN Equipo e ON o.IdEquipo = e.IdEquipo
                INNER JOIN Cliente c ON e.IdCliente = c.IdCliente
                WHERE i.EstadoGeneral = N'Malo'
                ORDER BY i.FechaHoraReal DESC;";

            var criticos = new List<string>();
            await using (var cmdCri = new SqlCommand(sqlCriticos, _conexion))
            {
                await using var r = await cmdCri.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    var cod = r.GetString(0);
                    var tip = r.GetString(1);
                    var cli = r.GetString(2);
                    var obs = r.IsDBNull(3) ? "Sin detalle" : r.GetString(3);
                    criticos.Add($"• {cod} ({tip} — {cli}): {obs}");
                }
            }

            var mensaje = "📌 Briefing operativo del día — ElevaTech\n\n" +
                          $"📊 Órdenes: {pend} Pendientes | {proc} En proceso | {comp} Completadas\n\n" +
                          $"👨‍🔧 Técnicos disponibles ({libres.Count}):\n" +
                          (libres.Count > 0 ? string.Join("\n", libres) : "• Ninguno sin carga activa") + "\n\n" +
                          $"🚨 Últimas alertas críticas ({criticos.Count}):\n" +
                          (criticos.Count > 0 ? string.Join("\n", criticos) : "• Sin alertas críticas recientes");

            return Ok(new { respuesta = mensaje });
        }

        public record CrearOrdenCorrectivaRequest(
            string CodigoSerie,
            int IdTecnico,
            bool ConfirmadoPorSupervisor
        );

        // 7. POST /api/watson/ordenes-correctivas
        [HttpPost("ordenes-correctivas")]
        public async Task<IActionResult> CrearOrdenCorrectiva([FromBody] CrearOrdenCorrectivaRequest request)
        {
            if (!request.ConfirmadoPorSupervisor)
            {
                return BadRequest(new
                {
                    respuesta = "⚠️ Acción detenida: se requiere confirmación explícita del supervisor antes de registrar la orden correctiva."
                });
            }

            if (_conexion.State != System.Data.ConnectionState.Open)
                await _conexion.OpenAsync();

            var codigo = request.CodigoSerie.Trim().ToUpper();
            const string sqlEquipo = @"
                SELECT TOP 1 IdEquipo, CodigoSerie, Tipo
                FROM Equipo
                WHERE UPPER(LTRIM(RTRIM(CodigoSerie))) = @Codigo;";

            int idEquipo = 0;
            string serieReal = "", tipoEquipo = "";

            await using (var cmdEq = new SqlCommand(sqlEquipo, _conexion))
            {
                cmdEq.Parameters.AddWithValue("@Codigo", codigo);
                await using var r = await cmdEq.ExecuteReaderAsync();
                if (!await r.ReadAsync())
                {
                    return Ok(new { respuesta = $"⚠️ No se encontró el equipo con código '{codigo}'." });
                }
                idEquipo = r.GetInt32(0);
                serieReal = r.GetString(1);
                tipoEquipo = r.GetString(2);
            }

            const string sqlTecnico = @"
                SELECT TOP 1 Nombre
                FROM Tecnico
                WHERE IdTecnico = @IdTecnico;";

            string? nombreTecnico;
            await using (var cmdTec = new SqlCommand(sqlTecnico, _conexion))
            {
                cmdTec.Parameters.AddWithValue("@IdTecnico", request.IdTecnico);
                nombreTecnico = await cmdTec.ExecuteScalarAsync() as string;
            }

            if (string.IsNullOrWhiteSpace(nombreTecnico))
            {
                return Ok(new { respuesta = $"⚠️ No se encontró el técnico con IdTecnico {request.IdTecnico}." });
            }

            const string sqlInsert = @"
                INSERT INTO OrdenTrabajo (IdEquipo, IdTecnico, FechaProgramada, Estado)
                VALUES (@IdEquipo, @IdTecnico, GETDATE(), N'Pendiente');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            int nuevoId;
            await using (var cmdIns = new SqlCommand(sqlInsert, _conexion))
            {
                cmdIns.Parameters.AddWithValue("@IdEquipo", idEquipo);
                cmdIns.Parameters.AddWithValue("@IdTecnico", request.IdTecnico);
                nuevoId = Convert.ToInt32(await cmdIns.ExecuteScalarAsync());
            }

            return Ok(new
            {
                respuesta = $"✅ Orden de trabajo correctiva #{nuevoId} creada en estado Pendiente para el equipo {serieReal} ({tipoEquipo}), asignada a {nombreTecnico}."
            });
        }
    }
}