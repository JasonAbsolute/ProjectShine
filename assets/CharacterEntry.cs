using Godot;

/// <summary>
/// One selectable character on the Player Select screen.
///
/// Deliberately separate from PlayerProfile: a profile describes how a body
/// LOOKS (mesh, materials, hands), while this describes a menu ENTRY (which
/// scene to spawn, what art to show). One character scene already carries its
/// own profile, so the menu never needs to know about profiles at all.
/// </summary>
[GlobalClass]
public partial class CharacterEntry : Resource
{
    [Export] public string DisplayName = "Mario";

    /// <summary>The character scene to spawn — Mario.tscn, Luigi.tscn, etc.</summary>
    [Export] public PackedScene PlayerScene;

    /// <summary>The character's head shot, dropped into the poster's photo panel.</summary>
    [Export] public Texture2D HeadArt;

    /// <summary>343: nudges this entry's head shot (a level's picture) from where the poster scene puts it, in the poster's own pixels (x right,
    /// y down; the poster is 220 x 320). (0, 0) = the scene's placement, so every other poster stays put. A level's ArtOffset arrives here.</summary>
    [Export] public Vector2 HeadArtOffset = Vector2.Zero;

    /// <summary>The stylised, arched name art that sits above the head.</summary>
    [Export] public Texture2D NameArt;

    /// <summary>
    /// A complete pre-made poster. Optional — set it only to bypass the
    /// frame+head+name composition entirely for one character.
    /// </summary>
    [Export] public Texture2D Portrait;

    /// <summary>Set false to show the entry but refuse selection (locked character).</summary>
    /// <summary>
    /// Stroke-order map for the letter stamped on when this character is picked,
    /// baked by tools/bake_stroke_order.py. Leave null to skip the stamp.
    /// </summary>
    [Export] public Texture2D StrokeArt;

    /// <summary>Colour the stamp is painted in.</summary>
    [Export] public Color PaintColor = new(0.933f, 0.016f, 0f, 1f);

    /// <summary>288: a thin light rim round the stamp, in pixels of the stroke map (512 across; ~2.5 is one screen pixel on a poster), drawn as the
    /// paint goes on so a dark paint still reads over a dark photo (the Boo on King Boo's casino). 0 = none (the letters, the Shine).</summary>
    [Export(PropertyHint.Range, "0,8,0.5")] public float StampRim = 0f;

    /// <summary>The rim's colour (an off-white, paper).</summary>
    [Export] public Color StampRimColor = new(1f, 0.97f, 0.9f, 1f);

    [Export] public bool Unlocked = true;

    /// <summary>258: the alternate colours this character can wear (CharacterColor resources; the first is the default look). Empty = no colour
    /// choice on the Player Select. X / Y cycle them on the highlighted poster; the pick rides GameData.SelectedColor to the spawn.</summary>
    [Export] public Godot.Collections.Array<CharacterColor> Colors = new();
}
