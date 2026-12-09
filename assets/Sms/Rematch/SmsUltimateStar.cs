using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 314: THE STAR -- an ultimate (<see cref="SmsUltimate"/>). The three King Boos take turns RAMMING across the floor along lit lanes, faster
/// each run; on the last run all three come at once, their lanes crossing at the arena's middle in a star, and Mario finds a gap between them.
/// The beats (King Boo's knobs, "The ULTIMATE (314): the STAR"):
///   0  the GATHER (StarGatherSeconds): they laugh together, all three crowns flaring (UltimateCrownColor), and vanish.
///   1  the SINGLE RUNS (StarRuns: the real one first, then the fakes in turn). Each: a LANE lights on the floor from rim to rim through the spot
///      Mario stands on (it does not follow him), its chevrons running the way the ram will come; the rammer comes in beyond the rim at the lane's far
///      end as the camera sees it (the first straight ahead, the others StarSideAngle to either side), sinks to the floor coiling (the tell,
///      StarTells) and RAMS down the lane and out past the other rim (StarSpeeds), his underside just over the stone. Mario within StarHitRadius of
///      the lane's middle as he passes is hit -- there is no jumping him.
///   2  the STAR (the final run): three lanes through the arena's middle, a sixth of a turn apart, one of them through Mario; a longer tell
///      (StarFinalTell); they set off StarFinalStagger apart, so no two of them are in the middle at once. The dark wedges between the lanes, from
///      about 7 m out, are safe.
///   3  AFTER (StarAfterSeconds): they come back in over the arena laughing; then everyone is back in his wait.
/// The REAL one can be hit by a swung Bomb Boo while he rams (he flies into it): he takes the hit as ever and the ultimate is over. The fakes cannot.
/// 317, with TWO of him (phase 2's duo): DuoStarRuns single runs, and the last run is a CROSS ON MARIO -- two lanes at right angles through the
/// spot he stands on, the two coming from either side of where the camera looks, the second through the crossing DuoStarGap after the first. A step
/// out of one lane leaves him in the other; the four corners between them are safe. The gather and the after take DuoPace of their time.
/// 314b: the lane does not stay lit. Its warning is a few short BURSTS of light (StarTellBursts, StarTellBurstSeconds each) at an even beat through
/// the tell, the floor dark between them and while he rams (StarLaneInRam); he is off on the beat after the last. The tells are shorter with it.
/// 314c: no flashes as it ships (StarTellBursts 0). His PATH shows once, steady, for the tell's last StarPathSeconds -- half a second at the most
/// -- and is dark again as he sets off: it is seen, and he comes.
/// </summary>
public partial class SmsUltimateStar : SmsUltimate
{
    public override string KindName => "Star";

    /// <summary>One ram: who, his lane (floor points: where he comes in beyond the rim, where he goes out beyond the other; the lane's lit part is the
    /// stone between), and where he has got to.</summary>
    private sealed class Ram
    {
        public SmsKingBooRematch Who; public Vector3 From, To, Dir; public float Len, Speed, Tell, Delay, Yaw;
        public float T, S, Chev, Light; public bool Off, Done, Shook, MarkGone; public Vector3 Prev;
        public SmsFloorMark Mark; public GpuParticles3D Dust;
    }
    private readonly List<Ram> _rams = new();
    private readonly List<Vector3> _back = new();
    private int _run = -1; private float _gapT = -1f, _side = 1f; private bool _poofedOut, _cameBack;

    /// <summary>For the drives: the run under way (0.. the single runs; the count of them = the final), the runs made; the rams out now and, of each,
    /// who it is, its lane's two ends, whether he is off, how far along it he is and how long it is; the lanes lit now; the lane's half width and the
    /// hit's reach; how low the lowest of them has come over the floor; whether they are back.</summary>
    public int RunNow => _run;
    public int RunsMade { get; private set; }
    public int RamCount => _rams.Count;
    public SmsKingBooRematch RamWho(int i) => i >= 0 && i < _rams.Count ? _rams[i].Who : null;
    public Vector3 RamFrom(int i) => i >= 0 && i < _rams.Count ? _rams[i].From : Vector3.Zero;
    public Vector3 RamTo(int i) => i >= 0 && i < _rams.Count ? _rams[i].To : Vector3.Zero;
    public bool RamOff(int i) => i >= 0 && i < _rams.Count && _rams[i].Off;
    public bool RamDone(int i) => i >= 0 && i < _rams.Count && _rams[i].Done;
    public float RamAlong(int i) => i >= 0 && i < _rams.Count ? _rams[i].S : 0f;
    public float RamLength(int i) => i >= 0 && i < _rams.Count ? _rams[i].Len : 0f;
    public float RamSpeed(int i) => i >= 0 && i < _rams.Count ? _rams[i].Speed : 0f;
    /// <summary>(314b) How brightly a ram's lane is lit this frame (0 = dark, 1 = full): the tell's bursts are read off it.</summary>
    public float RamLight(int i) => i >= 0 && i < _rams.Count ? _rams[i].Light : 0f;
    public int LanesLit { get { int n = 0; foreach (var r in _rams) if (r.Mark != null && IsInstanceValid(r.Mark) && !r.Mark.Fading) n++; return n; } }
    public float LaneHalfWidth => Mathf.Max(1f, Boss.StarLaneWidth) * 0.5f;
    public float HitRadius => Mathf.Max(0.5f, Boss.StarHitRadius);
    public bool CameBack => _cameBack;
    public int SingleRuns => Mathf.Max(0, IsDuo ? Boss.DuoStarRuns : Boss.StarRuns);     // (317: phase 2's duo has its own count)
    /// <summary>317, for the drives: the last run's lanes cross on the spot Mario stood on as they lit (two of him), not at the arena's middle; and
    /// where they cross (a floor point).</summary>
    public bool CrossOnMario { get; private set; }
    public Vector3 CrossAt { get; private set; }

    protected override void OnBegin()
    {
        _side = _rng.Next(2) == 0 ? 1f : -1f;
        Chorus();
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the STAR -- {SingleRuns} single run(s), then all {_all.Count} at once; lanes {Boss.StarLaneWidth:F1} m wide, the hit reaches {HitRadius:F1} m from a lane's middle; they ram {Boss.StarRamHeight:F1} m over the floor");
    }

    protected override void Tick(float dt)
    {
        float t = StageTime;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: case 2: RunsTick(dt); break;
            case 3: AfterTick(t); break;
        }
    }

    // ---- 0: the gather: the chorus, the crowns, and gone ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.6f, Boss.StarGatherSeconds * Pace);
        float tOut = 0.45f * g, tGone = 0.8f * g;
        float flare = 1.6f * (1f - Ease(t, 0f, tGone));
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.UltimateCrownColor, flare); }
        }
        else if (!_poofedOut)
        {
            _poofedOut = true;
            foreach (var b in _all) if (InIt(b)) { b.UltPoofOut(); Hide(b); }
        }
        if (t >= g) { NextStage(SingleRuns > 0 ? 1 : 2); BeginRun(0); }
    }
    /// <summary>One of them out of sight between his runs: hidden where he is, his wait's clip on him, not to be hit.</summary>
    private void Hide(SmsKingBooRematch b)
    {
        b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f); b.UltHittable(false); b.UltHitLong(0f, 0f); b.UltClip("btelesa_wait");
    }

    // ---- 1, 2: the runs ----
    private void BeginRun(int run)
    {
        ClearRams();
        _run = run; _gapT = -1f;
        Vector3 mp = _mario.GlobalPosition; mp.Y = _floorY;
        Vector3 cam = CameraForwardFlat();
        float beyond = Mathf.Max(4.5f, Boss.StarBeyond);
        if (run < SingleRuns)
        {
            // a single run: the lane through the spot Mario stands on; the rammer comes from where the camera looks -- the first straight ahead, the
            // others off to either side in turn
            float off = run == 0 ? 0f : Mathf.DegToRad(Mathf.Clamp(Boss.StarSideAngle, 0f, 80f)) * (run % 2 == 1 ? _side : -_side);
            Vector3 u = cam.Rotated(Vector3.Up, off);
            var who = _all[run % _all.Count];
            if (!InIt(who)) who = Boss;
            _rams.Add(MakeRam(who, mp, u, beyond, Pick(Boss.StarTells, run, 0.8f), Pick(Boss.StarSpeeds, run, 32f), 0f));
        }
        else
        {
            // the star: three lanes through the arena's middle, one through Mario (he comes from across the middle); the others come from the side of
            // the arena the camera looks at. Who has which lane is drawn afresh.
            Vector3 m = mp - _centre; m.Y = 0f;
            Vector3 u0 = m.LengthSquared() > 2.25f ? -m.Normalized() : cam;
            var order = new List<SmsKingBooRematch>(); foreach (var b in _all) if (InIt(b)) order.Add(b);
            for (int i = order.Count - 1; i > 0; i--) { int j = _rng.Next(i + 1); (order[i], order[j]) = (order[j], order[i]); }
            int n = order.Count;
            float tell = Mathf.Max(0.3f, Boss.StarFinalTell), speed = Mathf.Max(5f, Boss.StarFinalSpeed);
            CrossOnMario = n == 2; CrossAt = CrossOnMario ? mp : new Vector3(_centre.X, _floorY, _centre.Z);
            if (CrossOnMario)
            {
                // (317) two of him: a CROSS ON MARIO -- two lanes at right angles through the spot he stands on, the two coming from either side of
                // where the camera looks (an eighth of a turn off it each), so a step out of one lane leaves him in the other: he has to get clear
                // of the corner. Two lanes through the arena's middle left one of them nowhere near him. The one with the shorter way to the
                // crossing sets off on the tell; the other so as to come through it DuoStarGap after him (nearer than that their bodies pass
                // through each other)
                var a = MakeRam(order[0], mp, cam.Rotated(Vector3.Up, _side * MathF.PI / 4f), beyond, tell, speed, 0f);
                var b = MakeRam(order[1], mp, cam.Rotated(Vector3.Up, -_side * MathF.PI / 4f), beyond, tell, speed, 0f);
                float ta = Flat(a.From, mp) / speed, tb = Flat(b.From, mp) / speed, gap = Mathf.Max(0.3f, Boss.DuoStarGap);
                if (ta <= tb) b.Delay = Mathf.Max(0f, gap - (tb - ta)); else a.Delay = Mathf.Max(0f, gap - (ta - tb));
                _rams.Add(a); _rams.Add(b);
            }
            else
                for (int k = 0; k < n; k++)
                {
                    Vector3 u = u0.Rotated(Vector3.Up, k * MathF.PI / Mathf.Max(1, n));
                    if (k > 0 && u.Dot(cam) < 0f) u = -u;
                    _rams.Add(MakeRam(order[k], _centre, u, beyond, tell, speed, k * Mathf.Max(0f, Boss.StarFinalStagger)));
                }
        }
        if (Debug)
            foreach (var r in _rams) GD.Print($"[SMS ultimate] {Name}: run {run + 1}{(run >= SingleRuns ? " (the STAR)" : "")}: {r.Who.Name} from {r.From} to {r.To} ({r.Len:F1} m at {r.Speed:F0} m/s; the tell {r.Tell:F2} s{(r.Delay > 0f ? $", off {r.Delay:F2} s after it" : "")})");
    }
    private static float Pick(float[] list, int i, float otherwise) => list == null || list.Length == 0 ? otherwise : list[Mathf.Min(i, list.Length - 1)];

    /// <summary>A ram along the line through a floor point, the rammer coming FROM the way `u` points: its ends `beyond` metres outside the stone, its
    /// lane's mark on the stone between, the rammer put at its start unseen.</summary>
    private Ram MakeRam(SmsKingBooRematch who, Vector3 through, Vector3 u, float beyond, float tell, float speed, float delay)
    {
        // where the line leaves the stone, either way (through is on it: one root ahead, one behind)
        Vector3 d = through - _centre; d.Y = 0f;
        float b = u.Dot(d), c = d.LengthSquared() - _stoneR * _stoneR;
        float disc = Mathf.Max(0f, b * b - c), root = Mathf.Sqrt(disc);
        float sFar = Mathf.Max(0f, -b + root), sNear = Mathf.Min(0f, -b - root);
        var r = new Ram { Who = who, Dir = -u, Tell = tell, Speed = speed, Delay = delay };
        r.From = through + u * (sFar + beyond); r.To = through + u * (sNear - beyond);
        r.From.Y = _floorY; r.To.Y = _floorY;
        r.Len = (r.To - r.From).Length(); r.Yaw = MathF.Atan2(r.Dir.X, r.Dir.Z); r.Prev = r.From;
        r.Mark = SmsFloorMark.Strip(FxParent, through + u * (sFar + 1f), through + u * (sNear - 1f), Mathf.Max(2f, Boss.StarLaneWidth), Boss.StarLaneColor, "StarLane");
        r.Mark.Param("fill", 0.2f); r.Mark.Param("edge", 1.0f); r.Mark.Param("edge_m", 0.45f); r.Mark.Param("chevron", 0.9f); r.Mark.Param("chevron_m", 7f);
        // he comes in at his hover, beyond the rim, unseen: the tell brings him down and shows him
        who.UltPlace(r.From + Vector3.Up * _hover, r.Yaw);
        who.UltFade(0f); who.UltHittable(false);
        who.UltPoofIn();
        if (!who.UltStretch(Boss.StarOwnClip, "", "wind", tell)) who.UltClip("btelesa_wait");
        return r;
    }

    private void RunsTick(float dt)
    {
        bool allDone = _rams.Count > 0;
        foreach (var r in _rams) { RamTick(r, dt); if (!r.Done) allDone = false; }
        if (!allDone) return;
        if (_gapT < 0f) { _gapT = 0f; RunsMade++; }
        _gapT += dt;
        if (_gapT < Mathf.Max(0f, Boss.StarGapSeconds)) return;
        if (_run + 1 < SingleRuns) BeginRun(_run + 1);
        else if (_run < SingleRuns) { NextStage(2); BeginRun(SingleRuns); }
        else { ClearRams(); NextStage(3); }
    }

    private void RamTick(Ram r, float dt)
    {
        var who = r.Who;
        if (r.Done || !InIt(who)) { r.Done = true; return; }
        r.T += dt;
        float ramY = _floorY + Mathf.Max(3.9f, Boss.StarRamHeight);
        if (!r.Off)
        {
            // the tell: he is shown, sinks from his hover to the floor as he coils, the lane lit and running
            float k = Ease(r.T, 0.1f * r.Tell, 0.92f * r.Tell);
            who.UltPlace(new Vector3(r.From.X, Mathf.Lerp(_floorY + _hover, ramY, k), r.From.Z), r.Yaw);
            who.UltFade(Ease(r.T, 0f, Mathf.Min(0.25f, r.Tell * 0.45f)));
            who.UltGlow(Boss.UltimateCrownColor, 1.2f * Ease(r.T, 0f, r.Tell));
            r.Chev += dt * 14f;                                                                  // (the chevrons walk the way he will come; they run once he is off)
            // (314c) the warning: his path shown once, steady, for the tell's last half second (314b's bursts of light when StarTellBursts is set)
            r.Light = TellLight(r.T, r.Tell, out float rise);
            if (r.Mark != null && IsInstanceValid(r.Mark)) { r.Mark.Alpha(r.Light); r.Mark.Pulse(rise); r.Mark.Run(r.Chev); }
            if (r.T < r.Tell + r.Delay) return;
            // off
            r.Off = true; r.T = 0f; r.S = 0f; r.Prev = r.From;
            who.UltPlace(new Vector3(r.From.X, ramY, r.From.Z), r.Yaw);
            who.UltLoop(Boss.StarOwnClip, "ram", "again", 0f);                                     // (on from "wind", where the tell left him: the lunge, into the run's loop)
            who.UltSound(Boss.StarRamSe, Boss.StarRamDb, 1f + 0.06f * _run);
            who.UltHittable(who == Boss); who.UltHitLong(2.4f, 1.2f);                              // (long in the ram: 6.4 m to his nose, 5.2 m to his back)
            r.Dust = SmsSmashFx.Trail(Boss.StarDustColor, 2.6f, 1.8f); r.Dust.Name = "StarDust"; r.Dust.TopLevel = true;
            FxParent.AddChild(r.Dust);
            if (Debug) GD.Print($"[SMS ultimate] {Name}: {who.Name} is OFF down his lane at {Time:F2} s");
            return;
        }
        // the ram: up to speed over a quarter second, then flat out; out past the far rim he fades and is gone
        float v = r.Speed * Mathf.Lerp(0.3f, 1f, Ease(r.T, 0f, 0.25f));
        r.S = Mathf.Min(r.Len, r.S + v * dt);
        Vector3 at = r.From + r.Dir * r.S;
        who.UltPlace(new Vector3(at.X, ramY, at.Z), r.Yaw);
        who.UltFade(1f - Ease(r.S, r.Len - 3.5f, r.Len - 0.3f));
        who.UltGlow(Boss.UltimateCrownColor, 1.2f);
        // his clip: the lunge, then the run's loop ("again" is "ram"'s own pose, and the loop joins itself)
        who.UltLoop(Boss.StarOwnClip, "ram", "again", 0f);
        bool onStone = Flat(at, _centre) <= _stoneR;
        if (r.Dust != null && IsInstanceValid(r.Dust)) { r.Dust.GlobalPosition = new Vector3(at.X, _floorY + 0.7f, at.Z) - r.Dir * 2.5f; if (r.Dust.Emitting != onStone) r.Dust.Emitting = onStone; }
        if (r.Mark != null && IsInstanceValid(r.Mark) && !r.Mark.Fading)
        {
            r.Chev += dt * 40f;
            // (314b) dark while he rams unless StarLaneInRam says otherwise: the bursts were the warning
            r.Light = Mathf.Clamp(Boss.StarLaneInRam, 0f, 1f);
            r.Mark.Alpha(r.Light); r.Mark.Pulse(0.9f); r.Mark.Run(r.Chev);
            // (the lane goes dark once he is past the stone's far edge)
            if (!onStone && r.S > r.Len * 0.5f) { r.Mark.FadeOut(0.25f); r.MarkGone = true; }
        }
        else r.Light = 0f;
        // the hit: Mario within reach of the stretch of lane his body covered this frame (no jumping him: he fills the lane from the floor up)
        Vector3 mp = _mario.GlobalPosition;
        if (SegmentDistanceFlat(mp, r.Prev, at) <= HitRadius && mp.Y - _floorY < Mathf.Max(3.9f, Boss.StarRamHeight) + 4f && HurtMario(new Vector3(at.X, mp.Y, at.Z) - r.Dir * 2f))
        {
            SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.5f);
            if (Debug) GD.Print($"[SMS ultimate] {Name}: {who.Name} RAMS Mario ({SegmentDistanceFlat(mp, r.Prev, at):F1} m from the lane's middle; the hit reaches {HitRadius:F1})");
        }
        else if (!r.Shook && Flat(mp, at) < 11f) { r.Shook = true; SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.22f); }
        r.Prev = at;
        if (r.S < r.Len) return;
        r.Done = true;
        Hide(who);
        if (r.Dust != null && IsInstanceValid(r.Dust)) { r.Dust.Emitting = false; FreeLater(r.Dust, 1.2); r.Dust = null; }
        if (r.Mark != null && IsInstanceValid(r.Mark)) { r.Mark.FadeOut(0.25f); r.MarkGone = true; }
    }
    /// <summary>(314b) How lit a lane is `t` seconds into a tell of `tell` seconds: StarTellBursts short flashes at an even beat (each
    /// StarTellBurstSeconds, at most 0.65 of a beat; up and down in a frame or two) and nothing between them or after the last -- the ram comes on the
    /// beat after it. `rise`: the pulse to give the lane, each burst brighter than the one before. (314c) With no bursts set -- as it ships -- the
    /// path shows ONCE, steady and bright, for the tell's last StarPathSeconds (at most the whole tell), and by the tell's end it is as lit as it is
    /// in the ram (StarLaneInRam: dark). One who sets off later than the tell (the star's stagger) waits on a path as it is in the ram.</summary>
    private float TellLight(float t, float tell, out float rise)
    {
        int n = Mathf.Max(0, Boss.StarTellBursts);
        if (n == 0)
        {
            float shown = Mathf.Min(Mathf.Max(0.05f, Boss.StarPathSeconds), tell), from = tell - shown, edge = Mathf.Min(0.04f, shown * 0.3f);
            rise = 0.9f;
            return Ease(t, from, from + edge) * Mathf.Lerp(1f, Mathf.Clamp(Boss.StarLaneInRam, 0f, 1f), Ease(t, tell - edge, tell));
        }
        float beat = Mathf.Max(0.05f, tell) / n;
        int i = Mathf.Clamp((int)(t / beat), 0, n - 1);
        float lit = Mathf.Min(Mathf.Max(0.03f, Boss.StarTellBurstSeconds), beat * 0.65f), ramp = Mathf.Min(0.025f, lit * 0.3f), into = t - i * beat;
        rise = 0.9f * (i + 1) / n;
        return Ease(into, 0f, ramp) * (1f - Ease(into, lit - ramp, lit));
    }
    /// <summary>A point's distance from a stretch of floor (a to b), flat.</summary>
    private static float SegmentDistanceFlat(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector2 P = new(p.X, p.Z), A = new(a.X, a.Z), B = new(b.X, b.Z), ab = B - A;
        float l2 = ab.LengthSquared();
        float k = l2 > 1e-6f ? Mathf.Clamp((P - A).Dot(ab) / l2, 0f, 1f) : 0f;
        return (P - (A + ab * k)).Length();
    }
    private void FreeLater(Node n, double seconds)
    {
        var gone = n; var tree = GetTree(); if (tree == null) { gone.QueueFree(); return; }
        tree.CreateTimer(seconds).Timeout += () => { if (IsInstanceValid(gone)) gone.QueueFree(); };
    }
    /// <summary>The last run's lanes and dust let go (the marks fade and free themselves).</summary>
    private void ClearRams()
    {
        foreach (var r in _rams)
        {
            if (r.Mark != null && IsInstanceValid(r.Mark) && !r.Mark.Fading) r.Mark.FadeOut(0.25f);
            if (r.Dust != null && IsInstanceValid(r.Dust)) { r.Dust.Emitting = false; FreeLater(r.Dust, 1.2); }
        }
        _rams.Clear();
    }

    // ---- 3: after: back over the arena, laughing ----
    private void AfterTick(float t)
    {
        if (!_cameBack) { _cameBack = true; ComeBack(); Chorus(); }
        foreach (var b in _all) if (InIt(b)) b.UltFade(Ease(t, 0f, 0.3f));
        if (t >= Mathf.Max(0.4f, Boss.StarAfterSeconds * Pace)) Finish();
    }
    /// <summary>Everyone still in it and out of sight (or down at the floor) comes back in over the arena: at spots about its middle, a third of a turn
    /// apart, at his hover, facing Mario.</summary>
    private void ComeBack(SmsKingBooRematch but = null)
    {
        if (_back.Count == 0) _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.StarReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i]; if (!InIt(b) || b == but) continue;
            b.UltPlace(_back[i % _back.Count], b.UltYaw); b.UltFace(_mario.GlobalPosition);
            b.UltHittable(false); b.UltGlow(Boss.UltimateCrownColor, 0f); b.UltFade(0f); b.UltClip("btelesa_wait");
            b.UltPoofIn();
        }
    }

    protected override void OnOver(bool aborted)
    {
        ClearRams();
        if (!aborted) return;
        // called off (the real one was hit as he rammed, or someone is gone): whoever is still in it comes back in over the arena, shown; the real one,
        // taken by his hit down at the floor, is lifted to his hover as he tumbles (his tongue and tail swing through the tumble)
        ComeBack(BossTaken ? Boss : null);
        foreach (var b in _all) if (InIt(b) && !(BossTaken && b == Boss)) b.UltFade(1f);
        if (BossTaken && Boss != null && IsInstanceValid(Boss)) Boss.UltRiseTo(_floorY + _hover, 0.45f);
    }
}
