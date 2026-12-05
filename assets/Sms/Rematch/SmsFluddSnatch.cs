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
/// 294 (Jaysonn: "when the boos take fludd he turns to them reaching out for fludd and then hears king boo and turns around to him ... so when king boo laughs
/// mario turns back around"; "better sounds of the boos taking fludd away"): as the pack lifts off Mario TURNS ROUND to face the Boos (SmsDemoFace: the body
/// is this node's, the reach and the looks the clip's), King Boo's short laugh comes LaughAt into the flight and he turns on round to King Boo's spot before
/// the swarm is gone -- the music's cue stays the look-about's. The sounds: a CHORUS of the Boos' whoops as they come and as they go, FLUDD's clasps
/// rattling under the tug (the GACHA clicks), its nozzle-off hiss with the hat-stolen tear, King Boo's ESCAPE sweep as they lift. The touch at the return
/// chimes (SmsMarioSound.OnGetItem). Readouts for the drives: State, Boos, Carry, PackProp, Item, SeatHiddenAt, TakenClipUsed, LaughPlayed, LaughedAt,
/// TurnK, MarioFacing, SoundsPlayed. Tags [SMS snatch].
/// 295 (Jaysonn: "mario looks so robotic. its the right idea but we need mario to move more naturally ... give mario more character"): Mario's part is
/// ALL IN HIS CLIP now (TakenClip, re-made: he runs on the spot against the tug, stumbles off the tear, hops round to the Boos, jumps after the pack
/// twice, sags, flinches at the laugh and hops round to King Boo's spot) -- this node no longer turns him (TurnToBoos off), the flight is 3.3 s and the
/// laugh 2.25 s in to give him the time, his feet are the clip's while it plays (Mario.SmsDemoOwnFeet), and the fly-off phase lasts until the clip is
/// done even when the flight is set shorter (PhaseLength, FlightLength).
/// </summary>
public partial class SmsFluddSnatch : Node3D
{
    public enum Phase { Idle, Approach, Grab, FlyOff, Done, ReturnCarry, ReturnScatter, ReturnDone, Handover }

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
    [ExportGroup("The carry (293)")]
    /// <summary>293 (Jaysonn: the Boos flying off with it "are not looking like they are carrying him very good or aligned"; "same with the outro"): the pack
    /// hangs UNDER the Boos that hold it, not in the middle of a ring. HolderCount of the swarm GRIP it: they sit on its top edge -- GripUp m over the top (their
    /// undersides on it), GripSide m to either side, the third over the nozzle GripBack m toward the way they fly -- facing the way they fly, nosed down
    /// HolderPitch deg; the rest fly ESCORT, EscortOut m to either side, EscortUp m up and EscortAhead m ahead, bobbing. The pack keeps the upright it had
    /// on his back, leans LeanDeg (at full speed, eased) with its bottom trailing the way a load on a line does, and sways SwayDeg at SwayHz. No tumble, no
    /// orbit. The return's item hangs and is held the same way.</summary>
    [Export(PropertyHint.Range, "1,5,1")] public int HolderCount = 3;
    [Export] public float GripUp = 0.1f, GripSide = 0.55f, GripBack = 0.3f, HolderPitch = 25f;
    /// <summary>The pack's top is the TANK'S top (its nozzle_center bone, where the nozzle sits); the spray nozzle's bell stands NozzleTop m over it, and the Boo on the
    /// nozzle perches on the bell. As worn the tank leans back some 30 deg; once it is off his back it SWINGS to hang straight down from the Boos' grip over
    /// HangSettleSeconds (eased), as a load on a line does.</summary>
    [Export] public float NozzleTop = 0.35f, HangSettleSeconds = 0.6f;
    [Export] public float EscortOut = 1.0f, EscortUp = 0.9f, EscortAhead = 0.3f;
    [Export] public float LeanDeg = 18f, SwayDeg = 6f, SwayHz = 0.9f;
    [ExportGroup("The swarm")]
    /// <summary>Where they come from: this far BEHIND Mario (the way he landed facing), this high (4.5: in the side camera's frame nearly the whole way -- from
    /// 7 m up they dropped into the frame only at the end), spread this much either way; the swoop in takes ApproachSeconds and arcs ApproachArc m up on the way.</summary>
    [Export] public float FromDistance = 8f, FromHeight = 4.5f, FromSpread = 3f, ApproachSeconds = 1.3f, ApproachArc = 1.5f;
    /// <summary>The tug on his back before the pack comes away (TakenClip's own tug beat is 0.45 s: it starts with the tug and jolts at its end).</summary>
    [Export] public float GrabSeconds = 0.45f;
    /// <summary>The flight off with it: to this far behind him and this high (where they fade; 15: up to 20 they climbed out of even the widened frame before the
    /// fade), over this long; the escorts (and the whole carry, half as much) bob BobHeight at BobHz. (292's orbit round the pack and its tumble are gone -- 293:
    /// the Boos HOLD it, see "The carry".) 295: 3.3 s (it was 2.4) -- the time Mario's clip has after the tear (the hop round, two jumps after the pack, the
    /// yearn, the flinch, the scared hop: 3.75 s with the tug). Shorter and the Boos are simply gone sooner: the shot still waits for his clip to end before
    /// it hands over.</summary>
    [Export] public float FlyOffSeconds = 3.3f, AwayDistance = 8f, AwayHeight = 15f, BobHeight = 0.15f, BobHz = 1.5f;
    /// <summary>295: HOW they fly it -- SNATCH, DANGLE, AWAY. The flight's path is 293's; this is its timing. They whip the pack up off his back (SnatchShare of
    /// the way in SnatchSeconds: 0.13 = some 1.8 m up in 0.35 s -- the tank, a metre of it hanging under them, clear of his head before he straightens up and
    /// hops round under it; on 293's slow start it went through his cap), then DANGLE it, drifting up just over him, until DangleSeconds into the flight
    /// (DangleShare of the way by then: 0.25 = 3.4 m up -- his two jumps come up short of it), and then make off with it, faster and faster, to the fade.
    /// The camera cranes out with the distance they have gone, not with the clock, so it stays near him through his jumps. DangleSeconds 0 = 293's single
    /// ease (slow off the mark, then away).</summary>
    [Export(PropertyHint.Range, "0.05,1,0.01")] public float SnatchSeconds = 0.35f;
    [Export(PropertyHint.Range, "0.01,0.5,0.005")] public float SnatchShare = 0.13f;
    [Export(PropertyHint.Range, "0,4,0.05")] public float DangleSeconds = 1.9f;
    [Export(PropertyHint.Range, "0.02,0.9,0.01")] public float DangleShare = 0.25f;
    [ExportGroup("Mario")]
    /// <summary>The clip he plays from the tug (his own AnimationPlayer's; the custom ma_fludd_taken -- edit it in the Animation panel, or re-bake it from
    /// assets/Mario/Anims/ma_fludd_taken.pose.json, which tools/anim/fluddtaken_curves.py generates). 295: the WHOLE performance is this clip, body and
    /// all (it turns him, walks him, jumps him: his feet are its own while it plays, Mario.SmsDemoOwnFeet) -- yanked back, he runs on the spot against the
    /// Boos; the pack tears off and he stumbles forward; the look back over his right shoulder; a hop round to face them; two jumps reaching up after the
    /// pack; up on his toes, one arm still out, and the sag; King Boo's laugh: the flinch, a scared hop spinning on round to King Boo's spot, a low
    /// guard, and up into his idle for the look-about. 3.75 s: the tug's 0.45 and FlyOffSeconds' 3.3; its flinch is at 2.70 s (LaughAt 2.25 into the
    /// flight) -- retime those two with the clip. "" or a missing clip = he just stands.</summary>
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
    /// <summary>293 (Jaysonn: "transition a little better from that scene to the next ... a bit hard cut"): once the swarm is gone this camera GLIDES onto the
    /// intro's look-about camera over this long (where it stands, where it looks, its view), eased, while Mario is already looking about, and hands the picture
    /// over at the end -- the move round from his side to his face. 0 = the cut, as 292 had it.</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float HandoverSeconds = 0.9f;
    [ExportGroup("The sounds")]
    /// <summary>The Boos' arrival and their vanishing (the game's hotel Boo), King Boo's SHORT laugh from nowhere as they fly off with it (his LAUGH2, the mocking
    /// one; his LaughDb) -- his long laugh comes with the look-about after. 294: the arrival and the vanishing are a CHORUS, one call per Boo (as many as the
    /// pool plays, four), AppearStagger s apart and spread ChorusPitchSpread in pitch across them (the hotel Boo's whoop is 0.49 s: five on one beat read as
    /// one Boo); and the laugh comes LaughAt s into the flight -- the cue Mario turns back to -- not at the tear. 295: 2.25 (it was 1.0): after his two
    /// jumps and the sag; his clip's flinch answers it (2.70 s of the clip: LAUGH in fluddtaken_curves.py -- move one, move the other).</summary>
    [Export] public string AppearSe = "MSD_SE_EN_TELESA_APPEAR", GoneSe = "MSD_SE_EN_TELESA_DISAPPEAR", LaughSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    [Export] public bool LaughOn = true;
    [Export(PropertyHint.Range, "0,0.5,0.01")] public float AppearStagger = 0.09f;
    [Export(PropertyHint.Range, "0,0.3,0.01")] public float ChorusPitchSpread = 0.08f;
    [Export(PropertyHint.Range, "0,4,0.05")] public float LaughAt = 2.25f;
    /// <summary>293: the sound of it coming off his back -- the game's own "Mario's hat stolen" (Shadow Mario's snatch), at the tear; "" = none. 294 (Jaysonn: "better
    /// sounds of the boos taking fludd away ... sunshine has some sounds we could use"): with it PackOffSe, FLUDD's own nozzle-off hiss (the pack's latches letting
    /// go); through the TUG the pack's clasps RATTLE -- TugSes played in turn every TugRattleSeconds (FLUDD's four GACHA clicks); and as they lift off FlySe,
    /// King Boo's ESCAPE (the ghostly getaway sweep; the lesser Boo's own flying sound is a synth line the bake has no wave for). "" = none; a list empty = none.</summary>
    [Export] public string TearSe = "MSD_SE_MA_HAT_STOLEN";
    [Export] public string PackOffSe = "MSD_SE_PO_NOZZLE_OFF", FlySe = "MSD_SE_BS_TELESA_ESCAPE";
    [Export] public string[] TugSes = { "MSD_SE_PO_GACHA1", "MSD_SE_PO_GACHA2", "MSD_SE_PO_GACHA3", "MSD_SE_PO_GACHA4" };
    [Export(PropertyHint.Range, "0.03,0.5,0.01")] public float TugRattleSeconds = 0.11f;
    /// <summary>295: Mario's own VOICE through his clip -- his surprise at the yank, his jump calls on the two jumps after the pack, his fright at King Boo's
    /// laugh (the clip's sound table, SmsMarioSound.PortClips: the game's own voice lines). Off = he says nothing; his feet still sound (the scrabble, the
    /// stumble's steps, each push-off and landing).</summary>
    [Export] public bool MarioVoices = true;
    [ExportGroup("Mario (294)")]
    /// <summary>294 (Jaysonn: "when the boos take fludd he turns to them reaching out for fludd and then hears king boo and turns around to him ... so when king boo
    /// laughs mario turns back around"): as they lift off he TURNS ROUND to his right to face them (TurnAt s into the flight, over TurnSeconds; the clip's reach
    /// goes with it -- fluddtaken_curves.py times its arm to these), then King Boo's short laugh (LaughAt) and TurnBackDelay later he turns on round to his right
    /// again, back to the way he landed facing (King Boo's spot), over TurnBackSeconds -- a full circle, his head leading each turn in the clip. His body's
    /// turning is this node's (SmsDemoFace each frame), the reach and the looks are the clip's. Off = he stands square as 293 had him.
    /// 295 (Jaysonn: "mario looks so robotic ... we need mario to move more naturally"): OFF now -- this turned him like a turntable on frozen legs. The
    /// shipped clip does both turns ITSELF, as hops (its heading goes round the full circle), so nothing here turns him. On only for a clip that stands
    /// square and wants turning (294's).</summary>
    [Export] public bool TurnToBoos = false;
    [Export] public float TurnAt = 0.12f, TurnSeconds = 0.5f, TurnBackDelay = 0.2f, TurnBackSeconds = 0.55f;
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
    /// <summary>293, for the drives: which Boos hold the pack; the carry's up (leaned, swayed); the carried thing's TOP (the pack's nozzle seat / the item's bell) and a
    /// point down its axis (the pack's tank body / the item's foot) -- top minus that is the way it hangs.</summary>
    public int Holders { get { int n = 0; foreach (bool h in _holds) if (h) n++; return n; } }
    public bool IsHolder(int i) => i >= 0 && i < _holds.Count && _holds[i];
    public Vector3 CarryUp => Carry != null ? _carry.GlobalBasis.Y.Normalized() : Vector3.Up;
    public Vector3 CarriedTop { get { if (PackProp != null && BonePoint(_pack, TopBone, out var t)) return t; return Item != null ? _item.GlobalTransform * _itemTopLocal : Vector3.Zero; } }
    public Vector3 CarriedBottom { get { if (PackProp != null && BonePoint(_pack, CentreBone, out var c)) return c; return Item != null ? _item.GlobalPosition : Vector3.Zero; } }
    public Camera3D GlideTarget => _glideTo != null && IsInstanceValid(_glideTo) ? _glideTo : null;
    public float Clock => _t;
    /// <summary>295, for the drives: how long the phase now running lasts, and the swarm's own flight within the fly-off (the phase waits for Mario's clip).</summary>
    public float PhaseLength => _phaseLen;
    public float FlightLength => _flyLen;
    /// <summary>295, for the drives: how far along the flight's path the swarm is (0..1: the snatch, the dangle, away).</summary>
    public float FlightShareNow => _flyShare;
    /// <summary>294, for the drives: how far round Mario's body has turned (0 the landing's facing, 1 facing the swarm, 2 back round to the landing's), the way he faces,
    /// the flight's clock when the laugh sounded (-1 not yet), and every sound this node has played (the sound clock, the name) since Begin.</summary>
    public float TurnK { get; private set; }
    public Vector3 MarioFacing => _mario != null && IsInstanceValid(_mario) ? _mario.SmsFacingDir() : Vector3.Zero;
    public float LaughedAt { get; private set; } = -1f;
    public string[] SoundsPlayed => _played.ToArray();

    private Mario _mario; private SmsKingBooRematch _boo; private SmsArenaFloor _floor; private SmsActorSound _sound;
    private Node3D _seat, _carry, _pack; private SmsNozzleItem _item;
    private Camera3D _cam, _gameCam; private Vector3 _camFrom, _camTo, _camAt; private float _camFov;
    private readonly List<SmsSnatchBoo> _boos = new();
    private readonly List<Vector3> _starts = new(), _slots = new(), _prev = new();
    private readonly List<bool> _holds = new();                                                                 // 293: per Boo -- a holder (on the pack) or an escort
    private Vector3 _face = Vector3.Forward, _side = Vector3.Right, _marioAt, _flyFrom, _flyTo, _carryFrom, _dropAt;
    private Basis _formation = Basis.Identity; private Vector3 _carryPrev; private float _lean;                 // 293: the carry's frame (x side, y up, z the way they fly), its last place, the eased lean
    private Transform3D _packLocal0; private Quaternion _packSettle = Quaternion.Identity; private float _nozzleRise; private Vector3 _itemTopLocal; private bool _spreadAcross;   // 293: the pack's worn pose in the carry and its swing to hanging; the nozzle's rise over the grip; the item's top; the row across (the return)
    private Vector3 _glideAimFrom, _glideAimTo;                                                                      // 293: the handover's aim, from the flight's to the look-about's
    private const string TopBone = "nozzle_center", CentreBone = "jnt_G_main";                                  // 293: the FLUDD tank's bones -- its top (the nozzle seat), its body
    private Camera3D _glideTo; private Transform3D _glideFrom; private float _glideFov;                           // 293: the handover glide
    private float _t, _phaseLen, _flyLen = 1f, _flyShare; private bool _goneSounded;                             // 295: _flyLen = the swarm's flight; the FlyOff phase may run longer (Mario's clip); _flyShare = how far along its path it is
    private float _soundClock; private readonly List<(float at, string se, float pitch)> _cues = new(); private readonly List<string> _played = new();   // 294: the staggered cues (the choruses) and the log
    private int _rattleIdx; private float _nextRattle; private float _turnBackAt; private bool _laughDue;                                            // 294: the tug's rattle, the turn back's clock, the laugh pending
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
    private Node3D SeatFludd => _seat != null && IsInstanceValid(_seat) ? _seat.GetNodeOrNull<Node3D>("Fludd") : null;
    /// <summary>293: a bone of the FLUDD model under a node (the tank's skeleton), in the world. The skinned meshes' boxes are no use: Godot's are the rest
    /// bounds of the whole rig (the nozzle's read a metre over the bell).</summary>
    private static bool BonePoint(Node3D fludd, string bone, out Vector3 at)
    {
        at = Vector3.Zero;
        if (fludd == null || !IsInstanceValid(fludd)) return false;
        foreach (Node n in fludd.FindChildren("*", "Skeleton3D", true, false))
        {
            var sk = (Skeleton3D)n; int b = sk.FindBone(bone);
            if (b >= 0) { at = (sk.GlobalTransform * sk.GetBoneGlobalPose(b)).Origin; return true; }
        }
        return false;
    }
    /// <summary>Where the pack's body sits on his back now (the tank's jnt_G_main; else behind the seat, the chest bone).</summary>
    private Vector3 PackCentre()
    {
        if (BonePoint(SeatFludd, CentreBone, out var c)) return c;
        if (_seat == null || !IsInstanceValid(_seat)) return _marioAt + Vector3.Up * 1.05f - _face * 0.25f;
        var fludd = SeatFludd;
        return (fludd != null ? fludd.GlobalPosition : _seat.GlobalPosition) - _face * 0.2f;
    }
    /// <summary>293: the top of the pack on his back (the tank's nozzle_center: the nozzle seat, about his ear's height) -- the carry's origin, where the holders grip.</summary>
    private Vector3 PackTop()
    {
        if (BonePoint(SeatFludd, TopBone, out var t)) return t;
        return PackCentre() + Vector3.Up * 0.6f;
    }
    /// <summary>The world box round every MESH under a node that is shown (the node's own included; hidden nozzles and particle emitters -- whose boxes are the
    /// size of their spray -- do not count); false when there is none.</summary>
    private static bool VisualAabb(Node3D root, out Aabb box)
    {
        box = new Aabb(); bool first = true;
        if (root is MeshInstance3D self && self.IsVisibleInTree()) { box = self.GlobalTransform * self.GetAabb(); first = false; }
        foreach (Node n in root.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || !mi.IsVisibleInTree() || mi.Mesh == null) continue;
            Aabb a = mi.GlobalTransform * mi.GetAabb();
            if (a.Size.LengthSquared() < 1e-8f) continue;
            box = first ? a : box.Merge(a); first = false;
        }
        return !first;
    }
    /// <summary>293: a Boo's place in the carry's frame (x = his right / the formation's side, y up, z the way they fly) -- the holders on the pack's top edge
    /// (over the straps either side, over the nozzle), the escorts out, up and ahead.</summary>
    private Vector3 FormationOffset(int i, int n, out bool holder)
    {
        int holders = Mathf.Clamp(HolderCount, 1, Mathf.Max(1, n));
        var boo = i < _boos.Count && _boos[i] != null && IsInstanceValid(_boos[i]) ? _boos[i] : null;
        float up = GripUp - (boo != null ? boo.Bottom : -0.4f);                                                  // the node so that the model's underside sits GripUp over the grip
        Vector3 o;
        if (i < holders)
        {
            holder = true;
            switch (holders == 1 ? 0 : holders == 2 ? (i == 0 ? 1 : 2) : i)
            {
                case 0: o = new Vector3(0f, up + _nozzleRise, 0f); break;                                          // on the nozzle's bell
                case 1: o = new Vector3(-0.08f, up - 0.1f, GripSide); break;                                       // on the tank's shoulder behind the nozzle (away from his head: one before it sat on his cap)
                case 2: o = new Vector3(GripSide * 0.8f, up - 0.1f, 0.1f); break;                                 // on its shoulder toward the camera's side (his right)
                case 3: o = new Vector3(GripBack, up + 0.1f, 0f); break;
                case 4: o = new Vector3(-GripBack, up + 0.12f, 0f); break;
                default: o = new Vector3(0f, up + _nozzleRise + 0.6f, 0f); break;
            }
        }
        else
        {
            holder = false;
            int e = i - holders;
            float sign = e % 2 == 0 ? 1f : -1f, row = e / 2;
            o = new Vector3(sign * EscortOut, EscortUp + 0.25f * row, sign * (EscortAhead + 0.35f * row));           // one leads, one trails, a little out to either side
        }
        return _spreadAcross ? new Vector3(o.Z, o.Y, o.X) : o;                                                     // the return: its row ACROSS the way it flies (seen along it)
    }
    /// <summary>293: the carry's frame now -- the formation basis leaned (the bottom trailing the way it flies, eased) and swayed; its origin is the pack's top.</summary>
    private Basis CarryBasis(Vector3 velocity, float dt)
    {
        Vector3 flat = velocity; flat.Y = 0f;
        float want = LeanDeg * Mathf.Clamp(flat.Length() / 6f, 0f, 1f);
        _lean = Mathf.Lerp(_lean, want, dt > 0f ? 1f - MathF.Exp(-5f * dt) : 1f);
        Vector3 fwd = _formation.Z, side = _formation.X;
        Basis b = _formation;
        if (MathF.Abs(_lean) > 0.01f) b = new Basis(side, Mathf.DegToRad(_lean)) * b;                            // about the side axis: the top ahead, the bottom behind
        float sway = SwayDeg * MathF.Sin(_t * SwayHz * MathF.Tau);
        if (MathF.Abs(sway) > 0.01f) b = new Basis(fwd, Mathf.DegToRad(sway)) * b;
        return b;
    }
    /// <summary>293: the swarm about the carry -- the holders on it (the carry's frame, leaned with it, nosed down HolderPitch), the escorts beside and ahead of it
    /// (the level frame, bobbing), all facing the way they fly.</summary>
    private void PlaceSwarm(Vector3 carryAt, Basis carryBasis, float alpha, bool bob)
    {
        int n = _boos.Count;
        Vector3 fwd = _formation.Z;
        for (int i = 0; i < n; i++)
        {
            var b = _boos[i]; if (b == null || !IsInstanceValid(b)) continue;
            Vector3 off = FormationOffset(i, n, out bool holder);
            Vector3 p = holder ? carryAt + carryBasis * off : carryAt + _formation * off + Vector3.Up * (bob ? Bob(i) : 0f);
            b.PlaceAt(p, fwd, alpha, holder ? HolderPitch : 0f);
            _prev[i] = p;
        }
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
        // the swarm: high behind him in the dark, spread; each to its own place about the pack (293: the holders onto its top, the escorts beside)
        _boos.Clear(); _starts.Clear(); _slots.Clear(); _prev.Clear(); _holds.Clear();
        _formation = new Basis(_side, Vector3.Up, -_face); _lean = 0f; _spreadAcross = false; _nozzleRise = NozzleTop;   // x his right, y up, z the way they will fly (away behind him); the row along the flight: the side camera sees it in profile
        int n = Mathf.Max(2, BooCount);
        for (int i = 0; i < n; i++)
        {
            var b = new SmsSnatchBoo { Name = $"SnatchBoo{i + 1}" };
            AddChild(b);
            b.Setup(BooScene, ModelScale * BooScale, BooClip, _rng, BooOpacity);
            Vector3 start = _marioAt - _face * (FromDistance + Rand(-2f, 2f)) + Vector3.Up * (FromHeight + Rand(-2f, 2f)) + _side * Rand(-FromSpread, FromSpread);
            _starts.Add(start); _prev.Add(start); _boos.Add(b);
            b.PlaceAt(start, _face, 0f);
        }
        for (int i = 0; i < n; i++) { _slots.Add(_formation * FormationOffset(i, n, out bool holder)); _holds.Add(holder); }
        _soundClock = 0f; _cues.Clear(); _played.Clear(); TurnK = 0f; LaughedAt = -1f;
        Chorus(AppearSe, n);                                                                                      // 294: one whoop per Boo, staggered
        State = Phase.Approach; _t = 0f; _phaseLen = Mathf.Max(0.2f, ApproachSeconds);
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the SNATCH -- {n} Boos (each {_boos[0].Radius * 2f:F2} m across, its underside {_boos[0].Bottom:F2} under its node) from {FromDistance} m behind / {FromHeight} m up onto the pack at {PackCentre()} (its top {PackTop()}) in {ApproachSeconds} s, the tug {GrabSeconds} s, off to {AwayDistance} m back / {AwayHeight} m up in {FlyOffSeconds} s; the camera at {_camFrom}");
    }
    // ---- 294: the sounds -----------------------------------------------------------------------------------------------------------------------------
    /// <summary>A sound now (the node's pool; logged with the sound clock for the drives).</summary>
    private void Sfx(string se, float pitch = 1f)
    {
        if (_sound == null || string.IsNullOrEmpty(se)) return;
        _sound.Play(se, 0f, pitch); _played.Add($"{_soundClock:F2} {se}{(Mathf.Abs(pitch - 1f) > 0.001f ? $" x{pitch:F2}" : "")}");
    }
    /// <summary>A sound `delay` s from now.</summary>
    private void Cue(string se, float delay, float pitch = 1f) { if (!string.IsNullOrEmpty(se)) _cues.Add((_soundClock + Mathf.Max(0f, delay), se, pitch)); }
    /// <summary>The CHORUS: one call per Boo (up to the pool's four voices), AppearStagger apart, the pitch spread ChorusPitchSpread across them.</summary>
    private void Chorus(string se, int n)
    {
        if (string.IsNullOrEmpty(se)) return;
        int voices = Mathf.Clamp(n, 1, 4);
        for (int i = 0; i < voices; i++) Cue(se, i * AppearStagger, 1f + (voices > 1 ? ChorusPitchSpread * ((i - (voices - 1) * 0.5f) / (voices - 1)) : 0f));
    }
    /// <summary>The sound clock and the cues that have come due.</summary>
    private void SoundTick(float dt)
    {
        _soundClock += dt;
        for (int i = _cues.Count - 1; i >= 0; i--) if (_cues[i].at <= _soundClock) { var c = _cues[i]; _cues.RemoveAt(i); Sfx(c.se, c.pitch); }
    }
    /// <summary>294: Mario's body turned round by this node (SmsDemoFace): to his right, k half-turns from the way he landed facing (1 = facing the swarm behind him,
    /// 2 = round to the landing's facing again).</summary>
    private void TurnMario(float k)
    {
        TurnK = k;
        if (_mario == null || !IsInstanceValid(_mario)) return;
        _mario.SmsDemoFace(_face.Rotated(Vector3.Up, -MathF.PI * k));
    }
    private static float Ease01(float t, float at, float len) => len <= 0f ? (t >= at ? 1f : 0f) : Mathf.SmoothStep(0f, 1f, Mathf.Clamp((t - at) / len, 0f, 1f));
    /// <summary>295: how far along the flight's path the swarm is t s in (0..1) -- SNATCH (whipped up off his back), DANGLE (a slow drift over him), AWAY
    /// (faster and faster to the end): three cubic pieces, the speed continuous across them. With DangleSeconds 0 (or times that do not fit the flight):
    /// 293's single ease.</summary>
    private float FlightShare(float t)
    {
        float T = _flyLen, k = Mathf.Clamp(t / T, 0f, 1f);
        float t1 = SnatchSeconds, t2 = DangleSeconds;
        if (t2 <= 0f || t1 <= 0f || t1 >= t2 || t2 >= T - 0.1f) return Mathf.Lerp(k * k, k, 0.25f);                // slow off the mark, then away
        float s1 = Mathf.Clamp(SnatchShare, 0.005f, 0.9f), s2 = Mathf.Clamp(DangleShare, s1, 0.95f);
        float drift = (s2 - s1) / (t2 - t1);                                                                       // the dangle's speed (shares a second)
        if (t <= t1) return Hermite(0f, s1, 1.6f * s1 / t1, drift, t / t1, t1);                                    // off his back at 1.6 times the piece's mean speed, slowing into the drift
        if (t <= t2) return Hermite(s1, s2, drift, drift, (t - t1) / (t2 - t1), t2 - t1);
        return Hermite(s2, 1f, drift, 2f * (1f - s2) / (T - t2), Mathf.Clamp((t - t2) / (T - t2), 0f, 1f), T - t2);   // out of the drift, still gathering speed at the fade
    }
    /// <summary>A cubic from p0 to p1 over dt with the speeds m0 and m1 at its ends; u = 0..1 along it.</summary>
    private static float Hermite(float p0, float p1, float m0, float m1, float u, float dt)
    {
        float u2 = u * u, u3 = u2 * u;
        return (2f * u3 - 3f * u2 + 1f) * p0 + (u3 - 2f * u2 + u) * dt * m0 + (-2f * u3 + 3f * u2) * p1 + (u3 - u2) * dt * m1;
    }

    /// <summary>A frame of the camera: the drift over the whole shot (k of it), the crane out over the flight, the aim eased onto Aim(), and over the flight the view
    /// widened (eased, up to CamFovMax) to hold Mario and the swarm both.</summary>
    private void PlaceCam(float k)
    {
        if (_cam == null || !IsInstanceValid(_cam)) return;
        bool flight = State == Phase.FlyOff && _carry != null && IsInstanceValid(_carry);
        float fly = flight ? Mathf.SmoothStep(0f, 1f, _flyShare) : 0f;                                            // 295: with the way they have gone (near him while they dangle it), not the clock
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
        SoundTick(dt);                                                                                             // 294
        float k = Mathf.Clamp(_t / _phaseLen, 0f, 1f);
        int n = _boos.Count;
        if (State == Phase.Approach)
        {
            float e = Mathf.SmoothStep(0f, 1f, k), alpha = FadeSeconds > 0f ? Mathf.Clamp(_t / FadeSeconds, 0f, 1f) : 1f;
            Vector3 top = PackTop();
            for (int i = 0; i < n; i++)
            {
                Vector3 target = top + _slots[i], ctrl = (_starts[i] + target) * 0.5f + Vector3.Up * ApproachArc + _side * (i % 2 == 0 ? 1.5f : -1.5f);
                Vector3 p = Bezier(_starts[i], ctrl, target, e) + Vector3.Up * Bob(i) * (1f - e);
                Vector3 dir = p - _prev[i]; if (dir.LengthSquared() < 1e-6f) dir = top - p;
                _boos[i].PlaceAt(p, dir, alpha, _holds[i] ? HolderPitch * e : 0f); _prev[i] = p;              // the holders nose down onto it as they settle
            }
            PlaceCam(_t / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) Grab();
        }
        else if (State == Phase.Grab)
        {
            // the tug: the holders on the pack jerk at it (the carry is its top, on his back), the escorts hover beside
            Vector3 jerk = _side * (0.04f * MathF.Sin(_t * 31f)) + Vector3.Up * (0.03f * MathF.Sin(_t * 23f)) - _face * (0.05f * MathF.Max(0f, MathF.Sin(_t * 17f)));
            Vector3 top = PackTop() + jerk;
            if (_carry != null) { _carry.GlobalPosition = top; _carry.GlobalBasis = _formation; }
            PlaceSwarm(top, _formation, 1f, true);
            if (TugSes != null && TugSes.Length > 0 && _t >= _nextRattle)                                           // 294: the clasps rattle under the tug
            {
                Sfx(TugSes[_rattleIdx % TugSes.Length], Rand(0.95f, 1.05f)); _rattleIdx++; _nextRattle = _t + Mathf.Max(0.03f, TugRattleSeconds);
            }
            PlaceCam((ApproachSeconds + _t) / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) FlyOff();
        }
        else if (State == Phase.FlyOff)
        {
            float e = FlightShare(_t); _flyShare = e;                                                              // 295: the swarm's own flight (snatch, dangle, away) -- the phase runs on until Mario's clip is done
            Vector3 ctrl = _flyFrom + Vector3.Up * 7f - _face * 1.5f;
            Vector3 at = Bezier(_flyFrom, ctrl, _flyTo, e) + Vector3.Up * (Bob(0) * 0.5f);
            Vector3 vel = dt > 0f ? (at - _carryPrev) / dt : Vector3.Zero; _carryPrev = at;
            Basis cb = CarryBasis(vel, dt);
            if (_carry != null) { _carry.GlobalPosition = at; _carry.GlobalBasis = cb; }                           // 293: the pack hangs under it, leaning and swaying, no tumble
            if (_pack != null && IsInstanceValid(_pack))
            {
                // 293: from its worn lean to hanging straight down from the grip (the top stays put: the swing is about the carry's origin)
                float s = HangSettleSeconds > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_t / HangSettleSeconds, 0f, 1f)) : 1f;
                var q = Quaternion.Identity.Slerp(_packSettle, s); var rb = new Basis(q);
                _pack.Transform = new Transform3D(rb * _packLocal0.Basis, rb * _packLocal0.Origin);
            }
            float alpha = FadeSeconds > 0f ? Mathf.Clamp((_flyLen - _t) / FadeSeconds, 0f, 1f) : (_t < _flyLen ? 1f : 0f);
            if (!_goneSounded && alpha < 1f) { _goneSounded = true; Chorus(GoneSe, n); }                             // 294: one per Boo as they fade
            PlaceSwarm(at, cb, alpha, true);
            // 294: King Boo's short laugh LaughAt s in -- the cue Mario turns back to
            if (_laughDue && _t >= Mathf.Min(LaughAt, _phaseLen - 0.2f))
            {
                _laughDue = false; LaughedAt = _t;
                if (LaughOn && _boo != null && IsInstanceValid(_boo) && !string.IsNullOrEmpty(LaughSe)) { _boo.PlayVoice(LaughSe, _boo.LaughDb); LaughPlayed = true; _played.Add($"{_soundClock:F2} {LaughSe} (King Boo)"); }
            }
            // 294: his body round to face them as they lift off, then on round to King Boo's spot at the laugh (the clip's reach and looks ride on it)
            if (TurnToBoos) TurnMario(Ease01(_t, TurnAt, TurnSeconds) + Ease01(_t, _turnBackAt, TurnBackSeconds));
            PlaceCam((ApproachSeconds + GrabSeconds + _t) / (ApproachSeconds + GrabSeconds + FlyOffSeconds));
            if (k >= 1f) Finish();
        }
        else if (State == Phase.Handover)
        {
            // 293: the glide onto the intro's camera's LIVE pose (it may move), then the picture is its
            if (_glideTo == null || !IsInstanceValid(_glideTo) || _cam == null || !IsInstanceValid(_cam)) { EndHandover(); return; }
            float s = Mathf.SmoothStep(0f, 1f, k);
            // the eye on the way from his side round to his front; the AIM from where the flight left it (the empty sky) down onto him and on to the look-about's
            // own point, so he is in the frame the whole way (a plain blend of the two poses looked off into the dark halfway)
            var to = _glideTo.GlobalTransform;
            Vector3 aimTo = to.Origin - to.Basis.Z * MathF.Max(0.5f, (_marioAt + Vector3.Up * 1.15f - to.Origin).Length());   // the point on its line of sight at his distance
            Vector3 eye = _glideFrom.Origin.Lerp(to.Origin, s), aim = _glideAimFrom.Lerp(aimTo, Mathf.Min(1f, s * 1.5f));   // the aim lands a little ahead of the eye
            _cam.GlobalPosition = eye; _cam.LookAt(aim, Vector3.Up);
            _cam.Fov = Mathf.Lerp(_glideFov, _glideTo.Fov, s);
            if (k >= 1f) EndHandover();
        }
        else if (State == Phase.ReturnCarry)
        {
            float e = Mathf.SmoothStep(0f, 1f, k);
            Vector3 ctrl = (_carryFrom + _dropAt) * 0.5f + Vector3.Up * 2f;
            Vector3 at = Bezier(_carryFrom, ctrl, _dropAt, e) + Vector3.Up * (Bob(0) * 0.5f);
            Vector3 vel = dt > 0f ? (at - _carryPrev) / dt : Vector3.Zero; _carryPrev = at;
            Basis cb = CarryBasis(vel, dt);
            if (_carry != null) { _carry.GlobalPosition = at; _carry.GlobalBasis = cb; }
            float alpha = FadeSeconds > 0f ? Mathf.Clamp(_t / FadeSeconds, 0f, 1f) : 1f;
            PlaceSwarm(at, cb, alpha, true);
            if (k >= 1f) Release();
        }
        else if (State == Phase.ReturnScatter)
        {
            float alpha = 1f - k;
            if (!_goneSounded && k > 0.3f) { _goneSounded = true; Chorus(GoneSe, n); }                              // 294: one per Boo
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
        State = Phase.Grab; _t = 0f; _phaseLen = Mathf.Max(0.1f, GrabSeconds); _rattleIdx = 0; _nextRattle = 0f;
        PackTakenAt = PackCentre();
        _carry = new Node3D { Name = "Carry" }; AddChild(_carry); _carry.GlobalPosition = PackTop(); _carry.GlobalBasis = _formation;   // 293: the carry IS the pack's top
        if (_mario != null && IsInstanceValid(_mario))
        {
            var voice = _mario.GetNodeOrNull<SmsMarioSound>("SmsSound");
            if (voice != null) voice.ClipVoices = MarioVoices;                                                     // 295: his voice through the clip, or not (set back when the swarm is gone)
            TakenClipUsed = _mario.SmsPlayDemoClip(TakenClip, 1f);
            if (TakenClipUsed) _mario.SmsDemoOwnFeet = true;                                                       // 295: the clip walks, tiptoes and jumps him: its feet, not the idle's foot IK
        }
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the TUG at the pack on his back ({PackTakenAt}; its top {_carry.GlobalPosition}) for {GrabSeconds} s; Mario {(TakenClipUsed ? $"plays {TakenClip}" : $"has no clip {TakenClip}")}");
    }
    /// <summary>It comes away: the pack onto the swarm (a copy of the scene's Fludd where it sat, hung from the carry by its top; the seat hidden) and off with it, up
    /// and away behind him, the hat-stolen sound at the tear, King Boo's short laugh from nowhere.</summary>
    private void FlyOff()
    {
        State = Phase.FlyOff; _t = 0f; _flyLen = Mathf.Max(0.3f, FlyOffSeconds); _flyShare = 0f; _goneSounded = false; _lean = 0f;
        // 295: the phase is the flight, or the rest of Mario's clip when that is longer (it began with the tug): the shot never hands over on a clip cut short
        float clipLeft = TakenClipUsed && _mario != null && IsInstanceValid(_mario) ? _mario.SmsClipLength(TakenClip) - GrabSeconds : 0f;
        _phaseLen = Mathf.Max(_flyLen, clipLeft);
        var fludd = SeatFludd;
        if (fludd != null && _carry != null)
        {
            _carry.GlobalPosition = PackTop(); _carry.GlobalBasis = _formation;
            _pack = fludd.Duplicate() as Node3D;
            if (_pack != null)
            {
                _pack.Name = "PackProp"; _carry.AddChild(_pack); _pack.GlobalTransform = fludd.GlobalTransform; _pack.Visible = true;   // where it sat, as worn: the carry's origin is its top
                _packLocal0 = _pack.Transform; _packSettle = Quaternion.Identity; _nozzleRise = NozzleTop;
                // 293: the swing from the worn lean to hanging -- the turn, about the carry's origin (the top), that stands the tank's axis (its body up to its top) on the carry's up
                if (BonePoint(_pack, CentreBone, out var centreW))
                {
                    Vector3 axis = (_carry.GlobalTransform.AffineInverse() * centreW); axis = (-axis).Normalized();   // the body is below the top: up along the tank
                    Vector3 cross = axis.Cross(Vector3.Up); float dot = Mathf.Clamp(axis.Dot(Vector3.Up), -1f, 1f);
                    if (cross.LengthSquared() > 1e-8f) _packSettle = new Quaternion(cross.Normalized(), MathF.Acos(dot));
                }
            }
        }
        if (_mario != null && IsInstanceValid(_mario)) { _mario.SmsFluddProp(false); SeatHiddenAt = _t; }
        _flyFrom = _carry != null ? _carry.GlobalPosition : PackTakenAt; _carryPrev = _flyFrom;
        _flyTo = _marioAt - _face * AwayDistance + Vector3.Up * AwayHeight;
        Sfx(TearSe);                                                                                               // 293: the tear
        Sfx(PackOffSe);                                                                                            // 294: FLUDD's latches let go
        Cue(FlySe, 0.15f);                                                                                         // 294: the getaway, as they lift
        _laughDue = LaughOn; _turnBackAt = Mathf.Clamp(LaughAt + TurnBackDelay, 0f, Mathf.Max(0f, _phaseLen - TurnBackSeconds - 0.1f));   // 294: the laugh's cue, the turn back after it (done before the flight ends)
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: OFF with it -- the pack off his back ({(_pack != null ? "a copy of the scene's Fludd hung from the carry" : "NO Fludd under the seat: nothing to carry")}), from {_flyFrom} to {_flyTo} in {FlyOffSeconds} s; {TearSe} + {PackOffSe}, {FlySe}; King Boo's {LaughSe} at {LaughAt:F2} s{(TurnToBoos ? $"; Mario turns to them at {TurnAt:F2} s and back at {_turnBackAt:F2} s" : "")}");
    }
    /// <summary>Gone into the sky: the swarm and the pack freed; Finished (the intro builds its look-about camera and takes the picture); 293: then this camera takes
    /// it back and GLIDES onto that camera over HandoverSeconds before letting go -- or, at 0, the cut as before.</summary>
    private void Finish()
    {
        State = Phase.Done;
        foreach (var b in _boos) if (b != null && IsInstanceValid(b)) b.QueueFree();
        _boos.Clear();
        if (_carry != null && IsInstanceValid(_carry)) _carry.QueueFree();
        _carry = null; _pack = null;
        if (_gameCam != null && IsInstanceValid(_gameCam) && _gameCam.IsInsideTree()) _gameCam.Current = true;
        if (_mario != null && IsInstanceValid(_mario))
        {
            _mario.SmsDemoOwnFeet = false;                                                                         // 295: his feet are the idle's again (the clip has ended in it)
            var voice = _mario.GetNodeOrNull<SmsMarioSound>("SmsSound");
            if (voice != null) voice.ClipVoices = true;
        }
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: gone -- the pack is King Boo's; the intro goes on");
        EmitSignal(SignalName.Finished);
        var next = GetViewport().GetCamera3D();
        if (HandoverSeconds > 0f && _cam != null && IsInstanceValid(_cam) && next != null && next != _cam && next != _gameCam)
        {
            _glideTo = next; _glideFrom = _cam.GlobalTransform; _glideFov = _cam.Fov; _glideAimFrom = _camAt;
            _cam.Current = true;
            State = Phase.Handover; _t = 0f; _phaseLen = HandoverSeconds;
            if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the HANDOVER -- this camera glides onto {next.Name} ({next.GlobalPosition}, fov {next.Fov:F0}) over {HandoverSeconds:F2} s");
            return;
        }
        if (_cam != null && IsInstanceValid(_cam)) _cam.QueueFree();
        _cam = null;
    }
    /// <summary>293: the glide is over -- the intro's camera has the picture, this one goes.</summary>
    private void EndHandover()
    {
        State = Phase.Done;
        if (_glideTo != null && IsInstanceValid(_glideTo) && _glideTo.IsInsideTree()) _glideTo.Current = true;
        else if (_gameCam != null && IsInstanceValid(_gameCam) && _gameCam.IsInsideTree()) _gameCam.Current = true;
        if (_cam != null && IsInstanceValid(_cam)) _cam.QueueFree();
        _cam = null; _glideTo = null;
        if (DebugPrint) GD.Print($"[SMS snatch] {Name}: the handover done -- the intro's camera has the picture");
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
        _carryFrom = _dropAt + Vector3.Up * ReturnFromHeight + _face * 6f; _carryPrev = _carryFrom;
        _formation = new Basis(_side, Vector3.Up, -_face); _lean = 0f; _spreadAcross = true;                  // they fly toward him: z the way they come; the row across it (the fight camera looks along it)
        _carry = new Node3D { Name = "ReturnCarry" }; AddChild(_carry); _carry.GlobalPosition = _carryFrom; _carry.GlobalBasis = _formation;
        var scene = ReturnItemScene ?? (ResourceLoader.Exists("res://assets/Sms/FluddItem.tscn") ? GD.Load<PackedScene>("res://assets/Sms/FluddItem.tscn") : null);
        _item = scene?.Instantiate() as SmsNozzleItem;
        if (_item != null)
        {
            _item.Held = true; _item.Falls = false; _item.Spin = false; _carry.AddChild(_item); _item.Position = Vector3.Zero;
            // 293: hung by its top -- the item stands upright (its model's one bone; the box is true), so its top is straight over its origin
            _itemTopLocal = VisualAabb(_item, out var box) ? _item.GlobalTransform.AffineInverse() * new Vector3(box.GetCenter().X, box.End.Y, box.GetCenter().Z) : Vector3.Up * 1.6f;
            _item.Position = -_itemTopLocal; _nozzleRise = 0f;                                                   // the item's top IS its bell
        }
        else GD.PushWarning($"[SMS snatch] {GetPath()}: no watergun item scene (ReturnItemScene / res://assets/Sms/FluddItem.tscn is not an SmsNozzleItem) -- the Boos come empty-handed");
        _boos.Clear(); _prev.Clear(); _slots.Clear(); _holds.Clear();
        int n = Mathf.Max(1, ReturnBoos);
        for (int i = 0; i < n; i++)
        {
            var b = new SmsSnatchBoo { Name = $"ReturnBoo{i + 1}" };
            AddChild(b);
            b.Setup(BooScene, ModelScale * BooScale, BooClip, _rng, BooOpacity);
            _boos.Add(b); _prev.Add(_carryFrom);
        }
        for (int i = 0; i < n; i++) { _slots.Add(_formation * FormationOffset(i, n, out bool holder)); _holds.Add(holder); }
        PlaceSwarm(_carryFrom, _formation, 0f, false);
        _cues.Clear(); Chorus(AppearSe, n);                                                                        // 294: one whoop per Boo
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
    /// <summary>293: its underside, under its node (metres, negative or 0): the model's lowest point -- what sits ON the pack.</summary>
    public float Bottom { get; private set; } = -0.4f;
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
        if (!first) { Radius = Mathf.Max(aabb.Size.X, aabb.Size.Z) * 0.5f * k; Bottom = Mathf.Min(0f, aabb.Position.Y * k); }
        AnimationPlayer anim = null;
        foreach (Node n in _model.FindChildren("*", "AnimationPlayer", true, false)) { anim = n as AnimationPlayer; if (anim != null) break; }
        if (anim != null && !string.IsNullOrEmpty(clip) && anim.HasAnimation(clip)) { anim.GetAnimation(clip).LoopMode = Animation.LoopModeEnum.Linear; anim.Play(clip); anim.Seek((float)(rng.NextDouble() * anim.GetAnimation(clip).Length), true); }
    }
    /// <summary>Its place, the way it faces (flat; the model faces +Z), its opacity this frame, and (293) its nose down by pitchDeg.</summary>
    public void PlaceAt(Vector3 at, Vector3 face, float alpha, float pitchDeg = 0f)
    {
        GlobalPosition = at;
        face.Y = 0f;
        if (face.LengthSquared() > 1e-6f) Rotation = new Vector3(Mathf.DegToRad(pitchDeg), MathF.Atan2(face.X, face.Z), 0f);
        float o = Opacity * Mathf.Clamp(alpha, 0f, 1f);
        if (MathF.Abs(o - OpacityShown) > 1e-4f) { OpacityShown = o; foreach (var m in _mats) m.SetShaderParameter(_telesa ? "fade" : "opacity", o); }
    }
}
