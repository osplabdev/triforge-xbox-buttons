![Xbox Buttons](Package/banner.png)

# Xbox Buttons

*[En español, más abajo](#botones-de-xbox).*

A mod for [Triforge](https://github.com/Lejiww/Triforge), the fan-made port of *A Link to the Past*. The dialogues and the item menu
show the buttons of your Xbox controller, in color, instead of the Super Nintendo's.

- **They follow your controls.** If you change a button, or turn on *Swap A/B and X/Y*, the texts show the new one.
- **Any language.** The buttons are changed just before a text is shown, so it works with every version of the game and with the
  texts of other mods.
- **One switch.** *Options > Controls > Buttons in the texts* goes back to the Super Nintendo's buttons at once.

| In the dialogues | In the item menu |
|---|---|
| ![A dialogue with the yellow Y button](Package/screenshots/1-dialogue.png) | ![The item menu with the X and B buttons](Package/screenshots/2-item-menu.png) |

## Install

You need Triforge 1.11.0 or newer and your own copy of the game.

1. Download [BotonesXbox-1.1.0.tfmod](https://github.com/osplabdev/triforge-xbox-buttons/raw/main/download/BotonesXbox-1.1.0.tfmod).
2. In the Triforge launcher: **My mods** > **+ Add a .tfmod**, then **Install...** and tick your profile.

Tested with Triforge 1.11.0 on Linux and the European version of the game.

## Build

With the .NET 9 SDK, on Linux or macOS:

```bash
TRIFORGE=/path/to/Triforge ./build.sh
```

The package is written in `download/`. The comments of the code are in Spanish.

## Credits and license

The code and the pictures are by [osplab](https://github.com/osplabdev), written with the help of Claude (Anthropic), under the
[MIT License](LICENSE). Triforge is by [Lejiww](https://github.com/Lejiww/Triforge). The full list is in [CREDITS.txt](CREDITS.txt).

*The Legend of Zelda: A Link to the Past* belongs to Nintendo, and Xbox is a trademark of Microsoft. This is a fan's work, not made or
approved by either of them. Nothing of the game is in this repository, except what the screenshots show.

---

# Botones de Xbox

Mod para [Triforge](https://github.com/Lejiww/Triforge). Los diálogos y el menú de objetos muestran los botones de tu mando de Xbox,
con su color, en lugar de los de Super Nintendo.

- **Siguen tus controles.** Si cambias un botón o activas *Intercambiar A/B y X/Y*, los textos muestran el nuevo.
- **Cualquier idioma.** Los botones se cambian justo antes de mostrar el texto: vale para todas las versiones del juego y para los
  textos de otros mods.
- **Un solo ajuste.** *Opciones > Controles > Botones en los textos* vuelve al momento a los de Super Nintendo.

**Instalación:** con Triforge 1.11.0 o posterior, descarga
[BotonesXbox-1.1.0.tfmod](https://github.com/osplabdev/triforge-xbox-buttons/raw/main/download/BotonesXbox-1.1.0.tfmod) y añádelo en el lanzador, en la página de tus mods. Después,
instálalo en tu perfil.

**Créditos:** código e imágenes de osplab, con la ayuda de Claude (Anthropic), con licencia MIT. Lista completa en
[CREDITS.txt](CREDITS.txt).
