// csharp
using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Asignaciones
{
    /// <summary>
    /// Comando: !asignarCliente clienteId vendedorId
    /// Asigna un cliente a un vendedor (requiere admin).
    /// </summary>
    public class AsignarClienteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("asignarCliente")]
        [Summary("Asigna un cliente a un vendedor: !asignarCliente clienteId vendedorId")]
        public async Task ExecuteAsync(string clienteIdStr, string vendedorIdStr)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            Guid vendedorId;
            if (!Guid.TryParse(vendedorIdStr, out vendedorId))
            {
                await ReplyAsync("vendedorId inválido (GUID).");
                return;
            }

            var adminId = Guid.Empty; // ajustar si se requiere pasar adminId
            _facade.AsignarClienteAGestor(clienteId, vendedorId, adminId);
            await ReplyAsync(string.Format(" Cliente {0} asignado al vendedor {1}.", clienteId, vendedorId));
        }
    }
}