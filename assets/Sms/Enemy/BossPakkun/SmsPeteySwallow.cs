using Godot;
using System;

/// <summary>
/// SMS 346: THE SWALLOW -- the way out of Petey Piranha's room into his CAVE, the remade fight's second half (Jaysonn: "when petey melts when he goes flat
/// instead of it dissapearing it can reach out to mario/enitre floor"; and, on the first version, which had a mouth: "no should just be the goop no mouth part
/// eating him. he would sink in the goop like quick sand and then fall into the cave"). NOT the game's: the game dries the melt's puddle and makes its Shine.
/// Petey's SwallowEnding knob sends <see cref="Begin"/> here instead, when the puddle lies at its widest (SmsBossPakkun.BeginSwallow, the end clip held on that
/// frame). Place this node on the room's floor at its middle. What follows, in order:
///   STIR      goop wells up out of the puddle's middle and covers it (the sheet: PeteySwallowGoop.gdshader on the melt's own texture); his voice (WellSe).
///   REACH     the sheet runs out over the floor (ReachSe), faster and faster, a lobe of it leading toward Mario. He is still the player's: he can run, and it takes
///             him anyway -- the rim outruns his sprint and the room is closed. He is CAUGHT when he stands on the floor inside the rim (a jump or a hover
///             only puts it off: it waits under him).
///   STRUGGLE  his controls are held (CameraLocked) and nothing can hurt him (SmsDemoUntouchable); the show's camera cuts in on the room's side of him; he
///             yelps (CaughtVoice) and is stuck, flailing (the game's own sinking clip, StruggleClip) and QUICKSAND takes him: he goes down slowly to the chest
///             while the goop round him swirls in (the sheet's sink_at / sink_amt). Near the wall he is dragged in first, to where the camera has room (WallMargin).
///   SINK      his arms go up (SinkClip) and he goes under, faster, until the goop is smooth over him. The screen and the music fade out as he goes.
///   then CaveScene is loaded (GameData.SwallowedFrom keeps this room's scene path): SmsPeteyCaveIntro drops him through the cave's roof. NO mouth, no teeth:
///   the goop is all there is.
/// The room's fixed piranhas are sent under the floor for the show (their own duck, as when sprayed) so none of them shoots across the picture.
/// Readouts for the drives: StateNow, Begun, RadiusNow, RimToward(point), CaughtAfter, CaughtAt, SinkAt, MarioDepth, Dragged, IsLoading, RoomRadiusNow, GoopMipmaps.
/// </summary>
public partial class SmsPeteySwallow : Node3D
{
    [Export] public bool Enabled = true;
    /// <summary>Petey's cave (a scene path; empty = res://assets/Sms/Enemy/BossPakkun/PeteyCave.tscn).</summary>
    [Export(PropertyHint.File, "*.tscn")] public string CaveScene = "";
    /// <summary>The room: its floor's radius about this node -- 0 = MEASURED when the swallow begins (16 rays out from this node, 1.2 m up, on Mario's own
    /// mask; the middle one of them, so a thing standing in the room does not shorten it: the windmill's inside is 25.5 m, 1900 u). And how far inside the
    /// wall the sink point stays (the camera needs the room).</summary>
    [Export] public float RoomRadius = 0f, WallMargin = 3.4f;
    /// <summary>The room's radius in use (RoomRadius, or what was measured).</summary>
    public float RoomRadiusNow => _roomR;

    [ExportGroup("The goop")]
    /// <summary>The melt's puddle: about this far out from Petey's place (the 34 splats at the end clip's frame 330).</summary>
    [Export] public float PuddleRadius = 4.2f;
    /// <summary>The sheet's height over the floor (over the room's own goop layer and the puddle's splats).</summary>
    [Export] public float GoopLift = 0.06f;
    /// <summary>The welling up over the puddle.</summary>
    [Export] public float StirSeconds = 0.9f;
    /// <summary>The reach: the rim's speed as it leaves the puddle and what it gains a second (metres), and the lobe that leads toward Mario (metres, grown
    /// over LobeSeconds). His sprint is 12.9 m/s: with these the rim passes that 1.1 s out and has the whole room (25.5 m) 1.9 s out.</summary>
    [Export] public float ReachSpeed = 3f, ReachAccel = 9f, Lobe = 5f, LobeSeconds = 0.35f;
    /// <summary>How narrow the lobe is (the power of the cosine of the angle off Mario's way: 1 a wide swell, 6 a finger).</summary>
    [Export(PropertyHint.Range, "1,8,0.5")] public float LobeSharp = 3.5f;
    /// <summary>He stands this far inside the rim when it has him.</summary>
    [Export] public float CatchInside = 0.35f;
    /// <summary>Metres across one repeat of the goop's texture (the sheet lays two turned layers of it, pushed about, so no rows show from above).</summary>
    [Export] public float GoopTile = 4.5f;
    /// <summary>How hard the goop round him swirls in as he sinks (the sheet's twist, radians at its strongest, near him) and how wide that reaches (metres).</summary>
    [Export] public float SwirlTwist = 1.5f, SwirlReach = 2.6f;

    [ExportGroup("The sinking")]
    /// <summary>How deep he stands in the goop at the end of the struggle (metres under the floor: the chest of a 1.6 m Mario is at about 1.0) and how deep
    /// he goes at the end (clear under, whatever the goop's thickness).</summary>
    [Export] public float StruggleSink = 1.0f, SinkDepth = 2.6f;
    /// <summary>The struggle's own bob: how far he heaves up and down while he flails (metres) and how fast (radians a second).</summary>
    [Export] public float HeaveHeight = 0.07f, HeaveRate = 8f;

    [ExportGroup("The show's timing (seconds)")]
    [Export] public float StruggleSeconds = 1.7f, SinkSeconds = 1.1f, FadeOutSeconds = 0.7f;
    [Export] public float CutsceneFov = 50f;

    [ExportGroup("Mario's clips, the voices (empty = none)")]
    /// <summary>The game's own: ma_sinking (he flails, stuck) and ma_sink_down (his arms go up as he goes under).</summary>
    [Export] public string StruggleClip = "ma_sinking", SinkClip = "ma_sink_down";
    /// <summary>Petey's, through his own sound node: the voice of his vomit welling up; the surge as the sheet leaves the puddle (his goop landing on the ground).</summary>
    [Export] public string WellSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", ReachSe = "MSD_SE_BS_BSPAKU_POLLUT_GND";
    /// <summary>Mario's own: the mud's sinking sound (the game's, for the goop he sinks in), through his sound node, from the catch.</summary>
    [Export] public string SinkSe = "MSD_SE_MA_SINK_IN_MUD";
    /// <summary>Mario's own yelp as it has him (his voice when an enemy takes hold of him), and the pad's shudder with it.</summary>
    [Export] public bool CaughtVoice = true;
    [ExportGroup("")]
    [Export] public bool DebugPrint;

    [Signal] public delegate void CaughtEventHandler();
    [Signal] public delegate void SwallowedEventHandler();
    [Signal] public delegate void LoadingEventHandler(string scene);

    public const string DefaultCave = "res://assets/Sms/Enemy/BossPakkun/PeteyCave.tscn";
    public const string BuildMarker = "SMS346_PETEY_SWALLOW_QUICKSAND";
    public enum Phase { Idle, Stir, Reach, Struggle, Sink, Fade, Loading }
    public Phase State { get; private set; } = Phase.Idle;
    public string StateNow => State.ToString();
    public bool Begun => State != Phase.Idle;
    public bool IsLoading => State == Phase.Loading;
    /// <summary>The sheet's rim (metres from its middle, the lobe aside); seconds from Begin to the catch (-1 = not yet); where he was caught and where he sinks.</summary>
    public float RadiusNow { get; private set; }
    public float CaughtAfter { get; private set; } = -1f;
    public Vector3 CaughtAt { get; private set; }
    public Vector3 SinkAt { get; private set; }
    /// <summary>His feet under the floor (metres), how far the goop dragged him to the sink point.</summary>
    public float MarioDepth => _mario != null && IsInstanceValid(_mario) ? _floorY - _mario.GlobalPosition.Y : 0f;
    public float Dragged { get; private set; }
    public Camera3D CutsceneCamera => _cam;

    private SmsBossPakkun _boss; private Mario _mario; private SmsActorSound _snd;
    private float _t, _reachT, _sinceBegin, _floorY, _roomR = 12f, _lobeNow, _sinkAmt, _musicDb0; private Vector2 _centre, _lobeDir = new(0f, 1f);
    private Vector3 _from, _camDir, _side; private bool _fadeStarted; private float _duckIn;
    private readonly System.Collections.Generic.List<SmsStayPakkun> _piranhas = new();
    /// <summary>The fail-safe of the reach: this long into it (the room is covered long before) he is taken wherever he stands -- on something over the floor.</summary>
    private const float LateCatchSeconds = 8f;
    private uint _marioLayer, _marioMask; private bool _marioHeld;
    private MeshInstance3D _sheet; private ShaderMaterial _sheetMat;
    private Camera3D _cam, _gameCam; private float _struggleClipT;
    private AudioStreamPlayer _music;

    public override void _Ready()
    {
        AddToGroup("sms_petey_swallow");
        ProcessPhysicsPriority = 200;                              // after Mario's own tick: where the show puts him is where he is drawn
        SetPhysicsProcess(false); SetProcess(false);
    }

    /// <summary>Petey's puddle lies at its widest: the swallow begins. False when off, in the editor or already begun.</summary>
    public bool Begin(SmsBossPakkun boss)
    {
        if (!Enabled || Begun || Engine.IsEditorHint() || boss == null) return false;
        _boss = boss; _snd = boss.SoundNode;
        _mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        if (_mario == null) { GD.PushWarning($"[SMS swallow] {GetPath()}: no player in the scene -- the Shine instead"); return false; }
        _floorY = GlobalPosition.Y;
        _centre = new Vector2(boss.GlobalPosition.X, boss.GlobalPosition.Z);
        _roomR = RoomRadius > 0f ? RoomRadius : MeasureRoom();
        BuildSheet();
        State = Phase.Stir; _t = 0f; _sinceBegin = 0f; RadiusNow = 0f;
        SetPhysicsProcess(true); SetProcess(true);
        _snd?.Play(WellSe);
        _piranhas.Clear();
        foreach (Node n in (GetTree().CurrentScene ?? GetParent()).FindChildren("*", "", true, false)) if (n is SmsStayPakkun p) _piranhas.Add(p);
        DuckPiranhas(); _duckIn = 0.5f;
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: BEGUN -- the puddle's middle ({_centre.X:F2}, {_centre.Y:F2}), the floor at {_floorY:F2}, the room {_roomR:F1} m in radius ({(RoomRadius > 0f ? "the knob's" : "measured")}); Mario {Flat(_mario.GlobalPosition).DistanceTo(_centre):F1} m from the puddle; the goop's texture {(GoopMipmaps > 0 ? $"given {GoopMipmaps} mipmaps here" : "as imported (it could not be read)")}");
        return true;
    }

    /// <summary>The room's radius about this node: 16 rays out at 1.2 m up on Mario's mask, the middle one of those that hit (a piranha or a bottle in one
    /// ray's way does not shorten the room). 12 m when nothing is hit at all.</summary>
    private float MeasureRoom()
    {
        var space = GetWorld3D()?.DirectSpaceState;
        var found = new System.Collections.Generic.List<float>();
        if (space != null)
            for (int i = 0; i < 16; i++)
            {
                float a = Mathf.Tau * i / 16f;
                Vector3 from = GlobalPosition + Vector3.Up * 1.2f, to = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 200f;
                var q = PhysicsRayQueryParameters3D.Create(from, to, _mario.CollisionMask);
                q.Exclude = new Godot.Collections.Array<Rid> { _mario.GetRid() };
                var hit = space.IntersectRay(q);
                if (hit.Count > 0) found.Add(((Vector3)hit["position"] - from).Length());
            }
        if (found.Count == 0) { GD.PushWarning($"[SMS swallow] {GetPath()}: no wall found about the node -- the room taken as 12 m in radius (set RoomRadius)"); return 12f; }
        found.Sort();
        return found[found.Count / 2];
    }

    // ------------------------------------------------------------------------------------------------------------------ the clock (the physics tick)
    public override void _PhysicsProcess(double delta)
    {
        if (State == Phase.Idle || State == Phase.Loading) return;
        float dt = (float)delta; _t += dt; _sinceBegin += dt;
        if (_mario == null || !IsInstanceValid(_mario)) return;
        _duckIn -= dt; if (_duckIn <= 0f) { _duckIn = 0.5f; DuckPiranhas(); }   // every half second: they stay under
        if (State >= Phase.Reach)
        {
            // the sheet runs on over the whole floor whatever the show is at (it has him long before it has the room); the lobe goes as it fills the room
            _reachT += dt;
            RadiusNow = Mathf.Min(PuddleRadius * 1.08f + ReachSpeed * _reachT + 0.5f * ReachAccel * _reachT * _reachT, _roomR + 4f);
            _lobeNow = Lobe * Mathf.Clamp(_reachT / Mathf.Max(0.05f, LobeSeconds), 0f, 1f) * Mathf.Clamp((_roomR + 2f - RadiusNow) / 3f, 0f, 1f);
        }
        switch (State)
        {
            case Phase.Stir:
                RadiusNow = PuddleRadius * 1.08f * Ease(_t / Mathf.Max(0.05f, StirSeconds));
                if (_t >= StirSeconds) { _boss.SwallowTookPuddle(); Next(Phase.Reach); _snd?.Play(ReachSe); }
                break;
            case Phase.Reach:
            {
                Vector2 m = Flat(_mario.GlobalPosition) - _centre;
                if (m.Length() > 0.5f) _lobeDir = _lobeDir.Lerp(m.Normalized(), Mathf.Clamp(dt * 10f, 0f, 1f)).Normalized();
                bool onFloor = _mario.IsOnFloor() && _mario.GlobalPosition.Y < _floorY + 0.6f;
                bool inside = m.Length() < RimToward(_mario.GlobalPosition) - CatchInside;
                bool whole = RadiusNow > _roomR + 1.5f;                                                  // the room is covered: wherever he comes down
                bool late = whole && _t > LateCatchSeconds && _mario.IsOnFloor();                        // the fail-safe: he stands on something over the floor
                if (_mario.stateOfMario != Mario.MarioState.dead && ((onFloor && (inside || whole)) || late)) Catch();
                break;
            }
            case Phase.Struggle:
            {
                float k = Smooth(_t / Mathf.Max(0.05f, StruggleSeconds));
                Vector3 at = _from.Lerp(SinkAt, Smooth(_t / Mathf.Max(0.05f, StruggleSeconds * 0.5f)));          // dragged in over the first half
                at.Y = _floorY - StruggleSink * k + HeaveHeight * Mathf.Sin(_t * HeaveRate) * (1f - k);
                _mario.SmsCarryTo(at);
                StruggleLoop(dt);
                _sinkAmt = 0.7f * k;
                if (_t >= StruggleSeconds)
                {
                    Next(Phase.Sink);
                    float len = _mario.SmsClipLength(SinkClip);
                    if (len > 0f && _mario.SmsPlayDemoClip(SinkClip, len / Mathf.Max(0.1f, SinkSeconds * 0.8f))) _mario.SmsDemoOwnFeet = true;
                    if (_mario.FallCry != null && _mario.FallCry.Stream != null) _mario.FallCry.Play();
                }
                break;
            }
            case Phase.Sink:
            {
                float k = Mathf.Clamp(_t / Mathf.Max(0.05f, SinkSeconds), 0f, 1f);
                Vector3 at = SinkAt; at.Y = _floorY - Mathf.Lerp(StruggleSink, SinkDepth, k * Mathf.Sqrt(k));   // slow at first, then the goop has him
                _mario.SmsCarryTo(at);
                _sinkAmt = 0.7f + 0.3f * k;
                if (!_fadeStarted && _t >= SinkSeconds * 0.45f)
                {
                    _fadeStarted = true;
                    if (SmsFader.Current != null) SmsFader.Current.StartWipe(SmsFader.Wipe.FadeOut, 0f, FadeOutSeconds);
                    _music = _boss.StageMusic != null && IsInstanceValid(_boss.StageMusic) ? _boss.StageMusic : null;
                    if (_music != null) _musicDb0 = _music.VolumeDb;
                }
                if (_t >= SinkSeconds)
                {
                    _mario.SuppressForIntro();                                                           // gone under: nothing of him ticks
                    Next(Phase.Fade);
                    EmitSignal(SignalName.Swallowed);
                }
                break;
            }
            case Phase.Fade:
                _sinkAmt = Mathf.Max(0f, 1f - _t / 0.6f);                                                // the goop settles smooth over the spot
                if ((SmsFader.Current != null && SmsFader.Current.IsFullyFadedOut) || _t >= FadeOutSeconds + 0.3f) Load();
                break;
        }
        if (_fadeStarted && _music != null && IsInstanceValid(_music)) _music.VolumeDb = Mathf.Max(-60f, _music.VolumeDb - 45f * dt / Mathf.Max(0.1f, FadeOutSeconds));
    }

    private void Next(Phase p)
    {
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: {State} -> {p} at {_sinceBegin:F2} s (the rim {RadiusNow:F1} m)");
        State = p; _t = 0f;
    }

    /// <summary>The goop has him: his controls are held, nothing can hurt him, he is stood where he is facing the room, the show's camera cuts in.</summary>
    private void Catch()
    {
        CaughtAfter = _sinceBegin;
        Vector3 mp = _mario.GlobalPosition; mp.Y = _floorY;
        CaughtAt = mp;
        Vector2 room = new(GlobalPosition.X, GlobalPosition.Z), off = Flat(mp) - room;
        float reach = Mathf.Max(0f, _roomR - WallMargin);
        Vector2 sink = off.Length() > reach ? room + off.Normalized() * reach : Flat(mp);
        SinkAt = new Vector3(sink.X, _floorY, sink.Y);
        Dragged = Flat(mp).DistanceTo(sink);
        Vector2 toRoom = room - sink;
        Vector3 face = toRoom.Length() > 2f ? new Vector3(toRoom.X, 0f, toRoom.Y).Normalized() : Flat3(_mario.SmsFacingDir());
        _camDir = face; _side = new Vector3(-face.Z, 0f, face.X);
        _from = mp;
        _marioLayer = _mario.CollisionLayer; _marioMask = _mario.CollisionMask; _marioHeld = true;
        _mario.SmsPutOnMark(mp, face);
        _mario.CameraLocked = true; _mario.SmsDemoUntouchable = true;
        _mario.CollisionLayer = 0; _mario.CollisionMask = 0;          // the show carries him from here: down into the goop
        _struggleClipT = 0f;
        if (_mario.SmsPlayDemoClip(StruggleClip)) _mario.SmsDemoOwnFeet = true;
        var sound = _mario.GetNodeOrNull<SmsMarioSound>("SmsSound");
        if (CaughtVoice)
        {
            sound?.OnTaken();
            Input.StartJoyVibration(0, 0.3f, 0.6f, 0.4f);
        }
        if (!string.IsNullOrEmpty(SinkSe)) sound?.PlaySe(SinkSe);
        _gameCam = GetViewport().GetCamera3D();
        _cam = new Camera3D { Name = "SwallowCamera", Fov = CutsceneFov };
        (GetTree().CurrentScene ?? GetParent()).AddChild(_cam);
        Next(Phase.Struggle);
        PlaceCam(); _cam.Current = true;
        EmitSignal(SignalName.Caught);
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: CAUGHT {CaughtAfter:F2} s after the puddle stirred, at {mp} ({off.Length():F1} m from the room's middle); he sinks at {SinkAt} ({Dragged:F2} m to drag him)");
    }

    /// <summary>The struggle's clip goes round for as long as he is held (it is the game's loop: its last pose is its first).</summary>
    private void StruggleLoop(float dt)
    {
        float len = _mario.SmsClipLength(StruggleClip);
        if (len <= 0f) return;
        _struggleClipT += dt;
        if (_struggleClipT >= len - 0.02f) { _struggleClipT = 0f; if (_mario.SmsPlayDemoClip(StruggleClip)) _mario.SmsDemoOwnFeet = true; }
    }

    /// <summary>The room's fixed piranhas go under the floor (their own duck, as when a drop of water hits them): none shoots through the show.</summary>
    private void DuckPiranhas()
    {
        foreach (var p in _piranhas) if (IsInstanceValid(p) && p.IsInsideTree()) p.SmsSprayedByWater(p.GlobalPosition);
    }

    private void Load()
    {
        State = Phase.Loading;
        string dest = string.IsNullOrEmpty(CaveScene) ? DefaultCave : CaveScene;
        if (!ResourceLoader.Exists(dest))
        {
            GD.PushError($"[SMS swallow] {GetPath()}: the cave scene {dest} does not exist -- he is given back");
            GiveBack();
            return;
        }
        if (GameData.Instance != null) { GameData.Instance.SwallowedFrom = GetTree().CurrentScene?.SceneFilePath; GameData.Instance.FadeInFrom = null; }
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: swallowed -- loading {dest}");
        EmitSignal(SignalName.Loading, dest);
        GetTree().ChangeSceneToFile(dest);
    }
    /// <summary>The fail-safe (no cave to load): Mario back on the floor where he sank, his own again, the screen back.</summary>
    private void GiveBack()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        if (_marioHeld) { _mario.CollisionLayer = _marioLayer; _mario.CollisionMask = _marioMask; _marioHeld = false; }
        _mario.RevealFromIntro(new Transform3D(Basis.LookingAt(-_camDir, Vector3.Up), SinkAt + Vector3.Up * 0.2f));
        _mario.SmsEndDemoClip(); _mario.CameraLocked = false; _mario.SmsDemoUntouchable = false;
        if (_gameCam != null && IsInstanceValid(_gameCam)) _gameCam.Current = true;
        if (_cam != null && IsInstanceValid(_cam)) { _cam.QueueFree(); _cam = null; }
        if (SmsFader.Current != null) SmsFader.Current.FadeIn(0.4f);
        if (_music != null && IsInstanceValid(_music)) _music.VolumeDb = _musicDb0;
    }

    // ------------------------------------------------------------------------------------------------------------------ what is drawn (every frame)
    public override void _Process(double delta)
    {
        if (State == Phase.Idle) return;
        if (_sheetMat != null)
        {
            _sheetMat.SetShaderParameter("radius", RadiusNow);
            _sheetMat.SetShaderParameter("lobe", _lobeNow);
            _sheetMat.SetShaderParameter("lobe_dir", _lobeDir);
            _sheetMat.SetShaderParameter("time_s", _sinceBegin);
            _sheetMat.SetShaderParameter("sink_at", new Vector2(SinkAt.X - _centre.X, SinkAt.Z - _centre.Y));
            _sheetMat.SetShaderParameter("sink_amt", State >= Phase.Struggle ? _sinkAmt : 0f);
        }
        if (_cam != null && IsInstanceValid(_cam)) PlaceCam();
    }

    /// <summary>The show's camera. Struggle: low on the room's side of him, pushing in. Sink: it rises a little and looks down at the goop closing over him.</summary>
    private void PlaceCam()
    {
        Vector3 m = SinkAt, up = Vector3.Up;
        Vector3 a0 = m + _camDir * 4.6f + _side * 1.5f + up * 1.7f, a1 = m + _camDir * 3.8f + _side * 1.2f + up * 1.4f, aimA = m + up * 0.7f;
        Vector3 b = m + _camDir * 4.4f + _side * 0.8f + up * 3.4f, aimB = m + up * -0.2f;
        Vector3 eye, aim;
        switch (State)
        {
            case Phase.Struggle: { float k = Smooth(_t / Mathf.Max(0.05f, StruggleSeconds)); eye = a0.Lerp(a1, k); aim = aimA; break; }
            case Phase.Sink: { float k = Smooth(_t / Mathf.Max(0.05f, SinkSeconds)); eye = a1.Lerp(b, k); aim = aimA.Lerp(aimB, k); break; }
            default: eye = b; aim = aimB; break;
        }
        _cam.GlobalPosition = eye;
        _cam.LookAt(aim, Vector3.Up);
        if (!_cam.Current) _cam.Current = true;
    }

    // ------------------------------------------------------------------------------------------------------------------ the sheet, built here
    private void BuildSheet()
    {
        var shader = GD.Load<Shader>("res://assets/Sms/Enemy/BossPakkun/PeteySwallowGoop.gdshader");
        _sheetMat = new ShaderMaterial { Shader = shader };
        const string tex = "res://models/Eniemes/BossPakkun/B_RAK_choco2.png";
        if (ResourceLoader.Exists(tex)) _sheetMat.SetShaderParameter("goop", WithMipmaps(GD.Load<Texture2D>(tex)));
        _sheetMat.SetShaderParameter("tile", GoopTile); _sheetMat.SetShaderParameter("lobe_sharp", LobeSharp);
        _sheetMat.SetShaderParameter("swirl_twist", SwirlTwist); _sheetMat.SetShaderParameter("swirl_reach", SwirlReach);
        float size = 2f * (_roomR + Mathf.Abs(_centre.X - GlobalPosition.X) + Mathf.Abs(_centre.Y - GlobalPosition.Z) + 3f);
        _sheet = new MeshInstance3D { Name = "Goop", Mesh = new PlaneMesh { Size = new Vector2(size, size) }, MaterialOverride = _sheetMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(_sheet);
        _sheet.GlobalPosition = new Vector3(_centre.X, _floorY + GoopLift, _centre.Y);
        _sheet.GlobalRotation = Vector3.Zero;
    }

    /// <summary>The goop's texture with smaller copies of itself (mipmaps), made here. The sheet lies over the whole floor and its far part is seen at a low
    /// angle: without them it glitters there as the camera moves. Whether the IMPORTED texture has them differs from computer to computer (the editor
    /// switches a texture's import over when it first draws it in 3D, and that change is not in the repository), so the sheet does not rely on it.
    /// The texture as it is when it cannot be read (the headless renderer keeps no picture).</summary>
    private Texture2D WithMipmaps(Texture2D texture)
    {
        Image img = texture?.GetImage();
        if (img == null || img.IsEmpty()) return texture;
        if (img.IsCompressed() && img.Decompress() != Error.Ok) return texture;
        if (img.GenerateMipmaps() != Error.Ok) return texture;
        GoopMipmaps = img.GetMipmapCount();
        return ImageTexture.CreateFromImage(img);
    }
    /// <summary>The smaller copies the sheet's texture was given (0 = it is drawn as imported).</summary>
    public int GoopMipmaps { get; private set; }

    // ------------------------------------------------------------------------------------------------------------------ small things
    /// <summary>The rim toward a point (metres from the sheet's middle), the lobe counted, its wander not.</summary>
    public float RimToward(Vector3 point)
    {
        Vector2 d = Flat(point) - _centre;
        float toward = d.Length() > 1e-3f ? Mathf.Max(0f, d.Normalized().Dot(_lobeDir)) : 1f;
        return RadiusNow + _lobeNow * Mathf.Pow(toward, LobeSharp);
    }
    private static Vector2 Flat(Vector3 p) => new(p.X, p.Z);
    private static Vector3 Flat3(Vector3 d) { d.Y = 0f; return d.LengthSquared() > 1e-6f ? d.Normalized() : Vector3.Forward; }
    private static float Smooth(float k) { k = Mathf.Clamp(k, 0f, 1f); return k * k * (3f - 2f * k); }
    private static float Ease(float k) { k = Mathf.Clamp(k, 0f, 1f); return 1f - (1f - k) * (1f - k); }
}
