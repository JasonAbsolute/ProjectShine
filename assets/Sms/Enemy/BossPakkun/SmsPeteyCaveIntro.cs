using Godot;

/// <summary>
/// SMS 346: the ARRIVAL in Petey Piranha's cave -- Mario DROPS THROUGH ITS ROOF. Petey's swallow (SmsPeteySwallow, in his room) fades to black and loads this
/// level; here the level starts black with Mario held (SuppressForIntro), BlackSeconds pass (only after a swallow: GameData.SwallowedFrom), then he is put
/// under the roof's middle hole -- over DropOver, RoofClearance under the solid roof found by a ray up from there (the roof's height is the generator's, so the
/// drop follows the cave's size) -- facing FaceYawDeg, falling, and the screen fades in on him (FadeInSeconds). He lands on the sand in the middle pool of
/// light. After a swallow he TUMBLES down (the Tumble knob): held, flailing in the long fall's clip with its cry, flat on the sand, up again, then the
/// player's. On any other start -- the level opened on its own, a miss in the cave -- the fall is the PLAYER'S from the roof, as King Boo's rematch's is
/// (SmsRematchIntro): he can steer it and hover. The level's music (MusicPath) waits for the landing when MusicWaitsForLanding is on.
/// DropIn off: none of this -- he starts at the level's PlayerSpawner, as 345 had it. OnlyWhenSwallowed: the drop only when Petey sent him (the level opened
/// on its own, F6, then starts at the spawner). After a miss in the cave the level comes back with the drop and no black before it.
/// Readouts for the drives: StateNow, Swallowed, CameFromMiss, Tumbling, RoofY, DropFrom, FellSeconds, LandedAt, MusicHeld.
/// </summary>
public partial class SmsPeteyCaveIntro : Node
{
    [Export] public NodePath MarioPath = "../PlayerSpawner/Mario";
    /// <summary>The level's music player, held until he lands when MusicWaitsForLanding is on (empty = left alone).</summary>
    [Export] public NodePath MusicPath = "../Music";
    [Export] public bool DropIn = true;
    [Export] public bool OnlyWhenSwallowed = false;
    /// <summary>347: the cave's floor is sand, so his steps SOUND like sand here (the game's WALK_SAND pair; SmsMarioSound has one floor knob for a
    /// level, Stone unless told). The puffs and the prints at his feet come from the floor itself (the arena's Ground is in the sms_sand group).</summary>
    [Export] public bool SandFootsteps = true;
    /// <summary>The point of the floor he drops over: the roof's middle hole is over the cave's middle (the generator's hole 0; its light falls aslant into
    /// the middle pool, 5.6 m from here, so he comes down inside that pool).</summary>
    [Export] public Vector3 DropOver = new(0.18f, 0f, -0.11f);
    /// <summary>The way he faces as he falls, degrees about up (0 = toward -Z, the big stone head).</summary>
    [Export] public float FaceYawDeg = 0f;
    /// <summary>His feet this far under the solid roof at the start; the height over DropOver when no roof is found.</summary>
    [Export] public float RoofClearance = 3.2f, FallbackHeight = 36f;
    /// <summary>Black before the drop (after a swallow only); the fade in on him falling.</summary>
    [Export] public float BlackSeconds = 0.9f, FadeInSeconds = 0.7f;
    [Export] public bool MusicWaitsForLanding = true;
    /// <summary>348: with MusicWaitsForLanding on, the held music is NOT started at his landing: the cave's Petey starts it as he comes up out of the
    /// sand (SmsPeteyCaveBoss calls ReleaseMusic). Off (the cave with no boss in it): the landing starts it, as in 346.</summary>
    [Export] public bool MusicWaitsForBoss = false;
    /// <summary>After a swallow he comes down TUMBLING: his controls are held from the roof to his feet (CameraLocked), he flails all the way in the long
    /// fall's own clip (FallClip, with its cry -- the cave's 43 m take him 1.7 s, under the two seconds the game waits before it plays that clip itself),
    /// lands flat and gets up (GetUpClip, the game's clip of him rising from his front), and is the player's from there. Off, or on a start that is not a
    /// swallow (the level opened on its own, a miss): the fall is the player's from the roof, in the game's plain fall.</summary>
    [Export] public bool Tumble = true;
    [Export] public string FallClip = "ma_thrown", GetUpClip = "ma_lost";
    /// <summary>The tumble's own camera: it stands on the sand this far from DropOver (to his right, up, behind him as he faces) and follows him down from
    /// the roof's hole to the sand -- the cave's whole height in one look, the big stone head behind him as he gets up. Then the game's camera, behind him.</summary>
    [Export] public Vector3 TumbleCamOffset = new(3.2f, 1.5f, 13f);
    [Export] public float TumbleCamFov = 62f;
    [Export] public bool DebugPrint;

    [Signal] public delegate void RevealedEventHandler();
    [Signal] public delegate void LandedEventHandler();

    public const string BuildMarker = "SMS346_PETEY_CAVE_INTRO";
    public enum Phase { Off, Black, Falling, GettingUp, Landed }
    /// <summary>This arrival is the tumble (a swallow, Tumble on).</summary>
    public bool Tumbling { get; private set; }
    public Phase State { get; private set; } = Phase.Off;
    public string StateNow => State.ToString();
    /// <summary>Petey's swallow sent him (GameData.SwallowedFrom); this start follows a miss.</summary>
    public bool Swallowed { get; private set; }
    public bool CameFromMiss { get; private set; }
    /// <summary>The solid roof over DropOver (NaN = none found), where he was put, how long he fell, where he landed, the music waiting.</summary>
    public float RoofY { get; private set; } = float.NaN;
    public Vector3 DropFrom { get; private set; }
    public float FellSeconds { get; private set; } = -1f;
    public Vector3 LandedAt { get; private set; }
    public bool MusicHeld { get; private set; }

    private Mario _mario; private AudioStreamPlayer _music; private float _t, _clipT, _fallLen, _upLen;
    private Camera3D _cam, _gameCam; private Vector3 _aim;
    public Camera3D TumbleCamera => _cam;

    public override void _Ready()
    {
        if (Engine.IsEditorHint()) return;
        SetProcess(false);
        _mario = GetNodeOrNull<Mario>(MarioPath);
        _music = MusicPath != null && !MusicPath.IsEmpty ? GetNodeOrNull<AudioStreamPlayer>(MusicPath) : null;
        if (_mario == null) { GD.PushError($"[SMS cave intro] {GetPath()}: MarioPath {MarioPath} is not a Mario -- no drop"); return; }
        if (SandFootsteps && _mario.GetNodeOrNull<SmsMarioSound>("SmsSound") is SmsMarioSound steps) steps.FloorMaterial = SmsMarioSound.FloorKind.Sand;
        Swallowed = GameData.Instance != null && !string.IsNullOrEmpty(GameData.Instance.SwallowedFrom);
        CameFromMiss = GameData.Instance != null && GameData.Instance.CameFromMiss;   // read before the Level clears it (a child's _Ready runs first)
        if (!DropIn || (OnlyWhenSwallowed && !Swallowed))
        {
            if (DebugPrint) GD.Print($"[SMS cave intro] no drop ({(DropIn ? "the level was opened on its own and OnlyWhenSwallowed is on" : "DropIn is off")}): he starts at the spawner");
            return;
        }
        // held and dark from the first frame: his own _Ready has run (he is before this node in the scene), the fader is his
        _mario.SuppressForIntro();
        if (SmsFader.Current != null) SmsFader.Current.SetBlack();
        if (MusicWaitsForLanding && _music != null) { _music.Stop(); MusicHeld = true; }   // it started on the load (SmsStageMusic, before this node): not a note of it is mixed yet
        State = Phase.Black; _t = 0f;
        SetProcess(true);
        CallDeferred(nameof(Start));
    }

    private void Start()
    {
        if (SmsFader.Current != null) SmsFader.Current.SetBlack();   // the Level's own miss / return fades, if any, overruled: the drop comes out of black
        _mario.SuppressForIntro();                                    // again, after every _Ready has run
        if (MusicWaitsForLanding && _music != null) { _music.Stop(); MusicHeld = true; }
        if (DebugPrint) GD.Print($"[SMS cave intro] black{(Swallowed && !CameFromMiss ? $" for {BlackSeconds:F1} s (Petey swallowed him in {GameData.Instance.SwallowedFrom.GetFile()})" : ": the drop at once")}{(MusicHeld ? "; the music waits for the landing" : "")}");
    }

    /// <summary>The held music starts (the landing; or, with MusicWaitsForBoss, the boss as he comes up). True when it was held and is playing now.</summary>
    public bool ReleaseMusic()
    {
        if (!MusicHeld || _music == null || !IsInstanceValid(_music)) return false;
        _music.Play(); MusicHeld = false;
        if (DebugPrint) GD.Print("[SMS cave intro] the music starts");
        return true;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta; _t += dt;
        if (_cam != null && IsInstanceValid(_cam) && _mario != null && IsInstanceValid(_mario) && (State == Phase.Falling || State == Phase.GettingUp))
        {
            // the tumble's camera turns after him: his chest, never lower than a metre over the sand, eased so the landing does not jolt it
            Vector3 want = _mario.GlobalPosition + Vector3.Up * 1.0f; want.Y = Mathf.Max(want.Y, DropOver.Y + 1.0f);
            _aim = _aim.Lerp(want, Mathf.Clamp(dt * 9f, 0f, 1f));
            _cam.LookAt(_aim, Vector3.Up);
            if (!_cam.Current) _cam.Current = true;
        }
        switch (State)
        {
            case Phase.Black:
                if (!(Swallowed && !CameFromMiss) || _t >= BlackSeconds) Reveal();
                break;
            case Phase.Falling:
                if (_mario == null || !IsInstanceValid(_mario)) { State = Phase.Off; SetProcess(false); return; }
                if (Tumbling && _fallLen > 0f)                        // the flail goes round for the whole fall (the game replays it the same way)
                {
                    _clipT += dt;
                    if (_clipT >= _fallLen - 0.02f) { _clipT = 0f; if (_mario.SmsPlayDemoClip(FallClip)) _mario.SmsDemoOwnFeet = true; }
                }
                if (_t > 0.25f && _mario.IsOnFloor())
                {
                    FellSeconds = _t; LandedAt = _mario.GlobalPosition;
                    if (!MusicWaitsForBoss) ReleaseMusic();
                    if (DebugPrint) GD.Print($"[SMS cave intro] LANDED after {FellSeconds:F2} s at {LandedAt} ({new Vector2(LandedAt.X - DropOver.X, LandedAt.Z - DropOver.Z).Length():F1} m from under the hole){(Tumbling ? "; he gets up" : "")}");
                    EmitSignal(SignalName.Landed);
                    _upLen = Tumbling ? _mario.SmsClipLength(GetUpClip) : 0f;
                    if (Tumbling && _upLen > 0f && _mario.SmsPlayDemoClip(GetUpClip)) { _mario.SmsDemoOwnFeet = true; State = Phase.GettingUp; _t = 0f; }
                    else Release();
                }
                else if (_t > 30f)                                    // he never landed (a miss on the way is the level's to handle): nothing is held for ever
                {
                    if (MusicHeld && _music != null && IsInstanceValid(_music)) { _music.Play(); MusicHeld = false; }
                    Release(); State = Phase.Off;
                }
                break;
            case Phase.GettingUp:
                if (_mario == null || !IsInstanceValid(_mario)) { State = Phase.Off; SetProcess(false); return; }
                if (_t >= _upLen - 0.03f) Release();
                break;
        }
    }

    /// <summary>Out of the black: Mario under the roof's middle hole, falling, the screen fading in on him.</summary>
    private void Reveal()
    {
        Vector3 over = DropOver;
        float y = over.Y + FallbackHeight;
        var space = _mario.GetWorld3D()?.DirectSpaceState;
        if (space != null)
        {
            var q = PhysicsRayQueryParameters3D.Create(over + Vector3.Up * 4f, over + Vector3.Up * 400f, _mario.CollisionMask);
            q.Exclude = new Godot.Collections.Array<Rid> { _mario.GetRid() };
            var hit = space.IntersectRay(q);
            if (hit.Count > 0) { RoofY = ((Vector3)hit["position"]).Y; y = RoofY - RoofClearance; }
        }
        float yaw = Mathf.DegToRad(FaceYawDeg);
        DropFrom = new Vector3(over.X, y, over.Z);
        _mario.RevealFromIntro(new Transform3D(new Basis(Vector3.Up, yaw), DropFrom));
        _mario.Velocity = Vector3.Zero;
        if (SmsFader.Current != null) { SmsFader.Current.SetBlack(); SmsFader.Current.FadeIn(FadeInSeconds); }
        State = Phase.Falling; _t = 0f;
        Tumbling = Tumble && Swallowed && !CameFromMiss;
        if (Tumbling)
        {
            _mario.CameraLocked = true;                                // held from the roof to his feet: the lock lets him fall
            _fallLen = _mario.SmsClipLength(FallClip); _clipT = 0f;
            if (_fallLen > 0f && _mario.SmsPlayDemoClip(FallClip)) _mario.SmsDemoOwnFeet = true;
            if (_mario.FallCry != null && _mario.FallCry.Stream != null) _mario.FallCry.Play();
            _gameCam = GetViewport().GetCamera3D();
            _cam = new Camera3D { Name = "CaveIntroCamera", Fov = TumbleCamFov };
            (GetTree().CurrentScene ?? GetParent()).AddChild(_cam);
            _cam.GlobalPosition = over + new Basis(Vector3.Up, yaw) * TumbleCamOffset;
            _aim = DropFrom + Vector3.Up * 1.0f;
            _cam.LookAt(_aim, Vector3.Up);
            _cam.Current = true;
        }
        if (DebugPrint) GD.Print($"[SMS cave intro] revealed at {DropFrom} (the roof over it {(float.IsNaN(RoofY) ? "NOT FOUND: the fallback height" : RoofY.ToString("F2"))}), fading in over {FadeInSeconds} s; {(Tumbling ? $"TUMBLING ({FallClip}, his controls held)" : "the fall is the player's")}");
        EmitSignal(SignalName.Revealed);
    }

    /// <summary>The arrival is over: the clip ended, his controls his own.</summary>
    private void Release()
    {
        if (_mario != null && IsInstanceValid(_mario) && Tumbling)
        {
            _mario.SmsEndDemoClip();
            if (_mario.IsOnFloor()) _mario.SmsPutOnMark(_mario.GlobalPosition, new Basis(Vector3.Up, Mathf.DegToRad(FaceYawDeg)) * Vector3.Forward);   // standing where he got up, the game's camera behind him
            _mario.CameraLocked = false;
        }
        if (_gameCam != null && IsInstanceValid(_gameCam)) _gameCam.Current = true;
        if (_cam != null && IsInstanceValid(_cam)) { _cam.QueueFree(); _cam = null; }
        State = Phase.Landed;
        SetProcess(false);
        if (DebugPrint) GD.Print($"[SMS cave intro] he is the player's{(Tumbling ? $" ({_t:F2} s after he landed)" : "")}");
    }
}
