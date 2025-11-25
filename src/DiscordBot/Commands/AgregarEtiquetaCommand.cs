using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Etiquetas
{
    /// <summary>
    /// Comando: !agregarEtiqueta clienteId etiqueta [usuarioId]
    /// Asigna una etiqueta a un cliente.
    /// </summary>
    public class AgregarEtiquetaCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("agregarEtiqueta")]
        [Summary("Asigna etiqueta a cliente: !agregarEtiqueta clienteId etiqueta [usuarioId]")]
        public async Task ExecuteAsync(string clienteIdStr, string etiqueta, string usuarioIdStr = null)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            if (string.IsNullOrWhiteSpace(etiqueta))
            {
                await ReplyAsync("Debes indicar el nombre de la etiqueta.");
                return;
            }

            _facade.AgregarEtiquetaACliente(clienteId, etiqueta.Trim());
            await ReplyAsync($"Etiqueta '{etiqueta.Trim()}' agregada al cliente {clienteId}.");
        }
    }
}