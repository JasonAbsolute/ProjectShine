using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 158: the BOMB BOO SUPPLY (KINGBOO_REMATCH_gdoc.txt: "Black foggy spots appear at random through the fight and a Boo bomb comes out
/// of each one... The spawn rate, the cap on how many are out at once and whether one expires on its own are all knobs"). From the fight's
/// start (the intro's FightReady; at once without an intro, or StartAtOnce) every SpawnInterval seconds, while fewer than MaxOut Boos are out
/// and King Boo stands: a black foggy spot (FogSeconds of dark smoke at the point) and a Bomb Boo rising out of it -- which then floats as Sunshine's Boos
/// do (160: wandering within its WanderRadiusUnits of the spot, so a Centre spawn drifts about the middle of the arena). Where: SpawnMode --
/// Centre (this node's point: for the playtests, as Jaysonn asked), Random (184, the default now: a spot on the arena's stone, EdgeMargin inside
/// its edge, MinFromMario..MaxFromMario from Mario, MinFromLast from the last spot, MinFromBoos from the Boos out), the floor found under the
/// point. King Boo's hit clears every Boo on the field (the doc) and the supply pauses ClearPause
/// seconds; his defeat stops it. Knobs: the timing (FirstDelay, SpawnInterval, FogSeconds, ClearPause), the cap (MaxOut), the Boo's own
/// (ExpireSeconds and the rest on BombBooScene's root), the place (SpawnMode, ArenaRadius, MinFromMario, FloorOffset).
/// Pass 179 (Jaysonn: "when spawning in they should have that mist effect with the eyes glowing before they spawn in", "keep it black not purple"): the spot is
/// Galaxy's -- a BLACK pool on the floor with low black mist rolling off it and two GLOWING YELLOW EYES in it that face Mario, FogSeconds long; then the Boo comes
/// up THROUGH the floor in black smoke (SmsBombBoo.RiseFromUnder) as the eyes go out and the pool fades. The Fog group.
/// Pass 287 (Jaysonn: "the bomb boos dont start spawning until after the first slot machine attack to not distract from this moment"): while King Boo's slot
/// machine opener (285) is due, the supply HOLDS at the fight's start and begins once the machine has landed (WaitForSlotThrow, AfterSlotDelay, SlotWaitMax).
/// Pass 328 (Jaysonn: "lets make it so the bomb boos dont spawn in during the ultimate attacks", "lets only allow one bomb boo to be spawned in", "the bomb
/// boos should delay alittle bit after the ult for spawning just so king boo and fakes have a chance to get some attacks off"): ONE Bomb Boo out at a
/// time (MaxOut 1); the supply HOLDS while one of his specials runs -- phase 2's duo or the final phase's ultimate (HoldInSpecials) -- and for
/// AfterSpecialDelay seconds after it is over.
/// </summary>
public partial class SmsBombBooSpawner : Node3D
{
    public enum Modes { Centre, Random }

    [Export] public PackedScene BombBooScene;
    /// <summary>184 (Jaysonn: "we now need the bomb boos to spawn in random locations"; the doc: "Black foggy spots appear at random through the fight"): Random
    /// is the default now -- 158's Centre (this node's point) was for the playtests. The random spot: within ArenaRadius of this node AND, when the arena's floor
    /// (SmsArenaFloor) is found, EdgeMargin inside its edge (never a spot hanging off the stone: the floor must be found under it); MinFromMario to MaxFromMario
    /// from Mario (0 = no cap: reachable, not on top of him); MinFromLast from the last spot (not the same place twice running) and MinFromBoos from any Boo out.
    /// Up to 24 draws; the one that fits, else the one that misses by least. 229: the edge is the STONE's (SmsArenaFloor.StoneRadius, the walkable top's own 25.1 m,
    /// measured from the mesh), not the model's span (26.4, the kerb and the rock's shoulder) -- ArenaRadius 18 keeps the spots 7 m inside it; the Boos' own
    /// wander keeps them RimMargin inside it after (SmsBombBoo).</summary>
    [Export] public Modes SpawnMode = Modes.Random;
    [Export] public float ArenaRadius = 18f, MinFromMario = 4f;
    [Export(PropertyHint.Range, "0,40,0.5")] public float MaxFromMario = 14f;
    [Export(PropertyHint.Range, "0,10,0.5")] public float EdgeMargin = 2.5f, MinFromLast = 6f, MinFromBoos = 3f;
    [ExportGroup("Supply")]
    [Export] public float FirstDelay = 1.5f, SpawnInterval = 6f, FogSeconds = 1.1f, ClearPause = 2f;
    /// <summary>How many Bomb Boos may be out at once. 328 (Jaysonn: "lets only allow one bomb boo to be spawned in"): ONE -- it was 2. While one is out
    /// (floating, in Mario's hand, or a dud of King Boo's volley lying on the floor) no spot forms; the next comes SpawnInterval after it is gone.</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int MaxOut = 1;
    /// <summary>328 (Jaysonn: "lets make it so the bomb boos dont spawn in during the ultimate attacks"): while one of his SPECIAL attacks runs -- phase 2's
    /// duo or the final phase's ultimate -- no spot forms and no Bomb Boo comes up. A spot that was forming as the special begins is called off (its eyes
    /// and pool fade, no Boo). A Bomb Boo already out stays, and can still be swung. Off = the supply goes on through the specials, as before 328.</summary>
    [Export] public bool HoldInSpecials = true;
    /// <summary>328 (Jaysonn: "the bomb boos should delay alittle bit after the ult for spawning just so king boo and fakes have a chance to get some
    /// attacks off"): seconds after a special is over before the next spot may form (a Boo is out of it FogSeconds later). 0 = no pause.</summary>
    [Export(PropertyHint.Range, "0,30,0.5")] public float AfterSpecialDelay = 8f;
    /// <summary>The fog's and the Boo's point: this far over the floor found under the spawn point.</summary>
    [Export] public float FloorOffset = 0.3f;
    /// <summary>Start without waiting for the intro's FightReady.</summary>
    [Export] public bool StartAtOnce = false;
    [Export] public bool Enabled = true;
    /// <summary>287 (Jaysonn: "lets make it so the bomb boos dont start spawning until after the first slot machine attack to not distract from this moment"): while
    /// King Boo's OPENER is due (SmsKingBooRematch.SlotFirstDue: the slot machine throw, 285 -- not after a death, not with the throw off) the supply HOLDS at the
    /// fight's start and begins only once the machine has LANDED (his SlotLanded; a drop after a hit counts), the first spot AfterSlotDelay later. If the throw
    /// never comes (aborted, him gone) the supply starts after SlotWaitMax seconds at the latest. Off = the supply from FightReady as before (FirstDelay).</summary>
    [Export] public bool WaitForSlotThrow = true;
    [Export(PropertyHint.Range, "0,10,0.1")] public float AfterSlotDelay = 2.5f;
    [Export(PropertyHint.Range, "5,90,1")] public float SlotWaitMax = 30f;
    [ExportGroup("Fog (179: the black spot, its mist and the glowing eyes)")]
    /// <summary>179 (Jaysonn: "when spawning in they should have that mist effect with the eyes glowing before they spawn in", "keep it black not purple"; the Galaxy
    /// refs): the spot is BLACK -- a dark pool on the floor (FogDisc: FogDiscRadius, FogDiscColor), low black mist rolling off it (FogMist; FogColor, FogRadius,
    /// FogTexture empty = the game's dark smoke ball) and, EyesDelay in, two GLOWING EYES in it (EyeColor, EyeSize, EyeGap apart, EyeHeight over the floor; GlowTexture empty
    /// = a soft disc) that face Mario and pulse -- until the Boo comes up through the floor (SmsBombBoo.RiseFromUnder): the eyes go out over EyesFadeSeconds, the
    /// pool over its rise. 158-178: a violet mist and nothing else.</summary>
    [Export] public bool FogMist = true;
    [Export] public Color FogColor = new Color(0.03f, 0.03f, 0.035f, 0.7f);
    [Export] public float FogRadius = 1.1f;
    [Export] public Texture2D FogTexture;
    [Export] public bool FogDisc = true;
    [Export(PropertyHint.Range, "0.3,5,0.05")] public float FogDiscRadius = 1.7f;
    [Export] public Color FogDiscColor = new Color(0f, 0f, 0f, 0.88f);
    [Export] public bool EyesGlow = true;
    [Export(PropertyHint.Range, "0,3,0.05")] public float EyesDelay = 0.3f, EyesFadeSeconds = 0.3f;
    [Export] public Color EyeColor = new Color(1f, 0.82f, 0.08f);
    [Export] public Vector2 EyeSize = new Vector2(0.27f, 0.54f);   // 180 (Jaysonn: "the eyes a little bigger"): 179's 0.2 x 0.4
    [Export(PropertyHint.Range, "0.05,1.5,0.01")] public float EyeGap = 0.42f, EyeHeight = 0.16f;
    [Export] public Texture2D GlowTexture;
    [ExportGroup("")]
    [Export] public bool DebugPrint;

    [Signal] public delegate void SpawnedEventHandler(SmsBombBoo boo);

    public bool Running { get; private set; }
    /// <summary>287: the supply is holding for the first slot machine throw to land (and for how long it has).</summary>
    public bool WaitingForSlot => _slotWaiting;
    public float SlotWaitTime => _slotWaitT;
    public int SpawnCount { get; private set; }
    public int OutNow { get { int n = 0; foreach (var b in SmsBombBoo.All) if (b != null && IsInstanceValid(b) && b.State != SmsBombBoo.Phase.Gone) n++; return n; } }
    public float NextIn => _timer;
    /// <summary>179, for the drives: the spot (fogging, how long), the eyes (shown, their alpha, where, how far off Mario's line they face), the pool's alpha.</summary>
    public bool Fogging => _fogging;
    public float FogTime => _fogT;
    public float EyesAlpha { get; private set; }
    public float DiscAlpha { get; private set; }
    public bool EyesShown => _eyes != null && _eyes.Visible && EyesAlpha > 0.5f;
    public Vector3 EyesPoint => _eyes != null ? _eyes.GlobalPosition : Vector3.Zero;
    public float EyesOffMarioDeg { get; private set; } = 180f;
    /// <summary>328, for the drives: a special runs (the duo or the ultimate), how long of the pause after the last one is left, whether a spot is being
    /// held back right now (for either), how many specials it has seen and how many forming spots it has called off as one began.</summary>
    public bool InSpecial => _inSpecial;
    public float AfterSpecialLeft => _afterLeft;
    public bool Held => (HoldInSpecials && _inSpecial && !_specialAsk) || _afterLeft > 0f;
    public int SpecialsSeen { get; private set; }
    public int SpotsCalledOff { get; private set; }
    private bool _inSpecial, _specialAsk; private float _afterLeft;   // 328

    private float _timer; private bool _fogging; private GpuParticles3D _fog; private Vector3 _fogAt; private float _fogT;
    private bool _slotWaiting, _slotWaited; private float _slotWaitT;   // 287
    private Node3D _eyes; private MeshInstance3D _disc; private StandardMaterial3D _eyeMat, _discMat; private bool _fading; private float _fadeT, _riseSeconds = 0.7f;
    private SmsKingBooRematch _boss; private SmsRematchIntro _intro; private Mario _mario; private readonly Random _rng = new(158);

    public override void _Ready()
    {
        BombBooScene ??= ResourceLoader.Exists("res://assets/Sms/Rematch/BombBoo.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/BombBoo.tscn") : null;
        FogTexture ??= ResourceLoader.Exists("res://assets/Sms/Fx/tex/kemuball3_dark.png") ? GD.Load<Texture2D>("res://assets/Sms/Fx/tex/kemuball3_dark.png") : null;
        GlowTexture ??= ResourceLoader.Exists("res://assets/Sms/Fx/tex/radgrad_raw.png") ? GD.Load<Texture2D>("res://assets/Sms/Fx/tex/radgrad_raw.png") : null;
        if (Engine.IsEditorHint()) return;
        SmsBombSupplyDriveHook();
        CallDeferred(nameof(Wire));
    }
    partial void SmsBombSupplyDriveHook();

    private void Wire()
    {
        _boss = GetTree().GetFirstNodeInGroup("sms_rematch_boss") as SmsKingBooRematch;
        if (_boss != null) { _boss.Hit += OnBossHit; _boss.Defeated += Stop; }
        FindFloor();                                                                                                          // 184: the arena's floor for the random spots (its middle and radius)
        foreach (Node n in GetTree().CurrentScene?.FindChildren("*", "", true, false) ?? new Godot.Collections.Array<Node>())
            if (n is SmsRematchIntro i) { _intro = i; break; }
        if (StartAtOnce || _intro == null || _intro.State == SmsRematchIntro.Phase.Done) Start();
        else _intro.FightReady += Start;
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: mode {SpawnMode}, every {SpawnInterval} s, {MaxOut} out at most; boss {(_boss != null ? "found" : "none")}, intro {(_intro != null ? "waits" : "none")}");
    }

    public void Start()
    {
        if (Running || !Enabled) return;
        if (WaitForSlotThrow && !_slotWaited && !_slotWaiting && _boss != null && IsInstanceValid(_boss) && _boss.SlotFirstDue)        // 287: his opener is coming -- hold for its landing
        {
            _slotWaiting = true; _slotWaitT = 0f;
            _boss.SlotLanded += OnSlotLanded;
            if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: the supply HOLDS for the slot machine throw (the first spot {AfterSlotDelay:F1} s after it lands; {SlotWaitMax:F0} s at most)");
            return;
        }
        Running = true; _timer = FirstDelay;
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: the supply starts (first in {FirstDelay} s)");
    }
    public void Stop() { Running = false; StopFog(); EndSlotWait(); }

    /// <summary>287: the first slot machine has landed (or dropped): the supply begins, the first spot AfterSlotDelay on.</summary>
    private void OnSlotLanded(bool hit) => SlotWaitOver($"the slot machine has landed ({(hit ? "on Mario" : "a miss")})");
    private void SlotWaitOver(string why)
    {
        if (!_slotWaiting) return;
        EndSlotWait(); _slotWaited = true;
        if (!Enabled) return;
        Running = true; _timer = AfterSlotDelay;
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: {why} -- the supply starts (first in {AfterSlotDelay:F1} s)");
    }
    private void EndSlotWait()
    {
        if (_slotWaiting && _boss != null && IsInstanceValid(_boss)) _boss.SlotLanded -= OnSlotLanded;
        _slotWaiting = false;
    }
    /// <summary>287: while holding -- the throw aborted (his move over with no landing), him gone, or the wait's cap: the supply starts anyway.</summary>
    private void SlotWaitTick(float dt)
    {
        _slotWaitT += dt;
        if (_boss == null || !IsInstanceValid(_boss)) { SlotWaitOver("King Boo gone"); return; }
        if (!_boss.IsAlive) { EndSlotWait(); _slotWaited = true; return; }
        if (_boss.SlotThrows >= 1 && _boss.State != SmsKingBooRematch.Phase.SlotThrow && _boss.SlotThrow == null) { SlotWaitOver("the throw is over with no landing"); return; }
        if (_slotWaitT >= SlotWaitMax) SlotWaitOver($"no throw in {SlotWaitMax:F0} s");
    }

    private void OnBossHit(int hpLeft)
    {
        ClearAll();
        if (hpLeft <= 0)                                                                                               // 183: the LAST hit ends the supply (the casino's forceAllItemKill) -- no Boo through the down and the Shine
        {
            Stop();
            if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: King Boo's LAST hit -- the field cleared, the supply over");
            return;
        }
        _timer = Mathf.Max(_timer, ClearPause);
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: King Boo hit ({hpLeft} left) -- the field cleared, next in {_timer:F1} s");
    }

    /// <summary>313 (the ultimate's big one: there must be a Bomb Boo to stop it with): if none is out and no spot is forming, the next spot begins within
    /// `within` seconds instead of when its timer says. True = one is out, forming, or now due. 328: while a special runs the supply is held
    /// (HoldInSpecials) and does not answer -- false, nothing changed -- unless the asker says `evenInSpecial` (the big one's own knob, BigOneAskForBoo:
    /// the one exception, for that one Boo). The pause after a special (AfterSpecialDelay) is kept whoever asks.</summary>
    public bool SpawnSoon(float within = 0f, bool evenInSpecial = false)
    {
        if (!Running || !Enabled) return false;
        bool special = _boss != null && IsInstanceValid(_boss) && _boss.UltimateNow != null;                          // (asked as a special begins: before this node's own tick has seen it)
        if (special && evenInSpecial) _specialAsk = true;                                                             // (the one exception: a spot forming as it begins is kept, not called off)
        if (OutNow > 0 || _fogging) return true;
        if (special && HoldInSpecials && !evenInSpecial)
        {
            if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: asked for a Boo soon -- not while a special runs (HoldInSpecials)");
            return false;
        }
        _timer = Mathf.Min(_timer, Mathf.Max(0f, within));
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: asked for a Boo soon -- the next spot in {_timer:F1} s{(_afterLeft > 0f ? $" (after the pause that follows a special: {_afterLeft:F1} s left)" : "")}");
        return true;
    }
    /// <summary>328: a special's beginning and end, read off King Boo each tick. As one begins, a spot that is forming is called off (HoldInSpecials);
    /// as one ends, the pause before the next spot begins (AfterSpecialDelay), counted down from then whatever else the supply is waiting for.</summary>
    private void SpecialTick(float dt)
    {
        bool now = _boss != null && IsInstanceValid(_boss) && _boss.UltimateNow != null;
        if (now && !_inSpecial)
        {
            _inSpecial = true; _afterLeft = 0f; SpecialsSeen++;
            bool called = HoldInSpecials && _fogging && !_specialAsk;
            if (called) CallOffSpot();
            if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: a SPECIAL begins -- {(HoldInSpecials ? "no spot forms while it runs" : "the supply goes on through it (HoldInSpecials off)")}{(called ? "; the spot that was forming is called off" : "")} ({OutNow} out)");
        }
        else if (!now && _inSpecial)
        {
            _inSpecial = false; _specialAsk = false; _afterLeft = Mathf.Max(0f, AfterSpecialDelay);
            if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: the special is OVER -- no spot for {_afterLeft:F1} s (AfterSpecialDelay; {OutNow} out, the next was due in {Mathf.Max(0f, _timer):F1} s)");
        }
        else if (!now && _afterLeft > 0f) _afterLeft = Mathf.Max(0f, _afterLeft - dt);
    }
    /// <summary>328: the spot that was forming goes with no Boo -- its mist stops, its eyes and pool fade as they do when a Boo comes up. The Boo it
    /// would have brought is due the moment the hold is over.</summary>
    private void CallOffSpot()
    {
        _fogging = false; if (_fog != null) _fog.Emitting = false;
        _fading = true; _fadeT = 0f; _riseSeconds = 0.3f;
        _timer = 0f; SpotsCalledOff++;
    }
    /// <summary>Every Boo on the field gone (the doc: King Boo's hit clears them), the fog with them.</summary>
    public void ClearAll()
    {
        foreach (var b in new List<SmsBombBoo>(SmsBombBoo.All)) if (b != null && IsInstanceValid(b)) b.Vanish();
        StopFog();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint()) return;
        SpecialTick((float)delta);                                                                                    // 328: a special's beginning and end (and the pause after it)
        if (_slotWaiting && !Running) SlotWaitTick((float)delta);                                                     // 287: holding for the first throw's landing
        if (!Running) return;
        float dt = (float)delta;
        if (_fogging)
        {
            _fogT += dt;
            SpotTick();
            if (_fogT >= FogSeconds)
            {
                _fogging = false; var boo = SpawnBoo(_fogAt); if (_fog != null) _fog.Emitting = false;
                _fading = true; _fadeT = 0f; _riseSeconds = boo != null ? boo.RiseSeconds : 0.7f;                 // 179: the eyes go out, the pool fades over the rise
            }
            return;
        }
        if (_fading) FadeTick(dt);
        if (_boss != null && !_boss.IsAlive) { ClearAll(); Stop(); return; }                                          // 183: the field cleared with the stop
        if (OutNow >= MaxOut) return;
        _timer -= dt;
        if (_timer > 0f) return;
        if (Held) { _timer = 0f; return; }                                                                            // 328: due, but held for a special or the pause after one -- it comes the moment the hold is over
        _timer = SpawnInterval; _specialAsk = false;
        Vector3 at = PickPoint();
        StartFog(at);
    }

    /// <summary>184, for the drives: the last spot picked (the floor point), how many, the last pick's draws and its misses (0 = every rule met), the arena read.</summary>
    public Vector3 LastSpot { get; private set; }
    public int SpotsMade { get; private set; }
    public int LastPickDraws { get; private set; }
    public float LastPickMiss { get; private set; }
    public Vector3 ArenaCentre => _floor != null && IsInstanceValid(_floor) && _floor.StoneRadius > 1f ? _floor.StoneCentre : _floor != null && IsInstanceValid(_floor) && _floor.Radius > 1f ? _floor.Centre : GlobalPosition;
    public float ArenaFloorRadius => _floor != null && IsInstanceValid(_floor) && _floor.Radius > 1f ? _floor.Radius : ArenaRadius + EdgeMargin;
    /// <summary>229: the STONE's radius -- the walkable top's own edge (SmsArenaFloor.StoneRadius, 25.1 m here), not the model's whole span (26.4: the kerb and the rock's
    /// shoulder stand out past the stone). EdgeMargin is measured from it now; the floor's span when the stone was not measured.</summary>
    public float ArenaStoneRadius => _floor != null && IsInstanceValid(_floor) && _floor.StoneRadius > 1f ? _floor.StoneRadius : ArenaFloorRadius;
    /// <summary>The spot's radius about the middle: ArenaRadius, and EdgeMargin inside the stone's edge when the floor is known (229: the stone's edge; 184: the model's span).</summary>
    public float SpotRadius => Mathf.Max(1f, Mathf.Min(ArenaRadius, ArenaStoneRadius - EdgeMargin));
    private SmsArenaFloor _floor; private bool _floorLooked;
    private void FindFloor()
    {
        if (_floorLooked) return;
        _floorLooked = true;
        foreach (Node n in GetTree().CurrentScene?.FindChildren("*", "StaticBody3D", true, false) ?? new Godot.Collections.Array<Node>()) if (n is SmsArenaFloor f) { _floor = f; break; }
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: the arena's floor {(_floor != null ? $"{_floor.Name}: middle {_floor.Centre}, radius {_floor.Radius:F1}, the stone's edge {_floor.StoneRadius:F2} about {_floor.StoneCentre}" : "NOT found")} -- the random spots within {SpotRadius:F1} m of {ArenaCentre} ({ArenaStoneRadius - SpotRadius:F1} m inside the stone's edge)");
    }

    private Vector3 PickPoint()
    {
        if (_mario == null || !IsInstanceValid(_mario)) _mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        Vector3 p = GlobalPosition; LastPickDraws = 0; LastPickMiss = 0f;
        if (SpawnMode == Modes.Random)
        {
            FindFloor();
            Vector3 mid = ArenaCentre; float radius = SpotRadius;
            Vector3? best = null; float bestMiss = float.MaxValue;
            for (int draw = 1; draw <= 24; draw++)
            {
                LastPickDraws = draw;
                float a = (float)(_rng.NextDouble() * Math.PI * 2.0), r = radius * MathF.Sqrt((float)_rng.NextDouble());
                Vector3 c = new Vector3(mid.X + MathF.Cos(a) * r, GlobalPosition.Y, mid.Z + MathF.Sin(a) * r);
                float? fy = FloorUnder(c);
                if (!fy.HasValue) continue;                                                                                  // off the stone: never
                c.Y = fy.Value;
                float miss = 0f;                                                                                             // how far the draw misses the rules, in metres
                if (_mario != null)
                {
                    float dm = Flat(c, _mario.GlobalPosition);
                    if (dm < MinFromMario) miss += MinFromMario - dm;
                    if (MaxFromMario > 0f && dm > MaxFromMario) miss += dm - MaxFromMario;
                }
                if (SpotsMade > 0 && MinFromLast > 0f) { float dl = Flat(c, LastSpot); if (dl < MinFromLast) miss += MinFromLast - dl; }
                if (MinFromBoos > 0f) foreach (var b in SmsBombBoo.All) if (b != null && IsInstanceValid(b) && b.State != SmsBombBoo.Phase.Gone) { float db = Flat(c, b.GlobalPosition); if (db < MinFromBoos) miss += MinFromBoos - db; }
                if (miss < bestMiss) { bestMiss = miss; best = c; }
                if (miss <= 0f) break;
            }
            if (best.HasValue) { p = best.Value; LastPickMiss = bestMiss; p.Y += FloorOffset; }
            else { float? fy = FloorUnder(p); if (fy.HasValue) p.Y = fy.Value + FloorOffset; LastPickMiss = 99f; }     // no floor found anywhere: the node's point
        }
        else
        {
            float? floor = FloorUnder(p);
            if (floor.HasValue) p.Y = floor.Value + FloorOffset;
        }
        LastSpot = p; SpotsMade++;
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: spot {SpotsMade} at ({p.X:F1}, {p.Z:F1}) -- {Flat(p, ArenaCentre):F1} m from the middle (the spots' radius {SpotRadius:F1} of the floor's {ArenaFloorRadius:F1}), {(_mario != null ? Flat(p, _mario.GlobalPosition).ToString("F1") : "?")} m from Mario, {LastPickDraws} draw(s), miss {LastPickMiss:F2}");
        return p;
    }
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    private float? FloorUnder(Vector3 p)
    {
        var space = GetWorld3D()?.DirectSpaceState; if (space == null) return null;
        var q = PhysicsRayQueryParameters3D.Create(p + Vector3.Up * 20f, p + Vector3.Down * 40f);
        q.CollideWithAreas = false; q.CollideWithBodies = true;
        if (_mario != null && IsInstanceValid(_mario)) q.Exclude = new Godot.Collections.Array<Rid> { _mario.GetRid() };
        var hit = space.IntersectRay(q);
        return hit.Count > 0 ? hit["position"].AsVector3().Y : null;
    }

    /// <summary>The spot: the low black mist (179: broader, slower and lower than 158's violet puffs -- it rolls off the pool), the dark pool and the eyes at the
    /// floor (the spawn point is FloorOffset over it).</summary>
    private void StartFog(Vector3 at)
    {
        _fogging = true; _fogT = 0f; _fogAt = at; _fading = false;
        float floorY = at.Y - FloorOffset;
        if (_fog == null && FogMist)
        {
            // 179: a thin, low veil of black wisps over the pool (a column of 40 big puffs hid the pool and the eyes), casting no shadow (the puffs' shadow drew a
            // hard grey disc on the floor)
            _fog = new GpuParticles3D { Name = "Fog", TopLevel = true, Amount = 18, Lifetime = 1.0, OneShot = false, Emitting = false, FixedFps = 60,
                VisibilityAabb = new Aabb(new Vector3(-4f, -2f, -4f), new Vector3(8f, 6f, 8f)) };
            var pm = new ParticleProcessMaterial
            {
                EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = FogRadius, Direction = Vector3.Up, Spread = 85f,
                InitialVelocityMin = 0.1f, InitialVelocityMax = 0.35f, Gravity = new Vector3(0f, 0.1f, 0f), ScaleMin = 0.8f, ScaleMax = 1.4f, LifetimeRandomness = 0.4f,
                AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -40f, AngularVelocityMax = 40f
            };
            Color lin = FogColor.SrgbToLinear(); lin.A = FogColor.A;                                    // the ramp reaches the particle shader raw (no sRGB decode): given in linear
            var ramp = new Gradient();
            ramp.SetColor(0, new Color(lin.R, lin.G, lin.B, 0f)); ramp.SetColor(1, new Color(lin.R, lin.G, lin.B, 0f));
            ramp.AddPoint(0.25f, lin); ramp.AddPoint(0.7f, lin);
            pm.ColorRamp = new GradientTexture1D { Gradient = ramp };
            _fog.ProcessMaterial = pm;
            var mat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
                VertexColorUseAsAlbedo = true, AlbedoTexture = FogTexture, CullMode = BaseMaterial3D.CullModeEnum.Disabled, NoDepthTest = false
            };
            _fog.DrawPass1 = new QuadMesh { Size = new Vector2(1.4f, 1.4f), Material = mat };
            _fog.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            AddChild(_fog);
        }
        if (_fog != null) { _fog.GlobalPosition = new Vector3(at.X, floorY + 0.15f, at.Z); _fog.Restart(); _fog.Emitting = true; }
        if (FogDisc)
        {
            if (_disc == null)
            {
                _discMat = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, AlbedoColor = FogDiscColor, AlbedoTexture = GlowTexture, CullMode = BaseMaterial3D.CullModeEnum.Disabled };
                _disc = new MeshInstance3D { Name = "FogPool", TopLevel = true, Mesh = new QuadMesh { Size = new Vector2(FogDiscRadius * 2f, FogDiscRadius * 2f), Orientation = PlaneMesh.OrientationEnum.Y }, MaterialOverride = _discMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                AddChild(_disc);
            }
            _disc.GlobalTransform = new Transform3D(Basis.Identity, new Vector3(at.X, floorY + 0.03f, at.Z)); _disc.Visible = true; DiscAlpha = 0f;
            _discMat.AlbedoColor = FogDiscColor with { A = 0f };
        }
        if (EyesGlow)
        {
            if (_eyes == null)
            {
                _eyeMat = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, AlbedoColor = EyeColor, AlbedoTexture = GlowTexture, CullMode = BaseMaterial3D.CullModeEnum.Disabled, RenderPriority = 10 };   // drawn after the mist: the glow shows through it
                _eyes = new Node3D { Name = "FogEyes", TopLevel = true };
                var quad = new QuadMesh { Size = EyeSize };
                _eyes.AddChild(new MeshInstance3D { Name = "L", Mesh = quad, MaterialOverride = _eyeMat, Position = new Vector3(-EyeGap * 0.5f, 0f, 0f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
                _eyes.AddChild(new MeshInstance3D { Name = "R", Mesh = quad, MaterialOverride = _eyeMat, Position = new Vector3(EyeGap * 0.5f, 0f, 0f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
                AddChild(_eyes);
            }
            _eyes.GlobalTransform = new Transform3D(Basis.Identity, new Vector3(at.X, floorY + EyeHeight, at.Z)); _eyes.Visible = false; EyesAlpha = 0f;
            _eyeMat.AlbedoColor = EyeColor with { A = 0f };
        }
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: a black spot at {at} (the floor {floorY:F2})");
    }
    /// <summary>179: the spot while the mist rolls -- the pool fading in over its first quarter second, the eyes coming on EyesDelay in (a fifth of a second), facing
    /// Mario (their quads' +Z at him) and pulsing.</summary>
    private void SpotTick()
    {
        if (_disc != null && _disc.Visible) { DiscAlpha = Mathf.Clamp(_fogT / 0.25f, 0f, 1f); _discMat.AlbedoColor = FogDiscColor with { A = FogDiscColor.A * DiscAlpha }; }
        if (_eyes == null || !EyesGlow) return;
        EyesAlpha = Mathf.Clamp((_fogT - EyesDelay) / 0.2f, 0f, 1f);
        _eyes.Visible = EyesAlpha > 0f;
        _eyeMat.AlbedoColor = EyeColor with { A = EyesAlpha };
        if (_mario == null || !IsInstanceValid(_mario)) _mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        Vector3 pos = _eyes.GlobalPosition;
        Vector3 to = _mario != null ? _mario.GlobalPosition - pos : Vector3.Back; to.Y = 0f;
        float yaw = to.LengthSquared() > 1e-4f ? MathF.Atan2(to.X, to.Z) : 0f;
        float pulse = 1f + 0.08f * MathF.Sin(_fogT * MathF.Tau * 5f);
        _eyes.GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw).Scaled(Vector3.One * pulse), pos);
        EyesOffMarioDeg = to.LengthSquared() > 1e-4f ? Mathf.RadToDeg(MathF.Acos(Mathf.Clamp(_eyes.GlobalBasis.Z.Normalized().Dot(to.Normalized()), -1f, 1f))) : 180f;
    }
    /// <summary>179: the Boo is coming up -- the eyes go out over EyesFadeSeconds, the pool over the Boo's rise.</summary>
    private void FadeTick(float dt)
    {
        _fadeT += dt;
        if (_eyes != null && _eyes.Visible) { EyesAlpha = EyesFadeSeconds > 0f ? Mathf.Clamp(1f - _fadeT / EyesFadeSeconds, 0f, 1f) : 0f; _eyeMat.AlbedoColor = EyeColor with { A = EyesAlpha }; if (EyesAlpha <= 0f) _eyes.Visible = false; }
        if (_disc != null && _disc.Visible) { DiscAlpha = Mathf.Clamp(1f - _fadeT / Mathf.Max(0.05f, _riseSeconds), 0f, 1f); _discMat.AlbedoColor = FogDiscColor with { A = FogDiscColor.A * DiscAlpha }; if (DiscAlpha <= 0f) _disc.Visible = false; }
        if ((_eyes == null || !_eyes.Visible) && (_disc == null || !_disc.Visible)) _fading = false;
    }
    private void StopFog()
    {
        _fogging = false; _fading = false; if (_fog != null) _fog.Emitting = false;
        if (_eyes != null) { _eyes.Visible = false; EyesAlpha = 0f; }
        if (_disc != null) { _disc.Visible = false; DiscAlpha = 0f; }
    }

    private SmsBombBoo SpawnBoo(Vector3 at)
    {
        if (BombBooScene == null) { GD.PushWarning($"[SMS bomb supply] {GetPath()}: no BombBooScene (assets/Sms/Rematch/BombBoo.tscn)"); return null; }
        var boo = BombBooScene.Instantiate<SmsBombBoo>();
        boo.Name = $"BombBoo{++SpawnCount}";
        if (DebugPrint) boo.DebugPrint = true;
        GetParent().AddChild(boo);
        boo.GlobalPosition = at;
        if (DebugPrint) GD.Print($"[SMS bomb supply] {Name}: {boo.Name} out of the spot at {at} ({OutNow} out)");
        EmitSignal(SignalName.Spawned, boo);
        return boo;
    }
}
