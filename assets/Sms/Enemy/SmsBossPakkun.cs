using Godot;
using System;

/// <summary>
/// PETEY PIRANHA -- TBossPakkun (Enemy/bosspakkun.cpp, BossPakkun.hpp; JP ボスパックン) on <see cref="SmsSmallEnemy"/>, with the shipped
/// /enemy/bosspakkun.prm. SMS 268: the arena and Petey in it -- the FALL entrance, the WAIT with the head homing on Mario, the PIVOT, the SWING
/// (the bite that throws Mario) and the VOMIT clips with the MOUTH weak point read out. The water damage, the belly, the tumble and the navel's
/// ground pounds, the death and the Shine are 269; the goop he pours, the room's piranhas and the effects 270.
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
/// Times are in the game's ticks (120 a second: the spine runs each movement tick); clips at 60 bck frames a second (the base's SetBck).
///
/// THE PORT (268). The glb (models/Eniemes/BossPakkun/bosspaku_model.glb, MeltyTool's rip of the disc's bmd + 24 bck, game units) under Model
/// at 1 / 74.44; the 30-entry clip table is the archive's order so the game's indices read as they do in the source (25 = wait, 21 = pollut_start,
/// 20 = pollut_end, 15 = head, 10 / 9 / 8 = fall_start / loop / end, 14 = getup); the six clips that belong to other models (the goop, the
/// ball, the tornado, the end model) are in the table but not in this glb. The head homing is a bone pose override on jnt_head applied after the
/// AnimationPlayer (ProcessPriority 100). Knobs: StartFalling (the 0x37 entrance; off = Wait), HeadHoming, the shakes, Rumble, DebugPrint.
/// Readouts: NerveNameNow / NerveTime / BckName / BckFrameNow (the base), WeakPointNow (0 none, 2 mouth), HeadYawNow, Landed, Throws, Vomits.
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
    /// <summary>The camera shakes: the landing's (mode 15) and the getup's (16) -- the shake prms of this room are not read yet; King Boo's land and down
    /// shakes stand in (knobs).</summary>
    [Export] public SmsCameraShakeMode ShakeLand, ShakeGetUp;
    [Export] public bool DebugPrint = false;

    public const string BuildMarker = "SMS268_BOSS_PAKKUN_A";

    // ------------------------------------------------------------------------------------------------------------------ the clips (the archive's order: the game's indices)
    private static readonly string[] Names = { "bosspakupollut", "bosspakupollut_white", "bosspaku_ball_end", "bosspaku_down", "bosspaku_down_end", "bosspaku_down_hit", "bosspaku_down_loop",
        "bosspaku_end", "bosspaku_fall_end", "bosspaku_fall_loop", "bosspaku_fall_start", "bosspaku_fly", "bosspaku_fly_pollut", "bosspaku_fly_start", "bosspaku_getup", "bosspaku_head",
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

    public enum WeakPoint { None = 0, Navel = 1, Mouth = 2, Fly = 3 }
    public WeakPoint Weak { get; private set; } = WeakPoint.None;
    public int WeakPointNow => (int)Weak;
    /// <summary>calcHeadDir's unk184: the head's turn off the clip, degrees.</summary>
    public float HeadYawNow => _headRot;
    public int Landed { get; private set; }
    public int Throws { get; private set; }
    public int Vomits { get; private set; }
    public bool MouthOpen => Weak == WeakPoint.Mouth;
    /// <summary>mRotation.y, degrees (0 = +Z, growing toward +X).</summary>
    public float YawNow => _yaw;

    private Skeleton3D _skel; private int _headBone = -1; private float _headRot;
    private float _pivotGoalYaw; private bool _pivotToMario;
    private Vector3 _lastMarioThrowPos;

    protected override bool IsFindMario(float k) => false;
    protected override bool IsCollidMove(Node3D other) => false;
    protected override bool WallHopAllowed() => false;
    /// <summary>TBossPakkun::receiveMessage takes nothing from Mario in this fight (false unless asleep or flying): no contact damage, no trample kill.</summary>
    protected override void HitCheckMario() { }
    protected override bool IsHitValid(HitMessage msg) => false;
    /// <summary>Water on the body is the head's business (269: TBPHeadHit in the MOUTH window); the body itself takes none.</summary>
    public override bool SmsSprayedByWater(Vector3 hitPos) => false;

    protected override void Init()
    {
        ProcessPriority = 100;                                  // the head's pose override runs after Model/AnimationPlayer's pose each frame
        _skel = _model?.FindChild("*", true, false) as Skeleton3D;
        if (_skel == null && _model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _skel = n as Skeleton3D; break; }
        _headBone = _skel != null ? _skel.FindBone(HeadBone) : -1;
        ShakeLand ??= new SmsCameraShakeMode { TimeTicks = 80, AmpX = 150f, VelX = 4000 };
        ShakeGetUp ??= new SmsCameraShakeMode { TimeTicks = 150, AmpX = 400f, VelX = 4000, AmpY = 50f, VelY = 300, AmpZ = 600f, VelZ = 3000 };
        if (DebugPrint) GD.Print($"[SMS bosspakkun] {Name}: skeleton {(_skel != null ? _skel.GetBoneCount().ToString() : "none")} bones, head bone {_headBone}; start {NerveName(DefaultNerve)}");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (Engine.IsEditorHint() || _skel == null || _headBone < 0) return;
        HeadDir((float)delta);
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
                else if (IsBck(BckGetUp) && BckEnded()) { PushAfterCurrent(NerveWait); return true; }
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
                if (_time == 0) SetBck(BckHead);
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
                        SetBck(BckPollutEnd);                        // the goop poured out (TBPVomit::vomit, 270) and the rumble
                        RumblePad(1);
                    }
                    return false;
                }
                if (IsBck(BckPollutEnd) && BckEnded()) return true; // the first time: the balloon hint 0xE0000 (a console line, 269)
                return false;
            }

            // 269: the water damage and what follows -- until then these hand back to Wait
            case NerveSwallow: case NerveTumbleIn: case NerveTumble: case NerveTumbleOut: case NerveGetUp: case NerveStompReact: case NerveJumpReact: case NervePreDie: case NerveDieBP:
                PushAfterCurrent(NerveWait); return true;
        }
        return base.ExecuteNerve(n);
    }

    /// <summary>changeBck(21): the frame controller's rate set to VomitAnmRate -- here the player's speed on top of the clip's own 60 Hz.</summary>
    private void SetBckRate(float rate) { if (_anim != null) _anim.SpeedScale *= rate; }

    /// <summary>TBPHeadHit::perform + throwActor: Mario inside the head's cylinder (300 x 500 at col_head) while the head clip plays is flung: ATTACK,
    /// THROWN, SMS_ThrowMario(up + 2 x the sideways perpendicular of the Mario -&gt; Petey direction, 100 u a tick). Once per contact.</summary>
    private void ThrowCheck()
    {
        if (_mario == null || !IsBck(BckHead) || Weak == WeakPoint.Navel) return;
        Vector3 head = HeadHitPos(), m = MarioPos();
        float dx = m.X - head.X, dz = m.Z - head.Z;
        bool inside = dx * dx + dz * dz < HeadHitRadius * HeadHitRadius && m.Y > head.Y - HeadHitHeight * 0.5f && m.Y < head.Y + HeadHitHeight * 0.5f;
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
    private void RumblePad(int type)
    {
        if (!Rumble || _mario == null || !_mario.IsOnFloor()) return;
        float power = Mathf.Clamp((3000f - (MarioPos() - Pos()).Length()) / 1000f, 0f, 1f) * (type == 0 ? 0.4f : type == 1 ? 0.7f : 1f);
        if (power > 0f) Input.StartJoyVibration(0, power * 0.5f, power, 0.25f);
    }
}
