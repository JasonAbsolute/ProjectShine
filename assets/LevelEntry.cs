using Godot;

/// <summary>
/// One level on the Level Select screen (SMS 242) -- the Player Select screen's CharacterEntry, for a level: which scene to load and what
/// art its poster shows. The screen owns no art of its own, so adding a level is a resource change (a .tres under assets/levels/) with no
/// code edit, as adding a character is.
/// </summary>
[GlobalClass]
public partial class LevelEntry : Resource
{
    /// <summary>The level's name as the game gives it (the log, the editor list).</summary>
    [Export] public string DisplayName = "The Secret of Ricco Tower";

    /// <summary>The level scene to load when this entry is picked.</summary>
    [Export(PropertyHint.File, "*.tscn")] public string ScenePath = "";

    /// <summary>The level's picture, dropped into the poster's photo panel (where a character's head goes).</summary>
    [Export] public Texture2D Art;

    /// <summary>343: nudges the picture from where the poster scene puts it, in the poster's own pixels (x right, y down; the poster is 220 x 320,
    /// one of its pixels is 1.7 on a 1930-wide window). (0, 0) = the scene's placement. King Boo's picture is a pop-out sticker -- its card is
    /// shorter than a square picture, his head standing over its top edge -- so at the scene's place it hung low in the panel: his sits 7 up.</summary>
    [Export] public Vector2 ArtOffset = Vector2.Zero;

    /// <summary>The stylised, arched name art that sits above the picture.</summary>
    [Export] public Texture2D NameArt;

    /// <summary>A complete pre-made poster. Optional -- set it only to bypass the frame + picture + name composition for one level.</summary>
    [Export] public Texture2D Portrait;

    /// <summary>Stroke-order map for the mark stamped on when this level is picked (tools/bake_stroke_order.py). Null = no stamp.</summary>
    [Export] public Texture2D StrokeArt;

    /// <summary>Colour the stamp is painted in.</summary>
    [Export] public Color PaintColor = new(0.933f, 0.016f, 0f, 1f);

    /// <summary>288: a thin light rim round the stamp, in pixels of the stroke map (512 across; ~2.5 is one screen pixel on a poster), drawn as the
    /// paint goes on so a dark paint still reads over a dark photo -- King Boo's black Boo over his casino picture. 0 = none (the Shine).</summary>
    [Export(PropertyHint.Range, "0,8,0.5")] public float StampRim = 0f;

    /// <summary>The rim's colour (an off-white, paper).</summary>
    [Export] public Color StampRimColor = new(1f, 0.97f, 0.9f, 1f);

    /// <summary>Set false to show the entry but refuse selection (a locked level).</summary>
    [Export] public bool Unlocked = true;

    /// <summary>The poster's entry: the same poster scene the Player Select uses (CharacterPoster) reads a CharacterEntry, so the level's
    /// art is handed over in one -- the picture where the head goes, the name art above it, the stamp (and its rim), the lock.</summary>
    public CharacterEntry AsPosterEntry() => new CharacterEntry
    {
        DisplayName = DisplayName, HeadArt = Art, NameArt = NameArt, Portrait = Portrait, StrokeArt = StrokeArt, PaintColor = PaintColor,
        StampRim = StampRim, StampRimColor = StampRimColor, Unlocked = Unlocked, HeadArtOffset = ArtOffset,
    };
}
