using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;
using System.Collections.Generic;

namespace Ucu.Poo.DiscordBot.Commands.Clientes
{
    /// <summary>
    /// Comando: !buscarCliente atributo busqueda
    /// Busca clientes por nombre|apellido|telefono|correo.
    /// </summary>
    public class BuscarClienteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("buscarCliente")]
        [Summary("Busca clientes: !buscarCliente atributo busqueda")]
        public async Task ExecuteAsync(string atributo, [Remainder] string busqueda)
        {
            var key = (atributo ?? "").ToLowerInvariant();
            IEnumerable<Cliente> resultados;

            switch (key)
            {
                case "nombre":
                    resultados = _facade.BuscarClientes(nombre: busqueda);
                    break;
                case "apellido":
                    resultados = _facade.BuscarClientes(apellido: busqueda);
                    break;
                case "telefono":
                    resultados = _facade.BuscarClientes(telefono: busqueda);
                    break;
                case "correo":
                    resultados = _facade.BuscarClientes(correo: busqueda);
                    break;
                default:
                    resultados = Enumerable.Empty<Cliente>();
                    break;
            }

            var list = resultados.ToList();
            if (!list.Any())
            {
                await ReplyAsync("No se encontraron clientes.");
                return;
            }

            var text = string.Join("\n", list.Select(c => $"{c.Id} - {c.Nombre} {c.Apellido} ({c.Telefono}) - {c.Correo}"));
            await ReplyAsync($"Resultados:\n{text}");
        }
    }
}