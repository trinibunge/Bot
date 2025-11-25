// csharp
using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands.Reportes
{
    /// <summary>
    /// Comando: !interaccionCliente clienteId [tipo] [desde] [hasta]
    /// Lista interacciones de un cliente con filtros opcionales.
    /// </summary>
    public class InteraccionClienteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("interaccionCliente")]
        [Summary("Lista interacciones: !interaccionCliente clienteId [tipo] [desde] [hasta]")]
        public async Task ExecuteAsync(string clienteIdStr, string tipo = null, string desdeStr = null, string hastaStr = null)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            Type tipoType = null;
            if (!string.IsNullOrWhiteSpace(tipo))
            {
                var t = tipo.ToLowerInvariant();
                if (t == "llamada") tipoType = typeof(Llamada);
                else if (t == "reunion") tipoType = typeof(Reunion);
                else if (t == "mensaje") tipoType = typeof(Mensaje);
                else if (t == "correo") tipoType = typeof(Correo);
                else tipoType = null;
            }

            DateTime? desde = null;
            DateTime? hasta = null;
            DateTime tmp;
            if (!string.IsNullOrWhiteSpace(desdeStr) && DateTime.TryParse(desdeStr, out tmp)) desde = tmp;
            if (!string.IsNullOrWhiteSpace(hastaStr) && DateTime.TryParse(hastaStr, out tmp)) hasta = tmp;

            var inter = _facade.ObtenerInteraccionesCliente(clienteId, desde, hasta, tipoType).ToList();
            if (!inter.Any())
            {
                await ReplyAsync("No hay interacciones para el criterio dado.");
                return;
            }

            var lines = inter.Select(i => string.Format("{0} - {1} - {2} - {3}", i.Id, i.GetType().Name, i.Fecha.ToString("s"), i.Tema));
            var text = string.Join("\n", lines);
            await ReplyAsync("Interacciones:\n" + text);
        }
    }
}
