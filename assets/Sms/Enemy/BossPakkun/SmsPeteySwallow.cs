using Godot;
using System;

/// <summary>
/// SMS 346: THE SWALLOW -- the way out of Petey Piranha's room into his CAVE, the remade fight's second half (Jaysonn: "when petey melts when he goes flat
/// instead of it dissapearing it can reach out to mario/enitre floor and swallows mario. (this would play a cutscene of him getting swollowed)"). NOT the game's:
/// the game dries the melt's puddle and makes its Shine. Petey's SwallowEnding knob sends <see cref="Begin"/> here instead, when the puddle lies at its widest
/// (SmsBossPakkun.BeginSwallow, the end clip held on that frame). Place this node on the room's floor at its middle. What follows, in order:
///   STIR      goop wells up out of the puddle's middle and covers it (the sheet: PeteySwallowGoop.gdshader on the melt's own texture); his voice (WellSe).
///   REACH     the sheet runs out over the floor (ReachSe), faster and faster, a lobe of it leading toward Mario. He is still the player's: he can run, and it takes
///             him anyway -- the rim outruns his sprint and the room is closed. He is CAUGHT when he stands on the floor inside the rim (a jump or a hover
///             only puts it off: it waits under him).
///   STRUGGLE  his controls are held (CameraLocked) and nothing can hurt him (SmsDemoUntouchable); the show's camera cuts in on the room's side of him; he
///             yelps (CaughtVoice), is stuck to the ankles and flails (the game's own sinking clip, StruggleClip), sinking a little. Near the wall he is
///             dragged in to where the mouth has room (WallMargin). The sheet goes on to cover the whole floor meanwhile.
///   OPEN      the goop under him opens as PETEY'S MOUTH: a ring of his striped lips comes up round him with its teeth, his throat inside it -- built here
///             out of his own skin (the lips' band, the mouth's inside and the teeth's cream are parts of his texture). The lips and teeth wear his own
///             material (SmsBossPakkun.SkinMaterial), so they are lit as he was; the throat is drawn unlit, darkening to its middle: a pit in any light.
///             The camera climbs to look down into it.
///   HANG      a beat with the mouth open under him.
///   DROP      he drops down the throat, arms up (DropClip), with his long fall's cry.
///   SHUT      the lips snap shut over him (SnapSe; a shake, a rumble).
///   GULP      the shut mouth swells twice (GulpSe, then BelchSe).
///   SINK      it sinks back into the goop; the screen fades to black (FadeOutSeconds), the room's music with it.
///   then CaveScene is loaded (GameData.SwallowedFrom keeps this room's scene path): SmsPeteyCaveIntro drops him through the cave's roof.
/// The room's fixed piranhas are sent under the floor for the show (their own duck, as when sprayed) so none of them shoots across the picture.
/// Readouts for the drives: StateNow, Begun, RadiusNow, RimToward(point), CaughtAfter, CaughtAt, MouthAt, MouthRadiusNow, TeethNow, MarioDepth, Dragged, IsLoading,
/// RoomRadiusNow, GoopMipmaps.
/// </summary>
public partial class SmsPeteySwallow : Node3D
{
    [Export] public bool Enabled = true;
    /// <summary>Petey's cave (a scene path; empty = res://assets/Sms/Enemy/BossPakkun/PeteyCave.tscn).</summary>
    [Export(PropertyHint.File, "*.tscn")] public string CaveScene = "";
    /// <summary>The room: its floor's radius about this node -- 0 = MEASURED when the swallow begins (16 rays out from this node, 1.2 m up, on Mario's own
    /// mask; the middle one of them, so a thing standing in the room does not shorten it: the windmill's inside is 25.5 m, 1900 u). And how far inside the
    /// wall the mouth's middle stays.</summary>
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

    [ExportGroup("The mouth")]
    /// <summary>The lips' ring (its middle line's radius) and the lips' thickness (the tube's radius), metres; the teeth round it.</summary>
    [Export] public float MouthRadius = 2.15f, LipRadius = 0.5f;
    /// <summary>The lips lie face up to the room's sun, where his own stand upright under it: their sun is dimmed to this share (on a copy of his material),
    /// so they come out his green and not a brighter one.</summary>
    [Export(PropertyHint.Range, "0.3,1,0.05")] public float LipLight = 0.75f;
    [Export(PropertyHint.Range, "6,30,1")] public int Teeth = 14;
    [Export] public float ToothLength = 0.62f, ToothWidth = 0.21f;
    /// <summary>How deep in the goop he stands while he struggles (metres).</summary>
    [Export] public float StruggleSink = 0.28f;
    /// <summary>The fall down the throat (m/s2): the game's own is slower than a gulp wants.</summary>
    [Export] public float DropGravity = 24f;

    [ExportGroup("The show's timing (seconds)")]
    [Export] public float StruggleSeconds = 1.3f, OpenSeconds = 0.6f, HangSeconds = 0.4f, DropSeconds = 0.75f, ShutSeconds = 0.16f, GulpSeconds = 1.0f, SinkSeconds = 0.7f, FadeOutSeconds = 0.7f;
    [Export] public float CutsceneFov = 50f;

    [ExportGroup("Mario's clips, the voices (empty = none)")]
    /// <summary>The game's own: ma_sinking (he flails, stuck) and ma_sink_down (his arms go up as he goes under).</summary>
    [Export] public string StruggleClip = "ma_sinking", DropClip = "ma_sink_down";
    /// <summary>Petey's, through his own sound node: the voice of his vomit welling up; his bite's swing; his gulp and what follows it in the game's tumble.</summary>
    [Export] public string WellSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", SnapSe = "MSD_SE_BS_BSPAKU_SWING", GulpSe = "MSD_SE_BS_BSPAKU_SWALLOW", BelchSe = "MSD_SE_BS_BSPAKU_DRUNK";
    /// <summary>The surge as the sheet leaves the puddle: his goop landing on the ground.</summary>
    [Export] public string ReachSe = "MSD_SE_BS_BSPAKU_POLLUT_GND";
    /// <summary>Mario's own yelp as it has him (his voice when an enemy takes hold of him), and the pad's shudder with it.</summary>
    [Export] public bool CaughtVoice = true;
    [ExportGroup("")]
    [Export] public bool DebugPrint;

    [Signal] public delegate void CaughtEventHandler();
    [Signal] public delegate void SwallowedEventHandler();
    [Signal] public delegate void LoadingEventHandler(string scene);

    public const string DefaultCave = "res://assets/Sms/Enemy/BossPakkun/PeteyCave.tscn";
    public const string BuildMarker = "SMS346_PETEY_SWALLOW";
    public enum Phase { Idle, Stir, Reach, Struggle, Open, Hang, Drop, Shut, Gulp, Sink, Fade, Loading }
    public Phase State { get; private set; } = Phase.Idle;
    public string StateNow => State.ToString();
    public bool Begun => State != Phase.Idle;
    public bool IsLoading => State == Phase.Loading;
    /// <summary>The sheet's rim (metres from its middle, the lobe aside); seconds from Begin to the catch (-1 = not yet); where he was caught and where the mouth is.</summary>
    public float RadiusNow { get; private set; }
    public float CaughtAfter { get; private set; } = -1f;
    public Vector3 CaughtAt { get; private set; }
    public Vector3 MouthAt { get; private set; }
    /// <summary>The lips' ring now (0 = no mouth), the teeth's size (0..1), his feet under the floor (metres), how far the goop dragged him to the mouth.</summary>
    public float MouthRadiusNow { get; private set; }
    public float TeethNow { get; private set; }
    public float MarioDepth => _mario != null && IsInstanceValid(_mario) ? _floorY - _mario.GlobalPosition.Y : 0f;
    public float Dragged { get; private set; }
    public Camera3D CutsceneCamera => _cam;

    private SmsBossPakkun _boss; private Mario _mario; private SmsActorSound _snd;
    private float _t, _reachT, _sinceBegin, _floorY, _roomR = 12f, _lobeNow, _lipLift, _lipR, _throatR, _shake, _musicDb0; private Vector2 _centre, _lobeDir = new(0f, 1f);
    private Vector3 _from, _camDir, _side; private bool _belched, _fadeStarted; private float _duckIn;
    private readonly System.Collections.Generic.List<SmsStayPakkun> _piranhas = new();
    /// <summary>The fail-safe of the reach: this long into it (the room is covered long before) he is taken wherever he stands -- on something over the floor.</summary>
    private const float LateCatchSeconds = 8f;
    private uint _marioLayer, _marioMask; private bool _marioHeld;
    private MeshInstance3D _sheet, _lips, _teeth, _throat; private ShaderMaterial _sheetMat; private Node3D _mouth; private ArrayMesh _lipMesh, _toothMesh, _throatMesh;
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
                Vector3 at = _from.Lerp(MouthAt, k); at.Y = _floorY - StruggleSink * k;
                _mario.SmsCarryTo(at);
                StruggleLoop(dt);
                if (_t >= StruggleSeconds) { Next(Phase.Open); _snd?.Play(SnapSe, -4f, 0.8f); }
                break;
            }
            case Phase.Open:
            {
                float k = Mathf.Clamp(_t / Mathf.Max(0.05f, OpenSeconds), 0f, 1f);
                _lipR = Mathf.Lerp(0.55f, MouthRadius, BackOut(k)); _lipLift = Mathf.Lerp(-LipRadius * 1.2f, LipRadius * 0.3f, Smooth(k * 2.2f)); TeethNow = Smooth((k - 0.35f) / 0.55f);
                Hold(); StruggleLoop(dt);
                if (_t >= OpenSeconds) Next(Phase.Hang);
                break;
            }
            case Phase.Hang:
                _lipR = MouthRadius * (1f + 0.025f * Mathf.Sin(_t * 14f)); _lipLift = LipRadius * 0.3f; TeethNow = 1f;
                Hold(); StruggleLoop(dt);
                if (_t >= HangSeconds)
                {
                    Next(Phase.Drop);
                    float len = _mario.SmsClipLength(DropClip);
                    if (len > 0f && _mario.SmsPlayDemoClip(DropClip, len / Mathf.Max(0.1f, DropSeconds * 0.7f))) _mario.SmsDemoOwnFeet = true;
                    if (_mario.FallCry != null && _mario.FallCry.Stream != null) _mario.FallCry.Play();
                }
                break;
            case Phase.Drop:
            {
                _lipR = MouthRadius; TeethNow = 1f;
                Vector3 at = MouthAt; at.Y = _floorY - StruggleSink - 0.5f * DropGravity * _t * _t;
                _mario.SmsCarryTo(at);
                if (_t >= DropSeconds)
                {
                    _mario.SuppressForIntro();                                                           // down the throat: gone, and nothing of him ticks
                    Next(Phase.Shut); _snd?.Play(SnapSe);
                    EmitSignal(SignalName.Swallowed);
                }
                break;
            }
            case Phase.Shut:
            {
                float k = Mathf.Clamp(_t / Mathf.Max(0.02f, ShutSeconds), 0f, 1f);
                _lipR = Mathf.Lerp(MouthRadius, LipRadius * 0.78f, k * k * k); TeethNow = 1f - k;
                if (_t >= ShutSeconds)
                {
                    Next(Phase.Gulp); _shake = 1f; _snd?.Play(GulpSe);
                    Input.StartJoyVibration(0, 0.5f, 0.9f, 0.3f);
                }
                break;
            }
            case Phase.Gulp:
                _lipR = LipRadius * 0.78f; TeethNow = 0f;
                if (!_belched && _t >= GulpSeconds * 0.62f) { _belched = true; _snd?.Play(BelchSe); }
                if (_t >= GulpSeconds) Next(Phase.Sink);
                break;
            case Phase.Sink:
                _lipLift = Mathf.Lerp(LipRadius * 0.3f, -LipRadius * 2.6f, Smooth(_t / Mathf.Max(0.05f, SinkSeconds)));
                if (!_fadeStarted && _t >= SinkSeconds * 0.3f)
                {
                    _fadeStarted = true;
                    if (SmsFader.Current != null) SmsFader.Current.StartWipe(SmsFader.Wipe.FadeOut, 0f, FadeOutSeconds);
                    _music = _boss.StageMusic != null && IsInstanceValid(_boss.StageMusic) ? _boss.StageMusic : null;
                    if (_music != null) _musicDb0 = _music.VolumeDb;
                }
                if (_t >= SinkSeconds) Next(Phase.Fade);
                break;
            case Phase.Fade:
                if ((SmsFader.Current != null && SmsFader.Current.IsFullyFadedOut) || _t >= FadeOutSeconds + 0.3f) Load();
                break;
        }
        if (_fadeStarted && _music != null && IsInstanceValid(_music)) _music.VolumeDb = Mathf.Max(-60f, _music.VolumeDb - 45f * dt / Mathf.Max(0.1f, FadeOutSeconds));
        MouthRadiusNow = State >= Phase.Open && State <= Phase.Sink ? _lipR : 0f;
        _throatR = State >= Phase.Open && State <= Phase.Shut ? Mathf.Max(0f, _lipR - LipRadius * 0.45f) : 0f;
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
        Vector2 mouth = off.Length() > reach ? room + off.Normalized() * reach : Flat(mp);
        MouthAt = new Vector3(mouth.X, _floorY, mouth.Y);
        Dragged = Flat(mp).DistanceTo(mouth);
        Vector2 toRoom = room - mouth;
        Vector3 face = toRoom.Length() > 2f ? new Vector3(toRoom.X, 0f, toRoom.Y).Normalized() : Flat3(_mario.SmsFacingDir());
        _camDir = face; _side = new Vector3(-face.Z, 0f, face.X);
        _from = mp;
        _marioLayer = _mario.CollisionLayer; _marioMask = _mario.CollisionMask; _marioHeld = true;
        _mario.SmsPutOnMark(mp, face);
        _mario.CameraLocked = true; _mario.SmsDemoUntouchable = true;
        _mario.CollisionLayer = 0; _mario.CollisionMask = 0;          // the show carries him from here: into the goop, down the throat
        _struggleClipT = 0f;
        if (_mario.SmsPlayDemoClip(StruggleClip)) _mario.SmsDemoOwnFeet = true;
        if (CaughtVoice)
        {
            _mario.GetNodeOrNull<SmsMarioSound>("SmsSound")?.OnTaken();
            Input.StartJoyVibration(0, 0.3f, 0.6f, 0.4f);
        }
        BuildMouth();
        _gameCam = GetViewport().GetCamera3D();
        _cam = new Camera3D { Name = "SwallowCamera", Fov = CutsceneFov };
        (GetTree().CurrentScene ?? GetParent()).AddChild(_cam);
        Next(Phase.Struggle);
        PlaceCam(); _cam.Current = true;
        EmitSignal(SignalName.Caught);
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: CAUGHT {CaughtAfter:F2} s after the puddle stirred, at {mp} ({off.Length():F1} m from the room's middle); the mouth at {MouthAt} ({Dragged:F2} m to drag him)");
    }

    /// <summary>He stays where the mouth is, at the depth he sank to.</summary>
    private void Hold() { Vector3 at = MouthAt; at.Y = _floorY - StruggleSink; _mario.SmsCarryTo(at); }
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
    /// <summary>The fail-safe (no cave to load): Mario back on the floor where the mouth was, his own again, the screen back.</summary>
    private void GiveBack()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        if (_marioHeld) { _mario.CollisionLayer = _marioLayer; _mario.CollisionMask = _marioMask; _marioHeld = false; }
        _mario.RevealFromIntro(new Transform3D(Basis.LookingAt(-_camDir, Vector3.Up), MouthAt + Vector3.Up * 0.2f));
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
            bool hole = State >= Phase.Open && State <= Phase.Sink;
            _sheetMat.SetShaderParameter("hole", new Vector2(MouthAt.X - _centre.X, MouthAt.Z - _centre.Y));
            _sheetMat.SetShaderParameter("hole_radius", hole ? (State == Phase.Sink ? Mathf.Lerp(_lipR + LipRadius * 0.2f, 0f, Smooth(_t / Mathf.Max(0.05f, SinkSeconds))) : _lipR + LipRadius * 0.2f) : 0f);
        }
        if (_mouth != null)
        {
            bool shown = State >= Phase.Open && State <= Phase.Sink;
            _mouth.Visible = shown;
            if (shown) ShapeMouth();
        }
        if (_cam != null && IsInstanceValid(_cam)) PlaceCam();
        if (_shake > 0f) _shake = Mathf.Max(0f, _shake - (float)delta / 0.4f);
    }

    /// <summary>The show's camera. Struggle: low on the room's side of him, pushing in. Open: it climbs to look down into the mouth. From there a slow push;
    /// the snap shakes it.</summary>
    private void PlaceCam()
    {
        Vector3 m = MouthAt, up = Vector3.Up;
        Vector3 a0 = m + _camDir * 4.6f + _side * 1.5f + up * 1.7f, a1 = m + _camDir * 3.8f + _side * 1.2f + up * 1.6f, aimA = m + up * 0.95f;
        Vector3 b = m + _camDir * 5.2f + _side * 0.8f + up * 6.8f, c = m + _camDir * 4.5f + _side * 0.6f + up * 6.1f, aimB = m + up * 0.2f;
        Vector3 eye, aim;
        switch (State)
        {
            case Phase.Struggle: { float k = Smooth(_t / Mathf.Max(0.05f, StruggleSeconds)); eye = a0.Lerp(a1, k); aim = aimA; break; }
            case Phase.Open: { float k = Smooth(_t / Mathf.Max(0.05f, OpenSeconds)); eye = a1.Lerp(b, k); aim = aimA.Lerp(aimB, k); break; }
            case Phase.Hang: case Phase.Drop:
            {
                float k = Mathf.Clamp(((State == Phase.Drop ? HangSeconds : 0f) + _t) / Mathf.Max(0.05f, HangSeconds + DropSeconds), 0f, 1f);
                eye = b.Lerp(c, Smooth(k)); aim = aimB; break;
            }
            default: eye = c; aim = aimB; break;
        }
        if (_shake > 0f)
        {
            float s = _shake * _shake * 0.22f, tt = _sinceBegin * 55f;
            eye += new Vector3(Mathf.Sin(tt) * s, Mathf.Sin(tt * 1.31f + 1.7f) * s * 0.8f, Mathf.Cos(tt * 0.83f) * s);
        }
        _cam.GlobalPosition = eye;
        _cam.LookAt(aim, Vector3.Up);
        if (!_cam.Current) _cam.Current = true;
    }

    // ------------------------------------------------------------------------------------------------------------------ the sheet and the mouth, built here
    private void BuildSheet()
    {
        var shader = GD.Load<Shader>("res://assets/Sms/Enemy/BossPakkun/PeteySwallowGoop.gdshader");
        _sheetMat = new ShaderMaterial { Shader = shader };
        const string tex = "res://models/Eniemes/BossPakkun/B_RAK_choco2.png";
        if (ResourceLoader.Exists(tex)) _sheetMat.SetShaderParameter("goop", WithMipmaps(GD.Load<Texture2D>(tex)));
        _sheetMat.SetShaderParameter("tile", GoopTile); _sheetMat.SetShaderParameter("lobe_sharp", LobeSharp);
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

    private const int LipAround = 48, LipTube = 12, ThroatAround = 32;
    // his texture (pakkun_3.png, 256 x 128): the lips' striped green band, the mouth's inside with its uvula, the teeth's cream
    private static readonly Vector2 LipUv0 = new(0.51f, 0.70f), LipUv1 = new(0.99f, 0.98f), ThroatUv = new(0.318f, 0.78f), ThroatUvR = new(0.15f, 0.19f), ToothUv = new(0.06f, 0.93f);
    private const float LipStripePasses = 4f;   // times the band's nine stripes go round the ring

    private void BuildMouth()
    {
        Material body = _boss.SkinMaterial("_body") ?? (ResourceLoader.Exists("res://assets/Sms/Enemy/BossPakkun/PeteyBody.tres") ? GD.Load<Material>("res://assets/Sms/Enemy/BossPakkun/PeteyBody.tres") : null);
        Material inside = _boss.SkinMaterial("_kuti") ?? body;
        if (body is ShaderMaterial toon && LipLight < 0.999f)
        {
            var copy = (ShaderMaterial)toon.Duplicate();
            Variant sun = toon.GetShaderParameter("sun_color");
            copy.SetShaderParameter("sun_color", (sun.VariantType == Variant.Type.Vector3 ? sun.AsVector3() : Vector3.One) * LipLight);
            body = copy;
        }
        _mouth = new Node3D { Name = "Mouth", Visible = false };
        AddChild(_mouth);
        _mouth.GlobalPosition = MouthAt; _mouth.GlobalRotation = Vector3.Zero;
        _lipMesh = new ArrayMesh(); _toothMesh = new ArrayMesh(); _throatMesh = new ArrayMesh();
        // the throat: his mouth's inside off his texture, drawn UNLIT and darkening to its middle (the mesh's colours) -- a pit whatever the room's light is
        // (his own mouth material is lit: under the lit room's dusk it came out flat black, in the plain room red)
        const string skin = "res://models/Eniemes/BossPakkun/pakkun_3.png";
        if (ResourceLoader.Exists(skin))
            inside = new StandardMaterial3D { ResourceName = "346: the swallow's throat", ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, AlbedoTexture = GD.Load<Texture2D>(skin),
                VertexColorUseAsAlbedo = true, CullMode = BaseMaterial3D.CullModeEnum.Disabled };
        _lips = new MeshInstance3D { Name = "Lips", Mesh = _lipMesh, MaterialOverride = body };
        _teeth = new MeshInstance3D { Name = "Teeth", Mesh = _toothMesh, MaterialOverride = body };
        _throat = new MeshInstance3D { Name = "Throat", Mesh = _throatMesh, MaterialOverride = inside, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        _mouth.AddChild(_throat); _mouth.AddChild(_lips); _mouth.AddChild(_teeth);
        _lipR = 0.55f; _lipLift = -LipRadius * 1.2f; TeethNow = 0f;
        if (DebugPrint) GD.Print($"[SMS swallow] {Name}: the mouth is built at {MouthAt} -- lips and teeth in {(body != null ? Short(body.ResourceName) + " (" + body.GetClass() + ")" : "NO material")}, the throat in {(inside != null ? Short(inside.ResourceName) + " (" + inside.GetClass() + ")" : "NO material")}");
    }

    /// <summary>The mouth's three meshes for this frame: the lips' ring (a tube _lipR out, LipRadius thick, _lipLift up), the teeth on its inner side, the throat.</summary>
    private void ShapeMouth()
    {
        float R = Mathf.Max(0.05f, _lipR), r = LipRadius * (State == Phase.Gulp ? 1f + 0.16f * GulpSwell(_t) : State == Phase.Shut ? Mathf.Lerp(1f, 1.12f, Mathf.Clamp(_t / Mathf.Max(0.02f, ShutSeconds), 0f, 1f)) : 1f);
        // ---- the lips (shut, they press flat together: a low mound, not a ball)
        float flat = State == Phase.Shut ? Mathf.Lerp(0.9f, 0.58f, Mathf.Clamp(_t / Mathf.Max(0.02f, ShutSeconds), 0f, 1f)) : State > Phase.Shut ? 0.58f : 0.9f;
        int cols = LipAround + 1, rows = LipTube + 1;
        var v = new Vector3[cols * rows]; var nrm = new Vector3[cols * rows]; var uv = new Vector2[cols * rows]; var idx = new int[LipAround * LipTube * 6];
        for (int i = 0; i < cols; i++)
        {
            float th = Mathf.Tau * i / LipAround; Vector3 ring = new(Mathf.Cos(th), 0f, Mathf.Sin(th));
            float u = Mathf.Lerp(LipUv0.X, LipUv1.X, Tri(LipStripePasses * 0.5f * i / LipAround));
            for (int j = 0; j < rows; j++)
            {
                float ph = Mathf.Tau * j / LipTube; float cp = Mathf.Cos(ph), sp = Mathf.Sin(ph);
                int k = i * rows + j;
                v[k] = ring * (R + r * cp) + Vector3.Up * (_lipLift + r * flat * sp);
                nrm[k] = (ring * cp + Vector3.Up * sp).Normalized();
                uv[k] = new Vector2(u, Mathf.Lerp(LipUv0.Y, LipUv1.Y, Tri((float)j / LipTube)));
            }
        }
        int q = 0;
        for (int i = 0; i < LipAround; i++)
            for (int j = 0; j < LipTube; j++)
            {
                int a = i * rows + j, b = (i + 1) * rows + j, c = (i + 1) * rows + j + 1, d = i * rows + j + 1;
                idx[q++] = a; idx[q++] = d; idx[q++] = c; idx[q++] = a; idx[q++] = c; idx[q++] = b;
            }
        Surface(_lipMesh, v, nrm, uv, idx);
        // ---- the teeth: cones on the lips' inner upper side, leaning in over the throat
        float ts = TeethNow * Mathf.Clamp((R - LipRadius) / (MouthRadius * 0.5f), 0f, 1f);
        const int sides = 6;
        int n = Math.Max(0, Teeth);
        var tv = new Vector3[n * (sides + 1)]; var tn = new Vector3[n * (sides + 1)]; var tu = new Vector2[n * (sides + 1)]; var ti = new int[n * sides * 3];
        for (int t = 0; t < n; t++)
        {
            float th = Mathf.Tau * (t + 0.5f) / n; Vector3 ring = new(Mathf.Cos(th), 0f, Mathf.Sin(th)), tang = new(-ring.Z, 0f, ring.X);
            Vector3 root = ring * (R - r * 0.62f) + Vector3.Up * (_lipLift + r * 0.62f);
            Vector3 axis = (-ring * 0.72f + Vector3.Up * 0.69f).Normalized(), across = tang, other = axis.Cross(across).Normalized();
            int b0 = t * (sides + 1);
            for (int s = 0; s < sides; s++)
            {
                float a = Mathf.Tau * s / sides; Vector3 rad = across * Mathf.Cos(a) + other * Mathf.Sin(a);
                tv[b0 + s] = root + rad * ToothWidth * ts; tn[b0 + s] = (rad + axis * 0.35f).Normalized(); tu[b0 + s] = ToothUv;
                ti[(t * sides + s) * 3] = b0 + s; ti[(t * sides + s) * 3 + 1] = b0 + sides; ti[(t * sides + s) * 3 + 2] = b0 + (s + 1) % sides;
            }
            tv[b0 + sides] = root + axis * ToothLength * ts; tn[b0 + sides] = axis; tu[b0 + sides] = ToothUv;
        }
        Surface(_toothMesh, tv, tn, tu, ti);
        _teeth.Visible = ts > 0.01f && n > 0;
        // ---- the throat: his mouth's inside, flat, just over the floor
        float tr = _throatR;
        var hv = new Vector3[ThroatAround + 1]; var hn = new Vector3[ThroatAround + 1]; var hu = new Vector2[ThroatAround + 1]; var hc = new Color[ThroatAround + 1]; var hi = new int[ThroatAround * 3];
        hv[0] = Vector3.Up * (GoopLift + 0.02f); hn[0] = Vector3.Up; hu[0] = ThroatUv; hc[0] = ThroatDeep;
        for (int i = 0; i < ThroatAround; i++)
        {
            float th = Mathf.Tau * i / ThroatAround; float cx = Mathf.Cos(th), sz = Mathf.Sin(th);
            hv[i + 1] = new Vector3(cx * tr, GoopLift + 0.02f, sz * tr); hn[i + 1] = Vector3.Up; hu[i + 1] = ThroatUv + new Vector2(cx * ThroatUvR.X, sz * ThroatUvR.Y); hc[i + 1] = ThroatRim;
            hi[i * 3] = 0; hi[i * 3 + 1] = 1 + i; hi[i * 3 + 2] = 1 + (i + 1) % ThroatAround;      // clockwise seen from above: its front is up
        }
        Surface(_throatMesh, hv, hn, hu, hi, hc);
        _throat.Visible = tr > 0.02f;
    }
    /// <summary>The throat's colours over his texture: its rim, and its middle -- nearly black: the way down.</summary>
    private static readonly Color ThroatRim = new(1f, 0.95f, 0.95f), ThroatDeep = new(0.07f, 0.05f, 0.06f);
    private static void Surface(ArrayMesh mesh, Vector3[] v, Vector3[] n, Vector2[] uv, int[] idx, Color[] colours = null)
    {
        mesh.ClearSurfaces();
        if (v.Length == 0 || idx.Length == 0) return;
        var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = v; arrays[(int)Mesh.ArrayType.Normal] = n; arrays[(int)Mesh.ArrayType.TexUV] = uv; arrays[(int)Mesh.ArrayType.Index] = idx;
        if (colours != null) arrays[(int)Mesh.ArrayType.Color] = colours;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
    }

    // ------------------------------------------------------------------------------------------------------------------ small things
    /// <summary>The rim toward a point (metres from the sheet's middle), the lobe counted, its wander not.</summary>
    public float RimToward(Vector3 point)
    {
        Vector2 d = Flat(point) - _centre;
        float toward = d.Length() > 1e-3f ? Mathf.Max(0f, d.Normalized().Dot(_lobeDir)) : 1f;
        return RadiusNow + _lobeNow * Mathf.Pow(toward, LobeSharp);
    }
    private static float GulpSwell(float t) => Mathf.Max(0f, Mathf.Sin(t * 9f)) * Mathf.Exp(-t * 2.2f);   // two swells, the second smaller
    private static string Short(string name) => string.IsNullOrEmpty(name) ? "(unnamed)" : name.Length > 28 ? name[..28] + "..." : name;
    private static Vector2 Flat(Vector3 p) => new(p.X, p.Z);
    private static Vector3 Flat3(Vector3 d) { d.Y = 0f; return d.LengthSquared() > 1e-6f ? d.Normalized() : Vector3.Forward; }
    private static float Smooth(float k) { k = Mathf.Clamp(k, 0f, 1f); return k * k * (3f - 2f * k); }
    private static float Ease(float k) { k = Mathf.Clamp(k, 0f, 1f); return 1f - (1f - k) * (1f - k); }
    private static float BackOut(float k) { k = Mathf.Clamp(k, 0f, 1f) - 1f; const float s = 1.9f; return k * k * ((s + 1f) * k + s) + 1f; }
    private static float Tri(float x) { x -= Mathf.Floor(x); return 1f - Mathf.Abs(2f * x - 1f); }
}
