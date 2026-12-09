using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 321: THE WALL OF BOOS -- phase 2's attack for the two of him in the place of the dash (run by <see cref="SmsUltimate"/> as the duo's
/// other kinds are; the final phase's ultimate never does it). Jaysonn: "i feel the dash attack is not vey good do we have any other ideas?";
/// of the ideas put to him, "i do like wall of boos lets do that for the slide duo attack. since we only need two boos for that".
/// The two King Boos hold the ends of a WALL OF BOOS that spans the whole arena and drive it across the floor at Mario; there is ONE GAP in it.
/// The wall is too tall to jump: run to the gap.
/// The beats (King Boo's knobs, "The DUO (321): the WALL OF BOOS"):
///   0  the GATHER (WallGatherSeconds): they laugh together, their crowns flaring, and vanish. The wall's Boos are made meanwhile, unseen.
///   1  the PASSES (WallPasses). Each: the wall FORMS (WallFormSeconds) beyond the far rim as the game's camera looks -- the two King Boos at its
///      ends, the Boos popping in from both ends to the middle, all but the gap's -- and the floor it will sweep LIGHTS, all but the lane the gap
///      runs down (the dark lane is the way through). Then it SWEEPS the whole stone toward the camera at the pass's speed (WallSpeeds). Mario in
///      the wall's way as it passes, anywhere but in the gap, is hit. The gap is picked afresh each pass, never where he stands, and never
///      further off than a Mario who runs straight for it can make with WallSpareSeconds to spare.
///   2  AFTER (WallAfterSeconds): they come back in over the arena laughing; then everyone is back in his wait.
/// None of them can be hit through it: they are out beyond the stone's sides.
/// </summary>
public partial class SmsUltimateWall : SmsUltimate
{
    public override string KindName => "Wall";
    private const string WaitClip = "btelesa_wait", BooScenePath = "res://models/Eniemes/Telesa/telesa.glb", GhostShaderPath = "res://assets/Sms/Rematch/GhostBoo.gdshader";
    private const float BooUnit = 0.013434f;                             // (the hotel Boo's glb in metres: the Boo circle's and the Boolossus's wave Boos' scale)
    // the hotel Boo at its own size, in metres: its body's half width, its half width with its arms, how far its lowest point hangs under its
    // origin (the model stands on its origin) and how far over it its top is
    private const float BooHalf = 0.7f, BooArm = 0.92f, BooFoot = 0.13f, BooTop = 1.31f;

    /// <summary>One Boo of the wall: its place along the wall (metres from its middle), how far over the floor its origin hangs, how far front
    /// or back of the wall's line it is, whether it is one of the gap's this pass, how big it is drawn now (0 = not at all) and how long after
    /// the forming begins it pops in.</summary>
    private sealed class WallBoo
    {
        public Node3D Node; public float X, Y, Z, Phase, Size, Delay; public bool Out;
    }
    private readonly List<WallBoo> _boos = new();
    private readonly List<ShaderMaterial> _mats = new(); private readonly Dictionary<Material, ShaderMaterial> _shared = new(); private bool _telesaMats;
    private readonly List<Vector3> _back = new();
    private Node3D _root; private PackedScene _scene; private SmsFloorMark _markA, _markB;
    private Vector3 _fwd, _side;                                         // (the way the camera looks, flat: the wall comes the other way; and the wall's own line)
    private float _half, _d0, _d1, _depth, _prevDepth, _gapX, _passT, _alpha, _booR, _fxT, _markT;
    private int _pass = -1, _toMake, _cols, _rows; private bool _poofedOut, _cameBack, _sweeping, _hitThisPass, _ended;
    private float[] _floor = Array.Empty<float>(); private const float FloorStep = 2f;   // (the stone's height, ring by ring out from its middle)

    /// <summary>For the drives: how many passes there are to be and how many are through; the pass under way (-1 none), whether it is forming or
    /// sweeping, and its seconds; the wall's two ends and its middle on the floor now, the way it travels and its speed this pass; the gap's
    /// middle on the floor now and its half width (the part a Mario's middle is safe in); how far along the travel the wall is (metres from the
    /// stone's middle, + = the far side); the wall's reach front to back; its Boos -- how many there are and how many are shown; how tall it
    /// stands; whether they are back.</summary>
    public int Passes => Mathf.Clamp(Boss.WallPasses, 1, 6);
    public int PassesMade { get; private set; }
    public int PassNow => _pass;
    public bool Forming => _pass >= 0 && !_sweeping && !_ended;
    public bool Sweeping => _sweeping;
    public float PassTime => _passT;
    public Vector3 WallMiddle => At(0f, _depth);
    public Vector3 WallEndA => At(-_half, _depth);
    public Vector3 WallEndB => At(_half, _depth);
    public Vector3 TravelWay => -_fwd;
    public float SpeedNow => Pick(Boss.WallSpeeds, Mathf.Max(0, _pass), 16f);
    public Vector3 GapMiddle => At(_gapX, _depth);
    public float GapSafeHalf => Mathf.Max(0.5f, Boss.WallGapWidth * 0.5f - 0.4f);
    public float Depth => _depth;
    public float Thickness => Mathf.Max(0.6f, Boss.WallThickness);
    public int BooCount => _boos.Count;
    public int BoosShown { get { int n = 0; foreach (var b in _boos) if (b.Size > 0.5f) n++; return n; } }
    /// <summary>For the drives: how many of its Boos are held out for the gap this pass.</summary>
    public int BoosOut { get { int n = 0; foreach (var b in _boos) if (b.Out) n++; return n; } }
    public float WallTop { get; private set; }
    public float AlphaNow => _alpha;
    public bool CameBack => _cameBack;
    /// <summary>321b: how lit the floor is now (0 to 1), and how long it has been since this pass's wall began to form.</summary>
    public float MarkShown => _pass >= 0 && !_ended ? MarkLevel() : 0f;
    public float MarkTime => _markT;

    private static float Pick(float[] list, int i, float otherwise) => list == null || list.Length == 0 ? otherwise : list[Mathf.Min(i, list.Length - 1)];
    /// <summary>A floor point: `x` metres along the wall's line from the stone's middle, `d` metres toward the far side.</summary>
    private Vector3 At(float x, float d) => new Vector3(_centre.X, _floorY, _centre.Z) + _side * x + _fwd * d;

    protected override void OnBegin()
    {
        // the wall comes the way the game's camera looks from, straight at it: every pass is seen face on, the gap a hole in it
        _fwd = CameraForwardFlat(); _side = _fwd.Rotated(Vector3.Up, -MathF.PI * 0.5f);
        float beyond = Mathf.Max(1.5f, Boss.WallBeyond);
        _half = _stoneR + 0.6f; _d0 = _stoneR + beyond; _d1 = -(_stoneR + beyond); _depth = _prevDepth = _d0;
        // its Boos, packed as bricks are: columns the whole way along it shoulder to shoulder, rows up it, each row sat in the gaps of the one
        // under it and the lowest a hand over the floor -- a WALL, with no way under it or between them. Each a little front or back of the
        // line (it is not a flat sheet). Made a few a frame through the gather, unseen, from both ends to the middle (the order they pop in)
        float size = Mathf.Max(0.3f, Boss.WallBooScale);
        _booR = BooHalf * size;
        float spacing = Mathf.Max(0.5f, _booR * 2f * Mathf.Clamp(Boss.WallBooSpacing, 0.6f, 1.6f));
        _cols = Mathf.Max(2, Mathf.RoundToInt(2f * _half / spacing)); _rows = Mathf.Clamp(Boss.WallRows, 1, 5);
        float step = 2f * _half / _cols, rise = step * 0.87f, foot = BooFoot * size + Mathf.Max(0f, Boss.WallFloorGap), stray = Mathf.Min(0.4f, Thickness * 0.18f);
        for (int row = 0; row < _rows; row++)
            for (int j = 0; j < _cols; j++)
            {
                float x = -_half + (j + 0.5f) * step + (row % 2 == 1 ? step * 0.5f : 0f);
                if (x > _half - step * 0.25f) continue;
                _boos.Add(new WallBoo { X = x, Y = foot + row * rise, Z = ((float)_rng.NextDouble() * 2f - 1f) * stray, Phase = (float)(_rng.NextDouble() * Math.Tau), Delay = (1f - Mathf.Abs(x) / _half) * 0.55f });
            }
        _boos.Sort((a, b) => a.Delay.CompareTo(b.Delay));
        WallTop = foot + (_rows - 1) * rise + BooTop * size;
        ReadFloor();
        _scene = ResourceLoader.Exists(BooScenePath) ? GD.Load<PackedScene>(BooScenePath) : null;
        if (_scene == null) GD.PushWarning($"[SMS ultimate] {Name}: no {BooScenePath} -- the wall runs with no Boos drawn");
        _root = new Node3D { Name = "WallOfBoos", TopLevel = true };
        FxParent.AddChild(_root);
        _toMake = 0;
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        if (Debug)
        {
            GD.Print($"[SMS ultimate] {Name}: the WALL OF BOOS -- {_boos.Count} Boos ({_cols} along it {step:F2} m apart, {_rows} up it {rise:F2} m apart, each {2f * _booR:F1} m across, the lowest {Boss.WallFloorGap:F2} m over the floor: it stands {WallTop:F1} m), {2f * _half:F1} m long; {Passes} pass(es) from {_d0:F1} m beyond the middle to {_d1:F1}; the gap {Boss.WallGapWidth:F1} m wide");
            var rings = new List<string>(); for (int i = 0; i < _floor.Length; i++) rings.Add($"{i * FloorStep:F0} m {_floor[i] - _floorY + 0f:F2}");
            GD.Print($"[SMS ultimate] {Name}: the stone's height ring by ring from its middle, against the floor's own {_floorY:F2}: {string.Join(", ", rings)}");
        }
    }
    /// <summary>The stone is a shallow dome: its height read once, ring by ring out from its middle (the middle one of five readings a ring --
    /// a Bomb Boo standing on one is not the floor), as far as a metre inside its edge. Beyond that the wall holds the edge's height: its
    /// Boos keep level out over the void, and pass through the rim's fence as ghosts do.</summary>
    private void ReadFloor()
    {
        int rings = Mathf.Max(2, Mathf.FloorToInt(Mathf.Max(0f, _stoneR - 1f) / FloorStep) + 1);
        _floor = new float[rings];
        var got = new List<float>(5);
        for (int i = 0; i < rings; i++)
        {
            got.Clear();
            for (int k = 0; k < 5; k++)
            {
                float a = k * MathF.Tau / 5f + 0.3f + i * 0.7f, y = Boss.FloorYAt(_centre + new Vector3(MathF.Sin(a), 0f, MathF.Cos(a)) * (i * FloorStep));
                if (!float.IsNaN(y) && Mathf.Abs(y - _floorY) < 3f) got.Add(y);
            }
            if (got.Count == 0) { _floor[i] = i > 0 ? _floor[i - 1] : _floorY; continue; }
            got.Sort(); _floor[i] = got[got.Count / 2];
        }
    }
    /// <summary>The floor's height under a point: the stone's own, by how far from its middle the point is.</summary>
    private float FloorAt(Vector3 p)
    {
        if (_floor.Length == 0) return _floorY;
        float r = Flat(p, _centre) / FloorStep; int i = Mathf.Clamp((int)r, 0, _floor.Length - 1), j = Mathf.Min(i + 1, _floor.Length - 1);
        return Mathf.Lerp(_floor[i], _floor[j], Mathf.Clamp(r - i, 0f, 1f));
    }

    protected override void Tick(float dt)
    {
        float t = StageTime; _fxT += dt;
        MakeBoos(4);
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: PassTick(dt); break;
            case 2: AfterTick(t); break;
        }
        DrawWall(dt);
    }
    /// <summary>A few of the wall's Boos made this frame (no frame makes them all): the hotel Boo, its materials shared by the whole wall -- they
    /// fade as one -- and its wait clip playing from a moment of its own.</summary>
    private void MakeBoos(int most)
    {
        if (_scene == null || _root == null || !IsInstanceValid(_root)) return;
        for (int made = 0; made < most && _toMake < _boos.Count; made++, _toMake++)
        {
            var b = _boos[_toMake];
            var node = _scene.Instantiate<Node3D>(); node.Name = $"WallBoo{_toMake + 1}";
            _root.AddChild(node);
            node.Scale = Vector3.One * 0.001f; node.Visible = false;
            var ghost = ResourceLoader.Exists(GhostShaderPath) ? GD.Load<Shader>(GhostShaderPath) : null;
            foreach (Node n in node.FindChildren("*", "MeshInstance3D", true, false))
            {
                var mi = (MeshInstance3D)n; if (mi.Mesh == null) continue;
                mi.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
                for (int s = 0; s < mi.Mesh.GetSurfaceCount(); s++)
                {
                    var src = mi.GetActiveMaterial(s); if (src == null) continue;
                    if (!_shared.TryGetValue(src, out var mine))
                    {
                        if (src is ShaderMaterial own) { mine = (ShaderMaterial)own.Duplicate(); mine.SetShaderParameter("fade", 0f); _telesaMats = true; }
                        else if (ghost != null)
                        {
                            mine = new ShaderMaterial { Shader = ghost };
                            if (src is BaseMaterial3D bm && bm.AlbedoTexture != null) mine.SetShaderParameter("base_tex", bm.AlbedoTexture);
                            mine.SetShaderParameter("use_vertex_color", false); mine.SetShaderParameter("lift", 1f); mine.SetShaderParameter("glow", 0.25f); mine.SetShaderParameter("opacity", 0f);
                        }
                        else continue;
                        _shared[src] = mine; _mats.Add(mine);
                    }
                    mi.SetSurfaceOverrideMaterial(s, mine);
                }
            }
            foreach (Node n in node.FindChildren("*", "AnimationPlayer", true, false))
            {
                if (n is not AnimationPlayer ap || !ap.HasAnimation("telesa_wait")) continue;
                ap.GetAnimation("telesa_wait").LoopMode = Animation.LoopModeEnum.Linear; ap.Play("telesa_wait"); ap.Seek(GD.Randf() * (float)ap.GetAnimation("telesa_wait").Length, true);
                break;
            }
            b.Node = node;
        }
    }

    // ---- 0: the gather: the chorus, the crowns, and gone ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.8f, Boss.WallGatherSeconds * Pace);
        float tOut = 0.4f * g, tGone = 0.75f * g;
        float flare = 1.6f * (1f - Ease(t, 0f, tGone));
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.UltimateCrownColor, flare); }
        }
        else if (!_poofedOut)
        {
            _poofedOut = true;
            foreach (var b in _all) if (InIt(b)) { b.UltPoofOut(); b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f); b.UltHittable(false); b.UltClip(WaitClip); }
        }
        if (t >= g) { NextStage(1); BeginPass(0); }
    }

    // ---- 1: the passes ----
    /// <summary>A pass begins: the wall back beyond the far rim, its gap picked afresh -- never where Mario stands, to one side of him or the
    /// other, on the stone at his depth, and no further off than he can run in the time the wall takes to reach him with WallSpareSeconds to
    /// spare -- and the floor it will sweep lit, but for the gap's lane.</summary>
    private void BeginPass(int pass)
    {
        _pass = pass; _passT = 0f; _markT = 0f; _sweeping = false; _ended = false; _hitThisPass = false; _depth = _prevDepth = _d0;
        // (every pass comes the way the camera looks NOW: it has turned with Mario since the last)
        _fwd = CameraForwardFlat(); _side = _fwd.Rotated(Vector3.Up, -MathF.PI * 0.5f);
        float gapHalf = Mathf.Max(1.5f, Boss.WallGapWidth * 0.5f), speed = Mathf.Max(4f, SpeedNow), form = Mathf.Max(0.3f, Boss.WallFormSeconds);
        Vector3 m = _mario.GlobalPosition - _centre; m.Y = 0f;
        float mx = m.Dot(_side), md = m.Dot(_fwd);
        // how long he has: the forming, and the wall's way to his depth; how far a run straight for the gap takes him in it (0.3 s to see it,
        // 11 m/s once he is off)
        float time = form + Mathf.Max(0f, _d0 - md) / speed;
        float least = gapHalf + 1.5f, most = Mathf.Clamp((gapHalf - 0.4f) + Mathf.Max(0f, time - 0.3f - Mathf.Max(0f, Boss.WallSpareSeconds)) * 11f, least, Mathf.Max(least, Boss.WallGapReach));
        float off = Mathf.Lerp(Mathf.Lerp(least, most, 0.55f), most, (float)_rng.NextDouble());
        // on the stone at his depth, a metre and a half clear of its edge: the side with room for it (both: either, drawn afresh)
        float chord = Mathf.Sqrt(Mathf.Max(0f, _stoneR * _stoneR - md * md)), room = chord - gapHalf - 1.5f;
        bool right = mx + off <= room, left = mx - off >= -room;
        if (right && left) _gapX = mx + (_rng.Next(2) == 0 ? off : -off);
        else if (right) _gapX = mx + off;
        else if (left) _gapX = mx - off;
        else _gapX = mx > 0f ? Mathf.Max(mx - off, -Mathf.Max(0f, room)) : Mathf.Min(mx + off, Mathf.Max(0f, room));
        float arm = BooArm * Mathf.Max(0.3f, Boss.WallBooScale);
        foreach (var b in _boos) b.Out = Mathf.Abs(b.X - _gapX) < gapHalf + arm;                           // (no Boo, to its arm's tip, reaches into the dark lane)
        // the floor it will sweep: lit either side of the gap's lane, the chevrons running the way it comes
        float lane = gapHalf;
        MakeMark(ref _markA, -_half, _gapX - lane); MakeMark(ref _markB, _gapX + lane, _half);
        // the two of them at its ends, over it, looking the way it will go
        PlaceKings();
        foreach (var b in _all) if (InIt(b)) { b.UltPoofIn(); b.UltClip(WaitClip); }
        if (pass == 0 || Boss.WallLaughEachPass) Chorus(bossClip: false, fakeClips: false);
        Boss.UltSound(Boss.WallFormSe, Boss.WallDb, 1f + 0.06f * pass);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: pass {pass + 1} of {Passes}: the wall forms {_d0:F1} m beyond the middle; Mario {mx:F1} m along it, {md:F1} m deep -- the gap {_gapX:F1} m along it ({Mathf.Abs(_gapX - mx):F1} m from him; he has {time:F2} s till it reaches him at {speed:F0} m/s)");
    }
    private void MakeMark(ref SmsFloorMark mark, float x0, float x1)
    {
        if (mark != null && IsInstanceValid(mark) && !mark.Fading) mark.FadeOut(0.15f);
        mark = null;
        if (x1 - x0 < 0.6f || Boss.WallMarkSeconds <= 0.01f) return;
        float mid = (x0 + x1) * 0.5f;
        mark = SmsFloorMark.Strip(FxParent, At(mid, _stoneR + 1f), At(mid, -_stoneR - 1f), x1 - x0, Boss.WallMarkColor, "WallLane");
        mark.Param("fill", 0.09f); mark.Param("edge", 0.95f); mark.Param("edge_m", 0.5f); mark.Param("chevron", 0.4f); mark.Param("chevron_m", 8f);
    }
    /// <summary>The two King Boos at the wall's two ENDS, just outside it at their hover, facing the way it goes -- they hold it between them.
    /// (One of him alone rides over its middle; a third would ride over it between the two.)</summary>
    private void PlaceKings()
    {
        float yaw = MathF.Atan2(-_fwd.X, -_fwd.Z), end = _half + 4.8f, over = Mathf.Max(_hover, WallTop + 4.8f);
        int n = 0; foreach (var b in _all) if (InIt(b)) n++;
        int i = 0;
        foreach (var b in _all)
        {
            if (!InIt(b)) continue;
            float x = n <= 1 ? 0f : Mathf.Lerp(-end, end, i / (float)(n - 1));
            Vector3 p = At(x, _depth); p.Y = _floorY + (Mathf.Abs(x) < _half ? over : _hover);
            b.UltPlace(p, yaw);
            i++;
        }
    }
    private void PassTick(float dt)
    {
        _passT += dt;
        if (!_ended) _markT += dt;
        float form = Mathf.Max(0.3f, Boss.WallFormSeconds), speed = Mathf.Max(4f, SpeedNow);
        if (_ended)
        {
            // the wall is through: a breath, then the next (or the after)
            if (_passT < Mathf.Max(0.1f, Boss.WallGapSeconds)) return;
            if (_pass + 1 < Passes) BeginPass(_pass + 1); else NextStage(2);
            return;
        }
        if (!_sweeping)
        {
            // forming: the Boos pop in from the ends to the middle, the floor lights, the two of them fade in at its ends
            _alpha = Ease(_passT, 0f, Mathf.Min(0.3f, form * 0.5f));
            foreach (var b in _all) if (InIt(b)) { b.UltFade(_alpha); b.UltGlow(Boss.UltimateCrownColor, 0.9f * Ease(_passT, 0f, form)); }
            MarksLight(dt, 10f);
            if (_passT < form) return;
            _sweeping = true; _passT = 0f;
            Boss.UltSound(Boss.WallSweepSe, Boss.WallDb, 1f + 0.06f * _pass);
            if (Debug) GD.Print($"[SMS ultimate] {Name}: the wall is OFF at {Time:F2} s ({speed:F0} m/s)");
            return;
        }
        // the sweep: up to speed over a third of a second, then flat out; faded as it nears the camera, and gone past the near rim
        _prevDepth = _depth;
        _depth -= speed * Mathf.Lerp(0.35f, 1f, Ease(_passT, 0f, 0.35f)) * dt;
        PlaceKings();
        Vector3 m = _mario.GlobalPosition - _centre; float my = _mario.GlobalPosition.Y - _floorY; m.Y = 0f;
        float mx = m.Dot(_side), md = m.Dot(_fwd), reach = Thickness * 0.5f + 0.4f;
        // faded only once it is PAST Mario and nearing the camera (it never flies through the lens while it is done with him), and as it leaves
        // past the near rim; never before it has reached him
        var cam = GetViewport()?.GetCamera3D();
        float camDepth = cam != null ? (cam.GlobalPosition - _centre).Dot(_fwd) : _d1 - 20f;
        bool past = _depth < md - reach - 1.5f;
        float want = (past ? Mathf.Clamp((_depth - (camDepth + 3f)) / 4f, 0f, 1f) : 1f) * Mathf.Clamp((_depth - _d1) / 2f, 0f, 1f);
        _alpha = Mathf.MoveToward(_alpha, want, dt / 0.12f);
        foreach (var b in _all) if (InIt(b)) { b.UltFade(_alpha); b.UltGlow(Boss.UltimateCrownColor, 0.9f); }
        MarksLight(dt, 34f);
        // the hit: Mario between where the wall's front and back were this frame, anywhere along it but in the gap
        if (!_hitThisPass && md <= _prevDepth + reach && md >= _depth - reach && Mathf.Abs(mx) <= _half && Mathf.Abs(mx - _gapX) > GapSafeHalf && my < WallTop + 2f)
        {
            if (HurtMario(_mario.GlobalPosition + _fwd * 2f))
            {
                _hitThisPass = true;
                SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.45f);
                if (Debug) GD.Print($"[SMS ultimate] {Name}: the wall HITS Mario ({Mathf.Abs(mx - _gapX):F1} m from the gap's middle; its safe half {GapSafeHalf:F1}) -- pass {_pass + 1}");
            }
        }
        if (_depth > _d1 && !(past && _alpha <= 0.001f)) return;
        // through: its Boos away, the floor dark, the two of them gone till the next
        _sweeping = false; _ended = true; _passT = 0f; PassesMade++; _alpha = 0f;
        foreach (var b in _all) if (InIt(b)) { b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f); }
        if (_markA != null && IsInstanceValid(_markA)) { _markA.FadeOut(0.25f); _markA = null; }
        if (_markB != null && IsInstanceValid(_markB)) { _markB.FadeOut(0.25f); _markB = null; }
        Boss.UltSound(Boss.WallGoneSe, Boss.WallDb, 1f);
    }
    private float _chev;
    /// <summary>321b (Jaysonn: "you have the ground in red i think we can have that for a shorter duration since we still want it to be hard and
    /// should only brefily show"): the lit floor shows only BRIEFLY -- up at once as the wall begins to form and gone WallMarkSeconds after.
    /// From then on the gap in the wall itself is all there is to read. 0 = the floor never lights; longer than a pass = lit till the wall is
    /// through, as it was.</summary>
    private float MarkLevel()
    {
        float show = Boss.WallMarkSeconds;
        if (show <= 0.01f) return 0f;
        float up = Mathf.Min(0.08f, show * 0.3f), down = Mathf.Min(0.15f, show * 0.4f);
        return Ease(_markT, 0f, up) * (1f - Ease(_markT, show - down, show));
    }
    private void MarksLight(float dt, float run)
    {
        _chev += dt * run;
        if (_markT >= Boss.WallMarkSeconds) { DropMarks(0.05f); return; }
        float k = MarkLevel();
        MarkLight(_markA, k); MarkLight(_markB, k);
    }
    /// <summary>The floor's light let go: what is still lit fades over the seconds given and frees itself.</summary>
    private void DropMarks(float seconds)
    {
        if (_markA != null && IsInstanceValid(_markA) && !_markA.Fading) _markA.FadeOut(seconds);
        if (_markB != null && IsInstanceValid(_markB) && !_markB.Fading) _markB.FadeOut(seconds);
        _markA = null; _markB = null;
    }
    private void MarkLight(SmsFloorMark mark, float k)
    {
        if (mark != null && IsInstanceValid(mark) && !mark.Fading) { mark.Alpha(0.85f * k); mark.Pulse(0.25f); mark.Run(_chev); }
    }
    /// <summary>The wall drawn where it is: every Boo at its place along and up it, bobbing, facing the way it goes; popped in by its turn as it
    /// forms and out when it is the gap's or the pass is over; all of them faded as one.</summary>
    private void DrawWall(float dt)
    {
        if (_root == null || !IsInstanceValid(_root)) return;
        bool live = Stage == 1 && _pass >= 0 && !_ended;
        float form = Mathf.Max(0.3f, Boss.WallFormSeconds), yaw = MathF.Atan2(-_fwd.X, -_fwd.Z), scale = BooUnit * Mathf.Max(0.3f, Boss.WallBooScale);
        float since = _sweeping ? 99f : _passT;
        // (they tip forward into the charge as it comes up to speed; the bob is small enough that the lowest never dips to the floor)
        float lean = _sweeping ? Mathf.DegToRad(Mathf.Clamp(Boss.WallLean, 0f, 40f)) * Ease(_passT, 0f, 0.35f) : 0f, bob = Mathf.Min(0.14f, Mathf.Max(0f, Boss.WallFloorGap) * 0.5f);
        var turned = new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, lean);
        foreach (var b in _boos)
        {
            if (b.Node == null || !IsInstanceValid(b.Node)) continue;
            bool want = live && !b.Out && since >= b.Delay * Mathf.Min(1f, form / 0.9f);
            b.Size = Mathf.MoveToward(b.Size, want ? 1f : 0f, dt / 0.14f);
            bool shown = b.Size > 0.01f && _alpha > 0.01f;
            if (b.Node.Visible != shown) b.Node.Visible = shown;
            if (!shown) continue;
            // (a touch over its size as it pops in)
            float pop = b.Size < 1f ? b.Size * (1f + 0.35f * MathF.Sin(b.Size * MathF.PI)) : 1f;
            Vector3 p = At(b.X, _depth + b.Z); p.Y = FloorAt(p) + b.Y + bob * MathF.Sin(_fxT * 3.1f + b.Phase);
            b.Node.GlobalTransform = new Transform3D(turned.Scaled(Vector3.One * (scale * pop)), p);
        }
        float o = Mathf.Clamp(_alpha, 0f, 1f);
        if (MathF.Abs(o - _shownAlpha) > 1e-3f) { _shownAlpha = o; foreach (var m in _mats) m.SetShaderParameter(_telesaMats ? "fade" : "opacity", o); }
    }
    private float _shownAlpha = -1f;

    // ---- 2: after: back over the arena, laughing ----
    private void AfterTick(float t)
    {
        if (!_cameBack)
        {
            _cameBack = true;
            if (_back.Count == 0) _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.WallReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
            for (int i = 0; i < _all.Count; i++)
            {
                var b = _all[i]; if (!InIt(b)) continue;
                b.UltPlace(_back[i % _back.Count], b.UltYaw); b.UltFace(_mario.GlobalPosition);
                b.UltHittable(false); b.UltGlow(Boss.UltimateCrownColor, 0f); b.UltFade(0f); b.UltClip(WaitClip);
                b.UltPoofIn();
            }
            Chorus();
        }
        foreach (var b in _all) if (InIt(b)) b.UltFade(Ease(t, 0f, 0.3f));
        if (t >= Mathf.Max(0.4f, Boss.WallAfterSeconds * Pace)) Finish();
    }

    protected override void OnOver(bool aborted)
    {
        if (_markA != null && IsInstanceValid(_markA) && !_markA.Fading) _markA.FadeOut(0.2f);
        if (_markB != null && IsInstanceValid(_markB) && !_markB.Fading) _markB.FadeOut(0.2f);
        _markA = null; _markB = null;
        if (_root != null && IsInstanceValid(_root)) _root.QueueFree();
        _root = null; _boos.Clear();
        if (!aborted) return;
        // called off (someone is gone): whoever is still in it is shown where he hangs
        foreach (var b in _all) if (InIt(b)) { b.UltFade(1f); b.UltGlow(Boss.UltimateCrownColor, 0f); }
    }
}
