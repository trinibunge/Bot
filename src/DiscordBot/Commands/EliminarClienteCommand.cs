// csharp
using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Clientes
{
    /// <summary>
    /// Comando: !eliminarCliente id
    /// Elimina un cliente y sus relaciones.
    /// </summary>
    public class EliminarClienteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("eliminarCliente")]
        [Summary("Elimina un cliente: !eliminarCliente id")]
        public async Task ExecuteAsync(string idStr)
        {
            Guid clienteId;
            if (!Guid.TryParse(idStr, out clienteId))
            {
                await ReplyAsync("Id inválido (debe ser GUID).");
                return;
            }

            _facade.EliminarCliente(clienteId);
            await ReplyAsync($" Cliente {clienteId} eliminado.");
        }
    }
}