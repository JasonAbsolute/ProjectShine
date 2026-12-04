using Godot;

/// <summary>
/// SMS pass 280: the TIME OF DAY of a scene lit the Godot way (PlazaLights, PeteyFightLights) -- one knob, Hour, that puts the sun where it would
/// be at that hour and recolours everything the hour touches (Jaysonn: "so if more right like morning it will cast one way vs sunset it casts the
/// other?" -- yes; "Add a time-of-day knob to the lit levels"). Nothing here is the game's: the game paints its light into the map at one hour.
///   THE SUN'S PLACE. Arc (the plaza): the sun travels an equinox arc over the scene -- up at SunriseHour on one side, through NoonHeadingDeg at
///   NoonElevationDeg at noon, down on the other side at SunsetHour; below the horizon it is night. Tilt (the windmill room, whose hole only sees one
///   heading): the sun stays on NoonHeadingDeg and leans from NoonElevationDeg at noon to LowElevationDeg at sunrise / sunset (278: 15 deg off
///   vertical, lower and the light through the opening misses the floor).
///   THE COLOURS. As the sun's elevation falls from WarmStartDeg to WarmEndDeg (Tilt: the elevation an overhead arc would have at that hour) the sun
///   goes from NoonSunColor / NoonEnergy to LowSunColor / LowEnergy (278's orange), the fill (the Environment's ambient) from NoonAmbient to
///   LowAmbient (278's dusk violet), the Environment's procedural sky from its noon pair to its sunset pair, and the game's painted sky sheets
///   (SkySheets, 278's sunset_mix shader uniform) from 0 to 1. Below the horizon everything fades to the Night colours and the sun's energy to 0.
///   A FOLLOWER (277b's RoofShadow ring, a shadows-only stand-in for a roof too high for the shadow map) moves with the sun's lean:
///   FollowerAnchor + the light's heading x FollowerHeight x tan(90 deg - elevation).
/// [Tool]: drag Hour in the inspector and the scene follows in the editor (every other knob too). In play Hour is a property any script may set;
/// Running advances it HoursPerSecond. Mario's SmsCharacterLight copies the sun's direction, colour and energy every frame, so he follows the hour.
/// 281: A DEBUG KEY (Jaysonn: "whenever i press T it changes the hour and have it print a debug statement") -- in play, DebugKey (T) steps Hour by
/// DebugStepHours (Shift + T steps back) and prints the hour and where the sun is to the Output.
/// </summary>
[Tool]
[GlobalClass]
public partial class SmsDayLight : Node
{
    public enum PathKind { Arc, Tilt }

    [ExportGroup("The hour")]
    /// <summary>Off = the knob lets go: the sun, the fill and the sky keep whatever is set on them (edit them by hand then). On = Hour rules them.</summary>
    [Export] public bool Enabled { get => _enabled; set { _enabled = value; Apply(); } }
    /// <summary>0..24. Noon is halfway between SunriseHour and SunsetHour.</summary>
    [Export(PropertyHint.Range, "0,24,0.05")] public float Hour { get => _hour; set { _hour = value; Apply(); } }
    /// <summary>In play: the hour advances HoursPerSecond.</summary>
    [Export] public bool Running = false;
    [Export(PropertyHint.Range, "0,24,0.01")] public float HoursPerSecond = 0.5f;
    [Export(PropertyHint.Range, "0,12,0.1")] public float SunriseHour = 6f;
    [Export(PropertyHint.Range, "12,24,0.1")] public float SunsetHour = 18f;

    [ExportGroup("A debug key")]
    /// <summary>In play: press this key and Hour steps forward by DebugStepHours (Shift + the key steps back), with a line about the hour and the sun in the Output. None = no key. (281)</summary>
    [Export] public Key DebugKey = Key.T;
    [Export(PropertyHint.Range, "0.05,12,0.05")] public float DebugStepHours = 1f;

    [ExportGroup("The sun's path")]
    [Export] public NodePath Sun = "../DirectionalLight3D";
    [Export] public PathKind Path { get => _path; set { _path = value; Apply(); } }
    /// <summary>The compass heading the noon sun sits in: the sun is toward (sin H, _, cos H). Level.tscn's sun: 150 (toward +x -z). The room: 53.13 (its light runs toward (-0.8, -0.6)).</summary>
    [Export(PropertyHint.Range, "-180,180,0.01")] public float NoonHeadingDeg { get => _heading; set { _heading = value; Apply(); } }
    /// <summary>The sun's elevation at noon. Level.tscn: 60. The room: 85.5 (277: 4.5 deg off vertical).</summary>
    [Export(PropertyHint.Range, "1,90,0.1")] public float NoonElevationDeg { get => _noonElev; set { _noonElev = value; Apply(); } }
    /// <summary>Arc: the sun never sinks below this while it is up (0 = down to the horizon). Tilt: its elevation at sunrise / sunset (the room: 75).</summary>
    [Export(PropertyHint.Range, "0,90,0.1")] public float LowElevationDeg { get => _lowElev; set { _lowElev = value; Apply(); } }
    /// <summary>The sun rises on the other side of the noon heading.</summary>
    [Export] public bool MirrorPath { get => _mirror; set { _mirror = value; Apply(); } }

    [ExportGroup("The sun's colour")]
    [Export] public Color NoonSunColor { get => _noonSun; set { _noonSun = value; Apply(); } }
    /// <summary>278's orange.</summary>
    [Export] public Color LowSunColor { get => _lowSun; set { _lowSun = value; Apply(); } }
    [Export(PropertyHint.Range, "0,8,0.01")] public float NoonEnergy { get => _noonEnergy; set { _noonEnergy = value; Apply(); } }
    [Export(PropertyHint.Range, "0,8,0.01")] public float LowEnergy { get => _lowEnergy; set { _lowEnergy = value; Apply(); } }
    /// <summary>The sun's disc (soft shadow edges): noon / low (the low sun's softer edge).</summary>
    [Export(PropertyHint.Range, "0,5,0.01")] public float NoonAngularDeg { get => _noonAngular; set { _noonAngular = value; Apply(); } }
    [Export(PropertyHint.Range, "0,5,0.01")] public float LowAngularDeg { get => _lowAngular; set { _lowAngular = value; Apply(); } }
    /// <summary>The warm colours fade in as the elevation falls from WarmStartDeg to WarmEndDeg.</summary>
    [Export(PropertyHint.Range, "0,90,0.1")] public float WarmStartDeg { get => _warmStart; set { _warmStart = value; Apply(); } }
    [Export(PropertyHint.Range, "-10,90,0.1")] public float WarmEndDeg { get => _warmEnd; set { _warmEnd = value; Apply(); } }
    /// <summary>Night has fallen when the sun is this far below the horizon (the fade runs from the horizon down to here).</summary>
    [Export(PropertyHint.Range, "-30,0,0.1")] public float NightBelowDeg { get => _nightBelow; set { _nightBelow = value; Apply(); } }

    [ExportGroup("The fill and the sky")]
    [Export] public NodePath Environment = "../WorldEnvironment";
    [Export] public Color NoonAmbient { get => _noonAmb; set { _noonAmb = value; Apply(); } }
    /// <summary>278's dusk violet.</summary>
    [Export] public Color LowAmbient { get => _lowAmb; set { _lowAmb = value; Apply(); } }
    [Export] public Color NightAmbient { get => _nightAmb; set { _nightAmb = value; Apply(); } }
    [Export(PropertyHint.Range, "0,4,0.01")] public float NoonAmbientEnergy { get => _noonAmbE; set { _noonAmbE = value; Apply(); } }
    [Export(PropertyHint.Range, "0,4,0.01")] public float LowAmbientEnergy { get => _lowAmbE; set { _lowAmbE = value; Apply(); } }
    [Export(PropertyHint.Range, "0,4,0.01")] public float NightAmbientEnergy { get => _nightAmbE; set { _nightAmbE = value; Apply(); } }
    /// <summary>The Environment's ProceduralSkyMaterial, if it has one: top / horizon at noon, low, night.</summary>
    [Export] public Color NoonSkyTop { get => _noonTop; set { _noonTop = value; Apply(); } }
    [Export] public Color NoonSkyHorizon { get => _noonHor; set { _noonHor = value; Apply(); } }
    [Export] public Color LowSkyTop { get => _lowTop; set { _lowTop = value; Apply(); } }
    [Export] public Color LowSkyHorizon { get => _lowHor; set { _lowHor = value; Apply(); } }
    [Export] public Color NightSkyTop { get => _nightTop; set { _nightTop = value; Apply(); } }
    [Export] public Color NightSkyHorizon { get => _nightHor; set { _nightHor = value; Apply(); } }
    /// <summary>Optional: a MeshInstance3D whose surface override ShaderMaterials carry a sunset_mix uniform (the game's painted sky, 278): set to Warmth.</summary>
    [Export] public NodePath SkySheets = new();

    [ExportGroup("A follower")]
    /// <summary>Optional: a Node3D moved with the sun's lean (277b's RoofShadow ring): FollowerAnchor + the light's heading x FollowerHeight x tan(90 - elevation).</summary>
    [Export] public NodePath Follower = new();
    [Export] public Vector3 FollowerAnchor = new(0f, 20f, 0f);
    /// <summary>The height the follower stands in for (the room's roof: 40.4 m over the ring).</summary>
    [Export] public float FollowerHeight = 40.4f;
    [Export] public bool DebugPrint;

    /// <summary>The sun's elevation now, degrees (negative at night).</summary>
    public float ElevationDeg { get; private set; }
    /// <summary>0 = the noon colours, 1 = the low-sun colours.</summary>
    public float Warmth { get; private set; }
    /// <summary>1 = the sun is up, 0 = night.</summary>
    public float Daylight { get; private set; }
    /// <summary>The direction the sun's light travels.</summary>
    public Vector3 LightDirection { get; private set; } = Vector3.Down;
    public bool Applied { get; private set; }

    private bool _enabled = true;
    private float _hour = 12f;
    private PathKind _path = PathKind.Arc;
    private float _heading = 150f, _noonElev = 60f, _lowElev = 0f;
    private bool _mirror;
    private Color _noonSun = new(1f, 0.97f, 0.92f), _lowSun = new(1f, 0.62f, 0.34f);
    private float _noonEnergy = 0.85f, _lowEnergy = 0.85f, _noonAngular = 0.6f, _lowAngular = 1.2f;
    private float _warmStart = 25f, _warmEnd = 2f, _nightBelow = -6f;
    private Color _noonAmb = new(0.6f, 0.7f, 0.92f), _lowAmb = new(0.5f, 0.44f, 0.64f), _nightAmb = new(0.12f, 0.14f, 0.24f);
    private float _noonAmbE = 0.4f, _lowAmbE = 0.3f, _nightAmbE = 0.25f;
    private Color _noonTop = new(0.2f, 0.44f, 0.88f), _noonHor = new(0.68f, 0.8f, 0.95f);
    private Color _lowTop = new(0.42f, 0.32f, 0.6f), _lowHor = new(1f, 0.58f, 0.3f);
    private Color _nightTop = new(0.03f, 0.04f, 0.1f), _nightHor = new(0.1f, 0.1f, 0.2f);

    public override void _Ready()
    {
        Apply();
        SetProcess(!Engine.IsEditorHint());
        SetProcessUnhandledKeyInput(!Engine.IsEditorHint());
    }

    public override void _Process(double delta)
    {
        if (!Running || Engine.IsEditorHint()) return;
        Hour = Mathf.PosMod(_hour + (float)delta * HoursPerSecond, 24f);
    }

    /// <summary>281: the debug key. T steps the hour forward by DebugStepHours, Shift + T back; a held key (its echoes) does not repeat. Unhandled-stage, so a
    /// menu that takes the key first keeps it. Prints the hour and where the sun is.</summary>
    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (Engine.IsEditorHint() || DebugKey == Key.None) return;
        if (@event is not InputEventKey key || !key.Pressed || key.Echo || key.Keycode != DebugKey) return;
        float step = key.ShiftPressed ? -DebugStepHours : DebugStepHours;
        Hour = Mathf.PosMod(_hour + step, 24f);
        GD.Print($"[SMS 281] {Name}: {DebugKey}{(key.ShiftPressed ? " (Shift, back)" : "")} -> {Describe()}");
        GetViewport()?.SetInputAsHandled();
    }

    /// <summary>One line: the hour as a clock, the part of the day, the sun's elevation and heading, the colour blends, the sun's colour and energy.</summary>
    public string Describe()
    {
        int hh = Mathf.PosMod(Mathf.FloorToInt(_hour), 24);
        int mm = Mathf.RoundToInt((_hour - Mathf.Floor(_hour)) * 60f);
        if (mm >= 60) { mm = 0; hh = (hh + 1) % 24; }
        if (!_enabled) return $"Hour {_hour:F2} ({hh:D2}:{mm:D2}) -- Enabled is OFF: the hour changed, the lights did not (tick Enabled on this node)";
        float noon = (SunriseHour + SunsetHour) * 0.5f;
        string part = Daylight < 0.5f ? "night" : Warmth > 0.5f ? (_hour < noon ? "sunrise" : "sunset")
            : Mathf.Abs(_hour - noon) <= 0.5f ? "noon" : _hour < noon ? "morning" : "afternoon";
        Vector3 toSun = -LightDirection;
        float headingDeg = Mathf.RadToDeg(Mathf.Atan2(toSun.X, toSun.Z));
        string where = ElevationDeg >= 0f ? $"{ElevationDeg:F1} deg up" : $"{-ElevationDeg:F1} deg under the horizon";
        var sun = GetNodeOrNull<DirectionalLight3D>(Sun);
        string sunText = sun != null ? $"colour ({sun.LightColor.R:F2}, {sun.LightColor.G:F2}, {sun.LightColor.B:F2}) x {sun.LightEnergy:F2}" : "no sun node";
        return $"Hour {_hour:F2} ({hh:D2}:{mm:D2}, {part}) -- the sun {where} toward heading {headingDeg:F0}, its light runs ({LightDirection.X:F2}, {LightDirection.Y:F2}, {LightDirection.Z:F2}); warmth {Warmth:F2}, daylight {Daylight:F2}; {sunText}";
    }

    /// <summary>Puts the sun, the fill, the sky and the follower where the hour says. Safe to call any time; a no-op until the node is in a tree.</summary>
    public void Apply()
    {
        Applied = false;
        if (!_enabled || !IsInsideTree()) return;
        var sun = GetNodeOrNull<DirectionalLight3D>(Sun);
        // the hour angle: -90 deg at sunrise, 0 at noon, +90 at sunset, beyond that night
        float noon = (SunriseHour + SunsetHour) * 0.5f;
        float half = Mathf.Max(0.1f, (SunsetHour - SunriseHour) * 0.5f);
        float h = (_hour - noon) / half * (Mathf.Pi * 0.5f);
        float hd = Mathf.DegToRad(_heading);
        Vector3 a = new(Mathf.Sin(hd), 0f, Mathf.Cos(hd));          // toward the noon sun, horizontal
        Vector3 w = a.Cross(Vector3.Up);                              // the side the sun sets on
        if (_mirror) w = -w;
        Vector3 p;                                                    // toward the sun
        float colourElev;                                             // the elevation the colours follow
        if (_path == PathKind.Arc)
        {
            float en = Mathf.DegToRad(_noonElev);
            Vector3 pNoon = a * Mathf.Cos(en) + Vector3.Up * Mathf.Sin(en);
            p = (pNoon * Mathf.Cos(h) + w * Mathf.Sin(h)).Normalized();
            float elev = Mathf.RadToDeg(Mathf.Asin(Mathf.Clamp(p.Y, -1f, 1f)));
            if (elev >= 0f && elev < _lowElev)
            {   // raised to the floor, the azimuth kept
                Vector3 az = new Vector3(p.X, 0f, p.Z);
                az = az.LengthSquared() > 1e-8f ? az.Normalized() : a;
                float el = Mathf.DegToRad(_lowElev);
                p = az * Mathf.Cos(el) + Vector3.Up * Mathf.Sin(el);
                elev = _lowElev;
            }
            ElevationDeg = elev;
            colourElev = elev;
        }
        else
        {
            float t = Mathf.Clamp(Mathf.Abs(h) / (Mathf.Pi * 0.5f), 0f, 1f);
            float elev = Mathf.Lerp(_noonElev, _lowElev, t);
            float el = Mathf.DegToRad(elev);
            p = a * Mathf.Cos(el) + Vector3.Up * Mathf.Sin(el);
            ElevationDeg = elev;
            colourElev = 90f * Mathf.Cos(h);                          // what an overhead arc would show at this hour: 90 at noon, 0 at sunrise / sunset, below at night
        }
        LightDirection = -p;
        Warmth = Mathf.SmoothStep(_warmStart, _warmEnd, colourElev);  // 0 high, 1 at WarmEnd and below (SmoothStep with from > to runs the other way)
        Daylight = Mathf.SmoothStep(_nightBelow, 0f, colourElev);     // 1 at the horizon and above, 0 at NightBelow
        if (sun != null)
        {
            Vector3 up = Mathf.Abs(LightDirection.Y) > 0.999f ? Vector3.Forward : Vector3.Up;
            sun.GlobalBasis = Basis.LookingAt(LightDirection, up);
            sun.LightColor = _noonSun.Lerp(_lowSun, Warmth);
            sun.LightEnergy = Mathf.Lerp(_noonEnergy, _lowEnergy, Warmth) * Daylight;
            sun.LightAngularDistance = Mathf.Lerp(_noonAngular, _lowAngular, Warmth);
        }
        var we = GetNodeOrNull<WorldEnvironment>(Environment);
        var env = we?.Environment;
        if (env != null)
        {
            Color dayAmb = _noonAmb.Lerp(_lowAmb, Warmth);
            env.AmbientLightColor = _nightAmb.Lerp(dayAmb, Daylight);
            env.AmbientLightEnergy = Mathf.Lerp(_nightAmbE, Mathf.Lerp(_noonAmbE, _lowAmbE, Warmth), Daylight);
            if (env.Sky?.SkyMaterial is ProceduralSkyMaterial sky)
            {
                Color top = _nightTop.Lerp(_noonTop.Lerp(_lowTop, Warmth), Daylight);
                Color hor = _nightHor.Lerp(_noonHor.Lerp(_lowHor, Warmth), Daylight);
                sky.SkyTopColor = top;
                sky.SkyHorizonColor = hor;
                sky.GroundHorizonColor = hor;
            }
        }
        if (SkySheets != null && !SkySheets.IsEmpty && GetNodeOrNull<MeshInstance3D>(SkySheets) is MeshInstance3D sheets)
        {
            for (int i = 0; i < sheets.GetSurfaceOverrideMaterialCount(); i++)
            {
                if (sheets.GetSurfaceOverrideMaterial(i) is ShaderMaterial sm && sm.GetShaderParameter("sunset_mix").VariantType != Variant.Type.Nil)
                    sm.SetShaderParameter("sunset_mix", Warmth);
            }
        }
        if (Follower != null && !Follower.IsEmpty && GetNodeOrNull<Node3D>(Follower) is Node3D follower)
        {
            Vector3 heading = new Vector3(LightDirection.X, 0f, LightDirection.Z);
            heading = heading.LengthSquared() > 1e-8f ? heading.Normalized() : Vector3.Zero;
            float tilt = Mathf.DegToRad(Mathf.Clamp(90f - ElevationDeg, 0f, 89f));
            follower.Position = FollowerAnchor + heading * FollowerHeight * Mathf.Tan(tilt);
        }
        Applied = true;
        if (DebugPrint) GD.Print($"[SMS 280] {Name}: {Describe()}");
    }
}
