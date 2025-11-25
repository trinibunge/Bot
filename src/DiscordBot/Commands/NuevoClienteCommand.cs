using System;
using System.Linq;
using System.Threading.Tasks;
using Discord.Commands;
using Library.CRMFacade;
using Library.Dominio;

namespace Ucu.Poo.DiscordBot.Commands
{
    /// <summary>
    /// Comando para crear un cliente en el CRM desde Discord.
    /// <para>
    /// Uso: !nuevoCliente nombre apellido telefono correo [genero] [fechaNacimiento]
    /// </para>
    /// <para>
    /// Este comando delega la creación a la fachada <see cref="CRMFacade.CRMFacade"/>.
    /// Intenta recuperar el Id del cliente recién creado buscando por teléfono o correo
    /// y lo devuelve en el canal. Si no logra recuperar el Id, informa que el cliente fue creado.
    /// </para>
    /// </summary>
    public class NuevoClienteCommand : ModuleBase<SocketCommandContext>
    {
        private readonly CRMFacade _facade = CRMFacade.Instance;

        /// <summary>
        /// Ejecuta el comando !nuevoCliente que crea un cliente en el CRM.
        /// </summary>
        /// <param name="nombre">Nombre del cliente (obligatorio).</param>
        /// <param name="apellido">Apellido del cliente (obligatorio).</param>
        /// <param name="telefono">Teléfono del cliente (obligatorio).</param>
        /// <param name="correo">Correo del cliente (obligatorio).</param>
        /// <param name="genero">Género del cliente (opcional).</param>
        /// <param name="fechaNacimiento">
        /// Fecha de nacimiento del cliente (opcional). Formatos aceptados: yyyy-MM-dd o dd/MM/yyyy.
        /// Si se omite se usará la fecha actual.
        /// </param>
        /// <returns>Tarea asincrónica que completa la respuesta en el canal de Discord.</returns>
        /// <exception cref="ArgumentException">Se lanza si alguno de los parámetros obligatorios está vacío.</exception>
        [Command("nuevoCliente")]
        [Summary("Crea un cliente: !nuevoCliente nombre apellido telefono correo [genero] [fechaNacimiento]")]
        public async Task ExecuteAsync(string nombre, string apellido, string telefono, string correo, string genero = "", string fechaNacimiento = null)
        {
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("Debe proveer nombre, apellido, telefono y correo.");
            }

            DateTime fechaNac = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(fechaNacimiento))
            {
                if (!DateTime.TryParse(fechaNacimiento, out fechaNac))
                {
                    await ReplyAsync("Fecha inválida. Usa formato yyyy-MM-dd o dd/MM/yyyy.");
                    return;
                }
            }

            try
            {
                // Llamada a la fachada para crear el cliente.
                // Asumimos la firma CrearCliente(...) puede ser void; por eso no dependemos de un valor retornado.
                _facade.CrearCliente(nombre, apellido, telefono, correo, genero, fechaNac);

                // Intentar recuperar el cliente por teléfono o correo para obtener su Id.
                var creado = _facade.BuscarClientes(telefono: telefono, correo: correo).FirstOrDefault()
                             ?? _facade.ListarTodosLosClientes().FirstOrDefault(c => c.Correo == correo || c.Telefono == telefono);

                if (creado != null && creado.Id != Guid.Empty)
                {
                    await ReplyAsync($"Cliente creado: {creado.Nombre} {creado.Apellido} (id: {creado.Id})");
                }
                else
                {
                    await ReplyAsync($"Cliente creado: {nombre} {apellido} (no se pudo recuperar el id inmediatamente).");
                }
            }
            catch (Exception ex)
            {
                await ReplyAsync($"Error creando cliente: {ex.Message}");
            }
        }
    }
}