using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 292 (Jaysonn: "we need something for mario missing fludd in the rematch fight" -- the pick: "the Boos snatch it on the landing"): KING BOO'S BOOS
/// TAKE THE FLUDD. Mario falls into the arena WEARING the pack (the intro shows the scene's hidden Fludd as a PROP, Mario.SmsFluddProp -- he never HAS it: no
/// gauge, no pump; the Level's HasFludd stays off, as the design doc has it). SnatchDelay after he lands (SmsRematchIntro), his controls held and a camera of
/// this node's own at his side -- his profile and the pack on his back both in frame -- BooCount hotel Boos (models/Eniemes/Telesa/telesa.glb on their own
/// TelesaToon materials, as the Boo circle's) fade in high BEHIND him in the dark and swoop down onto the pack (ApproachSeconds), cluster on it and TUG
/// (GrabSeconds): the pack leaves his back (a copy of the scene's Fludd under the swarm, the seat hidden), Mario lurches and plays TakenClip (the custom
/// ma_fludd_taken, assets/Mario/Anims: the jolt, the look back over his right shoulder as they rise, two pats on his bare back), and the swarm streams up and
/// away behind him with it (FlyOffSeconds; King Boo's short laugh from nowhere over it), fading out high in the sky. Then Finished: the intro's long laugh and
/// the look-about follow as before, the music's cue untouched. After a miss the intro skips all of it (he never had the pack in that life).
/// THE RETURN: on King Boo's WinSceneOver (the Shine out, the camera the player's again) ReturnBoos Boos come down out of the sky in front of Mario carrying
/// the game's watergun item (ReturnItemScene: FluddItem.tscn, the FLUDD lying in a stage that took it, Pianta 3) and let it go ReturnDropHeight over the
/// floor; it falls on the item physics, bounces once and sits; touching it gives him the pack back (getNozzle) for the way out. Returned(item) then.
/// Readouts for the drives: State, Boos, Carry, PackProp, Item, SeatHiddenAt, TakenClipUsed, LaughPlayed. Tags [SMS snatch].
/// </summary>
public partial class SmsFluddSnatch : Node3D
{
    public enum Phase { Idle, Approach, Grab, FlyOff, Done, ReturnCarry, ReturnScatter, ReturnDone }

    [ExportGroup("Who and where")]
    [Export] public NodePath MarioPath = "../Mario";
    [Export] public NodePath BooPath = "../KingBoo";
    [Export] public NodePath FloorPath = "../Arena";
    [ExportGroup("The swarm")]
    /// <summary>How many Boos take the pack; the hotel Boo's glb scale (game units: 0.013434 = the Boolossus's wave Boos, 1.5 m) x BooScale (0.55: lesser Boos, three
    /// quarters of a metre -- the fight's full-size Boos hid Mario and the pack); their opacity; their wait clip; how far off the pack they hang (metres: a fan
    /// BEHIND and about it in the camera's view, never through Mario; the pack hangs PackHang under the swarm's middle); their fade in and out.</summary>
    [Export(PropertyHint.Range, "2,12,1")] public int BooCount = 5;
    [Export] public float ModelScale = 0.013434f;
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float BooScale = 0.55f;
    [Export(PropertyHint.Range, "0.1,1,0.01")] public float BooOpacity = 1f;
    [Export] public string BooClip = "telesa_wait";
    [Export] public float RingRadius = 0.8f, PackHang = 0.5f, FadeSeconds = 0.5f;
    /// <summary>Where they come from: this far BEHIND Mario (the way he landed facing), this high (4.5: in the side camera's frame nearly the whole way -- from
    /// 7 m up they dropped into the frame only at the end), spread this much either way; the swoop in takes ApproachSeconds and arcs ApproachArc m up on the way.</summary>
    [Export] public float FromDistance = 8f, FromHeight = 4.5f, FromSpread = 3f, ApproachSeconds = 1.3f, ApproachArc = 1.5f;
    /// <summary>The tug on his back before the pack comes away (TakenClip's own tug beat is 0.45 s: it starts with the tug and jolts at its end).</summary>
    [Export] public float GrabSeconds = 0.45f;
    /// <summary>The flight off with it: to this far behind him and this high (where they fade; 15: up to 20 they climbed out of even the widened frame before the
    /// fade), over this long; the swarm circles the pack once every OrbitRevSeconds as it flies, bobbing BobHeight at BobHz; the pack tumbles PackTumbleDegPerSec.</summary>
    [Export] public float FlyOffSeconds = 2.4f, AwayDistance = 8f, AwayHeight = 15f, OrbitRevSeconds = 1.6f, BobHeight = 0.15f, BobHz = 1.5f, PackTumbleDegPerSec = 70f;
    [ExportGroup("Mario")]
    /// <summary>The clip he plays from the tug (his own AnimationPlayer's; the custom ma_fludd_taken -- edit it in the Animation panel, or re-bake it from
    /// assets/Mario/Anims/ma_fludd_taken.pose.json, which tools/anim/fluddtaken_curves.py generates): the jolt forward as it is torn off, the look back over his right
    /// shoulder and up after them, two pats on the bare back, and back to his idle for the look-about. "" or a missing clip = he just stands.</summary>
    [Export] public string TakenClip = "ma_fludd_taken";
    /// <summary>The clip he stands in while the swarm comes (the game's idle; under the lock his landing crouch would freeze otherwise).</summary>
    [Export] public string IdleClip = "ma_wait";
    [ExportGroup("The camera")]
    /// <summary>The side shot: this far off his RIGHT side, this far behind him, this high, looking this high up his body and CamLookBack behind him (the sky they come
    /// from and go to is on that side of the frame); its field of view; it drifts a little. As the swarm flies off: the aim follows it CamFollow of the way (0 = stays
    /// on Mario, 1 = on the swarm), the camera cranes out CamFlyOut m further off his side and CamFlyUp m up over the flight, and the view WIDENS as far as
    /// CamFovMax so that he (feet to head) and the swarm both stay in frame -- past that the swarm goes up out of the top; it is fading by then.</summary>
    [Export] public float CamSide = 7f, CamBack = 1f, CamHeight = 2.6f, CamLookUp = 1.4f, CamLookBack = 1f, CamFov = 55f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float CamFollow = 0.45f;
    [Export] public float CamFlyOut = 4f, CamFlyUp = 1.2f;
    [Export(PropertyHint.Range, "40,100,1")] public float CamFovMax = 75f;
    [ExportGroup("The sounds")]
    /// <summary>The Boos' arrival and their vanishing (the game's hotel Boo), King Boo's SHORT laugh from nowhere as they fly off with it (his LAUGH2, the mocking
    /// one; his LaughDb) -- his long laugh comes with the look-about after.</summary>
    [Export] public string AppearSe = "MSD_SE_EN_TELESA_APPEAR", GoneSe = "MSD_SE_EN_TELESA_DISAPPEAR", LaughSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    [Export] public bool LaughOn = true;
    [ExportGroup("The return")]
    /// <summary>The pack comes back when the fight is won (King Boo's WinSceneOver) if Mario is without it: ReturnBoos Boos carry the item down from ReturnFromHeight
    /// (12: under the fight's zoomed-out camera, 23 m up -- from 20 they faded in over the top of its frame and were seen only half-way down), to ReturnAhead m in
    /// front of Mario (on the floor there; beside him when that is off the edge), over ReturnSeconds, and let it go ReturnDropHeight up; the item scene (empty =
    /// res://assets/Sms/FluddItem.tscn, the game's watergun item); the Boos scatter and fade over ScatterSeconds.</summary>
    [Export] public bool ReturnEnabled = true;
    [Export(PropertyHint.Range, "1,8,1")] public int ReturnBoos = 3;
    [Export] public float ReturnFromHeight = 12f, ReturnAhead = 3.5f, ReturnSeconds = 2.4f, ReturnDropHeight = 2.4f, ScatterSeconds = 1.0f;
    [Export] public PackedScene ReturnItemScene;
    [ExportGroup("")]
    [Export] public bool DebugPrint;

    [Signal] public delegate void FinishedEventHandler();
    [Signal] public delegate void ReturnedEventHandler(Node3D item);

    public Phase State { get; private set; } = Phase.Idle;
    public IReadOnlyList<SmsSnatchBoo> Boos => _boos;
    /// <summary>For the drives (GDScript cannot read the list): how many Boos are out, where the i-th is.</summary>
    public int BoosOut { get { int n = 0; foreach (var b in _boos) if (b != null && IsInstanceValid(b)) n++; return n; } }
    public Vector3 BooAt(int i) => i >= 0 && i < _boos.Count && _boos[i] != null && IsInstanceValid(_boos[i]) ? _boos[i].GlobalPosition : Vector3.Zero;
    public Node3D Carry => _carry != null && IsInstanceValid(_carry) ? _carry : null;
    public Node3D PackProp => _pack != null && IsInstanceValid(_pack) ? _pack : null;
    public SmsNozzleItem Item => _item != null && IsInstanceValid(_item) ? _item : null;
    /// <summary>For the drives: the snatch's clock when the seat was hidden (the pack came away; -1 = not yet), the clip played, the laugh sounded; the pack's
    /// place when it came away and the camera while the shot runs; the swarm's middle now.</summary>
    public float SeatHiddenAt { get; private set; } = -1f;
    public bool TakenClipUsed { get; private set; }
    public bool LaughPlayed { get; private set; }
    public bool Ran { get; private set; }
    public bool ReturnRan { get; private set; }
    public Vector3 PackTakenAt { get; private set; }
    public Camera3D SnatchCamera => _cam;
    public float CamFovNow => _cam != null && IsInstanceValid(_cam) ? _cam.Fov : 0f;
    public Vector3 CarryPosition => Carry != null ? _carry.GlobalPosition : Vector3.Zero;
    public float Clock => _t;

    private Mario _mario; private SmsKingBooRematch _boo; private SmsArenaFloor _floor; private SmsActorSound _sound;
    private Node3D _seat, _carry, _pack; private SmsNozzleItem _item;
    private Camera3D _cam, _gameCam; private Vector3 _camFrom, _camTo, _camAt; private float _camFov;
    private readonly List<SmsSnatchBoo> _boos = new();
    private readonly List<Vector3> _starts = new(), _slots = new(), _prev = new();
    private Vector3 _face = Vector3.Forward, _side = Vector3.Right, _marioAt, _flyFrom, _flyTo, _carryFrom, _dropAt;
    private float _t, _phaseLen; private bool _goneSounded;
    private PackedScene _booScene;
    private readonly Random _rng = new(292);

    public override void _Ready()
    {
        _mario = GetNodeOrNull<Mario>(MarioPath); _boo = GetNodeOrNull<SmsKingBooRematch>(BooPath); _floor = GetNodeOrNull<SmsArenaFloor>(FloorPath);
        if (Engine.IsEditorHint()) return;
        if (_boo != null) _boo.WinSceneOver += OnWinSceneOver;
    }

    private static Vector3 Flat(Vector3 v) { v.Y = 0f; return v.LengthSquared() > 1e-6f ? v.Normalized() : Vector3.Forward; }
    private float Rand(float lo, float hi) => lo + (float)_rng.NextDouble() * (hi - lo);
    private PackedScene BooScene => _booScene ??= ResourceLoader.Exists("res://models/Eniemes/Telesa/telesa.glb") ? GD.Load<PackedScene>("res://models/Eniemes/Telesa/telesa.glb") : null;
    /// <summary>Where the pack sits on his back now (the seat is the chest bone; the pack hangs a little behind it).</summary>
    private Vector3 PackCentre()
    {
        if (_seat == null || !IsInstanceValid(_seat)) return _marioAt + Vector3.Up * 1.05f - _face * 0.25f;
        var fludd = _seat.GetNodeOrNull<Node3D>("Fludd");
        Vector3 at = fludd != null ? fludd.GlobalPosition : _seat.GlobalPosition;
        return at - _face * 0.2f;
    }
    private static Vector3 Bezier(Vector3 a, Vector3 c, Vector3 b, float k) { float u = 1f - k; return u * u * a + 2f * u * k * c + k * k * b; }
    private Vector3 Slot(int i, int n, float k)
    {
        // a FAN behind the pack in the camera's view plane (his facing and up): from below-behind over behind to above-behind -- never through Mario, and none of
        // them between the camera and the pack -- turned k of a revolution once the swarm is clear of him (the flight: they circle the pack); alternate ones a
        // little toward and away from the camera so they do not stack
        float phi = Mathf.DegToRad(-70f) + Mathf.DegToRad(140f) * (n > 1 ? i / (float)(n - 1) : 0.5f) + k * MathF.Tau;
        return -_face * (MathF.Cos(phi) * RingRadius) + Vector3.Up * (MathF.Sin(phi) * RingRadius) + _side * (0.25f * (i % 2 == 0 ? 1f : -1f));
    }
    /// <summary>The camera's aim this frame: his upper body and the dark behind him; once the swarm flies it follows CamFollow of the way to the swarm.</summary>
    private Vector3 Aim()
    {
        Vector3 at = _marioAt + Vector3.Up * CamLookUp - _face * CamLookBack;
        if (State == Phase.FlyOff && _carry != null && IsInstanceValid(_carry)) at = at.Lerp(_carry.GlobalPosition, CamFollow);
        return at;
    }
    private float Bob(int i) => BobHeight * MathF.Sin(_t * BobHz * MathF.Tau + i * 1.3f);

    /// <summary>The snatch: Mario has landed (the intro holds him); the pack is the prop on his back (seat). facing = the way he landed facing.</summary>
    public void Begin(Mario mario, Node3D seat, Vector3 facing)
    {
        if (State != Phase.Idle || mario == null) return;
        Ran = true; _mario = mario; _seat = seat; _face = Flat(facing); _side = new Vector3(-_face.Z, 0f, _face.X);   // his right
        _marioAt = mario.GlobalPosition;
        GlobalPosition = _marioAt;
        _sound ??= SmsActorSound.Attach(this);
        mario.CameraLocked = true; mario.SmsDemoFace(_face);
        mario.SmsPlayDemoClip(IdleClip, 1f);                                                                     // he stands (the landing's crouch would freeze under the lock)
        // the side shot, off his right: his profile, the pack on his back, the sky behind him above
        _gameCam = GetViewport().GetCamera3D();
        _cam = new Camera3D { Name = "SnatchCamera", Fov = CamFov, Near = 0.05f, Far = 2000f };
        (GetTree().CurrentScene ?? GetParent()).AddChild(_cam);
        _camFrom = _marioAt + _side * CamSide - _face * CamBack + Vector3.Up * CamHeight;
        _camTo = _camFrom + Vector3.Up * 0.45f + _side * 0.25f - _face * 0.3f;
        _camAt = Aim(); _camFov = CamFov;
        PlaceCam(0f); _cam.Current = true;
        // the swarm: high behind him in the dark, spread; each to its own place round the pack
        _boos.Clear(); _starts.Clear(); _slots.Clear(); _prev.Clear();
        int n = Mathf.Max(2, BooCount);
        for (int i = 0; i < n; i++)
        {
            var b = new SmsSnatchBoo { Name = $"SnatchBoo{i + 1}" };
            AddChild(b);
            b.Setup(BooScene, ModelScale * BooScale, BooClip, _rng, BooOpacity);
            Vector3 start = _marioAt - _face * (FromDistance + Rand(-2f, 2f)) + Vector3.Up * (FromHeight + Rand(-2f, 2f)) + _side * Rand(-FromSpread, FromSpread);
            _starts.Add(start); _slots.Add(Slot(i, n, 0f)); _prev.Add(start);
            b.PlaceAt(start, _face, 0f);
            _boos.Add(b);
        }
        if (_sound != null && !string.IsNullOrEmpty(AppearSe)) _sound.Play(AppearSe);
        State = Phase.Approach; _t = 0f; _phaseLen = Mathf.Max(0.2f, ApproachSeconds);
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the SNATCH -- {n} Boos from {FromDistance} m behind / {FromHeight} m up onto the pack at {PackCentre()} in {ApproachSeconds} s, the tug {GrabSeconds} s, off to {AwayDistance} m back / {AwayHeight} m up in {FlyOffSeconds} s; the camera at {_camFrom}");
    }
    /// <summary>A frame of the camera: the drift over the whole shot (k of it), the crane out over the flight, the aim eased onto Aim(), and over the flight the view
    /// widened (eased, up to CamFovMax) to hold Mario and the swarm both.</summary>
    private void PlaceCam(float k)
    {
        if (_cam == null || !IsInstanceValid(_cam)) return;
        bool flight = State == Phase.FlyOff && _carry != null && IsInstanceValid(_carry);
        float fly = flight ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_t / _phaseLen, 0f, 1f)) : 0f;
        _cam.GlobalPosition = _camFrom.Lerp(_camTo, Mathf.SmoothStep(0f, 1f, k)) + (_side * CamFlyOut + Vector3.Up * CamFlyUp) * fly;
        float ease = 1f - MathF.Exp(-4f * (float)GetProcessDeltaTime());
        _camAt = _camAt.Lerp(Aim(), ease);                                                                        // eased onto the aim (the follow of the swarm)
        _cam.LookAt(_camAt, Vector3.Up);
        float want = CamFov;
        if (flight)
        {
            Vector3 swarm = _carry.GlobalPosition;
            want = Mathf.Clamp(FovToHold(new[] { _marioAt, _marioAt + Vector3.Up * 1.9f, swarm + Vector3.Up * (RingRadius + 0.6f), swarm + Vector3.Down * (PackHang + 0.6f) }), CamFov, Mathf.Max(CamFov, CamFovMax));
        }
        _camFov = Mathf.Lerp(_camFov, want, ease);
        _cam.Fov = _camFov;
    }
    /// <summary>The vertical field of view that holds all of these points in the frame with a margin (15% of the half-height), with the camera where and as it looks now.</summary>
    private float FovToHold(IEnumerable<Vector3> pts)
    {
        var inv = _cam.GlobalTransform.AffineInverse();
        Vector2 vp = GetViewport().GetVisibleRect().Size; float aspect = vp.Y > 0f ? vp.X / vp.Y : 16f / 9f;
        float need = 0f;
        foreach (var p in pts)
        {
            Vector3 l = inv * p; float depth = -l.Z; if (depth < 0.1f) continue;
            float v = MathF.Atan(MathF.Abs(l.Y) / depth), h = MathF.Atan(MathF.Abs(l.X) / depth / aspect);                    // the half-angle up/down; across, as the vertical it needs
            need = MathF.Max(need, MathF.Max(v, h));
        }
        return Mathf.RadToDeg(need) * 2f / 0.85f;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (State == Phase.Idle || State == Phase.Done || State == Phase.ReturnDone) return;
        _t += dt;
        float k = Mathf.Clamp(_t / _phaseLen, 0f, 1f);
        int n = _boos.Count;
        if (State == Phase.Approach)
        {
            float e = Mathf.SmoothStep(0f, 1f, k), alpha = FadeSeconds > 0f ? Mathf.Clamp(_t / FadeSeconds, 0f, 1f) : 1f;
            Vector3 pack = PackCentre();
            for (int i = 0; i < n; i++)
            {
                Vector3 target = pack + _slots[i], ctrl = (_starts[i] + target) * 0.5f + Vector3.Up * ApproachArc + _side * (i % 2 == 0 ? 1.5f : -1.5f);
                Vector3 p = Bezier(_starts[i], ctrl, target, e) + Vector3.Up * Bob(i) * (1f - e);
                Vector3 dir = p - _prev[i]; if (dir.LengthSquared() < 1e-6f) dir = pack - p;
                _boos[i].PlaceAt(p, dir, alpha); _prev[i] = p;
            }
            PlaceCam(_t / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) Grab();
        }
        else if (State == Phase.Grab)
        {
            // the tug: the swarm jerks at the pack, the pack (on the carry) shakes with it
            float shake = 1f - k * 0.3f;
            Vector3 jerk = _side * (0.04f * MathF.Sin(_t * 31f)) + Vector3.Up * (0.03f * MathF.Sin(_t * 23f)) - _face * (0.05f * MathF.Max(0f, MathF.Sin(_t * 17f)));
            if (_carry != null) _carry.GlobalPosition = PackTakenAt + Vector3.Up * PackHang + jerk;
            Vector3 mid = _carry != null ? _carry.GlobalPosition : PackCentre();
            for (int i = 0; i < n; i++)
            {
                Vector3 p = mid + _slots[i] * (0.8f + 0.2f * shake * MathF.Abs(MathF.Sin(_t * 18f + i))) + Vector3.Up * Bob(i) * 0.5f;
                _boos[i].PlaceAt(p, mid - p, 1f); _prev[i] = p;
            }
            PlaceCam((ApproachSeconds + _t) / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) FlyOff();
        }
        else if (State == Phase.FlyOff)
        {
            float e = Mathf.Lerp(k * k, k, 0.25f);                                                                 // slow off the mark, then away
            Vector3 ctrl = _flyFrom + Vector3.Up * 7f - _face * 1.5f;
            if (_carry != null) _carry.GlobalPosition = Bezier(_flyFrom, ctrl, _flyTo, e);
            Vector3 mid = _carry != null ? _carry.GlobalPosition : _flyTo;
            float rev = OrbitRevSeconds > 0f ? _t / OrbitRevSeconds : 0f;
            float alpha = FadeSeconds > 0f ? Mathf.Clamp((_phaseLen - _t) / FadeSeconds, 0f, 1f) : (k < 1f ? 1f : 0f);
            if (!_goneSounded && alpha < 1f) { _goneSounded = true; if (_sound != null && !string.IsNullOrEmpty(GoneSe)) _sound.Play(GoneSe); }
            for (int i = 0; i < n; i++)
            {
                Vector3 p = mid + Slot(i, n, rev) + Vector3.Up * Bob(i);
                Vector3 dir = p - _prev[i]; if (dir.LengthSquared() < 1e-6f) dir = -_face;
                _boos[i].PlaceAt(p, dir, alpha); _prev[i] = p;
            }
            if (_pack != null && IsInstanceValid(_pack)) _pack.RotateX(Mathf.DegToRad(PackTumbleDegPerSec) * dt);
            PlaceCam((ApproachSeconds + GrabSeconds + _t) / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) Finish();
        }
        else if (State == Phase.ReturnCarry)
        {
            float e = Mathf.SmoothStep(0f, 1f, k);
            Vector3 ctrl = (_carryFrom + _dropAt) * 0.5f + Vector3.Up * 2f;
            if (_carry != null) _carry.GlobalPosition = Bezier(_carryFrom, ctrl, _dropAt, e);
            Vector3 mid = _carry != null ? _carry.GlobalPosition : _dropAt;
            float rev = OrbitRevSeconds > 0f ? _t / OrbitRevSeconds : 0f, alpha = FadeSeconds > 0f ? Mathf.Clamp(_t / FadeSeconds, 0f, 1f) : 1f;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = mid + Slot(i, n, rev) + Vector3.Up * (0.3f + Bob(i));
                Vector3 dir = p - _prev[i]; if (dir.LengthSquared() < 1e-6f) dir = _face;
                _boos[i].PlaceAt(p, dir, alpha); _prev[i] = p;
            }
            if (k >= 1f) Release();
        }
        else if (State == Phase.ReturnScatter)
        {
            float alpha = 1f - k;
            if (!_goneSounded && k > 0.3f) { _goneSounded = true; if (_sound != null && !string.IsNullOrEmpty(GoneSe)) _sound.Play(GoneSe); }
            for (int i = 0; i < n; i++)
            {
                Vector3 p = _dropAt + Slot(i, n, 0f) * (1f + 3f * k) + Vector3.Up * (0.3f + 6f * k * k);
                Vector3 dir = p - _prev[i]; if (dir.LengthSquared() < 1e-6f) dir = Vector3.Up;
                _boos[i].PlaceAt(p, dir, alpha); _prev[i] = p;
            }
            if (k >= 1f) ReturnDone();
        }
    }

    /// <summary>The swarm is on his back: the TUG -- the Boos jerk at the pack (still on him), Mario's TakenClip starts (he is pulled back a little through it).</summary>
    private void Grab()
    {
        State = Phase.Grab; _t = 0f; _phaseLen = Mathf.Max(0.1f, GrabSeconds);
        PackTakenAt = PackCentre();
        _carry = new Node3D { Name = "Carry" }; AddChild(_carry); _carry.GlobalPosition = PackTakenAt + Vector3.Up * PackHang;
        if (_mario != null && IsInstanceValid(_mario)) TakenClipUsed = _mario.SmsPlayDemoClip(TakenClip, 1f);
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the TUG at the pack on his back ({PackTakenAt}) for {GrabSeconds} s; Mario {(TakenClipUsed ? $"plays {TakenClip}" : $"has no clip {TakenClip}")}");
    }
    /// <summary>It comes away: the pack onto the swarm (a copy of the scene's Fludd where it sat; the seat hidden) and off with it, up and away behind him, King Boo's
    /// short laugh from nowhere.</summary>
    private void FlyOff()
    {
        State = Phase.FlyOff; _t = 0f; _phaseLen = Mathf.Max(0.3f, FlyOffSeconds); _goneSounded = false;
        var fludd = _seat != null && IsInstanceValid(_seat) ? _seat.GetNodeOrNull<Node3D>("Fludd") : null;
        if (fludd != null && _carry != null)
        {
            _carry.GlobalPosition = PackCentre() + Vector3.Up * PackHang;
            _pack = fludd.Duplicate() as Node3D;
            if (_pack != null) { _pack.Name = "PackProp"; _carry.AddChild(_pack); _pack.GlobalTransform = fludd.GlobalTransform; _pack.Visible = true; }
        }
        if (_mario != null && IsInstanceValid(_mario)) { _mario.SmsFluddProp(false); SeatHiddenAt = _t; }
        _flyFrom = _carry != null ? _carry.GlobalPosition : PackTakenAt;
        _flyTo = _marioAt - _face * AwayDistance + Vector3.Up * AwayHeight;
        if (LaughOn && _boo != null && IsInstanceValid(_boo) && !string.IsNullOrEmpty(LaughSe)) { _boo.PlayVoice(LaughSe, _boo.LaughDb); LaughPlayed = true; }
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: OFF with it -- the pack off his back ({(_pack != null ? "a copy of the scene's Fludd on the swarm" : "NO Fludd under the seat: nothing to carry")}), from {_flyFrom} to {_flyTo} in {FlyOffSeconds} s{(LaughPlayed ? $", King Boo's {LaughSe}" : "")}");
    }
    /// <summary>Gone into the sky: the swarm and the pack freed, the camera handed back (the intro's own cutscene camera takes over on Finished).</summary>
    private void Finish()
    {
        State = Phase.Done;
        foreach (var b in _boos) if (b != null && IsInstanceValid(b)) b.QueueFree();
        _boos.Clear();
        if (_carry != null && IsInstanceValid(_carry)) _carry.QueueFree();
        _carry = null; _pack = null;
        if (_gameCam != null && IsInstanceValid(_gameCam) && _gameCam.IsInsideTree()) _gameCam.Current = true;
        if (_cam != null && IsInstanceValid(_cam)) _cam.QueueFree();
        _cam = null;
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: gone -- the pack is King Boo's; the intro goes on");
        EmitSignal(SignalName.Finished);
    }

    // ---- the return -------------------------------------------------------------------------------------------------------------------------------
    private void OnWinSceneOver()
    {
        if (!ReturnEnabled || _mario == null || !IsInstanceValid(_mario) || _mario.HasFludd) { if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the win -- no return ({(!ReturnEnabled ? "ReturnEnabled off" : "he has the pack")})"); return; }
        BeginReturn();
    }
    /// <summary>The Boos bring the FLUDD back: down from the sky to in front of Mario, carrying the watergun item.</summary>
    public void BeginReturn()
    {
        if (State != Phase.Idle && State != Phase.Done) return;
        if (_mario == null || !IsInstanceValid(_mario)) return;
        ReturnRan = true;
        _sound ??= SmsActorSound.Attach(this);
        Vector3 mp = _mario.GlobalPosition; _face = Flat(_mario.SmsFacingDir()); _side = new Vector3(-_face.Z, 0f, _face.X);
        Vector3 drop = mp + _face * ReturnAhead;
        var exclude = new Godot.Collections.Array<Rid> { _mario.GetRid() };
        float? fy = _floor?.FloorYUnder(drop.X, drop.Z, drop.Y + 50f, 200f, exclude);
        if (!fy.HasValue) { drop = mp; fy = _floor?.FloorYUnder(mp.X, mp.Z, mp.Y + 50f, 200f, exclude) ?? mp.Y; }
        _dropAt = new Vector3(drop.X, fy.Value + ReturnDropHeight, drop.Z);
        GlobalPosition = _dropAt;
        _carryFrom = _dropAt + Vector3.Up * ReturnFromHeight + _face * 6f;
        _carry = new Node3D { Name = "ReturnCarry" }; AddChild(_carry); _carry.GlobalPosition = _carryFrom;
        var scene = ReturnItemScene ?? (ResourceLoader.Exists("res://assets/Sms/FluddItem.tscn") ? GD.Load<PackedScene>("res://assets/Sms/FluddItem.tscn") : null);
        _item = scene?.Instantiate() as SmsNozzleItem;
        if (_item != null) { _item.Held = true; _item.Falls = false; _item.Spin = false; _carry.AddChild(_item); _item.Position = Vector3.Down * PackHang; }
        else GD.PushWarning($"[SMS snatch] {GetPath()}: no watergun item scene (ReturnItemScene / res://assets/Sms/FluddItem.tscn is not an SmsNozzleItem) -- the Boos come empty-handed");
        _boos.Clear(); _prev.Clear(); _slots.Clear();
        int n = Mathf.Max(1, ReturnBoos);
        for (int i = 0; i < n; i++)
        {
            var b = new SmsSnatchBoo { Name = $"ReturnBoo{i + 1}" };
            AddChild(b);
            b.Setup(BooScene, ModelScale * BooScale, BooClip, _rng, BooOpacity);
            Vector3 p = _carryFrom + Slot(i, n, 0f);
            b.PlaceAt(p, -_face, 0f); _prev.Add(p); _slots.Add(Slot(i, n, 0f));
            _boos.Add(b);
        }
        if (_sound != null && !string.IsNullOrEmpty(AppearSe)) _sound.Play(AppearSe);
        State = Phase.ReturnCarry; _t = 0f; _phaseLen = Mathf.Max(0.3f, ReturnSeconds); _goneSounded = false;
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the RETURN -- {n} Boos bring the FLUDD down from {_carryFrom} to {_dropAt} ({ReturnAhead} m in front of Mario at {mp}) in {ReturnSeconds} s");
    }
    /// <summary>Over the spot: the item let go (it falls on the item physics and sits), the Boos scatter.</summary>
    private void Release()
    {
        State = Phase.ReturnScatter; _t = 0f; _phaseLen = Mathf.Max(0.2f, ScatterSeconds);
        if (_item != null && IsInstanceValid(_item))
        {
            var home = GetTree().CurrentScene ?? GetParent();
            _item.Reparent(home, true);
            _item.Drop(Vector3.Zero);
        }
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the FLUDD let go at {_dropAt}; the Boos scatter");
    }
    private void ReturnDone()
    {
        State = Phase.ReturnDone;
        foreach (var b in _boos) if (b != null && IsInstanceValid(b)) b.QueueFree();
        _boos.Clear();
        if (_carry != null && IsInstanceValid(_carry)) _carry.QueueFree();
        _carry = null;
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the Boos are gone; the FLUDD {(Item != null ? $"at {Item.GlobalPosition} ({(Item.Airborne ? "falling" : "down")})" : "is not there")}");
        EmitSignal(SignalName.Returned, Item);
    }
}

/// <summary>292: one Boo of the snatch -- the hotel Boo (telesa.glb) at a scale, its TelesaToon materials copied so it fades on its own (another scene gets
/// GhostBoo.gdshader), its wait clip playing from a random frame, placed and turned by its maker every frame. No hit: a cutscene's Boo.</summary>
public partial class SmsSnatchBoo : Node3D
{
    public float OpacityShown { get; private set; }
    public float Radius { get; private set; } = 0.6f;
    private Node3D _model; private readonly List<ShaderMaterial> _mats = new(); private bool _telesa;

    public float Opacity = 1f;
    public void Setup(PackedScene scene, float k, string clip, Random rng, float opacity = 1f)
    {
        Opacity = opacity;
        if (scene == null) return;
        _model = scene.Instantiate<Node3D>(); _model.Name = "Model"; AddChild(_model); _model.Scale = Vector3.One * k;
        var shader = ResourceLoader.Exists("res://assets/Sms/Rematch/GhostBoo.gdshader") ? GD.Load<Shader>("res://assets/Sms/Rematch/GhostBoo.gdshader") : null;
        var aabb = new Aabb(); bool first = true; int telesa = 0;
        foreach (Node n in _model.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            if (mi.Mesh == null) continue;
            Aabb a = mi.Transform * mi.GetAabb(); aabb = first ? a : aabb.Merge(a); first = false;
            for (int s = 0; s < mi.Mesh.GetSurfaceCount(); s++)
            {
                if (mi.GetActiveMaterial(s) is ShaderMaterial own) { var copy = (ShaderMaterial)own.Duplicate(); copy.SetShaderParameter("fade", 0f); mi.SetSurfaceOverrideMaterial(s, copy); _mats.Add(copy); telesa++; continue; }
                if (shader == null) continue;
                var sm = new ShaderMaterial { Shader = shader };
                if (mi.GetActiveMaterial(s) is BaseMaterial3D bm && bm.AlbedoTexture != null) sm.SetShaderParameter("base_tex", bm.AlbedoTexture);
                sm.SetShaderParameter("use_vertex_color", false); sm.SetShaderParameter("lift", 1f); sm.SetShaderParameter("glow", 0.25f); sm.SetShaderParameter("opacity", 0f);
                mi.SetSurfaceOverrideMaterial(s, sm); _mats.Add(sm);
            }
        }
        _telesa = telesa > 0 && telesa == _mats.Count;
        if (!first) Radius = Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.5f * k;
        AnimationPlayer anim = null;
        foreach (Node n in _model.FindChildren("*", "AnimationPlayer", true, false)) { anim = n as AnimationPlayer; if (anim != null) break; }
        if (anim != null && !string.IsNullOrEmpty(clip) && anim.HasAnimation(clip)) { anim.GetAnimation(clip).LoopMode = Animation.LoopModeEnum.Linear; anim.Play(clip); anim.Seek((float)(rng.NextDouble() * anim.GetAnimation(clip).Length), true); }
    }
    /// <summary>Its place, the way it faces (flat; the model faces +Z) and its opacity this frame.</summary>
    public void PlaceAt(Vector3 at, Vector3 face, float alpha)
    {
        GlobalPosition = at;
        face.Y = 0f;
        if (face.LengthSquared() > 1e-6f) Rotation = new Vector3(0f, MathF.Atan2(face.X, face.Z), 0f);
        float o = Opacity * Mathf.Clamp(alpha, 0f, 1f);
        if (MathF.Abs(o - OpacityShown) > 1e-4f) { OpacityShown = o; foreach (var m in _mats) m.SetShaderParameter(_telesa ? "fade" : "opacity", o); }
    }
}
