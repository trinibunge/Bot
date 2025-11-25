// csharp
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Etiquetas
{
    /// <summary>
    /// Comando: !crearEtiqueta etiqueta
    /// Crea una etiqueta en el catálogo del CRM.
    /// </summary>
    public class CrearEtiquetaCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("crearEtiqueta")]
        [Summary("Crea una etiqueta: !crearEtiqueta etiqueta")]
        public async Task ExecuteAsync([Remainder] string etiqueta)
        {
            if (string.IsNullOrWhiteSpace(etiqueta))
            {
                await ReplyAsync("Debes indicar el nombre de la etiqueta.");
                return;
            }

            _facade.DefinirEtiqueta(etiqueta.Trim());
            await ReplyAsync($" Etiqueta '{etiqueta.Trim()}' creada.");
        }
    }
}