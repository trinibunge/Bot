using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Interacciones
{
    /// <summary>
    /// Comando: !agregarNota interaccionId texto...
    /// Agrega una nota a una interacción existente.
    /// </summary>
    public class AgregarNotaCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("agregarNota")]
        [Summary("Agrega una nota: !agregarNota interaccionId texto...")]
        public async Task ExecuteAsync(string interaccionIdStr, [Remainder] string texto)
        {
            Guid interaccionId;
            if (!Guid.TryParse(interaccionIdStr, out interaccionId))
            {
                await ReplyAsync("interaccionId inválido (GUID).");
                return;
            }

            _facade.AgregarNotaAInteraccion(interaccionId, texto?.Trim() ?? string.Empty);
            await ReplyAsync($"Nota agregada a la interacción {interaccionId}.");
        }
    }
}