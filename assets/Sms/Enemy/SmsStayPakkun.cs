using Godot;
using System;

/// <summary>
/// THE FIXED PIRANHA -- TStayPakkun (Enemy/pakkun.cpp, Pakkun.hpp; JP 固定パックン) on <see cref="SmsSmallEnemy"/>: the three goop piranhas of Petey
/// Piranha's room (biancoBoss scene.bin: (-700, 0, -700), (-100, 0, 900), (900, 0, -300)). SMS 270.
///
/// THE GAME. A TPakkun with the stay flag (unk199) and no prm of its own (/enemy/staypakkun.prm is not on the disc: the code's defaults -- ReadyTime
/// 100, ShootRange 1000, SeedSpeedS 5, SeedGravityS 0.01, DamageHideTime 300, and TSmallEnemyParams' search values). pakun.bmd (22 joints, the seed
/// point null_seed) with 10 clips. The spine starts HIDDEN (TNerveStayPakkunHide: the hide clip, LIVE_FLAG_HIDDEN, no collision): every tick with the
/// clip over, when the floor under it IS POLLUTED (gpPollution->isPolluted at its place) and Mario is found (isFindMario 0.9) -- and no damage-hide
/// timer runs -- the hit points reset and it rises: Appear (pakun_set, 100 f) -> Stay (pakun_wait looping; the head turns to Mario): after ReadyTime
/// (100 ticks) with Mario in sight (the search values x 3 for a stay piranha) -> Shoot (pakun_shoot, 150 f: frame 60 shootIn -- the seed set at the
/// head and, for a stay piranha, two more at +-10 degrees; frame 70 shoot: the seeds fly LINEAR at Mario, SeedSpeedS u a tick sideways and 5 down,
/// gravity 0.01) -> Stay; a stay piranha that does not find Mario (1.0) beyond GiveUpLength (2000 u) hides. isHitValid for ANY hit message (a spray,
/// a stomp): not already appearing or hiding -> Hide with pakun_crush_to_hide, the damage-hide timer (300 ticks before it may rise again), the goop
/// under it CLEANED (32 x PolluteRange), the seed in its mouth killed -- and no kill: it lives on under the floor while goop returns to its spot.
/// The seeds (TPakkunSeed, seed.bmd, a 20 x 20 POLLUTE_OBJ hit actor): Mario in one -> the attack; on the ground (|vy| &lt; 1) a stay piranha's seed
/// SINKS (MSD_SE_EN_PAKKUN_SEED_SINK; its stamp is 32 x StampRange x 0 = nothing); else it bounces (x 0.8 sideways, 0.1 x |vy| up; a wall reflects).
///
/// THE PORT. models/Eniemes/StayPakkun/pakun.glb (MeltyTool's rip of bianco0/pakkun) under Model at 1 / 74.44 in the enemy toon look (PakkunBody.tres:
/// the bmd's _mat_body -- K_pakun, H_toon_2_4i, C0 (150, 150, 180), C1 (157, 161, 169), konst 5 / 8, cull NONE); the seeds are three Seed nodes
/// (seed.glb) moved by this script in units a tick. Hidden = the model invisible and the body off (layer 0). Knobs: StartHidden, Shoots, SeedsPerShot,
/// the sounds (empty); readouts: NerveNameNow / BckName (the base), Hidden, Appearances, Shots, Ducks, SeedsFlying, SeedHits.
/// </summary>
public partial class SmsStayPakkun : SmsSmallEnemy
{
    public class PakkunParams : Params
    {
        public int ReadyTime = 100, GenerateSeedTime = 300, DamageHideTime = 300;
        public float ShootRange = 1000f, SeedGravityS = 0.01f, SeedSpeedS = 5f, SeedGravityC = 0.01f, SeedSpeedC = 10f, MarioCircle = 400f, LimitMove = 1000f, MoveDist = 1200f, GenerateSeedDist = 300f;
        public float PolluteRange = 5f;
    }
    /// <summary>The code's defaults (TPakkunSaveLoadParams + TSmallEnemyParams): staypakkun.prm is not on the disc.</summary>
    public static readonly PakkunParams Prm = new PakkunParams { HitPointMax = 3, HeadHeight = 150f, BodyRadius = 60f, ClipRadius = 400f, DamageRadius = 70f, DamageHeight = 150f, AttackRadius = 70f, AttackHeight = 150f, BodyScaleLow = 1f, BodyScaleHigh = 1f, TurnSpeedLow = 3f, TurnSpeedHigh = 3f };
    protected override Params P => Prm;

    [Export] public bool StartHidden = true;
    [Export] public bool Shoots = true;
    /// <summary>shootIn: the seed at the head plus, for a stay piranha, two more at +-10 degrees (3).</summary>
    [Export(PropertyHint.Range, "1,3,1")] public int SeedsPerShot = 3;
    /// <summary>The seed point: the null_seed joint (mHeadJntIndex), 50 u under it.</summary>
    [Export] public string SeedBone = "null_seed";
    [ExportGroup("Sounds (empty = silent)")]
    [Export] public AudioStreamPlayer3D SeedSinkSound, RipSound;
    [ExportGroup("")]
    [Export] public bool DebugPrint = false;

    public const float SeedRadius = 20f, SeedHeight = 20f, SeedDownUnits = 50f, ShootInFrame = 60f, ShootFrame = 70f, SideSeedDeg = 10f;
    public const string BuildMarker = "SMS270_STAY_PAKKUN";

    private static readonly string[] Names = { "pakun_crush_to_hide", "pakun_damage", "pakun_down", "pakun_hide", "pakun_hit", "pakun_hit_end", "pakun_hit_start", "pakun_set", "pakun_shoot", "pakun_wait" };
    private static readonly int[] Frames = { 80, 89, 55, 95, 21, 30, 10, 100, 150, 101 };
    private static readonly bool[] Loops = { false, false, false, false, false, false, false, false, false, true };
    public const int BckCrushToHide = 0, BckDamage = 1, BckDown = 2, BckHide = 3, BckHit = 4, BckHitEnd = 5, BckHitStart = 6, BckSet = 7, BckShoot = 8, BckWait = 9;
    protected override string[] BckNames => Names;
    protected override int[] BckFrames => Frames;
    protected override bool[] BckLoops => Loops;

    protected const int NerveHide = NerveSpecies, NerveAppear = NerveSpecies + 1, NerveStay = NerveSpecies + 2, NerveShoot = NerveSpecies + 3;
    private static readonly string[] SpeciesNames = { "Hide", "Appear", "Stay", "Shoot" };
    protected override string NerveName(int n) => n >= NerveSpecies && n < NerveSpecies + SpeciesNames.Length ? SpeciesNames[n - NerveSpecies] : base.NerveName(n);
    protected override int DefaultNerve => StartHidden ? NerveHide : NerveStay;

    public bool Hidden { get; private set; }
    public int Appearances { get; private set; }
    public int Shots { get; private set; }
    public int Ducks { get; private set; }
    public int SeedHits { get; private set; }
    public int SeedsFlying { get { int n = 0; foreach (var s in _seeds) if (s.State == Seed.St.Shoot) n++; return n; } }
    public bool DamageHiding => _damageHide;

    private bool _damageHide, _readyNow;                // unk1BC, unk1B1
    private Skeleton3D _skel; private int _seedBone = -1;
    private readonly System.Collections.Generic.List<Seed> _seeds = new();

    protected override bool IsCollidMove(Node3D other) => false;
    protected override bool WallHopAllowed() => false;
    /// <summary>TStayPakkun::isHitValid: any message ducks it (no kill).</summary>
    protected override bool IsHitValid(HitMessage msg) { Duck(); return false; }
    /// <summary>The hose: the same duck (receiveMessage -> isHitValid), the drop taken.</summary>
    public override bool SmsSprayedByWater(Vector3 hitPos) { if (Hidden) return false; Duck(); return true; }

    protected override void Init()
    {
        _skel = null;
        if (_model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _skel = n as Skeleton3D; break; }
        _seedBone = _skel != null ? _skel.FindBone(SeedBone) : -1;
        foreach (Node n in GetChildren()) if (n.Name.ToString().StartsWith("Seed") && n is Node3D s3) _seeds.Add(new Seed(s3));
        foreach (var s in _seeds)
        {
            s.Hide();
            // seed.bmd's two materials reach the glb as a 20 % alpha blend (their TEV's konst alpha): opaque here, the textures as they are
            foreach (Node n in s.Node.FindChildren("*", "MeshInstance3D", true, false))
            {
                var mi = (MeshInstance3D)n;
                for (int k = 0; k < mi.GetSurfaceOverrideMaterialCount(); k++)
                    if (mi.GetActiveMaterial(k) is BaseMaterial3D bm)
                    {
                        var m2 = (BaseMaterial3D)bm.Duplicate(); m2.Transparency = BaseMaterial3D.TransparencyEnum.Disabled; m2.AlbedoColor = new Color(m2.AlbedoColor.R, m2.AlbedoColor.G, m2.AlbedoColor.B, 1f);
                        m2.CullMode = BaseMaterial3D.CullModeEnum.Disabled; mi.SetSurfaceOverrideMaterial(k, m2);
                    }
            }
        }
        if (DebugPrint) GD.Print($"[SMS staypakkun] {Name}: bones {(_skel != null ? _skel.GetBoneCount() : 0)}, seed bone {_seedBone}, seeds {_seeds.Count}, start {NerveName(DefaultNerve)}");
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (Engine.IsEditorHint() || _dead) return;
        foreach (var s in _seeds) s.Follow(this);
    }

    /// <summary>The seeds move with the ticks (TEnemyAttachment::moveObject), after the spine.</summary>
    protected override void MoveObjectPre()
    {
        foreach (var s in _seeds) if (s.State == Seed.St.Shoot) { if (s.Tick(this)) SeedHits++; }
    }

    private void SetHidden(bool hidden)
    {
        Hidden = hidden;
        if (_model != null) _model.Visible = !hidden;
        SetCollisionLayerValue(1, !hidden);                  // the enemies' layer (the base's hit check reads it)
    }
    /// <summary>TStayPakkun::isHitValid's body: not appearing / hiding -> Hide with crush_to_hide, the damage-hide timer, the goop under it cleaned
    /// (32 x PolluteRange), the mouth's seed gone.</summary>
    private void Duck()
    {
        if (_dead || _cur == NerveAppear || _cur == NerveHide) return;
        _stack.Clear(); SetNext(NerveHide); _damageHide = true; Ducks++;
        SmsPollutionMap.Clean(GlobalPosition, 32f * Prm.PolluteRange);
        foreach (var s in _seeds) if (s.State == Seed.St.Appear) s.Hide();
        SetBck(BckCrushToHide);
        if (DebugPrint) GD.Print($"[SMS staypakkun] {Name}: hit -- it ducks and cleans its spot");
    }
    /// <summary>SMS 351: one PLANTED IN PLAY (the cave's Petey spits the seed it grows from, SmsPeteyCaveBoss.SeedEnded) is under the floor from the
    /// moment it is planted. A level's piranha plays its hide clip while the level loads, unseen; one planted in front of the player would be
    /// seen standing and then sinking. The spine is as it was (Hide: the clip plays out, then the goop under it and Mario decide), so the first
    /// that is seen of it is its rise out of the goop. Call it once, after it is in the tree.</summary>
    public void PlantHidden() { if (!_dead) SetHidden(true); }
    private bool PollutedHere() => SmsPollutionMap.IsPolluted(GlobalPosition + Vector3.Up * 0.05f);
    private void TurnToMario(float speedDeg)
    {
        if (_mario == null) return;
        Vector3 d = MarioPos() - Pos(); d.Y = 0f; if (d.LengthSquared() < 1f) return;
        float goal = YawOf(d), diff = AngleDiff(goal, _yaw);
        _yaw = MathF.Abs(diff) <= speedDeg ? goal : Wrap360(_yaw + MathF.Sign(diff) * speedDeg);
    }

    protected override bool ExecuteNerve(int n)
    {
        switch (n)
        {
            case NerveHide:                                      // TNerveStayPakkunHide
                if (_time == 0)
                {
                    if (!IsBck(BckCrushToHide)) SetBck(BckHide);
                    foreach (var s in _seeds) if (s.State != Seed.St.Shoot) s.Hide();
                }
                else
                {
                    if (_damageHide && _time > Prm.DamageHideTime) _damageHide = false;
                    if (BckEnded())
                    {
                        SetHidden(true);
                        if (!_damageHide && PollutedHere() && IsFindMario(0.9f)) { _hp = Prm.HitPointMax; PushAfterCurrent(NerveAppear); return true; }
                    }
                }
                TurnToMario(_turnSpeed * 3f);
                return false;

            case NerveAppear:                                    // TNerveStayPakkunAppear
                if (_time == 0) { SetHidden(false); SetBck(BckSet); _readyNow = true; Appearances++; foreach (var s in _seeds) s.Hide(); }
                if (BckEnded()) { PushAfterCurrent(NerveStay); return true; }
                return false;

            case NerveStay:                                      // TNervePakkunStay (the stay piranha's branches)
            {
                if (_time == 0) SetBck(BckWait);
                bool mouthFree = true; foreach (var s in _seeds) if (s.State == Seed.St.Appear) mouthFree = false;
                if (mouthFree && BckEnded() && (_time >= Prm.ReadyTime || _time >= Prm.WaitTime || _readyNow) && Shoots && _mario != null)
                {
                    const float rate = 3f;                       // a stay piranha's search values x 3
                    Vector3 mp = MarioPos();
                    if (MathF.Abs(mp.Y - Pos().Y) < Prm.SearchHeight * rate && IsInSight(mp, Prm.SearchLength * rate, Prm.SearchAngle * rate, Prm.SearchAware * rate))
                    {
                        PushAfterCurrent(NerveStay); PushAfterCurrent(NerveShoot); _readyNow = false;
                        return true;
                    }
                }
                TurnToMario(_turnSpeed);
                if (!IsFindMario(1f) && (MarioPos() - Pos()).Length() > Prm.GiveUpLength) { PushAfterCurrent(NerveHide); return true; }
                return false;
            }

            case NerveShoot:                                     // TNervePakkunShoot
            {
                if (_time == 0) { SetBck(BckShoot); _shotIn = false; _shot = false; }
                float f = BckFrame();
                if (!_shotIn && f >= ShootInFrame) { _shotIn = true; ShootIn(); }
                if (!_shot && f >= ShootFrame) { _shot = true; foreach (var s in _seeds) if (s.State == Seed.St.Appear) s.Shoot(); Shots++; }
                TurnToMario(_turnSpeed);
                return BckEnded();
            }
        }
        return base.ExecuteNerve(n);
    }
    private bool _shotIn, _shot;

    /// <summary>TPakkun::shootIn + TStayPakkun::shootIn: the seeds appear at the seed point (null_seed, 50 u under) with the linear velocity at Mario
    /// (onShootLiner: SeedSpeedS sideways, -5 up); the two extra at +-10 degrees about Y.</summary>
    private void ShootIn()
    {
        if (_mario == null) return;
        Vector3 at = SeedPoint();
        Vector3 dir = MarioPos() - Pos(); dir.Y = 0f;
        if (dir.LengthSquared() < 1e-6f) dir = Vector3.Right; dir = dir.Normalized();
        Vector3 v0 = new Vector3(dir.X * Prm.SeedSpeedS, -5f, dir.Z * Prm.SeedSpeedS);
        int n = Math.Min(SeedsPerShot, _seeds.Count);
        for (int i = 0; i < n; i++)
        {
            Vector3 v = v0;
            if (i == 1) v = v.Rotated(Vector3.Up, Mathf.DegToRad(-SideSeedDeg));
            else if (i == 2) v = v.Rotated(Vector3.Up, Mathf.DegToRad(SideSeedDeg));
            _seeds[i].Appear(at, v);
        }
        if (DebugPrint) GD.Print($"[SMS staypakkun] {Name}: {n} seed(s) in the mouth at {at / U}, at Mario along {dir}");
    }
    /// <summary>The seed point in units: the null_seed joint's matrix (mHeadJntIndex) 50 u down, else 150 u over the feet.</summary>
    private Vector3 SeedPoint()
    {
        if (_skel != null && _seedBone >= 0) return (_skel.GlobalTransform * _skel.GetBoneGlobalPose(_seedBone)).Origin * U + Vector3.Down * SeedDownUnits;
        return Pos() + Vector3.Up * 150f;
    }
    public Vector3 SeedPointMetres => SeedPoint() / U;

    protected override void Dead()
    {
        foreach (var s in _seeds) s.Hide();
        base.Dead();
    }

    /// <summary>TPakkunSeed: a seed node (seed.glb at 1 / 74.44) in the mouth (Appear: set at the seed point, scale 0.5) then flying (Shoot: scale 0.1 --
    /// the game's; the glb is sized for it) in units a tick with SeedGravityS; the ground under it by a ray; Mario in its 20 x 20 cylinder ->
    /// the attack; at rest (|vy| &lt; 1) it sinks (hidden).</summary>
    private sealed class Seed
    {
        public enum St { Hide, Appear, Shoot }
        public St State = St.Hide;
        public readonly Node3D Node;
        private Vector3 _pos, _vel;                       // units
        private float _spin;
        public Seed(Node3D node) { Node = node; }
        public void Hide() { State = St.Hide; Node.Visible = false; }
        public void Appear(Vector3 atUnits, Vector3 velUnits) { State = St.Appear; _pos = atUnits; _vel = velUnits; Node.Visible = true; Node.Scale = Vector3.One * (0.5f / U); Node.GlobalPosition = _pos / U; }
        public void Shoot() { if (State != St.Appear) return; State = St.Shoot; Node.Scale = Vector3.One * (0.1f / U) * 4f; }   // x 4: the 0.1 game scale reads as a speck here
        /// <summary>One tick; true when it hits Mario.</summary>
        public bool Tick(SmsStayPakkun host)
        {
            _vel.Y -= Prm.SeedGravityS;
            _pos += _vel;
            _spin = Wrap360(_spin + 5f);
            float ground = host.GroundUnder(_pos);
            if (_pos.Y <= ground)
            {
                _pos.Y = ground;
                if (MathF.Abs(_vel.Y) < 1f) { host.Play(host.SeedSinkSound); Hide(); return false; }     // rebirth: a stay piranha's seed sinks
                _vel.X *= 0.8f; _vel.Z *= 0.8f; _vel.Y = 0.1f * MathF.Abs(_vel.Y);
            }
            if (_pos.Y < ground - 500f || (_pos - host.Pos()).LengthSquared() > 30000f * 30000f) { Hide(); return false; }
            if (host._mario != null)
            {
                Vector3 m = host.MarioPos();
                if (CheckDistance(m, SmsParams.Mario.DamageRadius, SmsParams.Mario.DamageHeight, _pos, SeedRadius, SeedHeight))
                {
                    host._mario.TakeDamage(_pos / U, host.DamageProfile);
                    Hide(); return true;
                }
            }
            return false;
        }
        public void Follow(SmsStayPakkun host)
        {
            if (State == St.Hide) return;
            if (State == St.Appear) _pos = host.SeedPoint();
            Node.GlobalPosition = _pos / U;
            if (State == St.Shoot) Node.Rotation = new Vector3(Mathf.DegToRad(_spin), MathF.Atan2(_vel.X, _vel.Z), 0f);
        }
    }
    /// <summary>The floor under a point (units): a ray on the map layer from 100 u over it, 4000 u down; none -> far below.</summary>
    private float GroundUnder(Vector3 unitsPos)
    {
        var space = GetWorld3D().DirectSpaceState;
        Vector3 from = unitsPos / U + Vector3.Up * (100f / U);
        var rq = PhysicsRayQueryParameters3D.Create(from, from + Vector3.Down * (4000f / U), 1);
        rq.Exclude = new Godot.Collections.Array<Rid> { GetRid() };
        var hit = space.IntersectRay(rq);
        return hit.Count > 0 ? ((Vector3)hit["position"]).Y * U : unitsPos.Y - 10000f;
    }
    private void Play(AudioStreamPlayer3D p) { if (p != null && p.Stream != null) p.Play(); }
}
