// csharp
using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands.Interacciones
{
    /// <summary>
    /// Comando: !registrarMensaje clienteId tema medio direccion(entrante|saliente) [fecha]
    /// Registra un mensaje (WhatsApp/SMS/etc.) asociado a un cliente.
    /// </summary>
    public class RegistrarMensajeCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarMensaje")]
        [Summary("Registra un mensaje: !registrarMensaje clienteId tema medio direccion [fecha]")]
        public async Task ExecuteAsync(string clienteIdStr, string tema, string medio, string direccionStr, string fechaStr = null)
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

            _facade.RegistrarMensaje(clienteId, fecha, tema, medio, direccion);
            await ReplyAsync($"Mensaje registrado para {clienteId} (tema: {tema}).");
        }
    }
}