[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · **Español** · [Français](README.fr.md) · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · [简体中文](README.zh-CN.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

Mezcla música y efectos de sonido con tu voz en **Windows 10 y 11 x64**. Elige en tu juego o chat de voz el mismo micrófono que usas en MixDeck. El efecto de audio MixDeckMic viene incluido y funciona sin cables virtuales.

**[Descargar MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe)** con .NET incluido · [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) si ya tienes .NET Desktop Runtime 10 x64.

![Biblioteca, reproductor y mezclador de MixDeck en inglés](../images/mixdeck.png)

## Conecta el micrófono y comprueba la señal

1. Cierra las llamadas y abre el EXE. MixDeck se inicia en inglés. Selecciona **English → Español** en la parte superior de la ventana.
2. Elige tu micrófono y pulsa **Conectar micrófono → Conectar**. Si usas WO Mic, conecta primero el teléfono.
3. Windows pedirá permisos de administrador y el sonido se interrumpirá unos segundos. El módulo no tiene firma digital. Acepta solo si confías en el archivo y su procedencia.
4. Pulsa **Comprobar señal → Comprobar**. La prueba dura aproximadamente dos segundos. Quienes estén en el chat podrían oír el tono incluso si el envío está desactivado. MixDeck no guarda ninguna grabación.
5. Selecciona el mismo micrófono en el chat. Arrastra archivos de audio a la biblioteca, activa **Enviar al micro**, baja **Música en el micro** al 20 % y pulsa ▶. Ajusta lo que oyes en los auriculares en **Reproducción local**.

## Cambia de pista desde el juego

Haz doble clic en una pista para reproducirla desde el principio. Al iniciar otra, la anterior se detiene. Usa **Espacio** para pausar o reanudar y haz clic en la onda para saltar a otra parte.

![Cómo asignar un atajo a una pista en MixDeck](../images/hotkeys.png)

Pulsa el botón del teclado junto a la duración, elige una tecla o combinación y pulsa **Guardar**. El atajo reinicia la pista incluso con MixDeck minimizado. Las nueve primeras pistas reciben **Ctrl+Alt+1** a **Ctrl+Alt+9** de forma predeterminada. Puedes cambiar esos atajos y asignar otros a las demás pistas. El color naranja indica un conflicto. Para detener la reproducción, usa **Ctrl+Alt+0** o **Esc** en el reproductor.

## Compatibilidad y privacidad

- MixDeck se conecta a un solo micrófono a la vez. El controlador debe admitir las mejoras de audio de Windows y tener espacio para el efecto. MixDeck conserva los efectos existentes.
- El modo exclusivo y la captura sin procesar pueden omitir el efecto. Si la música se corta, revisa la supresión de ruido y el control automático de ganancia del chat.
- Al pausar o detener la música, tu voz recupera su volumen habitual. Para silenciar el micrófono, hazlo en el chat.

## Antes de actualizar o eliminar MixDeck

Conserva el EXE con el que conectaste el módulo. Ábrelo, selecciona **Micrófono → ⚙ → Desconectar** y acepta la solicitud de Windows. Espera a que vuelva el sonido antes de cerrar MixDeck y sustituir o borrar el EXE. El efecto sigue registrado si solo borras el archivo.

Consulta la [Wiki](../../wiki/Home.md) para ver los formatos compatibles, las opciones del mezclador y las soluciones a problemas frecuentes.
