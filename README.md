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

## How to add the mod to Triforge

**Before you start** you need [Triforge](https://github.com/Lejiww/Triforge/releases) 1.11.0 or newer, with your own copy of the game already added.

1. **Download the mod:** [BotonesXbox-1.1.0.tfmod](https://github.com/osplabdev/triforge-xbox-buttons/raw/main/download/BotonesXbox-1.1.0.tfmod). Do not unpack it.
2. **Add it to the launcher.** Open Triforge, go to **My mods**, press **+ Add a .tfmod** and choose the file. You can also drop it on
   the window.
3. **Install it into your profile.** On the mod's line press **Install…**, tick your profile and confirm. Do not skip this step: until
   then the mod is in the library, not in the game.
4. **Press Play.** The buttons are on from the start. To turn them off: *Options > Controls > Buttons in the texts*.

Tested with Triforge 1.11.0 on Linux and the European version of the game.

**To update it**, download the new `.tfmod` and do steps 2 and 3 again; your settings are kept. **To turn it off or remove it**, use the
switch or the bin on its line, in the **Mods** tab of your profile's page.

| If... | Then... |
|---|---|
| The texts still show the Super Nintendo's buttons | Check step 3, the mod's switch in your profile, and the option in *Options > Controls* |
| Triforge asks to be updated to install the mod | Update Triforge, then try again |
| It says that the file is damaged | Download the `.tfmod` again and add it again |

The full guide is in [Triforge's documentation](https://github.com/Lejiww/Triforge/blob/main/docs/wiki/Installing-Mods.md).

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

## Cómo añadir el mod a Triforge

**Antes de empezar** necesitas [Triforge](https://github.com/Lejiww/Triforge/releases) 1.11.0 o posterior, con tu propia copia del juego ya añadida. Entre
paréntesis va el nombre de cada botón si tienes el lanzador en inglés.

1. **Descarga el mod:** [BotonesXbox-1.1.0.tfmod](https://github.com/osplabdev/triforge-xbox-buttons/raw/main/download/BotonesXbox-1.1.0.tfmod). No hay que descomprimirlo.
2. **Añádelo al lanzador.** Abre Triforge, entra en **Mis mods** (*My mods*), pulsa **+ Añadir un .tfmod** (*+ Add a .tfmod*) y elige
   el archivo. También puedes arrastrarlo a la ventana.
3. **Instálalo en tu perfil.** En la línea del mod pulsa **Instalar…** (*Install…*), marca tu perfil y confirma. No te saltes este
   paso: hasta entonces el mod está en la biblioteca, pero no en el juego.
4. **Pulsa Jugar** (*Play*). Los botones salen ya activados. Para quitarlos: *Opciones > Controles > Botones en los textos*.

**Para actualizarlo**, descarga el `.tfmod` nuevo y repite los pasos 2 y 3; se conservan tus ajustes. **Para apagarlo o quitarlo**, usa el
interruptor o la papelera de su línea, en la pestaña **Mods** de la página de tu perfil.

| Si... | Entonces... |
|---|---|
| Los textos siguen con los botones de Super Nintendo | Repasa el paso 3, el interruptor del mod en tu perfil y el ajuste de *Opciones > Controles* |
| Triforge pide actualizarse para instalar el mod | Actualiza Triforge y vuelve a intentarlo |
| Dice que el archivo está dañado | Descarga otra vez el `.tfmod` y añádelo de nuevo |

Va bien junto a la [traducción al castellano](https://github.com/osplabdev/triforge-castellano): puedes añadir los dos a la vez.

**Créditos:** código e imágenes de osplab, con la ayuda de Claude (Anthropic), con licencia MIT. Lista completa en
[CREDITS.txt](CREDITS.txt).
