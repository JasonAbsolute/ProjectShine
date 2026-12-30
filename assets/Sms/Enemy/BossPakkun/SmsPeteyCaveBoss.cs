using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 348 / 349: PETEY PIRANHA IN HIS CAVE -- the REMADE fight's loop (NOT the game's), on the game's Petey (<see cref="SmsBossPakkun"/>: his model, his
/// clips, his three hit points). Jaysonn: "i think i wanna make it also somehwhat like the fight from Mario and Luigi Partners in time" -- there Petey
/// "starts the battle hovering, but after being hit by multiple attacks, he falls into the sand, being buried up to his head", and "after a certain
/// number of turns, he jumps out of the sand and resumes hovering". Here, in real time:
///   1. HIDDEN under the sand until Mario has landed in the cave (SmsPeteyCaveIntro), then the sand stirs and he comes UP OUT OF IT (CaveRise) on the
///      game's take-off clip, and the level's music starts.
///   2. He FLIES (the game's fly clip) to a spot near Mario and HOVERS there (the game's hovering clip, its weak point WEAK_POINT_FLY: the game's
///      episode-5 Petey, which one drop of water knocks out of the air). Here FLUDD has to keep at him: FlyHitsToFall drops, the count running down
///      when the water stops. After HoverSeconds he flies on to another spot.
///   3. Knocked out of the air he DROPS (the game's fall clips, head first), goes into the sand, and comes up STUCK AND DAZED: only the top of his head
///      shows (DeepDepth), rolling slowly round. That is the opening, and A GROUND POUND ON HIS HEAD is the hit (349. Jaysonn, of 348's water in the
///      buried mouth and the pop-out onto his back: "does not feel right or feels satifsiying"; of the three ways offered: "Go with pounding his head").
///   4. Not pounded in DazedSeconds he WAKES: he comes up to his chin (AwakeDepth) shaking the sand off, and from then his head follows Mario. In reach
///      in front of him he SNAPS -- the bite hurts and throws Mario -- and at anything over his head, a pound from above too, he snaps UP. Every
///      RoarEverySeconds he ROARS, his mouth as wide as it goes: under a second of FLUDD's water in it (ChokeDrops) and he CHOKES, goes limp, sinks
///      and is dazed again -- a new opening. Awake for AwakeSeconds in all, he DIGS OUT and flies again.
///   5. THE POUND: the cap is flattened under Mario and springs back, Mario is bounced off it, Petey yells -- one hit point. He pulls his head under,
///      the sand stirs, and he comes up out of it flying (2 again). The third pound: he swells where he is stuck and BURSTS, and the Shine comes out
///      of the sand (the game's boss Shine, with its camera).
/// The first time he is stuck, FLUDD says so (Jaysonn: "i dont think the same trick is going to work here" new box "i think we should go for the
/// head!"): two boxes on the HUD's balloon, one after the other; again when HintAgainAfterMisses burials have gone by without a pound.
/// The attacks (goop balls, the slam, the dive, the seeds, the pit, the spin, the cages) come in the passes after this one; this is the loop they hang
/// on -- an attack from the sand will end with him out of breath, which is the dazed nerve again. The NAVEL is not in the loop yet: the base's tumble,
/// its pound and its hand-over to DieNerve stay as they are for the leaf spin, which will trip him onto his back.
///
/// HOW. His clips in the sand are his own: ten new clips on his skeleton (PeteyCaveClips.res, written by tools/cave/gen_petey_buried_clips.gd -- the
/// game has none, its Petey never digs), added to his AnimationPlayer as the library "cave" and to the bck table after the game's 30, and cross-faded
/// (SetBckBlend). A clip only poses him; his depth while it plays is moved here (he comes up as he wakes, sinks as he goes limp). The base's two
/// hand-over points are named here (IdleNerve = the take-off, DieNerve = the burst). Flying and under the floor he is off the base's binder (no
/// gravity; under the floor his body meets nothing). While he hovers a tall hit body (FlyHit, on the hose's own layer) takes the drops; stuck, his
/// head is a ball Mario cannot run through and can stand on (BuriedHeadBlock: the cap while he is dazed, his whole head while he is awake), which
/// takes the hose's drops as well, and the sand is heaped round his neck (SandMound). The sand he throws up is SmsCaveSandFx. The level's
/// SmsPeteyCaveIntro leaves the music to him (its MusicWaitsForBoss).
/// Place him ON THE SAND where he is to come up (he is hidden in play until then), facing where Mario will be.
/// Knobs: the groups "The cave fight (348)", "Stuck in the sand (349)" and "FLUDD's two boxes (349)". Readouts for the drives: NerveNameNow (the
/// base), Rises, Hovers, Falls, Burials, Wakes, Snaps, SnapUps, Bites, Roars, Chokes, HeadPounds, Sinks, DigOuts, ClearThrows, HasBurst, FlyHitsNow /
/// FlyHitsTotal, HeadDrops / ChokeDropsNow, HeightNow, BuriedNow, DazedLeftSeconds, AwakeForSeconds, MoundNow, HeadBlocks, CapSpotNow / BiteSpotNow /
/// SnapSpotNow / HeadSpotNow, HeadHintsSaid / HintBoxNow (and the base's HintsShown / LastHint), MusicStarted.
/// </summary>
public partial class SmsPeteyCaveBoss : SmsBossPakkun
{
    [ExportGroup("The cave fight (348)")]
    /// <summary>The level's arrival (SmsPeteyCaveIntro): he stays under the sand until it says Mario has landed. Empty or missing = he comes up at once.</summary>
    [Export] public NodePath IntroPath = "../CaveIntro";
    /// <summary>He starts the level's music as he comes up (the intro's held music, or the base's StageMusic).</summary>
    [Export] public bool StartsMusic = true;
    /// <summary>Seconds after Mario has landed before he comes up: the sand stirs twice in that time. The same wait, with the same two stirs, after
    /// a pound has sent him under.</summary>
    [Export(PropertyHint.Range, "0,10,0.1")] public float RiseDelaySeconds = 1.6f;
    /// <summary>How deep under the sand he waits and goes (metres): deeper than he is tall.</summary>
    [Export(PropertyHint.Range, "8,20,0.1")] public float RiseDepth = 11.5f;
    /// <summary>Metres a second he comes up out of the sand at.</summary>
    [Export(PropertyHint.Range, "2,40,0.5")] public float RiseSpeed = 14f;
    /// <summary>His feet over the sand while he HOVERS (metres): low, so FLUDD's plain stream reaches him from the ground (it leaves the nozzle a
    /// metre up and never climbs much; with the stick pulled back it goes up, the game's own aim).</summary>
    [Export(PropertyHint.Range, "0.5,8,0.1")] public float HoverHeight = 1.6f;
    /// <summary>His feet over the sand at the middle of a flight from spot to spot.</summary>
    [Export(PropertyHint.Range, "1,14,0.1")] public float FlyHeight = 6f;
    /// <summary>Metres a second he flies at (the game's mSLFlySpeed, 5 u a tick, is 8.1).</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float FlySpeedMetres = 8f;
    /// <summary>How far from Mario the spot he flies to and hovers at is.</summary>
    [Export(PropertyHint.Range, "3,25,0.5")] public float HoverDistance = 10f;
    /// <summary>Seconds he hovers at a spot before he flies on (the game's mSLHoverTimer: 1200 ticks).</summary>
    [Export(PropertyHint.Range, "1,60,0.5")] public float HoverSeconds = 10f;
    /// <summary>The middle of the room he flies in and its radius (metres): inside the ledge, so he never meets the stone on it.</summary>
    [Export] public Vector3 ArenaCentre = Vector3.Zero;
    [Export(PropertyHint.Range, "5,34,0.5")] public float FlyRadius = 24f;
    /// <summary>The drops of FLUDD's water on him, hovering, that knock him out of the air (the game: 1). The hose puts about 90 drops a second on
    /// what it is held on, so 220 is two and a half seconds of water kept on him. The count runs down (30 a second) once FlyHitHoldSeconds have
    /// passed without a drop.</summary>
    [Export(PropertyHint.Range, "1,1000,1")] public int FlyHitsToFall = 220;
    [Export(PropertyHint.Range, "0.1,5,0.1")] public float FlyHitHoldSeconds = 1.2f;
    /// <summary>Seconds he swells before he bursts.</summary>
    [Export(PropertyHint.Range, "0.5,8,0.1")] public float BurstSeconds = 2.2f;
    /// <summary>The sand he throws up (SmsCaveSandFx) and the heap round his neck while he is stuck.</summary>
    [Export] public bool SandFx = true;
    [Export] public bool SandMound = true;
    /// <summary>His voices from the game's own bank, by name (empty = none): coming up, knocked out of the air, going into the sand, bursting.</summary>
    [Export] public string RiseSe = "MSD_SE_BS_BSPAKU_GETUP1", FallSe = "MSD_SE_BS_BSPAKU_FALL", PlungeSe = "MSD_SE_BS_BSPAKU_FALL_END", BurstSe = "MSD_SE_BS_BSPAKU_DOWN_END";

    [ExportGroup("Stuck in the sand (349)")]
    /// <summary>How deep his feet are while he is DAZED (metres): only the top of his head shows -- 2.2 m of it, 6.5 m across; a jump gets Mario over it.</summary>
    [Export(PropertyHint.Range, "7,11,0.1")] public float DeepDepth = 9.0f;
    /// <summary>How deep his feet are while he is AWAKE (metres): his chin on the sand, his head out of it (5.3 m tall, 7 m wide).</summary>
    [Export(PropertyHint.Range, "4,9,0.1")] public float AwakeDepth = 6.4f;
    /// <summary>Seconds he lies dazed after the crash; the first crash of the fight (FLUDD is still saying what to do); after choking on the water.</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float DazedSeconds = 6f;
    [Export(PropertyHint.Range, "1,30,0.5")] public float FirstDazedSeconds = 8f;
    [Export(PropertyHint.Range, "1,30,0.5")] public float ChokedSeconds = 5f;
    /// <summary>Seconds awake in one burial (dazed time is not counted) before he digs himself out and flies again.</summary>
    [Export(PropertyHint.Range, "3,120,1")] public float AwakeSeconds = 14f;
    /// <summary>Awake, the degrees a tick his head turns after Mario (120 ticks a second: 0.8 is 96 degrees a second).</summary>
    [Export(PropertyHint.Range, "0.1,4,0.05")] public float AwakeTurnDegPerTick = 0.8f;
    /// <summary>He roars this long after waking, and then every RoarEverySeconds (from roar to roar).</summary>
    [Export(PropertyHint.Range, "0.5,20,0.5")] public float RoarFirstSeconds = 2.5f;
    [Export(PropertyHint.Range, "3,30,0.5")] public float RoarEverySeconds = 5f;
    /// <summary>The drops of FLUDD's water in his roaring mouth that make him choke: the hose puts about 90 a second on what it is held on, so 45 is
    /// half a second of water. They count with Mario within RoarMouthAngle degrees of where he faces (the game's own rule for its mouth: Mario in
    /// front of him).</summary>
    [Export(PropertyHint.Range, "1,400,1")] public int ChokeDrops = 45;
    [Export(PropertyHint.Range, "10,180,1")] public float RoarMouthAngle = 60f;
    /// <summary>The bite forward: how far in front of him his jaws shut (metres), how far round that spot the bite reaches, and how near to it Mario
    /// has to be to set it off (less than the reach: at its edge he does not).</summary>
    [Export(PropertyHint.Range, "3,8,0.1")] public float BiteAhead = 5.0f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float BiteRadius = 3.2f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float SnapTriggerRadius = 2.7f;
    /// <summary>Seconds after waking, and after a bite, before the next bite forward.</summary>
    [Export(PropertyHint.Range, "0,10,0.1")] public float SnapCooldownSeconds = 1.4f;
    /// <summary>The bite overhead: Mario this high over the sand (metres), within SnapUpRadius of the middle of his head.</summary>
    [Export(PropertyHint.Range, "2,6,0.1")] public float SnapUpFromHeight = 3.0f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float SnapUpRadius = 3.6f;
    /// <summary>The bite throws Mario as the game's own bite does (SMS_ThrowMario), at this speed (the game's units a tick; its own is 100. At 50 he
    /// landed 11 m from the bite, at 35 six). And Mario standing where Petey comes up out of the sand is thrown clear of him, unhurt, at ClearThrowSpeed.</summary>
    [Export(PropertyHint.Range, "10,120,1")] public float BiteThrowSpeed = 40f;
    [Export(PropertyHint.Range, "10,120,1")] public float ClearThrowSpeed = 35f;
    /// <summary>His voices in the sand, from the game's own bank (empty = none): dazed, waking, the bite, the roar, choking, a pound, the last pound,
    /// digging out.</summary>
    [Export] public string DazedSe = "MSD_SE_BS_BSPAKU_DRUNK", WakeSe = "MSD_SE_BS_BSPAKU_GETUP2", SnapSe = "MSD_SE_BS_BSPAKU_SWING", RoarSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE",
        ChokeSe = "MSD_SE_BS_BSPAKU_GARGLE", PoundSe = "MSD_SE_BS_BSPAKU_DAMAGE", LastPoundSe = "MSD_SE_BS_BSPAKU_DOWN", DigOutSe = "MSD_SE_BS_BSPAKU_RETURN";

    [ExportGroup("FLUDD's two boxes (349)")]
    /// <summary>What FLUDD says the first time Petey is stuck in the sand, on the HUD's balloon (the base's ShowHints switches all hints off). Jaysonn's
    /// words, with a capital, an apostrophe and a full stop, broken into the balloon's narrow lines as the game's own are.</summary>
    [Export(PropertyHint.MultilineText)] public string HintSameTrick = "I don't think\nthe same trick\nis going to\nwork here.";
    /// <summary>The box after it.</summary>
    [Export(PropertyHint.MultilineText)] public string HintGoForHead = "I think we\nshould go for\nthe head!";
    /// <summary>Seconds each box stays up (the balloon's own hold is a second: too short for two boxes that follow one another).</summary>
    [Export(PropertyHint.Range, "1,10,0.1")] public float HintBoxSeconds = 2.6f;
    /// <summary>FLUDD says it again when this many burials have gone by without a pound (0 = only the once).</summary>
    [Export(PropertyHint.Range, "0,10,1")] public int HintAgainAfterMisses = 2;

    public const string CaveBuildMarker = "SMS349_PETEY_CAVE_HEAD_POUND";
    /// <summary>The fall out of the air: metres a second squared, and the kick up as the water knocks him (metres a second); the speeds he comes up to
    /// the surface and goes under at; how far under his dazed depth a pound sends him (the yell's open mouth is 4 m over the sand).</summary>
    private const float DropGravity = 34f, DropKick = 8f, TakeOffSpeed = 8f, SurfaceSpeed = 9f, SinkSpeed = 9f, SinkExtra = 5f;
    private const int UnderTicks = 72;
    /// <summary>The moments inside the buried clips that the fight reads, in seconds: kept in step by hand with the MARKS of
    /// tools/cave/gen_petey_buried_clips.gd, which writes the clips.</summary>
    public static class CaveClipMarks
    {
        public const float SnapShut = 0.40f, SnapUpShut = 0.31f, RoarOpenFrom = 0.40f, RoarOpenTo = 1.75f, WakeUpFrom = 0.15f, WakeUpTo = 0.60f, ChokeSinkFrom = 0.95f;
    }
    // His head in the sand, MEASURED on his skinned mesh in the clips' own poses (tools/projectshine/petey_remake/buried349.gd with B349_MEASURE=1),
    // metres from where he stands, "ahead" along his facing. DAZED at 9.0 m: the top of his head is 2.1 to 2.4 m over the sand and 6.5 m across, its
    // middle a metre ahead of him -- a ball of 3.45 m whose middle is 1.25 m under the sand. AWAKE at 6.4 m: his head is 5.2 to 5.4 m tall and 7.1 m
    // wide -- a ball of 3.2 m, 2.3 m up. The bite overhead shuts over the middle of his head, his lips 6.1 to 6.9 m up: it catches Mario up to
    // SnapUpReach over the sand (a metre and a half over the lips), and he snaps at him up to SnapUpSees.
    private const float CapAhead = 1.0f, CapTop = 2.3f, CapBallRadius = 3.45f, CapBallY = -1.25f, CapReach = 3.1f;
    private const float HeadAhead = 0.35f, HeadBallRadius = 3.2f, HeadBallY = 2.3f, SnapUpReach = 8.5f, SnapUpSees = 10f;

    // ------------------------------------------------------------------------------------------------------------------ the buried clips
    private const string ClipLibrary = "res://assets/Sms/Enemy/BossPakkun/PeteyCaveClips.res", ClipLibraryName = "cave";
    private static readonly string[] CaveClips = { "idle", "dazed", "wake", "snap", "snapup", "roar", "choke", "squash", "swell", "digout" };
    /// <summary>The buried clips in his bck table: after the game's 30 (BckCave = 30 = the game's count), in CaveClips' order.</summary>
    public const int BckCave = 30, BckCaveIdle = BckCave, BckCaveDazed = BckCave + 1, BckCaveWake = BckCave + 2, BckCaveSnap = BckCave + 3, BckCaveSnapUp = BckCave + 4,
        BckCaveRoar = BckCave + 5, BckCaveChoke = BckCave + 6, BckCaveSquash = BckCave + 7, BckCaveSwell = BckCave + 8, BckCaveDigOut = BckCave + 9;
    private string[] _names; private int[] _frames; private bool[] _loops;
    protected override string[] BckNames => _names ?? base.BckNames;
    protected override int[] BckFrames => _frames ?? base.BckFrames;
    protected override bool[] BckLoops => _loops ?? base.BckLoops;

    // ------------------------------------------------------------------------------------------------------------------ the nerves
    protected const int NerveCaveHidden = NerveSpecies + 20, NerveCaveRise = NerveSpecies + 21, NerveCaveTakeOff = NerveSpecies + 22, NerveCaveFly = NerveSpecies + 23,
        NerveCaveHover = NerveSpecies + 24, NerveCaveDrop = NerveSpecies + 25, NerveCaveDazed = NerveSpecies + 26, NerveCaveWake = NerveSpecies + 27,
        NerveCaveAwake = NerveSpecies + 28, NerveCaveSnap = NerveSpecies + 29, NerveCaveSnapUp = NerveSpecies + 30, NerveCaveRoar = NerveSpecies + 31,
        NerveCaveChoke = NerveSpecies + 32, NerveCaveSquash = NerveSpecies + 33, NerveCaveSink = NerveSpecies + 34, NerveCaveDigOut = NerveSpecies + 35,
        NerveCaveBurst = NerveSpecies + 36;
    private static readonly string[] CaveNames = { "CaveHidden", "CaveRise", "CaveTakeOff", "CaveFly", "CaveHover", "CaveDrop", "CaveDazed", "CaveWake", "CaveAwake", "CaveSnap",
        "CaveSnapUp", "CaveRoar", "CaveChoke", "CaveSquash", "CaveSink", "CaveDigOut", "CaveBurst" };
    protected override string NerveName(int n) => n >= NerveCaveHidden && n < NerveCaveHidden + CaveNames.Length ? CaveNames[n - NerveCaveHidden] : base.NerveName(n);
    protected override int DefaultNerve => NerveCaveHidden;
    protected override int IdleNerve => NerveCaveTakeOff;
    protected override int DieNerve => NerveCaveBurst;
    /// <summary>The hit's red flash (the base's damage fog): the pound on his head too, and the swelling before he bursts.</summary>
    protected override bool DamageFlashNow => base.DamageFlashNow || _cur == NerveCaveSquash || _cur == NerveCaveBurst;

    // ------------------------------------------------------------------------------------------------------------------ the readouts
    public int Rises { get; private set; }
    public int Hovers { get; private set; }
    public int Falls { get; private set; }
    public int Burials { get; private set; }
    public int Wakes { get; private set; }
    public int Snaps { get; private set; }
    public int SnapUps { get; private set; }
    /// <summary>The bites that caught Mario.</summary>
    public int Bites { get; private set; }
    public int Roars { get; private set; }
    public int Chokes { get; private set; }
    public int HeadPounds { get; private set; }
    public int Sinks { get; private set; }
    public int DigOuts { get; private set; }
    /// <summary>The times Mario was thrown clear of him, unhurt, as he came up out of the sand.</summary>
    public int ClearThrows { get; private set; }
    public bool HasBurst { get; private set; }
    public int FlyHitsNow => _flyHits;
    public int FlyHitsTotal { get; private set; }
    /// <summary>The drops that met his head while he was stuck, and those of the roar under way that went into his mouth.</summary>
    public int HeadDrops { get; private set; }
    public int ChokeDropsNow => _chokeDrops;
    /// <summary>His feet over the cave's floor, metres (under 0 = under the sand).</summary>
    public float HeightNow => GlobalPosition.Y - _floorY;
    public bool BuriedNow => _buried;
    /// <summary>What is left of the opening (0 = he is not dazed).</summary>
    public float DazedLeftSeconds => _cur == NerveCaveDazed ? MathF.Max(0f, (_dazedTicks - _time) / (float)SmsUnits.TicksPerSecond) : 0f;
    public float AwakeForSeconds => _awakeTicks / (float)SmsUnits.TicksPerSecond;
    public float MoundNow => _moundNow;
    /// <summary>The ball at his buried head is solid to Mario now.</summary>
    public bool HeadBlocks => _headBlock != null && (_headBlock.CollisionLayer & 1u) != 0;
    /// <summary>On the sand: the middle of the cap (the pound's spot), where the bite forward shuts, the middle of his head awake.</summary>
    public Vector3 CapSpotNow => CapSpot;
    public Vector3 BiteSpotNow => BiteSpot;
    public Vector3 HeadSpotNow => HeadSpot;
    /// <summary>Where the bite forward under way (or the last one) lands: fixed as it begins.</summary>
    public Vector3 SnapSpotNow => _snapAt;
    /// <summary>The times FLUDD said his two boxes, and the box that is up now ("" = none).</summary>
    public int HeadHintsSaid { get; private set; }
    public string HintBoxNow => _boxUp ? _boxText : "";
    public bool MusicStarted => _musicStarted;
    public Vector3 FlyGoalNow => _flyGoal;

    private enum BlockKind { None, Cap, Head }
    private SmsPeteyCaveIntro _intro;
    private AnimatableBody3D _bodyNode, _headNode; private uint _bodyLayer;
    private SmsPeteyCaveFlyHit _flyHit; private MeshInstance3D _mound; private StaticBody3D _headBlock; private SphereShape3D _headBall;
    private BlockKind _block, _blockOn;
    private float _floorY, _riseFrom, _dropV, _moundNow, _dazedFor, _swell;
    private int _hiddenTicks, _flyHits, _flyHitTimer, _dropPhase, _dropT, _dazedTicks, _awakeTicks, _roarFrom, _snapFrom, _chokeDrops, _missedBurials;
    private bool _buried, _splashed, _musicStarted, _bit, _headPoundCounted, _roarFirst;
    private Vector3 _flyGoal, _flyFrom, _snapAt;
    private readonly Queue<string> _boxes = new(); private bool _boxUp; private string _boxText = ""; private float _boxLeft;

    protected override void Init()
    {
        AddCaveClips();                                         // before the base's own Init and the clip check: the bck table is the game's 30 and these ten
        base.Init();
        RelaunchTicks = -1;                                     // beaten, he is gone for good (a relaunch would start the fight over)
        _floorY = GlobalPosition.Y;
        _intro = IntroPath != null && !IntroPath.IsEmpty ? GetNodeOrNull<SmsPeteyCaveIntro>(IntroPath) : null;
        _bodyNode = GetNodeOrNull<AnimatableBody3D>("BodyCol"); _headNode = GetNodeOrNull<AnimatableBody3D>("HeadPart");
        _bodyLayer = _bodyNode != null ? _bodyNode.CollisionLayer : 0u;
        // the body the hose's drops meet while he hovers: his legs to his chest (the game: the body's own 80 x 300 u hit actor and the head's)
        _flyHit = new SmsPeteyCaveFlyHit { Name = "FlyHit", Boss = this, SyncToPhysics = false, CollisionLayer = 0, CollisionMask = 0, TopLevel = true };
        _flyHit.AddChild(new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = 2.4f, Height = 8.8f } });
        AddChild(_flyHit);
        // the sand heaped round his neck while he is stuck
        _mound = new MeshInstance3D { Name = "SandMound", TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Mesh = new SphereMesh { Radius = 1f, Height = 1f, IsHemisphere = true, RadialSegments = 40, Rings = 10 } };
        // (the cave's sand in one plain colour: the floor's own shader reads the floor mesh's vertex colours and its relief, and on this
        // heap it came out a grey lens)
        _mound.MaterialOverride = new StandardMaterial3D { AlbedoColor = SmsCaveSandFx.Sand, Roughness = 1f, MetallicSpecular = 0.05f, EmissionEnabled = true, Emission = SmsCaveSandFx.Sand * 0.18f };
        AddChild(_mound);
        // his head in the sand, to Mario and to the hose: a ball he cannot run through and can stand on -- the cap while Petey is dazed, the whole
        // head while he is awake (HeadBlockTick). FLUDD's drops meet it (it is on the hose's own layer too) and it hands them to HeadSprayed
        _headBall = new SphereShape3D { Radius = HeadBallRadius };
        _headBlock = new SmsPeteyCaveHeadBlock { Name = "BuriedHeadBlock", Boss = this, TopLevel = true, CollisionLayer = 0, CollisionMask = 0 };
        _headBlock.AddChild(new CollisionShape3D { Name = "Shape", Shape = _headBall });
        AddChild(_headBlock);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {CaveBuildMarker}; the floor at y {_floorY:F2}; the intro {(_intro != null ? _intro.Name.ToString() : "none")}; the bck table {BckNames.Length} clips");
    }

    /// <summary>His clips in the sand: the library joins his player as "cave", and its ten clips the bck table after the game's (their frame counts
    /// from their own lengths, 60 to the second; their loops as the file has them).</summary>
    private void AddCaveClips()
    {
        string[] names = base.BckNames; int[] frames = base.BckFrames; bool[] loops = base.BckLoops;
        int n = names.Length;
        if (n != BckCave) GD.PushError($"[SMS petey cave] {GetPath()}: the game's bck table has {n} clips, not {BckCave} -- the BckCave* indices are off");
        var lib = ResourceLoader.Exists(ClipLibrary) ? GD.Load<AnimationLibrary>(ClipLibrary) : null;
        if (lib == null) GD.PushError($"[SMS petey cave] {GetPath()}: {ClipLibrary} is missing (tools/cave/gen_petey_buried_clips.gd writes it) -- he has no clips in the sand");
        else if (_anim != null && !_anim.HasAnimationLibrary(ClipLibraryName)) _anim.AddAnimationLibrary(ClipLibraryName, lib);
        _names = new string[n + CaveClips.Length]; _frames = new int[n + CaveClips.Length]; _loops = new bool[n + CaveClips.Length];
        Array.Copy(names, _names, n); Array.Copy(frames, _frames, n); Array.Copy(loops, _loops, n);
        for (int i = 0; i < CaveClips.Length; i++)
        {
            var clip = lib != null && lib.HasAnimation(CaveClips[i]) ? lib.GetAnimation(CaveClips[i]) : null;
            if (lib != null && clip == null) GD.PushError($"[SMS petey cave] {GetPath()}: {ClipLibrary} has no clip '{CaveClips[i]}'");
            _names[n + i] = ClipLibraryName + "/" + CaveClips[i];
            _frames[n + i] = clip != null ? Mathf.Max(1, Mathf.RoundToInt(clip.Length * 60f)) : 60;
            _loops[n + i] = clip != null && clip.LoopMode != Animation.LoopModeEnum.None;
        }
    }
    /// <summary>The current clip's length in seconds (a buried clip runs at its own rate: 60 bck frames to the second).</summary>
    private float ClipSeconds => BckEndFrame / 60f;

    protected override void Reset()
    {
        base.Reset();
        HideUnder();                                            // never a frame of him standing where he was placed
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (!Engine.IsEditorHint()) HintTick((float)delta);
    }

    public override void _ExitTree()
    {
        CloseHintBoxes();                                       // a box of his that is up holds until he closes it
        base._ExitTree();
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (Engine.IsEditorHint() || _dead) return;
        if (_flyHit != null)
        {
            // from just over the sand to his chest: the hose's plain stream runs low (it lands 5 to 10 m off), and water that goes in under
            // his hanging roots is water on him
            _flyHit.GlobalPosition = new Vector3(GlobalPosition.X, _floorY + 0.2f + 4.4f, GlobalPosition.Z);
            _flyHit.CollisionLayer = Weak == WeakPoint.Fly ? SmsHiddenCoin.HideLayer : 0u;
        }
        MoundTick((float)delta);
        HeadBlockTick();
    }

    /// <summary>The hover's count runs down when the water has stopped.</summary>
    protected override void MoveObjectPre()
    {
        base.MoveObjectPre();
        if (_flyHitTimer > 0) _flyHitTimer--;
        else if (_flyHits > 0 && (_tickCount & 3) == 0) _flyHits--;
    }

    // ------------------------------------------------------------------------------------------------------------------ the water on him
    /// <summary>A drop on him while he hovers (his body, his head or the FlyHit body): counted; FlyHitsToFall of them knock him out of the air
    /// (the game's gotFlyingDamage: the spine reset to the fall, MSD_SE_BS_BSPAKU_FALL).</summary>
    public bool FlySprayed(Vector3 hitPosMetres)
    {
        if (_dead || Weak != WeakPoint.Fly) return false;
        _flyHits++; FlyHitsTotal++;
        _flyHitTimer = (int)(FlyHitHoldSeconds * SmsUnits.TicksPerSecond);
        if (WaterHitMarks && FlyHitsTotal % 3 == 0) SmsWaterHitMarks.Emit(this, hitPosMetres);
        if (_flyHits >= FlyHitsToFall)
        {
            Weak = WeakPoint.None; _flyHits = 0; Falls++;
            _stack.Clear(); SetNext(NerveCaveDrop);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: KNOCKED OUT OF THE AIR at {GlobalPosition} ({FlyHitsTotal} drops on him so far)");
        }
        return true;
    }
    /// <summary>A drop on his head in the sand (the head ball hands it on): spent, whatever he is doing. While he ROARS with his mouth wide and Mario
    /// is in front of him it has gone down his throat: ChokeDrops of them in one roar and he chokes.</summary>
    private bool BuriedSprayed(Vector3 hitPosMetres)
    {
        if (_dead) return false;
        HeadDrops++;
        if (_cur != NerveCaveRoar || Weak != WeakPoint.Mouth || _mario == null) return true;
        Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
        if (MathF.Abs(AngleDiff(YawOf(toMario), _yaw)) > RoarMouthAngle) return true;
        _chokeDrops++;
        if (WaterHitMarks && _chokeDrops % 3 == 0) SmsWaterHitMarks.Emit(this, hitPosMetres);
        if (_chokeDrops >= ChokeDrops)
        {
            Weak = WeakPoint.None; Chokes++;
            _stack.Clear(); SetNext(NerveCaveChoke);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: CHOKES on the water ({_chokeDrops} drops in his roaring mouth)");
        }
        return true;
    }
    public override bool HeadSprayed(Vector3 hitPosMetres) => Weak == WeakPoint.Fly ? FlySprayed(hitPosMetres) : _buried ? BuriedSprayed(hitPosMetres) : base.HeadSprayed(hitPosMetres);
    public override bool SmsSprayedByWater(Vector3 hitPos) => Weak == WeakPoint.Fly && FlySprayed(hitPos);

    // ------------------------------------------------------------------------------------------------------------------ the pound on his head
    /// <summary>The base's check is the navel's (the game's), for when it is open. The cave's: Mario's ground pound LANDED on the cap while Petey is
    /// dazed -- on the head ball, or on the sand inside it when the ball was not solid yet -- once per pound. (Landed, not falling: his pound's own
    /// dust, shake and sound come first, and it is from the landing that he is bounced.)</summary>
    protected override void HitCheckMario()
    {
        base.HitCheckMario();
        if (_mario == null || _dead) return;
        if (_mario.stateOfMario != Mario.MarioState.groundPoundLanding) { _headPoundCounted = false; return; }
        if (_headPoundCounted || _cur != NerveCaveDazed) return;
        Vector3 m = _mario.GlobalPosition, cap = CapSpot;
        float h = m.Y - _floorY;
        if (h < -0.5f || h > CapTop + 0.8f || new Vector2(m.X - cap.X, m.Z - cap.Z).Length() > CapReach) return;
        _headPoundCounted = true;
        _hp = Math.Max(0, _hp - 1); HeadPounds++; _missedBurials = 0;
        _mario.StompBounce();                                   // off the cap, as off anything he stomps (trampleExec's bounce)
        _stack.Clear(); SetNext(NerveCaveSquash);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: A POUND ON HIS HEAD -- hp {_hp}");
    }

    // ------------------------------------------------------------------------------------------------------------------ the spine
    protected override bool ExecuteNerve(int n)
    {
        switch (n)
        {
            case NerveCaveHidden:                                // under the sand until Mario has landed (and after a pound); the sand stirs; then up
            {
                if (_time == 0) { HideUnder(); _hiddenTicks = 0; }
                bool introBusy = _intro != null && IsInstanceValid(_intro) && _intro.State != SmsPeteyCaveIntro.Phase.Landed && _intro.State != SmsPeteyCaveIntro.Phase.Off;
                if (introBusy || _mario == null) { _hiddenTicks = 0; return false; }
                _hiddenTicks++;
                int wait = (int)(RiseDelaySeconds * SmsUnits.TicksPerSecond);
                if (wait > 60 && (_hiddenTicks == wait / 3 || _hiddenTicks == 2 * wait / 3))
                {
                    if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.5f, 26, false);
                    Shake(ShakeTumble); RumblePad(0);
                }
                if (_hiddenTicks < wait) return false;
                _riseFrom = -RiseDepth;
                PushAfterCurrent(NerveCaveRise);
                return true;
            }

            case NerveCaveRise: return RiseTick(false);          // up out of the sand (the entrance; after a pound; a dig-out)
            case NerveCaveTakeOff: return RiseTick(true);        // off the sand he stands on (the base's hand-over): the game's TakeOff

            case NerveCaveFly:                                   // to a spot near Mario (the game's Fly, without its graph)
            {
                if (_time == 0) { ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; PickFlyGoal(); }
                Vector3 to = _flyGoal - GlobalPosition; to.Y = 0f;
                float dist = to.Length();
                float step = FlySpeedMetres / SmsUnits.TicksPerSecond;
                float total = MathF.Max(0.01f, new Vector2(_flyGoal.X - _flyFrom.X, _flyGoal.Z - _flyFrom.Z).Length());
                float done = Mathf.Clamp(1f - dist / total, 0f, 1f);
                float wantH = HoverHeight + (FlyHeight - HoverHeight) * MathF.Sin(MathF.PI * done);
                float climb = Mathf.Clamp(wantH - HeightNow, -0.05f, 0.05f);          // 6 m a second at the most
                if (dist > 0.05f) Turn(YawOf(to), 1.5f);
                if (dist <= step || _time > 20 * SmsUnits.TicksPerSecond)
                {
                    _lin = new Vector3(dist <= step ? to.X : 0f, climb, dist <= step ? to.Z : 0f) * U;
                    PushAfterCurrent(NerveCaveHover);
                    return true;
                }
                _lin = new Vector3(to.X / dist * step, climb, to.Z / dist * step) * U;
                return false;
            }

            case NerveCaveHover:                                 // the game's Hover: WEAK_POINT_FLY, the hover timer
            {
                if (_time == 0) { ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.Fly; Hovers++; }
                TurnToMario(1f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (_time >= (int)(HoverSeconds * SmsUnits.TicksPerSecond)) { Weak = WeakPoint.None; PushAfterCurrent(NerveCaveFly); return true; }
                return false;
            }

            case NerveCaveDrop:                                  // knocked out of the air: head first into the sand, then the top of his head comes up out of it
            {
                if (_time == 0)
                {
                    SetBck(BckFallStart); OffBinder(); Weak = WeakPoint.None;
                    _dropV = DropKick; _dropPhase = 0; _dropT = 0; _splashed = false;
                    PlaySe(FallSe);
                }
                if (_dropPhase == 0)
                {
                    _dropV -= DropGravity / SmsUnits.TicksPerSecond;
                    float h = HeightNow + _dropV / SmsUnits.TicksPerSecond;
                    if (h < 0.6f) CollisionMask = 0;                                  // through the floor
                    if (!_splashed && h < -0.4f)                                      // his head (the lowest of him in the fall) is in the sand
                    {
                        _splashed = true;
                        SandBurst(1.7f, 130); Shake(ShakeLand); Shake(ShakeGetUp); RumblePad(2); PlaySe(PlungeSe);
                    }
                    if (h <= -RiseDepth) { h = -RiseDepth; _dropPhase = 1; _dropT = 0; }
                    SetHeight(h);
                    if (IsBck(BckFallStart) && BckEnded()) SetBck(BckFallLoop);
                    return false;
                }
                if (_dropPhase == 1)                                                  // under: a beat
                {
                    if (++_dropT < UnderTicks) return false;
                    SetBck(BckCaveDazed); SetHeight(-RiseDepth);                      // (the cut from the game's fall to his own clips is made under the sand)
                    _dropPhase = 2;
                    SandBurst(0.9f, 60);
                    SetBuried(true);                                                  // the heap begins to rise with him
                    return false;
                }
                float up = MathF.Min(HeightNow + SurfaceSpeed / SmsUnits.TicksPerSecond, -DeepDepth);
                SetHeight(up);
                if (up < -DeepDepth) return false;
                Burials++; _awakeTicks = 0;
                _dazedFor = Burials == 1 ? FirstDazedSeconds : DazedSeconds;
                Shake(ShakeTumble); RumblePad(0);
                if (ShowHints && (HeadHintsSaid == 0 || (HintAgainAfterMisses > 0 && _missedBurials >= HintAgainAfterMisses))) { SayHeadHint(); _missedBurials = 0; }
                if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STUCK AND DAZED at {GlobalPosition} for {_dazedFor:F1} s (burial {Burials})");
                PushAfterCurrent(NerveCaveDazed);
                return true;
            }

            case NerveCaveDazed:                                 // stuck and out cold, only the top of his head showing: the opening for the pound (HitCheckMario)
            {
                if (_time == 0)
                {
                    OffBinder(); CollisionMask = 0; SetHeight(-DeepDepth); SetBuried(true); Weak = WeakPoint.None;
                    if (!IsBck(BckCaveDazed)) SetBckBlend(BckCaveDazed, 0.2f);
                    _block = BlockKind.Cap;
                    _dazedTicks = (int)(_dazedFor * SmsUnits.TicksPerSecond);
                }
                if (_time % (3 * SmsUnits.TicksPerSecond) == 0) PlaySe(DazedSe);
                int left = _dazedTicks - _time;
                if (left == SmsUnits.TicksPerSecond && _anim != null) _anim.SpeedScale = 2.2f;   // the last second: he stirs
                if (left > 0) return false;
                PushAfterCurrent(NerveCaveWake);
                return true;
            }

            case NerveCaveWake:                                  // he comes to: up out of the sand to his chin, shaking it off
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveWake, 0.1f); Weak = WeakPoint.None; _block = BlockKind.None; Wakes++;
                    ThrowMarioClear(CapSpot, CapReach + 0.7f);                        // Mario on the cap goes flying, unhurt
                    PlaySe(WakeSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WAKES (not pounded in {_dazedFor:F1} s)");
                }
                float t = _time / (float)SmsUnits.TicksPerSecond;
                float k = 1f - Mathf.Clamp((t - CaveClipMarks.WakeUpFrom) / (CaveClipMarks.WakeUpTo - CaveClipMarks.WakeUpFrom), 0f, 1f);
                SetHeight(-Mathf.Lerp(DeepDepth, AwakeDepth, 1f - k * k * k));        // eased at its end only, as the clip's own shake is
                if (_time == (int)(CaveClipMarks.WakeUpFrom * SmsUnits.TicksPerSecond)) { SandBurst(1.3f, 100); Shake(ShakeGetUp); RumblePad(2); }
                TurnToMario(2f);
                if (!BckEnded()) return false;
                _snapFrom = _tickCount; _roarFrom = _awakeTicks; _roarFirst = true;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveAwake:                                 // awake and stuck to his chin: his head follows Mario; what he does there starts from here
            {
                if (_time == 0)
                {
                    OffBinder(); CollisionMask = 0; SetHeight(-AwakeDepth); SetBuried(true); Weak = WeakPoint.None;
                    SetBckBlend(BckCaveIdle, 0.18f);
                    _block = BlockKind.Head;
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick);
                if (_mario == null) return false;
                Vector3 m = _mario.GlobalPosition;
                float h = m.Y - _floorY;
                // (he does not snap at a Mario who is down: a bite would not catch him, and one thrown onto his head would be snapped at over and over)
                bool up = _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
                if (up && h >= SnapUpFromHeight && h < SnapUpSees && Flat(m - HeadSpot).Length() <= SnapUpRadius) { PushAfterCurrent(NerveCaveSnapUp); return true; }
                bool snapReady = _tickCount - _snapFrom >= (int)(SnapCooldownSeconds * SmsUnits.TicksPerSecond);
                if (up && snapReady && h < 3f && Flat(m - BiteSpot).Length() <= SnapTriggerRadius) { PushAfterCurrent(NerveCaveSnap); return true; }
                if (_awakeTicks >= (int)(AwakeSeconds * SmsUnits.TicksPerSecond)) { PushAfterCurrent(NerveCaveDigOut); return true; }
                if (_awakeTicks - _roarFrom >= (int)((_roarFirst ? RoarFirstSeconds : RoarEverySeconds) * SmsUnits.TicksPerSecond)) { PushAfterCurrent(NerveCaveRoar); return true; }
                return false;
            }

            case NerveCaveSnap:                                  // the bite forward: he rears back, throws his head onto the sand in front of him, and his jaws shut there
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSnap, 0.08f); Weak = WeakPoint.None; _bit = false; Snaps++;
                    _snapAt = BiteSpot;                                               // (he does not turn through the bite: where he aimed as it began is where it lands)
                    PlaySe(SnapSe);
                }
                _awakeTicks++;
                int shut = (int)(CaveClipMarks.SnapShut * SmsUnits.TicksPerSecond);
                if (_time == shut) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, _snapAt, 1.0f, 70); Shake(ShakeLand); RumblePad(1); }
                if (_time >= shut && _time <= shut + 14) Bite(_snapAt, BiteRadius, -1f, 3.2f);
                if (!BckEnded()) return false;
                _snapFrom = _tickCount;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveSnapUp:                                // the bite overhead: his head tipped back, his jaws shut over him -- at a pound from above, at anything up there
            {
                if (_time == 0) { SetBckBlend(BckCaveSnapUp, 0.06f); Weak = WeakPoint.None; _bit = false; SnapUps++; PlaySe(SnapSe); }
                _awakeTicks++;
                int shut = (int)(CaveClipMarks.SnapUpShut * SmsUnits.TicksPerSecond);
                if (_time == shut) { Shake(ShakeLand); RumblePad(1); }
                if (_time >= shut - 6 && _time <= shut + 14) Bite(HeadSpot, SnapUpRadius, SnapUpFromHeight - 0.8f, SnapUpReach);
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveRoar:                                  // the bellow: his mouth as wide as it goes -- FLUDD's water in it and he chokes (BuriedSprayed)
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveRoar, 0.15f); Roars++; _chokeDrops = 0;
                    _roarFrom = _awakeTicks; _roarFirst = false;
                    PlaySe(RoarSe);
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick * 0.3f);                              // he all but holds still: the player lines the water up
                float t = _time / (float)SmsUnits.TicksPerSecond;
                Weak = t >= CaveClipMarks.RoarOpenFrom && t <= CaveClipMarks.RoarOpenTo ? WeakPoint.Mouth : WeakPoint.None;
                if (_time == (int)(CaveClipMarks.RoarOpenFrom * SmsUnits.TicksPerSecond)) { Shake(ShakeTumble); RumblePad(1); }
                if (!BckEnded()) return false;
                Weak = WeakPoint.None;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveChoke:                                 // water down his throat: three coughs, then he goes limp and sinks -- dazed again
            {
                if (_time == 0) { SetBckBlend(BckCaveChoke, 0.1f); Weak = WeakPoint.None; PlaySe(ChokeSe); }
                float t = _time / (float)SmsUnits.TicksPerSecond;
                float k = Mathf.Clamp((t - CaveClipMarks.ChokeSinkFrom) / MathF.Max(0.05f, ClipSeconds - CaveClipMarks.ChokeSinkFrom), 0f, 1f);
                SetHeight(-Mathf.Lerp(AwakeDepth, DeepDepth, k * k * (3f - 2f * k)));
                if (t >= CaveClipMarks.ChokeSinkFrom) _block = BlockKind.None;        // (the ball is the cap's again once he lies dazed)
                if (_time == 22 || _time == 59 || _time == 95) { Shake(ShakeTumble); RumblePad(0); }   // the three coughs
                if (!BckEnded()) return false;
                _dazedFor = ChokedSeconds;
                PushAfterCurrent(NerveCaveDazed);
                return true;
            }

            case NerveCaveSquash:                                // the pound on his head: flattened, sprung back, a yell
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSquash, 0.04f); Weak = WeakPoint.None; _block = BlockKind.None;
                    if (SandFx) SmsCaveSandFx.Sandy(FxParent, CapSpot, 1.2f, 90);
                    Shake(ShakeGetUp); RumblePad(2);
                    PlaySe(_hp > 0 ? PoundSe : LastPoundSe);
                    if (_hp == 0) { KillSmallEnemies(); MusicDrop(); }                // the game's PreDie: the room's small fry go, the music dips
                }
                if (!BckEnded()) return false;
                PushAfterCurrent(_hp > 0 ? NerveCaveSink : NerveCaveBurst);
                return true;
            }

            case NerveCaveSink:                                  // hit, he pulls his head under; CaveHidden stirs the sand and brings him up again
            {
                if (_time == 0) { SetBuried(false); Weak = WeakPoint.None; _block = BlockKind.None; SandBurst(0.9f, 60); Sinks++; }
                float h = MathF.Max(HeightNow - SinkSpeed / SmsUnits.TicksPerSecond, -(DeepDepth + SinkExtra));
                SetHeight(h);
                if (h > -(DeepDepth + SinkExtra)) return false;
                PushAfterCurrent(NerveCaveHidden);
                return true;
            }

            case NerveCaveDigOut:                                // awake too long: he twists himself loose and comes up flying
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveDigOut, 0.15f); Weak = WeakPoint.None; DigOuts++; _missedBurials++;
                    PlaySe(DigOutSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: DIGS OUT (awake {AwakeForSeconds:F1} s, not pounded)");
                }
                TurnToMario(AwakeTurnDegPerTick);
                if (_time == 24 || _time == 72) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.6f, 30, false); Shake(ShakeTumble); RumblePad(0); }
                if (!BckEnded()) return false;
                _riseFrom = -AwakeDepth;
                PushAfterCurrent(NerveCaveRise);
                return true;
            }

            case NerveCaveBurst:                                 // the third pound: he swells where he is and bursts, and the Shine comes out
            {
                // (stuck in the sand, after the pound on his head; lying on his back, when the base's navel hands over here)
                if (_time == 0) { Weak = WeakPoint.None; _block = BlockKind.None; if (_buried) SetBckBlend(BckCaveSwell, 0.12f); else ChangeBck(BckDownLoop); }
                int end = (int)(BurstSeconds * SmsUnits.TicksPerSecond);
                float t = Mathf.Clamp(_time / (float)Math.Max(1, end), 0f, 1f);
                _swell = _buried ? t : 0f;
                _scale = _bodyScale * (1f + 0.4f * t * t + 0.025f * MathF.Sin(_time * 0.7f) * t);
                if (_time % 40 == 0) { Shake(ShakeTumble); RumblePad(0); }
                if (_time < end) return false;
                Vector3 middle = _buried ? FloorSpot + Vector3.Up * 4f : GlobalPosition + Vector3.Up * 1.6f;
                if (SandFx)
                {
                    SmsCaveSandFx.Burst(FxParent, middle, 2.4f, 170, SmsCaveSandFx.Goop, SmsCaveSandFx.GoopPale, false);
                    SmsCaveSandFx.Sandy(FxParent, FloorSpot, 2.0f, 120);
                }
                Shake(ShakeTumbleIn); RumblePad(2); PlaySe(BurstSe);
                HasBurst = true;
                if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: BURSTS at {FloorSpot}");
                if (_buried) SetHeight(0f);                                           // the Shine is put over where he stands: on the sand, not 9 m under it
                SpawnShine();
                SolidBody(false); SprayHead(false);
                if (_headBlock != null) _headBlock.CollisionLayer = 0;
                if (_mound != null) _mound.Visible = false;
                CloseHintBoxes();
                Dead();
                return true;
            }
        }
        return base.ExecuteNerve(n);
    }

    /// <summary>Up to the hover's height on the game's take-off clip (fly_start, then fly). Out of the sand (the entrance and after a pound from
    /// RiseDepth, a dig-out from AwakeDepth) he comes up at once, at RiseSpeed, in a burst of sand, and Mario standing there is thrown clear; off
    /// the sand he stands on he lifts when the take-off clip has run, as the game's TakeOff does.</summary>
    private bool RiseTick(bool fromGround)
    {
        if (_time == 0)
        {
            OffBinder(); Weak = WeakPoint.None; _block = BlockKind.None;
            if (!fromGround)
            {
                CollisionMask = 0; SetHeight(_riseFrom);
                if (!_buried && (_model == null || !_model.Visible))                  // from under the sand, unseen: he comes up facing Mario
                {
                    Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
                    if (toMario.LengthSquared() > 1f) _yaw = YawOf(toMario);
                }
                ShowModel();
                ThrowMarioClear(FloorSpot, 3.8f);
                SandBurst(1.8f, 150); Shake(ShakeGetUp); RumblePad(2); PlaySe(RiseSe);
                if (StartsMusic && !_musicStarted) StartMusic();
            }
            SetBuried(false);
            SetBck(BckFlyStart);
            Rises++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {(fromGround ? "TAKES OFF" : $"COMES UP out of the sand from {_riseFrom:F1} m")} at {GlobalPosition}");
        }
        if (IsBck(BckFlyStart) && BckEnded()) { SetBck(BckFly); SolidBody(false); }
        if (!fromGround || IsBck(BckFly))
        {
            float h = MathF.Min(HeightNow + (fromGround ? TakeOffSpeed : RiseSpeed) / SmsUnits.TicksPerSecond, HoverHeight);
            SetHeight(h);
            if (CollisionMask == 0 && h > 0.3f) CollisionMask = 1;
        }
        if (HeightNow >= HoverHeight - 0.001f && IsBck(BckFly)) { PushAfterCurrent(NerveCaveFly); return true; }
        return false;
    }

    /// <summary>The spot he flies to: HoverDistance from Mario, inside his room, and of eight tries the one that takes him farthest from where he is.</summary>
    private void PickFlyGoal()
    {
        Vector3 m = _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : ArenaCentre;
        Vector3 best = GlobalPosition; float bestScore = float.MinValue;
        for (int i = 0; i < 8; i++)
        {
            float a = Rand() * Mathf.Tau;
            var p = new Vector3(m.X + MathF.Cos(a) * HoverDistance, _floorY, m.Z + MathF.Sin(a) * HoverDistance);
            var fromMid = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
            if (fromMid.Length() > FlyRadius) { fromMid = fromMid.Normalized() * FlyRadius; p = new Vector3(ArenaCentre.X + fromMid.X, _floorY, ArenaCentre.Z + fromMid.Y); }
            float moved = new Vector2(p.X - GlobalPosition.X, p.Z - GlobalPosition.Z).Length();
            float toMario = new Vector2(p.X - m.X, p.Z - m.Z).Length();
            float score = MathF.Min(moved, 14f) + 2f * MathF.Min(toMario, HoverDistance) + Rand();
            if (score > bestScore) { bestScore = score; best = p; }
        }
        _flyGoal = best; _flyFrom = GlobalPosition;
    }

    // ------------------------------------------------------------------------------------------------------------------ the bite, the throw clear
    /// <summary>The bite: Mario within <paramref name="radius"/> of the spot (on the sand's plane) and between the two heights over the sand is hurt
    /// and thrown, up and away from Petey -- the game's own bite (TBPHeadHit::throwActor: ATTACK, then SMS_ThrowMario). Once a bite.</summary>
    private void Bite(Vector3 spot, float radius, float fromHeight, float toHeight)
    {
        if (_bit || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        float h = m.Y - _floorY;
        if (h < fromHeight || h > toHeight || Flat(m - spot).Length() > radius) return;
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        _bit = true; Bites++;
        Vector3 away = Flat(m - FloorSpot);
        away = away.LengthSquared() > 0.04f ? away.Normalized() : Fwd;
        _mario.TakeDamage(spot, DamageProfile);
        _mario.SmsThrowMario(away * 1.5f + Vector3.Up, BiteThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE BITE catches Mario at {m} ({NerveName(_cur)})");
    }
    /// <summary>Mario standing where Petey comes up out of the sand (within <paramref name="radius"/> of the spot) is thrown clear of him, up and
    /// away, unhurt -- he is never left inside Petey.</summary>
    private void ThrowMarioClear(Vector3 spot, float radius)
    {
        if (_mario == null || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition;
        Vector3 d = Flat(m - spot);
        if (d.Length() > radius || m.Y - _floorY > 6.5f) return;
        Vector3 away = d.LengthSquared() > 0.04f ? d.Normalized() : Fwd;
        _mario.SmsThrowMario(away + Vector3.Up * 0.9f, ClearThrowSpeed, this);
        ClearThrows++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: Mario is thrown clear from {m} ({NerveName(_cur)})");
    }

    // ------------------------------------------------------------------------------------------------------------------ FLUDD's two boxes
    /// <summary>FLUDD's two lines, queued: the first box, and when it has closed the second (HintTick).</summary>
    private void SayHeadHint()
    {
        HeadHintsSaid++;
        if (!string.IsNullOrEmpty(HintSameTrick)) _boxes.Enqueue(HintSameTrick);
        if (!string.IsNullOrEmpty(HintGoForHead)) _boxes.Enqueue(HintGoForHead);
    }
    /// <summary>One box at a time on the HUD's balloon: a box is held HintBoxSeconds (it does not close by itself: the balloon's own hold is the game's
    /// second), closed, and the next goes up when the balloon is free. With no balloon in the scene the lines are printed.</summary>
    private void HintTick(float dt)
    {
        if (!_boxUp && _boxes.Count == 0) return;
        var balloon = HintBalloon();
        if (_boxUp)
        {
            _boxLeft -= dt;
            bool mine = balloon != null && balloon.IsShowing && balloon.CurrentText == _boxText;
            if (mine && _boxLeft > 0f) return;
            if (mine) balloon.Hide();
            _boxUp = false;
            return;
        }
        string text = _boxes.Peek();
        if (balloon == null)
        {
            _boxes.Dequeue(); HintsShown++; LastHint = text;
            GD.Print($"[SMS petey cave] balloon (no SmsHintBalloon in the scene): {text}");
            return;
        }
        if (balloon.IsShowing || !balloon.Show(text, 1, false)) return;               // the box before is still closing, or another's is up: this one waits
        _boxes.Dequeue();
        _boxUp = true; _boxText = text; _boxLeft = HintBoxSeconds; HintsShown++; LastHint = text;
    }
    private void CloseHintBoxes()
    {
        _boxes.Clear();
        if (!_boxUp) return;
        _boxUp = false;
        var balloon = HintBalloon();
        if (balloon != null && balloon.IsShowing && balloon.CurrentText == _boxText) balloon.Hide();
    }

    // ------------------------------------------------------------------------------------------------------------------ helpers
    private Node FxParent => GetTree().CurrentScene ?? GetParent();
    private Vector3 FloorSpot => new(GlobalPosition.X, _floorY, GlobalPosition.Z);
    /// <summary>The way he faces, on the sand's plane.</summary>
    private Vector3 Fwd => new(MathF.Sin(Mathf.DegToRad(_yaw)), 0f, MathF.Cos(Mathf.DegToRad(_yaw)));
    private Vector3 CapSpot => FloorSpot + Fwd * CapAhead;
    private Vector3 HeadSpot => FloorSpot + Fwd * HeadAhead;
    private Vector3 BiteSpot => FloorSpot + Fwd * BiteAhead;
    private static Vector3 Flat(Vector3 v) => new(v.X, 0f, v.Z);
    private void SetHeight(float overFloor) { Vector3 p = GlobalPosition; p.Y = _floorY + overFloor; GlobalPosition = p; }
    private void Turn(float goalYaw, float degPerTick) => _yaw = Wrap360(_yaw + Mathf.Clamp(AngleDiff(goalYaw, _yaw), -degPerTick, degPerTick));
    private void TurnToMario(float degPerTick)
    {
        Vector3 to = MarioPos() - Pos(); to.Y = 0f;
        if (to.LengthSquared() > 1f) Turn(YawOf(to), degPerTick);
    }
    /// <summary>Off the base's binder: no gravity, and the base's physics step neither snaps him to the floor nor lands him (FlyBind) -- he is
    /// where the nerve puts him. (Without FlyBind a take-off from the ground was snapped back onto it every frame: he never left.)</summary>
    private void OffBinder() { _offBinder = true; _noBind = true; _airborne = true; _vel = Vector3.Zero; }
    private bool _offBinder;
    protected override bool FlyBind => _offBinder;
    private void Shake(SmsCameraShakeMode mode) { if (mode != null) SmsCameraShake.Current?.StartMode(mode, 1f); }
    private void PlaySe(string se) { if (!string.IsNullOrEmpty(se)) SoundNode?.Play(se); }
    private void SandBurst(float size, int clumps) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, size, clumps); }
    /// <summary>His walkable body (the game's col_body) to Mario: out of play in the air and under the sand.</summary>
    private void SolidBody(bool on) { if (_bodyNode != null) _bodyNode.CollisionLayer = on ? _bodyLayer : 0u; }
    /// <summary>The game's head hit body (HeadPart, at col_head) to the hose: his while he is out of the sand; stuck, the drops are the head ball's.</summary>
    private void SprayHead(bool on) { if (_headNode != null) _headNode.CollisionLayer = on ? SmsHiddenCoin.HideLayer : 0u; }
    private void SetBuried(bool on) { _buried = on; SprayHead(!on && _model != null && _model.Visible); }
    private void ShowModel() { if (_model != null) _model.Visible = true; SprayHead(!_buried); }
    private void HideUnder()
    {
        if (_model != null) _model.Visible = false;
        SolidBody(false); SprayHead(false);
        CollisionMask = 0; OffBinder(); Weak = WeakPoint.None; _buried = false; _block = BlockKind.None;
        SetHeight(-RiseDepth);
    }
    private void StartMusic()
    {
        _musicStarted = true;
        if (_intro != null && IsInstanceValid(_intro) && _intro.ReleaseMusic()) return;
        if (StageMusic != null && IsInstanceValid(StageMusic) && !StageMusic.Playing) StageMusic.Play();
    }

    /// <summary>The heap of sand round his neck: it rises as his head comes up, swells with him before he bursts, and sinks away when he leaves.</summary>
    private void MoundTick(float dt)
    {
        if (_mound == null) return;
        float want = SandMound && _buried ? 1f : 0f;
        _moundNow = Mathf.MoveToward(_moundNow, want, dt * (want > _moundNow ? 2.2f : 3.5f));
        _mound.Visible = _moundNow > 0.01f;
        if (!_mound.Visible) return;
        float r = 4.4f * (0.55f + 0.45f * _moundNow) * (1f + 0.3f * _swell);
        float h = 0.8f * _moundNow * (1f + 1.1f * _swell);
        _mound.GlobalTransform = new Transform3D(Basis.FromScale(new Vector3(r, h, r)), new Vector3(GlobalPosition.X, _floorY - 0.03f, GlobalPosition.Z));
    }

    /// <summary>The ball at his head in the sand: the cap's while he is dazed, his whole head's while he is awake, none while he moves between the
    /// two, is hit, or leaves. The hose meets it at once (the roar's water); it is made SOLID to Mario once he is clear of it -- never switched on
    /// round him.</summary>
    private void HeadBlockTick()
    {
        if (_headBlock == null) return;
        if (!_buried || _block == BlockKind.None) { _headBlock.CollisionLayer = 0; _blockOn = BlockKind.None; return; }
        bool cap = _block == BlockKind.Cap;
        float r = cap ? CapBallRadius : HeadBallRadius;
        Vector3 centre = (cap ? CapSpot : HeadSpot) + Vector3.Up * (cap ? CapBallY : HeadBallY);
        if (_blockOn != _block) { _blockOn = _block; _headBall.Radius = r; _headBlock.CollisionLayer = SmsHiddenCoin.HideLayer; }
        _headBlock.GlobalPosition = centre;
        if ((_headBlock.CollisionLayer & 1u) != 0 || _mario == null) return;
        if ((_mario.GlobalPosition + Vector3.Up * 0.9f - centre).Length() > r + 0.75f) _headBlock.CollisionLayer = 1u | SmsHiddenCoin.HideLayer;
    }
}

/// <summary>SMS 348 / 349: the cave's Petey's head in the sand as Mario and the hose meet it -- a ball on the map's layer he cannot run through and can
/// stand on, and on the hose's own layer: it hands each of FLUDD's drops to the head (<see cref="SmsBossPakkun.HeadSprayed"/>). Built, sized and
/// moved by <see cref="SmsPeteyCaveBoss"/>.</summary>
public partial class SmsPeteyCaveHeadBlock : StaticBody3D, ISmsSprayTarget
{
    public SmsPeteyCaveBoss Boss;
    public int Hits { get; private set; }
    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Boss != null && IsInstanceValid(Boss) && Boss.HeadSprayed(hitPos);
    }
}

/// <summary>SMS 348: the body FLUDD's drops meet while the cave's Petey hovers -- his legs to his chest, on the hose's own layer (the hidden coins'
/// HideLayer, as his head's hit body is), so Mario passes through it. Built and moved by <see cref="SmsPeteyCaveBoss"/>; a drop on it is his FlySprayed.</summary>
public partial class SmsPeteyCaveFlyHit : AnimatableBody3D, ISmsSprayTarget
{
    public SmsPeteyCaveBoss Boss;
    public int Hits { get; private set; }
    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Boss != null && IsInstanceValid(Boss) && Boss.FlySprayed(hitPos);
    }
}
