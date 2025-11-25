using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Reportes
{
    /// <summary>
    /// Comando: !clienteAusente [dias]
    /// Lista clientes sin interacción desde hace N días (por defecto 30).
    /// </summary>
    public class ClienteAusenteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("clienteAusente")]
        [Summary("Lista clientes sin interacción desde N días: !clienteAusente [dias]")]
        public async Task ExecuteAsync(string diasStr = null)
        {
            int dias = 30;
            int d;
            if (!string.IsNullOrWhiteSpace(diasStr) && int.TryParse(diasStr, out d)) dias = d;
            var umbral = DateTime.UtcNow.AddDays(-dias);

            var clientes = _facade.ListarTodosLosClientes()
                .Where(c => !_facade.ObtenerInteraccionesCliente(c.Id).Any(i => i.Fecha > umbral))
                .ToList();

            if (!clientes.Any())
            {
                await ReplyAsync("No hay clientes ausentes en el periodo solicitado.");
                return;
            }

            var lines = clientes.Select(c => string.Format("{0} - {1} {2}", c.Id, c.Nombre, c.Apellido)).ToList();
            var text = string.Join("\n", lines);
            await ReplyAsync(string.Format("Clientes sin interacción desde hace {0} días:\n{1}", dias, text));
        }
    }
}