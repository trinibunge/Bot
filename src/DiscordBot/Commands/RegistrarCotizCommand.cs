using System;
using System.Globalization;
using System.Threading.Tasks;
using Discord;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Ventas
{
    /// <summary>
    /// Comando: !registrarCotiz clienteId fecha precio [usuarioId]
    /// Registra una cotización para un cliente.
    /// </summary>
    public class RegistrarCotizCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarCotiz")]
        [Summary("Registra una cotización: !registrarCotiz clienteId fecha precio [usuarioId]")]
        public async Task ExecuteAsync(string clienteIdStr, string fechaStr, string precioStr, string usuarioIdStr = null)
        {
            Guid clienteId;
            if (!Guid.TryParse(clienteIdStr, out clienteId))
            {
                await ReplyAsync("clienteId inválido (GUID).");
                return;
            }

            DateTime fecha;
            if (!DateTime.TryParse(fechaStr, out fecha))
            {
                await ReplyAsync("Fecha inválida.");
                return;
            }

            decimal precio;
            if (!decimal.TryParse(precioStr, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out precio))
            {
                await ReplyAsync("Precio inválido.");
                return;
            }

            // Convertir decimal a double si la API del facade espera double
            _facade.RegistrarCotizacion(clienteId, fecha, "Cotización", (double)precio);

            var embed = new EmbedBuilder()
                .WithTitle("Cotización registrada")
                .WithColor(Color.Red)
                .WithDescription($" Cotización registrada para {clienteId}:\nPrecio: **{precio.ToString(CultureInfo.InvariantCulture)}**")
                .WithTimestamp(DateTimeOffset.Now)
                .Build();

            await ReplyAsync(embed: embed);
        }
    }
}
