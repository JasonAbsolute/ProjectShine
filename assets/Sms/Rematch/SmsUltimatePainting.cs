using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 322: THE PAINTING TRAP -- the final phase's ultimate in the place of the dash (run by <see cref="SmsUltimate"/> as the others are;
/// phase 2's duo never does it). Jaysonn: "i feel the dash attack is not vey good do we have any other ideas?"; of the ideas put to him, "lets
/// do painting trap for the 3rd phase". Luigi's Mansion's portraits: each King Boo has a huge GOLD PICTURE FRAME and slams it down flat on
/// the floor where Mario is, one after another in a quick chain. Mario inside the frame as it lands is caught and hurt; he dodges by running
/// out of the gold rectangle that lights on the floor the moment the frame is cast.
/// The beats (King Boo's knobs, "The ULTIMATE (322): the PAINTING TRAP"):
///   0  the GATHER (PaintingGatherSeconds): they laugh together, their crowns flaring gold, and vanish -- and come back in a ROW BEYOND THE
///      ARENA'S FAR EDGE as the game's camera sees it (PaintingSpread apart; PaintingBeyondEdge out from the edge, where no frame can come
///      down on them; PaintingHangHeight over the floor's level -- low, or the camera, which looks down on the arena, cuts them off), each
///      rearing up (PaintingOwnClip: the Sleepy Boo smash's call) as a frame pops out BESIDE him, standing on end like a portrait
///      (PaintingHeldSize of its full size: it grows as it flies).
///   1  the ROUNDS (PaintingRounds). In a round each of them in turn CASTS his frame, PaintingChainGap apart: a rectangle lights on the floor
///      -- on Mario's spot, led by how he is running (PaintingLead), its long side the way he runs -- and the frame flies from beside him to
///      over it, turning flat, hangs a breath and DROPS; it lands PaintingFallSeconds after the rectangle lit. Mario inside the rectangle
///      then (its edge less PaintingGrace) is caught: hurt, the picture flashing. One catch a round: a Mario it has caught is left be till
///      the next round. The frame lies where it landed (PaintingStaySeconds) and is gone; each of them brings out a new one for the next round.
///   2  AFTER (PaintingAfterSeconds): they vanish from beyond the edge and come back in over the arena (PaintingReturnRadius), laughing; then
///      everyone is back in his wait, where he hangs.
/// None of them can be hit through it.
/// </summary>
public partial class SmsUltimatePainting : SmsUltimate
{
    public override string KindName => "Painting";
    private const string WaitClip = "btelesa_wait", CanvasShaderPath = "res://assets/Sms/Rematch/PaintingCanvas.gdshader";
    private const float Bar = SmsPaintingFrame.Bar, Deep = SmsPaintingFrame.Deep;   // (the frame's make: how wide its bars are and how deep it is, metres)
    private const float Release = 0.16f;                                 // (a cast: this long after the rectangle lights the frame leaves his side -- his chop is at its lowest 0.22 s in)
    private const float FirstCast = 0.25f, CastSeconds = 0.5f, LastCastSeconds = 1f;
    // (a frame held: its near edge this far to his side -- clear of his body and his arms thrown out; this far forward of him; this much over
    // where he hangs; and turned this much of the way to the line he looks along, a tangent)
    private const float HoldClear = 5.2f, HoldAhead = 3f, HoldLift = 0.3f, HoldToe = 0.25f;
    private const float Burst = 2.2f;                                    // (a landing: its rectangle's light bursts this far out from under the frame, metres)

    /// <summary>One frame, from his side to the floor.</summary>
    private sealed class Throw
    {
        public int Id, Slot, Layer; public SmsKingBooRematch Who;
        public Node3D Frame; public ShaderMaterial Canvas; public SmsFloorMark Mark;
        public int State;                                                // 0 = held beside him, 1 = cast (at his side still, flying, hanging, dropping), 2 = landed, 3 = gone
        public float T, Fall, Size, Flash;                               // seconds since it was cast (2: since it landed); cast to landing; how far it has popped out, 0..1; the picture's flash
        public Vector3 Centre, Along, From; public Quaternion FromQ, ToQ;
        public bool Released, Caught, Renewed, GoneSaid;
    }
    private readonly List<Throw> _frames = new();
    private readonly List<Vector3> _spots = new(), _back = new(); private readonly List<int> _order = new();
    private Throw[] _held = Array.Empty<Throw>(); private float[] _yaw = Array.Empty<float>(), _toWait = Array.Empty<float>(); private int[] _side = Array.Empty<int>();
    private ArrayMesh _mesh; private Material _goldMat, _glowMat;
    private int _round = -1, _cast, _ids; private float _roundT, _restT, _fxT, _hs = 0.7f; private bool _poofedOut, _reared, _roundCaught, _out;

    /// <summary>For the drives: how many rounds there are to be and the one under way (-1 none); how many frames have landed and how many of
    /// them caught Mario; the frame's size and the half of it a Mario's middle is caught in (long, short); how many frames are held, in the
    /// air (cast and not yet landed) and lying; each one in the air -- its number, the middle and the long side's way of the rectangle it
    /// will land on, how long till it lands, how high it is; the last landing -- which frame, whether it caught him, and how far from its
    /// middle Mario was along its long side and across it; whether they are through and back over the arena (the after). How far beyond the
    /// stone's edge and how high over its floor they hang through it, and how big a held frame is drawn (of its full size). Every frame
    /// there is, by its place in the list: its node, its state (0 held, 1 cast, 2 lying), its number and whose it is (his place among them).</summary>
    public int Rounds => Mathf.Clamp(Boss.PaintingRounds, 1, 4);
    public int RoundNow => _round;
    public int Slams { get; private set; }
    public int Caught { get; private set; }
    public float Long => Mathf.Clamp(Boss.PaintingLong, 4f, 16f);
    public float Short => Mathf.Clamp(Boss.PaintingShort, 3f, Long);
    public Vector2 HitHalf => new(Mathf.Max(0.5f, Long * 0.5f - Mathf.Max(0f, Boss.PaintingGrace)), Mathf.Max(0.5f, Short * 0.5f - Mathf.Max(0f, Boss.PaintingGrace)));
    public int FramesHeld => Count(0);
    public int PendingCount => Count(1);
    public int FramesLying => Count(2);
    public int PendingId(int i) => Pending(i)?.Id ?? -1;
    public Vector3 PendingCentre(int i) => Pending(i)?.Centre ?? Vector3.Zero;
    public Vector3 PendingAlong(int i) => Pending(i)?.Along ?? Vector3.Forward;
    public float PendingLandsIn(int i) { var f = Pending(i); return f == null ? -1f : Mathf.Max(0f, f.Fall - f.T); }
    public float PendingHeight(int i) { var f = Pending(i); return f?.Frame != null && IsInstanceValid(f.Frame) ? f.Frame.GlobalPosition.Y - _floorY : -1f; }
    public int LastLandId { get; private set; } = -1;
    public bool LastLandCaught { get; private set; }
    public Vector2 LastLandMario { get; private set; }
    public bool CameBack { get; private set; }
    public float BeyondEdge => Mathf.Clamp(Boss.PaintingBeyondEdge, 11.5f, 18f);
    public float HangHeight => Mathf.Clamp(Boss.PaintingHangHeight, 0f, 12f);
    public float HeldScale => _hs;
    public int FrameCount => _frames.Count;
    public Node3D FrameNode(int i) => i >= 0 && i < _frames.Count && _frames[i].Frame != null && IsInstanceValid(_frames[i].Frame) ? _frames[i].Frame : null;
    public int FrameState(int i) => i >= 0 && i < _frames.Count ? _frames[i].State : -1;
    public int FrameNumber(int i) => i >= 0 && i < _frames.Count ? _frames[i].Id : -1;
    public int FrameSlot(int i) => i >= 0 && i < _frames.Count ? _frames[i].Slot : -1;

    private int Count(int state) { int n = 0; foreach (var f in _frames) if (f.State == state) n++; return n; }
    private Throw Pending(int i) { foreach (var f in _frames) if (f.State == 1 && i-- == 0) return f; return null; }
    private static float Pick(float[] list, int i, float otherwise) => list == null || list.Length == 0 ? otherwise : list[Mathf.Min(i, list.Length - 1)];
    private string Clip => Boss.PaintingOwnClip;
    private float YawTo(Vector3 from, Vector3 to) => MathF.Atan2(to.X - from.X, to.Z - from.Z);
    /// <summary>The frame's turn in the world: standing on end like a portrait, its face the way `facing` looks (its long side up); lying
    /// flat, its long side along `along`, its face up.</summary>
    private static Basis Portrait(Vector3 facing) => new(Vector3.Up, facing, Vector3.Up.Cross(facing).Normalized());
    private static Basis Lying(Vector3 along) => new(along, Vector3.Up, along.Cross(Vector3.Up));
    /// <summary>How high its middle rests, lying on the floor (one lying over another rests on it).</summary>
    private float RestY(Throw f) => _floorY + Deep * 0.5f + 0.03f + f.Layer * (Deep + 0.18f);
    /// <summary>How big a frame is drawn as it pops out (0..1 of the way out: a little over, and back).</summary>
    private static float Pop(float size) => size < 1f ? size * (1f + 0.3f * MathF.Sin(size * MathF.PI)) : 1f;

    protected override void OnBegin()
    {
        int n = _all.Count;
        _held = new Throw[n]; _yaw = new float[n]; _toWait = new float[n]; _side = new int[n];
        _hs = Mathf.Clamp(Boss.PaintingHeldSize, 0.3f, 1f);
        if (!ResourceLoader.Exists(CanvasShaderPath)) GD.PushWarning($"[SMS ultimate] {Name}: no {CanvasShaderPath} -- the frames have a plain purple picture");
        BuildMesh();
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) { b.UltGlow(Boss.PaintingGold, 1.6f); b.UltHittable(false); }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the PAINTING TRAP -- {n} of him; {Rounds} round(s) of {n} frame(s), each {Long:F1} x {Short:F1} m (a Mario within {HitHalf.X:F1} x {HitHalf.Y:F1} m of its middle is caught), {Boss.PaintingChainGap:F2} s apart, aimed {Boss.PaintingLead:F2} of the way to where he is running; held at {_hs:F2} of its size");
    }

    protected override void Tick(float dt)
    {
        float t = StageTime; _fxT += dt;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: RoundTick(dt); break;
            case 2: AfterTick(t); break;
        }
        FaceTick(dt);
        for (int i = _frames.Count - 1; i >= 0; i--)
        {
            FrameTick(_frames[i], dt);
            if (_frames[i].State == 3) _frames.RemoveAt(i);
        }
        ShardsTick(dt);
    }

    // ---- the frame itself (326: SmsPaintingFrame makes it -- a gilded moulding, carved, a rosette at each corner, a glow round it) ----
    /// <summary>What every frame shares, made once: the gold's mesh and its material, and the glow's.</summary>
    private void BuildMesh()
    {
        _mesh = SmsPaintingFrame.BuildGold(Long, Short);
        _goldMat = SmsPaintingFrame.MakeGold(Long, Short, Boss.PaintingGold, Boss.PaintingTrim, Boss.PaintingCanvasColor, Boss.PaintingCarving, Boss.PaintingSheen);
        _glowMat = Boss.PaintingFrameGlow > 0.01f ? SmsPaintingFrame.MakeGlow(Long, Short, GlowReach, Boss.PaintingTrim, Boss.PaintingCanvasColor, Boss.PaintingFrameGlow) : null;
    }
    private float GlowReach => Mathf.Clamp(Boss.PaintingGlowReach, 0.3f, 4f);
    /// <summary>A frame made: the gold, the picture lying at its back (seen from both sides) and the glow round it. It throws no shadow: the
    /// light is low, and its shadow lay well to one side of where it was going to land -- the rectangle lit on the floor is the one thing
    /// that says where.</summary>
    private Node3D MakeFrame(out ShaderMaterial canvas)
    {
        var root = new SmsPaintingFrame
        {
            TopLevel = true, Visible = false, Long = Long, Short = Short, Gold = Boss.PaintingGold, Trim = Boss.PaintingTrim, CanvasTint = Boss.PaintingCanvasColor,
            CanvasGlow = Boss.PaintingCanvasGlow, Glow = _glowMat != null ? Boss.PaintingFrameGlow : 0f, GlowReach = GlowReach, GoldMesh = _mesh, GoldMaterial = _goldMat, GlowMaterial = _glowMat,
        };
        FxParent.AddChild(root);
        root.Build();
        canvas = root.Canvas;
        return root;
    }
    /// <summary>One of them brings a frame out: it pops in beside him, standing on end, its face the way he looks.</summary>
    private void BringOut(int i)
    {
        var b = _all[i]; if (!InIt(b) || _held[i] != null || _mesh == null) return;
        var f = new Throw { Id = ++_ids, Slot = i, Who = b };
        f.Frame = MakeFrame(out f.Canvas); f.Frame.Name = $"PaintingFrame{f.Id}";
        _held[i] = f; _frames.Add(f);
        Hold(f, 0f);
        Snd(b, Boss.PaintingAppearSe, Boss.PaintingDb, 0.9f + 0.08f * i);
    }
    /// <summary>A frame he holds: BESIDE him (the side he was given as he came in), a little forward, standing on end like a portrait and
    /// turned a little to the line he looks along, bobbing; `lean` (radians): tipped forward and lifted, as he chops it away.</summary>
    private void Hold(Throw f, float lean)
    {
        var b = f.Who; if (!Live(b) || f.Frame == null || !IsInstanceValid(f.Frame)) return;
        float yaw = b.UltYaw; int s = _side[f.Slot] >= 0 ? 1 : -1;
        Vector3 facing = new(MathF.Sin(yaw), 0f, MathF.Cos(yaw)), left = Vector3.Up.Cross(facing).Normalized();
        Vector3 face = (facing - left * (s * HoldToe)).Normalized(), across = Vector3.Up.Cross(face).Normalized();
        var basis = Portrait(face);
        if (lean > 0.001f) basis = new Basis(across, lean) * basis;                               // (its top toward where it is going)
        float size = _hs * Pop(f.Size);
        Vector3 at = b.GlobalPosition + left * (s * (HoldClear + Short * 0.5f * _hs)) + facing * HoldAhead + face * (lean * 2.5f)
            + Vector3.Up * (HoldLift + 0.14f * MathF.Sin(_fxT * 2.3f + f.Slot * 2.1f) + lean * 2.4f);
        bool shown = size > 0.01f && b.OpacityShown > 0.05f;
        if (f.Frame.Visible != shown) f.Frame.Visible = shown;
        f.Frame.GlobalTransform = new Transform3D(basis.Scaled(Vector3.One * Mathf.Max(0.01f, size)), at);
    }

    // ---- 0: the gather: the chorus, the crowns gold, gone -- and in beyond the far edge in a row, rearing up, a frame out beside each ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(1f, Boss.PaintingGatherSeconds * Pace);
        float tOut = 0.14f * g, tGone = 0.3f * g, tIn = 0.48f * g, tUp = 0.4f * g;
        Color gold = Boss.PaintingGold;
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone), flare = 1.6f * (1f - Ease(t, 0f, tGone));
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(gold, flare); }
        }
        else
        {
            if (!_poofedOut)
            {
                _poofedOut = true;
                RowSpots();
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    b.UltPoofOut();
                    b.UltPlace(_spots[i], _yaw[i]); b.UltFade(0f); b.UltGlow(gold, 0f); b.UltHittable(false);
                    b.UltClip(WaitClip);
                    b.UltPoofIn();
                }
            }
            float k = Ease(t, tGone, tIn);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(k); b.UltGlow(gold, 0.8f * k); }
            if (!_reared && t >= tUp)
            {
                _reared = true;
                foreach (var b in _all) if (InIt(b) && !b.UltStretch(Clip, "", "up", Mathf.Max(0.3f, g - tUp - 0.1f))) b.UltClip(WaitClip);
            }
            // the frames come out, one after another
            for (int i = 0; i < _all.Count; i++) if (_held[i] == null && t >= tIn + i * 0.1f * g) BringOut(i);
        }
        if (t >= g) { NextStage(1); BeginRound(0); }
    }
    /// <summary>Where they hang through it: in a row along the arena's FAR edge as the game's camera sees it now -- its middle where the
    /// camera's own line of sight crosses that ring, the others PaintingSpread of the arena's round to either side -- beyond the stone's
    /// edge and low. Out there no frame can come down on any of them (a frame lands on the stone; his tongue, which his chop throws ten
    /// metres toward Mario, stops short of its edge), none of them stands between the camera and Mario, and each is in the picture with his frame. Who has
    /// which spot is drawn afresh; each one's frame is on his side toward the row's middle (the middle one's: either).</summary>
    private void RowSpots()
    {
        int n = _all.Count;
        float ring = _stoneR + BeyondEdge, y = _floorY + HangHeight;
        Vector3 look = CameraForwardFlat();
        var cam = GetViewport()?.GetCamera3D();
        Vector3 oc = (cam != null ? cam.GlobalPosition : _centre - look * 30f) - _centre; oc.Y = 0f;
        float bq = oc.Dot(look), disc = bq * bq - oc.LengthSquared() + ring * ring;
        Vector3 mid = disc > 0f ? oc + look * (-bq + MathF.Sqrt(disc)) : look * ring;
        float a0 = MathF.Atan2(mid.X, mid.Z), step = Mathf.DegToRad(Mathf.Clamp(Boss.PaintingSpread, 40f, 70f));
        Vector3 middle = _centre + new Vector3(MathF.Sin(a0), 0f, MathF.Cos(a0)) * ring;
        var who = new List<int>();
        for (int i = 0; i < n; i++) who.Add(i);
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (who[i], who[j]) = (who[j], who[i]); }
        _spots.Clear();
        for (int i = 0; i < n; i++) _spots.Add(Vector3.Zero);
        for (int k = 0; k < n; k++)
        {
            int i = who[k]; float off = k - (n - 1) * 0.5f, a = a0 + off * step;
            Vector3 p = new(_centre.X + MathF.Sin(a) * ring, y, _centre.Z + MathF.Cos(a) * ring);
            _spots[i] = p; _yaw[i] = YawTo(p, _mario.GlobalPosition);
            Vector3 facing = new(MathF.Sin(_yaw[i]), 0f, MathF.Cos(_yaw[i])), left = Vector3.Up.Cross(facing), want = middle - p; want.Y = 0f;
            _side[i] = MathF.Abs(off) < 0.25f ? (_rng.Next(2) == 0 ? 1 : -1) : (left.Dot(want) >= 0f ? 1 : -1);
        }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: in a row beyond the far edge -- {ring:F1} m from the middle ({BeyondEdge:F1} m beyond the stone's edge), {HangHeight:F1} m over the floor's level, {Mathf.RadToDeg(step):F0} degrees apart about {Mathf.RadToDeg(a0):F0}");
    }
    /// <summary>Each of them in it turns to face Mario -- or, as he casts, the spot his frame is going down on -- no faster than a turn in a
    /// second and a quarter.</summary>
    private void FaceTick(float dt)
    {
        if (!_poofedOut) return;
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i]; if (!InIt(b)) continue;
            Vector3 at = _mario.GlobalPosition;
            foreach (var f in _frames) if (f.Slot == i && f.State == 1 && f.T < CastSeconds) at = f.Centre;
            Vector3 d = at - b.GlobalPosition; d.Y = 0f;
            if (d.LengthSquared() > 1f)
            {
                float turn = Mathf.Wrap(MathF.Atan2(d.X, d.Z) - _yaw[i], -MathF.PI, MathF.PI), most = dt * 5f;
                _yaw[i] += Mathf.Clamp(turn, -most, most);
            }
            b.UltFace(b.GlobalPosition + new Vector3(MathF.Sin(_yaw[i]), 0f, MathF.Cos(_yaw[i])) * 10f);
            // (the last round's cast runs down into his wait's pose: his wait, once it has)
            if (_toWait[i] > 0f && Time >= _toWait[i]) { _toWait[i] = 0f; b.UltClip(WaitClip); }
        }
    }

    // ---- 1: the rounds ----
    private void BeginRound(int round)
    {
        _round = round; _roundT = 0f; _cast = 0; _restT = 0f; _roundCaught = false;
        _order.Clear();
        for (int i = 0; i < _all.Count; i++) if (InIt(_all[i]) && _held[i] != null) _order.Add(i);
        for (int i = _order.Count - 1; i > 0; i--) { int j = _rng.Next(i + 1); (_order[i], _order[j]) = (_order[j], _order[i]); }   // (whose turn is when is drawn afresh)
        if (Debug) GD.Print($"[SMS ultimate] {Name}: round {round + 1} of {Rounds}: {_order.Count} frame(s), {Pick(Boss.PaintingFallSeconds, round, 1f):F2} s from the rectangle to the landing");
    }
    private void RoundTick(float dt)
    {
        _roundT += dt;
        float gap = Mathf.Max(0.2f, Boss.PaintingChainGap);
        while (_cast < _order.Count && _roundT >= FirstCast + _cast * gap) { Cast(_order[_cast]); _cast++; }
        if (_cast < _order.Count || PendingCount > 0 || _trap != null) { _restT = 0f; return; }   // (330: and a trap plays out before the next round)
        // every frame of the round is down: the next round after the pause (they have new frames out by then) -- or, after the last, once
        // the last frame is gone
        _restT += dt;
        if (_round + 1 < Rounds) { if (_restT >= Mathf.Max(0.4f, Boss.PaintingRoundGap)) BeginRound(_round + 1); }
        else if (FramesLying == 0) NextStage(2);
    }
    /// <summary>One of them casts his frame: the rectangle lights where it will land -- Mario's spot, led by how he is running, its long side
    /// the way he runs (standing: across the camera's view), kept on the stone and clear of the camera -- and he chops it away.</summary>
    private void Cast(int i)
    {
        var b = _all[i]; var f = _held[i];
        if (f == null || !InIt(b)) return;
        _held[i] = null;
        bool last = _round + 1 >= Rounds;
        float fall = Mathf.Max(0.5f, Pick(Boss.PaintingFallSeconds, _round, 1f));
        Vector3 mp = _mario.GlobalPosition, v = _mario.Velocity; v.Y = 0f;
        float speed = v.Length();
        Vector3 aim = mp + v * (Mathf.Clamp(Boss.PaintingLead, 0f, 1f) * fall), along = speed > 3f ? v / speed : CameraForwardFlat().Cross(Vector3.Up).Normalized();
        // on the stone: its middle no nearer the edge than half its width
        Vector3 off = aim - _centre; off.Y = 0f; float most = Mathf.Max(2f, _stoneR - Short * 0.5f);
        if (off.Length() > most) aim = _centre + off.Normalized() * most;
        // clear of the camera: its middle no nearer it than its own half length and six metres more
        var cam = GetViewport()?.GetCamera3D();
        if (cam != null)
        {
            Vector3 c = aim - cam.GlobalPosition; c.Y = 0f; float least = Long * 0.5f + 6f;
            if (c.Length() < least) { Vector3 away = c.LengthSquared() > 0.01f ? c.Normalized() : CameraForwardFlat(); aim = new Vector3(cam.GlobalPosition.X, 0f, cam.GlobalPosition.Z) + away * least; }
        }
        aim.Y = _floorY;
        // (one that will lie over another -- still in the air or lying -- rests on it)
        int layer = 0;
        foreach (var o in _frames) if (o != f && (o.State == 1 || o.State == 2) && Flat(o.Centre, aim) < Long) layer = Math.Max(layer, o.Layer + 1);
        f.State = 1; f.T = 0f; f.Fall = fall; f.Centre = aim; f.Along = along; f.Layer = layer; f.Released = false;
        f.Mark = SmsFloorMark.Rect(FxParent, aim, Short, Long, MathF.Atan2(along.X, along.Z), Boss.PaintingMarkColor, "PaintingMark");
        f.Mark.Param("fill", 0.1f); f.Mark.Param("edge", 1f); f.Mark.Param("edge_m", 0.45f);
        f.Mark.Param("frame_m", Bar);                                    // (326: the rectangle is drawn as the frame's own outline -- its bars, its corner blocks)
        if (!b.UltStretch(Clip, last ? "last" : "up", last ? "" : "back", last ? LastCastSeconds : CastSeconds)) b.UltClip(WaitClip);
        if (last) _toWait[i] = Time + LastCastSeconds;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {b.Name} CASTS frame {f.Id} at {Time:F2} s -- its rectangle {Flat(aim, mp):F1} m from Mario (he runs {speed:F1} m/s), lands in {fall:F2} s{(layer > 0 ? $", over {layer} other(s)" : "")}; it has {Flat(aim, b.GlobalPosition):F0} m to fly");
    }
    private void FrameTick(Throw f, float dt)
    {
        if (f.Frame == null || !IsInstanceValid(f.Frame)) { f.State = 3; return; }
        switch (f.State)
        {
            case 0: f.Size = Mathf.MoveToward(f.Size, 1f, dt / 0.3f); Hold(f, 0f); break;
            case 1: f.T += dt; f.Size = Mathf.MoveToward(f.Size, 1f, dt / 0.3f); CastTick(f); break;
            case 2: f.T += dt; LyingTick(f, dt); break;
            case 4: f.T += dt; TrapTick(f, dt); break;
        }
    }
    /// <summary>A frame cast: at his side a moment yet, tipping forward and lifting with his chop; then through the air to over its
    /// rectangle -- up and out first, clear of his own face and tongue -- turning flat and growing to its full size as it goes; a breath's
    /// hang there, lifting; and the drop.</summary>
    private void CastTick(Throw f)
    {
        float fall = f.Fall, slam = Mathf.Clamp(Boss.PaintingSlamSeconds, 0.08f, fall * 0.4f), hang = Mathf.Min(0.14f, fall * 0.15f), tOver = fall - slam - hang;
        Vector3 over = new(f.Centre.X, _floorY + Mathf.Max(4f, Boss.PaintingDropHeight), f.Centre.Z);
        // the rectangle: up at once, brighter and its beat quicker as the frame comes
        if (f.Mark != null && IsInstanceValid(f.Mark) && !f.Mark.Fading)
        {
            float k = Mathf.Clamp(f.T / fall, 0f, 1f);
            f.Mark.Alpha(Ease(f.T, 0f, 0.1f) * Mathf.Lerp(0.75f, 1f, k)); f.Mark.Param("fill", Mathf.Lerp(0.1f, 0.26f, k * k));
            f.Mark.Pulse(0.3f * (0.5f + 0.5f * MathF.Sin(f.T * Mathf.Lerp(10f, 32f, k))));
        }
        if (f.T < Release) { Hold(f, 0.5f * Ease(f.T, 0f, Release)); return; }
        if (!f.Released)
        {
            f.Released = true; f.From = f.Frame.GlobalPosition; f.FromQ = f.Frame.GlobalTransform.Basis.Orthonormalized().GetRotationQuaternion();
            // (it lies the same either way round: the way round that is the lesser turn from how he held it)
            Quaternion a = Lying(f.Along).GetRotationQuaternion(), b = Lying(-f.Along).GetRotationQuaternion();
            if (MathF.Abs(f.FromQ.Dot(b)) > MathF.Abs(f.FromQ.Dot(a))) { f.Along = -f.Along; a = b; }
            f.ToQ = a;
            Snd(f.Who, Boss.PaintingThrowSe, Boss.PaintingDb, 1f + 0.05f * _round);
        }
        Vector3 at; Quaternion q = f.ToQ; float size = 1f;
        if (f.T < tOver)
        {
            float u = Ease(f.T, Release, tOver);
            Vector3 way = over - f.From, lift = f.From + way * 0.35f + Vector3.Up * 8f, p0 = f.From.Lerp(lift, u), p1 = lift.Lerp(over, u);
            at = p0.Lerp(p1, u);
            q = f.FromQ.Slerp(f.ToQ, Mathf.Clamp(u * 1.15f, 0f, 1f));
            size = Mathf.Lerp(_hs, 1f, u);
        }
        else if (f.T < fall - slam) at = over + Vector3.Up * (0.6f * MathF.Sin(Mathf.Clamp((f.T - tOver) / Mathf.Max(0.01f, hang), 0f, 1f) * MathF.PI * 0.5f));
        else if (f.T < fall) { at = over; at.Y = Mathf.Lerp(over.Y + 0.6f, RestY(f), MathF.Pow((f.T - (fall - slam)) / slam, 2.4f)); }
        else { Land(f); return; }
        size *= Pop(f.Size);
        if (!f.Frame.Visible) f.Frame.Visible = true;
        f.Frame.GlobalTransform = new Transform3D(new Basis(q).Scaled(Vector3.One * Mathf.Max(0.01f, size)), at);
    }
    /// <summary>It lands: flat on its rectangle. Mario inside it (its edge less the grace) and not well over it is CAUGHT -- hurt, the picture
    /// flashing; one catch a round. The thud, the shake; the rectangle's light bursts out from under it and dust is thrown out along its
    /// four sides.</summary>
    private void Land(Throw f)
    {
        f.State = 2; f.T = 0f; f.Size = 1f; Slams++;
        f.Frame.Visible = true;
        f.Frame.GlobalTransform = new Transform3D(Lying(f.Along), new Vector3(f.Centre.X, RestY(f), f.Centre.Z));
        Vector3 m = _mario.GlobalPosition - f.Centre; float my = _mario.GlobalPosition.Y - _floorY; m.Y = 0f;
        float along = m.Dot(f.Along), across = m.Dot(f.Along.Cross(Vector3.Up));
        Vector2 half = HitHalf;
        bool inside = MathF.Abs(along) <= half.X && MathF.Abs(across) <= half.Y && my < 6f;
        if (inside && !_roundCaught && Boss.PaintingTrap && _trap == null && BeginTrap(f))
        {
            f.Caught = true; _roundCaught = true; Caught++; f.Flash = 1f;
            if (!string.IsNullOrEmpty(Boss.PaintingCaughtSe)) SmsActorSound.Attach(_mario)?.Play(Boss.PaintingCaughtSe);
        }
        else if (inside && !_roundCaught && !Boss.PaintingTrap)
        {
            Vector3 from = m.LengthSquared() > 0.36f ? f.Centre : f.Centre - f.Along;
            if (HurtMario(new Vector3(from.X, _mario.GlobalPosition.Y, from.Z)))
            {
                f.Caught = true; _roundCaught = true; Caught++; f.Flash = 1f;
                if (!string.IsNullOrEmpty(Boss.PaintingCaughtSe)) SmsActorSound.Attach(_mario)?.Play(Boss.PaintingCaughtSe);
            }
        }
        LastLandId = f.Id; LastLandCaught = f.Caught; LastLandMario = new Vector2(MathF.Abs(along), MathF.Abs(across));
        Snd(f.Who, Boss.PaintingSlamSe, Boss.PaintingDb, 0.95f + 0.06f * (Slams % 3));
        float shake = Mathf.Clamp(Boss.PaintingShake, 0f, 1f) * (f.Caught ? 1.5f : 1f);
        if (shake > 0.01f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, shake);
        // the rectangle's light bursts out from under the frame, the same all round, and is gone
        if (f.Mark != null && IsInstanceValid(f.Mark) && !f.Mark.Fading)
        {
            var mark = f.Mark; const float seconds = 0.36f;
            mark.Param("fill", 0.34f); mark.Param("edge_m", 0.7f); mark.Alpha(1.25f); mark.Pulse(0f); mark.FadeOut(seconds);
            var to = new Vector3((Short + 2f * Burst) / Short, 1f, (Long + 2f * Burst) / Long);
            mark.CreateTween().TweenProperty(mark, "scale", to, seconds).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        }
        f.Mark = null;
        DustFx(f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: frame {f.Id} LANDS at {Time:F2} s -- Mario {MathF.Abs(along):F1} m along it and {MathF.Abs(across):F1} m across from its middle (caught within {half.X:F1} x {half.Y:F1}): {(f.Caught ? "CAUGHT" : inside ? "inside, but he is hurt already or was caught this round" : "clear")}");
    }
    /// <summary>The dust a landing throws out from under the frame: puffs along the floor from each of its four sides, outward (two spots on
    /// each long side, one on each short; PaintingDustPuffs to a spot, 0 = none). Nothing beyond the stone's edge.</summary>
    private void DustFx(Throw f)
    {
        int puffs = Mathf.Clamp(Boss.PaintingDustPuffs, 0, 12); var parent = FxParent;
        if (puffs <= 0 || parent == null) return;
        Vector3 along = f.Along, across = f.Along.Cross(Vector3.Up), c = new(f.Centre.X, _floorY, f.Centre.Z);
        var dust = new Color(0.8f, 0.74f, 0.68f, 0.55f);
        void Spot(Vector3 at, Vector3 outward)
        {
            if (Flat(at, _centre) > _stoneR - 0.6f) return;
            var fx = SmsSmashFx.Smoke(parent, at, 1.8f, puffs, dust);
            if (fx.ProcessMaterial is ParticleProcessMaterial pm) { pm.Direction = outward; pm.Spread = 62f; }   // (thrown OUT from under it, not back in under it)
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Spot(c + across * (s * (Short * 0.5f + 0.5f)) + along * (Long * 0.26f), across * s);
            Spot(c + across * (s * (Short * 0.5f + 0.5f)) - along * (Long * 0.26f), across * s);
            Spot(c + along * (s * (Long * 0.5f + 0.5f)), along * s);
        }
    }
    /// <summary>A frame lying where it landed: one small bounce as it settles, the picture's flash dying away; then it shrinks away and is
    /// gone. Its King Boo brings out a new one for the next round a quarter of a second after it lands.</summary>
    private void LyingTick(Throw f, float dt)
    {
        float stay = Mathf.Max(0.2f, Boss.PaintingStaySeconds) + (f.Caught ? 0.25f : 0f);
        const float gone = 0.22f;
        if (!f.Renewed && f.T >= 0.25f && _trap == null) { f.Renewed = true; if (_round + 1 < Rounds && Stage == 1) BringOut(f.Slot); }   // (330: none while a trap plays: see EndTrap)
        if (f.Flash > 0f) { f.Flash = Mathf.MoveToward(f.Flash, 0f, dt / 0.5f); f.Canvas?.SetShaderParameter("flash", f.Flash); }
        float bounce = f.T < 0.35f ? 0.2f * MathF.Exp(-f.T * 10f) * MathF.Abs(MathF.Sin(f.T * 20f)) : 0f;
        float k = f.T <= stay ? 1f : 1f - Ease(f.T, stay, stay + gone);
        if (f.T > stay && !f.GoneSaid) { f.GoneSaid = true; Snd(f.Who, Boss.PaintingGoneSe, Boss.PaintingDb - 3f, 1.1f); }
        if (f.T >= stay + gone) { f.Frame.QueueFree(); f.Frame = null; f.State = 3; return; }
        f.Frame.GlobalTransform = new Transform3D(Lying(f.Along).Scaled(Vector3.One * Mathf.Max(0.01f, k)), new Vector3(f.Centre.X, RestY(f) + bounce + (1f - k) * 0.8f, f.Centre.Z));
    }

    // ---- 330: THE TRAP -- Mario stuck in the picture, the laugh, the throw, the shatter, and then the hurt ----
    private Throw _trap; private int _trapPart; private Vector3 _trapFace, _trapMarioFrom; private Quaternion _trapFromQ; private float _trapFromY, _trapCamUp;
    private readonly List<Shard> _shards = new();
    private sealed class Shard { public MeshInstance3D Node; public Vector3 Vel, Axis; public float Spin, Life, Half, Shrink; public bool Bounced; }
    /// <summary>For the drives: traps begun and ended in a shatter; the part of the one under way (0 none, 1 rising, 2 hung while they laugh,
    /// 3 thrown down); the shards made and still out.</summary>
    public int Traps { get; private set; }
    public int Shatters { get; private set; }
    public int TrapPart => _trap != null ? _trapPart : 0;
    public int ShardsMade { get; private set; }
    public int ShardsOut => _shards.Count;
    private float TrapSize => Mathf.Clamp(Boss.PaintingTrapSize, 0.3f, 0.7f);
    private float RiseS => Mathf.Clamp(Boss.PaintingTrapRiseSeconds, 0.3f, 1.5f);
    private float HoldS => Mathf.Clamp(Boss.PaintingTrapHoldSeconds, 0.4f, 2.5f);
    private float ThrowS => Mathf.Clamp(Boss.PaintingTrapThrowSeconds, 0.2f, 1f);
    /// <summary>A sound of the painting: heard all over the arena (PaintingSoundWide) or from the King Boo, as before.</summary>
    private void Snd(SmsKingBooRematch who, string se, float db, float pitch) { if (Boss.PaintingSoundWide) SoundWide(se, db, pitch); else if (Live(who)) who.UltSound(se, db, pitch); }
    /// <summary>Where a frame stands while it holds him: over where it landed, on end, its face to the camera, its bottom edge this high up.</summary>
    private Vector3 TrapAt(Throw f, float up) => new(f.Centre.X, _floorY + Long * TrapSize * 0.5f + up, f.Centre.Z);
    /// <summary>The frame has landed on Mario: he is held still in it (refused -- false -- if he cannot be: hurt, invincible, down).</summary>
    private bool BeginTrap(Throw f)
    {
        var m = _mario; if (m == null || !IsInstanceValid(m)) return false;
        float total = RiseS + HoldS + ThrowS + 0.5f;                                              // (the shatter lets him go before this runs out)
        if (!m.SmsFreezeFor(total)) return false;
        var tint = Boss.PaintingCanvasColor.Lightened(0.35f); m.SmsFrostFogTint = tint;
        _trap = f; _trapPart = 1; f.State = 4; f.T = 0f; Traps++;
        var cam = GetViewport()?.GetCamera3D();
        Vector3 face = cam != null ? cam.GlobalPosition - f.Centre : -CameraForwardFlat(); _trapCamUp = face.Y; face.Y = 0f;
        _trapFace = face.LengthSquared() > 0.01f ? face.Normalized() : Vector3.Back;
        _trapCamUp = face.LengthSquared() > 0.01f ? Mathf.Clamp(MathF.Atan2(_trapCamUp, face.Length()), 0f, 1.0f) : 0f;   // (how steeply the camera looks down on it: it leans back that much, its face to the lens)
        _trapFromQ = Lying(f.Along).GetRotationQuaternion(); _trapFromY = RestY(f); _trapMarioFrom = m.GlobalPosition;
        m.SmsDemoFace(_trapFace);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: frame {f.Id} TRAPS Mario at {Time:F2} s -- he is held in the picture {total:F2} s at the most");
        return true;
    }
    private void TrapTick(Throw f, float dt)
    {
        if (f.Frame == null || !IsInstanceValid(f.Frame)) { EndTrap(f, false); return; }
        float rise = RiseS, hold = HoldS, thr = ThrowS, size = TrapSize;
        var toQ = new Quaternion(Vector3.Up.Cross(_trapFace).Normalized(), -0.8f * _trapCamUp) * Portrait(_trapFace).GetRotationQuaternion();
        Vector3 at; Quaternion q = toQ; float s = size, tremble = 0f;
        if (f.T < rise)
        {
            float u = Ease(f.T, 0f, rise);
            Vector3 hi = TrapAt(f, 2f); at = new Vector3(hi.X, Mathf.Lerp(_trapFromY, hi.Y, u) + 1.2f * MathF.Sin(u * MathF.PI), hi.Z);
            q = _trapFromQ.Slerp(toQ, u); s = Mathf.Lerp(1f, size, u);
        }
        else if (f.T < rise + hold)
        {
            if (_trapPart < 2)
            {
                _trapPart = 2;
                // they LAUGH: each of them his laugh's clip, and the chorus heard over the arena
                // (his laugh's clip for one with no frame beside him -- the trap's own King Boo; one holding a frame laughs as he holds it:
                // the laugh's clip throws his tongue about, through the frame at his side)
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    float pitch = b == Boss ? 1f : 1f + ((i % 2 == 0) ? 1f : -1f) * Boss.SplitLaughSpread;
                    if (_held[i] == null) b.UltLaugh(pitch);
                    else if (!Boss.PaintingSoundWide) b.UltSound(Boss.LaughSe, Boss.LaughDb, pitch);
                }
                if (Boss.PaintingSoundWide) { SoundWide(Boss.LaughSe, Boss.LaughDb, 1f); SoundWide(Boss.LaughSe, Boss.LaughDb - 3f, 1.15f); }
                if (Debug) GD.Print($"[SMS ultimate] {Name}: frame {f.Id} holds Mario up at {Time:F2} s -- they laugh");
            }
            float k = (f.T - rise) / hold;
            at = TrapAt(f, 2f + 0.18f * MathF.Sin((f.T - rise) * 5f)); tremble = 0.06f * MathF.Sin((f.T - rise) * 31f) * (0.4f + 0.6f * k);
        }
        else if (f.T < rise + hold + thr)
        {
            if (_trapPart < 3)
            {
                _trapPart = 3;
                // its King Boo throws it down: his chop, and the frame goes up a little and then down hard onto its edge
                if (Live(f.Who) && InIt(f.Who)) { if (!f.Who.UltStretch(Clip, "up", "back", thr + 0.15f)) f.Who.UltClip(WaitClip); _toWait[f.Slot] = 0f; }
                Snd(f.Who, Boss.PaintingThrowSe, Boss.PaintingDb, 1.1f);
            }
            float u = (f.T - rise - hold) / thr, up;
            if (u < 0.35f) up = 2f + 1.4f * Ease(u, 0f, 0.35f);
            else { float d = (u - 0.35f) / 0.65f; up = Mathf.Lerp(3.4f, 0f, d * d); }
            at = TrapAt(f, up);
            float tip = u < 0.35f ? -0.12f * Ease(u, 0f, 0.35f) : Mathf.Lerp(-0.12f, 0.3f, (u - 0.35f) / 0.65f);   // (back as it goes up, forward as it comes down)
            q = new Quaternion(Vector3.Up.Cross(_trapFace).Normalized(), tip) * toQ;
        }
        else { Shatter(f); return; }
        if (tremble != 0f) q = new Quaternion(_trapFace, tremble) * q;
        f.Frame.GlobalTransform = new Transform3D(new Basis(q).Scaled(Vector3.One * Mathf.Max(0.01f, s)), at);
        if (f.Flash > 0f) { f.Flash = Mathf.MoveToward(f.Flash, 0.35f, dt / 0.6f); f.Canvas?.SetShaderParameter("flash", f.Flash); }
        // Mario in the picture: in front of its canvas, about its middle, his face to the camera
        var m = _mario;
        if (m != null && IsInstanceValid(m) && m.SmsFrosted)
        {
            var basis = new Basis(q);
            Vector3 normal = basis.Y.Normalized(), upAxis = basis.X.Normalized();
            Vector3 spot = at + normal * (Deep * s * 0.5f + 0.1f) - upAxis * 0.85f;
            float w = f.T < rise ? Ease(f.T, 0f, rise * 0.8f) : 1f;
            m.GlobalPosition = _trapMarioFrom.Lerp(spot, w);
            m.Velocity = Vector3.Zero;
        }
    }
    /// <summary>It hits the floor and SHATTERS: the frame gone, its pieces flung out; Mario let go and hurt, once.</summary>
    private void Shatter(Throw f)
    {
        Vector3 c = TrapAt(f, 0f), low = new(c.X, _floorY + 0.3f, c.Z);
        Shatters++;
        Snd(f.Who, Boss.PaintingShatterSe, Boss.PaintingShatterDb, 1f);
        Snd(f.Who, Boss.PaintingSlamSe, Boss.PaintingDb, 0.85f);
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, Mathf.Clamp(Boss.PaintingShake, 0f, 1f) * 1.8f);
        MakeShards(f, c);
        var parent = FxParent;
        if (parent != null && Boss.PaintingDustPuffs > 0) SmsSmashFx.Smoke(parent, low, 2.4f, Mathf.Clamp(Boss.PaintingDustPuffs, 0, 12) * 3, new Color(0.8f, 0.74f, 0.68f, 0.55f));
        if (parent != null) SmsSmashFx.Smoke(parent, c, 2.0f, 14, new Color(Boss.PaintingCanvasColor.R, Boss.PaintingCanvasColor.G, Boss.PaintingCanvasColor.B, 0.6f));
        if (Debug) GD.Print($"[SMS ultimate] {Name}: frame {f.Id} SHATTERS at {Time:F2} s -- {ShardsMade} shard(s) out");
        EndTrap(f, true);
    }
    /// <summary>The trap is over: the frame freed; Mario let go -- and, if it shattered, hurt (from behind the picture: thrown out toward the camera).</summary>
    private void EndTrap(Throw f, bool hurt)
    {
        if (f.Frame != null && IsInstanceValid(f.Frame)) f.Frame.QueueFree();
        f.Frame = null; f.State = 3;
        // (they bring out their next frames only now: through the trap their hands are free -- they laugh with their whole bodies, and his
        // laugh's clip throws his tongue about, through a frame held at his side; and the one who throws it has nothing in the way)
        f.Renewed = true;
        if (hurt && _round + 1 < Rounds && Stage == 1) { for (int i = 0; i < _all.Count; i++) if (_held[i] == null && InIt(_all[i]) && !Casting(i)) BringOut(i); }
        var m = _mario;
        if (m != null && IsInstanceValid(m))
        {
            bool held = m.SmsFrosted;
            if (held) m.SmsThawNow("the painting trap");
            m.SmsFrostFogTint = null;
            if (hurt && held)
            {
                Vector3 from = m.GlobalPosition - _trapFace * 1.5f;
                bool hit = HurtMario(from);
                if (Debug) GD.Print($"[SMS ultimate] {Name}: Mario let go at {Time:F2} s -- {(hit ? "HURT" : "not hurt (he could not be)")}");
            }
        }
        _trap = null; _trapPart = 0;
    }
    /// <summary>The shards: pieces of the gilt moulding (boxes in its gold), of the picture (thin purple panes, glowing) and glass glints, flung
    /// out of the frame's face and up, tumbling, bouncing once, lying a moment, then shrinking away.</summary>
    private void MakeShards(Throw f, Vector3 c)
    {
        var parent = FxParent; int n = Mathf.Clamp(Boss.PaintingShards, 0, 80);
        if (parent == null || n == 0) return;
        float s = TrapSize, tall = Long * s, wide = Short * s;
        var gold = new StandardMaterial3D { AlbedoColor = Boss.PaintingGold, Metallic = 0.7f, Roughness = 0.35f };
        var trim = new StandardMaterial3D { AlbedoColor = Boss.PaintingTrim, Metallic = 0.6f, Roughness = 0.3f };
        var canvas = new StandardMaterial3D { AlbedoColor = Boss.PaintingCanvasColor, EmissionEnabled = true, Emission = Boss.PaintingCanvasColor, EmissionEnergyMultiplier = 0.6f, Roughness = 0.6f };
        var glass = new StandardMaterial3D { AlbedoColor = new Color(0.9f, 0.95f, 1f, 0.55f), Transparency = BaseMaterial3D.TransparencyEnum.Alpha, EmissionEnabled = true, Emission = new Color(0.85f, 0.9f, 1f), EmissionEnergyMultiplier = 0.8f, Roughness = 0.05f };
        Vector3 across = Vector3.Up.Cross(_trapFace).Normalized();
        for (int i = 0; i < n; i++)
        {
            float u = (float)_rng.NextDouble();
            Material mat; Vector3 size; Vector3 local;
            if (u < 0.45f)
            {
                // a length of the moulding, from one of its four bars
                mat = u < 0.32f ? gold : trim;
                bool side = _rng.Next(2) == 0; float len = Rnd(0.5f, 1.3f) * s * 2f;
                size = new Vector3(len, Bar * s * Rnd(0.5f, 0.9f), Deep * s * Rnd(0.6f, 1f));
                local = side ? new Vector3((_rng.Next(2) == 0 ? -1 : 1) * (wide * 0.5f - Bar * s * 0.5f), Rnd(-tall * 0.45f, tall * 0.45f), 0f)
                             : new Vector3(Rnd(-wide * 0.45f, wide * 0.45f), (_rng.Next(2) == 0 ? -1 : 1) * (tall * 0.5f - Bar * s * 0.5f), 0f);
            }
            else if (u < 0.8f) { mat = canvas; size = new Vector3(Rnd(0.35f, 0.9f), Rnd(0.35f, 0.9f), 0.04f); local = new Vector3(Rnd(-wide * 0.4f, wide * 0.4f), Rnd(-tall * 0.4f, tall * 0.4f), 0f); }
            else { mat = glass; size = new Vector3(Rnd(0.12f, 0.32f), Rnd(0.12f, 0.32f), 0.03f); local = new Vector3(Rnd(-wide * 0.4f, wide * 0.4f), Rnd(-tall * 0.4f, tall * 0.4f), 0.05f); }
            var mi = new MeshInstance3D { Name = $"PaintingShard{i}", Mesh = new BoxMesh { Size = size, Material = mat }, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            parent.AddChild(mi);
            Vector3 p = c + across * local.X + Vector3.Up * local.Y + _trapFace * local.Z;
            Vector3 outward = across * local.X + Vector3.Up * (local.Y * 0.3f); outward = outward.LengthSquared() > 1e-3f ? outward.Normalized() : across;
            Vector3 vel = outward * Rnd(3f, 8f) + _trapFace * Rnd(1f, 5f) + Vector3.Up * Rnd(4f, 9f);
            mi.GlobalTransform = new Transform3D(new Basis(new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Rnd(0f, MathF.Tau)), p);
            _shards.Add(new Shard { Node = mi, Vel = vel, Axis = new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Spin = Rnd(3f, 10f), Life = Rnd(0.8f, 1.2f), Half = Mathf.Min(size.X, Mathf.Min(size.Y, size.Z)) * 0.5f });
            ShardsMade++;
        }
    }
    private float Rnd(float a, float b) => a + (float)_rng.NextDouble() * (b - a);
    /// <summary>His frame of this round is still to be cast (held: no new one for him) -- or is in the air.</summary>
    private bool Casting(int i) { foreach (var f in _frames) if (f.Slot == i && f.State == 1) return true; return false; }
    private void ShardsTick(float dt)
    {
        for (int i = _shards.Count - 1; i >= 0; i--)
        {
            var s = _shards[i];
            if (s.Node == null || !IsInstanceValid(s.Node)) { _shards.RemoveAt(i); continue; }
            s.Life -= dt;
            if (s.Life <= 0f)
            {
                s.Shrink += dt;
                float k = 1f - Mathf.Clamp(s.Shrink / 0.25f, 0f, 1f);
                if (k <= 0.01f) { s.Node.QueueFree(); _shards.RemoveAt(i); continue; }
                s.Node.Scale = Vector3.One * k;
                continue;
            }
            s.Vel.Y -= 22f * dt;
            Vector3 p = s.Node.GlobalPosition + s.Vel * dt;
            if (p.Y - s.Half < _floorY && s.Vel.Y < 0f && Flat(p, _centre) < _stoneR)
            {
                p.Y = _floorY + s.Half;
                if (!s.Bounced) { s.Vel.Y = -s.Vel.Y * 0.3f; s.Vel.X *= 0.55f; s.Vel.Z *= 0.55f; s.Spin *= 0.5f; s.Bounced = true; }
                else { s.Vel.Y = 0f; s.Vel.X *= MathF.Exp(-6f * dt); s.Vel.Z *= MathF.Exp(-6f * dt); s.Spin *= MathF.Exp(-8f * dt); }
            }
            var b = s.Node.GlobalTransform.Basis.Orthonormalized();
            if (s.Spin > 0.01f) b = new Basis(s.Axis, s.Spin * dt) * b;
            s.Node.GlobalTransform = new Transform3D(b, p);
        }
    }

    // ---- 2: after: gone from beyond the edge and in over the arena, laughing, their crowns going dark; and back to their waits ----
    /// <summary>The spots they come back in at, over the arena at their hover (as the other ultimates').</summary>
    private void BackSpots() { if (_back.Count == 0) _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.PaintingReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f)))); }
    private void AfterTick(float t)
    {
        float a = Mathf.Max(0.4f, Boss.PaintingAfterSeconds * Pace);
        if (!_out)
        {
            _out = true; CameBack = true;
            BackSpots();
            for (int i = 0; i < _all.Count; i++)
            {
                var b = _all[i]; if (!InIt(b)) continue;
                _toWait[i] = 0f;
                b.UltPoofOut();
                Vector3 spot = _back[i % _back.Count];
                _yaw[i] = YawTo(spot, _mario.GlobalPosition);
                b.UltPlace(spot, _yaw[i]); b.UltHittable(false); b.UltFade(0f); b.UltClip(WaitClip);
                b.UltPoofIn();
            }
            Chorus(bossClip: false, fakeClips: false);
        }
        foreach (var b in _all) if (InIt(b)) { b.UltFade(Ease(t, 0f, 0.3f)); b.UltGlow(Boss.PaintingGold, 0.8f * (1f - Ease(t, 0f, a * 0.7f))); }
        if (t >= a) Finish();
    }

    /// <summary>A fake hit in it has laughed the hit off: back to its spot; with no frame of its own in the air or at its side and a round
    /// still to come, it brings one out.</summary>
    public override void Rejoin(SmsKingBooRematch fake)
    {
        int i = _all.IndexOf(fake); if (i < 0 || !Running || !_poofedOut) return;
        Vector3 spot = CameBack && _back.Count > 0 ? _back[i % _back.Count] : _spots[i];
        _yaw[i] = YawTo(spot, _mario.GlobalPosition);
        fake.UltPlace(spot, _yaw[i]); fake.UltHittable(false);
        bool more = Stage == 0 || (Stage == 1 && _round + 1 < Rounds);
        if (more) { if (!fake.UltStretch(Clip, "", "up", 0.4f)) fake.UltClip(WaitClip); if (_held[i] == null) BringOut(i); }
        else fake.UltClip(WaitClip);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage})");
    }

    protected override void OnOver(bool aborted)
    {
        if (_trap != null) EndTrap(_trap, false);                                               // (330: called off with Mario in a picture: he is let go, not hurt)
        foreach (var s in _shards) if (s.Node != null && IsInstanceValid(s.Node)) s.Node.QueueFree();
        _shards.Clear();
        foreach (var f in _frames)
        {
            if (f.Mark != null && IsInstanceValid(f.Mark) && !f.Mark.Fading) f.Mark.FadeOut(0.2f);
            if (f.Frame != null && IsInstanceValid(f.Frame)) f.Frame.QueueFree();
        }
        _frames.Clear();
        foreach (var b in _all) if (Live(b)) b.UltGlow(Boss.PaintingGold, 0f);
        if (!aborted) return;
        // called off (someone is gone): whoever is still in it is shown where he hangs -- over the arena: none is left out beyond its edge
        if (_poofedOut && !CameBack && _mario != null && IsInstanceValid(_mario))
        {
            BackSpots();
            for (int i = 0; i < _all.Count; i++) if (InIt(_all[i])) _all[i].UltPlace(_back[i % _back.Count], YawTo(_back[i % _back.Count], _mario.GlobalPosition));
        }
        foreach (var b in _all) if (InIt(b)) b.UltFade(1f);
    }
}
