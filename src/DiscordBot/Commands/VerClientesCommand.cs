using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Clientes
{
    /// <summary>
    /// Comando: !verClientes
    /// Lista todos los clientes registrados.
    /// </summary>
    public class VerClientesCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("verClientes")]
        [Summary("Lista todos los clientes: !verClientes")]
        public async Task ExecuteAsync()
        {
            var clientes = _facade.ListarTodosLosClientes().ToList();
            if (!clientes.Any())
            {
                await ReplyAsync("No hay clientes registrados.");
                return;
            }

            var text = string.Join("\n", clientes.Select(c => $"{c.Id} - {c.Nombre} {c.Apellido} ({c.Telefono})"));
            await ReplyAsync($"Clientes:\n{text}");
        }
    }
}