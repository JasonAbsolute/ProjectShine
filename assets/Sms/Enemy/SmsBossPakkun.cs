using Godot;
using System;

/// <summary>
/// PETEY PIRANHA -- TBossPakkun (Enemy/bosspakkun.cpp, BossPakkun.hpp; JP ボスパックン) on <see cref="SmsSmallEnemy"/>, with the shipped
/// /enemy/bosspakkun.prm. SMS 268: the arena and Petey in it -- the FALL entrance, the WAIT with the head homing on Mario, the PIVOT, the SWING
/// (the bite that throws Mario) and the VOMIT clips with the MOUTH weak point read out. SMS 269: the FIGHT -- FLUDD into the open mouth, the belly,
/// the tumble and the navel's ground pounds, HP 3, the death on the end model, the Shine. The goop he pours, the room's piranhas and the effects: 270.
///
/// THE GAME (the biancoBoss fight, Bianco Hills episode 2 "Down with Petey Piranha!"; the stage is 0x37, so the spine starts on Fall):
/// init: bosspaku_model.bmd with motion blend (TBossPakkunMtxCalc: the blend, the belly scale on joints hip / hara2, the head's homing on
/// jnt_head), the body hit actor 80 x 300 (its receiveMessage takes nothing in this fight: Mario walks up to him), the head hit actor TBPHeadHit
/// at col_head 300 x 500 (the bite's throw; the MOUTH weak point for water), the navel TBPNavel at heso 200 x 300 (the hip drop), the walkable
/// col_body.col at joint col_body, a TWalker binder (gravity 0.15 u a tick, terminal 40), mScaledBodyRadius 400, hit points 3.
///   Fall: fall_start -> fall_loop while airborne; on the ground fall_end + camera shake 15 + rumble -> getup + shake 16 -> Wait.
///   Wait: the wait clip looping, the head homing. Mario within SwingLength (600 u): within 60 deg of his facing -> Swing then Wait; else Pivot
///   to Mario -> Vomit -> Wait. Past WaitFrameStg0 (0) with the clip at its end: Pivot to a random point (+-5000 u) -> Vomit -> Wait (in stage 2
///   the goop-ball Cannon and in episode 5 the tornado / take-off take this slot; not this room).
///   Pivot: the wait clip; turnToCurPathNode at PivotSpeed (0.5 deg a tick; PivotSpeedAware 1.6 with Mario within 600 u); facing -> done.
///   Swing: the head clip (200 f); TBPHeadHit::throwActor on Mario in its cylinder: ATTACK + THROWN, SMS_ThrowMario(up + 2 x the sideways
///   perpendicular of Mario -> Petey, 100 u a tick) -- he is flung up and aside.
///   Vomit: pollut_start at VomitAnmRate (1.6; 164 f): frames 25..165 the mouth is open = WEAK_POINT_MOUTH; at its end pollut_end (79 f) with the
///   goop poured out (TBPVomit, 270) and a rumble; while pollut_end his breath blows FLUDD's water (ModelWaterManager::wind along his facing,
///   270); a 20 % chance at tick 500 of a large bottle 700 u in front; the first time the balloon hint 0xE0000 ("spray his mouth").
///   The head (calcHeadDir, joint 18 jnt_head): during the wait clip the head turns toward Mario about its own X axis, at most HeadHomingLimit
///   (30 deg) off the clip and 1 deg a tick; off the wait clip it eases back.
///   Water (TBPHeadHit::receiveMessage): a drop on the head is spent; in the MOUTH window, with Mario within DamageAngle / 2 of his facing,
///   gotWaterDamage: the water mark + 1 (to WaterMarkLimit), the hit timer = WaterHitTimer, the spine reset to Swallow.
///   Swallow: water_hit looping while hits keep coming (the timer feeds unk170 a tick); the mark at the limit -> TumbleIn; else back to Wait.
///   The belly (calcBellyScale, joints hip 4 and hara2 36): hip 1 / 0.9 / 0.9 -> 1.3 / 1.7 / 1.7, hara2 1 / 0.8 / 0.8 -> 1.4 / 1.4 / 1.6 by
///   mark / limit (a Hermite); after a reset by unk1B8 / 50 running down -- the deflation.
///   TumbleIn: down (275 f; tick 336 the down particles, 348 camera shake 0xE + rumble) -> Tumble: down_loop, WEAK_POINT_NAVEL, keepShake 0x11,
///   a rumble every other 60 ticks; Mario jumping off his body -> JumpReact (jump_reaction) pushed on top; TumbleTime over -> TumbleOut:
///   getup -> return (262 f; frames 140-160 resetWaterMark; past 35 the deflation starts; every third timeout the balloon 0xE0001) -> Wait.
///   The navel (TBPNavel at heso, 200 x 300): a HIP DROP -> gotHipDropDamage: HP - 1; HP left -> StompReact (down_hit; tick 30 resetWaterMark,
///   50 the deflation; the head hit off meanwhile) -> GetUp (getup -> panpan) -> Wait; HP 0 -> PreDie (down_hit, the small enemies killed, the
///   BGM track stopped) -> Die (the END model bosspaku_end.bmd, 560 f; the shadow off at tick 680; at its end kill + makeShineAppearWithDemo
///   with the boss shine camera). resetWaterMark: the mark drains at limit / 100 a tick, and 127 drops (bosspakuwater.prm: power 23 +- 8, size
///   100 +- 25, dir up +- 0.35) are spat from jnt_head + 250 u.
/// Times are in the game's ticks (120 a second: the spine runs each movement tick); clips at 60 bck frames a second (the base's SetBck).
///
/// THE PORT (268). The glb (models/Eniemes/BossPakkun/bosspaku_model.glb, MeltyTool's rip of the disc's bmd + 24 bck, game units) under Model
/// at 1 / 74.44; the 30-entry clip table is the archive's order so the game's indices read as they do in the source (25 = wait, 21 = pollut_start,
/// 20 = pollut_end, 15 = head, 10 / 9 / 8 = fall_start / loop / end, 14 = getup); the six clips that belong to other models (the goop, the
/// ball, the tornado, the end model) are in the table but not in this glb. The head homing is a bone pose override on jnt_head applied after the
/// AnimationPlayer (ProcessPriority 100); the belly's swell a pose scale on hip / hara2 the same way (269). The head hit actor is HeadPart (an
/// AnimatableBody3D following col_head: the water's ray hits it -- ISmsSprayTarget, SmsBossPakkunHead.cs), the walkable body BodyCol (col_body.col
/// following col_body), the navel a check in code at heso. The end model is EndModel (bosspaku_end.glb), shown for Die. The hint balloons (275: showMessage 0xE0000 as his first pour ends,
/// 0xE0001 every third tumble he gets up from unpounded -- /common/2d/balloon.bmg 0 "Be careful of that sludge! Spray it!" and 1 "Press L while jumping to pound the
/// ground!") show on the HUD's SmsHintBalloon, as SmsBossTelesa's do, in the first fight only (is2ndFightNow).
/// Knobs: StartFalling, HeadHoming, SwingThrows, WaterMarkLimit, TumbleTime, BellySwell, SpitsWater, ShineScene / ShineDemo / ShineDemoTicks, EndModelSkin,
/// the shakes, the sounds (empty = silent), ShowHints / HintSludge / HintPound, Rumble, DebugPrint. Readouts: NerveNameNow / NerveTime / BckName / BckFrameNow / Hp / IsDead (the base),
/// WeakPointNow (0 none, 1 navel, 2 mouth), HeadYawNow, Landed, Throws, Vomits, WaterHits, WaterMark, BellyNow, HipDrops, SpitDrops, Deflating,
/// TumbleTimeouts, ShineSpawned, EndClipFrame, NavelPosMetres, BellyTopMetres, HeadHitPosMetres, HintsShown / LastHint, MarioOnBody().
/// 346, NOT the game's: the SwallowEnding knob (off = everything above). On, Die's end clip is held at SwallowFromFrame (330: the puddle at its widest) and the
/// room's SmsPeteySwallow takes Mario to Petey's cave instead of the Shine (BeginSwallow; the readout Swallowing).
/// </summary>
public partial class SmsBossPakkun : SmsSmallEnemy
{
    // ------------------------------------------------------------------------------------------------------------------ bosspakkun.prm
    public class BossPakkunParams : Params
    {
        public int WaitFrameStg0 = 400, WaterMarkLimit = 600, TumbleTime = 2400, AnmBlendTime0 = 60, WaterHitTimer = 20, HoverTimer = 1200;
        public float SwingLength = 600f, PollBallStampScale = 1f, FlySpeed = 5f, PivotSpeed = 0.7f, PivotSpeedAware = 1.5f, VomitAnmRate = 0.6f, HeadHomingLimit = 30f,
            DamageAngle = 180f, TornadoProp = 0.4f, TornadoSpeed = 2f, TornadoRollSpeed = 0.06f, TornadoMoveInit = 10000f, TornadoMoveInc = 1f, TornadoMoveLimit = 10720f,
            PollBallRange = 10000f, PollBallSpeed = 20f, PollBallFront = 1000f;
    }
    /// <summary>The shipped /enemy/bosspakkun.prm (params.szs on his disc; read 268): it overrides many of the code's defaults.</summary>
    public static readonly BossPakkunParams Prm = new BossPakkunParams
    {
        HeadHeight = 120f, BodyRadius = 30f, WallRadius = 50f, ClipRadius = 300f, HitPointMax = 3, InstanceNum = 1, ActiveEnemyNum = 1,
        BodyScaleLow = 1f, BodyScaleHigh = 1f, TurnSpeedLow = 1f, TurnSpeedHigh = 1f, MarchSpeedLow = 1f, MarchSpeedHigh = 1f, Gravity = 0.15f,
        WaitFrameStg0 = 0, WaterMarkLimit = 250, SwingLength = 600f, PollBallStampScale = 2f, TumbleTime = 1000, AnmBlendTime0 = 120, FlySpeed = 5f,
        PivotSpeed = 0.5f, PivotSpeedAware = 1.6f, VomitAnmRate = 1.6f, HeadHomingLimit = 30f, DamageAngle = 180f, TornadoProp = 0.4f, TornadoSpeed = 2f,
        TornadoRollSpeed = 0.06f, TornadoMoveInit = 10000f, TornadoMoveInc = 1f, TornadoMoveLimit = 10720f, WaterHitTimer = 20, HoverTimer = 1200,
        PollBallRange = 10000f, PollBallSpeed = 30f, PollBallFront = 1000f,
    };
    protected override Params P => Prm;
    /// <summary>init's constants: the body hit actor 80 x 300, the head 300 x 500 at col_head, the navel 200 x 300 at heso, mScaledBodyRadius 400; the
    /// Swing's front cone (TNerveBPWait: |yaw diff| &lt; 60); the mouth window of pollut_start (TNerveBPVomit: 25 &lt; frame &lt; 165); the throw (100).</summary>
    public const float BodyHitRadius = 80f, BodyHitHeight = 300f, HeadHitRadius = 300f, HeadHitHeight = 500f, NavelHitRadius = 200f, NavelHitHeight = 300f, ScaledBodyRadius = 400f,
        SwingConeDeg = 60f, MouthOpenFrom = 25f, MouthOpenTo = 165f, ThrowSpeed = 100f, PivotRandomRange = 10000f;
    /// <summary>269: the ticks of the tumble-in's effects (336 the down particles, 348 the shake), the stomp's (30 resetWaterMark, 50 the deflation), the return
    /// clip's frames (140-160 the reset, 35 the deflation), the end clip's shadow-off tick (680), the deflation's length (50), the spit's height over jnt_head (250).</summary>
    public const int TumbleInFxTick = 336, TumbleInShakeTick = 348, StompResetTick = 30, StompDeflateTick = 50, DieShadowOffTick = 680, DeflateTicks = 50;
    public const float ReturnResetFrom = 140f, ReturnResetTo = 160f, ReturnDeflateFrame = 35f, SpitOverHeadUnits = 250f;
    /// <summary>The bite's dust (ms_bopa_swing2 starts at frame 56 of the head clip, swing1 at 67) and the bottle's distance (700 u).</summary>
    public const float SwingFxFrame = 56f, BottleFrontUnits = 700f;
    /// <summary>bosspakuwater.prm: the water he spits back out on a reset.</summary>
    public const int SpitNum = 127; public const float SpitPow = 23f, SpitPowTremble = 8f, SpitSize = 100f, SpitSizeTremble = 25f, SpitDirTremble = 0.35f;

    // ------------------------------------------------------------------------------------------------------------------ the knobs
    /// <summary>The stage-0x37 entrance: he falls in from where he is placed (fall_start / fall_loop / fall_end / getup). Off = he starts on Wait.</summary>
    [Export] public bool StartFalling = true;
    /// <summary>calcHeadDir: the head turns toward Mario during the wait clip (HeadHomingLimit degrees off the clip, 1 degree a tick).</summary>
    [Export] public bool HeadHoming = true;
    /// <summary>The name of the head bone the homing turns (jnt_head; the bone's own X is its turning axis, MsMtxSetRotX).</summary>
    [Export] public string HeadBone = "jnt_head";
    /// <summary>The Swing's throw on Mario in the head's cylinder (TBPHeadHit::throwActor); off = the bite is a pose only.</summary>
    [Export] public bool SwingThrows = true;
    [Export] public bool Rumble = true;
    /// <summary>The camera shakes: the landing's (mode 15), the getup's (16), the tumble-in's (0xE), the tumble's kept shake (0x11) -- the shake prms of this
    /// room are not read yet; King Boo's stand in (knobs).</summary>
    [Export] public SmsCameraShakeMode ShakeLand, ShakeGetUp, ShakeTumbleIn, ShakeTumble;
    [ExportGroup("The fight (269)")]
    /// <summary>mSLWaterMarkLimit: the water hits that fill his belly (the prm's 250).</summary>
    [Export(PropertyHint.Range, "1,1000,1")] public int WaterMarkLimit = 250;
    /// <summary>mSLTumbleTime: ticks on his back with the navel open (the prm's 1000 = 8.3 s).</summary>
    [Export(PropertyHint.Range, "60,6000,10")] public int TumbleTime = 1000;
    /// <summary>calcBellyScale on hip and hara2; off = the clips' belly.</summary>
    [Export] public bool BellySwell = true;
    /// <summary>The water he spits out on a reset (gpModelWaterManager->emitRequest with bosspakuwater.prm); off = none.</summary>
    [Export] public bool SpitsWater = true;
    /// <summary>The Shine (makeShineAppearWithDemo "the boss shine"): the scene, at his place. Empty = res://shine_sprite.tscn.</summary>
    [Export] public PackedScene ShineScene;
    [Export] public bool ShineDemo = true;
    /// <summary>"ボスシャインカメラ": the boss shine camera's demo length (the Rematch's 221 note: Petey's is 600).</summary>
    [Export(PropertyHint.Range, "0,2400,10")] public int ShineDemoTicks = 600;
    /// <summary>bosspaku_end.bmd's body materials are a TEV dissolve (the skin -> the choco goop texture B_RAK_choco2 by an animated threshold) that the glb
    /// kept only as a 13 % alpha: on, the end body wears the main model's skin (its albedo textures, opaque) and the melt is the clip's -- the body sinks
    /// into the spreading puddle (the 34 splat decals, frames 200-330) which dries up by 540. The dissolve itself: later.</summary>
    [Export] public bool EndModelSkin = true;
    /// <summary>272: the bmd's TEV dissolve itself (PeteyEndDissolve.gdshader: the skin -> the choco goop by M_mask against bosspaku_end.brk's konst0 alpha, 0 -> 255 over frames
    /// 0..199; the body cut away by its konst2 alpha, 255 until 299 -> 0 at 329). Off = EndModelSkin's plain skin.</summary>
    [Export] public bool EndDissolve = true;
    /// <summary>The brk's keys: konst0.a reaches 255 at this frame; konst2.a leaves 255 at the next and reaches 0 at the last.</summary>
    public const float DissolveEndFrame = 199f, CutFromFrame = 299f, CutToFrame = 329f;
    public float DissolveNow { get; private set; }
    public float BodyAlphaNow { get; private set; } = 1f;
    [ExportGroup("The swallow (346)")]
    /// <summary>346, the REMADE fight's way on (Jaysonn: "when petey melts when he goes flat instead of it dissapearing it can reach out to mario/enitre floor and
    /// swallows mario"): on, when the melt's puddle lies at its widest (the end clip's SwallowFromFrame) the clip is HELD there and the room's SmsPeteySwallow
    /// (Swallow, else a sibling, else the sms_petey_swallow group) takes over -- the goop reaches for Mario, catches him, he sinks in it like quicksand and
    /// loads the cave. No Shine in this room then. Off, or no such node in the room: the game's own ending -- the puddle dries, the Shine.</summary>
    [Export] public bool SwallowEnding = false;
    [Export] public SmsPeteySwallow Swallow;
    /// <summary>The end clip's frame the swallow starts at: 330, where the splats stop spreading (the game dries them from there to 540).</summary>
    [Export(PropertyHint.Range, "200,540,1")] public float SwallowFromFrame = 330f;
    /// <summary>The swallow has the room (the end clip held, no Shine to come).</summary>
    public bool Swallowing { get; private set; }
    private bool _swallowTried;
    [ExportGroup("The goop (270)")]
    /// <summary>TBPVomit: at the end of pollut_start the goop model (bosspakupollut, 106 f) pours from his mouth and the white stamp model's triangles are
    /// stamped on the pollution layer every frame (gpPollution->stampModel). Off = the vomit is a pose only.</summary>
    [Export] public bool PoursGoop = true;
    /// <summary>The stamp's sampling: one soft disc of this many texels (TexelSize 32 u) per sample point on the white model's triangles, spaced that far.</summary>
    [Export(PropertyHint.Range, "1.5,6,0.5")] public float StampTexels = 2.5f;
    [ExportGroup("The effects (271)")]
    /// <summary>ms_bopa_down: the dust ring of the tumble-in (tick 336, at jnt_Bbone3), an SmsFxBurst scene; empty = res://assets/Sms/Enemy/BossPakkun/Fx/PeteyDown.tscn.</summary>
    [Export] public PackedScene DownFx;
    /// <summary>ms_bopa_wathit: the ENM_WATHIT mark (SmsWaterHitMarks) at each counted hit on his mouth.</summary>
    [Export] public bool WaterHitMarks = true;
    /// <summary>TNerveBPVomit while pollut_end plays: gpModelWaterManager->wind(his facing) -- every flying drop of FLUDD's pool gets 1 u a tick along it: his breath blows the water away.</summary>
    [Export] public bool BreathWind = true;
    public int WindBlown { get; private set; }
    /// <summary>ms_bopa_swing1 / 2: the bite's dust at the hip (jnt_kosi) from frame 56 of the head clip, an SmsFxBurst scene; empty = res://assets/Sms/Enemy/BossPakkun/Fx/PeteySwing.tscn.</summary>
    [Export] public PackedScene SwingFx;
    /// <summary>TNerveBPVomit: on pollut_end at tick 500 of the nerve, a 20 % chance of a large water bottle 700 u in front (makeObjAppear BOTTLE_LARGE) -- the game's line as it
    /// stands (its vomit is over by tick 363 at the prm's 1.6 rate, so it never fires there either); the scene res://assets/Sms/Items/WaterBottle.tscn.</summary>
    [Export] public bool VomitBottle = true;
    public int Bottles { get; private set; }
    public int SwingBursts { get; private set; }
    [ExportGroup("The music and the hit's flash (274)")]
    /// <summary>The room's music -- the level's SmsStageMusic (biancoBoss is stage 55: its stageBgm is the BOSS theme, MSD_BGM_BOSS, MSoundMainSide.cpp 514); empty = the
    /// first SmsStageMusic of the scene. TNerveBPPreDie's tick 0 calls MSBgm::stopTrackBGM(1, 10): the theme's child track 1 (a brass line, 223 notes of program 86)
    /// stopped over 10 frames as he dies, the rest playing on -- the port's theme is one mixdown, so it DIPS the whole by DeathMusicDropDb over those 10 frames
    /// (0 = untouched: a deviation either way). The Shine then appears with its fanfare, MSBgm::startBGM(SHINE_APPEAR), a BGM that replaces the theme: ShineStopsMusic
    /// stops every music player as the Shine is made (SmsActorSound.StopAllMusic).</summary>
    [Export] public AudioStreamPlayer StageMusic;
    [Export(PropertyHint.Range, "-30,0,0.5")] public float DeathMusicDropDb = -5f;
    [Export] public bool ShineStopsMusic = true;
    public bool MusicDropped { get; private set; }
    public int MusicStopped { get; private set; }
    /// <summary>SMS_AddDamageFogEffect (MarioUtil/DrawUtil.cpp) while StompReact / PreDie (TBossPakkun::perform): every material's GX linear fog -- the bmd's fog colour,
    /// (255, 31, 0) -- pulled onto him, from 700 u before his position to 500 u behind it along the view, both swung +-300 u by sin(tick x 0x888) (30 of the director's
    /// 120 ticks: a 4 Hz pulse): the RED FLASH of a hit, a third to five sixths red at his centre. SMS_ResetDamageFogEffect otherwise (the fog at the far plane). On the
    /// EnemyToon shaders' dmg_fog_* uniforms: the body, the navel, the petals (the mouth keeps its import material and stays unfogged).</summary>
    [Export] public bool DamageFog = true;
    [Export] public Color DamageFogColor = new(1f, 0.122f, 0f);
    [Export(PropertyHint.Range, "0.5,10,0.5")] public float DamageFogHz = 4f;
    /// <summary>The fog's share at his position this frame (0 = off), the frames it was drawn.</summary>
    public float DamageFogNow { get; private set; }
    public int DamageFogFrames { get; private set; }
    [ExportGroup("Hints (the game's balloons 0xE0000 / 0xE0001 through the HUD's SmsHintBalloon: /common/2d/balloon.bmg 0 and 1)")]
    /// <summary>275: TBossPakkun's two FLUDD balloons (showMessage -> TGCConsole2::startAppearBalloon(id, true)) on the HUD's SmsHintBalloon (none in the scene = a
    /// debug print), in the FIRST fight only as the game has it (is2ndFightNow: none in episode 5's rematch). Off = none.</summary>
    [Export] public bool ShowHints = true;
    /// <summary>0xE0000, ONCE (unk1C0 bit 0): as pollut_end ends -- his first pour lies on the floor. balloon.bmg 0, "Be careful of / that sludge! / Spray it!" (the
    /// game's own line breaks, its narrow window's: 13 characters a line fit the port's balloon too).</summary>
    [Export(PropertyHint.MultilineText)] public string HintSludge = "Be careful of\nthat sludge!\nSpray it!";
    /// <summary>0xE0001, every THIRD tumble he gets up from unpounded (unk1C4, TNerveBPTumbleOut as getup ends): balloon.bmg 1, "Press < while jumping to pound the
    /// ground!" -- the '<' is the L button's glyph in the game's font; the port's ground pound is L as well (Mario.cs: button_l in the air).</summary>
    [Export(PropertyHint.MultilineText)] public string HintPound = "Press L\nwhile jumping\nto pound the\nground!";
    /// <summary>The balloons shown so far and the last one's text (the drives).</summary>
    public int HintsShown { get; protected set; }
    public string LastHint { get; protected set; } = "";
    [ExportGroup("Sounds (empty = silent)")]
    /// <summary>MSD_SE_BS_BSPAKU_FALL (the flying fall), DOWN (the fatal hit), DAMAGE (a hit).</summary>
    [Export] public AudioStreamPlayer3D FallSound, DownSound, DamageSound;
    [ExportGroup("")]
    [Export] public bool DebugPrint = false;

    public const string BuildMarker = "SMS269_BOSS_PAKKUN_FIGHT";

    // ------------------------------------------------------------------------------------------------------------------ the clips (the archive's order: the game's indices)
    private static readonly string[] Names = { "bosspakupollut", "bosspakupollut_white", "bosspaku_ball_end", "bosspaku_down", "bosspaku_down_end", "bosspaku_down_hit", "bosspaku_down_loop",
        "bosspaku_end", "bosspaku_fall_end", "bosspaku_fall", "bosspaku_fall_start", "bosspaku_fly", "bosspaku_fly_pollut", "bosspaku_fly_start", "bosspaku_getup", "bosspaku_head",
        "bosspaku_hovering", "bosspaku_jump_reaction", "bosspaku_land", "bosspaku_panpan", "bosspaku_pollut_end", "bosspaku_pollut_start", "bosspaku_return", "bosspaku_sleep",
        "bosspaku_tornado", "bosspaku_wait", "bosspaku_water_hit", "pollut_ball", "pollut_ball_stamp", "trunade" };
    private static readonly int[] Frames = { 106, 105, 79, 275, 350, 119, 200, 560, 129, 50, 49, 58, 173, 85, 114, 200, 58, 59, 99, 95, 79, 164, 262, 220, 129, 320, 72, 160, 79, 60 };
    private static readonly bool[] Loops = { true, false, false, false, false, false, true, false, false, true, false, true, false, false, false, false, true, false, false, false, false, false, false, true, false, true, true, true, false, true };
    public const int BckBallEnd = 2, BckDown = 3, BckDownEnd = 4, BckDownHit = 5, BckDownLoop = 6, BckEnd = 7, BckFallEnd = 8, BckFallLoop = 9, BckFallStart = 10, BckFly = 11, BckFlyPollut = 12,
        BckFlyStart = 13, BckGetUp = 14, BckHead = 15, BckHovering = 16, BckJumpReaction = 17, BckLand = 18, BckPanpan = 19, BckPollutEnd = 20, BckPollutStart = 21, BckReturn = 22, BckSleep = 23,
        BckTornado = 24, BckWait = 25, BckWaterHit = 26;
    protected override string[] BckNames => Names;
    protected override int[] BckFrames => Frames;
    protected override bool[] BckLoops => Loops;

    // ------------------------------------------------------------------------------------------------------------------ the nerves (TNerveBP*)
    protected const int NerveFall = NerveSpecies, NerveWait = NerveSpecies + 1, NervePivot = NerveSpecies + 2, NerveSwing = NerveSpecies + 3, NerveVomit = NerveSpecies + 4,
        NerveSwallow = NerveSpecies + 5, NerveTumbleIn = NerveSpecies + 6, NerveTumble = NerveSpecies + 7, NerveTumbleOut = NerveSpecies + 8, NerveGetUp = NerveSpecies + 9,
        NerveStompReact = NerveSpecies + 10, NerveJumpReact = NerveSpecies + 11, NervePreDie = NerveSpecies + 12, NerveDieBP = NerveSpecies + 13;
    private static readonly string[] SpeciesNames = { "Fall", "Wait", "Pivot", "Swing", "Vomit", "Swallow", "TumbleIn", "Tumble", "TumbleOut", "GetUp", "StompReact", "JumpReact", "PreDie", "Die" };
    protected override string NerveName(int n) => n >= NerveSpecies && n < NerveSpecies + SpeciesNames.Length ? SpeciesNames[n - NerveSpecies] : base.NerveName(n);
    protected override int DefaultNerve => StartFalling ? NerveFall : NerveWait;
    /// <summary>348: where the spine goes at the two places the game's nerves hand on -- a fight built on this one (the cave's, SmsPeteyCaveBoss) names its
    /// own. IdleNerve: after the fall-in, the water that stopped before his belly was full, a tumble he got up from and a pound on the navel he survived
    /// (the game: Wait). DieNerve: after PreDie (Die: the melt on the end model, the Shine).</summary>
    protected virtual int IdleNerve => NerveWait;
    protected virtual int DieNerve => NerveDieBP;

    public enum WeakPoint { None = 0, Navel = 1, Mouth = 2, Fly = 3 }
    public WeakPoint Weak { get; protected set; } = WeakPoint.None;
    public int WeakPointNow => (int)Weak;
    /// <summary>calcHeadDir's unk184: the head's turn off the clip, degrees.</summary>
    public float HeadYawNow => _headRot;
    public int Landed { get; private set; }
    public int Throws { get; private set; }
    public int Vomits { get; private set; }
    public bool MouthOpen => Weak == WeakPoint.Mouth;
    /// <summary>mRotation.y, degrees (0 = +Z, growing toward +X).</summary>
    public float YawNow => _yaw;
    /// <summary>269: the water hits that counted (gotWaterDamage), the mark (unk178) and the belly's fill 0..1, the hip drops that landed, the drain running
    /// (unk17C), the tumble timeouts, the Shine, the end clip's bck frame (-1 off), the navel and the belly top in metres (for the drives).</summary>
    public int WaterHits { get; private set; }
    public int WaterMark => _waterMark;
    public float BellyNow => _bellyBlend;
    public int HipDrops { get; private set; }
    /// <summary>The drops he spat back out so far (emitRequest's count).</summary>
    public int SpitDrops { get; private set; }
    /// <summary>270: the pour running (TBPVomit's clip playing), the pours so far, the stamps put on the layers (sample points) so far.</summary>
    public bool Pouring => _pouring;
    public int Pours { get; private set; }
    public int GoopStamps { get; private set; }
    public bool Deflating => _waterReset;
    public int TumbleTimeouts => _tumbleOuts;
    public bool ShineSpawned { get; private set; }
    public float EndClipFrame => _endAnim != null && _endAnim.IsPlaying() && _endRate > 0f ? (float)_endAnim.CurrentAnimationPosition * _endRate : -1f;
    public Vector3 NavelPosMetres => NavelPos() / U;
    public Vector3 BellyTopMetres => _bodyCol != null ? _bodyCol.GlobalPosition + Vector3.Up * 2.3f : GlobalPosition;

    private Skeleton3D _skel; private int _headBone = -1, _colHeadBone = -1, _colBodyBone = -1, _hipBone = -1, _hara2Bone = -1, _hesoBone = -1; private float _headRot;
    private float _pivotGoalYaw; private bool _pivotToMario;
    private Vector3 _lastMarioThrowPos;
    // 269
    private AnimatableBody3D _headPart, _bodyCol; private Node3D _endModel; private AnimationPlayer _endAnim; private float _endRate;
    private int _waterMark, _hitsPending, _hitTimer, _deflate, _tumbleOuts;                 // unk178, unk170, unk174, unk1B8, unk1C4
    private bool _waterReset, _deflating, _headHitOff, _marioRode, _poundCounted, _hint0;   // unk17C, unk1BC, the head's HIT_FILTER_NO_COLLISION, unk190, (once a pound), unk1C0 bit 0
    private SmsHintBalloon _hint; private bool _hintLooked;                                  // 275: the HUD's balloon, looked up once
    private float _bellyBlend;
    // 270: the pour
    private Node3D _vomit, _goop, _stamp; private AnimationPlayer _goopAnim, _stampAnim; private Skeleton3D _stampSkel; private bool _pouring, _stampDumped;
    private GpuParticles3D _jita;
    private GpuParticles3D _watHit, _ase; private Transform3D _watHitLocal = Transform3D.Identity, _aseLocal = Transform3D.Identity; private int _uwaagoBone = -1, _kosiBone = -1; private bool _swingFired;
    private Vector3[] _stampVerts; private int[] _stampIdx, _stampBones; private float[] _stampWeights; private int _stampInfluences; private Transform3D[] _stampBinds; private int[] _stampBindBones;
    private static readonly Vector3 HipStart = new(1f, 0.9f, 0.9f), HipGoal = new(1.3f, 1.7f, 1.7f), Hara2Start = new(1f, 0.8f, 0.8f), Hara2Goal = new(1.4f, 1.4f, 1.6f);

    protected override bool IsFindMario(float k) => false;
    protected override bool IsCollidMove(Node3D other) => false;
    protected override bool WallHopAllowed() => false;
    /// <summary>TBossPakkun::receiveMessage takes nothing from Mario in this fight (false unless asleep or flying): no contact damage, no trample kill -- the
    /// base's hit check is replaced by the navel's (HitCheckMario below).</summary>
    protected override bool IsHitValid(HitMessage msg) => false;
    /// <summary>Water on the body is the head's business (HeadSprayed, through HeadPart); the body itself takes none.</summary>
    public override bool SmsSprayedByWater(Vector3 hitPos) => false;

    protected override void Init()
    {
        ProcessPriority = 100;                                  // the head's pose override runs after Model/AnimationPlayer's pose each frame
        _skel = _model?.FindChild("*", true, false) as Skeleton3D;
        if (_skel == null && _model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _skel = n as Skeleton3D; break; }
        _headBone = _skel != null ? _skel.FindBone(HeadBone) : -1;
        if (_skel != null) { _colHeadBone = _skel.FindBone("col_head"); _colBodyBone = _skel.FindBone("col_body"); _hipBone = _skel.FindBone("hip"); _hara2Bone = _skel.FindBone("hara2"); _hesoBone = _skel.FindBone("heso"); }
        _headPart = GetNodeOrNull<AnimatableBody3D>("HeadPart"); _bodyCol = GetNodeOrNull<AnimatableBody3D>("BodyCol");
        if (_headPart is SmsBossPakkunHead hp) hp.Boss = this;
        // his own binder walks the MAP (TMapCollisionManager's col_body is for Mario): his feet never meet his body or his head, which ride along
        if (_bodyCol != null) AddCollisionExceptionWith(_bodyCol);
        if (_headPart != null) AddCollisionExceptionWith(_headPart);
        _endModel = GetNodeOrNull<Node3D>("EndModel");
        if (_endModel != null)
        {
            _endModel.Visible = false;
            foreach (Node n in _endModel.FindChildren("*", "AnimationPlayer", true, false)) { _endAnim = n as AnimationPlayer; break; }
            if (EndModelSkin) DressEndModel();
            if (EndDissolve) DressEndDissolve();
        }
        SetupPour();
        _jita = GetNodeOrNull<GpuParticles3D>("Jita");
        _watHit = GetNodeOrNull<GpuParticles3D>("WatHit"); _ase = GetNodeOrNull<GpuParticles3D>("Ase");
        if (_watHit != null) { _watHitLocal = _watHit.Transform; _watHit.Emitting = false; }
        if (_ase != null) { _aseLocal = _ase.Transform; _ase.Emitting = false; }
        _watHitW = GetNodeOrNull<GpuParticles3D>("WatHitW");
        if (_watHitW != null) { _watHitWLocal = _watHitW.Transform; _watHitW.Emitting = false; }
        GatherFogMaterials();
        StageMusic ??= FindStageMusic();
        if (_skel != null) { _uwaagoBone = _skel.FindBone("jnt_uwaago2"); _kosiBone = _skel.FindBone("jnt_kosi"); }
        ShineScene ??= ResourceLoader.Exists("res://shine_sprite.tscn") ? GD.Load<PackedScene>("res://shine_sprite.tscn") : null;
        ShakeLand ??= new SmsCameraShakeMode { TimeTicks = 80, AmpX = 150f, VelX = 4000 };
        ShakeGetUp ??= new SmsCameraShakeMode { TimeTicks = 150, AmpX = 400f, VelX = 4000, AmpY = 50f, VelY = 300, AmpZ = 600f, VelZ = 3000 };
        ShakeTumbleIn ??= new SmsCameraShakeMode { TimeTicks = 150, AmpX = 400f, VelX = 4000, AmpY = 50f, VelY = 300, AmpZ = 600f, VelZ = 3000 };
        ShakeTumble ??= new SmsCameraShakeMode { TimeTicks = 40, AmpX = 40f, VelX = 3000, AmpZ = 30f, VelZ = 2000 };
        FollowBones();
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: skeleton {(_skel != null ? _skel.GetBoneCount().ToString() : "none")} bones, head bone {_headBone}; start {NerveName(DefaultNerve)}");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Engine.IsEditorHint() || _skel == null) return;
        if (_headBone >= 0) HeadDir((float)delta);
        BellyScale();
        if (_jita != null) _jita.Emitting = _cur == NerveTumble && !_dead;        // ms_bopa_jita: the struggle's dust while he tumbles
        if (_cur == NerveDieBP && !_dead) DissolveTick();
        if (_watHit != null) _watHit.Emitting = _cur == NerveSwallow && !_dead;                                      // ms_bopa_wathit: the water bursting on his mouth while he swallows
        if (_ase != null) _ase.Emitting = !_dead && (IsBck(BckDownLoop) || IsBck(BckWaterHit));                     // ms_bopa_ase: his sweat on down_loop / water_hit
        if (_watHitW != null) _watHitW.Emitting = _cur == NerveSwallow && !_dead;                                    // 274: ms_bopa_wathit_w: the water riding the splash
        DamageFogTick((float)delta);
        MusicTick((float)delta);
    }

    /// <summary>TBossPakkunMtxCalc::calcBellyScale on hip (joint 4) and hara2 (36): the fill is mark / limit, or while a reset runs unk1B8 / 50 (the deflation);
    /// the blend is JMAHermiteInterpolation(fill, 0, 0, 10, 1, 1, 0) = 8 f^3 - 17 f^2 + 10 f (the tangent of 10 at the start makes it OVERSHOOT: 1.79 at
    /// 42 % full, back to 1 at full -- the game's), and the joint's matrix is multiplied by start + blend x (goal - start): hip 1 / 0.9 / 0.9 -> 1.3 / 1.7
    /// / 1.7, hara2 1 / 0.8 / 0.8 -> 1.4 / 1.4 / 1.6. So the EMPTY belly is the slimmer start scale, every frame, on top of the animation's pose. A bone
    /// whose scale the clip did not re-set this frame (the pose still reads as what we last wrote) is scaled from the base we remembered, not again.</summary>
    private void BellyScale()
    {
        float progress = _waterReset ? _deflate / (float)DeflateTicks : Mathf.Min(_waterMark, WaterMarkLimit) / (float)Math.Max(1, WaterMarkLimit);
        progress = Mathf.Clamp(progress, 0f, 1f);
        _bellyBlend = ((8f * progress - 17f) * progress + 10f) * progress;
        if (!BellySwell) return;
        if (_hipBone >= 0) ScaleBone(_hipBone, HipStart.Lerp(HipGoal, _bellyBlend), ref _hipBase, ref _hipSet);
        if (_hara2Bone >= 0) ScaleBone(_hara2Bone, Hara2Start.Lerp(Hara2Goal, _bellyBlend), ref _hara2Base, ref _hara2Set);
    }
    private Vector3 _hipBase, _hipSet = new(float.NaN, 0f, 0f), _hara2Base, _hara2Set = new(float.NaN, 0f, 0f);
    private void ScaleBone(int bone, Vector3 by, ref Vector3 baseScale, ref Vector3 lastSet)
    {
        Vector3 cur = _skel.GetBonePoseScale(bone);
        if (float.IsNaN(lastSet.X) || !cur.IsEqualApprox(lastSet)) baseScale = cur;     // the clip wrote the pose this frame (or the first time)
        lastSet = baseScale * by;
        _skel.SetBonePoseScale(bone, lastSet);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (Engine.IsEditorHint()) return;
        FollowBones();
        PourTick();
    }

    /// <summary>The head hit actor to col_head (getJointTransByIndex(1)) and the walkable body to col_body's matrix (setGroundCollision: anm mtx 2), every frame.</summary>
    private void FollowBones()
    {
        if (_skel == null) return;
        if (_headPart != null && _colHeadBone >= 0) _headPart.GlobalPosition = (_skel.GlobalTransform * _skel.GetBoneGlobalPose(_colHeadBone)).Origin;
        if (_watHit != null && _headBone >= 0) { Transform3D h = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_headBone); _watHit.GlobalTransform = new Transform3D(h.Basis.Orthonormalized(), h.Origin) * _watHitLocal; }
        if (_ase != null && _uwaagoBone >= 0) { Transform3D j = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_uwaagoBone); _ase.GlobalTransform = new Transform3D(j.Basis.Orthonormalized(), j.Origin) * _aseLocal; }
        if (_watHitW != null && _headBone >= 0) { Transform3D h = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_headBone); _watHitW.GlobalTransform = new Transform3D(h.Basis.Orthonormalized(), h.Origin) * _watHitWLocal; }
        if (_bodyCol != null && _colBodyBone >= 0 && !_dead)
        {
            Transform3D t = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_colBodyBone);
            _bodyCol.GlobalTransform = new Transform3D(t.Basis.Orthonormalized(), t.Origin);
        }
    }

    /// <summary>TBossPakkun::perform's CUE_MOVE bookkeeping, every tick: a reset (unk17C) drains the mark (limit / 100 a tick) and ends when the mark is gone;
    /// off a reset the hit timer feeds the Swallow's pending count a tick; the deflation clock (unk1B8, 50) runs down once started (unk1BC) -- the belly reads
    /// it while the reset runs; Mario jumping off his body with the navel open -> JumpReact pushed on top.</summary>
    protected override void MoveObjectPre()
    {
        if (_waterReset)
        {
            if (_waterMark <= 0) { _waterReset = false; _waterMark = 0; }                   // the drain is over when the mark is (unk178 <= 0)
            else { int step = Math.Max(1, WaterMarkLimit / 100); _waterMark = Math.Max(0, _waterMark - step); }
        }
        if (!_waterReset && _hitTimer > 0) { _hitTimer--; _hitsPending++; }
        if (_deflating) { if (_deflate <= 0) { _deflating = false; _deflate = 0; } else _deflate--; }
        if (Weak == WeakPoint.Navel && CheckMarioRiding() && _cur != NerveJumpReact) PushNerve(NerveJumpReact);
    }

    /// <summary>TBossPakkun::checkMarioRiding: Mario standing on his body (BodyCol) who then leaves it upward -- the edge, once per ride (unk190).</summary>
    private bool CheckMarioRiding()
    {
        if (_mario == null || _bodyCol == null) return false;
        bool onBody = MarioOnBody();
        if (!_marioRode) { if (onBody) _marioRode = true; return false; }
        if (onBody) return false;
        _marioRode = false;
        return _mario.Velocity.Y > 1f;
    }
    /// <summary>Mario on his floor with BodyCol under his feet: a short ray down from his position on the map layer (a standing Mario is snapped to his
    /// floor, which leaves no slide collision to read).</summary>
    public bool MarioOnBody()
    {
        if (_mario == null || _bodyCol == null || !_mario.IsOnFloor()) return false;
        var space = GetWorld3D().DirectSpaceState;
        Vector3 from = _mario.GlobalPosition + Vector3.Up * 0.3f;
        var rq = PhysicsRayQueryParameters3D.Create(from, from + Vector3.Down * 1.0f, 1);
        rq.Exclude = new Godot.Collections.Array<Rid> { _mario.GetRid() };
        var hit = space.IntersectRay(rq);
        return hit.Count > 0 && hit["collider"].As<GodotObject>() == _bodyCol;
    }

    /// <summary>TBossPakkunMtxCalc::calcHeadDir: on the wait clip the wanted turn is the yaw from the head to Mario (relative to the head's own axis),
    /// clamped to HeadHomingLimit; the turn moves toward it 1 degree a tick (120 a second); off the wait clip it moves back to the clip's pose. The
    /// result is a rotation about the head bone's X (MsMtxSetRotX) on top of the animation's pose.</summary>
    private void HeadDir(float dt)
    {
        Transform3D headG = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_headBone);
        float desired;
        if (HeadHoming && IsBck(BckWait) && _mario != null && !_dead)
        {
            Vector3 axis = headG.Basis.Y; axis.Y = 0f;                       // headMtx[0][1], headMtx[2][1]: the head's own axis in XZ
            Vector3 toMario = _mario.GlobalPosition - headG.Origin; toMario.Y = 0f;
            float headAngle = axis.LengthSquared() > 1e-8f ? YawOf(axis) : _yaw;
            desired = Wrap360(_headRot + YawOf(toMario));
            float d = AngleDiff(desired, headAngle);
            d = Mathf.Clamp(d, -Prm.HeadHomingLimit, Prm.HeadHomingLimit);
            desired = d;                                                    // limitedDelta
        }
        else desired = 0f;
        float turn = Mathf.Clamp(AngleDiff(desired, _headRot), -1f, 1f) * dt * SmsUnits.TicksPerSecond;   // 1 degree a tick, in this frame's ticks
        _headRot += turn;
        Quaternion q = _skel.GetBonePoseRotation(_headBone) * new Quaternion(Vector3.Right, Mathf.DegToRad(_headRot));
        _skel.SetBonePoseRotation(_headBone, q);
    }
    private static float YawOf(Vector3 v) => Wrap360(Mathf.RadToDeg(Mathf.Atan2(v.X, v.Z)));   // MsGetRotFromZaxisY: 0 = +Z, growing toward +X

    // ------------------------------------------------------------------------------------------------------------------ the spine
    protected override bool ExecuteNerve(int n)
    {
        switch (n)
        {
            case NerveFall:                                      // TNerveBPFall
                if (_time == 0) { _noBind = false; _airborne = true; SetBck(BckFallStart); }
                if (IsBck(BckFallStart)) { if (BckEnded()) SetBck(BckFallLoop); }
                else if (IsBck(BckFallLoop))
                {
                    if (!_airborne)
                    {
                        SetBck(BckFallEnd); Landed++;
                        SmsCameraShake.Current?.StartMode(ShakeLand, 1f); RumblePad(2);
                        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: landed at y {Pos().Y:F0} u after {_time} ticks");
                    }
                }
                else if (IsBck(BckFallEnd)) { if (BckEnded()) { SetBck(BckGetUp); SmsCameraShake.Current?.StartMode(ShakeGetUp, 1f); RumblePad(0); } }
                else if (IsBck(BckGetUp) && BckEnded()) { PushAfterCurrent(IdleNerve); return true; }
                return false;

            case NerveWait:                                      // TNerveBPWait
            {
                Vector3 toMario = Pos() - MarioPos();
                if (toMario.LengthSquared() < Prm.SwingLength * Prm.SwingLength)
                {
                    float desiredYaw = YawOf(-toMario);
                    if (MathF.Abs(AngleDiff(desiredYaw, _yaw)) < SwingConeDeg) { PushAfterCurrent(NerveWait); PushAfterCurrent(NerveSwing); return true; }
                    PushAfterCurrent(NerveWait); PushAfterCurrent(NerveVomit);
                    _pivotToMario = true; PushAfterCurrent(NervePivot);
                    return true;
                }
                if (_time == 0) SetBck(BckWait);
                if (_time >= Prm.WaitFrameStg0 && BckEnded())
                {
                    // stage 2's Cannon and episode 5's tornado / take-off are not this room's: a turn to a random point, then the vomit
                    PushAfterCurrent(NerveWait); PushAfterCurrent(NerveVomit);
                    Vector3 goal = Pos(); goal.X += PivotRandomRange * (Rand() - 0.5f); goal.Z += PivotRandomRange * (Rand() - 0.5f);
                    _pivotToMario = false; _pivotGoalYaw = YawOf(goal - Pos());
                    PushAfterCurrent(NervePivot);
                    return true;
                }
                return false;
            }

            case NervePivot:                                     // TNerveBPPivot: turnToCurPathNode
            {
                if (_time == 0) SetBck(BckWait);
                Vector3 d = Pos() - MarioPos();
                float speed = d.LengthSquared() < Prm.SwingLength * Prm.SwingLength ? Prm.PivotSpeedAware : Prm.PivotSpeed;
                float goalYaw = _pivotToMario ? YawOf(MarioPos() - Pos()) : _pivotGoalYaw;
                float diff = AngleDiff(goalYaw, _yaw);
                if (MathF.Abs(diff) <= speed) { _yaw = goalYaw; return true; }
                _yaw = Wrap360(_yaw + MathF.Sign(diff) * speed);
                return false;
            }

            case NerveSwing:                                     // TNerveBPSwing (+ TBPHeadHit::throwActor while the head clip plays)
                if (_time == 0) { SetBck(BckHead); _swingFired = false; }
                if (!_swingFired && BckFrame() >= SwingFxFrame) { _swingFired = true; SwingBurst(); }
                if (SwingThrows) ThrowCheck();
                return BckEnded();

            case NerveVomit:                                     // TNerveBPVomit
            {
                if (_time == 0) { SetBck(BckPollutStart); SetBckRate(Prm.VomitAnmRate); Vomits++; }
                if (IsBck(BckPollutStart))
                {
                    float f = BckFrame();
                    Weak = f > MouthOpenFrom && f < MouthOpenTo ? WeakPoint.Mouth : WeakPoint.None;
                    if (BckEnded())
                    {
                        Weak = WeakPoint.None;
                        SetBck(BckPollutEnd);                        // the goop poured out (TBPVomit::vomit) and the rumble
                        StartPour();
                        RumblePad(1);
                    }
                    return false;
                }
                if (IsBck(BckPollutEnd) && VomitBottle && _time == 500 && Rand() < 0.2f) SpawnBottle();
                if (IsBck(BckPollutEnd) && BreathWind) { var pool = _mario?.GetNodeOrNull<SmsWaterDrops>("SmsWaterDrops"); if (pool != null) WindBlown += pool.Wind(new Vector3(MathF.Sin(Mathf.DegToRad(_yaw)), 0f, MathF.Cos(Mathf.DegToRad(_yaw)))); }   // his breath: gpModelWaterManager->wind along his facing, every tick of pollut_end
                if (IsBck(BckPollutEnd) && BckEnded()) { Hint(0xE0000, HintSludge); return true; }
                return false;
            }

            case NerveSwallow:                                   // TNerveBPSwallow
                if (_time == 0) ChangeBck(BckWaterHit);
                if (_waterMark >= WaterMarkLimit) { PushAfterCurrent(NerveTumbleIn); Weak = WeakPoint.None; _hitsPending = 0; return true; }
                if (_hitsPending != 0) { ChangeBck(BckWaterHit); _hitsPending = 0; return false; }
                Weak = WeakPoint.None; PushAfterCurrent(IdleNerve); return true;

            case NerveTumbleIn:                                  // TNerveBPTumbleIn
                if (_time == 0) ChangeBck(BckDown);
                if (_time == TumbleInFxTick) DownBurst();
        if (_time == TumbleInShakeTick) { SmsCameraShake.Current?.StartMode(ShakeTumbleIn, 1f); RumblePad(2); }
                if (BckEnded()) { PushAfterCurrent(NerveTumble); return true; }
                return false;

            case NerveTumble:                                    // TNerveBPTumble
                if (_time == 0) { ChangeBck(BckDownLoop); Weak = WeakPoint.Navel; _poundCounted = false; }
                if (_time % 40 == 0) SmsCameraShake.Current?.StartMode(ShakeTumble, 1f);        // keepShake(0x11)
                if ((_time / 60) % 2 != 0 && _time % 24 == 0) RumblePad(0);     // rumblePad(0) every tick of the odd 60-tick windows: refreshed each 0.2 s here
                if (_time >= TumbleTime) { Weak = WeakPoint.None; PushAfterCurrent(NerveTumbleOut); return true; }
                return false;

            case NerveTumbleOut:                                 // TNerveBPTumbleOut
                if (_time == 0) { ChangeBck(BckGetUp); SmsCameraShake.Current?.StartMode(ShakeGetUp, 1f); RumblePad(0); }
                if (IsBck(BckGetUp) && BckEnded())
                {
                    ChangeBck(BckReturn);
                    if (++_tumbleOuts >= 3) { Hint(0xE0001, HintPound); _tumbleOuts = 0; }
                    return false;
                }
                if (IsBck(BckReturn))
                {
                    float f = BckFrame();
                    if (f > ReturnResetFrom && f < ReturnResetTo) ResetWaterMark();
                    if (f > ReturnDeflateFrame) _deflating = true;
                    if (BckEnded()) { PushAfterCurrent(IdleNerve); return true; }
                }
                return false;

            case NerveGetUp:                                     // TNerveBPGetUp
                if (_time == 0) { ChangeBck(BckGetUp); SmsCameraShake.Current?.StartMode(ShakeGetUp, 1f); RumblePad(0); }
                if (IsBck(BckGetUp) && BckEnded()) { ChangeBck(BckPanpan); return false; }
                if (IsBck(BckPanpan) && BckEnded()) return true;
                return false;

            case NerveStompReact:                                // TNerveBPStompReact
                if (_time == 0) { ChangeBck(BckDownHit); _headHitOff = true; }
                if (_time == StompResetTick) ResetWaterMark();
                if (_time == StompDeflateTick) _deflating = true;
                if (BckEnded()) { _headHitOff = false; return true; }
                return false;

            case NerveJumpReact:                                 // TNerveBPJumpReact
                if (_time == 0) ChangeBck(BckJumpReaction);
                return BckEnded();

            case NervePreDie:                                    // TNerveBPPreDie
                if (_time == 0) { ChangeBck(BckDownHit); _headHitOff = true; ResetWaterMark(); Weak = WeakPoint.None; KillSmallEnemies(); MusicDrop(); }   // 274: MSBgm::stopTrackBGM(1, 10)
                if (BckEnded()) { PushAfterCurrent(DieNerve); return true; }
                return false;

            case NerveDieBP:                                     // TNerveBPDie: the END model's clip, then the kill and the Shine with its demo
                if (_time == 0) StartEndModel();
                if (_time == DieShadowOffTick && _endModel != null) foreach (Node g in _endModel.FindChildren("*", "GeometryInstance3D", true, false)) ((GeometryInstance3D)g).CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
                if (_time < 4) return false;                     // the clip takes a frame to start
                if (Swallowing) return false;                    // 346: the swallow has the room -- the puddle is held where it lies, no Shine
                if (SwallowEnding && !_swallowTried && EndClipFrame >= SwallowFromFrame) { _swallowTried = true; if (BeginSwallow()) return false; }
                if (_endAnim == null || !_endAnim.IsPlaying())
                {
                    SpawnShine();
                    Dead();
                    if (_endModel != null) _endModel.Visible = false;
                    if (_bodyCol != null) _bodyCol.CollisionLayer = 0;
                    if (_headPart != null) _headPart.CollisionLayer = 0;
                    return true;
                }
                return false;
        }
        return base.ExecuteNerve(n);
    }

    /// <summary>TBossPakkun::changeBck: the same clip still playing is left alone (its frame controller runs on); a change restarts (the game's motion blend,
    /// TBossPakkunMtxCalc, is not ported: the base's cut).</summary>
    protected void ChangeBck(int i) { if (IsBck(i) && !BckEnded()) return; SetBck(i); }

    // ------------------------------------------------------------------------------------------------------------------ the water (269)
    /// <summary>TBPHeadHit::receiveMessage for HIT_MESSAGE_SPRAYED_BY_WATER: a drop on the head is spent whatever the state; in the MOUTH window, with Mario
    /// within DamageAngle / 2 of his facing, gotWaterDamage. (Asleep / flying -- episode 5 -- not here.)</summary>
    public virtual bool HeadSprayed(Vector3 hitPosMetres)
    {
        if (_dead) return false;
        if (Weak != WeakPoint.Mouth || _headHitOff || _mario == null) return true;
        Vector3 toMario = MarioPos() - HeadHitPos(); toMario.Y = 0f;
        if (MathF.Abs(AngleDiff(YawOf(toMario), _yaw)) < 0.5f * Prm.DamageAngle) GotWaterDamage();
        return true;
    }
    /// <summary>TBossPakkun::gotWaterDamage: while no reset runs, the pending count and the mark + 1 (to the limit), the hit timer = WaterHitTimer, and the spine
    /// reset to Swallow unless it is there already.</summary>
    private void GotWaterDamage()
    {
        if (_waterReset) return;
        _hitsPending++; WaterHits++;
        if (WaterHitMarks) SmsWaterHitMarks.Emit(this, HeadHitPos() / U);
        if (_waterMark < WaterMarkLimit) _waterMark++;
        _hitTimer = Prm.WaterHitTimer;
        if (_cur != NerveSwallow) { _stack.Clear(); SetNext(NerveSwallow); }
    }
    /// <summary>TBossPakkun::resetWaterMark: once per reset -- the drain begins (unk17C), the timers clear, the deflation clock is set to 50, and the water he
    /// swallowed is spat from jnt_head + 250 u: 127 drops up (dir tremble 0.35), power 23 +- 8 u a tick, size 100 +- 25 u.</summary>
    private void ResetWaterMark()
    {
        if (_waterReset) return;
        _waterReset = true; _hitTimer = 0; _hitsPending = 0; _deflate = DeflateTicks;
        var drops = SpitsWater && _skel != null && _headBone >= 0 ? _mario?.GetNodeOrNull<SmsWaterDrops>("SmsWaterDrops") : null;   // TModelWaterManager: FLUDD's pool (Mario's child)
        if (drops != null)
        {
            Vector3 at = (_skel.GlobalTransform * _skel.GetBoneGlobalPose(_headBone)).Origin + Vector3.Up * (SpitOverHeadUnits / U);   // the pool's positions are world metres
            SpitDrops += drops.Emit(SpitNum, at, Vector3.Up, SpitDirTremble, SpitPow, SpitPowTremble, SpitSize, SpitSizeTremble, 1, Vector3.Zero);
        }
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the water mark reset ({WaterHits} hits so far)");
    }

    // ------------------------------------------------------------------------------------------------------------------ the navel (269)
    /// <summary>TBPNavel::receiveMessage: HIP_DROP with the navel open -> gotHipDropDamage (TRAMPLE: nothing). The port's check (the base's cylinder pair, every
    /// fourth tick): Mario's attack cylinder (TrampleRadius x AttackHeight) on the navel's (heso, 200 x 300 UP from the joint, a hit actor's cylinder) while he
    /// is in his ground-pound fall, or in the landing frames with the navel under him (TMario::hitHipDrop -- the fall can cross the 300 u between two checks)
    /// -- once per pound.</summary>
    protected override void HitCheckMario()
    {
        if (_mario == null || _dead) return;
        var st = _mario.stateOfMario;
        bool pound = st == Mario.MarioState.groundPoundFalling || st == Mario.MarioState.groundPoundLanding;
        if (!pound) { _poundCounted = false; return; }
        if (Weak != WeakPoint.Navel || _poundCounted) return;
        Vector3 navel = NavelPos(), m = MarioPos();
        if (!CheckDistance(m, SmsParams.Mario.TrampleRadius, SmsParams.Mario.AttackHeight, navel, NavelHitRadius, NavelHitHeight)) return;
        if (st == Mario.MarioState.groundPoundFalling && _mario.Velocity.Y >= 0f) return;
        _poundCounted = true;
        GotHipDropDamage();
    }
    private Vector3 NavelPos() => _skel != null && _hesoBone >= 0 ? (_skel.GlobalTransform * _skel.GetBoneGlobalPose(_hesoBone)).Origin * U : Pos() + Vector3.Up * 160f;
    /// <summary>TBossPakkun::gotHipDropDamage: HP - 1, the navel closed; 0 left -> PreDie (BSPAKU_DOWN); else (not mid-TumbleOut) BSPAKU_DAMAGE and the spine
    /// reset to Wait with GetUp and StompReact pushed on it (StompReact runs first).</summary>
    private void GotHipDropDamage()
    {
        _hp = Math.Max(0, _hp - 1); HipDrops++;
        Weak = WeakPoint.None;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: a HIP DROP on the navel -- hp {_hp}");
        if (_hp == 0)
        {
            if (_cur != NervePreDie && _cur != NerveDieBP) { _stack.Clear(); SetNext(NervePreDie); Play(DownSound); }
        }
        else if (_cur != NerveTumbleOut)
        {
            Play(DamageSound);
            _stack.Clear(); SetNext(IdleNerve); PushNerve(NerveGetUp); PushNerve(NerveStompReact);
        }
    }

    // ------------------------------------------------------------------------------------------------------------------ the goop (270)
    /// <summary>TBPVomit's two MActors under Vomit: Goop (bosspakupollut.bmd) and Stamp (bosspakupollut_white.bmd, never drawn); the stamp mesh's arrays
    /// and its skin's binds are read once so its skinned triangles can be stamped each frame.</summary>
    private void SetupPour()
    {
        _vomit = GetNodeOrNull<Node3D>("Vomit"); if (_vomit == null) return;
        _goop = _vomit.GetNodeOrNull<Node3D>("Goop"); _stamp = _vomit.GetNodeOrNull<Node3D>("Stamp");
        if (_goop != null) foreach (Node n in _goop.FindChildren("*", "AnimationPlayer", true, false)) { _goopAnim = n as AnimationPlayer; break; }
        if (_stamp != null)
        {
            foreach (Node n in _stamp.FindChildren("*", "AnimationPlayer", true, false)) { _stampAnim = n as AnimationPlayer; break; }
            foreach (Node n in _stamp.FindChildren("*", "Skeleton3D", true, false)) { _stampSkel = n as Skeleton3D; break; }
            MeshInstance3D mi = null;
            foreach (Node n in _stamp.FindChildren("*", "MeshInstance3D", true, false)) { mi = n as MeshInstance3D; break; }
            if (mi?.Mesh != null && mi.Mesh.GetSurfaceCount() > 0 && mi.Skin != null && _stampSkel != null)
            {
                var arrays = mi.Mesh.SurfaceGetArrays(0);
                _stampVerts = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var idx = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                if (idx.Length == 0) { idx = new int[_stampVerts.Length]; for (int i = 0; i < idx.Length; i++) idx[i] = i; }
                _stampIdx = idx;
                _stampBones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
                _stampWeights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                _stampInfluences = _stampVerts.Length > 0 ? _stampBones.Length / _stampVerts.Length : 0;
                _stampBinds = new Transform3D[mi.Skin.GetBindCount()]; _stampBindBones = new int[_stampBinds.Length];
                for (int b = 0; b < _stampBinds.Length; b++)
                {
                    _stampBinds[b] = mi.Skin.GetBindPose(b);
                    int bone = mi.Skin.GetBindBone(b); if (bone < 0) bone = _stampSkel.FindBone(mi.Skin.GetBindName(b));
                    _stampBindBones[b] = bone;
                }
                if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the stamp model -- {_stampVerts.Length} verts, {_stampIdx.Length / 3} tris, {_stampInfluences} influences, {_stampBinds.Length} binds");
            }
        }
        if (_goop != null) _goop.Visible = false; if (_stamp != null) _stamp.Visible = false;
    }
    /// <summary>TBPVomit::vomit: both models take his base TR matrix (frozen: Vomit is top-level) and start their clips (0 bosspakupollut, 1 _white) --
    /// 60 bck frames a second over the glb's own rate.</summary>
    private void StartPour()
    {
        if (!PoursGoop || _vomit == null || _goopAnim == null) return;
        _vomit.GlobalTransform = new Transform3D(Basis.FromEuler(new Vector3(0f, Mathf.DegToRad(_yaw), 0f)), GlobalPosition);
        PlayAt60(_goopAnim, Names[0], Frames[0]);
        if (_stampAnim != null) PlayAt60(_stampAnim, Names[1], Frames[1]);
        if (_goop != null) _goop.Visible = true;
        _pouring = true; Pours++;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the goop pours (yaw {_yaw:F0})");
    }
    private static void PlayAt60(AnimationPlayer ap, string clipName, int frames)
    {
        if (!ap.HasAnimation(clipName)) { foreach (string n in ap.GetAnimationList()) { clipName = n; break; } if (!ap.HasAnimation(clipName)) return; }
        var clip = ap.GetAnimation(clipName); clip.LoopMode = Animation.LoopModeEnum.None;
        float rate = clip.Length > 0f ? frames / (float)clip.Length : 60f;        // the glb's frames a second (MeltyTool writes 30)
        ap.Play(clipName); ap.Seek(0f, true); ap.SpeedScale = 60f / rate;
    }
    /// <summary>TBPVomit::perform: while the goop clip runs, the white model's skinned triangles are stamped on the pollution layers (stampModel) -- here as
    /// soft discs of StampTexels texels at sample points that far apart over each triangle, at the layer's own height; at the clip's end both
    /// models go (vomitFinished).</summary>
    private void PourTick()
    {
        if (!_pouring) return;
        if (_goopAnim == null || !_goopAnim.IsPlaying()) { EndPour(); return; }
        if (_stampSkel == null || _stampVerts == null || SmsPollutionMap.Layers.Count == 0) return;
        float texel = SmsPollutionMap.Layers[0].TexelSize;
        float step = StampTexels * texel / U;                                       // metres between samples
        float sizeUnits = StampTexels * texel;
        Transform3D skelG = _stampSkel.GlobalTransform;
        var bonePose = new Transform3D[_stampBinds.Length];
        for (int b = 0; b < _stampBinds.Length; b++)
            bonePose[b] = _stampBindBones[b] >= 0 ? skelG * _stampSkel.GetBoneGlobalPose(_stampBindBones[b]) * _stampBinds[b] : skelG;
        var world = new Vector3[_stampVerts.Length];
        for (int v = 0; v < world.Length; v++)
        {
            Vector3 acc = Vector3.Zero; float wsum = 0f;
            for (int k = 0; k < _stampInfluences; k++)
            {
                float w = _stampWeights[v * _stampInfluences + k]; if (w <= 0f) continue;
                int bind = _stampBones[v * _stampInfluences + k]; if (bind < 0 || bind >= bonePose.Length) continue;
                acc += bonePose[bind] * _stampVerts[v] * w; wsum += w;
            }
            world[v] = wsum > 0f ? acc / wsum : skelG * _stampVerts[v];
        }
        if (DebugPrint && GoopStamps == 0)
        {
            int b0 = Math.Min(2, _stampBinds.Length - 1);
            GD.Print($"[SMS bosspakkun] stamp skin: bind[{b0}] bone {_stampBindBones[b0]} origin {_stampBinds[b0].Origin} | bone global pose origin {(_stampBindBones[b0] >= 0 ? _stampSkel.GetBoneGlobalPose(_stampBindBones[b0]).Origin : Vector3.Zero)} | bone rest origin {(_stampBindBones[b0] >= 0 ? _stampSkel.GetBoneGlobalRest(_stampBindBones[b0]).Origin : Vector3.Zero)} | v[0] {_stampVerts[0]} bones {_stampBones[0]},{(_stampInfluences > 1 ? _stampBones[1] : -1)} w {_stampWeights[0]:F2} | world[0] {world[0]} | skel origin {skelG.Origin} scale {skelG.Basis.Scale}");
        }
        if (DebugPrint && _goopAnim.CurrentAnimationPosition > 0.5 * _goopAnim.CurrentAnimationLength && !_stampDumped)
        {
            _stampDumped = true;
            Vector3 lo = world[0], hi = world[0];
            foreach (var w in world) { lo = lo.Min(w); hi = hi.Max(w); }
            var sb = new System.Text.StringBuilder();
            for (int b = 0; b < _stampBindBones.Length; b++) if (_stampBindBones[b] >= 0) { var gp = _stampSkel.GetBoneGlobalPose(_stampBindBones[b]); sb.Append($" {_stampSkel.GetBoneName(_stampBindBones[b])}@{gp.Origin.Z:F0}/{gp.Basis.Scale.X:F3}"); }
            GD.Print($"[SMS bosspakkun] stamp mid-clip: skinned verts x {lo.X:F1}..{hi.X:F1} z {lo.Z:F1}..{hi.Z:F1} (m, world); bones z/scale:{sb}");
        }
        int stamps = 0;
        for (int t = 0; t + 2 < _stampIdx.Length; t += 3)
        {
            Vector3 a = world[_stampIdx[t]], b2 = world[_stampIdx[t + 1]], c = world[_stampIdx[t + 2]];
            float longest = MathF.Max((a - b2).Length(), MathF.Max((b2 - c).Length(), (c - a).Length()));
            int n = Math.Clamp((int)MathF.Ceiling(longest / step), 1, 12);
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n - i; j++)
                {
                    float u = i / (float)n, w = j / (float)n;
                    Vector3 p = a + (b2 - a) * u + (c - a) * w;
                    var layer = SmsPollutionMap.LayerAt(p); if (layer == null) continue;
                    p.Y = layer.SurfaceYAt(p);
                    layer.Stamp(1, p, sizeUnits); stamps++;
                }
        }
        GoopStamps += stamps;
    }
    /// <summary>ms_bopa_down at jnt_Bbone3 (anm mtx 14), unbound where it fires.</summary>
    private void DownBurst()
    {
        DownFx ??= ResourceLoader.Exists("res://assets/Sms/Enemy/BossPakkun/Fx/PeteyDown.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Enemy/BossPakkun/Fx/PeteyDown.tscn") : null;
        if (DownFx == null) return;
        Vector3 at = GlobalPosition;
        if (_skel != null) { int b = _skel.FindBone("jnt_Bbone3"); if (b >= 0) at = (_skel.GlobalTransform * _skel.GetBoneGlobalPose(b)).Origin; }
        var fx = DownFx.Instantiate<Node3D>();
        (GetTree().CurrentScene ?? GetParent()).AddChild(fx);
        if (fx is SmsFxBurst burst) burst.Play(new Transform3D(Basis.Identity, at)); else fx.GlobalPosition = at;
        DownBursts++;
    }
    public int DownBursts { get; private set; }
    /// <summary>ms_bopa_swing1 / 2 at jnt_kosi's frame (anm mtx 3), unbound where it fires.</summary>
    private void SwingBurst()
    {
        SwingFx ??= ResourceLoader.Exists("res://assets/Sms/Enemy/BossPakkun/Fx/PeteySwing.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Enemy/BossPakkun/Fx/PeteySwing.tscn") : null;
        if (SwingFx == null) return;
        Transform3D at = new Transform3D(Basis.FromEuler(new Vector3(0f, Mathf.DegToRad(_yaw), 0f)), GlobalPosition);
        if (_skel != null && _kosiBone >= 0) { Transform3D k = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_kosiBone); at = new Transform3D(k.Basis.Orthonormalized(), k.Origin); }
        var fx = SwingFx.Instantiate<Node3D>();
        (GetTree().CurrentScene ?? GetParent()).AddChild(fx);
        if (fx is SmsFxBurst burst) burst.Play(at); else fx.GlobalTransform = at;
        SwingBursts++;
    }
    /// <summary>gpItemManager->makeObjAppear(BOTTLE_LARGE) 700 u in front, 1 u up.</summary>
    private void SpawnBottle()
    {
        if (!ResourceLoader.Exists("res://assets/Sms/Items/WaterBottle.tscn")) return;
        var b = GD.Load<PackedScene>("res://assets/Sms/Items/WaterBottle.tscn").Instantiate<Node3D>();
        (GetTree().CurrentScene ?? GetParent()).AddChild(b);
        b.GlobalPosition = GlobalPosition + new Vector3(MathF.Sin(Mathf.DegToRad(_yaw)), 0f, MathF.Cos(Mathf.DegToRad(_yaw))) * (BottleFrontUnits / U) + Vector3.Up * (1f / U);
        Bottles++;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: a large bottle 700 u in front");
    }
    private void EndPour()
    {
        _pouring = false;
        if (_goop != null) _goop.Visible = false;
        _goopAnim?.Stop(); _stampAnim?.Stop();
    }

    // ------------------------------------------------------------------------------------------------------------------ the end (269)
    /// <summary>TNerveBPDie swaps the MActor for bosspaku_end.bmd with its clip 7: the main model off, the end model on, its one clip at 60 bck frames a second.</summary>
    private void StartEndModel()
    {
        if (_model != null) _model.Visible = false;
        if (_anim != null) _anim.Stop();
        if (_headPart != null) _headPart.CollisionLayer = 0;
        if (_bodyCol != null) _bodyCol.CollisionLayer = 0;      // the body melts: a Mario still on it drops to the floor (the game's col_body goes with the swapped model's joint)
        if (_endModel == null) return;
        _endModel.Visible = true;
        if (_endAnim != null && _endAnim.HasAnimation("bosspaku_end"))
        {
            var clip = _endAnim.GetAnimation("bosspaku_end"); clip.LoopMode = Animation.LoopModeEnum.None;
            _endRate = clip.Length > 0f ? Frames[BckEnd] / (float)clip.Length : 60f;
            _endAnim.Play("bosspaku_end"); _endAnim.Seek(0f, true); _endAnim.SpeedScale = 60f / _endRate;
        }
    }
    /// <summary>The end model's body in the main model's skin: the glb's _body2 / _kuti2 / _nuki2 materials (the bmd's TEV dissolve, kept by the exporter as
    /// a 13 % alpha and no texture) are overridden with the main model's _body1 / _kuti1 / _nuki1 materials -- the same albedo textures, the same look
    /// (the toon of 270 will come along) -- or, without a match, a StandardMaterial3D on pakkun_3.png / pakkun_nuki3.png. The splat decals (_mat1 N on
    /// B_RAK_choco2) are the melt's puddle and stay as they are.</summary>
    private void DressEndModel()
    {
        if (_endModel == null) return;
        var byPrefix = new System.Collections.Generic.Dictionary<string, Material>();
        if (_model != null)
            foreach (Node n in _model.FindChildren("*", "MeshInstance3D", true, false))
            {
                var mi = (MeshInstance3D)n;
                for (int s = 0; s < mi.GetSurfaceOverrideMaterialCount(); s++)
                {
                    var m = mi.GetActiveMaterial(s); if (m == null) continue;
                    string key = Prefix(m.ResourceName); if (key.Length > 0 && !byPrefix.ContainsKey(key)) byPrefix[key] = m;
                }
            }
        int dressed = 0;
        foreach (Node n in _endModel.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            for (int s = 0; s < mi.GetSurfaceOverrideMaterialCount(); s++)
            {
                var m = mi.GetActiveMaterial(s); if (m == null) continue;
                string key = Prefix(m.ResourceName);
                if (key != "_body" && key != "_kuti" && key != "_nuki") continue;
                if (byPrefix.TryGetValue(key, out var main)) { mi.SetSurfaceOverrideMaterial(s, main); dressed++; continue; }
                string tex = key == "_nuki" ? "res://models/Eniemes/BossPakkun/pakkun_nuki3.png" : "res://models/Eniemes/BossPakkun/pakkun_3.png";
                if (!ResourceLoader.Exists(tex)) continue;
                var sm = new StandardMaterial3D { AlbedoTexture = GD.Load<Texture2D>(tex), CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                    Transparency = key == "_nuki" ? BaseMaterial3D.TransparencyEnum.AlphaScissor : BaseMaterial3D.TransparencyEnum.Disabled,
                    AlbedoColor = key == "_kuti" ? new Color(0.7f, 0.7f, 0.7f) : Colors.White };
                mi.SetSurfaceOverrideMaterial(s, sm); dressed++;
            }
        }
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the end model dressed in the skin ({dressed} surfaces; main materials {string.Join(",", byPrefix.Keys)})");
    }
    /// <summary>272: the dissolve materials on the end body (PeteyEndBody for _body / _kuti, PeteyEndPetals for _nuki), each surface its own copy so the
    /// threshold can be driven; the splat decals stay.</summary>
    private readonly System.Collections.Generic.List<ShaderMaterial> _dissolve = new();
    private void DressEndDissolve()
    {
        _dissolve.Clear();
        if (_endModel == null || !ResourceLoader.Exists("res://assets/Sms/Enemy/BossPakkun/PeteyEndBody.tres")) return;
        var body = GD.Load<Material>("res://assets/Sms/Enemy/BossPakkun/PeteyEndBody.tres") as ShaderMaterial;
        var petals = ResourceLoader.Exists("res://assets/Sms/Enemy/BossPakkun/PeteyEndPetals.tres") ? GD.Load<Material>("res://assets/Sms/Enemy/BossPakkun/PeteyEndPetals.tres") as ShaderMaterial : body;
        if (body == null) return;
        foreach (Node n in _endModel.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            for (int k = 0; k < mi.GetSurfaceOverrideMaterialCount(); k++)
            {
                string key = Prefix((mi.Mesh.SurfaceGetMaterial(k) ?? mi.GetActiveMaterial(k))?.ResourceName);
                if (key != "_body" && key != "_kuti" && key != "_nuki") continue;
                var m2 = (ShaderMaterial)(key == "_nuki" ? petals : body).Duplicate();
                mi.SetSurfaceOverrideMaterial(k, m2); _dissolve.Add(m2);
            }
        }
        SetDissolve(0f, 1f);
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the end model wears the dissolve ({_dissolve.Count} surfaces)");
    }
    private void SetDissolve(float threshold, float alpha)
    {
        DissolveNow = threshold; BodyAlphaNow = alpha;
        foreach (var m in _dissolve) { m.SetShaderParameter("threshold", threshold); m.SetShaderParameter("body_alpha", alpha); }
    }
    /// <summary>bosspaku_end.brk at the clip's frame: konst0.a 0 -> 255 over 0..199 (linear: the key's tangent is 1 / frame), konst2.a 255 until 299, 0 at 329.</summary>
    private void DissolveTick()
    {
        if (_dissolve.Count == 0) return;
        float f = EndClipFrame; if (f < 0f) return;
        float t = Mathf.Clamp(f / DissolveEndFrame, 0f, 1f);
        float a = f <= CutFromFrame ? 1f : f >= CutToFrame ? 0f : 1f - (f - CutFromFrame) / (CutToFrame - CutFromFrame);
        SetDissolve(t, a);
    }
    // ------------------------------------------------------------------------------------------------------------------ the swallow (346)
    /// <summary>346: the SwallowEnding knob's hand-over, where the puddle lies at its widest: the room's SmsPeteySwallow (the one set on Swallow, else a sibling,
    /// else the first of the sms_petey_swallow group) begins and the end clip is held on this frame -- the puddle stays. False (the game's ending goes on: the
    /// puddle dries, the Shine) when there is none or it is switched off.</summary>
    private bool BeginSwallow()
    {
        var sw = Swallow;
        if (sw == null && GetParent() != null) foreach (Node n in GetParent().GetChildren()) if (n is SmsPeteySwallow s) { sw = s; break; }
        if (sw == null) foreach (Node n in GetTree().GetNodesInGroup("sms_petey_swallow")) if (n is SmsPeteySwallow s && s.IsInsideTree()) { sw = s; break; }
        if (sw == null) { GD.PushWarning($"[SMS bosspakkun] {GetPath()}: SwallowEnding is on but the room has no SmsPeteySwallow (PeteyFight.tscn's Swallow) -- the Shine instead"); return false; }
        float frame = EndClipFrame;
        if (!sw.Begin(this)) return false;
        Swallowing = true;
        if (_endAnim != null) _endAnim.Pause();
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the SWALLOW begins at the end clip's frame {frame:F0} -- the puddle is held, {sw.Name} has the room");
        return true;
    }
    /// <summary>346: the swallow's own goop lies over the melt's puddle now: the end model (its splats) is put away.</summary>
    public void SwallowTookPuddle() { if (_endModel != null) _endModel.Visible = false; }
    /// <summary>346: his sound node (the actors' sound tables), for the swallow's voices.</summary>
    public SmsActorSound SoundNode => GetNodeOrNull<SmsActorSound>("SmsSound");

    /// <summary>"_body1" / "_body2" -> "_body": the bmd material names less their model's digit.</summary>
    private static string Prefix(string name)
    {
        if (string.IsNullOrEmpty(name) || !name.StartsWith("_")) return "";
        int i = 1; while (i < name.Length && char.IsLetter(name[i])) i++;
        return name[..i];
    }
    /// <summary>gpItemManager->makeShineAppearWithDemo("シャイン（ボス用）", "ボスシャインカメラ", his position): the Shine at his place with the boss shine camera's demo,
    /// ending the level (ExitLevel: the Level Select's way back).</summary>
    protected void SpawnShine()
    {
        if (ShineSpawned || ShineScene == null) return;
        ShineSpawned = true;
        if (ShineStopsMusic) MusicStopped += SmsActorSound.StopAllMusic(this, "the boss Shine's fanfare");   // 274: MSBgm::startBGM(SHINE_APPEAR) replaces the stage's BGM
        var node = ShineScene.Instantiate<Node3D>();
        (GetTree().CurrentScene ?? GetParent()).AddChild(node);
        Vector3 placed = GlobalPosition + Vector3.Up * 2.5f;
        Vector3 away = _mario != null ? placed - _mario.GlobalPosition : Vector3.Forward; away.Y = 0f;
        if (away.LengthSquared() < 1e-4f) away = Vector3.Forward; away = away.Normalized();
        float yaw = Mathf.Atan2(-away.X, -away.Z);
        if (node is ShineSprite s)
        {
            s.SmsPlaceAt(placed, yaw);
            if (string.IsNullOrEmpty(s.ShineId)) s.ShineId = $"{GetTree().CurrentScene?.SceneFilePath ?? ""}:{Name}:petey";
            s.ExitLevel = true;
            s.SmsAppearFrom(GlobalPosition + Vector3.Up * 1.0f, ShineDemoTicks > 0 ? ShineDemoTicks : s.SmsAppearDemoTicks, ShineDemo);
        }
        else node.GlobalPosition = placed;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the SHINE at {placed}");
    }
    // ------------------------------------------------------------------------------------------------------------------ 274: the music, the hit's flash
    private GpuParticles3D _watHitW; private Transform3D _watHitWLocal = Transform3D.Identity;
    private readonly System.Collections.Generic.List<ShaderMaterial> _fogMats = new(); private float _fogPhase, _musicDropT = -1f, _musicDb0;
    /// <summary>The level's music player: the first SmsStageMusic under the current scene.</summary>
    private AudioStreamPlayer FindStageMusic()
    {
        Node root = GetTree()?.CurrentScene ?? GetParent();
        if (root == null) return null;
        foreach (Node n in root.FindChildren("*", "AudioStreamPlayer", true, false)) if (n is SmsStageMusic m) return m;
        return null;
    }
    /// <summary>TNerveBPPreDie tick 0: MSBgm::stopTrackBGM(1, 10) -- the dip over 10 frames (a third of a second) begins.</summary>
    protected void MusicDrop()
    {
        if (MusicDropped || DeathMusicDropDb >= 0f || StageMusic == null || !IsInstanceValid(StageMusic)) return;
        MusicDropped = true; _musicDropT = 0f; _musicDb0 = StageMusic.VolumeDb;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the music dips {DeathMusicDropDb:F1} dB (the game stops the theme's track 1)");
    }
    private void MusicTick(float dt)
    {
        if (_musicDropT < 0f || StageMusic == null || !IsInstanceValid(StageMusic)) return;
        _musicDropT = Mathf.Min(_musicDropT + dt * 3f, 1f);
        StageMusic.VolumeDb = _musicDb0 + DeathMusicDropDb * _musicDropT;
        if (_musicDropT >= 1f) _musicDropT = -1f;
    }
    /// <summary>Every material of the model on a shader with the EnemyToon include's damage fog (dmg_fog_start): the body, the navel, the petals.</summary>
    private void GatherFogMaterials()
    {
        _fogMats.Clear();
        var model = GetNodeOrNull<Node3D>("Model"); if (model == null) return;
        foreach (Node n in model.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            for (int i = 0; i < mi.GetSurfaceOverrideMaterialCount(); i++)
                if (mi.GetActiveMaterial(i) is ShaderMaterial sm && sm.Shader != null && !_fogMats.Contains(sm) && HasUniform(sm.Shader, "dmg_fog_start")) _fogMats.Add(sm);
        }
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: damage fog on {_fogMats.Count} materials");
    }
    private static bool HasUniform(Shader s, string name)
    {
        foreach (Variant v in s.GetShaderUniformList()) if (v.AsGodotDictionary()["name"].AsString() == name) return true;
        return false;
    }
    /// <summary>The nerves the hit's red flash runs in: StompReact and PreDie (TBossPakkun::perform). 349: a fight built on this one adds its own hits.</summary>
    protected virtual bool DamageFlashNow => _cur == NerveStompReact || _cur == NervePreDie;
    /// <summary>SMS_AddDamageFogEffect while StompReact / PreDie, SMS_ResetDamageFogEffect otherwise -- each drawn frame, in the camera's view.</summary>
    private void DamageFogTick(float dt)
    {
        bool on = DamageFog && !_dead && _fogMats.Count > 0 && DamageFlashNow;
        _fogPhase = (_fogPhase + dt * DamageFogHz * Mathf.Tau) % Mathf.Tau;
        if (!on)
        {
            if (DamageFogNow > 0f) { foreach (var m in _fogMats) { m.SetShaderParameter("dmg_fog_start", 1.0e9f); m.SetShaderParameter("dmg_fog_end", 1.0e9f); } DamageFogNow = 0f; }
            return;
        }
        var cam = GetViewport()?.GetCamera3D(); if (cam == null) return;
        float depth = -(cam.GlobalTransform.AffineInverse() * GlobalPosition).Z;
        float pulse = MathF.Sin(_fogPhase);
        float start = depth + (-700f + 300f * pulse) / U, end = depth + (500f + 300f * pulse) / U;
        var col = new Vector3(DamageFogColor.R, DamageFogColor.G, DamageFogColor.B);
        foreach (var m in _fogMats) { m.SetShaderParameter("dmg_fog_start", start); m.SetShaderParameter("dmg_fog_end", end); m.SetShaderParameter("dmg_fog_color", col); }
        DamageFogNow = Mathf.Clamp((depth - start) / Mathf.Max(end - start, 1e-4f), 0f, 1f); DamageFogFrames++;
    }
    /// <summary>TBossPakkun::killSmallEnemies: the Namekuri manager's killChildren -- the goop spawner(s) of the level (group sms_namekuri_manager).</summary>
    protected void KillSmallEnemies() { foreach (Node n in GetTree().GetNodesInGroup("sms_namekuri_manager")) if (n is SmsPollutionSpawner s) s.KillChildren(); }
    /// <summary>275: showMessage(id) -> TGCConsole2::startAppearBalloon(id, true): the HUD's SmsHintBalloon (looked up once, SmsBossTelesa's way) with the knob's line;
    /// 0xE0000 once only (unk1C0 bit 0), 0xE0001 every time (its mask is 0). ShowHints off or an empty line = nothing.</summary>
    private void Hint(uint id, string text)
    {
        if (id == 0xE0000 && _hint0) return;
        if (id == 0xE0000) _hint0 = true;
        if (!ShowHints || string.IsNullOrEmpty(text)) return;
        HintsShown++; LastHint = text;
        var balloon = HintBalloon();
        if (balloon != null) balloon.Show(text, 1, true);
        else GD.Print($"[SMS bosspakkun] balloon {id:X} (no SmsHintBalloon in the scene): {text}");
    }
    /// <summary>The HUD's balloon (looked up once; null when the scene has none). 349: for a fight built on this one that runs boxes of its own (the
    /// cave's two FLUDD lines, one after the other).</summary>
    protected SmsHintBalloon HintBalloon()
    {
        if (!_hintLooked) { _hintLooked = true; _hint = FindHint(GetTree().Root); }
        return _hint != null && IsInstanceValid(_hint) ? _hint : null;
    }
    private static SmsHintBalloon FindHint(Node n)
    {
        if (n is SmsHintBalloon h) return h;
        foreach (Node c in n.GetChildren()) { var r = FindHint(c); if (r != null) return r; }
        return null;
    }
    private static void Play(AudioStreamPlayer3D p) { if (p != null && p.Stream != null) p.Play(); }

    /// <summary>changeBck(21): the frame controller's rate set to VomitAnmRate -- here the player's speed on top of the clip's own 60 Hz.</summary>
    private void SetBckRate(float rate) { if (_anim != null) _anim.SpeedScale *= rate; }

    /// <summary>TBPHeadHit::perform + throwActor: Mario inside the head's cylinder (300 x 500 at col_head) while the head clip plays is flung: ATTACK,
    /// THROWN, SMS_ThrowMario(up + 2 x the sideways perpendicular of the Mario -&gt; Petey direction, 100 u a tick). Once per contact.</summary>
    private void ThrowCheck()
    {
        if (_mario == null || !IsBck(BckHead) || Weak == WeakPoint.Navel || _headHitOff) return;
        Vector3 head = HeadHitPos(), m = MarioPos();
        // 277: the hit-actor pair as the game tests it -- the head's 300 x 500 cylinder UP from col_head against Mario's damage cylinder (42 x 130
        // up from his feet), checkDistance's way; the port's own test had the head's cylinder centred on the joint (250 u too low)
        bool inside = CheckDistance(head, HeadHitRadius, HeadHitHeight, m, SmsParams.Mario.DamageRadius, SmsParams.Mario.DamageHeight);
        if (!inside) { _lastMarioThrowPos = Vector3.Zero; return; }
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        if ((_lastMarioThrowPos - m).LengthSquared() < 1f) return;    // the same contact
        _lastMarioThrowPos = m;
        Vector3 dir = (Pos() - m); dir.Y = 0f;
        dir = dir.LengthSquared() > 1e-6f ? dir.Normalized() : Vector3.Back;
        Vector3 perp = Vector3.Up.Cross(dir);
        perp = perp.LengthSquared() > 1e-6f ? perp.Normalized() : Vector3.Right;
        Vector3 v = perp * 2f + Vector3.Up;
        _mario.TakeDamage(head / U, DamageProfile);
        _mario.SmsThrowMario(v, ThrowSpeed, this);
        Throws++;
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: the swing throws Mario along {v} (frame {BckFrame():F0})");
    }
    /// <summary>The head hit actor's position: joint col_head (getJointTransByIndex(1)) when the skeleton has it, else the head's bone.</summary>
    public Vector3 HeadHitPos()
    {
        if (_skel == null) return Pos() + Vector3.Up * 500f;
        int b = _skel.FindBone("col_head"); if (b < 0) b = _headBone;
        if (b < 0) return Pos() + Vector3.Up * 500f;
        return (_skel.GlobalTransform * _skel.GetBoneGlobalPose(b)).Origin * U;
    }
    public Vector3 HeadHitPosMetres => HeadHitPos() / U;

    /// <summary>TBossPakkun::rumblePad(type): with Mario on the ground, (3000 - his distance) / 1000 clamped to 0..1, x 0.4 (type 0) / 0.7 (1) / 1 (2).</summary>
    protected void RumblePad(int type)
    {
        if (!Rumble || _mario == null || !_mario.IsOnFloor()) return;
        float power = Mathf.Clamp((3000f - (MarioPos() - Pos()).Length()) / 1000f, 0f, 1f) * (type == 0 ? 0.4f : type == 1 ? 0.7f : 1f);
        if (power > 0f) Input.StartJoyVibration(0, power * 0.5f, power, 0.25f);
    }
}
