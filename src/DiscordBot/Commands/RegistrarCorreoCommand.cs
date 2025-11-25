using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands.Interacciones
{
    /// <summary>
    /// Comando: !registrarCorreo clienteId asunto from to direccion(entrante|saliente) [fecha]
    /// Registra un correo asociado a un cliente.
    /// </summary>
    public class RegistrarCorreoCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarCorreo")]
        [Summary("Registra un correo: !registrarCorreo clienteId asunto from to direccion [fecha]")]
        public async Task ExecuteAsync(string clienteIdStr, string asunto, string from, string to, string direccionStr, string fechaStr = null)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            var direccion = direccionStr.ToLowerInvariant().StartsWith("s") ? DireccionInteraccion.Saliente : DireccionInteraccion.Entrante;
            DateTime fecha = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(fechaStr) && !DateTime.TryParse(fechaStr, out fecha))
            {
                await ReplyAsync("Fecha inválida.");
                return;
            }

            _facade.RegistrarCorreo(clienteId, fecha, asunto, from, to, direccion);
            await ReplyAsync($" Correo registrado para {clienteId} (asunto: {asunto}).");
        }
    }
}