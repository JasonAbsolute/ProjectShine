using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 320: THE BOLTS -- phase 2's OWN attack for the two of him (run by <see cref="SmsUltimate"/> as the duo's other kinds are; the final
/// phase's ultimate never does it). Jaysonn: "we need a attack for phase two that only happens in phase two instead of the lick attack"; "they
/// charge up lighting bolts and pick 8 rnadom spots on the battled field and then strike in those spots. like the lighting attack in luigis
/// mansion 3" (there King Boo's crown calls a run of lightning bolts down on rings that light on the floor).
/// The beats (King Boo's knobs, "The DUO (320): the BOLTS"):
///   0  the GATHER (BoltsGatherSeconds): they laugh together, their crowns flaring; they vanish and come in side by side ACROSS THE ARENA'S
///      MIDDLE FROM MARIO (BoltsRingRadius from it, BoltsSpread degrees apart), at their hover, facing the middle -- both of them in the picture.
///   1  the CHARGE (BoltsChargeSeconds): each goes stiff and sinks into a crouch (BoltsOwnClip: the ghost lightning's jolt), his crown pulsing
///      quicker and quicker in the lightning's colour, and a BALL OF LIGHTNING swells between the two of them (BoltsOrbSize), fed by an arc
///      of lightning from each one's crown -- it flares as every bolt comes down.
///   2  the VOLLEYS (BoltsVolleys). Each: BoltsCount RINGS light on the floor one after another (BoltsMarkStagger apart) -- the first on the spot
///      Mario stands on (BoltsOnMario), some about him (BoltsNear within BoltsNearRadius), the rest anywhere on the stone, all picked afresh --
///      and each is STRUCK by a bolt out of the sky the volley's tell after it lit (BoltsTells), in the order they lit: the crouch snaps as the
///      first comes down. Mario within the bolt's reach of a ring's middle as it is struck (BoltsRadius x BoltsHitK: a little inside the light)
///      is SHOCKED -- there is no jumping a bolt. A pause (BoltsGapSeconds), and the next volley, on a shorter tell.
///   3  AFTER (BoltsAfterSeconds): they laugh, and everyone is back in his wait where he hangs.
/// From the charge on either of them can be hit by a swung Bomb Boo: the REAL one hit, it is called off (he takes the hit as ever); a fake laughs
/// it off and crouches again.
/// </summary>
public partial class SmsUltimateBolts : SmsUltimate
{
    public override string KindName => "Bolts";
    public const string BoltShaderPath = "res://assets/Sms/Rematch/GhostBolt.gdshader", ArcShaderPath = "res://assets/Sms/Rematch/GhostLightning.gdshader";
    private const string WaitClip = "btelesa_wait";

    /// <summary>One bolt of a volley: its spot on the floor, when (the volley's seconds) its ring lights and when it is struck, whether it is the
    /// one on Mario's spot; its ring.</summary>
    private sealed class Bolt
    {
        public Vector3 At; public float MarkAt, StrikeAt; public bool OnMario, Marked, Struck;
        public SmsFloorMark Mark;
    }
    private readonly List<Bolt> _bolts = new();
    private readonly List<Vector3> _spots = new();
    private readonly List<MeshInstance3D> _arcs = new(); private readonly List<ShaderMaterial> _arcMats = new();
    private int _volley = -1; private float _volleyT, _gapT = -1f, _crackleT, _crackleNext = 0.2f, _kick, _pulse;
    private bool _poofedOut, _crouched, _snapped, _opened, _recrouched, _out;
    private Shader _boltShader; private Texture2D _boltTex;
    private Node3D _orb; private MeshInstance3D _orbGlow, _orbStar; private StandardMaterial3D _orbGlowMat, _orbStarMat; private float _fxT;

    /// <summary>For the drives: how many volleys there are to be and how many are through; the volley under way (-1 none) and its seconds; its bolts
    /// -- how many, and of each its spot, whether its ring is lit, whether it has been struck, whether it is the one on Mario's spot, and the
    /// volley's second it lights and is struck at; a ring's radius and the bolt's reach; the bolts come down in all, and how many of them got
    /// Mario; where each of them hangs; whether they have come in; the arcs between the crowns.</summary>
    public int Volleys => Mathf.Clamp(Boss.BoltsVolleys, 1, 5);
    public int VolleysMade { get; private set; }
    public int VolleyNow => _volley;
    public float VolleyTime => _volleyT;
    public int BoltCount => _bolts.Count;
    public Vector3 BoltAt(int i) => i >= 0 && i < _bolts.Count ? _bolts[i].At : Vector3.Zero;
    public bool BoltLit(int i) => i >= 0 && i < _bolts.Count && _bolts[i].Marked;
    public bool BoltStruck(int i) => i >= 0 && i < _bolts.Count && _bolts[i].Struck;
    public bool BoltOnMario(int i) => i >= 0 && i < _bolts.Count && _bolts[i].OnMario;
    public float BoltLitAt(int i) => i >= 0 && i < _bolts.Count ? _bolts[i].MarkAt : -1f;
    public float BoltStrikeAt(int i) => i >= 0 && i < _bolts.Count ? _bolts[i].StrikeAt : -1f;
    public float Radius => Mathf.Max(1f, Boss.BoltsRadius);
    public float HitRadius => Radius * Mathf.Clamp(Boss.BoltsHitK, 0.3f, 1f);
    public int Strikes { get; private set; }
    public int Shocks { get; private set; }
    public int SpotCount => _spots.Count;
    public Vector3 SpotOf(int i) => i >= 0 && i < _spots.Count ? _spots[i] : Vector3.Zero;
    public bool CameIn { get; private set; }
    public int ArcCount => _arcs.Count;
    /// <summary>The ball of lightning between them: shown now, where, and for how many frames so far.</summary>
    public bool OrbShown => _orb != null && IsInstanceValid(_orb) && _orb.Visible;
    public Vector3 OrbAt => _orb != null && IsInstanceValid(_orb) ? _orb.GlobalPosition : Vector3.Zero;
    public int OrbFrames { get; private set; }

    private static float Pick(float[] list, int i, float otherwise) => list == null || list.Length == 0 ? otherwise : list[Mathf.Min(i, list.Length - 1)];
    private static Vector3 Rgb(Color c) => new(c.R, c.G, c.B);
    private static Texture2D FxTex(string name) { string p = $"res://assets/Sms/Fx/tex/{name}.png"; return ResourceLoader.Exists(p) ? GD.Load<Texture2D>(p) : null; }
    private static StandardMaterial3D AddMat(Texture2D tex, Color color, bool billboard) => new()
    {
        Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
        CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, AlbedoTexture = tex, AlbedoColor = color,
        BillboardMode = billboard ? BaseMaterial3D.BillboardModeEnum.Enabled : BaseMaterial3D.BillboardModeEnum.Disabled, BillboardKeepScale = billboard, VertexColorUseAsAlbedo = true
    };
    private float YawToMiddle(Vector3 from) => MathF.Atan2(_centre.X - from.X, _centre.Z - from.Z);
    private string Clip => Boss.BoltsOwnClip;

    protected override void OnBegin()
    {
        int n = _all.Count;
        // the spots: at his hover, side by side in an arc ACROSS THE MIDDLE FROM MARIO, facing it -- neither comes in over his head, and both are
        // in the picture; which of them is the real one's is drawn afresh
        Vector3 away = _centre - _mario.GlobalPosition; away.Y = 0f;
        float a0 = away.LengthSquared() > 1f ? MathF.Atan2(away.X, away.Z) : (float)(_rng.NextDouble() * Math.Tau);
        float apart = Mathf.Min(Mathf.DegToRad(Mathf.Max(20f, Boss.BoltsSpread)), MathF.Tau / Mathf.Max(1, n));
        float ring = Mathf.Clamp(Boss.BoltsRingRadius, 8f, Mathf.Max(8f, _stoneR - 3f));
        for (int i = 0; i < n; i++)
        {
            float a = a0 + (i - (n - 1) * 0.5f) * apart;
            _spots.Add(new Vector3(_centre.X + MathF.Sin(a) * ring, _floorY + _hover, _centre.Z + MathF.Cos(a) * ring));
        }
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (_spots[i], _spots[j]) = (_spots[j], _spots[i]); }      // (the list is in everyone's order: the real one's is _spots[0])
        _boltShader = ResourceLoader.Exists(BoltShaderPath) ? GD.Load<Shader>(BoltShaderPath) : null;
        _boltTex = FxTex("biri_l1");
        if (_boltShader == null) GD.PushWarning($"[SMS ultimate] {Name}: no {BoltShaderPath} -- the bolts come down as plain quads");
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) b.UltGlow(Boss.BoltsColor, 1.6f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the BOLTS -- {n} of him {ring:F1} m from the middle (the real one's spot {_spots[0]}); {Volleys} volley(s) of {Mathf.Clamp(Boss.BoltsCount, 1, 16)} bolts, rings {Radius:F1} m in radius (the bolt reaches {HitRadius:F1} m), {Mathf.Clamp(Boss.BoltsOnMario, 0, 3)} on Mario's spot and {Mathf.Max(0, Boss.BoltsNear)} within {Boss.BoltsNearRadius:F1} m of him a volley");
    }

    protected override void Tick(float dt)
    {
        float t = StageTime;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: ChargeTick(t, dt); break;
            case 2: VolleysTick(dt); break;
            case 3: AfterTick(t); break;
        }
        ArcsTick(dt);
    }

    // ---- 0: the gather: the chorus, the crowns, gone -- and in at their spots ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.8f, Boss.BoltsGatherSeconds * Pace);
        float tOut = 0.35f * g, tGone = 0.55f * g, tIn = 0.85f * g;
        float flare = 1.6f * (1f - Ease(t, 0f, tGone));
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.BoltsColor, flare); }
        }
        else
        {
            if (!_poofedOut)
            {
                _poofedOut = true;
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    b.UltPoofOut();
                    b.UltPlace(_spots[i], YawToMiddle(_spots[i])); b.UltFade(0f); b.UltGlow(Boss.BoltsColor, 0f); b.UltHittable(false);
                    b.UltClip(WaitClip);
                    b.UltPoofIn();
                }
            }
            float k = Ease(t, tGone, tIn);
            foreach (var b in _all) if (InIt(b)) b.UltFade(k);
            CameIn = k >= 1f;
        }
        if (t >= g) BeginCharge();
    }

    // ---- 1: the charge: stiff, the crouch, the crowns quicker and quicker, lightning from crown to crown ----
    private void BeginCharge()
    {
        NextStage(1);
        float c = Mathf.Max(0.4f, Boss.BoltsChargeSeconds);
        foreach (var b in _all)
        {
            if (!InIt(b)) continue;
            b.UltFade(1f); b.UltHittable(true);
            if (!b.UltStretch(Clip, "", "wide", c * 0.45f)) b.UltClip(WaitClip);
        }
        MakeArcs();
        Boss.UltSound(Boss.BoltsChargeSe, Boss.BoltsDb, 1f);
        _pulse = 0f; _crackleT = 0f;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the CHARGE -- {c:F2} s; a ball of lightning between them, {_arcs.Count} arc(s) from their crowns feeding it");
    }
    private void ChargeTick(float t, float dt)
    {
        float c = Mathf.Max(0.4f, Boss.BoltsChargeSeconds), k = Mathf.Clamp(t / c, 0f, 1f);
        if (!_crouched && t >= c * 0.45f)
        {
            _crouched = true;
            foreach (var b in _all) if (InIt(b)) b.UltStretch(Clip, "wide", "set", c * 0.55f);
        }
        // the crowns: a pulse that quickens through the charge
        _pulse += dt * Mathf.Lerp(3f, 11f, k) * MathF.Tau;
        float glow = Mathf.Lerp(0.45f, 1.25f, 0.5f + 0.5f * MathF.Sin(_pulse - MathF.PI / 2f)) * Mathf.Lerp(0.6f, 1f, k);
        foreach (var b in _all) if (InIt(b)) b.UltGlow(Boss.BoltsColor, glow);
        CrackleTick(dt, Mathf.Lerp(0.45f, 0.2f, k));
        if (t >= c) { NextStage(2); BeginVolley(0); }
    }
    /// <summary>The lightning's short crackle now and then, from one of them or the other.</summary>
    private void CrackleTick(float dt, float every)
    {
        _crackleT += dt;
        if (_crackleT < _crackleNext) return;
        _crackleT = 0f; _crackleNext = every * (0.7f + 0.6f * (float)_rng.NextDouble());
        var who = _all[_rng.Next(_all.Count)];
        if (InIt(who)) who.UltSound(Boss.BoltsCrackleSe, Boss.BoltsDb - 3f, 0.85f + 0.3f * (float)_rng.NextDouble());
    }

    // ---- what they charge: a BALL OF LIGHTNING between them (a glow and a star of light, swelling through the charge), fed by a band of the
    // ghost lightning's own arcs from each one's crown -- from the charge to the end ----
    private void MakeArcs()
    {
        var parent = FxParent; if (parent == null) return;
        Color bright = Boss.BoltsColor;
        _orb = new Node3D { Name = "BoltsOrb", TopLevel = true, Visible = false };
        parent.AddChild(_orb);
        _orbGlowMat = AddMat(FxTex("glow4"), new Color(bright.R, bright.G, bright.B, 0.6f), true);
        _orbStarMat = AddMat(FxTex("hitmrk1"), new Color(1f, 1f, 0.92f, 0.9f), true);
        _orbGlow = new MeshInstance3D { Name = "Glow", Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = _orbGlowMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        _orbStar = new MeshInstance3D { Name = "Star", Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = _orbStarMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        _orb.AddChild(_orbGlow); _orb.AddChild(_orbStar);
        var shader = ResourceLoader.Exists(ArcShaderPath) ? GD.Load<Shader>(ArcShaderPath) : null;
        if (shader == null) return;
        for (int i = 0; i < _all.Count; i++)
        {
            var mat = new ShaderMaterial { Shader = shader };
            mat.SetShaderParameter("bolt_tex", _boltTex); mat.SetShaderParameter("color_a", Rgb(Boss.BoltsColor)); mat.SetShaderParameter("color_b", Rgb(Boss.BoltsColorDeep));
            mat.SetShaderParameter("rows", 2f); mat.SetShaderParameter("stretch", 3.2f); mat.SetShaderParameter("intensity", 0f); mat.SetShaderParameter("flicker", 0.45f);
            mat.SetShaderParameter("floor_glow", 0f); mat.SetShaderParameter("end_glow", 1.4f); mat.SetShaderParameter("warn", 0f); mat.SetShaderParameter("flash", 0f);
            mat.SetShaderParameter("seed", 3f + i);
            var arc = new MeshInstance3D { Name = $"BoltsArc{i + 1}", TopLevel = true, Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = mat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false };
            parent.AddChild(arc);
            _arcs.Add(arc); _arcMats.Add(mat);
        }
    }
    private void ArcsTick(float dt)
    {
        _kick = Mathf.Max(0f, _kick - dt * 5f); _fxT += dt;
        if (_orb == null || !IsInstanceValid(_orb)) return;
        // how strong: up through the charge, full through the volleys (a kick at every bolt), away through the after
        float c = Mathf.Max(0.4f, Boss.BoltsChargeSeconds);
        float k = Stage == 1 ? Mathf.Lerp(0.15f, 1f, Mathf.Clamp(StageTime / c, 0f, 1f)) : Stage == 2 ? 1f : Stage == 3 ? 1f - Ease(StageTime, 0f, 0.35f) : 0f;
        // the ball: between them all at their bodies' height, a little toward the arena's middle (in front of them, as the fight's camera sees it)
        Vector3 mid = Vector3.Zero; int n = 0; bool shown = true;
        foreach (var b in _all) { if (!InIt(b)) continue; mid += b.BodyPoint; n++; if (b.OpacityShown < 0.5f) shown = false; }
        bool on = k > 0.01f && n > 0 && shown;
        _orb.Visible = on;
        if (!on) { foreach (var arc in _arcs) if (arc != null && IsInstanceValid(arc)) arc.Visible = false; return; }
        mid /= n;
        Vector3 inward = _centre - mid; inward.Y = 0f;
        inward = inward.LengthSquared() > 0.01f ? inward.Normalized() : Vector3.Zero;
        Vector3 at = mid + inward * Mathf.Max(0f, Boss.BoltsOrbForward) + Vector3.Up * Boss.BoltsOrbLift;
        _orb.GlobalPosition = at;
        float size = Mathf.Max(0.5f, Boss.BoltsOrbSize) * (0.25f + 0.75f * k) * (1f + 0.1f * MathF.Sin(_fxT * 41f) + 0.35f * _kick);
        _orbGlow.Scale = Vector3.One * (size * 1.7f); _orbStar.Scale = Vector3.One * (size * (0.85f + 0.25f * MathF.Sin(_fxT * 23f)));
        Color bright = Boss.BoltsColor;
        _orbGlowMat.AlbedoColor = new Color(bright.R, bright.G, bright.B, Mathf.Clamp(0.35f + 0.3f * k + 0.3f * _kick, 0f, 1f));
        _orbStarMat.AlbedoColor = new Color(1f, 1f, 0.92f, Mathf.Clamp(0.5f + 0.4f * k + 0.3f * _kick, 0f, 1f));
        OrbFrames++;
        // the arcs: from each crown to the ball
        for (int i = 0; i < _arcs.Count; i++)
        {
            var arc = _arcs[i]; if (arc == null || !IsInstanceValid(arc)) continue;
            var a = _all[i];
            bool lit = InIt(a) && a.OpacityShown > 0.5f;
            arc.Visible = lit;
            if (!lit) continue;
            Vector3 pa = a.CrownFxPoint, d = at - pa; float len = d.Length();
            if (len < 0.5f) { arc.Visible = false; continue; }
            Vector3 x = d / len, z = x.Cross(Vector3.Up);
            z = z.LengthSquared() > 1e-4f ? z.Normalized() : Vector3.Forward;
            Vector3 y = z.Cross(x).Normalized();
            arc.GlobalTransform = new Transform3D(new Basis(x * len, y * 1.9f, z), (pa + at) * 0.5f);
            _arcMats[i].SetShaderParameter("intensity", 1.5f * k + 0.9f * _kick);
            _arcMats[i].SetShaderParameter("flash", Mathf.Clamp(_kick * 0.6f, 0f, 1f));
        }
    }
    private void FreeArcs()
    {
        foreach (var arc in _arcs) if (arc != null && IsInstanceValid(arc)) arc.QueueFree();
        _arcs.Clear(); _arcMats.Clear();
        if (_orb != null && IsInstanceValid(_orb)) _orb.QueueFree();
        _orb = null;
    }

    // ---- 2: the volleys ----
    /// <summary>A volley begins: its spots picked afresh -- the first on the spot Mario stands on, some about him, the rest anywhere on the stone,
    /// no two rings' middles nearer than BoltsApart of a ring's width -- and when each lights and is struck.</summary>
    private void BeginVolley(int v)
    {
        ClearBolts();
        _volley = v; _volleyT = 0f; _gapT = -1f; _snapped = false; _opened = false;
        int n = Mathf.Clamp(Boss.BoltsCount, 1, 16);
        float r = Radius, tell = Mathf.Max(0.3f, Pick(Boss.BoltsTells, v, 1f)), stagger = Mathf.Clamp(Boss.BoltsMarkStagger, 0f, 0.3f);
        float apart = 2f * r * Mathf.Clamp(Boss.BoltsApart, 0f, 1.5f), field = Mathf.Max(1f, _stoneR - r * 0.6f), nearR = Mathf.Max(r * 1.7f, Boss.BoltsNearRadius);
        int onMario = Mathf.Clamp(Boss.BoltsOnMario, 0, Mathf.Min(3, n)), near = Mathf.Clamp(Boss.BoltsNear, 0, n - onMario);
        Vector3 mp = _mario.GlobalPosition; mp.Y = _floorY;
        var pts = new List<Vector3>();
        for (int i = 0; i < n; i++)
        {
            Vector3 p = mp; bool ok = false;
            for (int tries = 0; tries < 60 && !ok; tries++)
            {
                if (i == 0 && onMario > 0) p = mp;                                                                  // the spot he stands on
                else if (i < onMario) p = mp + Around(r * 1.7f, r * 2.2f);                                          // (more than one "on" him: hard by the first)
                else if (i < onMario + near) p = mp + Around(r * 1.7f, nearR);                                      // about him
                else { float a = (float)(_rng.NextDouble() * Math.Tau), d = field * MathF.Sqrt((float)_rng.NextDouble()); p = _centre + new Vector3(MathF.Sin(a) * d, 0f, MathF.Cos(a) * d); }   // anywhere on the stone
                p.Y = _floorY;
                Vector3 off = p - _centre; off.Y = 0f;
                if (off.Length() > field) { if (i == 0 && onMario > 0) { ok = true; break; } p = _centre + off.Normalized() * field; p.Y = _floorY; }
                ok = i == 0 && onMario > 0;
                if (!ok) { ok = true; foreach (var q in pts) if (Flat(p, q) < apart) { ok = false; break; } }
            }
            pts.Add(p);
        }
        // the order they light in: the one on Mario first (he has the tell and no more), the rest drawn afresh
        int first = onMario > 0 ? 1 : 0;
        for (int i = n - 1; i > first; i--) { int j = first + _rng.Next(i - first + 1); (pts[i], pts[j]) = (pts[j], pts[i]); }
        for (int i = 0; i < n; i++) _bolts.Add(new Bolt { At = pts[i], OnMario = onMario > 0 && i == 0, MarkAt = i * stagger, StrikeAt = i * stagger + tell });
        // their bodies: from the crouch (the charge's, or the pause's before a later volley) into the build -- it snaps as the first bolt comes down
        _recrouched = false;
        foreach (var b in _all) if (InIt(b)) b.UltStretch(Clip, "set", "clap", tell);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: volley {v + 1} of {Volleys}: {n} ring(s), {stagger:F2} s apart, each struck {tell:F2} s after it lights; the first at {pts[0]}{(onMario > 0 ? " (Mario's spot)" : "")}");
    }
    /// <summary>A flat offset between two distances, any way round.</summary>
    private Vector3 Around(float from, float to)
    {
        float a = (float)(_rng.NextDouble() * Math.Tau), d = Mathf.Lerp(from, Mathf.Max(from, to), (float)_rng.NextDouble());
        return new Vector3(MathF.Sin(a) * d, 0f, MathF.Cos(a) * d);
    }
    private void VolleysTick(float dt)
    {
        _volleyT += dt;
        bool all = _bolts.Count > 0;
        foreach (var b in _bolts) { BoltTick(b); if (!b.Struck) all = false; }
        foreach (var k in _all) if (InIt(k)) k.UltGlow(Boss.BoltsColor, 1.05f + 0.75f * _kick);
        CrackleTick(dt, 0.3f);
        if (!all) return;
        if (_gapT < 0f) { _gapT = 0f; VolleysMade++; }
        _gapT += dt;
        bool last = _volley + 1 >= Volleys;
        float gap = Mathf.Max(0.15f, Boss.BoltsGapSeconds), open = Mathf.Min(0.35f, gap * 0.45f);
        // the volley down, they spring open again and sink back into the crouch for the next, through the pause -- at the clip's own pace when the
        // pause is 0.8 s (the last volley goes down into the wait instead, through the after)
        if (!last && !_opened) { _opened = true; foreach (var k in _all) if (InIt(k)) k.UltStretch(Clip, "clap", "open", open); }
        if (!last && !_recrouched && _gapT >= open) { _recrouched = true; foreach (var k in _all) if (InIt(k)) k.UltStretch(Clip, "wide", "set", gap - open); }
        if (_gapT < (last ? 0.15f : gap)) return;
        if (!last) BeginVolley(_volley + 1);
        else { ClearBolts(); NextStage(3); }
    }
    private void BoltTick(Bolt b)
    {
        if (b.Struck) return;
        if (!b.Marked)
        {
            if (_volleyT < b.MarkAt) return;
            b.Marked = true;
            b.Mark = SmsFloorMark.Disc(FxParent, b.At, Radius, Boss.BoltsMarkColor, "BoltsRing");
            b.Mark.Param("fill", 0.1f); b.Mark.Param("edge", 1.0f); b.Mark.Param("edge_m", 0.4f);
        }
        float into = _volleyT - b.MarkAt, tell = Mathf.Max(0.05f, b.StrikeAt - b.MarkAt), k = Mathf.Clamp(into / tell, 0f, 1f);
        if (b.Mark != null && IsInstanceValid(b.Mark))
        {
            // the ring: up in a frame or two, then filling and brightening to the strike
            b.Mark.Alpha(Ease(into, 0f, 0.07f)); b.Mark.Pulse(0.15f + 0.75f * k * k); b.Mark.Param("fill", Mathf.Lerp(0.1f, 0.5f, k * k));
        }
        if (_volleyT >= b.StrikeAt) Strike(b);
    }
    /// <summary>A bolt comes down on its ring: the bolt, the flash at its foot, the ring along the floor and the sparks; the ring's light goes out;
    /// Mario within its reach is shocked.</summary>
    private void Strike(Bolt b)
    {
        b.Struck = true; Strikes++; _kick = 1f;
        int nth = _bolts.IndexOf(b);
        if (!_snapped) { _snapped = true; Boss.UltSound(Boss.BoltsStrikeSe, Boss.BoltsDb, 1f + 0.05f * _volley); SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.22f); }
        else if (nth == _bolts.Count / 2 && _all.Count > 1 && InIt(_all[1])) _all[1].UltSound(Boss.BoltsStrikeSe, Boss.BoltsDb - 2f, 1.12f);
        if (b.Mark != null && IsInstanceValid(b.Mark)) { b.Mark.Pulse(1f); b.Mark.Param("fill", 0.9f); b.Mark.FadeOut(0.3f); b.Mark = null; }
        BoltFx(b.At);
        Vector3 mp = _mario.GlobalPosition;
        float off = Flat(mp, b.At);
        if (off <= HitRadius && ShockMario())
        {
            Shocks++;
            SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.5f);
            if (Debug) GD.Print($"[SMS ultimate] {Name}: a bolt SHOCKS Mario ({off:F1} m from its ring's middle; it reaches {HitRadius:F1}) -- volley {_volley + 1}, bolt {nth + 1}{(b.OnMario ? ", the one on his spot" : "")}");
        }
    }
    /// <summary>The lightning has Mario: the shock (TakeShock: not while he is hurt, down or still flashing from the last hit). True = it landed.</summary>
    private bool ShockMario()
    {
        var m = _mario;
        if (m == null || !IsInstanceValid(m) || m.stateOfMario == Mario.MarioState.hurt || m.stateOfMario == Mario.MarioState.dead) return false;
        int hp = m.SmsHP;
        m.TakeShock();
        bool hit = m.SmsHP < hp || m.stateOfMario == Mario.MarioState.hurt;
        if (hit) { MarioHits++; if (!string.IsNullOrEmpty(Boss.BoltsHitSe)) SmsActorSound.Attach(m)?.Play(Boss.BoltsHitSe); }
        return hit;
    }
    /// <summary>The bolt itself and what it throws up: two crossed quads from the floor to the sky (GhostBolt.gdshader), dying away over
    /// BoltsBoltSeconds; a flash at its foot; a ring racing out along the floor; sparks flung up. All of it frees itself.</summary>
    private void BoltFx(Vector3 at)
    {
        var parent = FxParent; if (parent == null) return;
        float w = Mathf.Max(0.5f, Boss.BoltsBoltWidth), h = Mathf.Max(4f, Boss.BoltsBoltHeight), life = Mathf.Max(0.08f, Boss.BoltsBoltSeconds), r = Radius;
        Color bright = Boss.BoltsColor;
        var root = new Node3D { Name = "BoltsBolt", TopLevel = true };
        parent.AddChild(root);
        root.GlobalPosition = new Vector3(at.X, _floorY, at.Z);
        root.Rotation = new Vector3(0f, (float)(_rng.NextDouble() * Math.PI), 0f);
        // the bolt
        ShaderMaterial mat = null; StandardMaterial3D plain = null;
        if (_boltShader != null)
        {
            mat = new ShaderMaterial { Shader = _boltShader };
            mat.SetShaderParameter("bolt_tex", _boltTex); mat.SetShaderParameter("color_a", Rgb(Boss.BoltsColor)); mat.SetShaderParameter("color_b", Rgb(Boss.BoltsColorDeep));
            mat.SetShaderParameter("stretch", Mathf.Max(1f, h / 9f)); mat.SetShaderParameter("seed", (float)(_rng.NextDouble() * 10.0)); mat.SetShaderParameter("alpha", 1f);
        }
        else plain = AddMat(null, new Color(bright.R, bright.G, bright.B, 0.6f), false);
        var quad = new QuadMesh { Size = new Vector2(w, h) };
        for (int k = 0; k < 2; k++)
        {
            var q = new MeshInstance3D { Name = k == 0 ? "A" : "B", Mesh = quad, MaterialOverride = mat != null ? mat : plain, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            root.AddChild(q);
            q.Position = Vector3.Up * (h * 0.5f); q.Rotation = new Vector3(0f, k * MathF.PI * 0.5f, 0f);
        }
        // the flash at its foot
        var flashMat = AddMat(FxTex("hitmrk1"), new Color(1f, 1f, 0.9f, 1f), true);
        var flash = new MeshInstance3D { Name = "Flash", Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = flashMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        root.AddChild(flash); flash.Position = Vector3.Up * 1.2f;
        // the ring along the floor
        var ringMat = AddMat(FxTex("hamonring3_flat"), new Color(bright.R, bright.G, bright.B, 0.9f), false);
        var ring = new MeshInstance3D { Name = "Ring", Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = ringMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        root.AddChild(ring); ring.Position = Vector3.Up * 0.12f; ring.Rotation = new Vector3(-MathF.PI / 2f, 0f, 0f);
        // the sparks
        var sparkMat = AddMat(FxTex("shikaku"), new Color(1f, 1f, 1f, 1f), true);
        var ramp = new GradientTexture1D { Gradient = new Gradient { Offsets = new[] { 0f, 0.5f, 1f }, Colors = new[] { new Color(1f, 1f, 1f, 1f), new Color(bright.R, bright.G, bright.B, 0.9f), new Color(bright.R, bright.G * 0.6f, bright.B * 0.3f, 0f) } } };
        var pm = new ParticleProcessMaterial { EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = 0.5f, Direction = Vector3.Up, Spread = 70f, InitialVelocityMin = 5f, InitialVelocityMax = 13f, Gravity = new Vector3(0f, -22f, 0f), ScaleMin = 0.6f, ScaleMax = 1.3f, ColorRamp = ramp };
        var sparks = new GpuParticles3D { Name = "Sparks", Amount = 14, Lifetime = 0.5, OneShot = true, Explosiveness = 1f, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = new Vector2(0.22f, 0.22f), Material = sparkMat }, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        root.AddChild(sparks); sparks.Position = Vector3.Up * 0.4f; sparks.Emitting = true;
        // all of it runs down and goes
        var tw = root.CreateTween(); tw.SetParallel(true);
        if (mat != null) tw.TweenMethod(Callable.From<float>(a => mat.SetShaderParameter("alpha", a)), 1f, 0f, life).SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        else tw.TweenMethod(Callable.From<float>(a => plain.AlbedoColor = new Color(bright.R, bright.G, bright.B, 0.6f * a)), 1f, 0f, life);
        tw.TweenMethod(Callable.From<float>(k => { flash.Scale = Vector3.One * Mathf.Lerp(r * 0.9f, r * 2.1f, k); flashMat.AlbedoColor = new Color(1f, 1f, 0.9f, 1f - k); }), 0f, 1f, 0.16f);
        tw.TweenMethod(Callable.From<float>(k => { ring.Scale = Vector3.One * Mathf.Max(0.05f, r * 3f * k); ringMat.AlbedoColor = new Color(bright.R, bright.G, bright.B, 0.9f * (1f - k)); }), 0f, 1f, 0.4f);
        tw.Chain().TweenInterval(Mathf.Max(0f, 0.75f - Mathf.Max(life, 0.4f)));
        tw.Chain().TweenCallback(Callable.From(root.QueueFree));
    }
    /// <summary>The volley's rings let go (a ring still lit fades and frees itself).</summary>
    private void ClearBolts()
    {
        foreach (var b in _bolts) if (b.Mark != null && IsInstanceValid(b.Mark) && !b.Mark.Fading) b.Mark.FadeOut(0.2f);
        _bolts.Clear();
    }

    // ---- 3: after: they laugh, down into their waits ----
    private void AfterTick(float t)
    {
        float a = Mathf.Max(0.3f, Boss.BoltsAfterSeconds * Pace);
        if (!_out)
        {
            _out = true;
            Chorus(bossClip: false, fakeClips: false);
            foreach (var b in _all) if (InIt(b)) { b.UltHittable(false); if (!b.UltStretch(Clip, "clap_out", "", a)) b.UltClip(WaitClip); }
        }
        foreach (var b in _all) if (InIt(b)) b.UltGlow(Boss.BoltsColor, 1.05f * (1f - Ease(t, 0f, a * 0.7f)));
        if (t >= a) Finish();
    }

    /// <summary>A fake hit in it has laughed the hit off: back to its spot, and into the crouch again.</summary>
    public override void Rejoin(SmsKingBooRematch fake)
    {
        int i = _all.IndexOf(fake); if (i < 0 || !Running) return;
        fake.UltPlace(_spots[i], YawToMiddle(_spots[i]));
        fake.UltHittable(Stage == 1 || Stage == 2);
        if (Stage == 1 || Stage == 2) { if (!fake.UltStretch(Clip, "wide", "set", 0.3f)) fake.UltClip(WaitClip); }
        else fake.UltClip(WaitClip);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage})");
    }

    protected override void OnOver(bool aborted)
    {
        ClearBolts();
        FreeArcs();
        foreach (var b in _all) if (Live(b)) b.UltGlow(Boss.BoltsColor, 0f);
    }
}
