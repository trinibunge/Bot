// csharp
using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Usuarios
{
    /// <summary>
    /// Comando: !eliminarUsuario usuarioId adminId
    /// Elimina un usuario (requiere admin).
    /// </summary>
    public class EliminarUsuarioCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("eliminarUsuario")]
        [Summary("Elimina un usuario: !eliminarUsuario usuarioId adminId")]
        public async Task ExecuteAsync(string usuarioIdStr, string adminIdStr)
        {
            Guid usuarioId;
            if (!Guid.TryParse(usuarioIdStr, out usuarioId))
            {
                await ReplyAsync("usuarioId inválido (GUID).");
                return;
            }

            Guid adminId = Guid.Empty;
            Guid a;
            if (!string.IsNullOrWhiteSpace(adminIdStr) && Guid.TryParse(adminIdStr, out a)) adminId = a;

            _facade.EliminarUsuario(usuarioId, adminId);
            await ReplyAsync(string.Format("Usuario {0} eliminado.", usuarioId));
        }
    }
}