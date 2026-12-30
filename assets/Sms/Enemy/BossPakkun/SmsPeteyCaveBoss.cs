using Godot;
using System;

/// <summary>
/// SMS 348: PETEY PIRANHA IN HIS CAVE -- the REMADE fight's loop (NOT the game's), on the game's Petey (<see cref="SmsBossPakkun"/>: his model, his
/// clips, his belly, his navel, his three hit points). Jaysonn: "i think i wanna make it also somehwhat like the fight from Mario and Luigi Partners in
/// time" -- there Petey "starts the battle hovering, but after being hit by multiple attacks, he falls into the sand, being buried up to his head", and
/// "after a certain number of turns, he jumps out of the sand and resumes hovering". Here, in real time:
///   1. HIDDEN under the sand until Mario has landed in the cave (SmsPeteyCaveIntro), then the sand stirs and he comes UP OUT OF IT (CaveRise) on the
///      game's take-off clip, and the level's music starts.
///   2. He FLIES (the game's fly clip) to a spot near Mario and HOVERS there (the game's hovering clip, its weak point WEAK_POINT_FLY: the game's
///      episode-5 Petey, which one drop of water knocks out of the air). Here FLUDD has to keep at him: FlyHitsToFall drops, the count running down
///      when the water stops. After HoverSeconds he flies on to another spot.
///   3. Knocked out of the air he DROPS (the game's fall clips, head first), goes into the sand, and his head comes up out of it: he is BURIED TO HIS
///      HEAD. His mouth opens and shuts (the game's pollut_start clip, without the pour): open is the game's MOUTH weak point, and the game's own code
///      takes it from there -- the water counted, the gargle, the belly. Left alone for BuriedSeconds he DIGS OUT and flies again.
///   4. His belly full, he POPS OUT of the sand onto his back (the game's down clip from the frame he starts to topple) and lies there: the game's
///      Tumble, the navel open. A ground pound on it is the game's hit; he gets up (the game's clips) and TAKES OFF again. Not pounded in time he
///      gets up and takes off as well.
///   5. The third pound: he swells and BURSTS, and the Shine comes out of him (the game's boss Shine, with its camera).
/// The attacks (goop balls, the slam, the dive, the seeds, the pit, the spin, the cages) come in the passes after this one; this is the loop they hang on.
///
/// HOW. The base's four hand-over points are named here (IdleNerve = the take-off, SwallowDoneNerve = buried again, BellyFullNerve = the pop-out,
/// DieNerve = the burst), so every nerve of the game's fight that the loop uses runs as it does in his room. Flying and under the floor he is off the
/// base's binder (no gravity; under the floor his body meets nothing). While he hovers a tall hit body (FlyHit, on the hose's own layer) takes the
/// drops; buried, his head is a block Mario cannot run through (BuriedHeadBlock) and the sand is heaped round his neck (SandMound, which swells with
/// his belly). The sand he throws up is SmsCaveSandFx. The level's SmsPeteyCaveIntro leaves the music to him (its MusicWaitsForBoss).
/// Place him ON THE SAND where he is to come up (he is hidden in play until then), facing where Mario will be.
/// Knobs: the group "The cave fight (348)". Readouts for the drives: NerveNameNow (the base), Rises, Hovers, Falls, Burials, DigOuts, PopOuts,
/// HasBurst, FlyHitsNow / FlyHitsTotal, HeightNow, BuriedNow, BuriedForSeconds, MoundNow, HeadBlocks, MusicStarted.
/// </summary>
public partial class SmsPeteyCaveBoss : SmsBossPakkun
{
    [ExportGroup("The cave fight (348)")]
    /// <summary>The level's arrival (SmsPeteyCaveIntro): he stays under the sand until it says Mario has landed. Empty or missing = he comes up at once.</summary>
    [Export] public NodePath IntroPath = "../CaveIntro";
    /// <summary>He starts the level's music as he comes up (the intro's held music, or the base's StageMusic).</summary>
    [Export] public bool StartsMusic = true;
    /// <summary>Seconds after Mario has landed before he comes up: the sand stirs twice in that time.</summary>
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
    /// <summary>How deep his feet are when he is buried to his head (metres): his lower jaw then rests a metre over the sand.</summary>
    [Export(PropertyHint.Range, "3,9,0.1")] public float BuriedDepth = 5.9f;
    /// <summary>Seconds he stays buried before he digs himself out (time with the water going into his mouth does not end it).</summary>
    [Export(PropertyHint.Range, "3,120,1")] public float BuriedSeconds = 16f;
    /// <summary>Buried, his mouth opens on the game's pollut_start clip at this rate (the game's vomit runs it at 1.6: open for 1.5 s; 0.6 = 3.9 s),
    /// then stays shut this long.</summary>
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float MouthOpenRate = 0.6f;
    [Export(PropertyHint.Range, "0,10,0.1")] public float MouthShutSeconds = 1.0f;
    /// <summary>The pop-out: the down clip's frame it starts at (120: he starts to topple) and how high over the sand his feet are thrown (metres).</summary>
    [Export(PropertyHint.Range, "0,270,1")] public float PopOutFromFrame = 120f;
    [Export(PropertyHint.Range, "0,8,0.1")] public float PopOutHeight = 1.6f;
    /// <summary>Seconds he swells before he bursts.</summary>
    [Export(PropertyHint.Range, "0.5,8,0.1")] public float BurstSeconds = 2.2f;
    /// <summary>The sand he throws up (SmsCaveSandFx) and the heap round his neck while he is buried.</summary>
    [Export] public bool SandFx = true;
    [Export] public bool SandMound = true;
    /// <summary>His voices from the game's own bank, by name (empty = none): coming up, knocked out of the air, going into the sand, popping out, bursting.</summary>
    [Export] public string RiseSe = "MSD_SE_BS_BSPAKU_GETUP1", FallSe = "MSD_SE_BS_BSPAKU_FALL", PlungeSe = "MSD_SE_BS_BSPAKU_FALL_END", PopSe = "MSD_SE_BS_BSPAKU_GETUP2", BurstSe = "MSD_SE_BS_BSPAKU_DOWN_END";

    public const string CaveBuildMarker = "SMS348_PETEY_CAVE_LOOP";
    /// <summary>The fall out of the air and the pop-out: metres a second squared, and the kick up as the water knocks him (metres a second).</summary>
    private const float DropGravity = 34f, DropKick = 8f, PopGravity = 40f, TakeOffSpeed = 8f, SurfaceSpeed = 9f;
    private const int UnderTicks = 72, DigOutTicks = 96;

    // ------------------------------------------------------------------------------------------------------------------ the nerves
    protected const int NerveCaveHidden = NerveSpecies + 20, NerveCaveRise = NerveSpecies + 21, NerveCaveTakeOff = NerveSpecies + 22, NerveCaveFly = NerveSpecies + 23,
        NerveCaveHover = NerveSpecies + 24, NerveCaveDrop = NerveSpecies + 25, NerveCaveBuried = NerveSpecies + 26, NerveCaveDigOut = NerveSpecies + 27,
        NerveCavePopOut = NerveSpecies + 28, NerveCaveBurst = NerveSpecies + 29;
    private static readonly string[] CaveNames = { "CaveHidden", "CaveRise", "CaveTakeOff", "CaveFly", "CaveHover", "CaveDrop", "CaveBuried", "CaveDigOut", "CavePopOut", "CaveBurst" };
    protected override string NerveName(int n) => n >= NerveCaveHidden && n < NerveCaveHidden + CaveNames.Length ? CaveNames[n - NerveCaveHidden] : base.NerveName(n);
    protected override int DefaultNerve => NerveCaveHidden;
    protected override int IdleNerve => NerveCaveTakeOff;
    protected override int SwallowDoneNerve => NerveCaveBuried;
    protected override int BellyFullNerve => NerveCavePopOut;
    protected override int DieNerve => NerveCaveBurst;

    // ------------------------------------------------------------------------------------------------------------------ the readouts
    public int Rises { get; private set; }
    public int Hovers { get; private set; }
    public int Falls { get; private set; }
    public int Burials { get; private set; }
    public int DigOuts { get; private set; }
    public int PopOuts { get; private set; }
    public bool HasBurst { get; private set; }
    public int FlyHitsNow => _flyHits;
    public int FlyHitsTotal { get; private set; }
    /// <summary>His feet over the cave's floor, metres (under 0 = under the sand).</summary>
    public float HeightNow => GlobalPosition.Y - _floorY;
    public bool BuriedNow => _buried;
    public float BuriedForSeconds => _buried ? (_tickCount - _buriedSince) / (float)SmsUnits.TicksPerSecond : 0f;
    public float MoundNow => _moundNow;
    /// <summary>The block at his buried head is solid to Mario now.</summary>
    public bool HeadBlocks => _headBlock != null && _headBlock.CollisionLayer != 0;
    public bool MusicStarted => _musicStarted;
    public Vector3 FlyGoalNow => _flyGoal;

    private SmsPeteyCaveIntro _intro;
    private Skeleton3D _caveSkel; private int _caveHeadBone = -1;
    private AnimatableBody3D _bodyNode, _headNode; private uint _bodyLayer;
    private SmsPeteyCaveFlyHit _flyHit; private MeshInstance3D _mound; private StaticBody3D _headBlock;
    private CollisionShape3D _headShapeNode; private Shape3D _headShapeGame, _headShapeBuried; private Vector3 _headShapeGameAt; private bool _headShapeTight;
    private float _floorY, _riseFrom, _dropV, _popV, _moundNow;
    private int _hiddenTicks, _flyHits, _flyHitTimer, _dropPhase, _dropT, _buriedSince, _mouthT;
    private bool _buried, _mouthOpen, _splashed, _popLanded, _musicStarted;
    private Vector3 _flyGoal, _flyFrom;

    protected override void Init()
    {
        base.Init();
        RelaunchTicks = -1;                                     // beaten, he is gone for good (a relaunch would start the fight over)
        _floorY = GlobalPosition.Y;
        _intro = IntroPath != null && !IntroPath.IsEmpty ? GetNodeOrNull<SmsPeteyCaveIntro>(IntroPath) : null;
        if (_model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _caveSkel = n as Skeleton3D; break; }
        _caveHeadBone = _caveSkel != null ? _caveSkel.FindBone(HeadBone) : -1;
        _bodyNode = GetNodeOrNull<AnimatableBody3D>("BodyCol"); _headNode = GetNodeOrNull<AnimatableBody3D>("HeadPart");
        _bodyLayer = _bodyNode != null ? _bodyNode.CollisionLayer : 0u;
        // the body the hose's drops meet while he hovers: his legs to his chest (the game: the body's own 80 x 300 u hit actor and the head's)
        _flyHit = new SmsPeteyCaveFlyHit { Name = "FlyHit", Boss = this, SyncToPhysics = false, CollisionLayer = 0, CollisionMask = 0, TopLevel = true };
        _flyHit.AddChild(new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = 2.4f, Height = 8.8f } });
        AddChild(_flyHit);
        // the sand heaped round his neck while he is buried
        _mound = new MeshInstance3D { Name = "SandMound", TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Mesh = new SphereMesh { Radius = 1f, Height = 1f, IsHemisphere = true, RadialSegments = 40, Rings = 10 } };
        // (the cave's sand in one plain colour: the floor's own shader reads the floor mesh's vertex colours and its relief, and on this
        // heap it came out a grey lens)
        _mound.MaterialOverride = new StandardMaterial3D { AlbedoColor = SmsCaveSandFx.Sand, Roughness = 1f, MetallicSpecular = 0.05f, EmissionEnabled = true, Emission = SmsCaveSandFx.Sand * 0.18f };
        AddChild(_mound);
        // his buried head, to Mario: a block he cannot run through. FLUDD's drops meet it too (they test the world on Mario's layers), so it
        // hands them to the head: a drop on the block is a drop on his head
        _headBlock = new SmsPeteyCaveHeadBlock { Name = "BuriedHeadBlock", Boss = this, TopLevel = true, CollisionLayer = 0, CollisionMask = 0 };
        _headBlock.AddChild(new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = 1.9f, Height = 2.6f } });
        AddChild(_headBlock);
        // the head's own hit body (the game's 300 x 500 u cylinder at col_head, 4.7 m in radius here) reaches the sand when he is buried, and a
        // drop that starts INSIDE a body does not meet it: buried, the head's hit body is a close one round the head (BuriedHeadShape)
        _headShapeNode = _headNode?.GetNodeOrNull<CollisionShape3D>("Shape");
        if (_headShapeNode != null) { _headShapeGame = _headShapeNode.Shape; _headShapeGameAt = _headShapeNode.Position; }
        _headShapeBuried = new CylinderShape3D { Radius = 2.4f, Height = 5.2f };
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {CaveBuildMarker}; the floor at y {_floorY:F2}; the intro {(_intro != null ? _intro.Name.ToString() : "none")}");
    }

    protected override void Reset()
    {
        base.Reset();
        HideUnder();                                            // never a frame of him standing where he was placed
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
        if (_headShapeNode != null && _headShapeTight != _buried)
        {
            _headShapeTight = _buried;
            _headShapeNode.Shape = _buried ? _headShapeBuried : _headShapeGame;
            _headShapeNode.Position = _buried ? new Vector3(0f, 2.6f, 0f) : _headShapeGameAt;
        }
    }
    /// <summary>The head's hit body is the close one of the burial now (the drives).</summary>
    public bool HeadHitTight => _headShapeTight;

    /// <summary>The hover's count runs down when the water has stopped.</summary>
    protected override void MoveObjectPre()
    {
        base.MoveObjectPre();
        if (_flyHitTimer > 0) _flyHitTimer--;
        else if (_flyHits > 0 && (_tickCount & 3) == 0) _flyHits--;
    }

    // ------------------------------------------------------------------------------------------------------------------ the water on him in the air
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
    public override bool HeadSprayed(Vector3 hitPosMetres) => Weak == WeakPoint.Fly ? FlySprayed(hitPosMetres) : base.HeadSprayed(hitPosMetres);
    public override bool SmsSprayedByWater(Vector3 hitPos) => Weak == WeakPoint.Fly && FlySprayed(hitPos);

    // ------------------------------------------------------------------------------------------------------------------ the spine
    protected override bool ExecuteNerve(int n)
    {
        switch (n)
        {
            case NerveCaveHidden:                                // under the sand until Mario has landed; the sand stirs; then up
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

            case NerveCaveRise: return RiseTick(false);          // up out of the sand (the entrance; a dig-out)
            case NerveCaveTakeOff: return RiseTick(true);        // off the sand he stands on (after a tumble, after a pound): the game's TakeOff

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
                Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
                if (toMario.LengthSquared() > 1f) Turn(YawOf(toMario), 1f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (_time >= (int)(HoverSeconds * SmsUnits.TicksPerSecond)) { Weak = WeakPoint.None; PushAfterCurrent(NerveCaveFly); return true; }
                return false;
            }

            case NerveCaveDrop:                                  // knocked out of the air: head first into the sand, then his head comes up out of it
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
                    SetBck(BckWait); SetHeight(-RiseDepth);
                    _dropPhase = 2;
                    SandBurst(0.9f, 60);
                    _buried = true; _buriedSince = _tickCount;                        // the heap begins to rise with him
                    return false;
                }
                float up = MathF.Min(HeightNow + SurfaceSpeed / SmsUnits.TicksPerSecond, -BuriedDepth);
                SetHeight(up);
                if (up < -BuriedDepth) return false;
                Burials++; _buriedSince = _tickCount;
                Shake(ShakeTumble); RumblePad(0);
                if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: BURIED to his head at {GlobalPosition}");
                PushAfterCurrent(NerveCaveBuried);
                return true;
            }

            case NerveCaveBuried:                                // buried to his head: the mouth opens and shuts; the water is the base's from there
            {
                if (_time == 0)
                {
                    OffBinder(); CollisionMask = 0; SetHeight(-BuriedDepth);
                    _buried = true; _mouthOpen = false; _mouthT = 0; Weak = WeakPoint.None;
                    ChangeBck(BckWait);
                    // back from the water (the game's Swallow) with his belly not full: he stays at least five seconds more
                    int left = (int)(BuriedSeconds * SmsUnits.TicksPerSecond) - (_tickCount - _buriedSince);
                    if (_prev == NerveSwallow && left < 5 * SmsUnits.TicksPerSecond) _buriedSince = _tickCount - (int)((BuriedSeconds - 5f) * SmsUnits.TicksPerSecond);
                }
                if (!_mouthOpen)
                {
                    if (_tickCount - _buriedSince >= (int)(BuriedSeconds * SmsUnits.TicksPerSecond)) { PushAfterCurrent(NerveCaveDigOut); return true; }
                    if (++_mouthT >= (int)(MouthShutSeconds * SmsUnits.TicksPerSecond))
                    {
                        SetBck(BckPollutStart);
                        if (_anim != null) _anim.SpeedScale *= MouthOpenRate;
                        _mouthOpen = true;
                    }
                    return false;
                }
                float f = BckFrame();
                Weak = f > MouthOpenFrom && f < MouthOpenTo ? WeakPoint.Mouth : WeakPoint.None;
                if (BckEnded() || f >= MouthOpenTo) { Weak = WeakPoint.None; SetBck(BckWait); _mouthOpen = false; _mouthT = 0; }
                return false;
            }

            case NerveCaveDigOut:                                // left alone too long: he shakes himself loose and comes up flying
            {
                if (_time == 0) { ChangeBck(BckWait); Weak = WeakPoint.None; DigOuts++; }
                if (_time == 12 || _time == 54) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.6f, 30, false); Shake(ShakeTumble); RumblePad(0); }
                if (_time < DigOutTicks) return false;
                _riseFrom = -BuriedDepth;
                PushAfterCurrent(NerveCaveRise);
                return true;
            }

            case NerveCavePopOut:                                // his belly is full: out of the sand and onto his back (the game's TumbleIn from the topple)
            {
                if (_time == 0)
                {
                    SetBck(BckDown); SeekBck(PopOutFromFrame);
                    OffBinder(); CollisionMask = 0; Weak = WeakPoint.None; _buried = false; _popLanded = false;
                    _popV = MathF.Sqrt(2f * PopGravity * (BuriedDepth + PopOutHeight));
                    SandBurst(1.9f, 150); Shake(ShakeGetUp); RumblePad(2); PlaySe(PopSe);
                    PopOuts++;
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: POPS OUT of the sand (hp {_hp})");
                }
                if (!_popLanded)
                {
                    _popV -= PopGravity / SmsUnits.TicksPerSecond;
                    float h = HeightNow + _popV / SmsUnits.TicksPerSecond;
                    if (_popV < 0f && h <= 0f)
                    {
                        h = 0f; _popLanded = true;
                        CollisionMask = 1; OnBinder();
                        SolidBody(true);
                        DownBurst(); SandBurst(1.3f, 90); Shake(ShakeTumbleIn); RumblePad(2);
                    }
                    SetHeight(h);
                }
                if (_popLanded && BckEnded()) { PushAfterCurrent(NerveTumble); return true; }
                return false;
            }

            case NerveCaveBurst:                                 // the third pound: he swells and bursts, and the Shine comes out of him
            {
                if (_time == 0) { ChangeBck(BckDownLoop); Weak = WeakPoint.None; }
                int end = (int)(BurstSeconds * SmsUnits.TicksPerSecond);
                float t = Mathf.Clamp(_time / (float)Math.Max(1, end), 0f, 1f);
                _scale = _bodyScale * (1f + 0.4f * t * t + 0.025f * MathF.Sin(_time * 0.7f) * t);
                if (_time % 40 == 0) { Shake(ShakeTumble); RumblePad(0); }
                if (_time < end) return false;
                Vector3 chest = GlobalPosition + Vector3.Up * 1.6f;
                if (SandFx)
                {
                    SmsCaveSandFx.Burst(FxParent, chest, 2.4f, 170, SmsCaveSandFx.Goop, SmsCaveSandFx.GoopPale, false);
                    SmsCaveSandFx.Sandy(FxParent, FloorSpot, 2.0f, 120);
                }
                Shake(ShakeTumbleIn); RumblePad(2); PlaySe(BurstSe);
                HasBurst = true;
                if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: BURSTS at {GlobalPosition}");
                SpawnShine();
                SolidBody(false); SprayHead(false);
                if (_mound != null) _mound.Visible = false;
                Dead();
                return true;
            }
        }
        return base.ExecuteNerve(n);
    }

    /// <summary>Up to the hover's height on the game's take-off clip (fly_start, then fly). Out of the sand (the entrance from RiseDepth, a dig-out from
    /// BuriedDepth) he comes up at once, at RiseSpeed, in a burst of sand, turned to Mario; off the sand he stands on he lifts when the take-off clip has
    /// run, as the game's TakeOff does.</summary>
    private bool RiseTick(bool fromGround)
    {
        if (_time == 0)
        {
            OffBinder(); Weak = WeakPoint.None; _buried = false;
            if (!fromGround)
            {
                CollisionMask = 0; SetHeight(_riseFrom); ShowModel();
                Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
                if (toMario.LengthSquared() > 1f) _yaw = YawOf(toMario);
                SandBurst(1.8f, 150); Shake(ShakeGetUp); RumblePad(2); PlaySe(RiseSe);
                if (StartsMusic && !_musicStarted) StartMusic();
            }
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

    // ------------------------------------------------------------------------------------------------------------------ helpers
    private Node FxParent => GetTree().CurrentScene ?? GetParent();
    private Vector3 FloorSpot => new(GlobalPosition.X, _floorY, GlobalPosition.Z);
    private void SetHeight(float overFloor) { Vector3 p = GlobalPosition; p.Y = _floorY + overFloor; GlobalPosition = p; }
    private void Turn(float goalYaw, float degPerTick) => _yaw = Wrap360(_yaw + Mathf.Clamp(AngleDiff(goalYaw, _yaw), -degPerTick, degPerTick));
    /// <summary>Off the base's binder: no gravity, and the base's physics step neither snaps him to the floor nor lands him (FlyBind) -- he is
    /// where the nerve puts him. (Without FlyBind a take-off from the ground was snapped back onto it every frame: he never left.)</summary>
    private void OffBinder() { _offBinder = true; _noBind = true; _airborne = true; _vel = Vector3.Zero; }
    /// <summary>Back on the base's binder, standing on the floor (the pop-out's landing: the game's nerves run him from there).</summary>
    private void OnBinder() { _offBinder = false; _noBind = false; _airborne = false; _vel = Vector3.Zero; }
    private bool _offBinder;
    protected override bool FlyBind => _offBinder;
    private void Shake(SmsCameraShakeMode mode) { if (mode != null) SmsCameraShake.Current?.StartMode(mode, 1f); }
    private void PlaySe(string se) { if (!string.IsNullOrEmpty(se)) SoundNode?.Play(se); }
    private void SandBurst(float size, int clumps) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, size, clumps); }
    /// <summary>His walkable body (the game's col_body) to Mario: solid on the ground, out of play in the air and under the sand.</summary>
    private void SolidBody(bool on) { if (_bodyNode != null) _bodyNode.CollisionLayer = on ? _bodyLayer : 0u; }
    private void SprayHead(bool on) { if (_headNode != null) _headNode.CollisionLayer = on ? SmsHiddenCoin.HideLayer : 0u; }
    private void ShowModel() { if (_model != null) _model.Visible = true; SprayHead(true); }
    private void HideUnder()
    {
        if (_model != null) _model.Visible = false;
        SolidBody(false); SprayHead(false);
        CollisionMask = 0; OffBinder(); Weak = WeakPoint.None; _buried = false;
        SetHeight(-RiseDepth);
    }
    private void StartMusic()
    {
        _musicStarted = true;
        if (_intro != null && IsInstanceValid(_intro) && _intro.ReleaseMusic()) return;
        if (StageMusic != null && IsInstanceValid(StageMusic) && !StageMusic.Playing) StageMusic.Play();
    }

    /// <summary>The heap of sand round his neck: it rises as his head comes up, swells with his belly (the water in him), and sinks away when he leaves.</summary>
    private void MoundTick(float dt)
    {
        if (_mound == null) return;
        float want = SandMound && _buried ? 1f : 0f;
        _moundNow = Mathf.MoveToward(_moundNow, want, dt * (want > _moundNow ? 2.2f : 3.5f));
        _mound.Visible = _moundNow > 0.01f;
        if (!_mound.Visible) return;
        float fill = Mathf.Clamp(WaterMark / (float)Math.Max(1, WaterMarkLimit), 0f, 1f);
        float r = 4.4f * (0.55f + 0.45f * _moundNow) * (1f + 0.3f * fill);
        float h = 0.8f * _moundNow * (1f + 1.1f * fill);
        _mound.GlobalTransform = new Transform3D(Basis.FromScale(new Vector3(r, h, r)), new Vector3(GlobalPosition.X, _floorY - 0.03f, GlobalPosition.Z));
    }

    /// <summary>The block at his buried head: put where his head is, and made solid once Mario is clear of it (never switched on round him).</summary>
    private void HeadBlockTick()
    {
        if (_headBlock == null) return;
        if (!_buried || _caveSkel == null || _caveHeadBone < 0 || HeightNow > -BuriedDepth + 0.5f) { _headBlock.CollisionLayer = 0; return; }
        Vector3 head = (_caveSkel.GlobalTransform * _caveSkel.GetBoneGlobalPose(_caveHeadBone)).Origin;
        _headBlock.GlobalPosition = new Vector3(head.X, _floorY + 1.3f, head.Z);
        if (_headBlock.CollisionLayer != 0 || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        if (new Vector2(m.X - head.X, m.Z - head.Z).Length() > 2.7f) _headBlock.CollisionLayer = 1;
    }
}

/// <summary>SMS 348: the cave's Petey's buried head as Mario meets it -- a block on the map's layer he cannot run through. FLUDD's drops meet it as
/// well, and it hands each to the head (<see cref="SmsBossPakkun.HeadSprayed"/>): a drop on the block is a drop on his head.</summary>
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
