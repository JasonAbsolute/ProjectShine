using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 315: THE GIANT -- an ultimate (<see cref="SmsUltimate"/>). The two fakes fly INTO the real King Boo and he swells to GiantSize times his
/// size, hanging beyond the arena's edge; he SLAMS his tongue down across the floor, then SWEEPS it over the whole floor once; then he bursts back
/// into three.
/// The beats (King Boo's knobs, "The ULTIMATE (315): the GIANT"):
///   0  the MERGE: they laugh together; the real one glides out beyond the rim on the side the camera looks at (GiantGatherSeconds), rearing his
///      tongue up; the fakes fly into him one by one (GiantMergeSeconds each) and he swells a step with each (GiantSwellSeconds), backing off the
///      rock and sinking beside it as he grows, until his face looms over the edge of the arena -- his mouth under the level of the floor.
///   1  the SLAMS (GiantSlams): a strip lights on the floor from under his mouth through the spot Mario stands on and on to the far rim; he turns to
///      it through the tell (GiantTells), throws his tongue down along it (GiantSlamSeconds: it shoots out across the whole arena as it comes), it
///      lies GiantLieSeconds -- a Mario on the strip is hit -- and he lifts it (GiantLiftSeconds).
///   2  the SWEEP: a band of light wipes across the floor the way the tongue will come, once, at the tongue's own speed; then he slams it down at
///      that edge of the arena and sweeps it across the whole floor (GiantSweepDegPerSec). There is no running from it and no going round it: JUMP
///      it -- it lies GiantTongueTop high. 335: and it COMES BACK (GiantSweepBack) -- at the far edge it lies off the stone while a band of
///      light wipes back the way it will come, then it sweeps back quicker than it went (GiantSweepBackDegPerSec): a second jump.
///   3  the BURST (GiantBurstSeconds): he shrinks in a flash, the fakes fly out of him, and all three come back in over the arena laughing.
/// None of them can be hit through it; a Bomb Boo his tongue lands on or sweeps through bursts where it is (no blast).
/// 317b (Jaysonn: "lets remove the tounge attack from the 2nd phase. since adding one boo to king wouldnt make much sense"): the giant is the
/// FINAL PHASE's alone. Phase 2's duo (317) had a form of it -- one fake flown into him, a smaller giant -- which is gone: the duo never picks it.
/// HOW IT FITS THE ARENA. The numbers under "the lying tongue" below are read off his clip's "down" pose (GiantOwnClip, on his own size): from
/// them the game works out how high to hang him so that the tongue's underside clears the stone's kerb, how far out so that his lower lip is
/// off the rock's side, and how much longer to make the tongue's outer part so that it reaches the far rim. Where it lies is then one straight
/// line from his node -- the strip lit for it, and the line Mario is tested against. He hangs LOW: the fight's camera looks down at the floor
/// from high behind Mario, and a giant hung over the floor (the first cut: the tongue slanting down to it from 7 m up) had all but his chin
/// above the picture's top edge.
/// </summary>
public partial class SmsUltimateGiant : SmsUltimate
{
    public override string KindName => "Giant";

    // ---- the lying tongue, on his own size (x his size for the giant), read off the clip's "down" pose with his tongue's stretch at BaseStretch:
    // how far ahead of his node its lying part begins (jnt_sita_2) and how far under his node its middle line lies; that part's length AS IT IS
    // DRAWN, in two pieces -- what its joints span (jnt_sita_2 to jnt_sita_4: the piece the outer stretch multiplies) and the tip beyond the
    // fourth joint (the mesh's tip is carried by that joint alone: nothing stretches it, and the joint after it, eff_sita, carries none of the
    // mesh); its half width and its thickness (the clip makes the outer part half as wide and half as thick as his tongue is); and how far
    // ahead of his node his body's front (his lower lip, thrown down) reaches at the height of the floor
    private const float BaseStretch = 1.15f, FlatAhead = 4.633f, FlatUnder = 0.170f, FlatJoints = 4.433f, FlatTip = 2.372f, FlatHalfWide = 1.15f, FlatThick = 0.38f, BodyAhead = 5.55f;
    // its underside over the floor (the kerb stands 0.3); its start outside the near rim at the least; its end past the far one; his body's front off
    // the rock's side (his hands, flung out, come 1.5 m from it as he turns to the sweep's edge); and where he hangs at his own size, before he
    // swells: his node over the floor, and beyond the stone's edge
    private const float KerbClear = 0.35f, RimStart = 1.7f, RockClear = 1.6f, StartHeight = 4f, StartBeyond = 8f;
    /// <summary>329: how far past the far rim the lying tongue ends (the knob; 2.5 m before it), and how much longer its outer part is while it hangs
    /// and winds up.</summary>
    private float RimPast => Mathf.Clamp(Boss.GiantReach, 0f, 14f);
    private float HangOuter => Mathf.Clamp(Boss.GiantTongueLong, 1f, 2f);
    /// <summary>329: the whole tongue's stretch drawn in while it turns between lying, hanging and reared: he hangs beside the rock with his mouth
    /// near the floor's level, and a tongue turned past level at any longer would go through the stone.</summary>
    private const float ReelStretch = 0.4f;
    /// <summary>335: the wind-up is never played quicker than this (seconds; GiantWindSeconds where that is less). Rearing in the half second of
    /// the fourth slam's tell, the tongue's tip snapped at the top (1900 m/s2 on the drive's reading; 1500 is where a pop begins to show).
    /// A slam whose tell is shorter than it has its tongue on the way up that much BEFORE its strip lights.</summary>
    private const float WindFloor = 0.6f;
    private float Wind(float tell) { float w = Mathf.Clamp(Boss.GiantWindSeconds, 0.2f, 1.2f); return Mathf.Max(Mathf.Min(w, tell), Mathf.Min(w, WindFloor)); }
    private bool _wound, _lit;
    /// <summary>329: a sound of the giant, heard all over the arena (GiantSoundWide) or through his own sound as before.</summary>
    private void Snd(string se, float db, float pitch) { if (Boss.GiantSoundWide) SoundWide(se, db, pitch); else Boss.UltSound(se, db, pitch); }
    /// <summary>329: the wind-up: the tongue brought up from its hang for the throw, `seconds` long, ending as the tell does.</summary>
    /// <summary>329: through the wind-up the long hang is drawn in to his own length (its first 40%): swung up long, it would sweep through the floor.</summary>
    private void WindTick(float since, float seconds)
    {
        float w = Mathf.Max(0.2f, seconds);                                                     // (drawn in short as it swings forward out of the hang, back to his own length as it rears)
        float k = since < 0.3f * w ? 1f - Ease(since, 0f, 0.3f * w) : Ease(since, 0.6f * w, w);  // (1 = full, 0 = drawn in)
        _outer = since < 0.3f * w ? Mathf.Lerp(0.6f, HangOuter, k) : Mathf.Lerp(0.6f, 1f, k);
        Boss.UltTongue(Mathf.Lerp(ReelStretch, BaseStretch, k), _outer);
    }
    private void BeginWind(float seconds)
    {
        _wound = true;
        if (!Boss.UltStretch(Boss.GiantOwnClip, "ready", "rear", Mathf.Max(0.2f, seconds))) GD.PushWarning($"[SMS ultimate] {Name}: no clip {Boss.GiantOwnClip} -- the giant has no tongue to wind up");
        Snd(Boss.GiantWindSe, Boss.GiantWindDb, 0.7f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the tongue is WOUND UP at {Time:F2} s ({seconds:F2} s, to the throw)");
    }
    /// <summary>317: a Bomb Boo whose underside is this near over the lying tongue's top bursts as one touching it does (metres); and the frame the
    /// tongue has just landed (it came down through whatever floats over the strip).</summary>
    private const float BooNear = 0.4f;
    private bool _landed;

    /// <summary>For the drives: his size now and the fakes merged; the slam under way (0.., -1 none), its part (0 the tell, 1 the slam, 2 it lies,
    /// 3 the lift) and the slams made; the sweep's part (-1 none, 0 the tell, 1 the slam, 2 the sweep, 3 the lift), its two edges and where it is now
    /// (degrees off the line to the arena's middle, + to his left) and its speed now (degrees a second); whether the tongue lies now; the line it
    /// lies along (floor points: where its lying part begins, where its drawn tip ends), its half width and how high its top is; the strip lit
    /// now; where his node hangs at his full size; his full size.</summary>
    public float SizeNow => _size;
    public int Merged { get; private set; }
    public int SlamNow => Stage == 1 ? _slam : -1;
    public int SlamPart => Stage == 1 ? _part : -1;
    public int SlamsMade { get; private set; }
    public int SweepPart => Stage == 2 ? _part : -1;
    /// <summary>335, for the drives: the sweep's pass under way (0 over, 1 back again; -1 none) -- SweepPart 4 is the tell of its coming back, the
    /// tongue lying off the stone at the far edge -- how many passes have been made, this pass's two edges and its speed (degrees a second).</summary>
    public int SweepPass => Stage == 2 ? _pass : -1;
    public int SweepPasses { get; private set; }
    public float SweepPassFromDeg => Mathf.RadToDeg(PassFrom);
    public float SweepPassToDeg => Mathf.RadToDeg(PassTo);
    public float SweepRateDeg => Mathf.RadToDeg(SweepRate);
    public float SweepFromDeg => Mathf.RadToDeg(_sweepFrom);
    public float SweepToDeg => Mathf.RadToDeg(_sweepTo);
    public float SweepNowDeg => Mathf.RadToDeg(_yawOff);
    public float SweepSpeedNow { get; private set; }
    public bool SweepDone { get; private set; }
    public bool TongueLies => _lies;
    public Vector3 FlatFrom => FlatPoint(FlatAhead * _size);
    public Vector3 FlatTo => FlatPoint(FlatAhead * _size + FlatLen);
    public float TongueHalfWidth => FlatHalfWide * _size;
    public float TongueTop => KerbClear + FlatThick * _size;
    public SmsFloorMark Strip => _mark != null && IsInstanceValid(_mark) ? _mark : null;
    /// <summary>335: the slam under way has lit its strip (a tell shorter than the wind-up's floor: the tongue starts up a moment before it does).</summary>
    public bool StripLit => Stage == 1 && _lit;
    public Vector3 StripFrom { get; private set; }
    public Vector3 StripTo { get; private set; }
    public float StripHalfWidth => TongueHalfWidth + 0.6f;
    public Vector3 FullSpot => NodeAt(Full);
    public float FullSize => Full;
    public float OuterFull => OuterAt(Full);
    public bool BurstDone { get; private set; }
    /// <summary>For the drives: the Bomb Boos his tongue has burst.</summary>
    public int BoosBurst { get; private set; }

    /// <summary>His full size and his slams (317b: the duo's own, DuoGiantSize and DuoGiantSlams, went with its giant).</summary>
    private float Full => Mathf.Clamp(Boss.GiantSize, 1.5f, 4f);
    public int Slams => Mathf.Max(0, Boss.GiantSlams);
    private float FlatLen => LenAt(_size, _outer);
    /// <summary>The lying part's drawn length at a size, its outer part stretched so much.</summary>
    private static float LenAt(float size, float outer) => (FlatJoints * outer + FlatTip) * size;
    /// <summary>How far from the arena's middle his node hangs at a size, and how high over the floor.</summary>
    private float DistAt(float size)
    {
        float full = Full, k = full > 1f ? Mathf.Clamp((size - 1f) / (full - 1f), 0f, 1f) : 1f;
        float dFull = Mathf.Max(_stoneR + RimStart + FlatAhead * full, _rockR + RockClear + BodyAhead * full);
        return Mathf.Lerp(_stoneR + StartBeyond, dFull, k);
    }
    private float HeightAt(float size)
    {
        float full = Full, k = full > 1f ? Mathf.Clamp((size - 1f) / (full - 1f), 0f, 1f) : 1f;
        return Mathf.Lerp(StartHeight, FlatUnder * full + KerbClear + 0.5f * FlatThick * full, k);
    }
    /// <summary>The outer part's stretch that takes the lying tongue's drawn tip from where the lying part begins to RimPast beyond the far rim.</summary>
    private float OuterAt(float size) => Mathf.Max(HangOuter, ((DistAt(size) - FlatAhead * size + _stoneR + RimPast) / size - FlatTip) / FlatJoints);
    /// <summary>The sweep's edge, off the line to the arena's middle: the knob's, or (0) where the whole lying tongue is just off the stone.</summary>
    private float SweepEdge => Boss.GiantSweepHalfAngle > 0.5f ? Mathf.DegToRad(Mathf.Clamp(Boss.GiantSweepHalfAngle, 5f, 80f))
        : MathF.Asin(Mathf.Clamp((_stoneR + FlatHalfWide * Full + 0.3f) / DistAt(Full), 0f, 0.98f));
    private float _rockR;
    private Vector3 _out; private float _yawIn, _yawOff, _size = 1f, _outer = 1f;
    private int _slam = -1, _part; private float _partT, _yawFrom, _yawTo, _sizeFrom, _sizeTo, _swellT = -1f, _sweepFrom, _sweepTo, _sweepT, _dustT;
    private bool _lies, _previewOn; private int _fakeNow = -1; private float _fakeT;
    private Vector3 _start, _fakeFrom;
    private SmsFloorMark _mark, _preview;
    private readonly List<Vector3> _back = new(); private readonly List<Vector3> _burstFrom = new();
    private Vector3 _bossBurstFrom; private bool _burstSet, _chorused;

    /// <summary>Where his node hangs at a size: beyond the rim on his side. Whole, he hangs LOW beside the rock -- his mouth under the level of the
    /// floor, his eyes over its edge -- so low that his lying tongue rests on the floor, and far enough out that his lower lip, thrown down, is off
    /// the rock's side (the tongue then begins a few metres outside the rim and bridges the gap). At his own size he hangs a little outside the
    /// rim, half his usual hover up: the fight's camera looks down at the floor, and what hangs high beyond the far rim is over its picture.</summary>
    private Vector3 NodeAt(float size)
    {
        float d = DistAt(size), h = HeightAt(size);
        return new Vector3(_centre.X + _out.X * d, _floorY + h, _centre.Z + _out.Z * d);
    }
    /// <summary>A floor point `ahead` metres before his node along the way he faces now.</summary>
    private Vector3 FlatPoint(float ahead)
    {
        float yaw = _yawIn + _yawOff; Vector3 n = Boss.GlobalPosition;
        return new Vector3(n.X + MathF.Sin(yaw) * ahead, _floorY, n.Z + MathF.Cos(yaw) * ahead);
    }
    private void Put() => Boss.UltPlace(NodeAt(_size), _yawIn + _yawOff);

    protected override void OnBegin()
    {
        _out = CameraForwardFlat();                                                             // (beyond the rim where the player is looking)
        _yawIn = MathF.Atan2(-_out.X, -_out.Z);                                                 // facing the arena's middle from there
        var floor = SmsArenaFloor.Current;                                                      // (the rock's own radius: its side stands a little outside the stone's walkable edge)
        _rockR = floor != null && IsInstanceValid(floor) && floor.Radius > _stoneR ? floor.Radius : _stoneR + 1.3f;
        _start = Boss.GlobalPosition; _yawFrom = Boss.UltYaw;
        Chorus(bossClip: false);
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        _outer = 1f; Boss.UltTongue(BaseStretch, _outer);                                       // (329: his tongue HANGS through the merge, in his wait's own clip; it is wound up only for a throw; his own length while over the stone)
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the GIANT -- x{Full:F1}; he hangs {Flat(NodeAt(Full), _centre):F1} m from the middle, {NodeAt(Full).Y - _floorY:F1} m up; the tongue's outer part x{OuterAt(Full):F2}: it lies {LenAt(Full, OuterAt(Full)):F1} m long, {2f * FlatHalfWide * Full:F1} m wide, its top {KerbClear + FlatThick * Full:F1} m over the floor");
    }

    protected override void Tick(float dt)
    {
        if (_swellT >= 0f) SwellTick(dt);
        switch (Stage)
        {
            case 0: MergeTick(dt); break;
            case 1: SlamsTick(dt); break;
            case 2: SweepTick(dt); break;
            case 3: BurstTick(dt); break;
        }
        if (_lies && !_resting) { LieHit(); LieBoos(_landed); }                                 // (335: resting off the stone between the sweep's two passes it hits no one)
        _landed = false;
    }

    // ---- 0: the merge ----
    private void MergeTick(float dt)
    {
        float t = StageTime, g = Mathf.Max(0.8f, Boss.GiantGatherSeconds * Pace);   // (under 0.8 s the rear-up's clip would be played faster than it is drawn; 317: the duo's is brisker, DuoPace of it -- as its merge, swell and burst are)
        if (_fakeNow < 0)
        {
            // he glides out beyond the rim, turning to face the arena, and sinks once his tongue is up out of its hang (the second half of the
            // glide: hung, it reaches 7 m under him); the crowns' flare dies down
            float k = Ease(t, 0f, g);
            Vector3 to = NodeAt(1f), at = _start.Lerp(to, k);
            at.Y = Mathf.Lerp(_start.Y, to.Y, Ease(t, 0.65f * g, g));                           // (329: he sinks later -- his tongue now hangs, and sunk over the stone it would go into the floor)
            Boss.UltPlace(at, Mathf.LerpAngle(_yawFrom, _yawIn, Ease(t, 0f, g * 0.8f)));
            _outer = Mathf.Lerp(1f, HangOuter, Mathf.Clamp((Flat(at, _centre) - _rockR - 2f) / 6f, 0f, 1f)); Boss.UltTongue(BaseStretch, _outer);   // (329: the long hang grows only once he is out past the rock's side)
            float flare = 1.6f * (1f - k);
            foreach (var b in _all) if (InIt(b)) b.UltGlow(Boss.UltimateCrownColor, flare);
            if (t < g) return;
            NextFake();
            return;
        }
        Put();
        if (_fakeNow >= _fakes.Count)
        {
            // all in: the last swell runs out, a deep laugh, and on to the slams
            if (_swellT >= 0f) return;
            if (_size < Full - 0.01f) { Swell(Full); return; }                                  // (a fake dropped out on its way: he swells the rest by himself -- short of his size his tongue would hang over the floor)
            Snd(Boss.LaughSe, Boss.LaughDb, Mathf.Clamp(Boss.GiantLaughPitch, 0.4f, 1.5f));
            SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.4f);
            if (Slams > 0) { NextStage(1); BeginSlam(0); }
            else if (Boss.GiantSweep) { NextStage(2); BeginSweep(); }                           // (GiantSlams 0: straight to the sweep)
            else NextStage(3);
            return;
        }
        // a fake flies into him: slow off its mark, fast at the end, shrinking and fading as it goes in
        var f = _fakes[_fakeNow];
        _fakeT += dt;
        float u = Mathf.Clamp(_fakeT / Mathf.Max(0.2f, Boss.GiantMergeSeconds * Pace), 0f, 1f), e = u * u;
        Vector3 into = Boss.BodyPoint + Vector3.Up * (0.4f * _size);
        if (InIt(f))
        {
            Vector3 at = _fakeFrom.Lerp(into, e);
            f.UltPlace(at, f.UltYaw); f.UltFace(into);
            f.UltSize(Mathf.Lerp(1f, 0.45f, e)); f.UltFade(1f - Ease(u, 0.62f, 1f));
        }
        if (u < 1f) return;
        if (InIt(f)) { f.UltFade(0f); f.UltSize(1f); f.UltClip("btelesa_wait"); }
        Merged++;
        // he swells a step
        float step = Mathf.Pow(Merged / (float)Mathf.Max(1, _fakes.Count), 1.32f);
        Swell(1f + (Full - 1f) * step);
        Boss.UltFlash(0.18f); Snd(Boss.ArriveSe, 2f, 0.9f - 0.15f * Merged);
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.25f + 0.1f * Merged);
        NextFake();
    }
    private void NextFake()
    {
        _fakeNow++; _fakeT = 0f;
        while (_fakeNow < _fakes.Count && !InIt(_fakes[_fakeNow])) _fakeNow++;
        if (_fakeNow < _fakes.Count) { _fakeFrom = _fakes[_fakeNow].GlobalPosition; _fakes[_fakeNow].UltGlow(Boss.UltimateCrownColor, 1.2f); }
        else if (Merged == 0) Swell(Full);                                                      // (no fake to take in: he swells by himself)
    }
    private void Swell(float to) { _sizeFrom = _size; _sizeTo = to; _swellT = 0f; }
    private void SwellTick(float dt)
    {
        _swellT += dt;
        float k = Mathf.Clamp(_swellT / Mathf.Max(0.05f, Boss.GiantSwellSeconds * Pace), 0f, 1f);
        _size = Mathf.Lerp(_sizeFrom, _sizeTo, Mathf.SmoothStep(0f, 1f, k));
        Boss.UltSize(_size);
        if (Stage <= 2) Put();
        if (k >= 1f) _swellT = -1f;
    }

    // ---- 1: the slams ----
    private void BeginSlam(int slam)
    {
        _slam = slam; _part = 0; _partT = 0f; _lies = false; _wound = false; _lit = false;
        _yawFrom = _yawOff; _yawTo = _yawOff;
        // (335: its strip lights at once, as it always did -- unless its tell is shorter than the wind-up may be played: then the tongue starts
        // up first and the strip lights the difference on, SlamsTick)
        if (Wind(Tell(slam)) <= Tell(slam)) LightSlam();
    }
    /// <summary>The slam's strip lights: from under his mouth through the spot Mario stands on NOW, to where the tongue will end.</summary>
    private void LightSlam()
    {
        _lit = true;
        Vector3 n = Boss.GlobalPosition, mp = _mario.GlobalPosition;
        float want = MathF.Atan2(mp.X - n.X, mp.Z - n.Z);
        _yawFrom = _yawOff; _yawTo = Mathf.Wrap(want - _yawIn, -MathF.PI, MathF.PI);
        LightStrip(_yawTo);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: slam {_slam + 1} of {Slams}: the strip {Mathf.RadToDeg(_yawTo):F1} degrees off the middle, through Mario at {mp}; the tell {Tell(_slam):F2} s{(_partT > 0.001f ? $" (the tongue already {_partT:F2} s on its way up)" : "")}");
    }
    private float Tell(int slam) { var t = Boss.GiantTells; return t == null || t.Length == 0 ? 0.9f : Mathf.Max(0.2f, t[Mathf.Min(slam, t.Length - 1)]); }
    /// <summary>The strip the tongue will lie on, lit along a heading (off the line to the arena's middle).</summary>
    private void LightStrip(float yawOff)
    {
        if (_mark != null && IsInstanceValid(_mark)) _mark.FadeOut(0.2f);
        float yaw = _yawIn + yawOff, full = Full; Vector3 n = NodeAt(full);
        Vector3 f = new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw));
        float a = FlatAhead * full - 0.5f, b = FlatAhead * full + LenAt(full, OuterAt(full)) + 0.5f;
        StripFrom = new Vector3(n.X + f.X * a, _floorY, n.Z + f.Z * a); StripTo = new Vector3(n.X + f.X * b, _floorY, n.Z + f.Z * b);
        _mark = SmsFloorMark.Strip(FxParent, StripFrom, StripTo, 2f * (FlatHalfWide * full + 0.6f), Boss.GiantStripColor, "GiantStrip");
        _mark.Param("fill", 0.2f); _mark.Param("edge", 1.0f); _mark.Param("edge_m", 0.5f); _mark.Param("chevron", 0.8f); _mark.Param("chevron_m", 8f);
    }
    private void SlamsTick(float dt)
    {
        _partT += dt;
        switch (_part)
        {
            case 0:
            {
                // (335: `lead` -- how long the tongue is on its way up before the strip lights: 0 but where the tell is shorter than the wind-up
                // may be played; `since` -- the seconds since the strip lit)
                float tell = Tell(_slam), wind = Wind(tell), lead = Mathf.Max(0f, wind - tell), since = _partT - lead, windAt = lead + tell - wind;
                if (!_lit && since >= 0f) LightSlam();
                if (_lit) _yawOff = Mathf.Lerp(_yawFrom, _yawTo, Ease(since, 0f, tell * 0.75f));
                Put();
                if (_lit && _mark != null && IsInstanceValid(_mark)) { _mark.Alpha(Ease(since, 0f, 0.18f)); _mark.Pulse(0.6f * Ease(since, 0f, tell)); _mark.Run(since * 18f); }
                if (!_wound && _partT >= windAt) BeginWind(wind);                                     // (329: the tongue comes up out of its hang for the last of the tell)
                if (_wound) WindTick(_partT - windAt, wind);
                if (_partT >= lead + tell) BeginThrow();
                break;
            }
            case 1: if (ThrowTick()) { _part = 2; _partT = 0f; } break;
            case 2:
                if (_partT >= Mathf.Max(0.05f, Boss.GiantLieSeconds)) BeginLift();
                break;
            case 3:
                if (!LiftTick()) break;
                SlamsMade++;
                if (_slam + 1 < Slams) BeginSlam(_slam + 1);
                else if (Boss.GiantSweep) { NextStage(2); BeginSweep(); }
                else { NextStage(3); }
                break;
        }
    }
    /// <summary>The throw: the clip's "rear" .. "down", the tongue's outer part shooting out as it comes over.</summary>
    private void BeginThrow()
    {
        _part = 1; _partT = 0f; _yawOff = _yawTo; Put();
        Boss.UltStretch(Boss.GiantOwnClip, "rear", "down", Mathf.Max(0.08f, Boss.GiantSlamSeconds));
        Snd(Boss.LickSe, 2f, 0.6f);
    }
    private bool ThrowTick()
    {
        float s = Mathf.Max(0.08f, Boss.GiantSlamSeconds);
        _outer = Mathf.Lerp(1f, OuterAt(_size), Ease(_partT, 0.15f * s, s));                    // (329: from his own length -- the wind-up drew the long hang in)
        Boss.UltTongue(BaseStretch, _outer); Put();
        if (_partT < s) return false;
        // it lands
        _outer = OuterAt(_size); Boss.UltTongue(BaseStretch, _outer);
        _lies = true; _landed = true;
        Snd(Boss.GiantSlamSe, Boss.GiantSlamDb, 0.8f); Snd(Boss.GiantSlapSe, Boss.GiantSlapDb, 0.75f);
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.9f);
        if (_mark != null && IsInstanceValid(_mark)) { _mark.Alpha(1.6f); _mark.Pulse(1f); }
        Dust(5);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the tongue is DOWN at {Time:F2} s -- it lies from {FlatFrom} to {FlatTo}");
        return true;
    }
    private void BeginLift()
    {
        _part = 3; _partT = 0f; _lies = false; _liftDrop = false;
        if (_mark != null && IsInstanceValid(_mark)) { _mark.FadeOut(0.3f); _mark = null; }
    }
    private bool _liftDrop;
    /// <summary>329: the lift in two moves: the lying tongue is REELED IN along the floor (its first 40%, still in the clip's "down" pose), and only
    /// then drops down the rock's side to hang ("down" .. "again"). Turned down while still long it would swing down through the stone.</summary>
    private bool LiftTick()
    {
        float s = Mathf.Max(0.15f, Boss.GiantLiftSeconds), reel = 0.4f * s;
        float k;
        if (_partT < reel) { k = 1f - Ease(_partT, 0f, reel); _outer = Mathf.Lerp(0.6f, OuterAt(_size), k); }
        else
        {
            if (!_liftDrop) { _liftDrop = true; Boss.UltStretch(Boss.GiantOwnClip, "down", "again", s - reel); }
            k = Ease(_partT, reel + 0.45f * (s - reel), s); _outer = Mathf.Lerp(0.6f, HangOuter, k);   // (let out again once it is turned down)
        }
        Boss.UltTongue(Mathf.Lerp(ReelStretch, BaseStretch, k), _outer); Put();
        return _partT >= s;
    }
    /// <summary>Puffs of dust off the floor along the lying tongue's EDGES (where it lies over the stone): both of them (side 0), or the one to
    /// his left (+1) or to his right (-1) -- the edge it trails as it sweeps. From beside it: puffs thrown up under it stand half in it.</summary>
    private void Dust(int count, int side = 0)
    {
        Vector3 a = FlatFrom, b = FlatTo;
        float yaw = _yawIn + _yawOff; Vector3 left = new Vector3(MathF.Cos(yaw), 0f, -MathF.Sin(yaw));
        for (int i = 0; i < count; i++)
        {
            Vector3 mid = a.Lerp(b, (i + 0.5f) / count);
            for (int s = -1; s <= 1; s += 2)
            {
                if (side != 0 && s != side) continue;
                Vector3 p = mid + left * (s * (TongueHalfWidth + 1f));
                if (Flat(p, _centre) > _stoneR - 1f) continue;
                var fx = SmsSmashFx.Smoke(FxParent, p, TongueHalfWidth * 0.8f, 6, new Color(0.75f, 0.7f, 0.68f, 0.7f));
                if (fx.ProcessMaterial is ParticleProcessMaterial pm) { pm.Direction = left * s; pm.Spread = 75f; }   // (thrown OUT from under it, not back in under it)
            }
        }
    }
    /// <summary>While it lies: a Mario on it -- within its half width of its middle line, his feet under its top -- is hit.</summary>
    private void LieHit()
    {
        Vector3 mp = _mario.GlobalPosition, a = FlatFrom, b = FlatTo;
        Vector2 P = new(mp.X, mp.Z), A = new(a.X, a.Z), B = new(b.X, b.Z), ab = B - A;
        float l2 = ab.LengthSquared(), k = l2 > 1e-6f ? Mathf.Clamp((P - A).Dot(ab) / l2, 0f, 1f) : 0f;
        Vector2 near = A + ab * k;
        if ((P - near).Length() > TongueHalfWidth + 0.3f || mp.Y - _floorY > TongueTop) return;
        if (HurtMario(new Vector3(near.X, mp.Y, near.Y)) && Debug) GD.Print($"[SMS ultimate] {Name}: the tongue has Mario ({(P - near).Length():F1} m from its middle line, his feet {mp.Y - _floorY:F1} m up; it is {TongueHalfWidth:F1} m to a side and {TongueTop:F1} m high)");
    }

    /// <summary>While it lies: a Bomb Boo the tongue lies on or sweeps into BURSTS where it is (its own burst, no blast -- nothing can be hit through
    /// the giant, and a Boo left floating there would stand half in the tongue). One Mario carries goes too, if it swings into it.
    /// 317: as it LANDS it has come down through whatever floats over the strip, so a Boo over it bursts at any height (a Boo bobs up to 1.8 m
    /// clear of the floor: one that was up as the tongue landed was left floating a hand's breadth over it); and while it lies or sweeps, one within
    /// BooNear of its top goes as one touching it does.</summary>
    private void LieBoos(bool landing = false)
    {
        Vector3 a = FlatFrom, b = FlatTo;
        Vector2 A = new(a.X, a.Z), ab = new Vector2(b.X, b.Z) - A;
        float l2 = ab.LengthSquared();
        if (l2 < 1e-6f) return;
        for (int i = SmsBombBoo.All.Count - 1; i >= 0; i--)
        {
            var boo = SmsBombBoo.All[i];
            if (boo == null || !IsInstanceValid(boo) || boo.State == SmsBombBoo.Phase.Gone || boo.IsBig || boo.IsLobbed) continue;
            Vector3 p = boo.GlobalPosition; Vector2 P = new(p.X, p.Z);                         // (its origin is its body's middle)
            float k = Mathf.Clamp((P - A).Dot(ab) / l2, 0f, 1f), reach = boo.BodyReach;
            if ((P - (A + ab * k)).Length() > TongueHalfWidth + 0.5f * reach) continue;
            if (!landing && p.Y - reach - _floorY > TongueTop + BooNear) continue;
            if (Debug) GD.Print($"[SMS ultimate] {Name}: the tongue {(landing ? "lands on" : "bursts")} {boo.Name} ({boo.State}) at {p}");
            boo.Explode(false);
            BoosBurst++;
        }
    }

    // ---- 2: the sweep ----
    private void BeginSweep()
    {
        _part = 0; _partT = 0f; _lies = false; _sweepT = 0f; _wound = false; _pass = 0; _resting = false;
        // from the edge further from Mario, so it comes at him across the floor
        Vector3 n = Boss.GlobalPosition, mp = _mario.GlobalPosition;
        float m = Mathf.Wrap(MathF.Atan2(mp.X - n.X, mp.Z - n.Z) - _yawIn, -MathF.PI, MathF.PI);
        float edge = SweepEdge;
        _sweepFrom = m >= 0f ? -edge : edge; _sweepTo = -_sweepFrom;
        _yawFrom = _yawOff;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the SWEEP: from {Mathf.RadToDeg(_sweepFrom):F0} to {Mathf.RadToDeg(_sweepTo):F0} degrees at {Boss.GiantSweepDegPerSec:F0} a second ({SweepSeconds:F2} s){(Boss.GiantSweepBack ? $", and BACK at {Boss.GiantSweepBackDegPerSec:F0} a second" : "")}; Mario is {Mathf.RadToDeg(m):F0} degrees off the middle");
    }
    /// <summary>335: the pass under way (0 over, 1 back again), its two edges and its speed; and whether the tongue is RESTING off the stone at
    /// the far edge between the two (it hits no one there).</summary>
    private int _pass; private bool _resting;
    private float PassFrom => _pass == 0 ? _sweepFrom : _sweepTo;
    private float PassTo => _pass == 0 ? _sweepTo : _sweepFrom;
    private float SweepRate => Mathf.DegToRad(Mathf.Clamp(_pass == 0 ? Boss.GiantSweepDegPerSec : Boss.GiantSweepBackDegPerSec, 20f, 200f));
    private const float SweepRamp = 0.15f;                                                 // seconds up to speed, and down from it
    private float SweepSeconds => Mathf.Abs(_sweepTo - _sweepFrom) / SweepRate + SweepRamp;
    /// <summary>How far through the sweep's turn he is, 0..1, at a second of it: up to speed over the ramp, flat out, down again.</summary>
    private float SweepAt(float t)
    {
        float total = SweepSeconds, cruise = Mathf.Max(0.01f, total - SweepRamp);
        if (t <= 0f) return 0f; if (t >= total) return 1f;
        float d;
        if (t < SweepRamp) d = 0.5f * t * t / SweepRamp;
        else if (t <= total - SweepRamp) d = 0.5f * SweepRamp + (t - SweepRamp);
        else { float r = total - t; d = cruise - 0.5f * r * r / SweepRamp; }
        return Mathf.Clamp(d / cruise, 0f, 1f);
    }
    private void SweepTick(float dt)
    {
        _partT += dt;
        switch (_part)
        {
            case 0:
            {
                // the tell: he turns to the edge he will start from; a band of light makes the sweep once, at the sweep's own speed, ending as the tell does
                float tell = Mathf.Max(Boss.GiantSweepTell, SweepSeconds + 0.2f), p0 = tell - SweepSeconds - 0.05f;
                _yawOff = Mathf.Lerp(_yawFrom, _sweepFrom, Ease(_partT, 0f, tell * 0.7f)); Put();
                if (_partT >= p0)
                {
                    float at = Mathf.Lerp(_sweepFrom, _sweepTo, SweepAt(_partT - p0));
                    if (!_previewOn) { _previewOn = true; MakePreview(at); }
                    PlacePreview(at);
                    float u = (_partT - p0) / SweepSeconds;
                    _preview?.Alpha(Mathf.Min(Ease(u, 0f, 0.12f), 1f - Ease(u, 0.9f, 1f)));
                }
                if (!_wound && _partT >= tell - Wind(tell)) BeginWind(Wind(tell));                    // (329: wound up for the last of the tell, as before a slam)
                if (_wound) WindTick(_partT - (tell - Wind(tell)), Wind(tell));
                if (_partT < tell) break;
                if (_preview != null && IsInstanceValid(_preview)) { _preview.FadeOut(0.15f); _preview = null; }
                _part = 1; _partT = 0f; _yawOff = _sweepFrom; Put();
                Boss.UltStretch(Boss.GiantOwnClip, "rear", "down", Mathf.Max(0.08f, Boss.GiantSlamSeconds));
                Snd(Boss.LickSe, 2f, 0.6f);
                break;
            }
            case 1:
                if (!ThrowTick()) break;
                _part = 2; _partT = 0f; _sweepT = 0f; _dustT = 0f;
                break;
            case 2:
            {
                _sweepT += dt;
                float before = _yawOff;
                _yawOff = Mathf.Lerp(PassFrom, PassTo, SweepAt(_sweepT)); Put();
                SweepSpeedNow = dt > 1e-5f ? Mathf.RadToDeg(_yawOff - before) / dt : 0f;
                _dustT -= dt; if (_dustT <= 0f) { _dustT = 0.1f; Dust(5, PassTo > PassFrom ? -1 : 1); }   // (off the edge it trails)
                if (_sweepT < SweepSeconds) break;
                SweepSpeedNow = 0f; SweepPasses++;
                if (_pass == 0 && Boss.GiantSweepBack)
                {
                    // 335: over -- at the far edge it lies off the stone, and it will come BACK
                    _pass = 1; _part = 4; _partT = 0f; _resting = true; _yawOff = _sweepTo; Put();
                    Snd(Boss.GiantWindSe, Boss.GiantWindDb, 0.6f);
                    if (Debug) GD.Print($"[SMS ultimate] {Name}: the sweep is OVER the floor at {Time:F2} s -- it lies off the stone at {Mathf.RadToDeg(_sweepTo):F0} degrees and comes BACK at {Boss.GiantSweepBackDegPerSec:F0} a second ({SweepSeconds:F2} s), after its tell");
                    break;
                }
                SweepDone = true;
                BeginLift(); _part = 3;
                break;
            }
            case 3:
                if (LiftTick()) NextStage(3);
                break;
            case 4:
            {
                // 335: the tell of its coming back -- it lies where the sweep left it while a band of light wipes back the way it will come, at
                // the speed it will come, ending as the tell does
                float tell = Mathf.Max(Boss.GiantSweepBackTell, SweepSeconds + 0.1f), p0 = tell - SweepSeconds - 0.05f;
                Put();
                if (_partT >= p0)
                {
                    float at = Mathf.Lerp(PassFrom, PassTo, SweepAt(_partT - p0));
                    if (_preview == null || !IsInstanceValid(_preview)) MakePreview(at);
                    PlacePreview(at);
                    float u = (_partT - p0) / SweepSeconds;
                    _preview?.Alpha(Mathf.Min(Ease(u, 0f, 0.12f), 1f - Ease(u, 0.9f, 1f)));
                }
                if (_partT < tell) break;
                if (_preview != null && IsInstanceValid(_preview)) { _preview.FadeOut(0.15f); _preview = null; }
                _part = 2; _partT = 0f; _sweepT = 0f; _dustT = 0f; _resting = false;
                Snd(Boss.LickSe, 2f, 0.7f);
                SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.35f);
                if (Debug) GD.Print($"[SMS ultimate] {Name}: the tongue comes BACK at {Time:F2} s");
                break;
            }
        }
    }
    private void MakePreview(float yawOff)
    {
        float full = Full;
        _preview = SmsFloorMark.Strip(FxParent, Vector3.Zero, Vector3.Forward * (LenAt(full, OuterAt(full)) + 1f), 2f * (FlatHalfWide * full + 0.6f), Boss.GiantStripColor, "GiantPreview");
        _preview.Param("fill", 0.3f); _preview.Param("edge", 1.0f); _preview.Param("edge_m", 0.5f);
        PlacePreview(yawOff);
    }
    private void PlacePreview(float yawOff)
    {
        if (_preview == null || !IsInstanceValid(_preview)) return;
        float yaw = _yawIn + yawOff, full = Full; Vector3 n = NodeAt(full);
        Vector3 f = new Vector3(MathF.Sin(yaw), 0f, MathF.Cos(yaw));
        float a = FlatAhead * full - 0.5f, b = FlatAhead * full + LenAt(full, OuterAt(full)) + 0.5f;
        _preview.Place(new Vector3(n.X + f.X * a, _floorY, n.Z + f.Z * a), new Vector3(n.X + f.X * b, _floorY, n.Z + f.Z * b));
    }

    // ---- 3: the burst: back to his own size, the fakes out of him, all three back over the arena ----
    private void BurstTick(float dt)
    {
        float t = StageTime, burst = Mathf.Max(0.8f, Boss.GiantBurstSeconds * Pace);
        if (!_burstSet)
        {
            _burstSet = true; _lies = false;
            _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.GiantReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
            _sizeFrom = _size; _yawFrom = _yawOff;
            Boss.UltFlash(0.25f); Snd(Boss.VanishSe, 2f, 0.8f);
            SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.5f);
            // (his tongue has burst what Bomb Boos were out: the supply is asked for the next one soon. 328: with the supply held through a special
            // -- HoldInSpecials, on -- it does not answer, and the next Boo comes AfterSpecialDelay after the giant is over; this asks only with the hold off)
            foreach (Node node in FxParent.FindChildren("*", "", true, false)) if (node is SmsBombBooSpawner s) { s.SpawnSoon(0.5f); break; }
        }
        // he shrinks where he hangs (the tongue its own length again), then glides back in over the arena
        float tShrunk = 0.4f * burst;
        if (t <= tShrunk || _bossBurstFrom == Vector3.Zero)
        {
            _size = Mathf.Lerp(_sizeFrom, 1f, Ease(t, 0f, tShrunk)); Boss.UltSize(_size);
            _outer = Mathf.Lerp(_outer, 1f, Mathf.Clamp(dt * 12f, 0f, 1f)); Boss.UltTongue(BaseStretch, _outer);
            _yawOff = Mathf.Lerp(_yawFrom, 0f, Ease(t, 0f, tShrunk)); Put();
            if (t < tShrunk) return;
            _size = 1f; Boss.UltSize(1f); _outer = 1f; Boss.UltTongue(Boss.TongueStretch, 1f);
            // (329: his tongue hangs through all of it now: the clip's "again" is its hang, and this carries him on into his wait)
            Boss.UltStretch(Boss.GiantOwnClip, "again", "", 0.6f);
            _bossBurstFrom = Boss.GlobalPosition;
            // the fakes come out of him
            _burstFrom.Clear();
            foreach (var f in _fakes) { _burstFrom.Add(Boss.BodyPoint); if (InIt(f)) { f.UltPlace(Boss.BodyPoint, _yawIn); f.UltSize(0.45f); f.UltFade(0f); } }
            Boss.UltPoofIn();
        }
        // (he hung low beside the rock: everyone comes UP before he comes IN over the stone -- a tongue hangs 7 m under its owner. He rises to his
        // hover in the first half of his glide, as his tongue comes down out of the rear; the fakes are thrown out of him in an arc)
        float k = Ease(t, tShrunk, burst), ko = 1f - (1f - k) * (1f - k), glide = burst - tShrunk;
        Vector3 bossAt = _bossBurstFrom.Lerp(_back[0], Ease(t, tShrunk + 0.15f * glide, burst));      // (329: he sets off in a beat later and rises sooner -- his tongue hangs now, and low over the rim it would be in it)
        bossAt.Y = Mathf.Lerp(_bossBurstFrom.Y, _back[0].Y, Ease(t, tShrunk, tShrunk + 0.4f * glide));
        Boss.UltPlace(bossAt, Mathf.LerpAngle(_yawIn, YawToMario(_back[0]), k));
        for (int i = 0; i < _fakes.Count; i++)
        {
            var f = _fakes[i]; if (!InIt(f)) continue;
            Vector3 to = _back[(i + 1) % _back.Count], at = _burstFrom[i].Lerp(to, ko);
            at.Y += 7f * MathF.Sin(MathF.PI * ko);
            f.UltPlace(at, Mathf.LerpAngle(_yawIn, YawToMario(to), ko));
            f.UltSize(Mathf.Lerp(0.45f, 1f, Ease(t, tShrunk, tShrunk + 0.6f * glide))); f.UltFade(Ease(t, tShrunk, tShrunk + 0.25f * glide));
        }
        if (!_chorused && t >= tShrunk + 0.3f * (burst - tShrunk)) { _chorused = true; Chorus(); }
        if (t >= burst) BurstDone = true;
        if (t >= burst + Mathf.Max(0f, Boss.GiantAfterSeconds * Pace)) Finish();
    }
    private float YawToMario(Vector3 from) { Vector3 d = _mario.GlobalPosition - from; return MathF.Atan2(d.X, d.Z); }

    protected override void OnOver(bool aborted)
    {
        _lies = false;
        if (_mark != null && IsInstanceValid(_mark)) { _mark.FadeOut(0.25f); _mark = null; }
        if (_preview != null && IsInstanceValid(_preview)) { _preview.FadeOut(0.25f); _preview = null; }
        if (!aborted) return;
        // called off (someone is gone): everyone still in it back over the arena at his own size, shown
        if (_back.Count == 0) _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.GiantReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i]; if (!InIt(b)) continue;
            b.UltSize(1f); b.UltTongue(Boss.TongueStretch, 1f);
            b.UltPlace(_back[i % _back.Count], YawToMario(_back[i % _back.Count]));
            b.UltFade(1f); b.UltGlow(Boss.UltimateCrownColor, 0f); b.UltClip("btelesa_wait");
        }
    }
}
