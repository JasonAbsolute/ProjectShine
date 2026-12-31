using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 348 to 352: PETEY PIRANHA IN HIS CAVE -- the REMADE fight's loop (NOT the game's), on the game's Petey (<see cref="SmsBossPakkun"/>: his model, his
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
///   6. FROM THE AIR HE ATTACKS (350. Jaysonn, of the attack list: "yeah go ahead and build it all"). Hovering, after AttackAfterSeconds, he does
///      one of two, turn about (the balls first):
///      THE GOOP BALLS -- the game's own spit clip (fly_pollut), a ball of goop out of his mouth each time (SmsPeteyGoopBall): three in a row, five
///      with one hit point left, each thrown at where Mario stands as it leaves him, and where it will come down is a dark patch on the sand that
///      grows as it comes. It bursts, hurts Mario within BallHurtRadius and leaves a PUDDLE on the level's goop layer (the node Pollution of
///      PeteyCave.tscn): Mario slips in it and it costs him health to stand in, by the game's own rule, and FLUDD washes it away. Anything that is
///      not the flat sand -- the ledge, a stone, a trunk -- stops a ball: it bursts there and leaves nothing.
///      THE BODY SLAM -- he climbs to SlamHeight and comes over Mario, his shadow on the sand under him (its edge is where he will hurt); he hangs
///      (SlamHangSeconds: the moment to run), drops flat (the game's fall clips), and Mario under him is hurt and thrown clear. A WAVE OF SAND runs
///      out over the floor from where he lies (SmsCaveSandFx.Ring): on the sand it hurts; jump it, or be on the ledge or a stone. He gets up and
///      takes off again.
///      FLUDD knocks him down as before while he hovers and while he spits (not while he is up for the slam). Each round after the first -- a round
///      is a hit point taken off him -- everything of his from the air is RoundSpeedUp faster.
///   7. HE DIVES INTO THE SAND AND THROWS ROCKS UP OUT OF IT (351. Jaysonn: "yeah do the next ones! you can imeplement them all 351,352,353,354,";
///      Partners in Time's Petey "dives into the sand and ejects rocks"). From round DiveFromRound the dive is one of his attacks from the air --
///      the dive, the balls, the slam, turn about, begun again with each round, so a round opens with the dive. HOW HE DIVES TELLS HOW THE ROCKS
///      COME, turn about, the high one first:
///      HIGH -- he climbs to DiveHighHeight, hangs head down (DiveHangSeconds) and plunges straight in: the rocks are LOBBED, each onto a dark
///      patch on the sand (as the goop balls are): get off the patch.
///      LOW -- he gathers himself just over the sand (DiveGatherSeconds) and ploughs into it at a slant: the rocks ROLL over the floor at Mario,
///      a furrow of sand behind each: JUMP them (a rock is 2 x RockRadius tall), or be on the ledge, where they break.
///      Under the sand a heap of it runs with him toward Mario and stops TunnelStopShort from him (he backs off if he is nearer); there the rocks
///      come up (SmsPeteyRock: DiveRocks of them, DiveRocksLast with one hit point left; every other one is thrown ahead of a Mario who is
///      moving). The rocks thrown, he comes up there OUT OF BREATH: stuck and dazed for DiveBreathSeconds -- the pound's opening, without FLUDD.
///   8. HE SPITS SEEDS (351; Partners in Time's Petey spits seeds that sprout). Awake in the sand, from round SeedsFromRound, once each time he
///      wakes (SeedsAfterSeconds in, before his first roar) he tips his head back and spits SeedsPerSpit seeds (SmsPeteySeed: the fixed piranha's
///      own seed, large) onto the sand round Mario, SeedNearest to SeedFarthest from him and a piranha's width apart, each landing marked by a
///      small dark patch. A seed leaves a patch of goop and in it one of the game's FIXED PIRANHAS is planted (SmsStayPakkun, StayPakkun.tscn),
///      which by its own rules comes up out of goop when Mario is near, spits its three seeds at him, and at FLUDD's water or a stomp ducks under
///      and cleans its spot -- then it is cleared away. At most MaxPiranhas at once; they go with him when he bursts. A seed that meets anything
///      but the flat sand bursts and plants nothing.
///   9. THE PIT (352; Partners in Time's Petey goes "underground and swallowing the sand, trying to drag the Mario Bros. into his mouth. The
///      brothers have to jump up and down to not get consumed"). Awake in the sand, from round PitFromRound, once each time he wakes, when his
///      first roar would come, he throws his head back and lays his open mouth on the sand (the clip gape; he sinks to PitDepth) and the sand
///      round him RUNS IN to it: a whirl spreads from his mouth out to PitRadius in PitOpenSeconds -- the tell, the pull reaching as far as the
///      whirl has -- and pulls for PitSeconds (PitPullRim metres a second at its rim, PitPullCore at the mouth). It carries Mario only while
///      his feet are on the sand: run out of it, jump (in the air nothing pulls), or be on a stone or the ledge. Carried to PitMouthRadius
///      from the middle of the mouth he is GULPED (the clip gulp): the jaws shut on him, he is chewed three times and spat out, one hit point
///      the poorer. FLUDD's water in that open mouth chokes him by the roar's own rule (ChokeDrops): limp, sunk and dazed -- the pound's
///      opening. A pit that takes nobody dies away and he is awake as before.
///  10. THE LEAF SPIN (352; Paper Jam's Petey spins with his leaves out to grab one of the brothers, chomps and swallows him, and a spin
///      that is avoided leaves him dizzy on his back, his stomach open). From round SpinFromRound it is the first of his attacks from the air --
///      the spin, the dive, the balls, the slam. He comes down onto the sand winding himself up, his leaves wrapped round him (the game's own
///      tornado clip, held; SpinWindSeconds: the tell), then SPINS over the sand at Mario (the clip spin; SpinSpeed), a dark patch under him
///      showing how far his leaves reach (SpinGrabRadius). His way bends toward Mario only slowly (SpinTurnDegPerSecond): step aside and he
///      swings wide. His leaves on Mario: he is swept up and gulped, as in the pit. Anything upright in his way -- the ledge's face, a trunk,
///      a stone (SpinBodyRadius) -- and he is knocked ONTO HIS BACK (the game's own down clip), his NAVEL open for SpinDownSeconds: a ground
///      pound on it is a hit, by the game's own tumble, pound and hand-over, and the last one bursts him where he lies. So: lead him into the
///      ledge, or be on it. Nothing met in SpinSeconds, he runs down and takes off again.
/// The cages come in the pass after this one.
///
/// HOW. His clips in the sand are his own: fourteen new clips on his skeleton (PeteyCaveClips.res, written by tools/cave/gen_petey_buried_clips.gd -- the
/// game has none, its Petey never digs; the eleventh is 351's spit, the last three 352's gape, gulp and spin), added to his AnimationPlayer as the library "cave" and to the bck table after the game's 30, and cross-faded
/// (SetBckBlend). A clip only poses him; his depth while it plays is moved here (he comes up as he wakes, sinks as he goes limp). The base's two
/// hand-over points are named here (IdleNerve = the take-off, DieNerve = the burst). Flying and under the floor he is off the base's binder (no
/// gravity; under the floor his body meets nothing). While he hovers a tall hit body (FlyHit, on the hose's own layer) takes the drops; stuck, his
/// head is a ball Mario cannot run through and can stand on (BuriedHeadBlock: the cap while he is dazed, his whole head while he is awake), which
/// takes the hose's drops as well, and the sand is heaped round his neck (SandMound). The sand he throws up is SmsCaveSandFx. The level's
/// SmsPeteyCaveIntro leaves the music to him (its MusicWaitsForBoss).
/// The pit's whirl is a flat disc that only darkens the floor (Cave/CaveSandWhirl.gdshader, SmsCaveSandFx.Whirl), grains running in from its
/// rim; while he gapes there is no heap round his neck and his head stops the hose only, not Mario. In his mouth Mario is held as the room's
/// swallow holds him (HoldMario: out of sight, his controls and the camera held, nothing else can hurt him). For the spin his body meets
/// nothing (the spin looks for the ledge itself, SpinMeets), and his own piranhas never stop his body.
/// Place him ON THE SAND where he is to come up (he is hidden in play until then), facing where Mario will be.
/// Knobs: the groups "The cave fight (348)", "Stuck in the sand (349)", "FLUDD's two boxes (349)", "His attacks from the air (350)" (AirAttacks
/// off = 349's loop alone; OnlyAttack = one of them, to look at it), "His dive and its rocks (351)" (DiveFromRound; DiveKinds = one of the two
/// dives, to look at it), "His seeds (351)" (SeedsFromRound), "His pit in the sand (352)" (PitFromRound) and "His leaf spin (352)"
/// (SpinFromRound; OnlyAttack = SpinOnly to look at it in any round). Readouts for the drives: NerveNameNow (the
/// base), Rises, Hovers, Falls, Burials, Wakes, Snaps, SnapUps, Bites, Roars, Chokes, HeadPounds, Sinks, DigOuts, ClearThrows, HasBurst, FlyHitsNow /
/// FlyHitsTotal, HeadDrops / ChokeDropsNow, HeightNow, BuriedNow, DazedLeftSeconds, AwakeForSeconds, MoundNow, HeadBlocks, CapSpotNow / BiteSpotNow /
/// SnapSpotNow / HeadSpotNow, HeadHintsSaid / HintBoxNow (and the base's HintsShown / LastHint), MusicStarted; and of 350 RoundNow, Spits,
/// BallsLaunched / BallsLanded / BallsBlocked / BallsOnMario / BallsLost / BallsHurt, Puddles, LastBallSpot / LastBallEnding / LastBallTarget,
/// MouthSpotNow, GoopDegree / GoopAt, Slams, SlamPhaseNow, SlamHits, ShadowOn / ShadowSpotNow, RingRadiusNow / RingSpotNow, RingHits, RingsCleared;
/// and of 351 Dives, DivePhaseNow, DiveHighNow, TunnellingNow, RocksThrown / RocksLanded / RocksBroken / RocksOnMario / RocksSpent / RocksHurt,
/// LastRockSpot / LastRockEnding / LastRockTarget, SeedSpits, SeedsThrown / SeedsLanded / SeedsLost, LastSeedSpot, PiranhasNow / PiranhasPlanted /
/// PiranhasCleared, PiranhaAt; and of 352 Pits, PitsRunOut, PitPhaseNow, PitRadiusNow, PitSpotNow, PitPullingNow, PitPulledMetres, Gulps,
/// MarioHeldNow, Spins, SpinPhaseNow, SpinWayNow, SpinCatches, SpinCrashes, LastCrashSpot, SpinsRunOut (and the base's HipDrops,
/// NavelPosMetres, WeakPointNow for the pound on his navel).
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

    [ExportGroup("His attacks from the air (350)")]
    /// <summary>Hovering, he attacks: goop balls and the body slam, turn about. Off = he only hovers (HoverSeconds) and flies on, as in 348.</summary>
    [Export] public bool AirAttacks = true;
    public enum AirAttack { Both, GoopBallsOnly, SlamOnly, DiveOnly, SpinOnly }
    /// <summary>Which of them: all that the round has, turn about (the fight; "Both" is 350's name for it), or one only (to try it).</summary>
    [Export] public AirAttack OnlyAttack = AirAttack.Both;
    /// <summary>Seconds he hovers at a spot before he attacks: the time FLUDD has him to itself.</summary>
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds = 3.0f;
    /// <summary>GOOP BALLS: how many he spits in a row with 3 and with 2 hit points left, and with 1.</summary>
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBalls = 3;
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBallsLast = 5;
    /// <summary>A ball's flight, the time the player has to move: seconds for a throw of no length, and seconds more for each metre it has
    /// to go (10 m: 0.9 + 0.3 = 1.2 s).</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float BallSeconds = 0.9f;
    [Export(PropertyHint.Range, "0,0.2,0.005")] public float BallSecondsPerMetre = 0.03f;
    /// <summary>The ball's radius (metres); how far round where it lands it hurts; the width of the puddle it leaves, in the game's units (74 to
    /// the metre: 380 is 5 m).</summary>
    [Export(PropertyHint.Range, "0.3,2,0.05")] public float BallRadius = 0.85f;
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float BallHurtRadius = 2.0f;
    [Export(PropertyHint.Range, "64,800,8")] public float BallPuddleUnits = 380f;
    /// <summary>THE BODY SLAM: how high he climbs (his feet over the sand, metres); how fast he, and his shadow on the sand, follow Mario
    /// (metres a second: Mario sprints at 12.9); for how long once he is up there; and how long he hangs still before he drops.</summary>
    [Export(PropertyHint.Range, "6,20,0.5")] public float SlamHeight = 12f;
    [Export(PropertyHint.Range, "2,16,0.5")] public float SlamChaseSpeed = 9f;
    [Export(PropertyHint.Range, "0.3,6,0.1")] public float SlamAimSeconds = 1.4f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float SlamHangSeconds = 0.5f;
    /// <summary>Where he lands: how far round it his body hits Mario. The wave of sand that runs out from there: from this radius to that, at
    /// this many metres a second; how near its crest it hurts, and how high over the sand Mario's feet have to be to clear it (a jump does;
    /// so do the ledge and any stone).</summary>
    [Export(PropertyHint.Range, "2,8,0.1")] public float SlamRadius = 4.0f;
    [Export(PropertyHint.Range, "1,10,0.5")] public float RingFromRadius = 3f;
    [Export(PropertyHint.Range, "10,60,1")] public float RingToRadius = 34f;
    [Export(PropertyHint.Range, "4,40,0.5")] public float RingSpeed = 14f;
    [Export(PropertyHint.Range, "0.3,3,0.1")] public float RingBand = 1.0f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float RingClearHeight = 0.5f;
    /// <summary>Each round after the first (two hit points left, then one) his attacks are this much faster -- the spit, the balls, his chase,
    /// the wave -- and his waits (before an attack, aiming, hanging) that much shorter. 0.12: 12 % in round 2, 24 % in round 3.</summary>
    [Export(PropertyHint.Range, "0,0.5,0.01")] public float RoundSpeedUp = 0.12f;
    /// <summary>A ball's burst, from the game's own bank (empty = none).</summary>
    [Export] public string BallSe = "MSD_SE_BS_BSPAKU_POLLUT_GND";

    [ExportGroup("His dive and its rocks (351)")]
    /// <summary>THE DIVE joins his attacks from the air from this round on (1 = from the start; 4 = never). A round is a hit point off him.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int DiveFromRound = 2;
    public enum DiveKind { Both, HighOnly, LowOnly }
    /// <summary>How he dives, which is how the rocks come: HIGH -- he climbs, hangs and plunges straight down -- and the rocks are LOBBED onto
    /// marked spots; LOW -- he gathers himself low over the sand and ploughs into it at a slant -- and the rocks ROLL over the floor, to be
    /// jumped. Both = turn about, the high one first.</summary>
    [Export] public DiveKind DiveKinds = DiveKind.Both;
    /// <summary>The high dive: how high he climbs (his feet over the sand, metres) and how long he hangs there head down before he plunges.
    /// The low dive: how long he gathers himself, and how fast he goes forward into the sand (metres a second).</summary>
    [Export(PropertyHint.Range, "5,16,0.5")] public float DiveHighHeight = 9f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float DiveHangSeconds = 0.45f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float DiveGatherSeconds = 0.55f;
    [Export(PropertyHint.Range, "4,25,0.5")] public float DiveLowSpeed = 13f;
    /// <summary>Under the sand he goes for Mario, a heap of sand running over him: metres a second, how far from Mario he stops (the rocks
    /// come out there, and there he comes up), and the least and the most seconds he is on his way.</summary>
    [Export(PropertyHint.Range, "2,20,0.5")] public float TunnelSpeed = 8f;
    [Export(PropertyHint.Range, "3,16,0.5")] public float TunnelStopShort = 8f;
    [Export(PropertyHint.Range, "0.2,4,0.1")] public float TunnelLeastSeconds = 1.0f;
    [Export(PropertyHint.Range, "1,10,0.1")] public float TunnelMostSeconds = 4.0f;
    /// <summary>THE ROCKS: how many with 2 hit points left (or more) and with 1; seconds between two that are lobbed, and between two that roll
    /// (a rolled one has to be jumped: a second apart leaves time to land).</summary>
    [Export(PropertyHint.Range, "1,10,1")] public int DiveRocks = 4;
    [Export(PropertyHint.Range, "1,10,1")] public int DiveRocksLast = 6;
    [Export(PropertyHint.Range, "0.15,2,0.05")] public float RockLobEverySeconds = 0.45f;
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float RockRollEverySeconds = 1.1f;
    /// <summary>A lobbed rock's flight (the time to get off its mark) and how far round its landing it hurts; a rolled rock's speed (metres a
    /// second: Mario sprints at 12.9); a rock's radius (a rolled one is twice that tall: a held jump clears 3 m).</summary>
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float RockLobSeconds = 1.25f;
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float RockHurtRadius = 1.8f;
    [Export(PropertyHint.Range, "3,25,0.5")] public float RockRollSpeed = 11f;
    [Export(PropertyHint.Range, "0.3,1.6,0.05")] public float RockRadius = 0.8f;
    /// <summary>The rocks thrown, he comes up where he is OUT OF BREATH: stuck and dazed, as after a knock-down, for this long -- the opening.</summary>
    [Export(PropertyHint.Range, "1,20,0.5")] public float DiveBreathSeconds = 6f;
    /// <summary>The sounds of it, from the game's own bank (empty = none): his voice as he sets himself to dive, each rock he throws up, and a
    /// rock breaking (his own landing's thud, played higher and softer).</summary>
    [Export] public string DiveSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", RockSe = "MSD_SE_BS_BSPAKU_SWING", RockBreakSe = "MSD_SE_BS_BSPAKU_FALL_END";

    [ExportGroup("His seeds (351)")]
    /// <summary>THE SEEDS: awake in the sand he spits them from this round on (1 = from the start; 4 = never), once each time he wakes.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int SeedsFromRound = 2;
    /// <summary>Seconds awake before he spits them; how many (the clip has three spits); how far from Mario each comes down (least, most), its
    /// flight, and the width of the goop it leaves (the game's units, 74 to the metre: the piranha cleans 160 of it when it is hit).</summary>
    [Export(PropertyHint.Range, "0.2,10,0.1")] public float SeedsAfterSeconds = 1.2f;
    [Export(PropertyHint.Range, "1,3,1")] public int SeedsPerSpit = 3;
    [Export(PropertyHint.Range, "2,12,0.5")] public float SeedNearest = 5f;
    [Export(PropertyHint.Range, "3,16,0.5")] public float SeedFarthest = 8f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float SeedSeconds = 1.3f;
    [Export(PropertyHint.Range, "96,480,8")] public float SeedPuddleUnits = 240f;
    /// <summary>The most piranhas of his in the cave at once: with that many up he spits none.</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int MaxPiranhas = 3;
    /// <summary>What a seed plants: the game's fixed piranha (it comes up out of goop when Mario is near, spits three seeds, and ducks under at
    /// water or a stomp, cleaning its spot).</summary>
    [Export] public PackedScene PiranhaScene;
    /// <summary>The sounds of it, from the game's own bank (empty = none): each spit (the game's own for his goop ball), and a seed going into
    /// the sand (the fixed piranha's own seed sinking).</summary>
    [Export] public string SeedSe = "MSD_SE_BS_BSPAKU_SHOOT", SeedLandSe = "MSD_SE_EN_PAKKUN_SEED_SINK";

    [ExportGroup("His pit in the sand (352)")]
    /// <summary>THE PIT: awake in the sand he opens it from this round on (1 = from the start; 4 = never), once each time he wakes, when
    /// his first roar would come.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int PitFromRound = 3;
    /// <summary>How far from his mouth the sand runs in (metres: the whirl's rim is where the pull begins); seconds it takes to spread that
    /// far (the tell: the pull grows with it); seconds it then pulls; seconds it takes to die away.</summary>
    [Export(PropertyHint.Range, "5,20,0.5")] public float PitRadius = 11f;
    [Export(PropertyHint.Range, "0.3,4,0.1")] public float PitOpenSeconds = 1.2f;
    [Export(PropertyHint.Range, "1,15,0.5")] public float PitSeconds = 5f;
    [Export(PropertyHint.Range, "0.2,3,0.1")] public float PitCloseSeconds = 0.7f;
    /// <summary>How fast the sand carries Mario toward the mouth (metres a second) at the rim and at the mouth -- only while his feet are on
    /// the sand: not in the air, not on stone or the ledge. (He runs at 12.9.)</summary>
    [Export(PropertyHint.Range, "0.5,12,0.1")] public float PitPullRim = 3f;
    [Export(PropertyHint.Range, "1,14,0.1")] public float PitPullCore = 9f;
    /// <summary>How near the middle of his mouth Mario is taken (metres), and how deep in the sand Petey sits while he gapes (at 7.2 his
    /// lower jaw is under the sand and his upper jaw stands 5 m over it).</summary>
    [Export(PropertyHint.Range, "1,5,0.1")] public float PitMouthRadius = 2.2f;
    [Export(PropertyHint.Range, "6.4,9,0.1")] public float PitDepth = 7.2f;
    /// <summary>THE GULP (the pit's and the spin's): how hard he spits Mario out again (the game's units a tick, as the bite's throw).</summary>
    [Export(PropertyHint.Range, "10,80,1")] public float GulpThrowSpeed = 40f;
    /// <summary>The sounds of it, from the game's own bank (empty = none): the pit opening (his roar's voice, deeper), his jaws shutting on
    /// Mario (his bite's), his chewing (the game's own swallow), his spitting him out (the game's own for his goop).</summary>
    [Export] public string PitSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", GulpSe = "MSD_SE_BS_BSPAKU_SWING", ChewSe = "MSD_SE_BS_BSPAKU_SWALLOW", GulpSpitSe = "MSD_SE_BS_BSPAKU_VO_HAKU";

    [ExportGroup("His leaf spin (352)")]
    /// <summary>THE SPIN joins his attacks from the air from this round on (1 = from the start; 4 = never): the round opens with it.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int SpinFromRound = 3;
    /// <summary>Seconds he winds himself up, his leaves wrapped round him, as he comes down onto the sand (the tell); the most seconds he
    /// spins if nothing stops him.</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float SpinWindSeconds = 0.9f;
    [Export(PropertyHint.Range, "2,20,0.5")] public float SpinSeconds = 8f;
    /// <summary>How fast he goes over the sand (metres a second: Mario runs at 12.9, and each round after the first Petey is RoundSpeedUp
    /// faster); how fast his way bends toward Mario (degrees a second: the less, the wider he swings past a Mario who steps aside); how
    /// many times a second he turns round.</summary>
    [Export(PropertyHint.Range, "4,20,0.5")] public float SpinSpeed = 11.5f;
    [Export(PropertyHint.Range, "10,180,5")] public float SpinTurnDegPerSecond = 50f;
    [Export(PropertyHint.Range, "0.5,4,0.1")] public float SpinTurnsPerSecond = 1.8f;
    /// <summary>How far from his middle his leaves catch Mario (metres: the dark patch under him has this edge) and how high off the sand
    /// they still catch him (the ledge is over it); how far from his middle he meets the ledge's face, a trunk or a stone -- his leaves'
    /// tips: it knocks him onto his back.</summary>
    [Export(PropertyHint.Range, "1.5,6,0.1")] public float SpinGrabRadius = 3.8f;
    [Export(PropertyHint.Range, "0.5,4,0.1")] public float SpinGrabHeight = 1.6f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float SpinBodyRadius = 3.4f;
    /// <summary>Knocked onto his back his NAVEL is open for this long (the game's own tumble, its pound and its hand-over): a ground pound
    /// on it is a hit.</summary>
    [Export(PropertyHint.Range, "2,20,0.5")] public float SpinDownSeconds = 7f;
    /// <summary>The sounds of it, from the game's own bank (empty = none): his voice as he winds up, each turn of his leaves, and his
    /// meeting the stone.</summary>
    [Export] public string SpinSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", SpinTurnSe = "MSD_SE_BS_BSPAKU_SWING", CrashSe = "MSD_SE_BS_BSPAKU_FALL_END";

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

    public const string CaveBuildMarker = "SMS352_PETEY_CAVE_PIT_SPIN";
    /// <summary>The fall out of the air: metres a second squared, and the kick up as the water knocks him (metres a second); the speeds he comes up to
    /// the surface and goes under at; how far under his dazed depth a pound sends him (the yell's open mouth is 4 m over the sand).</summary>
    private const float DropGravity = 34f, DropKick = 8f, TakeOffSpeed = 8f, SurfaceSpeed = 9f, SinkSpeed = 9f, SinkExtra = 5f;
    /// <summary>The spit (the game's fly_pollut clip, 173 frames): the frame the ball leaves him (the game's own: tick 168 of its nerve), and for
    /// the balls after the first the frame he goes back from (his mouth shutting) and to (he begins to curl up again): 66 frames, 1.1 s a ball.
    /// The slam: metres a second he climbs at, metres a second squared he drops at, and how much faster than the game's his two clips on the
    /// sand run (flat on it, getting up).</summary>
    private const float SpitFrame = 84f, SpitAgainFrom = 112f, SpitAgainTo = 46f, SlamClimbSpeed = 10f, SlamGravity = 55f, SlamFlatRate = 1.5f, SlamGetUpRate = 1.3f;
    private const int UnderTicks = 72;
    /// <summary>The moments inside the buried clips that the fight reads, in seconds: kept in step by hand with the MARKS of
    /// tools/cave/gen_petey_buried_clips.gd, which writes the clips.</summary>
    public static class CaveClipMarks
    {
        public const float SnapShut = 0.40f, SnapUpShut = 0.31f, RoarOpenFrom = 0.40f, RoarOpenTo = 1.75f, WakeUpFrom = 0.15f, WakeUpTo = 0.60f, ChokeSinkFrom = 0.95f;
        /// <summary>351, the spit: the first seed leaves his mouth here, each of the next this long after the one before; the clip has this many.</summary>
        public const float SpitFirst = 0.50f, SpitEvery = 0.42f;
        public const int SpitCount = 3;
        /// <summary>352, the gulp: his jaws are shut over Mario from here (he is hidden), and here he spits him out.</summary>
        public const float GulpShut = 0.10f, GulpSpit = 1.45f;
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
    private static readonly string[] CaveClips = { "idle", "dazed", "wake", "snap", "snapup", "roar", "choke", "squash", "swell", "digout", "spit", "gape", "gulp", "spin" };
    /// <summary>The buried clips in his bck table: after the game's 30 (BckCave = 30 = the game's count), in CaveClips' order.</summary>
    public const int BckCave = 30, BckCaveIdle = BckCave, BckCaveDazed = BckCave + 1, BckCaveWake = BckCave + 2, BckCaveSnap = BckCave + 3, BckCaveSnapUp = BckCave + 4,
        BckCaveRoar = BckCave + 5, BckCaveChoke = BckCave + 6, BckCaveSquash = BckCave + 7, BckCaveSwell = BckCave + 8, BckCaveDigOut = BckCave + 9, BckCaveSpit = BckCave + 10,
        BckCaveGape = BckCave + 11, BckCaveGulp = BckCave + 12, BckCaveSpin = BckCave + 13;
    private string[] _names; private int[] _frames; private bool[] _loops;
    protected override string[] BckNames => _names ?? base.BckNames;
    protected override int[] BckFrames => _frames ?? base.BckFrames;
    protected override bool[] BckLoops => _loops ?? base.BckLoops;

    // ------------------------------------------------------------------------------------------------------------------ the nerves
    protected const int NerveCaveHidden = NerveSpecies + 20, NerveCaveRise = NerveSpecies + 21, NerveCaveTakeOff = NerveSpecies + 22, NerveCaveFly = NerveSpecies + 23,
        NerveCaveHover = NerveSpecies + 24, NerveCaveDrop = NerveSpecies + 25, NerveCaveDazed = NerveSpecies + 26, NerveCaveWake = NerveSpecies + 27,
        NerveCaveAwake = NerveSpecies + 28, NerveCaveSnap = NerveSpecies + 29, NerveCaveSnapUp = NerveSpecies + 30, NerveCaveRoar = NerveSpecies + 31,
        NerveCaveChoke = NerveSpecies + 32, NerveCaveSquash = NerveSpecies + 33, NerveCaveSink = NerveSpecies + 34, NerveCaveDigOut = NerveSpecies + 35,
        NerveCaveBurst = NerveSpecies + 36, NerveCaveSpit = NerveSpecies + 37, NerveCaveSlam = NerveSpecies + 38, NerveCaveDive = NerveSpecies + 39,
        NerveCaveSeeds = NerveSpecies + 40, NerveCavePit = NerveSpecies + 41, NerveCaveGulp = NerveSpecies + 42, NerveCaveSpin = NerveSpecies + 43,
        NerveCaveCrash = NerveSpecies + 44;
    private static readonly string[] CaveNames = { "CaveHidden", "CaveRise", "CaveTakeOff", "CaveFly", "CaveHover", "CaveDrop", "CaveDazed", "CaveWake", "CaveAwake", "CaveSnap",
        "CaveSnapUp", "CaveRoar", "CaveChoke", "CaveSquash", "CaveSink", "CaveDigOut", "CaveBurst", "CaveSpit", "CaveSlam", "CaveDive", "CaveSeeds",
        "CavePit", "CaveGulp", "CaveSpin", "CaveCrash" };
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
    /// <summary>The body of his buried head (a seed leaves his mouth inside it and is not stopped by it).</summary>
    public Rid HeadBlockRid => _headBlock != null ? _headBlock.GetRid() : new Rid();
    /// <summary>The ball at his buried head is solid to Mario now.</summary>
    public bool HeadBlocks => _headBlock != null && (_headBlock.CollisionLayer & 1u) != 0;
    /// <summary>On the sand: the middle of the cap (the pound's spot), where the bite forward shuts, the middle of his head awake.</summary>
    public Vector3 CapSpotNow => CapSpot;
    public Vector3 BiteSpotNow => BiteSpot;
    public Vector3 HeadSpotNow => HeadSpot;
    /// <summary>Where the bite forward under way (or the last one) lands: fixed as it begins.</summary>
    public Vector3 SnapSpotNow => _snapAt;
    /// <summary>350. The round: 1 with all three hit points, 2 with two, 3 with one.</summary>
    public int RoundNow => 4 - Math.Clamp(_hp, 1, 3);
    /// <summary>350, the goop balls: his volleys; the balls spat; how each ended -- on the sand, blocked by stone, on Mario in the air, lost; those
    /// that hurt Mario; the puddles left; where the last one ended, how, and where it was aimed; where a ball leaves him now.</summary>
    public int Spits { get; private set; }
    public int BallsLaunched { get; private set; }
    public int BallsLanded { get; private set; }
    public int BallsBlocked { get; private set; }
    public int BallsOnMario { get; private set; }
    public int BallsLost { get; private set; }
    public int BallsHurt { get; private set; }
    public int Puddles { get; private set; }
    public Vector3 LastBallSpot { get; private set; }
    public string LastBallEnding { get; private set; } = "";
    public Vector3 LastBallTarget { get; private set; }
    public Vector3 MouthSpotNow => MouthSpot();
    /// <summary>350, the goop on the cave's floor: how much there is (the layers' painted texels), and whether there is some at a point.</summary>
    public int GoopDegree => SmsPollutionMap.PollutionDegree();
    public bool GoopAt(Vector3 p) => SmsPollutionMap.IsPolluted(p);
    /// <summary>350, the body slam: his slams; where it is at (0 climbing, 1 over Mario, 2 hanging, 3 dropping, 4 on the sand; -1 = none); those
    /// that landed on Mario; his shadow on the sand; the wave -- its radius now (0 = none), its middle, the times it hit Mario and the times
    /// it passed under him.</summary>
    public int Slams { get; private set; }
    public int SlamPhaseNow => _cur == NerveCaveSlam ? _slamPhase : -1;
    public int SlamHits { get; private set; }
    public bool ShadowOn => _shadow != null && IsInstanceValid(_shadow);
    public Vector3 ShadowSpotNow => ShadowOn ? _shadow.GlobalPosition : Vector3.Zero;
    public float RingRadiusNow => _ringOn ? RingFromRadius + _ringSpeed * (_tickCount - _ringTick0) / SmsUnits.TicksPerSecond : 0f;
    public Vector3 RingSpotNow => _ringAt;
    public int RingHits { get; private set; }
    public int RingsCleared { get; private set; }
    /// <summary>351, the dive: his dives; where it is at (0 setting himself, 1 hanging or gathering, 2 going in, 3 under the sand on his way, 4
    /// throwing the rocks up; -1 = none); whether the one under way (or the last) was the HIGH one; whether he is under the sand on his way.
    /// The rocks: those thrown; how each ended -- on the ground, broken against something upright, on Mario, rolled out; those that hurt
    /// Mario; where the last ended, how, and where it was sent.</summary>
    public int Dives { get; private set; }
    public int DivePhaseNow => _cur == NerveCaveDive ? _divePhase : -1;
    public bool DiveHighNow => _diveHigh;
    public bool TunnellingNow => _tunnel;
    public int RocksThrown { get; private set; }
    public int RocksLanded { get; private set; }
    public int RocksBroken { get; private set; }
    public int RocksOnMario { get; private set; }
    public int RocksSpent { get; private set; }
    public int RocksHurt { get; private set; }
    public Vector3 LastRockSpot { get; private set; }
    public string LastRockEnding { get; private set; } = "";
    public Vector3 LastRockTarget { get; private set; }
    /// <summary>351, the seeds: the times he spat them; the seeds thrown, those that went into the sand and those that burst on something
    /// else; his piranhas in the cave now, those planted in all and those cleared away (hit, their spot clean); where the last seed landed;
    /// the i-th piranha's node (null = none), for a drive.</summary>
    public int SeedSpits { get; private set; }
    public int SeedsThrown { get; private set; }
    public int SeedsLanded { get; private set; }
    public int SeedsLost { get; private set; }
    public int PiranhasNow => _piranhas.Count;
    public int PiranhasPlanted { get; private set; }
    public int PiranhasCleared { get; private set; }
    public Vector3 LastSeedSpot { get; private set; }
    public Node3D PiranhaAt(int i) => i >= 0 && i < _piranhas.Count ? _piranhas[i] : null;
    /// <summary>352, the pit: the times he opened it, and the times it ran its time out with nobody taken; where it is at (0 opening, 1
    /// pulling, 2 dying away; -1 = none); how far out its rim is now (0 = none) and its middle on the sand; whether the sand is carrying
    /// Mario now, and how far it has carried him in all. The gulp: the times he took Mario in his mouth; whether he has hold of him now.</summary>
    public int Pits { get; private set; }
    public int PitsRunOut { get; private set; }
    public int PitPhaseNow => _cur == NerveCavePit ? _pitPhase : -1;
    public float PitRadiusNow => _pitGrow > 0f ? PitRadius * (0.15f + 0.85f * _pitGrow) : 0f;
    public Vector3 PitSpotNow => PitSpot;
    public bool PitPullingNow { get; private set; }
    public float PitPulledMetres { get; private set; }
    public int Gulps { get; private set; }
    public bool MarioHeldNow => _holding;
    /// <summary>352, the spin: his spins; where it is at (0 winding up, 1 spinning, 2 running down, 3 Mario swept up to his mouth; -1 =
    /// none); the way he is going; the times his leaves caught Mario, the times he met something upright (and where), and the times he
    /// ran down untouched. (A pound on his navel is the base's HipDrops.)</summary>
    public int Spins { get; private set; }
    public int SpinPhaseNow => _cur == NerveCaveSpin ? _spinPhase : -1;
    public Vector3 SpinWayNow => _spinDir;
    public int SpinCatches { get; private set; }
    public int SpinCrashes { get; private set; }
    public Vector3 LastCrashSpot { get; private set; }
    public int SpinsRunOut { get; private set; }
    /// <summary>The times FLUDD said his two boxes, and the box that is up now ("" = none).</summary>
    public int HeadHintsSaid { get; private set; }
    public string HintBoxNow => _boxUp ? _boxText : "";
    public bool MusicStarted => _musicStarted;
    public Vector3 FlyGoalNow => _flyGoal;

    private enum BlockKind { None, Cap, Head, Gape }
    private SmsPeteyCaveIntro _intro;
    private AnimatableBody3D _bodyNode, _headNode; private uint _bodyLayer;
    private SmsPeteyCaveFlyHit _flyHit; private MeshInstance3D _mound; private StaticBody3D _headBlock; private SphereShape3D _headBall;
    private BlockKind _block, _blockOn;
    private float _floorY, _riseFrom, _dropV, _moundNow, _dazedFor, _swell;
    private int _hiddenTicks, _flyHits, _flyHitTimer, _dropPhase, _dropT, _dazedTicks, _awakeTicks, _roarFrom, _snapFrom, _chokeDrops, _missedBurials;
    private bool _buried, _splashed, _musicStarted, _bit, _headPoundCounted, _roarFirst;
    private Vector3 _flyGoal, _flyFrom, _snapAt;
    private readonly Queue<string> _boxes = new(); private bool _boxUp; private string _boxText = ""; private float _boxLeft;
    // 350: the attacks from the air
    private Skeleton3D _caveSkel; private int _jawUpBone = -1, _jawLowBone = -1;
    private int _airAttacks, _ballsLeft, _slamPhase, _slamT, _ringTick0;
    private bool _spat, _goopLooked, _solidPending, _ringOn, _ringDone;
    private Texture2D _goopSkin; private Color _goopDark = SmsCaveSandFx.Goop, _goopPale = SmsCaveSandFx.GoopPale;
    private MeshInstance3D _shadow; private Vector3 _ringAt; private float _ringSpeed;
    // 351: the dive, its rocks, the seeds
    private const string DefaultPiranha = "res://assets/Sms/Enemy/StayPakkun/StayPakkun.tscn";
    /// <summary>The low dive: his feet over the sand while he gathers himself, metres a second he comes down to that, and metres a second he
    /// sinks as he ploughs in. Seconds a piranha of his lies under a clean spot before it is cleared away.</summary>
    private const float DiveLowHeight = 0.9f, DiveSettleSpeed = 5f, DiveLowSink = 6.5f, PiranhaClearSeconds = 2.0f;
    private int _rosterRound, _divePhase, _diveT, _diveCount, _rocksLeft, _rockT, _rocksOfDive, _seedsLeft, _seedsOfSpit;
    private bool _diveHigh, _tunnel, _dropJoin, _seededThisWake;
    private float _dazedNext;
    private Vector3 _diveDir;
    private readonly List<SmsStayPakkun> _piranhas = new(); private readonly List<float> _piranhaIdle = new();
    // 352: the pit, the gulp, the spin
    /// <summary>MEASURED on the gape clip at 7.2 m (buried349.gd, B349_MEASURE=1): his head is thrown back, and the inside of his open mouth
    /// runs from 0.8 m ahead of where he stands to 4.4 m behind it -- its middle on the sand is PitBack BEHIND him. The ball the hose meets
    /// while he gapes: its middle that much farther back and that high, and its radius.
    /// The spin: metres a second he comes down onto the sand; the bck frame of the game's tornado clip the wind-up is held at (his leaves
    /// wrapped round him: its first second); seconds a caught Mario takes from the sand up to his mouth. The crash: the bck frame of the
    /// game's down clip it begins at (he is reeling already) and the frame he hits the sand on his back (the game's own tick 336); metres
    /// a second he is thrown back off what he met.</summary>
    private const float PitBack = 1.6f, GapeBallBack = 0.6f, GapeBallY = 1.2f, GapeBallRadius = 3.0f;
    private const float SpinLandSpeed = 4f, SpinWindToFrame = 30f, SpinScoopSeconds = 0.32f, CrashFromFrame = 120f, CrashDownFrame = 168f, CrashBackSpeed = 7f;
    private int _pitPhase, _pitT, _gulpState, _spinPhase, _spinT, _spinHalfTurns;
    private bool _pitThisWake, _holding, _crashed;
    private float _pitGrow, _chokeFrom, _gulpFrom, _spinRate, _spinTurned;
    private Vector3 _spinDir = new(0f, 0f, 1f), _scoopFrom, _crashAt;
    private Node3D _whirl, _spinDust;
    private Vector3 PitSpot => FloorSpot - Fwd * PitBack;

    protected override void Init()
    {
        AddCaveClips();                                         // before the base's own Init and the clip check: the bck table is the game's 30 and these ten
        base.Init();
        RelaunchTicks = -1;                                     // beaten, he is gone for good (a relaunch would start the fight over)
        SpitsWater = false;                                     // (352: the game's navel pound makes him spit out the water he swallowed; in the cave he swallows none)
        _floorY = GlobalPosition.Y;
        _intro = IntroPath != null && !IntroPath.IsEmpty ? GetNodeOrNull<SmsPeteyCaveIntro>(IntroPath) : null;
        _bodyNode = GetNodeOrNull<AnimatableBody3D>("BodyCol"); _headNode = GetNodeOrNull<AnimatableBody3D>("HeadPart");
        _bodyLayer = _bodyNode != null ? _bodyNode.CollisionLayer : 0u;
        if (_model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _caveSkel = n as Skeleton3D; break; }
        if (_caveSkel != null) { _jawUpBone = _caveSkel.FindBone("jnt_uwaago2"); _jawLowBone = _caveSkel.FindBone("jnt_sitaago2"); }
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
        DropShadow();                                           // (his shadow on the sand is the level's child, not his)
        ReleaseMario();                                         // (352: a Mario he has in his mouth is never left hidden and held)
        if (_whirl != null && IsInstanceValid(_whirl)) _whirl.QueueFree();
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
        PiranhaTick((float)delta);
        PitTick((float)delta);
    }

    /// <summary>The hover's count runs down when the water has stopped.</summary>
    protected override void MoveObjectPre()
    {
        base.MoveObjectPre();
        if (_flyHitTimer > 0) _flyHitTimer--;
        else if (_flyHits > 0 && (_tickCount & 3) == 0) _flyHits--;
        RingTick();
        // flat on the sand after a slam his body is solid to Mario -- once Mario is clear of it (never switched on round him)
        if (_solidPending && _mario != null && Flat(_mario.GlobalPosition - FloorSpot).Length() > SlamRadius + 0.8f) { SolidBody(true); _solidPending = false; }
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
        // (352: his PIT's open mouth takes the water as his roar's does -- the same count, the same rule)
        if ((_cur != NerveCaveRoar && _cur != NerveCavePit) || Weak != WeakPoint.Mouth || _mario == null) return true;
        Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
        if (MathF.Abs(AngleDiff(YawOf(toMario), _yaw)) > RoarMouthAngle) return true;
        _chokeDrops++;
        if (WaterHitMarks && _chokeDrops % 3 == 0) SmsWaterHitMarks.Emit(this, hitPosMetres);
        if (_chokeDrops >= ChokeDrops)
        {
            Weak = WeakPoint.None; Chokes++;
            _stack.Clear(); SetNext(NerveCaveChoke);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: CHOKES on the water ({_chokeDrops} drops in his {(_prev == NerveCavePit ? "gaping" : "roaring")} mouth)");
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

            case NerveCaveHover:                                 // the game's Hover: WEAK_POINT_FLY, the hover timer -- and from here he attacks (350)
            {
                if (_time == 0) { ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.Fly; Hovers++; }
                TurnToMario(1f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (AirAttacks && _mario != null)
                {
                    if (_time < (int)(AttackAfterSeconds / Haste * SmsUnits.TicksPerSecond)) return false;
                    PushAfterCurrent(NextAirAttack());
                    return true;
                }
                if (_time >= (int)(HoverSeconds * SmsUnits.TicksPerSecond)) { Weak = WeakPoint.None; PushAfterCurrent(NerveCaveFly); return true; }
                return false;
            }

            case NerveCaveSpit:                                  // GOOP BALLS: the game's fly_pollut clip, its spit done several times over. FLUDD can still knock him down
            {
                if (_time == 0)
                {
                    SetBck(BckFlyPollut);
                    if (_anim != null) _anim.SpeedScale *= Haste;
                    OffBinder(); Weak = WeakPoint.Fly; Spits++;
                    _ballsLeft = RoundNow >= 3 ? GoopBallsLast : GoopBalls; _spat = false;
                }
                TurnToMario(1.2f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                float f = BckFrame();
                if (!_spat && f >= SpitFrame) { _spat = true; _ballsLeft--; LaunchBall(); }
                else if (_spat && _ballsLeft > 0 && f >= SpitAgainFrom) { SeekBck(SpitAgainTo); _spat = false; }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveFly);
                return true;
            }

            case NerveCaveSlam:                                  // THE BODY SLAM: up, his shadow over Mario, he hangs, drops flat on the sand, and a wave of it runs out
            {
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Slams++;
                    _slamPhase = 0; _slamT = 0; _dropV = 0f;
                    DropShadow();
                    _shadow = SmsCaveSandFx.Blot(FxParent, 0.3f);
                }
                float tps = SmsUnits.TicksPerSecond;
                switch (_slamPhase)
                {
                    case 0:                                                           // climbing, and after Mario already
                    case 1:                                                           // up there: over Mario for SlamAimSeconds
                    {
                        Vector3 to = InRoom(_mario != null ? _mario.GlobalPosition : GlobalPosition) - FloorSpot; to.Y = 0f;
                        float d = to.Length(), chase = SlamChaseSpeed * Haste / tps;
                        Vector3 step = d > chase ? to / d * chase : to;
                        if (d > 0.5f) Turn(YawOf(to), 2f); else TurnToMario(2f);
                        _lin = new Vector3(step.X, Mathf.Clamp(SlamHeight - HeightNow, -0.02f, SlamClimbSpeed / tps), step.Z) * U;
                        if (_slamPhase == 0) { if (HeightNow >= SlamHeight - 0.05f) { _slamPhase = 1; _slamT = 0; } }
                        else if (++_slamT >= (int)(SlamAimSeconds / Haste * tps)) { _slamPhase = 2; _slamT = 0; SetBck(BckFallStart); }
                        break;
                    }
                    case 2:                                                           // he hangs where he is, curling up: the tell (his shadow stops)
                        if (++_slamT >= (int)(SlamHangSeconds / Haste * tps)) { _slamPhase = 3; _dropV = 0f; }
                        break;
                    case 3:                                                           // the drop
                    {
                        if (IsBck(BckFallStart) && BckEnded()) SetBck(BckFallLoop);
                        _dropV -= SlamGravity / tps;
                        float h = HeightNow + _dropV / tps;
                        if (h > 0f) { SetHeight(h); break; }
                        SetHeight(0f);
                        _slamPhase = 4; _slamT = 0;
                        SlamLanded();
                        break;
                    }
                    default:                                                          // flat on the sand (the game's fall_end), then up (its getup) and off
                        if (IsBck(BckFallEnd) && BckEnded()) { SetBck(BckGetUp); if (_anim != null) _anim.SpeedScale *= SlamGetUpRate; Shake(ShakeGetUp); RumblePad(0); }
                        else if (IsBck(BckGetUp) && BckEnded()) { PushAfterCurrent(NerveCaveTakeOff); return true; }
                        break;
                }
                ShadowTick();
                return false;
            }

            case NerveCaveDive:                                  // 351, THE DIVE: into the sand, under it at Mario, the rocks thrown up, and up again out of breath
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Dives++;
                    _diveHigh = DiveKinds == DiveKind.HighOnly || (DiveKinds == DiveKind.Both && _diveCount % 2 == 0);
                    _diveCount++;
                    _divePhase = 0; _diveT = 0; _dropV = 0f; _splashed = false; _tunnel = false; _rocksOfDive = 0;
                    PlaySe(DiveSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: DIVES ({(_diveHigh ? "HIGH: the rocks will be lobbed" : "LOW: the rocks will roll")}) from {GlobalPosition} (round {RoundNow})");
                }
                switch (_divePhase)
                {
                    case 0:                                                           // he sets himself: up high, or low over the sand
                    {
                        TurnToMario(2.5f);
                        float goal = _diveHigh ? DiveHighHeight : DiveLowHeight;
                        float h = Mathf.MoveToward(HeightNow, goal, (_diveHigh ? SlamClimbSpeed * 1.2f : DiveSettleSpeed) / tps);
                        SetHeight(h);
                        if (MathF.Abs(goal - h) < 0.01f) { _divePhase = 1; _diveT = 0; SetBck(BckFallStart); }
                        break;
                    }
                    case 1:                                                           // THE TELL: he hangs head down (high), or gathers himself (low)
                        if (!_diveHigh) TurnToMario(1.5f);
                        if (++_diveT < (int)((_diveHigh ? DiveHangSeconds : DiveGatherSeconds) / Haste * tps)) break;
                        _divePhase = 2; _diveT = 0; _dropV = 0f;
                        // (the low one goes in the way he faces -- at Mario -- unless that would take him to the ledge: then toward the middle)
                        _diveDir = Flat(FloorSpot + Fwd * 11f - ArenaCentre).Length() <= FlyRadius + 5f ? Fwd
                            : Flat(ArenaCentre - FloorSpot).LengthSquared() > 1f ? Flat(ArenaCentre - FloorSpot).Normalized() : Fwd;
                        break;
                    case 2:                                                           // in
                    {
                        if (IsBck(BckFallStart) && BckEnded()) SetBck(BckFallLoop);
                        float h;
                        if (_diveHigh)
                        {
                            _dropV -= SlamGravity / tps;
                            h = HeightNow + _dropV / tps;
                        }
                        else
                        {
                            // forward and down at a slant, the sand thrown up in a furrow as he goes in (he goes forward until he is under:
                            // five metres or so)
                            h = HeightNow - (HeightNow > -1.6f ? DiveLowSink : 3f * DiveLowSink) / tps;
                            if (h > -1.6f) _lin = _diveDir * (DiveLowSpeed * Haste / tps) * U;
                            if (h < 0.5f && h > -1.6f && _diveT % 12 == 0 && SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.7f, 40, false);
                        }
                        _diveT++;
                        if (h < 0.6f) CollisionMask = 0;                              // through the floor
                        if (!_splashed && h < -0.4f)
                        {
                            _splashed = true;
                            SandBurst(_diveHigh ? 1.7f : 1.2f, _diveHigh ? 130 : 90); Shake(ShakeLand); RumblePad(2); PlaySe(PlungeSe);
                        }
                        if (h <= -RiseDepth) { h = -RiseDepth; _divePhase = 3; _diveT = 0; _tunnel = true; }
                        SetHeight(h);
                        break;
                    }
                    case 3:                                                           // under the sand, at Mario: the heap of sand over him runs across the floor
                    {
                        _diveT++;
                        // his goal: TunnelStopShort from Mario, on the side he is on -- after him if he runs, and BACK from him if he is nearer
                        // than that (a rock that comes up at Mario's feet is no rock to dodge)
                        Vector3 m = _mario != null ? _mario.GlobalPosition : GlobalPosition;
                        Vector3 side = Flat(FloorSpot - m);
                        side = side.LengthSquared() > 0.04f ? side.Normalized() : -Fwd;
                        Vector3 to = InRoom(m + side * TunnelStopShort) - FloorSpot; to.Y = 0f;
                        float step = TunnelSpeed * Haste / tps;
                        bool there = to.Length() <= MathF.Max(step, 0.25f);
                        if (!there) { _lin = to.Normalized() * MathF.Min(step, to.Length()) * U; Turn(YawOf(to), 3f); }
                        if (_diveT % 30 == 0) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.45f, 22, false); RumblePad(0); }
                        bool least = _diveT >= (int)(TunnelLeastSeconds / Haste * tps);
                        if ((there && least) || _diveT >= (int)(TunnelMostSeconds * tps))
                        {
                            _divePhase = 4; _diveT = 0; _rockT = (int)(0.25f * tps);
                            _rocksLeft = RoundNow >= 3 ? DiveRocksLast : DiveRocks;
                        }
                        break;
                    }
                    case 4:                                                           // the rocks come up out of the sand over him, one after another
                    {
                        TurnToMario(4f);
                        if (_rocksLeft > 0)
                        {
                            if (_rockT-- > 0) break;
                            // (the lobs come faster with the rounds; the rolling ones keep their gap -- each has to be jumped, and a jump takes
                            // what it takes -- and only roll faster)
                            _rockT = (int)((_diveHigh ? RockLobEverySeconds / Haste : RockRollEverySeconds) * tps);
                            _rocksLeft--;
                            ThrowRock();
                            break;
                        }
                        if (++_diveT < (int)(0.7f * tps)) break;
                        // OUT OF BREATH: he comes up where he is, stuck and dazed (the knock-down's own coming up)
                        _tunnel = false; _dropJoin = true; _dazedNext = DiveBreathSeconds;
                        PushAfterCurrent(NerveCaveDrop);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveSeeds:                                 // 351, THE SEEDS: awake in the sand he tips his head back and spits them out over it
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSpit, 0.12f); Weak = WeakPoint.None; SeedSpits++; _seededThisWake = true; _seedTurn = Rand() * Mathf.Tau;
                    _seedsLeft = Math.Min(Math.Min(SeedsPerSpit, CaveClipMarks.SpitCount), Math.Max(0, MaxPiranhas - _piranhas.Count));
                    _seedsOfSpit = 0;
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS SEEDS ({_seedsLeft}; his piranhas in the cave {_piranhas.Count} of {MaxPiranhas})");
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick * 0.5f);
                float t = _time / (float)SmsUnits.TicksPerSecond;
                if (_seedsLeft > 0 && t >= CaveClipMarks.SpitFirst + CaveClipMarks.SpitEvery * _seedsOfSpit) { _seedsLeft--; SpitSeed(_seedsOfSpit++); }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCavePit:                                   // 352, THE PIT: his mouth laid open on the sand, the sand running in to it -- and Mario with it
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBckBlend(BckCaveGape, 0.3f); Weak = WeakPoint.None; Pits++; _pitThisWake = true;
                    _pitPhase = 0; _pitT = 0; _chokeDrops = 0; _block = BlockKind.Gape;
                    _roarFrom = _awakeTicks; _roarFirst = false;                      // (it is this wake's first roar: the next comes RoarEverySeconds after it began)
                    if (_whirl == null || !IsInstanceValid(_whirl)) _whirl = SmsCaveSandFx.Whirl(FxParent);
                    PlaySe(PitSe, 0f, 0.8f);
                    Shake(ShakeTumble); RumblePad(1);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: OPENS HIS PIT at {PitSpot} (the sand will run in from {PitRadius:F1} m; round {RoundNow})");
                }
                _awakeTicks++; _pitT++;
                TurnToMario(AwakeTurnDegPerTick * 0.6f);
                // he sinks as it opens until his lower jaw is under the sand, and comes up again as it dies away (PitTick runs _pitGrow)
                SetHeight(-Mathf.Lerp(AwakeDepth, PitDepth, _pitGrow * _pitGrow * (3f - 2f * _pitGrow)));
                switch (_pitPhase)
                {
                    case 0:                                                           // it opens: the whirl spreads from his mouth, and the pull with it
                        Weak = _pitGrow > 0.35f ? WeakPoint.Mouth : WeakPoint.None;
                        if (_pitGrow >= 1f) { _pitPhase = 1; _pitT = 0; }
                        break;
                    case 1:                                                           // it pulls
                        Weak = WeakPoint.Mouth;
                        if (_pitT % (int)(1.1f * tps) == 0) { Shake(ShakeTumble); RumblePad(0); }
                        if (_pitT >= (int)(PitSeconds * tps))
                        {
                            _pitPhase = 2; _pitT = 0; Weak = WeakPoint.None; PitsRunOut++;
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS PIT RUNS OUT (nobody taken in {PitSeconds:F1} s)");
                        }
                        break;
                    default:                                                          // it dies away, and he is up to his chin again
                        if (_pitGrow > 0f) return false;
                        PushAfterCurrent(NerveCaveAwake);
                        return true;
                }
                // Mario at his mouth: taken
                if (_pitGrow > 0.5f && MarioAtMouth()) { PushAfterCurrent(NerveCaveGulp); return true; }
                return false;
            }

            case NerveCaveGulp:                                  // 352, THE GULP: his jaws shut over Mario, he chews, and he spits him out (the pit's end, and the spin's)
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBckBlend(BckCaveGulp, 0.06f); Weak = WeakPoint.None; Gulps++;
                    _gulpFrom = HeightNow; _gulpState = 0; _block = BlockKind.None;
                    HoldMario();                                                      // his from here: Mario's controls held, and nothing else can hurt him
                    PlaySe(GulpSe); Shake(ShakeLand); RumblePad(1);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: GULPS Mario at {(_mario != null ? _mario.GlobalPosition : Vector3.Zero)} ({(_buried ? "out of his pit" : "at the end of his spin")})");
                }
                float t = _time / (float)tps;
                if (_buried)
                {
                    // out of the pit he comes up to his chin again as his head comes level
                    _awakeTicks++;
                    float k = Mathf.Clamp((t - 0.05f) / 0.5f, 0f, 1f);
                    SetHeight(Mathf.Lerp(_gulpFrom, -AwakeDepth, k * k * (3f - 2f * k)));
                }
                else SetHeight(0f);
                Vector3 inMouth = MouthSpot() - Fwd * 1.6f;                           // (MouthSpot is a metre ahead of his lips: this is behind his teeth)
                if (_gulpState == 0)
                {
                    // in, as the jaws shut
                    if (_mario != null && _holding) _mario.SmsCarryTo(_mario.GlobalPosition.Lerp(inMouth, 0.25f));
                    if (t >= CaveClipMarks.GulpShut) { _gulpState = 1; if (_mario != null && _holding) _mario.Visible = false; }
                }
                else if (_gulpState == 1)
                {
                    if (_mario != null && _holding) _mario.SmsCarryTo(inMouth);
                    // (the clip's three chews)
                    if (_time == (int)(0.55f * tps) || _time == (int)(0.85f * tps) || _time == (int)(1.15f * tps)) { PlaySe(ChewSe); Shake(ShakeTumble); RumblePad(0); }
                    if (t >= CaveClipMarks.GulpSpit) { _gulpState = 2; SpitMarioOut(); }
                }
                if (!BckEnded()) return false;
                ReleaseMario();                                                       // (the spit let him go already: never left held)
                if (_buried) { _snapFrom = _tickCount; PushAfterCurrent(NerveCaveAwake); }
                else PushAfterCurrent(NerveCaveTakeOff);
                return true;
            }

            case NerveCaveSpin:                                  // 352, THE LEAF SPIN: down onto the sand winding himself up, then across it at Mario like a top
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBck(BckTornado); OffBinder(); Weak = WeakPoint.None; Spins++;
                    CollisionMask = 0;                                                // (down on the sand he is where the nerve puts him; what he meets there is looked for: SpinMeets)
                    _spinPhase = 0; _spinT = 0; _spinRate = 0f; _spinTurned = 0f; _spinDir = Fwd;
                    DropShadow();
                    _shadow = SmsCaveSandFx.Blot(FxParent, 0.3f);
                    if (_spinDust == null || !IsInstanceValid(_spinDust)) _spinDust = SmsCaveSandFx.SpinDust(this, SpinGrabRadius * 0.85f);
                    PlaySe(SpinSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WINDS UP HIS SPIN at {GlobalPosition} (round {RoundNow})");
                }
                float fullRate = 360f * SpinTurnsPerSecond;                           // degrees a second
                switch (_spinPhase)
                {
                    case 0:                                                           // THE TELL: he comes down onto the sand winding himself up, his leaves wrapped round him
                    {
                        float wind = SpinWindSeconds / Haste * tps;
                        TurnToMario(2.5f);
                        SetHeight(Mathf.MoveToward(HeightNow, 0f, SpinLandSpeed / tps));
                        if (BckFrame() >= SpinWindToFrame) SetBckPaused(true);        // (the game's tornado clip, held where his leaves are wrapped round him)
                        SpinShadow(0.45f + 0.4f * Mathf.Clamp(_spinT / wind, 0f, 1f));
                        if (++_spinT < (int)wind || HeightNow > 0.001f) break;
                        _spinPhase = 1; _spinT = 0;
                        SetBckBlend(BckCaveSpin, 0.18f);
                        Vector3 to = _mario != null ? Flat(_mario.GlobalPosition - GlobalPosition) : Fwd;
                        _spinDir = to.LengthSquared() > 0.25f ? to.Normalized() : Fwd;
                        SolidBody(false);
                        SmsCaveSandFx.SpinDustOn(_spinDust, true);
                        Shake(ShakeGetUp); RumblePad(1);
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPINS OFF from {FloorSpot} toward {_spinDir}");
                        break;
                    }
                    case 1:                                                           // he spins: over the sand at Mario, his way bending toward him only so fast
                    {
                        _spinT++;
                        _spinRate = Mathf.MoveToward(_spinRate, fullRate, fullRate / (0.5f * tps));
                        SpinTurn();
                        if (_mario != null)
                        {
                            Vector3 to = Flat(_mario.GlobalPosition - GlobalPosition);
                            if (to.LengthSquared() > 0.25f)
                            {
                                float have = YawOf(_spinDir), most = SpinTurnDegPerSecond / tps;
                                float y = Mathf.DegToRad(have + Mathf.Clamp(AngleDiff(YawOf(to), have), -most, most));
                                _spinDir = new Vector3(MathF.Sin(y), 0f, MathF.Cos(y));
                            }
                        }
                        float going = SpinSpeed * Haste * Mathf.Clamp(_spinT / (0.6f * tps), 0.25f, 1f);
                        _lin = _spinDir * (going / tps) * U;
                        SetHeight(0f);
                        SpinShadow(0.88f);
                        if (SpinCatchesMario())
                        {
                            // a leaf has him: swept up off the sand to the mouth as the spin runs down
                            _spinPhase = 3; _spinT = 0; SpinCatches++; _scoopFrom = _mario.GlobalPosition;
                            HoldMario();
                            SmsCaveSandFx.SpinDustOn(_spinDust, false);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS LEAVES CATCH Mario at {_scoopFrom} ({Flat(_scoopFrom - FloorSpot).Length():F1} m from his middle)");
                            break;
                        }
                        if (SpinMeets(out _crashAt)) { SpinCrash(); return true; }
                        if (_spinT >= (int)(SpinSeconds * tps))
                        {
                            _spinPhase = 2; _spinT = 0; SpinsRunOut++;
                            SmsCaveSandFx.SpinDustOn(_spinDust, false);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SPIN RUNS DOWN (nothing met in {SpinSeconds:F1} s)");
                        }
                        break;
                    }
                    case 2:                                                           // nothing stopped him: he runs down, and takes off
                    {
                        _spinRate = Mathf.MoveToward(_spinRate, 0f, fullRate / (1.1f * tps));
                        SpinTurn();
                        _lin = _spinDir * (SpinSpeed * Haste * (_spinRate / fullRate) / tps) * U;
                        SetHeight(0f);
                        SpinShadow(0.88f * _spinRate / fullRate);
                        if (SpinMeets(out _crashAt)) { SpinCrash(); return true; }
                        if (_spinRate > 0f) break;
                        SpinEnd();
                        PushAfterCurrent(NerveCaveTakeOff);
                        return true;
                    }
                    default:                                                          // Mario on a leaf: up to the mouth
                    {
                        _spinT++;
                        _spinRate = Mathf.MoveToward(_spinRate, 0f, fullRate / (SpinScoopSeconds * tps));
                        SpinTurn();
                        SetHeight(0f);
                        float k = Mathf.Clamp(_spinT / (SpinScoopSeconds * tps), 0f, 1f);
                        if (_mario != null && _holding) _mario.SmsCarryTo(_scoopFrom.Lerp(MouthSpot() - Fwd * 1.6f, k * k * (3f - 2f * k)));
                        SpinShadow(0.88f * (1f - k));
                        if (k < 1f) break;
                        SpinEnd();
                        PushAfterCurrent(NerveCaveGulp);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveCrash:                                 // 352: his spin met something upright -- thrown back off it he reels, and goes over onto his back
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBck(BckDown); SeekBck(CrashFromFrame); OffBinder(); CollisionMask = 0; Weak = WeakPoint.None;
                    _crashed = false;
                    _yaw = YawOf(_spinDir);                                           // he faces what he met: he goes over AWAY from it, onto the open sand
                    TumbleTime = (int)(SpinDownSeconds * tps);                        // (the game's own knob: how long his navel is open)
                    PlaySe(CrashSe); Shake(ShakeLand); RumblePad(2);
                    if (SandFx) SmsCaveSandFx.Burst(FxParent, _crashAt, 0.9f, 60, SmsPeteyRock.StoneDark, SmsPeteyRock.StonePale, false, 2.2f);   // chips off what he struck
                }
                // thrown back off it a few metres, dying away
                _lin = -_spinDir * (CrashBackSpeed * MathF.Max(0f, 1f - _time / (0.7f * tps)) / tps) * U;
                SetHeight(0f);
                if (!_crashed && BckFrame() >= CrashDownFrame)
                {
                    _crashed = true;                                                  // flat on his back
                    SandBurst(1.9f, 150); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
                    _solidPending = true;
                }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveTumble);                                        // the game's own: on his back, his navel open -- its pound, its get-up, its hand-over
                return true;
            }

            case NerveCaveDrop:                                  // knocked out of the air: head first into the sand, then the top of his head comes up out of it
            {
                if (_time == 0)
                {
                    if (_dropJoin)                                                    // 351: after a dive he is under the sand already -- only the coming up
                    {
                        _dropJoin = false; OffBinder(); Weak = WeakPoint.None;
                        _dropPhase = 1; _dropT = UnderTicks - 1; _splashed = true; SetHeight(-RiseDepth);
                    }
                    else
                    {
                        SetBck(BckFallStart); OffBinder(); Weak = WeakPoint.None;
                        _dropV = DropKick; _dropPhase = 0; _dropT = 0; _splashed = false;
                        PlaySe(FallSe);
                    }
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
                // (the first time of the fight the opening is the long one whatever buried him: FLUDD's two boxes take 5 s of it)
                _dazedFor = Burials == 1 ? FirstDazedSeconds : _dazedNext > 0f ? _dazedNext : DazedSeconds;
                _dazedNext = 0f;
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
                    SetBckBlend(BckCaveWake, 0.1f); Weak = WeakPoint.None; _block = BlockKind.None; Wakes++; _seededThisWake = false; _pitThisWake = false;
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
                // 351: his seeds, once each time he wakes (before his first roar), while there is room in the cave for another piranha
                if (!_seededThisWake && RoundNow >= SeedsFromRound && _piranhas.Count < MaxPiranhas && _awakeTicks >= (int)(SeedsAfterSeconds * SmsUnits.TicksPerSecond))
                { PushAfterCurrent(NerveCaveSeeds); return true; }
                if (_awakeTicks - _roarFrom >= (int)((_roarFirst ? RoarFirstSeconds : RoarEverySeconds) * SmsUnits.TicksPerSecond))
                {
                    // 352: once each time he wakes, where a roar would come, he opens his PIT instead (its open mouth chokes on water as the roar's does)
                    PushAfterCurrent(!_pitThisWake && RoundNow >= PitFromRound ? NerveCavePit : NerveCaveRoar);
                    return true;
                }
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
                if (_time == 0)
                {
                    SetBckBlend(BckCaveChoke, 0.1f); Weak = WeakPoint.None; PlaySe(ChokeSe);
                    _chokeFrom = -HeightNow;                                          // (352: out of his pit he sits deeper than awake)
                    if (_block == BlockKind.Gape) _block = BlockKind.Head;
                }
                float t = _time / (float)SmsUnits.TicksPerSecond;
                float k = Mathf.Clamp((t - CaveClipMarks.ChokeSinkFrom) / MathF.Max(0.05f, ClipSeconds - CaveClipMarks.ChokeSinkFrom), 0f, 1f);
                // (the first cough brings him up to his chin from wherever he was)
                float from = Mathf.Lerp(_chokeFrom, AwakeDepth, Mathf.Clamp(t / 0.3f, 0f, 1f));
                SetHeight(-Mathf.Lerp(from, DeepDepth, k * k * (3f - 2f * k)));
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
                    if (_hp == 0) { KillSmallEnemies(); ClearPiranhas(); MusicDrop(); }   // the game's PreDie: the room's small fry go (his own piranhas too), the music dips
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
                if (_time == 0)
                {
                    Weak = WeakPoint.None; _block = BlockKind.None;
                    if (_buried) SetBckBlend(BckCaveSwell, 0.12f); else ChangeBck(BckDownLoop);
                    ClearPiranhas();                                                  // (352: by his navel too -- the game's PreDie clears the room's small fry, not these)
                    FindGoop();
                }
                int end = (int)(BurstSeconds * SmsUnits.TicksPerSecond);
                float t = Mathf.Clamp(_time / (float)Math.Max(1, end), 0f, 1f);
                _swell = _buried ? t : 0f;
                _scale = _bodyScale * (1f + 0.4f * t * t + 0.025f * MathF.Sin(_time * 0.7f) * t);
                if (_time % 40 == 0) { Shake(ShakeTumble); RumblePad(0); }
                if (_time < end) return false;
                Vector3 middle = _buried ? FloorSpot + Vector3.Up * 4f : GlobalPosition + Vector3.Up * 1.6f;
                if (SandFx)
                {
                    SmsCaveSandFx.Burst(FxParent, middle, 2.4f, 170, _goopDark, _goopPale, false);   // (352: the cave's own goop's colours, as his balls and seeds splash)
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
                CloseHintBoxes(); DropShadow();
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
            OffBinder(); Weak = WeakPoint.None; _block = BlockKind.None; _solidPending = false; _tunnel = false;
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

    // ------------------------------------------------------------------------------------------------------------------ 350: the goop balls
    /// <summary>How much faster this round is than the first (see RoundSpeedUp).</summary>
    private float Haste => 1f + RoundSpeedUp * (RoundNow - 1);
    /// <summary>The middle of his mouth (between his two jaws' front joints) and a metre ahead of it: where a ball leaves him.</summary>
    private Vector3 MouthSpot()
    {
        if (_caveSkel == null || _jawUpBone < 0 || _jawLowBone < 0) return GlobalPosition + Vector3.Up * 8f + Fwd * 2f;
        Transform3D g = _caveSkel.GlobalTransform;
        return 0.5f * ((g * _caveSkel.GetBoneGlobalPose(_jawUpBone)).Origin + (g * _caveSkel.GetBoneGlobalPose(_jawLowBone)).Origin) + Fwd;
    }
    /// <summary>His goop's skin and colours, from the goop layer of the level he is in (looked up once): the ball wears the texture the puddle
    /// is painted with, and its splash is that texture's own colour, darker and paler. No layer, or a texture whose pixels cannot be read:
    /// the melt's brown.</summary>
    private void FindGoop()
    {
        if (_goopLooked) return;
        _goopLooked = true;
        _goopSkin = SmsPollutionMap.LayerAt(FloorSpot)?.GoopTexture;
        if (_goopSkin == null) return;
        try
        {
            Image img = _goopSkin.GetImage();
            if (img == null || img.IsEmpty()) return;
            if (img.IsCompressed() && img.Decompress() != Error.Ok) return;
            img.Resize(4, 4, Image.Interpolation.Bilinear);
            float r = 0f, g = 0f, b = 0f, n = 0f;
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 4; x++) { Color c = img.GetPixel(x, y); r += c.R * c.A; g += c.G * c.A; b += c.B * c.A; n += c.A; }
            if (n < 0.01f) return;
            var mean = new Color(r / n, g / n, b / n);
            _goopDark = mean.Darkened(0.35f); _goopPale = mean.Lightened(0.1f);
        }
        catch (Exception ex) { GD.PushWarning($"[SMS petey cave] {Name}: the goop's texture could not be read for its colour ({ex.GetType().Name}); the splash keeps the melt's brown"); }
    }
    /// <summary>A ball leaves his mouth for where Mario stands now: on the sand's plane, or on what he stands on (the ledge, a stone); in the
    /// air, the sand under him.</summary>
    private void LaunchBall()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        FindGoop();
        Vector3 from = MouthSpot(), m = _mario.GlobalPosition;
        var target = new Vector3(m.X, _mario.IsOnFloor() ? MathF.Max(m.Y, _floorY) : _floorY, m.Z);
        float seconds = (BallSeconds + BallSecondsPerMetre * Flat(target - from).Length()) / Haste;
        var ball = new SmsPeteyGoopBall { Name = "GoopBall", Boss = this, Mario = _mario, FloorY = _floorY, Radius = BallRadius, HurtRadius = BallHurtRadius,
            PuddleUnits = BallPuddleUnits, Dark = _goopDark, Pale = _goopPale, Skin = _goopSkin };
        FxParent.AddChild(ball);
        ball.Fire(from, target, seconds);
        BallsLaunched++; LastBallTarget = target;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS ball {BallsLaunched} from {from} at {target} ({seconds:F2} s; round {RoundNow})");
    }
    /// <summary>A ball of his has ended (the ball calls this): on the sand, against stone, on Mario, or lost.</summary>
    public void BallEnded(Vector3 at, SmsPeteyGoopBall.Ending how, bool hurt, bool puddle)
    {
        LastBallSpot = at; LastBallEnding = how.ToString();
        switch (how)
        {
            case SmsPeteyGoopBall.Ending.Sand: BallsLanded++; break;
            case SmsPeteyGoopBall.Ending.Stone: BallsBlocked++; break;
            case SmsPeteyGoopBall.Ending.Mario: BallsOnMario++; break;
            default: BallsLost++; break;
        }
        if (hurt) BallsHurt++;
        if (puddle) Puddles++;
        if (how != SmsPeteyGoopBall.Ending.Lost) PlaySe(BallSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a ball ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}{(puddle ? ", a puddle" : "")}");
    }

    // ------------------------------------------------------------------------------------------------------------------ 350: the body slam
    /// <summary>A point brought inside the room he flies in (FlyRadius of ArenaCentre), on the sand's plane.</summary>
    private Vector3 InRoom(Vector3 p)
    {
        var d = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
        if (d.Length() > FlyRadius) d = d.Normalized() * FlyRadius;
        return new Vector3(ArenaCentre.X + d.X, _floorY, ArenaCentre.Z + d.Y);
    }
    /// <summary>He lands flat on the sand: the burst, Mario under him hurt and thrown clear, and the wave sets off.</summary>
    private void SlamLanded()
    {
        SetBck(BckFallEnd);
        if (_anim != null) _anim.SpeedScale *= SlamFlatRate;
        DropShadow();
        SandBurst(2.1f, 170); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
        _solidPending = true;
        Vector3 m = _mario != null ? _mario.GlobalPosition : Vector3.Zero;
        float off = Flat(m - FloorSpot).Length();
        bool up = _mario != null && _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
        bool under = up && off <= SlamRadius && m.Y - _floorY < 3.5f;
        if (under)
        {
            Vector3 away = off > 0.2f ? Flat(m - FloorSpot).Normalized() : Fwd;
            _mario.TakeDamage(FloorSpot, DamageProfile);
            _mario.SmsThrowMario(away * 1.2f + Vector3.Up, BiteThrowSpeed, this);
            SlamHits++;
        }
        // the wave: it starts beyond his body; Mario inside that (under him, or on him) is not its business
        _ringAt = FloorSpot; _ringTick0 = _tickCount; _ringSpeed = RingSpeed * Haste; _ringOn = true; _ringDone = _mario == null || off < RingFromRadius - RingBand;
        if (SandFx) SmsCaveSandFx.Ring(FxParent, FloorSpot, RingFromRadius, RingToRadius, _ringSpeed);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SLAMS down at {FloorSpot}, Mario {off:F1} m off{(under ? " -- under him: HIT" : "")}; the wave runs out at {_ringSpeed:F1} m/s");
    }
    /// <summary>The wave, a tick: where its crest is; Mario within RingBand of it with his feet under RingClearHeight is hurt (once a wave) and
    /// knocked away from its middle; when it has passed him untouched it is counted as cleared -- he was over it (a jump, the ledge, a stone).</summary>
    private void RingTick()
    {
        if (!_ringOn) return;
        float r = RingRadiusNow;
        if (r >= RingToRadius) { _ringOn = false; return; }
        if (_ringDone || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        float d = Flat(m - _ringAt).Length();
        bool down = _mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead;
        if (MathF.Abs(d - r) <= RingBand)
        {
            if (down || m.Y - _floorY >= RingClearHeight) return;
            _ringDone = true; RingHits++;
            _mario.TakeDamage(_ringAt, DamageProfile);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE WAVE catches Mario {d:F1} m out, his feet {m.Y - _floorY:F2} m over the sand");
        }
        else if (r > d + RingBand)
        {
            _ringDone = true;
            if (!down) RingsCleared++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: the wave passes Mario {d:F1} m out ({(down ? "he is down" : $"his feet {m.Y - _floorY:F2} m over the sand")})");
        }
    }
    /// <summary>His shadow on the sand while he is up for the slam: under him, wider the lower he is, darker and beating while he hangs.</summary>
    private void ShadowTick()
    {
        if (!ShadowOn) return;
        float k = Mathf.Clamp(HeightNow / MathF.Max(1f, SlamHeight), 0f, 1f);
        _shadow.GlobalPosition = new Vector3(GlobalPosition.X, _floorY + SmsCaveSandFx.BlotLift, GlobalPosition.Z);
        // (its edge is where he will hurt, SlamRadius, as he lands; a tenth smaller at the top of his climb)
        _shadow.Scale = Vector3.One * (2f * SlamRadius / SmsCaveSandFx.BlotEdge * (1f - 0.1f * k));
        SmsCaveSandFx.BlotAlpha(_shadow, _slamPhase == 2 ? 0.88f + 0.07f * MathF.Sin(_slamT * 0.45f) : _slamPhase >= 3 ? 0.97f : 0.8f);
    }
    private void DropShadow() { if (ShadowOn) _shadow.QueueFree(); _shadow = null; }

    // ------------------------------------------------------------------------------------------------------------------ 351: the dive's rocks
    /// <summary>What he does next from the hover: the one asked for (OnlyAttack), or the round's attacks turn about -- the balls and the slam;
    /// before them the dive from DiveFromRound; before that the spin from SpinFromRound (352). A new round begins at the head of its list:
    /// with its newest attack.</summary>
    private int NextAirAttack()
    {
        switch (OnlyAttack)
        {
            case AirAttack.GoopBallsOnly: return NerveCaveSpit;
            case AirAttack.SlamOnly: return NerveCaveSlam;
            case AirAttack.DiveOnly: return NerveCaveDive;
            case AirAttack.SpinOnly: return NerveCaveSpin;
        }
        if (_rosterRound != RoundNow) { _rosterRound = RoundNow; _airAttacks = 0; }
        int i = _airAttacks++, n = 0;
        Span<int> list = stackalloc int[4];
        if (RoundNow >= SpinFromRound) list[n++] = NerveCaveSpin;
        if (RoundNow >= DiveFromRound) list[n++] = NerveCaveDive;
        list[n++] = NerveCaveSpit; list[n++] = NerveCaveSlam;
        return list[i % n];
    }
    /// <summary>A point brought inside the cave's wall (the ledge included), at its own height.</summary>
    private Vector3 InCave(Vector3 p)
    {
        var d = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
        const float most = 40.5f;
        if (d.Length() > most) d = d.Normalized() * most;
        return new Vector3(ArenaCentre.X + d.X, p.Y, ArenaCentre.Z + d.Y);
    }
    /// <summary>A rock comes up out of the sand over him: after a HIGH dive it is lobbed at Mario -- every other one ahead of him, at where he
    /// will be if he keeps on as he goes -- and after a LOW one it is sent rolling at him over the floor.</summary>
    private void ThrowRock()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        Vector3 m = _mario.GlobalPosition, from = FloorSpot;
        var rock = new SmsPeteyRock { Name = "PeteyRock", Boss = this, Mario = _mario, FloorY = _floorY, Radius = RockRadius, HurtRadius = RockHurtRadius, RoomCentre = ArenaCentre };
        FxParent.AddChild(rock);
        if (_diveHigh)
        {
            float seconds = RockLobSeconds / Haste;
            Vector3 lead = _rocksOfDive % 2 == 1 ? Flat(_mario.Velocity) * (seconds * 0.8f) : Vector3.Zero;
            Vector3 target = InCave(new Vector3(m.X + lead.X, _mario.IsOnFloor() ? MathF.Max(m.Y, _floorY) : _floorY, m.Z + lead.Z));
            rock.Lob(from + Vector3.Up * 0.2f, target, seconds);
            LastRockTarget = target;
        }
        else
        {
            float speed = RockRollSpeed * Haste;
            Vector3 lead = _rocksOfDive % 2 == 1 ? Flat(_mario.Velocity) * (Flat(m - from).Length() / speed * 0.8f) : Vector3.Zero;
            Vector3 aim = new Vector3(m.X + lead.X, _floorY, m.Z + lead.Z);
            Vector3 dir = Flat(aim - from);
            dir = dir.LengthSquared() > 0.04f ? dir.Normalized() : Fwd;
            rock.Roll(from, dir, speed);
            LastRockTarget = aim;
        }
        RocksThrown++; _rocksOfDive++;
        if (SandFx) SmsCaveSandFx.Sandy(FxParent, from, 0.8f, 46, false);
        Shake(ShakeTumble); RumblePad(1); PlaySe(RockSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THROWS UP rock {RocksThrown} ({(_diveHigh ? "lobbed" : "rolling")}) from {from} at {LastRockTarget} (round {RoundNow})");
    }
    /// <summary>A rock of his has ended (the rock calls this): on the ground, broken against something upright, on Mario, or rolled out.</summary>
    public void RockEnded(Vector3 at, SmsPeteyRock.Kind kind, SmsPeteyRock.Ending how, bool hurt)
    {
        LastRockSpot = at; LastRockEnding = how.ToString();
        switch (how)
        {
            case SmsPeteyRock.Ending.Ground: RocksLanded++; break;
            case SmsPeteyRock.Ending.Stone: RocksBroken++; break;
            case SmsPeteyRock.Ending.Mario: RocksOnMario++; break;
            default: RocksSpent++; break;
        }
        if (hurt) RocksHurt++;
        if (how != SmsPeteyRock.Ending.Spent || kind == SmsPeteyRock.Kind.Roll) PlaySe(RockBreakSe, -7f, 1.5f);
        if (how == SmsPeteyRock.Ending.Ground) { Shake(ShakeTumble); RumblePad(0); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a rock ({kind}) ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}");
    }

    // ------------------------------------------------------------------------------------------------------------------ 351: the seeds, his piranhas
    /// <summary>A seed leaves his mouth for a spot on the sand near Mario: SeedNearest to SeedFarthest from him, each of a spit a third of the
    /// way round from the one before, inside the room he flies in and not on Petey himself.</summary>
    private void SpitSeed(int nth)
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        FindGoop();
        Vector3 m = _mario.GlobalPosition, from = MouthSpot();
        if (nth == 0) _seedSpots.Clear();
        Vector3 target = FloorSpot;
        for (int tries = 0; tries < 24; tries++)
        {
            float a = Mathf.Tau * (nth / 3f + 0.083f * tries) + _seedTurn, r = Mathf.Lerp(SeedNearest, SeedFarthest, Rand());
            Vector3 raw = new Vector3(m.X + MathF.Cos(a) * r, _floorY, m.Z + MathF.Sin(a) * r);
            target = InRoom(raw);
            // (not pushed in by the room's edge -- a piranha farther than its sight from Mario never rises -- clear of Petey and of Mario,
            // and a piranha's width from every other spot: a seed that lands on a piranha already planted bursts on its body)
            if (Flat(target - raw).Length() > 0.3f) continue;
            if (Flat(target - FloorSpot).Length() <= 6.5f || Flat(target - m).Length() <= SeedNearest * 0.6f) continue;
            bool apart = true;
            foreach (Vector3 s in _seedSpots) if (Flat(target - s).Length() < 4.5f) apart = false;
            foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p) && Flat(target - p.GlobalPosition).Length() < 4.5f) apart = false;
            if (apart) break;
        }
        _seedSpots.Add(target);
        var seed = new SmsPeteySeed { Name = "PeteySeed", Boss = this, Mario = _mario, FloorY = _floorY, PuddleUnits = SeedPuddleUnits, Dark = _goopDark, Pale = _goopPale };
        FxParent.AddChild(seed);
        seed.Fire(from, target, SeedSeconds);
        SeedsThrown++;
        PlaySe(SeedSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS seed {SeedsThrown} from {from} at {target}");
    }
    private float _seedTurn;
    private readonly System.Collections.Generic.List<Vector3> _seedSpots = new();
    /// <summary>A seed of his has ended (the seed calls this): in the sand -- one of the game's fixed piranhas is planted there, under the goop
    /// the seed left -- or burst on something else.</summary>
    public void SeedEnded(Vector3 at, bool onSand)
    {
        LastSeedSpot = at;
        if (!onSand) { SeedsLost++; if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a seed bursts at {at} (not the sand: nothing is planted)"); return; }
        SeedsLanded++;
        PlaySe(SeedLandSe);
        if (_piranhas.Count >= MaxPiranhas || _dead) return;
        PackedScene scene = PiranhaScene ?? (ResourceLoader.Exists(DefaultPiranha) ? GD.Load<PackedScene>(DefaultPiranha) : null);
        if (scene == null || scene.Instantiate() is not SmsStayPakkun piranha)
        {
            GD.PushWarning($"[SMS petey cave] {Name}: no piranha to plant (PiranhaScene is empty and {DefaultPiranha} is missing or is not a SmsStayPakkun)");
            return;
        }
        piranha.Name = $"PeteyPiranha{PiranhasPlanted + 1}";
        piranha.StartHidden = true;
        FxParent.AddChild(piranha);
        piranha.GlobalPosition = new Vector3(at.X, _floorY, at.Z);
        piranha.PlantHidden();                                        // (under the sand until it rises out of its goop: not seen standing and sinking first)
        // (352: his own piranhas do not stop him. His body met one under him as he came down for his spin and stood on its head, 2 m up,
        // for good -- and a slam, a dive or a fall out of the air onto one would have hung there the same way)
        AddCollisionExceptionWith(piranha); piranha.AddCollisionExceptionWith(this);
        _piranhas.Add(piranha); _piranhaIdle.Add(0f);
        PiranhasPlanted++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a seed goes into the sand at {at}: piranha {PiranhasPlanted} is planted ({_piranhas.Count} in the cave)");
    }
    /// <summary>His piranhas, each physics frame: one that has ducked under and whose spot is clean will never come up again (the game's rule:
    /// it comes up out of goop) -- after PiranhaClearSeconds of that it is cleared away.</summary>
    private void PiranhaTick(float dt)
    {
        for (int i = _piranhas.Count - 1; i >= 0; i--)
        {
            SmsStayPakkun p = _piranhas[i];
            if (p == null || !IsInstanceValid(p)) { _piranhas.RemoveAt(i); _piranhaIdle.RemoveAt(i); continue; }
            bool gone = p.Hidden && !p.DamageHiding && !SmsPollutionMap.IsPolluted(p.GlobalPosition + Vector3.Up * 0.05f);
            _piranhaIdle[i] = gone ? _piranhaIdle[i] + dt : 0f;
            if (_piranhaIdle[i] < PiranhaClearSeconds) continue;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {p.Name} is cleared away (hit, and its spot is clean)");
            p.QueueFree();
            _piranhas.RemoveAt(i); _piranhaIdle.RemoveAt(i);
            PiranhasCleared++;
        }
    }
    /// <summary>His piranhas go with him: a puff of goop where each stands, and they are gone.</summary>
    private void ClearPiranhas()
    {
        foreach (SmsStayPakkun p in _piranhas)
        {
            if (p == null || !IsInstanceValid(p)) continue;
            if (SandFx && !p.Hidden) SmsCaveSandFx.Burst(FxParent, p.GlobalPosition + Vector3.Up * 0.8f, 0.8f, 40, _goopDark, _goopPale, false, 2.2f);
            p.QueueFree();
        }
        _piranhas.Clear(); _piranhaIdle.Clear();
    }

    // ------------------------------------------------------------------------------------------------------------------ 352: the pit, the gulp
    /// <summary>The pit, each physics frame: the whirl of sand spreads while the pit is open and dies away when it is not (whatever ended it),
    /// and while it is open the sand carries Mario toward the mouth -- only while his feet are on the sand (not in the air, not on stone or
    /// the ledge), as far out as the whirl has spread, faster the nearer the mouth. (Mario is moved as a body is: stone stops him.)</summary>
    private void PitTick(float dt)
    {
        bool open = _cur == NerveCavePit && _pitPhase < 2 && !_dead;
        _pitGrow = Mathf.MoveToward(_pitGrow, open ? 1f : 0f, dt / MathF.Max(0.1f, open ? PitOpenSeconds : PitCloseSeconds));
        if (_whirl != null && IsInstanceValid(_whirl))
        {
            if (_pitGrow <= 0f && !open) { _whirl.QueueFree(); _whirl = null; }
            else SmsCaveSandFx.WhirlSet(_whirl, PitSpot, PitRadiusNow, _pitGrow);
        }
        PitPullingNow = false;
        if (!open || _holding || _mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition, to = Flat(PitSpot - m);
        float d = to.Length();
        if (d >= PitRadiusNow || d < 0.05f || !_mario.IsOnFloor() || m.Y - _floorY > 0.4f) return;
        float speed = Mathf.Lerp(PitPullRim, PitPullCore, 1f - d / MathF.Max(1f, PitRadius)) * _pitGrow;
        float step = MathF.Min(speed * dt, d);
        _mario.MoveAndCollide(to / d * step);
        PitPullingNow = true; PitPulledMetres += step;
    }
    /// <summary>Mario is at the middle of the pit's mouth, on the sand: he is taken.</summary>
    private bool MarioAtMouth()
    {
        if (_mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return false;
        Vector3 m = _mario.GlobalPosition;
        return m.Y - _floorY < 1.5f && Flat(m - PitSpot).Length() <= PitMouthRadius;
    }
    /// <summary>He has Mario: Mario's controls are held and nothing else can hurt him (as the room's swallow holds him, SmsPeteySwallow); the
    /// nerve carries him each tick (SmsCarryTo) and hides him once the jaws are shut. ReleaseMario gives all of it back.</summary>
    private void HoldMario()
    {
        if (_holding || _mario == null || !IsInstanceValid(_mario)) return;
        _holding = true;
        _mario.CameraLocked = true; _mario.SmsDemoUntouchable = true;
    }
    private void ReleaseMario()
    {
        if (!_holding) return;
        _holding = false;
        if (_mario == null || !IsInstanceValid(_mario)) return;
        _mario.Visible = true; _mario.CameraLocked = false; _mario.SmsDemoUntouchable = false;
    }
    /// <summary>The gulp's end: Mario is let go at his lips, hurt (the bite's own damage), and thrown out ahead of him.</summary>
    private void SpitMarioOut()
    {
        Vector3 lips = MouthSpot();
        bool had = _holding;
        ReleaseMario();
        PlaySe(GulpSpitSe); Shake(ShakeGetUp); RumblePad(1);
        if (!had || _mario == null || !IsInstanceValid(_mario)) return;
        _mario.SmsCarryTo(lips);
        _mario.TakeDamage(lips, DamageProfile);
        _mario.SmsThrowMario(Fwd * 1.3f + Vector3.Up * 0.8f, GulpThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS Mario OUT from {lips} (HP {_mario.SmsHP})");
    }

    // ------------------------------------------------------------------------------------------------------------------ 352: the leaf spin
    /// <summary>He turns round: his facing goes round at the spin's rate (the clip does not turn him), and each turn has its sound.</summary>
    private void SpinTurn()
    {
        float by = _spinRate / SmsUnits.TicksPerSecond;
        _yaw = Wrap360(_yaw + by);
        _spinTurned += by;
        if (_spinTurned < 360f) return;
        _spinTurned -= 360f;
        PlaySe(SpinTurnSe, -8f, 1.25f);
    }
    /// <summary>The dark patch on the sand under him as he spins: its edge is where his leaves catch Mario.</summary>
    private void SpinShadow(float alpha)
    {
        if (_shadow == null || !IsInstanceValid(_shadow)) return;
        _shadow.GlobalPosition = FloorSpot + Vector3.Up * SmsCaveSandFx.BlotLift;
        _shadow.Scale = Vector3.One * (2f * SpinGrabRadius / SmsCaveSandFx.BlotEdge);
        SmsCaveSandFx.BlotAlpha(_shadow, alpha);
    }
    /// <summary>His leaves reach Mario: within SpinGrabRadius of his middle and no higher off the sand than SpinGrabHeight (the ledge is
    /// over them; a jump at the right moment goes over their tips).</summary>
    private bool SpinCatchesMario()
    {
        if (_holding || _mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return false;
        Vector3 m = _mario.GlobalPosition;
        return m.Y - _floorY < SpinGrabHeight && Flat(m - FloorSpot).Length() <= SpinGrabRadius;
    }
    /// <summary>Something upright is in his spin's way -- the ledge's face, a trunk, a stone, anything of the map -- within SpinBodyRadius of
    /// his middle: five rays a metre over the sand, fanned across the way he goes. Mario, his own bodies and his piranhas are not it.</summary>
    private bool SpinMeets(out Vector3 at)
    {
        at = Vector3.Zero;
        var skip = new Godot.Collections.Array<Rid> { GetRid() };
        if (_mario != null && IsInstanceValid(_mario)) skip.Add(_mario.GetRid());
        if (_headBlock != null) skip.Add(_headBlock.GetRid());
        if (_bodyNode != null) skip.Add(_bodyNode.GetRid());
        if (_headNode != null) skip.Add(_headNode.GetRid());
        if (_flyHit != null) skip.Add(_flyHit.GetRid());
        foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p)) skip.Add(p.GetRid());
        var space = GetWorld3D().DirectSpaceState;
        Vector3 from = FloorSpot + Vector3.Up;
        float way = YawOf(_spinDir);
        for (int i = -2; i <= 2; i++)
        {
            float y = Mathf.DegToRad(way + 28f * i);
            var ray = PhysicsRayQueryParameters3D.Create(from, from + new Vector3(MathF.Sin(y), 0f, MathF.Cos(y)) * SpinBodyRadius, 1);
            ray.Exclude = skip;
            var hit = space.IntersectRay(ray);
            if (hit.Count == 0 || MathF.Abs(((Vector3)hit["normal"]).Y) >= 0.7f) continue;
            at = (Vector3)hit["position"];
            return true;
        }
        return false;
    }
    /// <summary>His spin has met something upright: it is over, and the crash takes him (NerveCaveCrash, then the game's tumble).</summary>
    private void SpinCrash()
    {
        SpinEnd();
        SpinCrashes++; LastCrashSpot = _crashAt;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SPIN MEETS STONE at {_crashAt} ({Flat(_crashAt - ArenaCentre).Length():F1} m from the cave's middle): he goes over onto his back");
        PushAfterCurrent(NerveCaveCrash);
    }
    private void SpinEnd()
    {
        SmsCaveSandFx.SpinDustOn(_spinDust, false);
        DropShadow();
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
    /// <summary>The same, louder or softer by <paramref name="db"/> and at <paramref name="pitch"/> times its own pitch.</summary>
    private void PlaySe(string se, float db, float pitch) { if (!string.IsNullOrEmpty(se)) SoundNode?.Play(se, db, pitch); }
    private float _moundSize = 1f;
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
        CollisionMask = 0; OffBinder(); Weak = WeakPoint.None; _buried = false; _block = BlockKind.None; _solidPending = false; _tunnel = false;
        DropShadow();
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
        // (352: no heap while his pit is open -- the sand runs IN there)
        float want = SandMound && (_buried || _tunnel) && !(_cur == NerveCavePit && _pitPhase < 2) ? 1f : 0f;
        _moundNow = Mathf.MoveToward(_moundNow, want, dt * (want > _moundNow ? 2.2f : 3.5f));
        // (351: under the sand on his way after a dive the heap over him is a smaller one, and it runs across the floor with him)
        _moundSize = Mathf.MoveToward(_moundSize, _tunnel && !_buried ? 0.62f : 1f, dt * 1.6f);
        _mound.Visible = _moundNow > 0.01f;
        if (!_mound.Visible) return;
        float r = 4.4f * _moundSize * (0.55f + 0.45f * _moundNow) * (1f + 0.3f * _swell);
        float h = 0.8f * (0.6f + 0.4f * _moundSize) * _moundNow * (1f + 1.1f * _swell);
        _mound.GlobalTransform = new Transform3D(Basis.FromScale(new Vector3(r, h, r)), new Vector3(GlobalPosition.X, _floorY - 0.03f, GlobalPosition.Z));
    }

    /// <summary>The ball at his head in the sand: the cap's while he is dazed, his whole head's while he is awake, none while he moves between the
    /// two, is hit, or leaves. The hose meets it at once (the roar's water); it is made SOLID to Mario once he is clear of it -- never switched on
    /// round him.</summary>
    private void HeadBlockTick()
    {
        if (_headBlock == null) return;
        if (!_buried || _block == BlockKind.None) { _headBlock.CollisionLayer = 0; _blockOn = BlockKind.None; return; }
        bool cap = _block == BlockKind.Cap, gape = _block == BlockKind.Gape;
        float r = cap ? CapBallRadius : gape ? GapeBallRadius : HeadBallRadius;
        Vector3 centre = gape ? PitSpot - Fwd * GapeBallBack + Vector3.Up * GapeBallY : (cap ? CapSpot : HeadSpot) + Vector3.Up * (cap ? CapBallY : HeadBallY);
        if (_blockOn != _block) { _blockOn = _block; _headBall.Radius = r; _headBlock.CollisionLayer = SmsHiddenCoin.HideLayer; }
        _headBlock.GlobalPosition = centre;
        if (gape) return;                                       // (352: gaping, the ball is the hose's only -- Mario is drawn INTO that mouth, not stopped at it)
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
