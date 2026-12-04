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
///     282c (Jaysonn: "the lights that circle around a bit more pronounced ... flashy and casino like"): the discs crisper and stronger (SweepEdgeSoftness
///     0.6, SweepEnergy 75) and their BEAMS visible -- SweepBeam is each sweep's volumetric-fog energy; the scene's Environment carries a thin haze
///     (volumetric fog) for the beams to draw in. 0 = discs only.
///   THE SLOT MACHINE'S LIGHTS (282c, in play; Jaysonn: "the slot machine could have some better lights on it"): King Boo's machine is the room's star
///     attraction and gets a casino's dressing -- a MARQUEE of bulbs round the reels' window (BulbsAcross along the top and the bottom band, BulbsDown
///     each pillar; warm white and red by turns; one MultiMesh of unshaded spheres whose colours run over 1 so the glow blooms them), CHASING at
///     MarqueeChaseHz (every third bulb lit, the lit set stepping along: the classic marquee); two MARQUEE GLOWS, omni lights at the window's top corners
///     pulsing between the two bulb colours, so the frame and the table before it catch the bulbs' light; and a FOLLOW SPOT hung on the ring on the
///     camera's side, aimed at the machine wherever King Boo carries it (its beam in the haze; dark while the machine is away). All children of the Slot
///     node (they ride with it and hide with it) but the follow spot, which is this node's. SlotLightsOn off = the machine as 282b left it.
///   THE SHADOW MAPS' BIAS (291; Jaysonn: the lights "have dark lines where the light shines"): a disc landing on the table drew dark BANDS across
///     it -- shadow acne: the lights are 42 m up, a 16-bit shadow map 45 m out resolves ~5 cm of depth, Godot's 0.03 bias is under that, so the
///     table shadowed itself in stripes. SweepShadowBias (0.15 m) and SweepShadowNormalBias (2) on the sweeps and the follow spot clear them;
///     measured on the GPU against the same view with the maps off (0.1 is the least that clears the felt; the normal bias alone does not).
/// Readouts for the drives: MaterialsSet, SweepsBuilt, Twins, SweepTarget(i), SweepColour(i), Bulbs, MarqueeStep, FollowSpot, FollowSpotTarget.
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
    /// <summary>The disc's edge: 1 = a linear fade, under 1 a crisper disc (282c: 0.6), over 1 a soft one.</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float SweepEdgeSoftness { get => _edge; set { _edge = value; PushSweeps(); } }
    /// <summary>282c: the BEAM -- each sweep's volumetric-fog energy, drawn in the Environment's haze (volumetric fog on in KingBooFightLights.tscn). 0 = no beams, the discs alone.</summary>
    [Export(PropertyHint.Range, "0,8,0.1")] public float SweepBeam { get => _beam; set { _beam = value; PushSweeps(); } }
    [Export(PropertyHint.Range, "10,200,1")] public float SweepRange { get => _range; set { _range = value; PushSweeps(); } }
    [Export] public bool SweepShadows { get => _shadows; set { _shadows = value; PushSweeps(); } }
    /// <summary>291 (Jaysonn: "dark lines where the light shines"): the shadow maps' DEPTH BIAS, metres along the beam, for the sweeps and the follow spot.
    /// Godot's 0.03 drew dark BANDS across the table wherever a disc landed: the lights hang 42 m up, and a 16-bit shadow map 45 m out is only good to
    /// about 5 cm, so the table shadowed itself in stripes. 0.15 clears them with room to spare (measured: 0.1 is the least that does); the price is
    /// that a shadow (Mario's on the table) stands off its caster by about this much, nothing from the fight camera. 0 = Godot's own.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float SweepShadowBias { get => _shadowBias; set { _shadowBias = value; PushSweeps(); } }
    /// <summary>291: the NORMAL bias (Godot's 1), pushed along the surface's normal by so many shadow texels, most where a surface takes the light at a grazing
    /// angle (the drum's side, the fruit's rim). Alone it is not enough (4 still left a third of the bands); with the depth bias it covers the slopes.</summary>
    [Export(PropertyHint.Range, "0,8,0.1")] public float SweepShadowNormalBias { get => _shadowNormalBias; set { _shadowNormalBias = value; PushSweeps(); } }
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

    [ExportGroup("The slot machine's lights (in play)")]
    /// <summary>282c: King Boo's slot machine dressed like a casino's -- the marquee of chasing bulbs round its reels, the two marquee glows, the follow spot. Off = the machine as 282b left it.</summary>
    [Export] public bool SlotLightsOn = true;
    /// <summary>The machine (SmsTelesaSlot): the bulbs and the glows become its children, so they ride with it and hide with it.</summary>
    [Export] public NodePath Slot = "../KingBooArena/BossTelesa/Slot";
    /// <summary>The fight camera's Eye: the machine's FRONT is the side that faces it (the game turns King Boo and his machine toward the camera), and the follow spot hangs on that side of the ring.</summary>
    [Export] public NodePath CameraEye = "../KingBooArena/FightCamera/Eye";
    /// <summary>Bulbs along the top band and the bottom band of the window, and down each pillar (the corners counted once).</summary>
    [Export(PropertyHint.Range, "2,40,1")] public int BulbsAcross = 12;
    [Export(PropertyHint.Range, "1,30,1")] public int BulbsDown = 7;
    [Export(PropertyHint.Range, "0.05,0.6,0.01")] public float BulbRadius = 0.3f;
    /// <summary>The two bulb colours, by turns along the string (a casino's warm white and red).</summary>
    [Export] public Color BulbWarm = new(1f, 0.86f, 0.55f), BulbRed = new(1f, 0.22f, 0.18f);
    /// <summary>A lit bulb's brightness (over 1: the glow blooms it) and an unlit one's (the dark bulbs still read as bulbs).</summary>
    [Export(PropertyHint.Range, "1,10,0.1")] public float BulbBrightness = 6f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float BulbDim = 0.3f;
    /// <summary>The chase: how many bulbs the lit set steps along each second (0 = the string stands, every third bulb lit).</summary>
    [Export(PropertyHint.Range, "0,20,0.5")] public float MarqueeChaseHz = 6f;
    /// <summary>The two marquee glows (omni lights at the window's top corners, pulsing warm <-> red): their strength and reach; 0 = none.</summary>
    [Export(PropertyHint.Range, "0,20,0.1")] public float MarqueeGlowEnergy = 3f;
    [Export(PropertyHint.Range, "1,40,0.5")] public float MarqueeGlowRange = 12f;
    [Export(PropertyHint.Range, "0.05,5,0.05")] public float MarqueePulseSeconds = 1.2f;
    /// <summary>The FOLLOW SPOT on the machine: hung MountHeight m up on the ring, the camera's side, aimed at the machine every frame; its energy (a spot's energy falls off 1/distance: 45 at 42 m is a bright pool), its cone, its colour, its beam in the haze. 0 = none.</summary>
    [Export(PropertyHint.Range, "0,200,0.5")] public float FollowSpotEnergy = 45f;
    [Export(PropertyHint.Range, "2,60,0.5")] public float FollowSpotAngleDeg = 17f;
    [Export] public Color FollowSpotColour = new(1f, 0.96f, 0.88f);
    [Export(PropertyHint.Range, "0,8,0.1")] public float FollowSpotBeam = 3f;
    [Export] public bool FollowSpotShadows = true;
    [Export] public bool DebugPrint;

    public int MaterialsSet { get; private set; }
    /// <summary>282c readouts: the bulbs on the marquee, the chase's step, the follow spot and where it points, the marquee glows.</summary>
    public int Bulbs { get; private set; }
    public int MarqueeStep { get; private set; }
    public SpotLight3D FollowSpot => _follow;
    public Vector3 FollowSpotTarget { get; private set; }
    public int MarqueeGlows => _glows.Count;
    public Color BulbColour(int i) => i >= 0 && i < _bulbBase.Count ? _bulbBase[i] : Colors.Black;
    public bool BulbLit(int i) => Bulbs > 0 && ((i + MarqueeStep) % 3) == 0;
    /// <summary>The show's clock, seconds (settable: a drive picks its moment).</summary>
    public float Time { get => _t; set => _t = value; }
    public int SweepsBuilt => _sweeps.Count;
    public int Twins { get; private set; }
    public Vector3 SweepTarget(int i) => i >= 0 && i < _targets.Count ? _targets[i] : Vector3.Zero;
    public Color SweepColour(int i) => i == 0 ? _c0 : i == 1 ? _c1 : _c2;
    public SpotLight3D Sweep(int i) => i >= 0 && i < _sweeps.Count ? _sweeps[i] : null;

    private bool _sweepsOn = true, _shadows = true;
    private Color _c0 = new(1f, 0.2f, 0.3f), _c1 = new(1f, 0.8f, 0.3f), _c2 = new(0.6f, 0.4f, 1f);
    // 282b: 60 (282 shipped 100 -- the discs blew the table white where they crossed it); 282c: 75 and a crisper edge (0.6 from 1), a beam of 4 in the haze -- "more pronounced"
    private float _energy = 75f, _angle = 14f, _edge = 0.6f, _range = 120f, _beam = 4f;
    // 291: Godot's 0.03 / 1.0 banded the table under the discs (see SweepShadowBias)
    private float _shadowBias = 0.15f, _shadowNormalBias = 2f;
    private readonly List<SpotLight3D> _sweeps = new(); private readonly List<Light3D> _twins = new(); private readonly List<Vector3> _targets = new();
    private float _t; private bool _ready;
    // 282c: the slot machine's dressing
    private Node3D _slot; private MultiMeshInstance3D _marquee; private readonly List<Color> _bulbBase = new(); private readonly List<OmniLight3D> _glows = new();
    private SpotLight3D _follow; private Light3D _followTwin; private float _marqueeT; private int _lastStep = -1; private Vector3 _slotCentreLocal;

    public override void _Ready()
    {
        _ready = true;
        RebuildSweeps();
        if (!Engine.IsEditorHint() && LitDiscs) ApplyMaterials();
        if (!Engine.IsEditorHint() && SlotLightsOn) BuildSlotLights();
        SetProcess(true);
    }

    public override void _Process(double delta)
    {
        TickSlotLights((float)delta);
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
        foreach (Node c in GetChildren()) if (c.HasMeta(BuiltMeta) && c != _follow) { RemoveChild(c); c.QueueFree(); }   // the follow spot (282c) is the slot machine's, not a sweep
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
            s.ShadowEnabled = _shadows; s.LightSpecular = 0.5f; s.LightVolumetricFogEnergy = _beam;
            s.ShadowBias = _shadowBias; s.ShadowNormalBias = _shadowNormalBias;                     // 291
            if (i < _twins.Count && _twins[i] != null) SmsLightTwin.Sync(s, _twins[i]);
        }
        if (_follow != null && IsInstanceValid(_follow)) { _follow.ShadowBias = _shadowBias; _follow.ShadowNormalBias = _shadowNormalBias; }   // 291: the follow spot's map too
    }

    // ------------------------------------------------------------------ 282c: the slot machine's lights
    /// <summary>The marquee, the glows and the follow spot, built once the machine is found (its frame and drums measured live, in its own space).</summary>
    private void BuildSlotLights()
    {
        _slot = GetNodeOrNull<Node3D>(Slot);
        if (_slot == null) { GD.PushWarning($"[SMS 282c] {GetPath()}: no slot machine at {Slot} -- its lights are not built"); return; }
        // the frame's and the drums' boxes in the machine's space
        bool haveFrame = false, haveDrums = false;
        Aabb frame = new(), drums = new();
        Transform3D inv = _slot.GlobalTransform.AffineInverse();
        foreach (Node n in _slot.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || mi.Mesh == null) continue;
            Aabb box = (inv * mi.GlobalTransform) * mi.GetAabb();
            string path = _slot.GetPathTo(mi).ToString();
            if (path.Contains("Frame")) { frame = haveFrame ? frame.Merge(box) : box; haveFrame = true; }
            else if (path.Contains("Drums")) { drums = haveDrums ? drums.Merge(box) : box; haveDrums = true; }
        }
        if (!haveFrame) { GD.PushWarning($"[SMS 282c] {GetPath()}: the slot machine has no Frame mesh -- its lights are not built"); return; }
        if (!haveDrums) drums = frame.Grow(-0.25f * Mathf.Min(frame.Size.X, frame.Size.Y));
        // the front: the side toward the camera's eye (+z in the machine's space when the eye is not found)
        var eye = GetNodeOrNull<Node3D>(CameraEye);
        float frontSign = eye != null ? Mathf.Sign((inv * eye.GlobalPosition).Z) : 1f;
        if (frontSign == 0f) frontSign = 1f;
        float zFront = (frontSign > 0f ? frame.End.Z : frame.Position.Z) + frontSign * BulbRadius * 0.6f;
        // the bulbs sit on the bands round the reels' window: the pillars' middles, the top and bottom bands' middles
        float xPillar = 0.5f * (drums.End.X + frame.End.X);
        float yTop = 0.5f * (drums.End.Y + frame.End.Y);
        float yBottom = Mathf.Lerp(frame.Position.Y, drums.Position.Y, 0.65f);          // a little up the bottom band: the frame stands on a plinth
        _slotCentreLocal = frame.GetCenter();
        var points = new List<Vector3>();
        int across = Mathf.Max(2, BulbsAcross), down = Mathf.Max(1, BulbsDown);
        for (int i = 0; i < across; i++) points.Add(new Vector3(Mathf.Lerp(-xPillar, xPillar, i / (float)(across - 1)), yTop, zFront));            // the top band, left to right
        for (int i = 1; i <= down; i++) points.Add(new Vector3(xPillar, Mathf.Lerp(yTop, yBottom, i / (float)(down + 1)), zFront));                 // down the right pillar
        for (int i = 0; i < across; i++) points.Add(new Vector3(Mathf.Lerp(xPillar, -xPillar, i / (float)(across - 1)), yBottom, zFront));         // the bottom band, right to left
        for (int i = 1; i <= down; i++) points.Add(new Vector3(-xPillar, Mathf.Lerp(yBottom, yTop, i / (float)(down + 1)), zFront));                // up the left pillar
        var mm = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = new SphereMesh { Radius = BulbRadius, Height = BulbRadius * 2f, RadialSegments = 12, Rings = 6 },
            InstanceCount = points.Count,
        };
        _bulbBase.Clear();
        for (int i = 0; i < points.Count; i++)
        {
            mm.SetInstanceTransform(i, new Transform3D(Basis.Identity, points[i]));
            _bulbBase.Add((i & 1) == 0 ? BulbWarm : BulbRed);
        }
        _marquee = new MultiMeshInstance3D
        {
            Name = "SmsMarquee",
            Multimesh = mm,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            GIMode = GeometryInstance3D.GIModeEnum.Disabled,
            MaterialOverride = new StandardMaterial3D
            {
                ResourceName = "282c marquee bulb: unshaded, the instance colour as the albedo (over 1 the glow blooms it)",
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                VertexColorUseAsAlbedo = true,
                VertexColorIsSrgb = false,
            },
        };
        _marquee.SetMeta(BuiltMeta, true);
        _slot.AddChild(_marquee);
        _marquee.Transform = Transform3D.Identity;
        Bulbs = points.Count;
        _lastStep = -1;
        PaintMarquee();
        // the two marquee glows at the window's top corners, a little before the face
        _glows.Clear();
        if (MarqueeGlowEnergy > 0f)
        {
            for (int k = 0; k < 2; k++)
            {
                var g = new OmniLight3D
                {
                    Name = $"SmsMarqueeGlow{k}",
                    Position = new Vector3(k == 0 ? -xPillar : xPillar, yTop, zFront + frontSign * 1.2f),
                    OmniRange = MarqueeGlowRange,
                    OmniAttenuation = 1.5f,
                    LightEnergy = MarqueeGlowEnergy,
                    LightColor = k == 0 ? BulbWarm : BulbRed,
                    LightSpecular = 0.4f,
                    ShadowEnabled = false,
                    LightVolumetricFogEnergy = 0.25f,
                    LightBakeMode = Light3D.BakeMode.Disabled,
                };
                g.SetMeta(BuiltMeta, true);
                _slot.AddChild(g);
                _glows.Add(g);
            }
        }
        // the follow spot: on the ring, the camera's side, aimed at the machine
        if (FollowSpotEnergy > 0f)
        {
            Vector3 side = Vector3.Back;
            if (eye != null) { Vector3 h = eye.GlobalPosition - GlobalPosition; h.Y = 0f; if (h.LengthSquared() > 1e-4f) side = h.Normalized(); }
            _follow = new SpotLight3D
            {
                Name = "FollowSpot",
                Position = side * MountRadius + Vector3.Up * MountHeight,
                LightColor = FollowSpotColour,
                LightEnergy = FollowSpotEnergy,
                SpotRange = _range,
                SpotAngle = FollowSpotAngleDeg,
                SpotAngleAttenuation = 0.8f,
                SpotAttenuation = 1f,
                ShadowEnabled = FollowSpotShadows,
                ShadowBias = _shadowBias,                   // 291
                ShadowNormalBias = _shadowNormalBias,
                LightSpecular = 0.5f,
                LightVolumetricFogEnergy = FollowSpotBeam,
                LightBakeMode = Light3D.BakeMode.Disabled,
            };
            _follow.SetMeta(BuiltMeta, true);
            AddChild(_follow);
            _followTwin = SmsLightTwin.Make(_follow, CharacterLayer, "FollowSpotTwin");
            AimFollowSpot();
        }
        if (DebugPrint) GD.Print($"[SMS 282c] {GetPath()}: the slot machine's lights -- {Bulbs} bulbs round a {2 * xPillar:F1} x {yTop - yBottom:F1} m window (front {(frontSign > 0 ? "+z" : "-z")}), {_glows.Count} glows, follow spot {(_follow != null ? "hung" : "none")}");
    }

    /// <summary>The chase stepped, the glows pulsed, the follow spot aimed and faded with the machine's visibility.</summary>
    private void TickSlotLights(float delta)
    {
        if (_slot == null || !IsInstanceValid(_slot)) return;
        _marqueeT += delta;
        if (_marquee != null && IsInstanceValid(_marquee))
        {
            int step = MarqueeChaseHz > 0f ? (int)Mathf.Floor(_marqueeT * MarqueeChaseHz) % 3 : 0;
            if (step != _lastStep) { MarqueeStep = step; PaintMarquee(); }
        }
        if (_glows.Count > 0 && MarqueePulseSeconds > 0f)
        {
            float w = 0.5f + 0.5f * Mathf.Sin(Mathf.Tau * _marqueeT / MarqueePulseSeconds);
            for (int k = 0; k < _glows.Count; k++)
            {
                OmniLight3D g = _glows[k];
                if (!IsInstanceValid(g)) continue;
                float wk = k == 0 ? w : 1f - w;
                g.LightColor = BulbRed.Lerp(BulbWarm, wk);
                g.LightEnergy = MarqueeGlowEnergy * (0.6f + 0.4f * wk);
            }
        }
        AimFollowSpot();
        if (_follow != null && IsInstanceValid(_follow))
        {
            bool shown = _slot.Visible && _slot.IsVisibleInTree();
            float want = shown ? FollowSpotEnergy : 0f;
            _follow.LightEnergy = Mathf.MoveToward(_follow.LightEnergy, want, delta * FollowSpotEnergy / 0.35f);   // 0.35 s in or out
            _follow.Visible = _follow.LightEnergy > 0.01f;
            if (_followTwin != null) SmsLightTwin.Sync(_follow, _followTwin);
        }
    }

    private void AimFollowSpot()
    {
        if (_follow == null || !IsInstanceValid(_follow) || _slot == null) return;
        FollowSpotTarget = _slot.GlobalTransform * _slotCentreLocal;
        Vector3 d = FollowSpotTarget - _follow.GlobalPosition;
        if (d.LengthSquared() < 1e-4f) return;
        Vector3 up = Mathf.Abs(d.Normalized().Dot(Vector3.Up)) > 0.99f ? Vector3.Forward : Vector3.Up;
        _follow.LookAt(FollowSpotTarget, up);
    }

    /// <summary>The bulbs' colours for the chase's step: every third lit (bright, over 1), the rest dim.</summary>
    private void PaintMarquee()
    {
        if (_marquee == null || !IsInstanceValid(_marquee) || _marquee.Multimesh == null) return;
        _lastStep = MarqueeStep;
        MultiMesh mm = _marquee.Multimesh;
        for (int i = 0; i < mm.InstanceCount && i < _bulbBase.Count; i++)
        {
            Color c = _bulbBase[i];
            float k = BulbLit(i) ? BulbBrightness : BulbDim;
            mm.SetInstanceColor(i, new Color(c.R * k, c.G * k, c.B * k, 1f));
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
