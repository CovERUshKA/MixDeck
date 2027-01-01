[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · **Español** · [Français](README.fr.md) · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Mezcla música y efectos de sonido con tu voz en **Windows 10 y 11 x64**. Elige en tu juego o chat de voz el mismo micrófono que usas en MixDeck. El efecto de audio MixDeckMic viene incluido y funciona sin cables virtuales.

- **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** — Instalador recomendado con .NET incluido.
- [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) — Versión portátil con .NET incluido.
- [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) — Versión portátil más pequeña. Requiere [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

Elige la carpeta de `MixDeck.exe` en el asistente. Se añadirá un acceso directo al menú Inicio y, si quieres, otro al escritorio.

Para actualizar una instalación MSI, descarga `MixDeck-Setup.msi` manualmente de [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest), cierra MixDeck y ejecuta el archivo. Si prefieres pasar a `MixDeck-Setup.exe`, desinstala primero la versión MSI.

![Biblioteca, reproductor y mezclador de MixDeck en inglés](../images/mixdeck.png)

**Apariencia.** Elige el tema en la parte superior de la aplicación o del sitio. El monitor sigue al sistema, el sol activa el tema claro y la luna, el oscuro. Cada aplicación y el navegador guardan su propia elección.

## Conecta el micrófono y comprueba la señal

1. Cierra las llamadas y abre MixDeck. MixDeck se inicia en inglés. Selecciona **English → Español** en la parte superior de la ventana.
2. Elige tu micrófono y pulsa **Conectar micrófono → Conectar**. Si usas WO Mic, conecta primero el teléfono.
3. Windows pedirá permisos de administrador y el sonido se interrumpirá unos segundos. El módulo no tiene firma digital. Acepta solo si confías en el archivo y su procedencia.
4. Pulsa **Comprobar señal → Comprobar**. La prueba dura aproximadamente dos segundos. Quienes estén en el chat podrían oír el tono incluso si el envío está desactivado. MixDeck no guarda ninguna grabación.
5. Selecciona el mismo micrófono en el chat. Arrastra archivos de audio a la biblioteca, activa **Enviar al micro**, baja **Música en el micro** al 20 % y pulsa ▶. Ajusta lo que oyes en los auriculares en **Reproducción local**.

## Cambia de pista desde el juego

Haz doble clic en una pista para reproducirla desde el principio. Al iniciar otra, la anterior se detiene. Usa **Espacio** para pausar o reanudar y haz clic en la onda para saltar a otra parte.

![Cómo asignar un atajo a una pista en MixDeck](../images/hotkeys.png)

Pulsa el botón del teclado junto a la duración, elige una tecla o combinación y pulsa **Guardar**. El atajo reinicia la pista incluso con MixDeck minimizado. Las nueve primeras pistas reciben **Ctrl+Alt+1** a **Ctrl+Alt+9** de forma predeterminada. Puedes cambiar esos atajos y asignar otros a las demás pistas. El color naranja indica un conflicto. Para detener la reproducción, usa **Ctrl+Alt+0** o **Esc** en el reproductor.

## ¿Cómo uso el micrófono del móvil con VoxLane?

Selecciona el mismo micrófono con el efecto MixDeckMic (APO) en [VoxLane](https://coverushka.github.io/VoxLane/), en MixDeck 1.3.0 o posterior y en el chat. En MixDeck, activa «Enviar al micro» y «Atenuación automática». MixDeck usa la voz procesada por VoxLane para bajar el volumen de la música cuando hablas.

[SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK)

## Compatibilidad y privacidad

- MixDeck se conecta a un solo micrófono a la vez. El controlador debe admitir las mejoras de audio de Windows y tener espacio para el efecto. MixDeck conserva los efectos existentes.
- El modo exclusivo y la captura sin procesar pueden omitir el efecto. Si la música se corta, revisa la supresión de ruido y el control automático de ganancia del chat.
- Al pausar o detener la música, tu voz recupera su volumen habitual. Para silenciar el micrófono, hazlo en el chat.

## Antes de eliminar MixDeck

Si VoxLane u otra aplicación sigue usando el efecto, déjalo conectado. Si ya no lo necesitas, selecciona **Micrófono → ⚙ → Desconectar** y acepta la solicitud de Windows. Espera a que vuelva el sonido antes de cerrar MixDeck. Desinstala la aplicación desde la configuración de Windows o borra el EXE portátil.

## Novedades de la versión 1.2.0

- **Micrófono → Diagnóstico** revisa los ajustes sin grabar ni enviar un tono. Para verificar que el audio llega a la entrada, pulsa **Comprobar señal** por separado.
- Pulsa **Atenuación automática** en **Mezclador** para ajustar el umbral de voz y el porcentaje de reducción. Actívala con el interruptor de la derecha. Cuando hablas, la música baja de volumen para los demás y se mantiene igual en tus auriculares.
- Si todavía usas el módulo de la versión 1.1, pulsa **Actualizar módulo** fuera de una llamada. La actualización requiere permisos de administrador y reinicia el servicio de audio de Windows.
- Pulsa **Buscar actualizaciones** en la parte superior para iniciar una búsqueda manual y abrir **Actualizaciones**. Allí puedes desactivar **Búsqueda automática**. De forma predeterminada, MixDeck consulta GitHub Releases al iniciar y cada 6 horas.
- La nueva versión instalada y las dos portátiles se actualizan desde la aplicación. El instalador conserva la carpeta elegida. Cuando hay una versión nueva, el botón de la esquina superior derecha muestra el número **vX.Y.Z** en un color destacado. Púlsalo y elige **Descargar → Instalar y reiniciar**. La descarga y la instalación solo empiezan cuando tú las solicitas.

Consulta la [Wiki](../../wiki/Home.md) para ver los formatos compatibles, las opciones del mezclador y las soluciones a problemas frecuentes.
