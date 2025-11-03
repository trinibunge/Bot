<img alt="UCU" src="https://www.ucu.edu.uy/plantillas/images/logo_ucu.svg"
width="150"/>

# Universidad Católica del Uruguay

## Facultad de Ingeniería y Tecnologías

### Programación II

Pequeña demo de un bot de Discord en C# usando un
[*façade*](https://refactoring.guru/design-patterns/facade) o fachada.

> [!IMPORTANT]
> Pueden ver que es posible programar toda la funcionalidad pedida en la
> *façade* sin preocuparse por el bot de Discord y agregar al final la
> funcionalidad del bot sin modificaciones a la *façade* en la ultima entrega.

## Primer administrador

Un usuario del bot con el rol de administrador puede crear otros usuarios con
otros roles, incluyendo otros administradores, si ustedes así lo programan. El
bot puede determinar qué usuario envía un mensaje, pero ese usuario es un
usuario de Discord, no necesariamente de su bot. Pueden asociar el usuario de
Discord con un usuario de su bot, para que cuando ese usuario envíe un mensaje
para crear otro usuario, pueda crear los demás usuarios.

Ese usuario del bot debe ser un administrador. Además, Aal crear el nuevo
usuario necesitarán su nombre de usuario de Discord.

Eso resuelve el problema de cómo crear usuarios del bot asociados a usuarios de
Discord: los crea un usuario administrador del bot. Pero deja sin resolver cómo
crear el primer administrador.

En esta demo pueden ver cómo se crea el primer usuario administrador, eso está
en el constructor de la clase
[`UserRepository`](./src/Library/Domain/UsersRepository.cs) que es parte de esta
demo.

El nombre de usuario de Discord del primer administrador se guarda como secreto
en la máquina de cada uno de ustedes, no va en el reposotorio. De esa forma,
cada uno de ustedes puede tener un primer administrador diferente.

## Façade vs Bot

Para que vean cómo es posible implementar las historias de usuario usando un
*façade*, esta demo puede opcionalmente recibir un parámetro desde la línea de
comando. En caso de que haya un parámetro, se asume que es un nombre de usuario,
y se pasa al método `string GetUserInfo(string )` de la clase
[`Facade`](./src/Library/Domain/Facade.cs) que muestra información de ese
usuario.

Cuando no se pasa un parámetro, se ejecuta el bot de Discord. Cuando un usuario
escribe el comando `!who` en Discord, se termina invocando el método `Task
ExecuteAsync(string)` de la clase
[`UserInfoCommand`](./src/Library/Commands/UserInfoCommand.cs), que a su vez
llama al mismo método `string GetUserInfo(string )` de la fachada.

La carpeta [`Domain`](/src/Library/Domain/) tienen todas las clases utilizadas
por la *façade*.

## Demo de bots de Discord

Para probar el bot:

1. Crea un nuevo bot en Discord siguiendo [estas
   instrucciones](https://docs.discordnet.dev/guides/getting_started/first-bot.html);
   anota el token que te muestra la página. Cuando sigas el procedimiento y
   tengas las opciones `Install to user account` o `Install to server`, elije
   `Install to server`; vas a tener que crear un server para probar tu bot.

2. Crea un archivo `secrets.json` en las siguientes ubicaciones dependiendo de
   tu sistema operativo; si no existe alguna de las carpetas en la ruta
   deberás crearla;`%APPDATA%` en Windows siempre existe, así como `~`
   siempre existe en Linux/macOS-:

   - **Windows**: `%APPDATA%\\Microsoft\\UserSecrets\\PII_DiscordBot_Demo\\secrets.json`
   - **Linux/macOs**: `~/.microsoft/usersecrets/PII_DiscordBot_Demo/secrets.json

3. Edita el archivo `secrets.json` para que contenga la configuración que
   aparece a continuación, donde reemplazas `<token>` por el que te dio el
   Discord, y `<user>` por el nombre de usuario de Discord del primer
   administrador:
    ```json
    {
    "DiscordToken": "<token>",
    "FirstAdmin": "<user>"
    }
    ```

> 🤔 ¿Porqué la complicamos?
>
> De esta forma vas a poder subir el código de tu bot a repositorios de GitHub
> sin compartir el token de tu bot ni tu nombre de usuario de Discord. No vas a
> tener que hacerlo ahora, pero si en algún momento quieres ejecutar tu bot en
> otro ambiente como un servidor de producción o en la nube, podrás configurar
> el token secreto en forma segura.

El bot de la demo responde a los siguientes mensajes:

- `!who[{username}]`: `username` es opcional. Devuelve información sobre el
  usuario que envía el mensaje o sobre el usuario `username`.

La carpeta [`Commands`](/src/Library/Commands/) tienen todas las clases utilizadas
por los comandos del bot.

> [!WARNING]
> **Esto es una demo**. No tomen ese ejemplo como la solución correcta de
> ninguna de las historias de usuario.

> [!IMPORTANT]
> Este bot está basado en [este
> tutorial](https://blog.adamstirtan.net/2023/10/create-discord-bot-in-c-and-net-part-1.html).
