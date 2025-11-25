using System;
using System.Globalization;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Reportes
{
    /// <summary>
    /// Comando: !totalVentas usuarioId fechaInicio fechaFin
    /// Devuelve la suma de ventas en el periodo (usuarioId opcional).
    /// </summary>
    public class TotalVentasCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("totalVentas")]
        [Summary("Devuelve total de ventas: !totalVentas usuarioId fechaInicio fechaFin")]
        public async Task ExecuteAsync(string usuarioIdStr, string desdeStr, string hastaStr)
        {
            DateTime desde;
            if (!DateTime.TryParse(desdeStr, out desde))
            {
                await ReplyAsync("fechaInicio inválida.");
                return;
            }

            DateTime hasta;
            if (!DateTime.TryParse(hastaStr, out hasta))
            {
                await ReplyAsync("fechaFin inválida.");
                return;
            }

            var total = _facade.TotalVentasPeriodo(desde, hasta);
            await ReplyAsync(string.Format(" Total de ventas entre {0:yyyy-MM-dd} y {1:yyyy-MM-dd}: {2}",
                desde, hasta, total.ToString(CultureInfo.InvariantCulture)));
        }
    }
}