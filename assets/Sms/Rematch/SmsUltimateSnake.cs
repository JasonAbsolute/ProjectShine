using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 331: THE BOO SNAKE -- phase 1's special, King Boo's alone (Jaysonn: "what about an ult for just the solo phase? after the seocnd
/// hit he does an ultimate attack"; of the ideas put to him: "i kinda like the boo snake lets make it and see how it feels"). One of
/// <see cref="SmsUltimate"/>'s kinds; the boss begins it straight out of the tumble of the hit that leaves him SoloAtHp. Its stages:
///   0  the gather (SnakeGatherSeconds): he laughs, his crown flares, he is gone -- and back BEYOND THE ARENA'S FAR EDGE as the game's
///      camera sees it (SnakeBeyondEdge out, SnakeHangHeight up), rearing back, blown up full.
///   1  the SNAKE (SnakeSeconds): a line of Boos pours out of his mouth, arcs over the arena and comes down on the spot Mario stood on
///      as it began (a circle lit there) -- and from there FOLLOWS THE EXACT PATH MARIO RAN: its head is where he was SnakeDelay seconds
///      ago (SnakeDelayEnd by the end), the rest SnakeSpacing metres apart behind it along that path. It does what he did: where he ran
///      it runs, where he stood it waits. The line grows till SnakeBoos are out. Nothing on the floor shows the road it is about to
///      take: that is for the player to work out (331b; SnakeTrail on = glowing dots between Mario and the head show it, as 331 had
///      them). A Boo hits as it is drawn -- Mario within its body's reach, his feet under its top: his own trail is a wall, to keep
///      off or to JUMP. Meanwhile (SnakeFences) a ROW of Boos breaks off now and then and drops
///      across his way, on a strip lit ahead of him: jump it or go round -- without them one big lap of the arena beats the snake.
///      A hit ends the snake (SnakeEndsOnHit): it costs one hit at the most.
///   2  the end: the line pops away from its head back, he comes in over the arena, laughs, and goes back to his wait.
/// He cannot be hit through it. The Boos are the hotel Boo, as the Double Stomp's ring and the wall of Boos are.
/// He KEEPS TO THE FAR SIDE (SnakeFarSide): the camera turns with Mario's laps -- more than once round in the snake's 12 s -- so he
/// glides round the arena, beyond its edge, after the far side as the camera sees it now: in the picture, never beside the camera or
/// between it and Mario. The line in the air trails after his mouth like water from a hose.
/// A Boo IN THE AIR cannot hurt and looks it (SnakeAirOpacity): a see-through ghost till it lands, solid on the floor -- the line on its
/// way over the arena crosses the picture over Mario's head, and must not be taken for Boos that hit.
/// Mario's path is written down once a physics step (he moves in those), so the line glides at any frame rate.
/// </summary>
public partial class SmsUltimateSnake : SmsUltimate
{
    public override string KindName => "Snake";
    private const string WaitClip = "btelesa_wait", BooScenePath = "res://models/Eniemes/Telesa/telesa.glb", GhostShaderPath = "res://assets/Sms/Rematch/GhostBoo.gdshader", BooClip = "telesa_wait", PuffScenePath = "res://assets/Sms/Fx/EnemyDisap.tscn";
    private const float BooUnit = 0.013434f;                             // (the hotel Boo's glb in metres: the stomp's, the wall's and the Boo circle's scale)
    // the hotel Boo at its own size, in metres: its body's half width, how far its lowest point hangs under its origin and how far over it its top is
    private const float BooHalf = 0.7f, BooFoot = 0.13f, BooTop = 1.31f, MarioHalf = 0.3f;
    private const int BoosAFrame = 4, MaxDots = 64;
    // a Boo in the air goes this many times as fast as one on the floor (so they are that much further apart up there); one pops this long
    // after the one before it, and is this long about it; a dot of the trail every so many metres, this big, this far over the floor; how
    // fast he turns to keep facing Mario (radians a second); how far a Boo leans into its run and its dive (radians); how keenly he
    // glides after the far side (the share of how far off it he is that he makes up in a second)
    private const float AirSpeedK = 2f, PopEvery = 0.03f, PopSeconds = 0.12f, DotEvery = 1f, DotSize = 0.75f, DotLift = 0.09f, TurnRate = 3f, Lean = 0.22f, Dive = 0.5f, FarSideEase = 3f;

    private struct Sample { public Vector3 P; public float T, S; }       // where Mario was (flat), when (the snake's own clock) and how far he had run by then
    private sealed class LineBoo
    {
        public Node3D Node; public Vector3 At, From; public float Phase, Yaw, PopAt, PopT; public bool Out, OnFloor, YawSet, Popping, Gone, Air;
    }
    private sealed class FenceBoo { public Node3D Node; public Vector3 From, Spot, At; public float Phase; }
    private sealed class Fence
    {
        public int Id, State;                                            // 0 = in the air (its strip lit), 1 = down (it sits), 2 = popping away
        public float T, Tell, Sit, Yaw; public Vector3 Mid, A, B; public SmsFloorMark Mark; public readonly List<FenceBoo> Boos = new();
    }
    private readonly List<Sample> _path = new();
    private readonly List<LineBoo> _line = new();
    private readonly List<Fence> _fences = new();
    // the Boos: made a few a frame from the gather on, their materials shared by all
    private Node3D _root; private PackedScene _scene, _puff; private Shader _ghost;
    private readonly List<Node3D> _free = new(); private readonly Dictionary<Material, ShaderMaterial> _shared = new(), _sharedAir = new();
    // each Boo's surfaces with their two looks: solid (on the floor) and see-through (in the air)
    private readonly Dictionary<Node3D, List<(MeshInstance3D Mesh, int Surface, ShaderMaterial Solid, ShaderMaterial Ghost)>> _looks = new();
    private MultiMeshInstance3D _dots; private SmsFloorMark _landMark;
    private Vector3 _spot, _land;
    private float _yaw, _ang, _toWait, _headU = float.NegativeInfinity, _airU = 12f, _noHitUntil, _nextFence, _popT, _endAt, _backT;
    private bool _poofedOut, _reared, _own, _spent, _landed, _cameBack;
    private int _boosMade, _boosWanted, _fenceIds;
    private ulong _lastStep;                                             // the physics step Mario's place was last written down in

    // ---- for the drives ----
    public int Count => Mathf.Clamp(Boss.SnakeBoos, 8, 80);
    public float Spacing => Mathf.Clamp(Boss.SnakeSpacing, 1.2f, 4f);
    public float Seconds => Mathf.Max(3f, Boss.SnakeSeconds);
    public float DelayFrom => Mathf.Clamp(Boss.SnakeDelay, 0.5f, 3f);
    public float DelayTo => Mathf.Clamp(Boss.SnakeDelayEnd, 0.5f, 3f);
    /// <summary>How far behind Mario the head is now, seconds (it closes up through the snake).</summary>
    public float DelayNow => Stage >= 1 ? Mathf.Lerp(DelayFrom, DelayTo, Mathf.Clamp(_clock / Seconds, 0f, 1f)) : DelayFrom;
    public float BooSize => Mathf.Clamp(Boss.SnakeBooScale, 0.5f, 2.5f);
    public float BooGap => Mathf.Clamp(Boss.SnakeBooFloorGap, 0.05f, 2f);
    private float HitK => Mathf.Clamp(Boss.SnakeBooHitK, 0.5f, 1.2f);
    /// <summary>How near a Boo's middle Mario's own middle is in it, flat (its body's half width less the grace of SnakeBooHitK, and his own half);
    /// his feet under this height over the floor as he is that near are hit; a Boo's top as it is drawn.</summary>
    public float HitReach => BooHalf * BooSize * HitK + MarioHalf;
    public float HitHeight => BooGap + (BooFoot + BooTop) * BooSize * Mathf.Min(1f, HitK);
    public float BooTopHeight => BooGap + (BooFoot + BooTop) * BooSize;
    /// <summary>The snake's own clock: seconds since the line began to come out (-1 before); how far along Mario's path its head is, metres
    /// (under 0: still in the air on its way down); how long the path is; whether the head has come down; where it came down.</summary>
    public float Clock => Stage >= 1 ? _clock : -1f;
    public float HeadArc => _headU;
    public float PathLength => _path.Count > 0 ? _path[^1].S : 0f;
    public bool HeadLanded => _landed;
    public Vector3 LandPoint => _land;
    /// <summary>The line: how many Boos have left his mouth, how many are on the floor now, and one of them by its place (0 = the head) --
    /// where it is, whether it is on the floor (and so hits), its node.</summary>
    public int BoosOut { get; private set; }
    public int BoosOnFloor { get { int n = 0; foreach (var b in _line) if (b.Out && b.OnFloor && !b.Gone) n++; return n; } }
    public Vector3 LineBooPoint(int k) => k >= 0 && k < _line.Count ? _line[k].At : Vector3.Zero;
    public bool LineBooHits(int k) => k >= 0 && k < _line.Count && _line[k].Out && _line[k].OnFloor && !_line[k].Popping && !_line[k].Gone && Stage == 1;
    public Node3D LineBooNode(int k) => k >= 0 && k < _line.Count && _line[k].Out && !_line[k].Gone && _line[k].Node != null && IsInstanceValid(_line[k].Node) ? _line[k].Node : null;
    /// <summary>The hits: all of them, the line's and the fences'; whether a hit ended it; the last thing that hit (line / fence) and how far
    /// from its middle Mario's was.</summary>
    public int Hits { get; private set; }
    public int LineHits { get; private set; }
    public int FenceHits { get; private set; }
    public bool EndedByHit { get; private set; }
    public string LastHitBy { get; private set; } = "";
    public float LastHitMiss { get; private set; } = -1f;
    /// <summary>The fences: how many were dropped; those there are now -- one's state (0 in the air, 1 down, 2 popping), its middle, how long
    /// till it is down, how many Boos it has and where each one's place on the floor is.</summary>
    public int FencesMade { get; private set; }
    public int FenceCount => _fences.Count;
    public int FenceId(int i) => i >= 0 && i < _fences.Count ? _fences[i].Id : -1;
    public int FenceState(int i) => i >= 0 && i < _fences.Count ? _fences[i].State : -1;
    public Vector3 FenceMid(int i) => i >= 0 && i < _fences.Count ? _fences[i].Mid : Vector3.Zero;
    public float FenceLandsIn(int i) => i >= 0 && i < _fences.Count && _fences[i].State == 0 ? Mathf.Max(0f, _fences[i].Tell - _fences[i].T) : -1f;
    public int FenceBoos(int i) => i >= 0 && i < _fences.Count ? _fences[i].Boos.Count : 0;
    public Vector3 FenceBooSpot(int i, int j) => i >= 0 && i < _fences.Count && j >= 0 && j < _fences[i].Boos.Count ? _fences[i].Boos[j].Spot : Vector3.Zero;
    public Vector3 FenceEndA(int i) => i >= 0 && i < _fences.Count ? _fences[i].A : Vector3.Zero;
    public Vector3 FenceEndB(int i) => i >= 0 && i < _fences.Count ? _fences[i].B : Vector3.Zero;
    public int DotsShown { get; private set; }
    public bool CameBack => _cameBack;
    /// <summary>How many degrees round the arena he is from its far side as the camera sees it now (he glides after it: SnakeFarSide).</summary>
    public float FarOff { get; private set; }
    /// <summary>A Boo in the air is a see-through ghost, this solid; on the floor it is solid. How many times a Boo was given each look, and
    /// whether one of the line's wears the ghost's now.</summary>
    public float AirOpacity => Mathf.Clamp(Boss.SnakeAirOpacity, 0.15f, 1f);
    public int GhostLooks { get; private set; }
    public int SolidLooks { get; private set; }
    public bool LineBooGhost(int k) => k >= 0 && k < _line.Count && _line[k].Out && !_line[k].Gone && _line[k].Air;
    /// <summary>For the drives: how solid a Boo's own material is as it is drawn now (its ghost material's opacity; -1 = none).</summary>
    public float LineBooOpacity(int k)
    {
        var node = LineBooNode(k);
        if (node == null || !_looks.TryGetValue(node, out var looks) || looks.Count == 0) return -1f;
        var (mesh, surface, _, _) = looks[0];
        if (!IsInstanceValid(mesh) || mesh.GetSurfaceOverrideMaterial(surface) is not ShaderMaterial sm) return -1f;
        Variant v = sm.GetShaderParameter("fade");                                                       // (the hotel Boo's toon material; the ghost shader's is `opacity`)
        if (v.VariantType == Variant.Type.Nil) v = sm.GetShaderParameter("opacity");
        return v.VariantType == Variant.Type.Nil ? -1f : v.AsSingle();
    }
    public float HangBeyond => Mathf.Clamp(Boss.SnakeBeyondEdge, 11.5f, 18f);
    public float HangHeight => Mathf.Clamp(Boss.SnakeHangHeight, 0f, 12f);
    public int BoosMade => _boosMade;
    public int BoosMadeLate { get; private set; }

    private float _clock;
    private string Clip => Boss.SnakeOwnClip;
    private float FenceTell => Mathf.Clamp(Boss.SnakeFenceTell, 0.4f, 3f);
    private float FloorAt(Vector3 p) => _insetR > 0f && Flat(p, _centre) < _insetR ? _midFloorY : _floorY;
    private float YawTo(Vector3 from, Vector3 to) => MathF.Atan2(to.X - from.X, to.Z - from.Z);
    private void Snd(string se, float db, float pitch) { if (Boss.SnakeSoundWide) SoundWide(se, db, pitch); else Boss.UltSound(se, db, pitch); }

    protected override void OnBegin()
    {
        _scene = ResourceLoader.Exists(BooScenePath) ? GD.Load<PackedScene>(BooScenePath) : null;
        if (_scene == null) GD.PushWarning($"[SMS ultimate] {Name}: no {BooScenePath} -- the snake runs with no Boos drawn");
        _ghost = ResourceLoader.Exists(GhostShaderPath) ? GD.Load<Shader>(GhostShaderPath) : null;
        _puff = ResourceLoader.Exists(PuffScenePath) ? GD.Load<PackedScene>(PuffScenePath) : null;
        var parent = FxParent;
        if (parent != null) { _root = new Node3D { Name = "SnakeBoos", TopLevel = true }; parent.AddChild(_root); }
        for (int i = 0; i < Count; i++) _line.Add(new LineBoo { Phase = (float)(_rng.NextDouble() * Math.Tau) });
        // (the line's, and two fences' at once)
        _boosWanted = Count + (Boss.SnakeFences ? 2 * Mathf.Clamp(Boss.SnakeFenceBoos, 1, 9) : 0);
        Chorus(bossClip: false, fakeClips: false);
        Boss.UltGlow(Boss.SnakeColor, 1.6f); Boss.UltHittable(false);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the BOO SNAKE -- {Count} Boos {Spacing:F1} m apart (a line {(Count - 1) * Spacing:F0} m long), its head {DelayFrom:F2} s behind Mario ({DelayTo:F2} by the end), for {Seconds:F1} s; a Boo {2f * BooHalf * BooSize:F2} m across and {BooTopHeight:F2} m to its top, hitting within {HitReach:F2} m of its middle and under {HitHeight:F2} m; fences {(Boss.SnakeFences ? $"of {Boss.SnakeFenceBoos} every {Boss.SnakeFenceEvery:F1} s" : "off")}; {_boosWanted} Boos to stand by");
    }

    protected override void Tick(float dt)
    {
        MakeBoos(BoosAFrame);
        switch (Stage)
        {
            case 0: GatherTick(StageTime); break;
            case 1: SnakeTick(dt); break;
            case 2: EndTick(dt); break;
        }
        HangTick(dt);
        FaceTick(dt);
    }

    // ---- 0: the gather: the laugh, the crown, gone -- and in beyond the far edge, rearing back ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(1f, Boss.SnakeGatherSeconds * Pace);
        float tOut = 0.14f * g, tGone = 0.3f * g, tIn = 0.48f * g, tUp = 0.4f * g;
        Color c = Boss.SnakeColor;
        if (t < tGone)
        {
            Boss.UltFade(1f - Ease(t, tOut, tGone)); Boss.UltGlow(c, 1.6f * (1f - Ease(t, 0f, tGone)));
        }
        else
        {
            if (!_poofedOut)
            {
                _poofedOut = true;
                PickSpot();
                Boss.UltPoofOut();
                Boss.UltPlace(_spot, _yaw); Boss.UltFade(0f); Boss.UltGlow(c, 0f); Boss.UltHittable(false); Boss.UltClip(WaitClip);
                Boss.UltPoofIn();
            }
            float k = Ease(t, tGone, tIn);
            Boss.UltFade(k); Boss.UltGlow(c, 0.8f * k);
            if (!_reared && t >= tUp)
            {
                _reared = true;
                // (his thrust lands as the first Boo leaves his mouth; he holds it, mouth open, while they come)
                _own = Boss.UltStretch(Clip, "", "spit", Mathf.Max(0.3f, g - tUp));
                if (!_own) Boss.UltClip(WaitClip);
            }
        }
        if (t >= g) { NextStage(1); BeginSnake(); }
    }
    /// <summary>Where he hangs through it: beyond the arena's FAR edge as the game's camera sees it now -- where the camera's own line of
    /// sight crosses that ring -- and low (as the painting trap's row is: out there nothing of the snake is under him, he is not between
    /// the camera and Mario, and he is in the picture).</summary>
    private void PickSpot()
    {
        _ang = FarAngle();
        _spot = SpotAt(_ang);
        _yaw = YawTo(_spot, _mario.GlobalPosition);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: he hangs beyond the far edge -- {_stoneR + HangBeyond:F1} m from the middle ({HangBeyond:F1} m beyond the stone's edge), {HangHeight:F1} m over the floor's level, at {Mathf.RadToDeg(_ang):F0} degrees");
    }
    /// <summary>The far side now: the angle round the arena's middle at which the camera's own line of sight crosses the ring he hangs on.</summary>
    private float FarAngle()
    {
        float ring = _stoneR + HangBeyond;
        Vector3 look = CameraForwardFlat();
        var cam = GetViewport()?.GetCamera3D();
        Vector3 oc = (cam != null ? cam.GlobalPosition : _centre - look * 30f) - _centre; oc.Y = 0f;
        float bq = oc.Dot(look), disc = bq * bq - oc.LengthSquared() + ring * ring;
        Vector3 mid = disc > 0f ? oc + look * (-bq + MathF.Sqrt(disc)) : look * ring;
        return MathF.Atan2(mid.X, mid.Z);
    }
    private Vector3 SpotAt(float a)
    {
        float ring = _stoneR + HangBeyond;
        return new Vector3(_centre.X + MathF.Sin(a) * ring, _floorY + HangHeight, _centre.Z + MathF.Cos(a) * ring);
    }
    /// <summary>He KEEPS to the far side (SnakeFarSide): the camera turns with Mario as he runs his laps, and a King Boo left on one spot
    /// is soon beside the camera or between it and Mario. So he glides round the arena on his ring, after the far side as it is now --
    /// the further off it he is the faster (all but a little of the way in a second), never over SnakeFarSideRate.</summary>
    private void HangTick(float dt)
    {
        if (!_poofedOut || _cameBack || !InIt(Boss)) return;
        float off = Mathf.Wrap(FarAngle() - _ang, -MathF.PI, MathF.PI);
        FarOff = Mathf.RadToDeg(MathF.Abs(off));
        if (!Boss.SnakeFarSide) return;
        float most = Mathf.DegToRad(Mathf.Clamp(Boss.SnakeFarSideRate, 10f, 240f)) * dt;
        _ang = Mathf.Wrap(_ang + Mathf.Clamp(off * Mathf.Min(1f, dt * FarSideEase), -most, most), -MathF.PI, MathF.PI);
        _spot = SpotAt(_ang);
        Boss.UltPlace(_spot, _yaw);
    }
    /// <summary>He turns to keep facing Mario, no faster than TurnRate; a clip of his that has run down into his wait's pose: his wait.</summary>
    private void FaceTick(float dt)
    {
        if (_toWait > 0f && Time >= _toWait) { _toWait = 0f; if (InIt(Boss)) Boss.UltClip(WaitClip); }
        if (!_poofedOut || _cameBack || !InIt(Boss)) return;
        Vector3 d = _mario.GlobalPosition - Boss.GlobalPosition; d.Y = 0f;
        if (d.LengthSquared() > 1f) _yaw += Mathf.Clamp(Mathf.Wrap(MathF.Atan2(d.X, d.Z) - _yaw, -MathF.PI, MathF.PI), -dt * TurnRate, dt * TurnRate);
        Boss.UltFace(Boss.GlobalPosition + new Vector3(MathF.Sin(_yaw), 0f, MathF.Cos(_yaw)) * 10f);
    }

    // ---- 1: the snake ----
    /// <summary>The line sets out: Mario's path is kept from here, and the first of it -- the spot he stands on now -- is where the line
    /// will come down (a circle lit there till it does).</summary>
    private void BeginSnake()
    {
        _clock = 0f; _path.Clear();
        Record(0f);
        Vector3 p0 = _path[0].P;
        _land = new Vector3(p0.X, FloorAt(p0), p0.Z);
        // (how long the way down through the air counts for: its own length, less by how much faster a Boo goes up there)
        Vector3 from = Boss.MouthPoint, to = LandAir; float len = 0f; Vector3 was = from;
        for (int i = 1; i <= 16; i++) { Vector3 q = AirPoint(from, to, i / 16f, out _); len += was.DistanceTo(q); was = q; }
        _airU = Mathf.Max(6f, len / AirSpeedK);
        _headU = -_airU;
        var parent = FxParent;
        if (parent != null)
        {
            _landMark = SmsFloorMark.Disc(parent, _land, HitReach + 0.25f, Boss.SnakeColor, "SnakeLanding");
            _landMark.Param("fill", 0.14f); _landMark.Param("edge", 1f); _landMark.Param("edge_m", 0.35f);
        }
        MakeDots();
        _nextFence = Mathf.Max(0.5f, Boss.SnakeFenceFirst);
        Snd(Boss.SnakeStartSe, Boss.SnakeDb, 0.8f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the line sets out at {Time:F2} s -- it comes down on Mario's spot {_land} in {DelayFrom:F2} s ({len:F0} m through the air from his mouth)");
    }
    /// <summary>Where the line comes down, at the height a Boo rides at.</summary>
    private Vector3 LandAir => new(_land.X, _land.Y + BooGap + BooFoot * BooSize, _land.Z);
    private void Record(float t)
    {
        // (Mario moves in the physics steps: one sample for each frame that had one, so the line glides between them at any frame rate
        // -- a sample every drawn frame would have it stand and jump with him on a fast screen)
        ulong step = Engine.GetPhysicsFrames();
        if (_path.Count > 0 && step == _lastStep) return;
        _lastStep = step;
        Vector3 p = _mario.GlobalPosition; p.Y = 0f;
        float s = 0f;
        if (_path.Count > 0) { var last = _path[^1]; s = last.S + new Vector2(p.X - last.P.X, p.Z - last.P.Z).Length(); }
        _path.Add(new Sample { P = p, T = t, S = s });
    }
    /// <summary>How far along his path Mario was at a moment of the snake's clock.</summary>
    private float ArcAt(float tau)
    {
        int n = _path.Count; if (n == 0) return 0f;
        if (tau <= _path[0].T) return _path[0].S;
        if (tau >= _path[n - 1].T) return _path[n - 1].S;
        int lo = 0, hi = n - 1;
        while (hi - lo > 1) { int mid = (lo + hi) >> 1; if (_path[mid].T <= tau) lo = mid; else hi = mid; }
        float span = _path[hi].T - _path[lo].T;
        return span > 1e-6f ? Mathf.Lerp(_path[lo].S, _path[hi].S, (tau - _path[lo].T) / span) : _path[hi].S;
    }
    /// <summary>The point of his path that many metres along it (flat: y is 0).</summary>
    private Vector3 PointAt(float s)
    {
        int n = _path.Count; if (n == 0) return new Vector3(_land.X, 0f, _land.Z);
        if (s <= _path[0].S) return _path[0].P;
        if (s >= _path[n - 1].S) return _path[n - 1].P;
        int lo = 0, hi = n - 1;
        // (where he stood there are many samples at one length: lo ends on the last of them, hi on the first beyond)
        while (hi - lo > 1) { int mid = (lo + hi) >> 1; if (_path[mid].S <= s) lo = mid; else hi = mid; }
        float span = _path[hi].S - _path[lo].S;
        return span > 1e-6f ? _path[lo].P.Lerp(_path[hi].P, (s - _path[lo].S) / span) : _path[lo].P;
    }
    /// <summary>The line's way down through the air: from his mouth, up over the arena (SnakeArcHeight over the straight line, at its
    /// middle) and down to the floor; f 0..1 along it, and the way it goes there.</summary>
    private Vector3 AirPoint(Vector3 from, Vector3 to, float f, out Vector3 dir)
    {
        Vector3 c = (from + to) * 0.5f + Vector3.Up * (2f * Mathf.Clamp(Boss.SnakeArcHeight, 2f, 16f));
        float g = 1f - f;
        dir = 2f * g * (c - from) + 2f * f * (to - c);
        return g * g * from + 2f * g * f * c + f * f * to;
    }
    private void SnakeTick(float dt)
    {
        _clock += dt;
        float t = _clock;
        Record(t);
        // the head: where Mario was `delay` seconds ago -- before there is such a moment, on its way down through the air
        float delay = DelayNow, tau = t - delay;
        _headU = tau < 0f ? _airU * tau / DelayFrom : ArcAt(tau);
        if (!_landed && tau >= 0f)
        {
            _landed = true;
            if (_landMark != null && IsInstanceValid(_landMark)) { _landMark.Alpha(1.3f); _landMark.FadeOut(0.3f); }
            _landMark = null;
            Snd(Boss.SnakeFenceSe, Boss.SnakeDb - 3f, 1.1f);
            if (Debug) GD.Print($"[SMS ultimate] {Name}: the head is DOWN at {Time:F2} s ({t:F2} s after it set out) -- Mario is {Flat(_mario.GlobalPosition, _land):F1} m from the spot");
        }
        else if (_landMark != null && IsInstanceValid(_landMark))
        {
            float k = Mathf.Clamp(t / DelayFrom, 0f, 1f);
            _landMark.Alpha(Ease(t, 0f, 0.1f) * Mathf.Lerp(0.75f, 1f, k)); _landMark.Pulse(0.3f * (0.5f + 0.5f * MathF.Sin(t * Mathf.Lerp(10f, 30f, k))));
        }
        DrawLine(dt);
        // all of them out: he lets go of his thrust and comes down into his wait
        if (!_spent && BoosOut >= Count) Spent();
        Boss.UltGlow(Boss.SnakeColor, _spent ? 0.35f : 0.8f);
        FencesTick(dt, t);
        DrawDots();
        TouchTick(t);
        if (Stage == 1 && t >= Seconds) BeginEnd(false);
    }
    private void Spent()
    {
        _spent = true;
        if (_own && InIt(Boss) && Boss.UltStretch(Clip, "last", "", 0.6f)) _toWait = Time + 0.6f;
    }
    /// <summary>The line drawn where it is: each Boo that many metres behind the head along the rail -- through the air from his mouth,
    /// then along Mario's path -- facing the way it goes, bobbing; one not yet out of his mouth is not drawn.</summary>
    private void DrawLine(float dt)
    {
        float size = BooSize, scale = BooUnit * size, spacing = Spacing, end = PathLength, bob = Mathf.Min(0.07f, BooGap * 0.4f);
        Vector3 mouth = InIt(Boss) && !_cameBack ? Boss.MouthPoint : _spot, land = LandAir;
        for (int k = 0; k < _line.Count; k++)
        {
            var b = _line[k]; if (b.Gone) continue;
            float u = _headU - k * spacing;
            if (u < -_airU) continue;                                                              // (still in his mouth)
            if (!b.Out)
            {
                b.Out = true; BoosOut++; b.Node = Take(); b.From = mouth; b.Air = true; Look(b.Node, true);
                if (BoosOut % 3 == 1) Snd(Boss.SnakeBooSe, Boss.SnakeDb - 4f, 0.9f + 0.04f * (BoosOut % 6));
            }
            Vector3 p, dir; float grown = 1f, lean = Lean;
            b.OnFloor = u >= 0f;
            if (b.Air == b.OnFloor) { b.Air = !b.OnFloor; Look(b.Node, b.Air); }                     // (down: it turns solid)
            if (!b.OnFloor)
            {
                float f = 1f + u / _airU;
                // (from where his mouth was as this one left it: he glides round, and the line in the air trails after him like water)
                p = AirPoint(b.From, land, f, out dir);
                grown = Ease(f, 0f, 0.22f); lean = Mathf.Lerp(Dive, Lean, Ease(f, 0.8f, 1f));
            }
            else
            {
                p = PointAt(u);
                dir = PointAt(Mathf.Min(u + 0.8f, end)) - p;
                if (dir.LengthSquared() < 0.01f) dir = p - PointAt(Mathf.Max(u - 0.8f, 0f));
                p.Y = FloorAt(p) + BooGap + BooFoot * size + bob * MathF.Sin(Time * 3.1f + b.Phase);
            }
            b.At = p;
            dir.Y = 0f;
            if (dir.LengthSquared() > 0.0025f)
            {
                float want = MathF.Atan2(dir.X, dir.Z);
                b.Yaw = b.YawSet ? b.Yaw + Mathf.Clamp(Mathf.Wrap(want - b.Yaw, -MathF.PI, MathF.PI), -dt * 9f, dt * 9f) : want;
                b.YawSet = true;
            }
            if (b.Popping)
            {
                b.PopT += dt;
                grown *= 1f - Mathf.Clamp(b.PopT / PopSeconds, 0f, 1f);
                if (b.PopT >= PopSeconds) { Give(b.Node); b.Node = null; b.Gone = true; continue; }
            }
            if (b.Node == null || !IsInstanceValid(b.Node)) continue;
            bool shown = grown > 0.02f;
            if (b.Node.Visible != shown) b.Node.Visible = shown;
            if (!shown) continue;
            b.Node.GlobalTransform = new Transform3D((new Basis(Vector3.Up, b.Yaw) * new Basis(Vector3.Right, lean)).Scaled(Vector3.One * (scale * grown)), p);
        }
    }
    /// <summary>A Boo hits as it is drawn: Mario on the stone, his feet under its top, his middle within its reach -- the line's Boos on the
    /// floor, and a fence's once it is down.</summary>
    private void TouchTick(float t)
    {
        if (Stage != 1 || t < _noHitUntil) return;
        Vector3 mp = _mario.GlobalPosition;
        float feet = mp.Y - FloorAt(mp), reach = HitReach;
        if (feet >= HitHeight || Flat(mp, _centre) > _stoneR + 0.5f) return;
        foreach (var b in _line)
        {
            if (!b.Out || !b.OnFloor || b.Popping || b.Gone) continue;
            float miss = Flat(b.At, mp);
            if (miss >= reach) continue;
            Touched(b.At, miss, "line", feet);
            return;
        }
        foreach (var f in _fences)
        {
            if (f.State != 1) continue;
            foreach (var b in f.Boos)
            {
                float miss = Flat(b.Spot, mp);
                if (miss >= reach) continue;
                Touched(b.Spot, miss, "fence", feet);
                return;
            }
        }
    }
    private void Touched(Vector3 boo, float miss, string by, float feet)
    {
        if (!HurtMario(new Vector3(boo.X, _mario.GlobalPosition.Y, boo.Z))) return;
        Hits++; LastHitBy = by; LastHitMiss = miss;
        if (by == "line") LineHits++; else FenceHits++;
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.4f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: a Boo of the {by} TOUCHES Mario at {Time:F2} s ({miss:F2} m from its middle, it reaches {HitReach:F2}; his feet {feet:F2} m up, it hits under {HitHeight:F2})");
        if (Boss.SnakeEndsOnHit) BeginEnd(true);
        else _noHitUntil = _clock + Mathf.Max(0.5f, Boss.SnakeHitGrace);
    }

    // ---- the trail: glowing dots along the road he ran, between the head and him (SnakeTrail; 331b: off as it comes -- Jaysonn: the dots
    //      took away from figuring the attack out -- so none of this is made unless the knob is ticked) ----
    private void MakeDots()
    {
        var parent = FxParent;
        if (!Boss.SnakeTrail || parent == null || _dots != null) return;
        var grad = new Gradient { Offsets = new[] { 0f, 0.4f, 1f }, Colors = new[] { new Color(1f, 1f, 1f, 1f), new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f) } };
        var tex = new GradientTexture2D { Gradient = grad, Width = 64, Height = 64, Fill = GradientTexture2D.FillEnum.Radial, FillFrom = new Vector2(0.5f, 0.5f), FillTo = new Vector2(1f, 0.5f) };
        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled, AlbedoTexture = tex, AlbedoColor = Boss.SnakeColor, VertexColorUseAsAlbedo = true, RenderPriority = 3
        };
        var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y } };
        mm.InstanceCount = MaxDots; mm.VisibleInstanceCount = 0;
        _dots = new MultiMeshInstance3D { Name = "SnakeTrail", TopLevel = true, Multimesh = mm, MaterialOverride = mat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        parent.AddChild(_dots);
        _dots.GlobalTransform = Transform3D.Identity;
        _dots.CustomAabb = new Aabb(_centre - new Vector3(_stoneR + 4f, 4f, _stoneR + 4f), new Vector3(2f * _stoneR + 8f, 8f, 2f * _stoneR + 8f));
    }
    /// <summary>A dot every metre of the path from the head (from its start, while the head is still in the air) to just behind Mario;
    /// they come up softly behind him and are gone as the head runs over them.</summary>
    private void DrawDots()
    {
        if (_dots == null || !IsInstanceValid(_dots)) return;
        var mm = _dots.Multimesh;
        float from = Mathf.Max(0f, _headU + 0.5f), end = PathLength;
        int i0 = Mathf.CeilToInt(from / DotEvery), i1 = Mathf.FloorToInt((end - 0.7f) / DotEvery), n = 0;
        for (int i = Mathf.Max(i0, i1 - MaxDots + 1); i <= i1 && n < MaxDots; i++)
        {
            float s = i * DotEvery;
            Vector3 p = PointAt(s); p.Y = FloorAt(p) + DotLift;
            mm.SetInstanceTransform(n, new Transform3D(Basis.Identity.Scaled(Vector3.One * DotSize), p));
            mm.SetInstanceColor(n, new Color(1f, 1f, 1f, 0.9f * Mathf.Clamp((end - s) / 2.5f, 0f, 1f)));
            n++;
        }
        mm.VisibleInstanceCount = n; DotsShown = n;
    }
    private void HideDots()
    {
        if (_dots != null && IsInstanceValid(_dots)) _dots.Multimesh.VisibleInstanceCount = 0;
        DotsShown = 0;
    }

    // ---- the fences: a row of Boos dropped across his way ----
    private void FencesTick(float dt, float t)
    {
        if (Stage == 1 && Boss.SnakeFences && _landed && t >= _nextFence && t <= Seconds - FenceTell - 0.8f)
            _nextFence = t + (DropFence() ? Mathf.Max(1f, Boss.SnakeFenceEvery) : 0.4f);                  // (he is not running: asked again in a moment)
        float size = BooSize, scale = BooUnit * size, bob = Mathf.Min(0.07f, BooGap * 0.4f);
        for (int i = _fences.Count - 1; i >= 0; i--)
        {
            var f = _fences[i];
            f.T += dt;
            if (f.State == 0 && f.T >= f.Tell)
            {
                f.State = 1; f.T = 0f;
                foreach (var b in f.Boos) Look(b.Node, false);
                if (f.Mark != null && IsInstanceValid(f.Mark)) { f.Mark.Param("fill", 0.3f); f.Mark.Alpha(0.7f); f.Mark.Pulse(0f); }
                Snd(Boss.SnakeFenceSe, Boss.SnakeDb, 1f);
                SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.2f);
                var parent = FxParent;
                if (parent != null) { SmsSmashFx.Smoke(parent, f.A, 1.2f, 4, new Color(0.8f, 0.74f, 0.68f, 0.5f)); SmsSmashFx.Smoke(parent, f.B, 1.2f, 4, new Color(0.8f, 0.74f, 0.68f, 0.5f)); }
                if (Debug) GD.Print($"[SMS ultimate] {Name}: fence {f.Id} is DOWN at {Time:F2} s -- Mario is {Flat(_mario.GlobalPosition, f.Mid):F1} m from its middle");
            }
            else if (f.State == 1 && f.T >= f.Sit) PopFence(f);
            else if (f.State == 2 && f.T >= PopSeconds)
            {
                foreach (var b in f.Boos) { Give(b.Node); b.Node = null; }
                _fences.RemoveAt(i);
                continue;
            }
            float grown = 1f, squash = 1f;
            if (f.State == 0)
            {
                float k = Mathf.Clamp(f.T / f.Tell, 0f, 1f);
                grown = Ease(k, 0f, 0.22f);
                if (f.Mark != null && IsInstanceValid(f.Mark)) { f.Mark.Alpha(Ease(f.T, 0f, 0.1f) * Mathf.Lerp(0.75f, 1f, k)); f.Mark.Pulse(0.3f * (0.5f + 0.5f * MathF.Sin(f.T * Mathf.Lerp(10f, 30f, k)))); }
            }
            else if (f.State == 1) squash = 1f - 0.22f * MathF.Exp(-f.T * 9f) * MathF.Cos(f.T * 26f);        // (it lands with a bounce in its body)
            else grown = 1f - Mathf.Clamp(f.T / PopSeconds, 0f, 1f);
            foreach (var b in f.Boos)
            {
                Vector3 p; float lean = 0f;
                if (f.State == 0)
                {
                    float k = Mathf.Clamp(f.T / f.Tell, 0f, 1f);
                    p = AirPoint(b.From, new Vector3(b.Spot.X, b.Spot.Y + BooGap + BooFoot * size, b.Spot.Z), k, out _);
                    lean = Mathf.Lerp(Dive, 0f, Ease(k, 0.8f, 1f));
                }
                else p = new Vector3(b.Spot.X, b.Spot.Y + BooGap + BooFoot * size + bob * MathF.Sin(Time * 3.1f + b.Phase), b.Spot.Z);
                b.At = p;
                if (b.Node == null || !IsInstanceValid(b.Node)) continue;
                bool shown = grown > 0.02f;
                if (b.Node.Visible != shown) b.Node.Visible = shown;
                if (!shown) continue;
                var basis = (new Basis(Vector3.Up, f.Yaw) * new Basis(Vector3.Right, lean)).Scaled(new Vector3(scale * grown / MathF.Sqrt(squash), scale * grown * squash, scale * grown / MathF.Sqrt(squash)));
                b.Node.GlobalTransform = new Transform3D(basis, p);
            }
        }
    }
    /// <summary>A fence is dropped: a row of SnakeFenceBoos shoulder to shoulder across the way Mario is running, where his run will
    /// have him SnakeFenceAhead seconds after it is down -- its strip lit now, the Boos on their way from his mouth. Kept on the stone
    /// (a Boo whose place is off it is left out). False = not now (Mario is hardly moving: the head is his trouble).</summary>
    private bool DropFence()
    {
        Vector3 mp = _mario.GlobalPosition, v = _mario.Velocity; v.Y = 0f;
        float speed = v.Length();
        if (speed < 4f) return false;
        Vector3 way = v / speed;
        float tell = FenceTell, size = BooSize, step = 2f * BooHalf * size, rim = _stoneR - BooHalf * size - 0.3f;
        int n = Mathf.Clamp(Boss.SnakeFenceBoos, 1, 9);
        // where his run will have him: on along the CURVE he is running (how he has turned over the last second: long enough that a
        // jump's straight flight and the swerve after it even out) -- a straight guess lands outside the circle of a Mario who laps the
        // arena, and he runs by it
        float lead = tell + Mathf.Clamp(Boss.SnakeFenceAhead, 0f, 2f), yaw0 = MathF.Atan2(way.X, way.Z), turn = 0f;
        Vector3 a0 = PointAt(ArcAt(_clock - 1f)), a1 = PointAt(ArcAt(_clock - 0.8f)), was = a1 - a0; was.Y = 0f;
        if (was.Length() > 0.3f) turn = Mathf.Clamp(Mathf.Wrap(yaw0 - MathF.Atan2(was.X, was.Z), -MathF.PI, MathF.PI) / 0.9f, -1.2f, 1.2f);
        float yaw1 = yaw0 + turn * lead;
        Vector3 mid = MathF.Abs(turn) < 0.05f
            ? mp + way * (speed * lead)
            : new Vector3(mp.X + speed / turn * (MathF.Cos(yaw0) - MathF.Cos(yaw1)), mp.Y, mp.Z + speed / turn * (MathF.Sin(yaw1) - MathF.Sin(yaw0)));
        way = new Vector3(MathF.Sin(yaw1), 0f, MathF.Cos(yaw1));                                           // (the way he will be running as he comes to it: the row lies across that)
        Vector3 across = way.Cross(Vector3.Up).Normalized();
        Vector3 off = mid - _centre; off.Y = 0f;
        if (off.Length() > rim - 1f) mid = _centre + off.Normalized() * (rim - 1f);                          // (he is running for the edge: it comes down short of it)
        var f = new Fence { Id = ++_fenceIds, Tell = tell, Sit = Mathf.Max(0.3f, Boss.SnakeFenceSit), Mid = new Vector3(mid.X, _floorY, mid.Z), Yaw = MathF.Atan2(-way.X, -way.Z) };
        Vector3 mouth = InIt(Boss) ? Boss.MouthPoint : _spot;
        for (int j = 0; j < n; j++)
        {
            Vector3 spot = mid + across * ((j - (n - 1) * 0.5f) * step);
            if (Flat(spot, _centre) > rim) continue;
            spot.Y = FloorAt(spot);
            f.Boos.Add(new FenceBoo { Spot = spot, From = mouth, Phase = (float)(_rng.NextDouble() * Math.Tau) });
        }
        if (f.Boos.Count < 2) return false;
        float reach = HitReach;
        Vector3 first = f.Boos[0].Spot, last = f.Boos[^1].Spot, along = (last - first); along.Y = 0f; along = along.Normalized();
        f.A = first - along * reach; f.B = last + along * reach; f.A.Y = _floorY; f.B.Y = _floorY;
        foreach (var b in f.Boos) { b.Node = Take(); Look(b.Node, true); }
        var parent = FxParent;
        if (parent != null)
        {
            f.Mark = SmsFloorMark.Strip(parent, f.A, f.B, 2f * reach, Boss.SnakeColor, "SnakeFenceMark");
            f.Mark.Param("fill", 0.16f); f.Mark.Param("edge", 1f); f.Mark.Param("edge_m", 0.35f);
        }
        _fences.Add(f); FencesMade++;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: fence {f.Id}: {f.Boos.Count} Boos dropped across his way {Flat(mp, f.Mid):F1} m ahead (he runs {speed:F1} m/s, turning {Mathf.RadToDeg(turn):F0} degrees a second), down in {tell:F2} s; {Flat(f.A, f.B):F1} m long, its middle {Flat(f.Mid, _centre):F1} m from the arena's");
        return true;
    }
    private void PopFence(Fence f)
    {
        if (f.State == 2) return;
        f.State = 2; f.T = 0f;
        if (f.Mark != null && IsInstanceValid(f.Mark) && !f.Mark.Fading) f.Mark.FadeOut(0.2f);
        f.Mark = null;
        Snd(Boss.SnakePopSe, Boss.SnakeDb - 4f, 1.1f);
        var parent = FxParent;
        if (parent != null && _puff != null) foreach (var b in f.Boos) SmsSmashFx.Puff(_puff, parent, b.At + Vector3.Up * 0.6f, 1.2f * BooSize, PuffTint);
    }
    private Color PuffTint => Boss.SnakeColor.Lerp(Colors.White, 0.5f);

    // ---- 2: the end: the line pops away from its head back; he comes in over the arena, laughs, and is back in his wait ----
    private void BeginEnd(bool hit)
    {
        if (Stage == 2) return;
        NextStage(2);
        EndedByHit = hit; _popT = 0f;
        if (_landMark != null && IsInstanceValid(_landMark) && !_landMark.Fading) _landMark.FadeOut(0.2f);
        _landMark = null;
        foreach (var f in _fences) PopFence(f);
        HideDots();
        if (hit) Snd(Boss.LaughSe, Boss.LaughDb, 1.05f);
        if (!_spent) Spent();
        int order = 0;
        foreach (var b in _line)
        {
            if (b.Gone) continue;
            if (!b.Out) { b.Gone = true; continue; }                                                // (never out of his mouth: it stays in)
            b.PopAt = order++ * PopEvery;
        }
        _endAt = order * PopEvery + PopSeconds + 0.3f;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the snake is OVER at {Time:F2} s ({(hit ? "it touched Mario" : "its time is up")}): {order} Boo(s) pop away, head first; {Hits} hit(s), {FencesMade} fence(s) dropped, the path {PathLength:F0} m long");
    }
    private void EndTick(float dt)
    {
        _popT += dt;
        var parent = FxParent;
        foreach (var b in _line)
        {
            if (b.Gone || b.Popping || !b.Out) continue;
            if (_popT < b.PopAt) break;
            b.Popping = true;
            int nth = Mathf.RoundToInt(b.PopAt / PopEvery);                                         // (a puff for every other one, a sound for every sixth)
            if (nth % 2 == 0 && parent != null && _puff != null) SmsSmashFx.Puff(_puff, parent, b.At + Vector3.Up * 0.6f, 1.2f * BooSize, PuffTint);
            if (nth % 6 == 0) Snd(Boss.SnakePopSe, Boss.SnakeDb - 5f, 1f + 0.02f * nth);
        }
        DrawLine(dt);
        FencesTick(dt, _clock);
        if (!_cameBack)
        {
            Boss.UltGlow(Boss.SnakeColor, 0.35f * (1f - Ease(_popT, 0f, Mathf.Max(0.1f, _endAt))));
            if (_popT >= _endAt && _fences.Count == 0) ComeBack();
            return;
        }
        _backT += dt;
        if (InIt(Boss)) Boss.UltFade(Ease(_backT, 0f, 0.3f));
        if (_backT >= Mathf.Max(0.4f, Boss.SnakeAfterSeconds * Pace)) Finish();
    }
    private void ComeBack()
    {
        _cameBack = true; _backT = 0f; _toWait = 0f;
        if (!InIt(Boss)) return;
        var spots = ReturnSpots(Mathf.Clamp(Boss.SnakeReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f)));
        Boss.UltPoofOut();
        Boss.UltPlace(spots[0], YawTo(spots[0], _mario.GlobalPosition));
        Boss.UltHittable(false); Boss.UltGlow(Boss.SnakeColor, 0f); Boss.UltFade(0f); Boss.UltClip(WaitClip);
        Boss.UltPoofIn();
        Chorus();
    }

    // ---- the Boos ----
    /// <summary>A few of the Boos made this frame (no frame makes them all), till as many stand by as are ever out at once.</summary>
    private void MakeBoos(int most)
    {
        for (int made = 0; made < most && _boosMade < _boosWanted; made++)
        {
            var node = MakeBoo(); if (node == null) return;
            _free.Add(node);
        }
    }
    /// <summary>One Boo: the hotel Boo (the stomp's ring's, the wall's), its materials shared by all the snake's, its wait clip playing
    /// from a moment of its own; hidden till it is taken.</summary>
    private Node3D MakeBoo()
    {
        if (_scene == null || _root == null || !IsInstanceValid(_root)) return null;
        var node = _scene.Instantiate<Node3D>(); node.Name = $"SnakeBoo{++_boosMade}";
        _root.AddChild(node);
        node.Scale = Vector3.One * 0.001f; node.Visible = false;
        var looks = new List<(MeshInstance3D, int, ShaderMaterial, ShaderMaterial)>();
        foreach (Node n in node.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n; if (mi.Mesh == null) continue;
            mi.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            for (int s = 0; s < mi.Mesh.GetSurfaceCount(); s++)
            {
                var src = mi.GetActiveMaterial(s); if (src == null) continue;
                if (!_shared.TryGetValue(src, out var mine))
                {
                    ShaderMaterial air;
                    // (the hotel Boo's own toon material: its `fade` is how solid it is drawn; its look in the air is the same, see-through)
                    if (src is ShaderMaterial own)
                    {
                        mine = (ShaderMaterial)own.Duplicate(); mine.SetShaderParameter("fade", 1f);
                        air = (ShaderMaterial)own.Duplicate(); air.SetShaderParameter("fade", AirOpacity);
                    }
                    else if (_ghost != null)
                    {
                        mine = new ShaderMaterial { Shader = _ghost };
                        if (src is BaseMaterial3D bm && bm.AlbedoTexture != null) mine.SetShaderParameter("base_tex", bm.AlbedoTexture);
                        mine.SetShaderParameter("use_vertex_color", false); mine.SetShaderParameter("lift", 1f); mine.SetShaderParameter("glow", 0.25f); mine.SetShaderParameter("opacity", 1f);
                        // (its look in the air: the same Boo, see-through and a little more aglow)
                        air = (ShaderMaterial)mine.Duplicate();
                        air.SetShaderParameter("opacity", AirOpacity); air.SetShaderParameter("glow", Mathf.Lerp(0.6f, 0.25f, AirOpacity));
                    }
                    else continue;
                    _shared[src] = mine; _sharedAir[src] = air;
                }
                mi.SetSurfaceOverrideMaterial(s, mine);
                looks.Add((mi, s, mine, _sharedAir[src]));
            }
        }
        _looks[node] = looks;
        foreach (Node n in node.FindChildren("*", "AnimationPlayer", true, false))
        {
            if (n is not AnimationPlayer ap || !ap.HasAnimation(BooClip)) continue;
            ap.GetAnimation(BooClip).LoopMode = Animation.LoopModeEnum.Linear; ap.Play(BooClip); ap.Seek(GD.Randf() * (float)ap.GetAnimation(BooClip).Length, true);
            break;
        }
        return node;
    }
    private Node3D Take()
    {
        if (_free.Count == 0) { var made = MakeBoo(); if (made != null) BoosMadeLate++; return made; }   // (none standing by: one made on the spot)
        var node = _free[^1]; _free.RemoveAt(_free.Count - 1);
        return node;
    }
    private void Give(Node3D node)
    {
        if (node != null && IsInstanceValid(node)) { node.Visible = false; _free.Add(node); }
    }
    /// <summary>A Boo's look: see-through in the air (it cannot hurt there), solid on the floor.</summary>
    private void Look(Node3D node, bool air)
    {
        if (node == null || !_looks.TryGetValue(node, out var looks)) return;
        foreach (var (mesh, surface, solid, ghost) in looks)
            if (IsInstanceValid(mesh)) mesh.SetSurfaceOverrideMaterial(surface, air ? ghost : solid);
        if (air) GhostLooks++; else SolidLooks++;
    }

    protected override void OnOver(bool aborted)
    {
        if (_landMark != null && IsInstanceValid(_landMark) && !_landMark.Fading) _landMark.FadeOut(0.2f);
        _landMark = null;
        foreach (var f in _fences) if (f.Mark != null && IsInstanceValid(f.Mark) && !f.Mark.Fading) f.Mark.FadeOut(0.2f);
        _fences.Clear(); _line.Clear();
        if (_dots != null && IsInstanceValid(_dots)) _dots.QueueFree();
        _dots = null;
        if (_root != null && IsInstanceValid(_root)) _root.QueueFree();                                  // (the Boos with it: those out and those standing by)
        _root = null; _free.Clear(); _looks.Clear();
        if (Live(Boss)) Boss.UltGlow(Boss.SnakeColor, 0f);
        if (!aborted || !InIt(Boss)) return;
        // called off (Mario is gone): he is put back over the arena as he is, shown -- not left out beyond its edge
        if (_poofedOut && !_cameBack && _mario != null && IsInstanceValid(_mario))
        {
            var spots = ReturnSpots(Mathf.Clamp(Boss.SnakeReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f)));
            Boss.UltPlace(spots[0], YawTo(spots[0], _mario.GlobalPosition));
        }
        Boss.UltFade(1f); Boss.UltClip(WaitClip);
    }
}
