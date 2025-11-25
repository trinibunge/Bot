using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Interacciones
{
    /// <summary>
    /// Comando: !registrarLlamada clienteId tema duracionMinutos entrante(true|false) [fecha]
    /// Registra una llamada asociada a un cliente.
    /// </summary>
    public class RegistrarLlamadaCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarLlamada")]
        [Summary("Registra una llamada: !registrarLlamada clienteId tema duracionMinutos entrante [fecha]")]
        public async Task ExecuteAsync(string clienteIdStr, string tema, string duracionMinStr = "5", string entranteStr = "true", string fechaStr = null)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            int minutos;
            if (!int.TryParse(duracionMinStr, out minutos)) minutos = 5;

            bool entrante;
            if (!bool.TryParse(entranteStr, out entrante)) entrante = true;

            DateTime fecha = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(fechaStr) && !DateTime.TryParse(fechaStr, out fecha))
            {
                await ReplyAsync("Fecha inválida.");
                return;
            }

            _facade.RegistrarLlamada(clienteId, fecha, tema, TimeSpan.FromMinutes(minutos), entrante);
            await ReplyAsync($"Llamada registrada para {clienteId} (tema: {tema}).");
        }
    }
}