using Godot;
using System.Collections.Generic;

/// <summary>
/// SMS pass 282: the CASINO'S LIGHT SHOW -- King Boo's boss room lit the Godot way (KingBooFightLights.tscn; Jaysonn: "get creative with the lighting
/// in the casino"). The game paints its light into the room: three coloured spots drift over the star wall as texture animations, the table is lit
/// flat. Here the painted spots become REAL SPOTLIGHTS -- three SpotLight3Ds hung high in the room (the game's three colours: red, amber, violet),
/// each swinging round the room on its own slow period (the btks' 20 / 28 / 31 s), its disc running up and down the star wall and across the table's
/// rim, over Mario, over King Boo and his fruit, throwing their shadows -- while the chandelier (the scene's DirectionalLight3D, steep and warm)
/// keeps the table itself readable and King Boo's own glow lights what is near him (SmsGhostLight). Two jobs, both on knobs:
///   THE DISCS' MATERIALS (in play): the roulette discs' surfaces by kind -- MARBLE (the _Dairi* drum and rims: a soft stone, a low sheen), GOLD
///     (the _gold* / _gld* trims: painted gold with a quarter of metal in it -- 282b; 282's full metal read as chrome, "too metal and too light and
///     dark"), FELT (the red and green squares: matte), STARS (the gold stars on the felt: a touch of metal) -- shaded per pixel with the game's
///     texture, the paint off; the switch pads (the roulette script's own, they glow) and the pond are
///     left alone. King Boo's SLOT MACHINE too: its frame is black in the game's swatch, a hole under real light, so it becomes a glossy LACQUER
///     (the lights glint on it, its shape reads); its drums matte. LitDiscs off = the discs and the slot machine as the game draws them.
///   THE SWEEPS (in play and in the editor; built nodes, never saved): SweepsOn, their colours, SweepEnergy (a Godot spot's energy falls off 1/distance:
///     ~50 puts a 1.0 disc on a wall 45 m away), SweepAngleDeg (the disc's size), where they hang (MountHeight, MountRadius), how they move
///     (SweepPeriods: one turn round the room; ClimbPeriods: one run up the wall and back down over the table), the wall heights the discs reach.
///     Each sweep skips CharacterLayer and lights it with a shadowless twin (SmsLightTwin), so Mario never shadow-maps himself under them.
/// Readouts for the drives: MaterialsSet, SweepsBuilt, Twins, SweepTarget(i), SweepColour(i).
/// </summary>
[Tool]
[GlobalClass]
public partial class SmsCasinoLights : Node3D
{
    private const string BuiltMeta = "sms_built";

    [ExportGroup("The discs' materials (in play)")]
    [Export] public bool LitDiscs = true;
    [Export] public NodePath Arena = "../KingBooArena";
    /// <summary>282b (Jaysonn: the table "looks too metal and too light and dark"): the finishes are PAINTED now -- the gold a quarter metal and rough
    /// (a sheen, not chrome), the marble matte-ish with a low specular (no blown highlights), the stars barely metal. 282 shipped gold 1 / 0.35,
    /// marble 0.45 / 0.5, stars 0.7 / 0.4.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float MarbleRoughness = 0.7f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float MarbleSpecular = 0.3f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float GoldMetallic = 0.25f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float GoldRoughness = 0.55f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float FeltRoughness = 0.95f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float StarsMetallic = 0.2f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float StarsRoughness = 0.6f;
    /// <summary>King Boo's slot machine: its frame is painted BLACK by the game (srot_waku.png: black, red, gold) and black under real light is a hole -- so it is a LACQUERED black here: glossy, the chandelier and the sweeps glint on it and its shape reads.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float LacquerRoughness = 0.28f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float LacquerSpecular = 0.8f;
    /// <summary>The game's vertex-colour paint off the lit surfaces (it is white on the discs anyway).</summary>
    [Export] public bool PaintOff = true;

    [ExportGroup("The sweeps")]
    [Export] public bool SweepsOn { get => _sweepsOn; set { _sweepsOn = value; RebuildSweeps(); } }
    [Export] public Color SweepRed { get => _c0; set { _c0 = value; PushSweeps(); } }
    [Export] public Color SweepAmber { get => _c1; set { _c1 = value; PushSweeps(); } }
    [Export] public Color SweepViolet { get => _c2; set { _c2 = value; PushSweeps(); } }
    [Export(PropertyHint.Range, "0,200,0.5")] public float SweepEnergy { get => _energy; set { _energy = value; PushSweeps(); } }
    [Export(PropertyHint.Range, "2,45,0.5")] public float SweepAngleDeg { get => _angle; set { _angle = value; PushSweeps(); } }
    [Export(PropertyHint.Range, "0,3,0.05")] public float SweepEdgeSoftness { get => _edge; set { _edge = value; PushSweeps(); } }
    [Export(PropertyHint.Range, "10,200,1")] public float SweepRange { get => _range; set { _range = value; PushSweeps(); } }
    [Export] public bool SweepShadows { get => _shadows; set { _shadows = value; PushSweeps(); } }
    /// <summary>Where the three hang: a ring MountRadius m from the room's axis, MountHeight m over this node.</summary>
    [Export(PropertyHint.Range, "0,60,0.5")] public float MountHeight = 42f;
    [Export(PropertyHint.Range, "0,30,0.5")] public float MountRadius = 8f;
    /// <summary>The wall the discs run on: its radius (the game's 2450 u = 32.9 m) and the heights the discs reach on it (below the table's top the disc lands on the table instead).</summary>
    [Export(PropertyHint.Range, "5,60,0.1")] public float WallRadius = 32.9f;
    [Export] public float WallHeightLow = -10f, WallHeightHigh = 26f;
    /// <summary>Seconds for one turn round the room (the game's three btks: 600 / 850 / 930 frames at 30) and for one climb up the wall and back.</summary>
    [Export] public Vector3 SweepPeriods = new(20f, 28.33f, 31f);
    [Export] public Vector3 ClimbPeriods = new(13f, 17f, 23f);
    /// <summary>x the speed of everything (0 = the discs stand still).</summary>
    [Export(PropertyHint.Range, "0,4,0.05")] public float SweepSpeed = 1f;
    /// <summary>The layer the sweeps skip and light with a shadowless twin instead (SmsCharacterLight's ActorLayer; 0 = no twins, the sweeps light everything).</summary>
    [Export(PropertyHint.Layers3DRender)] public uint CharacterLayer = 1u << 1;
    [Export] public bool DebugPrint;

    public int MaterialsSet { get; private set; }
    /// <summary>The show's clock, seconds (settable: a drive picks its moment).</summary>
    public float Time { get => _t; set => _t = value; }
    public int SweepsBuilt => _sweeps.Count;
    public int Twins { get; private set; }
    public Vector3 SweepTarget(int i) => i >= 0 && i < _targets.Count ? _targets[i] : Vector3.Zero;
    public Color SweepColour(int i) => i == 0 ? _c0 : i == 1 ? _c1 : _c2;
    public SpotLight3D Sweep(int i) => i >= 0 && i < _sweeps.Count ? _sweeps[i] : null;

    private bool _sweepsOn = true, _shadows = true;
    private Color _c0 = new(1f, 0.2f, 0.3f), _c1 = new(1f, 0.8f, 0.3f), _c2 = new(0.6f, 0.4f, 1f);
    private float _energy = 60f, _angle = 14f, _edge = 1f, _range = 120f;     // 282b: 60 (282 shipped 100 -- the discs blew the table white where they crossed it; now they tint it)
    private readonly List<SpotLight3D> _sweeps = new(); private readonly List<Light3D> _twins = new(); private readonly List<Vector3> _targets = new();
    private float _t; private bool _ready;

    public override void _Ready()
    {
        _ready = true;
        RebuildSweeps();
        if (!Engine.IsEditorHint() && LitDiscs) ApplyMaterials();
        SetProcess(true);
    }

    public override void _Process(double delta)
    {
        if (_sweeps.Count == 0) return;
        _t += (float)delta * SweepSpeed;
        Vector3 origin = GlobalPosition;
        for (int i = 0; i < _sweeps.Count; i++)
        {
            float P = Mathf.Max(0.5f, SweepPeriods[i]), Q = Mathf.Max(0.5f, ClimbPeriods[i]);
            float dir = i == 1 ? -1f : 1f;                                            // the middle one runs the other way round
            float a = Mathf.Tau * (i / 3f) + dir * Mathf.Tau * _t / P;
            float h = Mathf.Lerp(WallHeightLow, WallHeightHigh, 0.5f - 0.5f * Mathf.Cos(Mathf.Tau * _t / Q + i * 2.1f));
            Vector3 target = origin + new Vector3(WallRadius * Mathf.Cos(a), h, WallRadius * Mathf.Sin(a));
            if (i < _targets.Count) _targets[i] = target; else _targets.Add(target);
            SpotLight3D s = _sweeps[i];
            if (!IsInstanceValid(s)) continue;
            Vector3 up = Mathf.Abs((target - s.GlobalPosition).Normalized().Dot(Vector3.Up)) > 0.99f ? Vector3.Forward : Vector3.Up;
            s.LookAt(target, up);
            if (i < _twins.Count && _twins[i] != null) SmsLightTwin.Sync(s, _twins[i]);
        }
    }

    /// <summary>The three sweeps hung and aimed (owner-less: never saved into the scene).</summary>
    public void RebuildSweeps()
    {
        if (!_ready || !IsInsideTree()) return;
        foreach (Node c in GetChildren()) if (c.HasMeta(BuiltMeta)) { RemoveChild(c); c.QueueFree(); }
        _sweeps.Clear(); _twins.Clear(); _targets.Clear(); Twins = 0;
        if (!_sweepsOn) return;
        for (int i = 0; i < 3; i++)
        {
            float a = Mathf.Tau * i / 3f;
            var s = new SpotLight3D { Name = $"Sweep{i}", Position = new Vector3(MountRadius * Mathf.Cos(a), MountHeight, MountRadius * Mathf.Sin(a)), LightBakeMode = Light3D.BakeMode.Disabled };
            s.SetMeta(BuiltMeta, true);
            AddChild(s);
            _sweeps.Add(s);
            _targets.Add(GlobalPosition);
            s.LookAt(GlobalPosition + new Vector3(WallRadius * Mathf.Cos(a + Mathf.Pi), 5f, WallRadius * Mathf.Sin(a + Mathf.Pi)), Vector3.Up);
            Light3D twin = Engine.IsEditorHint() ? null : SmsLightTwin.Make(s, CharacterLayer, $"Sweep{i}Twin");
            _twins.Add(twin);
            if (twin != null) Twins++;
        }
        PushSweeps();
        if (DebugPrint && !Engine.IsEditorHint()) GD.Print($"[SMS 282] {GetPath()}: {_sweeps.Count} sweeps hung {MountHeight} m up ({Twins} twins for layer {CharacterLayer}), energy {_energy}, {_angle} deg");
    }

    /// <summary>The knobs onto the sweeps.</summary>
    private void PushSweeps()
    {
        for (int i = 0; i < _sweeps.Count; i++)
        {
            SpotLight3D s = _sweeps[i];
            if (!IsInstanceValid(s)) continue;
            s.LightColor = SweepColour(i); s.LightEnergy = _energy; s.SpotRange = _range; s.SpotAngle = _angle; s.SpotAngleAttenuation = _edge; s.SpotAttenuation = 1f;
            s.ShadowEnabled = _shadows; s.LightSpecular = 0.5f;
            if (i < _twins.Count && _twins[i] != null) SmsLightTwin.Sync(s, _twins[i]);
        }
    }

    /// <summary>The roulette discs' surfaces by kind, as the summary says. Surfaces already overridden (the roulette script's switch pad, its hidden pond) are left alone.</summary>
    public void ApplyMaterials()
    {
        MaterialsSet = 0;
        var arena = GetNodeOrNull<Node>(Arena);
        if (arena == null) { GD.PushWarning($"[SMS 282] {GetPath()}: no arena at {Arena}"); return; }
        foreach (Node n in arena.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || mi.Mesh is not ArrayMesh am) continue;
            string path = arena.GetPathTo(mi).ToString();
            bool slot = path.Contains("Slot");                                        // King Boo's slot machine (BossTelesa/Slot: the Frame, the Drums)
            if (!path.Contains("Roulette") && !slot) continue;
            for (int s = 0; s < am.GetSurfaceCount(); s++)
            {
                if (mi.GetSurfaceOverrideMaterial(s) != null) continue;
                string nm = am.SurfaceGetName(s).ToLowerInvariant();
                if (nm.Contains("switch") || nm.Contains("ike")) continue;
                if (mi.GetActiveMaterial(s) is not StandardMaterial3D src) continue;
                var m = (StandardMaterial3D)src.Duplicate();
                m.ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel;
                if (PaintOff) m.VertexColorUseAsAlbedo = false;
                if (slot && path.Contains("Frame")) { m.Roughness = LacquerRoughness; m.Metallic = 0f; m.MetallicSpecular = LacquerSpecular; m.ResourceName = "Lit_lacquer " + nm; }
                else if (slot) { m.Roughness = 0.7f; m.Metallic = 0f; m.MetallicSpecular = 0.3f; m.ResourceName = "Lit_drum " + nm; }
                else if (nm.Contains("dairi")) { m.Roughness = MarbleRoughness; m.Metallic = 0f; m.MetallicSpecular = MarbleSpecular; m.ResourceName = "Lit_marble " + nm; }
                else if (nm.Contains("gold") || nm.Contains("gld")) { m.Roughness = GoldRoughness; m.Metallic = GoldMetallic; m.MetallicSpecular = 0.4f; m.ResourceName = "Lit_gold " + nm; }
                else if (nm.Contains("ster")) { m.Roughness = StarsRoughness; m.Metallic = StarsMetallic; m.MetallicSpecular = 0.5f; m.ResourceName = "Lit_stars " + nm; }
                else if (nm.Contains("red") || nm.Contains("grn")) { m.Roughness = FeltRoughness; m.Metallic = 0f; m.MetallicSpecular = 0.2f; m.ResourceName = "Lit_felt " + nm; }
                else { m.Roughness = 0.9f; m.Metallic = 0f; m.ResourceName = "Lit " + nm; }
                mi.SetSurfaceOverrideMaterial(s, m);
                MaterialsSet++;
            }
        }
        if (DebugPrint) GD.Print($"[SMS 282] {GetPath()}: {MaterialsSet} disc surfaces lit (marble {MarbleRoughness}, gold {GoldMetallic}/{GoldRoughness}, felt {FeltRoughness})");
    }
}
