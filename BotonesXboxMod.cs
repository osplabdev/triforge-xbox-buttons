using Triforge.Api;

namespace BotonesXbox;

/// <summary>Los botones del mando de Xbox en los diálogos y en el menú de objetos. Solo usa la API pública y dibuja los botones él mismo.</summary>
public sealed class BotonesXboxMod : Mod
{
    public override string Id => "BotonesXbox";
    public override string Name => Idioma.Texto("Xbox Buttons", "Botones de Xbox");
    public override Version Version => new(1, 1, 0);
    public override string Author => "osplab";
    public override string Website => "https://github.com/osplabdev/triforge-xbox-buttons";
    public override string Description => Idioma.Texto(
        "The dialogues and the item menu show the buttons of your Xbox controller, in color and as you have set them, instead of the Super Nintendo's. "
            + "Works with any language of the game. To turn it off: Options > Controls.",
        "Los diálogos y el menú de objetos muestran los botones de tu mando de Xbox, con su color y según los tengas puestos en los controles, "
            + "en lugar de los de Super Nintendo. Vale para cualquier idioma del juego. Se desactiva en Opciones > Controles.");

    // En el servidor no hace nada: solo cambia lo que se ve.
    public override void LoadServer(ModServer server) { }

    public override void Load(ModContext ctx) => Botones.Cargar(ctx);
}
