using Godot;

/// <summary>
/// SMS pass 282: a shadowed light that SKIPS THE CHARACTER'S LAYER, with a shadowless TWIN that lights that layer alone -- the way SmsCharacterLight
/// (276) treats the sun, for any other light. Jaysonn: "mario has a lot of shadows casting on himself and looks odd" -- so a spot or a bolt that
/// throws real shadows over the room never shadow-maps Mario's body: his meshes sit on ActorLayer (276 moves them there), the source light's cull
/// mask drops that layer, and the twin (the same colour, energy, range and cone; no shadows; that layer only) lights him from the same place.
/// Make() builds the twin under the source; Sync() carries a changed colour / energy / angle over each frame.
/// </summary>
public static class SmsLightTwin
{
    private static readonly string[] Common = { "light_color", "light_energy", "light_indirect_energy", "light_volumetric_fog_energy", "light_specular", "light_size", "light_negative" };
    private static readonly string[] Omni = { "omni_range", "omni_attenuation" };
    private static readonly string[] Spot = { "spot_range", "spot_attenuation", "spot_angle", "spot_angle_attenuation" };

    /// <summary>The source stops lighting `layer`; a twin of it (no shadows, that layer only) is made as its child. Null when layer is 0.</summary>
    public static Light3D Make(Light3D source, uint layer, string name = "Twin")
    {
        if (source == null || layer == 0) return null;
        SetCullMask(source, source.LightCullMask & ~layer);
        Light3D twin = source switch
        {
            SpotLight3D => new SpotLight3D(),
            OmniLight3D => new OmniLight3D(),
            DirectionalLight3D => new DirectionalLight3D(),
            _ => null,
        };
        if (twin == null) return null;
        twin.Name = name;
        twin.ShadowEnabled = false;
        twin.LightCullMask = layer;
        twin.LightBakeMode = Light3D.BakeMode.Disabled;
        Sync(source, twin);
        source.AddChild(twin);
        return twin;
    }

    /// <summary>A geometry's render LAYERS changed safely. Godot 4 keeps, on every omni / spot light, the set of geometries it is paired with:
    /// _instance_pair ADDS a geometry only when the light's cull mask meets the geometry's layers, and _instance_unpair REMOVES it only when they
    /// still meet (renderer_scene_cull.cpp). Change the layers (or the mask) while the two are paired and the set goes stale: "BUG, indexing did
    /// not unpair geometries from light" when the light goes, and a crash soon after -- 282's lit casino died exactly when Mario fell through to the
    /// rematch (the sweeps, lighting every layer but his, had paired his meshes while they were still on layer 1). So the change is made with the
    /// thing HIDDEN for the instant: hiding unpairs it under the old masks, showing pairs it again under the new. Same frame; nothing is seen.</summary>
    public static void SetLayers(GeometryInstance3D g, uint layers)
    {
        if (g == null || g.Layers == layers) return;
        bool shown = g.Visible && g.IsInsideTree() && g.IsVisibleInTree();
        if (shown) g.Visible = false;
        g.Layers = layers;
        if (shown) g.Visible = true;
    }

    /// <summary>A light's cull MASK changed safely (see SetLayers). A directional light pairs with nothing: its mask just changes.</summary>
    public static void SetCullMask(Light3D l, uint mask)
    {
        if (l == null || l.LightCullMask == mask) return;
        bool shown = l is not DirectionalLight3D && l.Visible && l.IsInsideTree() && l.IsVisibleInTree();
        if (shown) l.Visible = false;
        l.LightCullMask = mask;
        if (shown) l.Visible = true;
    }

    /// <summary>The source's look onto the twin (its transform follows by itself: the twin is a child at the identity). The twin adds NO volumetric fog:
    /// a light's beam in the fog is drawn for every light whatever its cull mask (the fog is not geometry), so a twin with the source's fog energy would
    /// draw the beam twice (282c: the casino's sweeps show their beams in a thin haze).</summary>
    public static void Sync(Light3D source, Light3D twin)
    {
        if (source == null || twin == null) return;
        foreach (string p in Common) twin.Set(p, source.Get(p));
        if (source is OmniLight3D) foreach (string p in Omni) twin.Set(p, source.Get(p));
        if (source is SpotLight3D) foreach (string p in Spot) twin.Set(p, source.Get(p));
        twin.LightVolumetricFogEnergy = 0f;
        twin.Visible = source.Visible;
    }
}
