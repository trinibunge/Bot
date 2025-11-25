using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands.Clientes
{
    /// <summary>
    /// Comando: !modfInfo id atributo nuevoValor
    /// Modifica atributos de un cliente (telefono, correo, genero, fechaNacimiento).
    /// </summary>
    public class ModfInfoCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("modfInfo")]
        [Summary("Modifica un atributo: !modfInfo id atributo nuevoValor")]
        public async Task ExecuteAsync(string idStr, string atributo, [Remainder] string nuevoValor)
        {
            Guid clienteId;
            if (!Guid.TryParse(idStr, out clienteId))
            {
                await ReplyAsync("Id inválido (debe ser GUID).");
                return;
            }

            var cliente = _facade.ListarTodosLosClientes().FirstOrDefault(c => c.Id == clienteId);
            if (cliente == null)
            {
                await ReplyAsync("Cliente no encontrado.");
                return;
            }

            atributo = (atributo ?? "").ToLowerInvariant();
            switch (atributo)
            {
                case "telefono":
                    _facade.ModificarContacto(clienteId, nuevoValor, cliente.Correo);
                    await ReplyAsync("Teléfono actualizado.");
                    break;
                case "correo":
                    _facade.ModificarContacto(clienteId, cliente.Telefono, nuevoValor);
                    await ReplyAsync("Correo actualizado.");
                    break;
                case "genero":
                    _facade.AgregarDatosPersonales(clienteId, nuevoValor, cliente.FechaNacimiento);
                    await ReplyAsync("Género actualizado.");
                    break;
                case "fechanacimiento":
                case "fecha":
                    DateTime fecha;
                    if (!DateTime.TryParse(nuevoValor, out fecha))
                    {
                        await ReplyAsync("Fecha inválida. Usa yyyy-MM-dd o dd/MM/yyyy.");
                        return;
                    }
                    _facade.AgregarDatosPersonales(clienteId, cliente.Genero, fecha);
                    await ReplyAsync("Fecha de nacimiento actualizada.");
                    break;
                default:
                    await ReplyAsync("Atributo no soportado. Soportados: telefono, correo, genero, fechaNacimiento.");
                    break;
            }
        }
    }
}
