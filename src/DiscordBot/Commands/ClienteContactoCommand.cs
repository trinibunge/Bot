// csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands.Reportes
{
    /// <summary>
    /// Comando: !clienteContacto [dias]
    /// Lista clientes que contactaron (entrante) y están sin respuesta desde N días (por defecto 2).
    /// </summary>
    public class ClienteContactoCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("clienteContacto")]
        [Summary("Lista clientes que contactaron y están sin respuesta: !clienteContacto [dias]")]
        public async Task ExecuteAsync(string diasStr = null)
        {
            int dias = 2;
            int d;
            if (!string.IsNullOrWhiteSpace(diasStr) && int.TryParse(diasStr, out d)) dias = d;
            var umbral = DateTime.UtcNow.AddDays(-dias);

            var clientes = _facade.ListarTodosLosClientes()
                .Where(c =>
                {
                    var interacciones = _facade.ObtenerInteraccionesCliente(c.Id).OrderByDescending(i => i.Fecha).ToList();
                    var ultimaEntrante = interacciones.FirstOrDefault(i => i.Direccion == DireccionInteraccion.Entrante);
                    if (ultimaEntrante == null) return false;
                    return !interacciones.Any(i => i.Direccion == DireccionInteraccion.Saliente && i.Fecha > ultimaEntrante.Fecha) && ultimaEntrante.Fecha <= umbral;
                }).ToList();

            if (!clientes.Any()) { await ReplyAsync("No hay clientes que hayan contactado y estén sin respuesta en el periodo dado."); return; }

            var lines = clientes.Select(c => string.Format("{0} - {1} {2}", c.Id, c.Nombre, c.Apellido)).ToList();
            var text = string.Join("\n", lines);
            await ReplyAsync(string.Format("Clientes que contactaron y están sin respuesta desde hace {0} días:\n{1}", dias, text));
        }
    }
}