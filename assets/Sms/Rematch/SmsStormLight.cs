using Godot;

/// <summary>
/// SMS pass 283: LIGHTNING THAT THROWS SHADOWS -- a DirectionalLight3D for the rematch arena's storm (RematchArenaLights.tscn). 209's ArenaLighting
/// already lands each of the sky's flashes on the ground as a brightening of the ambient and the moon; this light makes the flash a BOLT: on the frame
/// a flash begins it swings to a new place in the sky (a random heading, BoltElevation high) and its energy follows the flash's pulse (FlashNow from
/// ArenaLighting x BoltEnergy), so the arena's rocks, Mario, King Boo and the Bomb Boos throw one hard shadow across the floor for the instant of the
/// strike, each strike from somewhere else. The fire sky has no flashes (the energy fades with final_blend, as 209's do) and neither has the peaceful
/// night. The bolt skips CharacterLayer and lights it with a shadowless twin (SmsLightTwin), so Mario never shadow-maps himself under a strike.
///   Lighting      the SmsArenaLighting to read (FlashNow, FlashColorNow, FinalBlendRead, PeaceBlendRead)
///   BoltEnergy    the light at a full flash (the sky's flash peak is 1); Whiten mixes the cloud's colour toward white (a bolt is white-hot)
///   BoltElevation the bolt's height over the horizon, Min..Max degrees, drawn each strike; Seed 0 = a different storm each time
///   StrikeAt      how high the flash must rise to count as a new strike (the heading changes once per flash)
/// Readouts: Strikes, EnergyNow, HeadingDeg, ElevationDeg.
/// </summary>
[GlobalClass]
public partial class SmsStormLight : DirectionalLight3D
{
    [ExportGroup("The storm (283)")]
    [Export] public NodePath Lighting = "../ArenaLighting";
    [Export(PropertyHint.Range, "0,16,0.05")] public float BoltEnergy = 3f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float Whiten = 0.55f;
    [Export(PropertyHint.Range, "10,89,1")] public float BoltElevationMin = 38f, BoltElevationMax = 70f;
    [Export(PropertyHint.Range, "0.01,1,0.01")] public float StrikeAt = 0.08f;
    [Export] public int Seed = 0;
    /// <summary>The layer the bolt skips and lights with a shadowless twin instead (SmsCharacterLight's ActorLayer in this scene; 0 = no twin).</summary>
    [Export(PropertyHint.Layers3DRender)] public uint CharacterLayer = 1u << 2;
    [Export] public bool DebugPrint;

    public int Strikes { get; private set; }
    public float EnergyNow { get; private set; }
    public float HeadingDeg { get; private set; }
    public float ElevationDeg { get; private set; }
    public bool Found => _lighting != null;

    private Node _lighting; private Light3D _twin; private readonly RandomNumberGenerator _rng = new(); private bool _up;

    public override void _Ready()
    {
        _lighting = GetNodeOrNull<Node>(Lighting);
        if (_lighting == null) GD.PushWarning($"[SMS 283] {GetPath()}: no ArenaLighting at {Lighting} -- the bolt never strikes");
        if (Seed != 0) _rng.Seed = (ulong)Seed; else _rng.Randomize();
        _twin = SmsLightTwin.Make(this, CharacterLayer, "BoltTwin");
        LightEnergy = 0f; Visible = false;
        Strike();
        if (DebugPrint) GD.Print($"[SMS 283] {GetPath()}: the storm light on {(_lighting != null ? _lighting.Name : "nothing")}, bolt {BoltEnergy}, twin {(_twin != null ? "yes" : "no")}");
    }

    public override void _Process(double delta)
    {
        if (_lighting == null) return;
        float flash = (float)_lighting.Get("FlashNow").AsDouble();
        float final = (float)_lighting.Get("FinalBlendRead").AsDouble();
        float peace = (float)_lighting.Get("PeaceBlendRead").AsDouble();
        Color cloud = _lighting.Get("FlashColorNow").AsColor();
        if (flash >= StrikeAt && !_up) { _up = true; Strike(); }
        else if (flash < StrikeAt * 0.5f) _up = false;
        EnergyNow = flash * BoltEnergy * (1f - final) * (1f - peace);
        float peak = Mathf.Max(cloud.R, Mathf.Max(cloud.G, Mathf.Max(cloud.B, 0.05f)));
        Color tint = new Color(cloud.R / peak, cloud.G / peak, cloud.B / peak, 1f);
        LightColor = tint.Lerp(Colors.White, Whiten);
        LightEnergy = EnergyNow;
        Visible = EnergyNow > 0.01f;                                                   // an invisible light costs no shadow pass
        if (_twin != null) SmsLightTwin.Sync(this, _twin);
    }

    /// <summary>A new place in the sky for the next bolt.</summary>
    private void Strike()
    {
        Strikes++;
        HeadingDeg = _rng.RandfRange(0f, 360f);
        ElevationDeg = _rng.RandfRange(Mathf.Min(BoltElevationMin, BoltElevationMax), Mathf.Max(BoltElevationMin, BoltElevationMax));
        float h = Mathf.DegToRad(HeadingDeg), e = Mathf.DegToRad(ElevationDeg);
        Vector3 toBolt = new(Mathf.Sin(h) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(h) * Mathf.Cos(e));
        GlobalBasis = Basis.LookingAt(-toBolt, Vector3.Up);
        if (DebugPrint) GD.Print($"[SMS 283] {Name}: strike {Strikes} from heading {HeadingDeg:F0}, {ElevationDeg:F0} deg up");
    }
}
