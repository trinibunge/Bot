using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Interacciones
{
    /// <summary>
    /// Comando: !registrarReunion clienteId tema fecha lugar
    /// Registra una reunión asociada a un cliente.
    /// </summary>
    public class RegistrarReunionCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarReunion")]
        [Summary("Registra una reunión: !registrarReunion clienteId tema fecha lugar")]
        public async Task ExecuteAsync(string clienteIdStr, string tema, string fechaStr, [Remainder] string lugar)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            DateTime fecha;
            if (!DateTime.TryParse(fechaStr, out fecha))
            {
                await ReplyAsync("Fecha inválida.");
                return;
            }

            _facade.RegistrarReunion(clienteId, fecha, tema, lugar);
            await ReplyAsync($" Reunión registrada para {clienteId} (tema: {tema}, lugar: {lugar}).");
        }
    }
}