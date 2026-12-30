using System.Text.RegularExpressions;
using Triforge.Api;

namespace BotonesXbox;

/// <summary>
/// Los botones del mando de Xbox en lugar de los de Super Nintendo, en los diálogos y en el menú de objetos. La letra
/// sale de los controles del jugador: con los de serie, el juego dice A y en un mando de Xbox ese botón es la B.
/// Los textos se cambian justo antes de mostrarse, así que vale para cualquier idioma y para los de otros mods.
/// En los diálogos cada botón son dos letras propias (el círculo mide 13 píxeles y una letra, 8 como mucho) y encima se
/// pinta en color: se busca su dibujo en el texto que tiene el juego en memoria, y así sube con él.
/// </summary>
internal static class Botones
{
    private const string Ajuste = "BotonesXbox", Caras = "ABXY";
    private const int Lado = 13, Radio = 5, Centro = Lado / 2, AnchoLetra = 8, Alto = 16, Arriba = 1;
    private const byte Contorno = 1, Relleno = 2;
    private const char Primera = '\ue010', Ultima = '\ue017';                    // dos letras por cara
    private const char EspacioFino = '\ue018';                                   // un píxel menos que el del juego
    private const int AnchoEspacio = 4, AnchoNombre = 6 * 7;                     // el nombre más largo: seis letras
    private const int Texto = 0x10000, Columnas = 21, Filas = 6;                 // el texto de la caja, en tiles de 16 bytes
    private const int ModuloTexto = 0x0e, SubmoduloObjetos = 1, SubmoduloDialogo = 2, PantallaMenu = 257;
    private const int FilasSeguras = 3;                                          // al subir el texto: con menos no se reconoce

    private static readonly string[] kLetras =
    {
        ".###.#...##...#######...##...##...#",
        "####.#...##...#####.#...##...#####.",
        "#...##...#.#.#...#...#.#.#...##...#",
        "#...##...#.#.#...#....#....#....#..",
    };

    // De cada cara: color, brillo, sombra y letra (0xAABBGGRR).
    private static readonly uint[][] kColores =
    {
        new[] { 0xff3aa650, 0xff78d88a, 0xff226a30, 0xfff8f8f8 },
        new[] { 0xff343ed6, 0xff7c86f8, 0xff1c2290, 0xfff8f8f8 },
        new[] { 0xffd67034, 0xfff8a878, 0xff903c18, 0xfff8f8f8 },
        new[] { 0xff22baec, 0xff80e4f8, 0xff107ca8, 0xff002230 },
    };

    private static readonly byte[][] s_formas = new byte[4][];
    private static readonly ModImage[] s_imagenes = new ModImage[4];
    private static readonly byte[] s_texto = new byte[Columnas * 8 * Filas * 8];
    private static readonly int[] s_ultima = new int[Columnas * 8];               // qué cara se vio en cada columna
    private static ModImage s_negro;
    private static bool s_xbox;

    public static void Cargar(ModContext ctx)
    {
        Letras();
        s_xbox = ctx.Settings.Get(Ajuste, true);
        ctx.AddOption(OptionsPage.Controls, Idioma.Texto("Buttons in the texts", "Botones en los textos"),
            Idioma.Texto("The ones shown in the dialogues and the item menu: those of your Xbox controller, as you have set them, or the Super Nintendo's.",
                "Los que se ven en los diálogos y en el menú de objetos: los de tu mando de Xbox, según los tengas puestos, o los de Super Nintendo."),
            new[] { "Super Nintendo", "Xbox" }, () => s_xbox ? 1 : 0, n => ctx.Settings.Set(Ajuste, s_xbox = n == 1));
        Game.Events.Text.Showing.Subscribe(e => e.Text = Cambiar(e.Text ?? ""));
        Game.Events.Frame.Ended.Subscribe(_ => Dibujar());
    }

    private static void Letras()
    {
        for (int cara = 0; cara < 4; cara++)
        {
            var forma = s_formas[cara] = Forma(cara);
            s_imagenes[cara] = Imagen(cara);
            for (int mitad = 0; mitad < 2; mitad++)
            {
                var letra = new byte[AnchoLetra * Alto];
                int ancho = mitad == 0 ? AnchoLetra : Lado - AnchoLetra;
                for (int y = 0; y < Lado; y++)
                    for (int x = 0; x < ancho; x++)
                        letra[(y + Arriba) * AnchoLetra + x] = forma[y * Lado + mitad * AnchoLetra + x];
                Game.Texts.AddLetter((char)(Primera + cara * 2 + mitad), letra, ancho);
            }
        }
        Game.Texts.AddLetter(EspacioFino, new byte[AnchoLetra * Alto], AnchoEspacio - 1);
        var negro = new uint[AnchoLetra * Alto];
        Array.Fill(negro, 0xff000000);
        s_negro = new ModImage(AnchoLetra, Alto, negro);
    }

    /// <summary>El texto con los botones del jugador en lugar de los de Super Nintendo.</summary>
    internal static string Cambiar(string texto)
    {
        foreach (char c in Caras)
            if (Cara(c) is var cara and >= 0)
                texto = texto.Replace($"[{c}]", $"{(char)(Primera + cara * 2)}{(char)(Primera + cara * 2 + 1)}");
        return string.Concat(Regex.Split(texto, @"(\[(?:1|2|3|Scroll|Waitkey)\])").Select(Ajustar));
    }

    // El círculo es más ancho que la letra: si la línea ya no cabe en la caja, se estrechan los espacios que hagan falta.
    private static string Ajustar(string linea)
    {
        if (!linea.Any(c => c is >= Primera and <= Ultima))
            return linea;
        int sobran = Medir(linea.TrimEnd()) - Columnas * 8;
        return sobran <= 0 ? linea : new Regex(@" (?![^\[\]]*\])").Replace(linea, EspacioFino.ToString(), sobran);
    }

    private static int Medir(string linea) => Regex.Matches(linea, @"\[([^\]]*)\]|.").Sum(m =>
        m.Groups[1].Success ? (m.Groups[1].Value == "Name" ? AnchoNombre : 0)
        : m.Value == " " ? AnchoEspacio
        : Game.Texts.Picture(m.Value).Width);

    // La cara de Xbox que hace de ese botón de Super Nintendo; -1 si se dejan los del juego o no es una de las cuatro.
    private static int Cara(char snes)
    {
        if (!s_xbox)
            return -1;
        var boton = snes switch { 'A' => Buttons.A, 'B' => Buttons.B, 'X' => Buttons.X, _ => Buttons.Y };
        return Game.Controls.Controller(boton)?.Name is { Length: 1 } nombre ? Caras.IndexOf(nombre[0]) : -1;
    }

    // ---- El dibujo ----

    private static bool Dentro(int x, int y) => (x - Centro) * (x - Centro) + (y - Centro) * (y - Centro) <= Radio * Radio + 4;

    private static bool EnLetra(int cara, int x, int y) =>
        x - Centro + 2 is var lx and >= 0 and < 5 && y - Centro + 3 is var ly and >= 0 and < 7 && kLetras[cara][ly * 5 + lx] == '#';

    // En un solo color, como las demás letras: es lo que se ve si no se pinta encima.
    private static byte[] Forma(int cara)
    {
        var p = new byte[Lado * Lado];
        for (int i = 0; i < p.Length; i++)
        {
            int x = i % Lado, y = i / Lado;
            if (Dentro(x, y))
                p[i] = EnLetra(cara, x, y) ? Contorno : Relleno;
            else if (Dentro(x - 1, y) || Dentro(x + 1, y) || Dentro(x, y - 1) || Dentro(x, y + 1))
                p[i] = Contorno;
        }
        return p;
    }

    // En color y sin contorno, que ya lo pone el texto.
    private static ModImage Imagen(int cara)
    {
        var p = new uint[Lado * Lado];
        for (int i = 0; i < p.Length; i++)
        {
            int x = i % Lado, y = i / Lado;
            if (Dentro(x, y))
                p[i] = kColores[cara][EnLetra(cara, x, y) ? 3 : !Dentro(x - 1, y - 1) && x + y < Lado - 2 ? 1 : !Dentro(x + 1, y + 1) && x + y > Lado ? 2 : 0];
        }
        return new ModImage(Lado, Lado, p);
    }

    // ---- En la pantalla ----

    private static void Dibujar()
    {
        var m = Game.Memory;
        if (!s_xbox || m.main_module_index != ModuloTexto || !Game.Graphics.IsHudShown)
            return;
        if (m.submodule_index == SubmoduloObjetos)
        {
            EnMenu(6, 0xf1, 'Y', baja: 2);
            EnMenu(22, 0xf2, 'A', baja: 5);                                      // a la altura de la primera línea
        }
        else if (m.submodule_index == SubmoduloDialogo)
            EnDialogo(m.text_msgbox_topleft & 0x3ff);
    }

    // La letra grande de los recuadros OBJETOS y ACCIÓN: dos tiles, el segundo distinto en cada una.
    private static void EnMenu(int fila, int tile, char snes, int baja)
    {
        const int Columna = 2, Mapa = 0x1000;
        int cara = Cara(snes);
        if (cara < 0 || (Game.Memory.Word(Mapa + ((fila + 1) * 32 + Columna) * 2) & 0x3ff) != tile)
            return;
        int y = fila * 8 - PantallaMenu;
        Game.Graphics.DrawHud(s_negro, 0, Columna * 8, y);
        Game.Graphics.DrawHud(s_imagenes[cara], 0, Columna * 8 - 2, y + baja);
    }

    private static void EnDialogo(int casilla)
    {
        LeerTexto();
        int x0 = casilla % 32 * 8 + 8, y0 = casilla / 32 * 8 + 8 - 1;
        for (int y = FilasSeguras - Lado; y <= Filas * 8 - Lado; y++)
            for (int x = 0; x <= Columnas * 8 - Lado; x++)
            {
                int cara = Buscar(x, y);
                if (cara < 0)
                    continue;
                s_ultima[x] = cara;
                int corte = Math.Max(0, -y);
                var imagen = corte == 0 ? s_imagenes[cara] : s_imagenes[cara].Crop(0, corte, Lado, Lado - corte);
                Game.Graphics.DrawHud(imagen, 0, x0 + x, y0 + y + corte);
                x += Lado - 1;
            }
    }

    private static void LeerTexto()
    {
        byte[] ram = Game.Memory.g_ram;
        for (int i = 0; i < s_texto.Length; i++)
        {
            int x = i % (Columnas * 8), y = i / (Columnas * 8);
            int dato = Texto + (y / 8 * Columnas + x / 8) * 16 + y % 8 * 2, bit = 7 - x % 8;
            s_texto[i] = (byte)((ram[dato] >> bit & 1) | (ram[dato + 1] >> bit & 1) << 1);
        }
    }

    // Cuando solo asoma la parte de abajo las cuatro son iguales: entonces vale la que se vio en esa columna.
    private static int Buscar(int x, int y)
    {
        if (Es(s_ultima[x], x, y))
            return s_ultima[x];
        for (int cara = 0; cara < 4; cara++)
            if (Es(cara, x, y))
                return cara;
        return -1;
    }

    private static bool Es(int cara, int x, int y)
    {
        byte[] forma = s_formas[cara];
        for (int fy = Math.Max(0, -y); fy < Lado; fy++)
            for (int fx = 0; fx < Lado; fx++)
                if (forma[fy * Lado + fx] is var v and not 0 && s_texto[(y + fy) * Columnas * 8 + x + fx] != v)
                    return false;
        return true;
    }
}
