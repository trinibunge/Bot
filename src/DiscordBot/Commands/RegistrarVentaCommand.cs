using System;
using System.Globalization;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;

namespace Ucu.Poo.DiscordBot.Commands.Ventas
{
    /// <summary>
    /// Comando: !registrarVenta clienteId producto fecha precio [usuarioId]
    /// Registra una venta para un cliente.
    /// </summary>
    public class RegistrarVentaCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        [Command("registrarVenta")]
        [Summary("Registra una venta: !registrarVenta clienteId producto fecha precio [usuarioId]")]
        public async Task ExecuteAsync(string clienteIdStr, string producto, string fechaStr, string precioStr, string usuarioIdStr = null)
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

            _facade.RegistrarVenta(clienteId, fecha, producto, producto, precio);
            await ReplyAsync($"Venta registrada para {clienteId}: {producto} - {precio.ToString(CultureInfo.InvariantCulture)}");
        }
    }
}