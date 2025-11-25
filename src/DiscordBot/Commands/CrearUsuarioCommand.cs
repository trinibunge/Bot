// csharp
using System;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Usuarios
{
    /// <summary>
    /// Comando: !crearUsuario nombre adminId
    /// Crea un usuario administrador/vendedor básico (ajustar según la fachada).
    /// Requiere permisos: quien ejecuta debería ser admin (validación no incluida aquí).
    /// </summary>
    public class CrearUsuarioCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("crearUsuario")]
        [Summary("Crea un usuario: !crearUsuario nombre adminId")]
        public async Task ExecuteAsync(string nombre, string adminIdStr = null)
        {
            try
            {
                var id = _facade.CrearAdministradorInicial(nombre);
                await ReplyAsync(string.Format("👤 Usuario creado con id: {0}", id));
            }
            catch (Exception ex)
            {
                await ReplyAsync(string.Format("Error creando usuario: {0}", ex.Message));
            }
        }
    }
}