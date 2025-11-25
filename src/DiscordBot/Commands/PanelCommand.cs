using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Reportes
{
    public class PanelCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("panel")]
        [Summary("Muestra un panel resumen: !panel usuarioId")]
        public async Task ExecuteAsync(string usuarioIdStr = null)
        {
            object dashboardObj = _facade.ObtenerDashboard();

            int totalClientes = 0;
            IEnumerable interaccionesEnum = null;
            IEnumerable reunionesEnum = null;

            if (dashboardObj != null)
            {
                var dType = dashboardObj.GetType();

                // TotalClientes o Item1
                var totalProp = dType.GetProperty("TotalClientes") ?? dType.GetProperty("Item1");
                if (totalProp != null)
                {
                    var totalVal = totalProp.GetValue(dashboardObj);
                    if (totalVal != null)
                    {
                        try { totalClientes = Convert.ToInt32(totalVal); } catch { totalClientes = 0; }
                    }
                }

                // InteraccionesRecientes o Item2
                var interProp = dType.GetProperty("InteraccionesRecientes") ?? dType.GetProperty("Item2");
                interaccionesEnum = interProp?.GetValue(dashboardObj) as IEnumerable;

                // ReunionesProximas o Item3
                var reunionesProp = dType.GetProperty("ReunionesProximas") ?? dType.GetProperty("Item3");
                reunionesEnum = reunionesProp?.GetValue(dashboardObj) as IEnumerable;
            }

            var interRecientesList = new List<string>();
            if (interaccionesEnum != null)
            {
                int count = 0;
                foreach (var it in interaccionesEnum)
                {
                    if (count++ >= 10) break;
                    var t = it.GetType();
                    var fechaVal = t.GetProperty("Fecha")?.GetValue(it);
                    string fechaStr;
                    if (fechaVal != null && fechaVal is DateTime)
                    {
                        var dt = (DateTime)fechaVal;
                        fechaStr = dt.ToString("s");
                    }
                    else
                    {
                        fechaStr = fechaVal?.ToString() ?? "N/A";
                    }
                    var tema = t.GetProperty("Tema")?.GetValue(it)?.ToString() ?? "N/A";
                    interRecientesList.Add(string.Format("{0} - {1} - {2}", fechaStr, t.Name, tema));
                }
            }

            var reunionesList = new List<string>();
            if (reunionesEnum != null)
            {
                int count = 0;
                foreach (var r in reunionesEnum)
                {
                    if (count++ >= 10) break;
                    var t = r.GetType();
                    var fechaVal = t.GetProperty("Fecha")?.GetValue(r);
                    string fechaStr;
                    if (fechaVal != null && fechaVal is DateTime)
                    {
                        var dt = (DateTime)fechaVal;
                        fechaStr = dt.ToString("s");
                    }
                    else
                    {
                        fechaStr = fechaVal?.ToString() ?? "N/A";
                    }
                    var lugar = t.GetProperty("Lugar")?.GetValue(r)?.ToString() ?? "N/A";
                    var tema = t.GetProperty("Tema")?.GetValue(r)?.ToString() ?? "N/A";
                    reunionesList.Add(string.Format("{0} - {1} - {2}", fechaStr, lugar, tema));
                }
            }

            var text = string.Format(
                "Panel\nClientes totales: {0}\n\nInteracciones recientes:\n{1}\n\nReuniones próximas:\n{2}",
                totalClientes,
                interRecientesList.Any() ? string.Join("\n", interRecientesList) : "N/A",
                reunionesList.Any() ? string.Join("\n", reunionesList) : "N/A"
            );

            await ReplyAsync(text);
        }
    }
}
