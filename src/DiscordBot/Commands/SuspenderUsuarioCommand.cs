using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Usuarios
{
    /// <summary>
    /// Comando: !suspenderUsuario usuarioId adminId
    /// Suspende un usuario (requiere admin).
    /// </summary>
    public class SuspenderUsuarioCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("suspenderUsuario")]
        [Summary("Suspende un usuario: !suspenderUsuario usuarioId adminId")]
        public async Task ExecuteAsync(string usuarioIdStr, string adminIdStr)
        {
            Guid usuarioId;
            if (!Guid.TryParse(usuarioIdStr, out usuarioId))
            {
                await ReplyAsync("usuarioId inválido (GUID).");
                return;
            }

            Guid adminId = Guid.Empty;
            Guid adminParsed;
            if (!string.IsNullOrWhiteSpace(adminIdStr) && Guid.TryParse(adminIdStr, out adminParsed))
            {
                adminId = adminParsed;
            }

            _facade.SuspenderUsuario(usuarioId, adminId);
            await ReplyAsync(string.Format(" Usuario {0} suspendido.", usuarioId));
        }
    }
}