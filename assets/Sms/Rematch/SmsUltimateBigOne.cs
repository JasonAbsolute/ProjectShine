using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 313: THE BIG ONE -- an ultimate (<see cref="SmsUltimate"/>). The three King Boos gather about the arena's middle and BLOW UP ONE GIANT BOMB
/// BOO between them; full, it drops and blasts the whole floor but the rim.
/// The beats (King Boo's knobs, "The ULTIMATE (313): the BIG ONE"):
///   0  the GATHER (BigOneGatherSeconds): they laugh together, all three crowns flaring (UltimateCrownColor); they vanish and come in at three spots
///      BigOneRingRadius from the middle, a third of a turn apart, facing it -- one across the middle from Mario, the others off to his left and his
///      right (none comes in over his head); the real one at any of the three. A Bomb Boo comes up out of the floor at the middle in its black smoke
///      and floats up to hang between them (BigOneHangHeight). A red disc on the floor shows the blast's reach.
///   1  the PUFFS (BigOnePuffs of BigOnePuffSeconds): each puff they fill (the breath's own clip, start .. "blow"), blow ("blow" .. "spent": a stream of
///      mist from each mouth into the Boo -- it swells a size, BigOneSizes) and gather themselves ("spent" .. the end). Its fuse blinks red, quicker
///      each puff. Through the puffs every one of them can be hit by a swung Bomb Boo: the REAL one hit, the Boo FIZZLES and the ultimate is over (he
///      takes the hit as ever); a fake hit laughs it off where it hangs and goes back to blowing.
///   2  the HELD BEAT (BigOneHoldSeconds): full -- it flashes solid red and shakes; they rear back laughing.
///   3  the DROP: it falls on the middle and BLASTS. Mario anywhere on the stone is hit, but within BigOneSafeRim of its edge.
///   4  AFTER (BigOneAfterSeconds): they laugh; then everyone is back in his wait where he hangs.
/// If no Bomb Boo is out or forming as it begins, the supply is asked for one at once (BigOneAskForBoo): there is always one to stop it with.
/// </summary>
public partial class SmsUltimateBigOne : SmsUltimate
{
    public override string KindName => "BigOne";
    /// <summary>For the drives: the big Boo (while it lives); its size now (x a Boo's own); the puff under way (0.., -1 none) and its part (0 they fill,
    /// 1 they blow, 2 they gather themselves); the puffs blown; whether it has been let go, has blasted, whether the blast got Mario, whether it fizzled;
    /// the blast's reach on the floor; where each of them hangs; which of the spots is the real one's; the mark; the streams running now.</summary>
    public SmsBombBoo Boo => _boo != null && IsInstanceValid(_boo) ? _boo : null;
    public float SizeNow => _size;
    public int PuffNow => Stage == 1 ? _puff : -1;
    public int PuffPart => Stage == 1 ? _part : -1;
    public int PuffsBlown { get; private set; }
    public bool Dropped { get; private set; }
    public bool Blasted { get; private set; }
    public bool BlastHitMario { get; private set; }
    public bool Fizzled { get; private set; }
    public float BlastRadius { get; private set; }
    public Vector3 HangPoint => _hang;
    public int SpotCount => _spots.Count;
    public Vector3 SpotOf(int i) => i >= 0 && i < _spots.Count ? _spots[i] : Vector3.Zero;
    public int RealSlot { get; private set; }
    public SmsFloorMark Mark => _mark != null && IsInstanceValid(_mark) ? _mark : null;
    public int StreamsOn { get { int n = 0; foreach (var s in _streams) if (s != null && IsInstanceValid(s) && s.Emitting) n++; return n; } }
    public bool AskedForBoo { get; private set; }

    /// <summary>The blow's sound: the freeze breath's own (Jaysonn's Freezzard blow), on the real one's voice.</summary>
    private const string BlowSe = "BREATH_BLOW";
    private SmsBombBoo _boo; private SmsFloorMark _mark;
    private readonly List<Vector3> _spots = new();
    private readonly List<GpuParticles3D> _streams = new();
    private Vector3 _hang;
    private float _size = 1f, _sizeFrom = 1f, _sizeTo = 1f, _fill, _blow, _rest;
    private int _puff = -1, _part = -1;
    private bool _poofedOut, _cameIn, _rose;

    private float SizeAfter(int puff)
    {
        var sizes = Boss.BigOneSizes;
        if (sizes == null || sizes.Length == 0) return 1f + 2f * (puff + 1);
        return Mathf.Max(1f, sizes[Mathf.Min(puff, sizes.Length - 1)]);
    }

    protected override void OnBegin()
    {
        int n = _all.Count;
        // the spots: about the middle, a third of a turn apart, at his hover -- one on the FAR side of the middle from Mario, so the two others stand off to
        // his left and right (14 m from him at the least, wherever he is) and none of them comes in over his head, between him and the Boo (two of him:
        // one to each side); who hangs where is drawn afresh
        Vector3 away = _centre - _mario.GlobalPosition; away.Y = 0f;
        float a0 = away.LengthSquared() > 1f ? MathF.Atan2(away.X, away.Z) : (float)(_rng.NextDouble() * Math.Tau);
        if (n == 2) a0 += MathF.PI * 0.5f;
        float ring = Mathf.Clamp(Boss.BigOneRingRadius, 8f, Mathf.Max(8f, _stoneR - 3f));
        for (int i = 0; i < n; i++)
        {
            float a = a0 + i * MathF.Tau / n;
            _spots.Add(new Vector3(_centre.X + MathF.Sin(a) * ring, _floorY + _hover, _centre.Z + MathF.Cos(a) * ring));
        }
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (_spots[i], _spots[j]) = (_spots[j], _spots[i]); }      // (the list is in everyone's order: the real one's is _spots[0])
        RealSlot = 0;
        _hang = new Vector3(_centre.X, _floorY + Mathf.Max(2f, Boss.BigOneHangHeight), _centre.Z);
        BlastRadius = Mathf.Max(3f, _stoneR - Mathf.Max(0f, Boss.BigOneSafeRim));
        // the puff's three parts, in the breath clip's own shares (0.7 s to fill, 1.6 s to blow, 0.3 s after, of 2.6)
        float puff = Mathf.Max(1.5f, Boss.BigOnePuffSeconds);
        _fill = puff * (0.7f / 2.6f); _blow = puff * (1.6f / 2.6f); _rest = puff - _fill - _blow;
        // the Boo: one of the supply's kind, taken as it is made (it is not one of the supply's), under the floor at the middle till it rises
        SmsBombBooSpawner supply = null;
        foreach (Node node in FxParent.FindChildren("*", "", true, false)) if (node is SmsBombBooSpawner s) { supply = s; break; }
        PackedScene scene = supply?.BombBooScene ?? (ResourceLoader.Exists("res://assets/Sms/Rematch/BombBoo.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/BombBoo.tscn") : null);
        if (scene != null)
        {
            _boo = scene.Instantiate<SmsBombBoo>();
            _boo.Name = "BigOneBoo"; if (Debug) _boo.DebugPrint = true;
            (supply?.GetParent() ?? FxParent).AddChild(_boo);
            if (!_boo.BigBegin(_centre + Vector3.Down * 2.5f)) { _boo.QueueFree(); _boo = null; }
            else { _boo.Visible = false; _boo.Blasted += OnBlasted; }
        }
        if (_boo == null) GD.PushWarning($"[SMS ultimate] {Name}: no Bomb Boo scene -- the big one runs with nothing to blow up");
        if (Boss.BigOneAskForBoo && supply != null) AskedForBoo = supply.SpawnSoon(0.3f);
        // the mark: the blast's reach, from now
        _mark = SmsFloorMark.Disc(FxParent, _centre, BlastRadius, Boss.BigOneMarkColor, "BigOneMark");
        _mark.Param("fill", 0.22f); _mark.Param("edge", 1.0f); _mark.Param("edge_m", 0.8f);
        // the chorus, the crowns
        Chorus();
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the BIG ONE -- {n} spot(s) {ring:F1} m from the middle (the real one's {_spots[0]}); the Boo hangs at {_hang}; the blast reaches {BlastRadius:F1} m (the stone {_stoneR:F1} m: {Boss.BigOneSafeRim:F1} m of rim is safe); {Boss.BigOnePuffs} puff(s) of {puff:F1} s (fill {_fill:F2}, blow {_blow:F2}, after {_rest:F2}); asked the supply for a Boo: {AskedForBoo}");
    }

    private float YawToMiddle(Vector3 from) => MathF.Atan2(_centre.X - from.X, _centre.Z - from.Z);

    protected override void Tick(float dt)
    {
        float t = StageTime;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: PuffsTick(t, dt); break;
            case 2: HoldTick(t); break;
            case 3: if (Blasted || Boo == null) NextStage(4); else if (t > 4f) { if (Debug) GD.Print($"[SMS ultimate] {Name}: the big one never landed -- on"); NextStage(4); } break;
            case 4: if (t >= Mathf.Max(0.2f, Boss.BigOneAfterSeconds)) Finish(); break;
        }
        MarkTick();
        StreamsTick();
    }

    // ---- 0: the gather ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.8f, Boss.BigOneGatherSeconds);
        float tOut = 0.35f * g, tGone = 0.55f * g, tIn = 0.80f * g;
        // the crowns' flare dies down as they go
        float flare = 1.6f * (1f - Ease(t, 0f, tGone));
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.UltimateCrownColor, flare); }
        }
        else
        {
            if (!_poofedOut)
            {
                _poofedOut = true;
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    b.UltPoofOut();                                                             // the poof where he was ...
                    b.UltPlace(_spots[i], YawToMiddle(_spots[i])); b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f);
                    b.UltPoofIn();                                                              // ... the flash and the poof where he comes in
                }
            }
            float k = Ease(t, tGone, tIn);
            foreach (var b in _all) if (InIt(b)) b.UltFade(k);
            _cameIn = k >= 1f;
        }
        // the Boo up out of the floor at the middle, from a quarter of the way in
        if (Boo != null)
        {
            float tUp = 0.25f * g;
            if (t >= tUp && !_rose) { _rose = true; _boo.Visible = true; _boo.BigRiseSmoke(_centre + Vector3.Up * 0.05f, 1.6f); }
            float k = Ease(t, tUp, g);
            _boo.BigPlace(new Vector3(_hang.X, Mathf.Lerp(_floorY - 1.3f, _hang.Y, k), _hang.Z), 1f, 0f);
        }
        _mark?.Alpha(Ease(t, 0f, g * 0.6f));
        if (t >= g) BeginPuff(0);
    }

    // ---- 1: the puffs ----
    private void BeginPuff(int puff)
    {
        if (Stage != 1) NextStage(1);
        _puff = puff; _part = 0; _puffT = 0f;
        _sizeFrom = _size; _sizeTo = SizeAfter(puff);
        foreach (var b in _all) if (InIt(b)) { b.UltHittable(true); b.UltGlow(Boss.UltimateCrownColor, 0f); PuffClip(b); }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: puff {puff + 1} of {Boss.BigOnePuffs} -- they fill ({_fill:F2} s), then blow it from {_sizeFrom:F1} to {_sizeTo:F1} x a Boo's size");
    }
    private float _puffT;
    /// <summary>The breath's own clip by its markers, from wherever the puff has got to (a fake back from a mock joins in mid-puff).</summary>
    private void PuffClip(SmsKingBooRematch b)
    {
        // (each marker is passed THROUGH: "blow" lies in the middle of his lunge -- held on it a frame, as a stretch's end is, the lunge stalls: run g's
        // trace had his tongue's end still for one frame of a 25 m/s thrust)
        string clip = Boss.BreathOwnClip; bool own;
        if (_puffT < _fill) own = b.UltStretch(clip, "", "blow", _fill - _puffT, through: true);
        else if (_puffT < _fill + _blow) own = b.UltStretch(clip, "blow", "spent", _fill + _blow - _puffT, through: true);
        else own = b.UltStretch(clip, "spent", "", Mathf.Max(0.05f, _fill + _blow + _rest - _puffT));
        if (!own) b.UltClip(Boss.BreathClip);                                                   // (no clip of his own for it: the old spit)
    }
    private void PuffsTick(float t, float dt)
    {
        _puffT += dt;
        int part = _puffT < _fill ? 0 : _puffT < _fill + _blow ? 1 : 2;
        if (part != _part)
        {
            _part = part;
            foreach (var b in _all) if (InIt(b)) PuffClip(b);
            if (part == 1)
            {
                Boss.UltSound(BlowSe, -4f);
                SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.15f);
            }
            if (part == 2) PuffsBlown++;
        }
        // its size: through the blow, a balloon's -- quick, a little over, and back (an ease out with a hair of overshoot); a slow breathing between
        if (part == 0) _size = _sizeFrom * (1f + 0.015f * MathF.Sin(Time * MathF.Tau * 2f));
        else if (part == 1)
        {
            float u = Mathf.Clamp((_puffT - _fill) / Mathf.Max(0.05f, _blow), 0f, 1f), v = u - 1f;
            float e = 1f + 2.2f * v * v * v + 1.2f * v * v;
            _size = _sizeFrom + (_sizeTo - _sizeFrom) * e;
        }
        else _size = _sizeTo * (1f + 0.015f * MathF.Sin(Time * MathF.Tau * 2f));
        float done = (_puff + Mathf.Clamp(_puffT / (_fill + _blow + _rest), 0f, 1f)) / Mathf.Max(1, Boss.BigOnePuffs);
        Boo?.BigPlace(_hang, _size, Mathf.Lerp(0.12f, 0.92f, done));
        if (_puffT >= _fill + _blow + _rest)
        {
            _size = _sizeTo;
            if (_puff + 1 < Mathf.Max(1, Boss.BigOnePuffs)) BeginPuff(_puff + 1);
            else BeginHold();
        }
    }

    // ---- 2: the held beat ----
    private void BeginHold()
    {
        NextStage(2);
        foreach (var b in _all) if (Live(b)) b.UltHittable(false);
        Boss.UltSoundStop(BlowSe);                                                              // (the blowing is over: its sound runs 3.4 s by itself)
        Chorus();
        if (Debug) GD.Print($"[SMS ultimate] {Name}: FULL ({_size:F1} x a Boo's size) -- held {Boss.BigOneHoldSeconds:F1} s, then the drop");
    }
    private void HoldTick(float t)
    {
        float h = Mathf.Max(0.1f, Boss.BigOneHoldSeconds);
        Boo?.BigPlace(_hang, _size * (1f + 0.03f * MathF.Sin(t * MathF.Tau * 9f)), 1f, 0.16f * Mathf.Clamp(t / h, 0f, 1f));
        if (t < h) return;
        NextStage(3); Dropped = true;
        if (Boo != null) _boo.BigDrop(_floorY, BlastRadius, Mathf.Max(1f, Boss.BigOneBlastHeight), Mathf.Max(1f, Boss.BigOneFxScale));
        if (Debug) GD.Print($"[SMS ultimate] {Name}: LET GO -- the blast will reach {BlastRadius:F1} m");
    }

    // ---- 3: the blast (the Boo's own Detonate: the puff, the explosion, the ring, Mario's hit) ----
    private void OnBlasted(bool hitMario)
    {
        Blasted = true; BlastHitMario = hitMario; if (hitMario) MarioHits++;
        if (!Running) return;
        // the blast's own ring runs to its edge; two more behind it, and the dust
        var parent = FxParent;
        Color c = Boss.BigOneMarkColor;
        SmsSmashFx.Ring(parent, _centre + Vector3.Up * 0.12f, 1f, BlastRadius * 0.85f, 0.55f, new Color(1f, 0.85f, 0.5f, 0.9f));
        SmsSmashFx.Ring(parent, _centre + Vector3.Up * 0.14f, 0.5f, BlastRadius * 0.6f, 0.8f, new Color(c.R, c.G, c.B, 0.8f));
        SmsSmashFx.Smoke(parent, _centre + Vector3.Up * 0.5f, BlastRadius * 0.45f, 36, new Color(0.12f, 0.1f, 0.1f, 0.85f));
        if (_mark != null && IsInstanceValid(_mark)) { _mark.Alpha(1.8f); _mark.FadeOut(0.5f); _mark = null; }
        Chorus();
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the BLAST at {Time:F2} s -- Mario {(hitMario ? "HIT" : $"clear ({Flat(_mario.GlobalPosition, _centre):F1} m from the middle; it reached {BlastRadius:F1})")}");
    }

    // ---- the mark and the streams, every frame ----
    private void MarkTick()
    {
        if (_mark == null || !IsInstanceValid(_mark) || _mark.Fading) return;
        if (Stage == 0) { _mark.Pulse(0f); return; }
        float done = Stage == 1 ? (_puff + Mathf.Clamp(_puffT / (_fill + _blow + _rest), 0f, 1f)) / Mathf.Max(1, Boss.BigOnePuffs) : 1f;
        _mark.Alpha(1f);
        _mark.Pulse(Mathf.Lerp(0.15f, 0.9f, done) * (0.5f + 0.5f * MathF.Sin(Time * MathF.Tau * Mathf.Lerp(1.5f, 6f, done))));
    }
    /// <summary>A stream of mist from each mouth into the Boo, while they blow: the puffs leave the mouth and are gone as they reach its skin.</summary>
    private void StreamsTick()
    {
        bool blowing = Stage == 1 && _part == 1 && Boo != null;
        while (_streams.Count < _all.Count) _streams.Add(null);
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i]; bool on = blowing && InIt(b);
            var p = _streams[i];
            if (on && (p == null || !IsInstanceValid(p))) { p = MakeStream(); _streams[i] = p; }
            if (p == null || !IsInstanceValid(p)) continue;
            if (on)
            {
                Vector3 mouth = b.MouthPoint, to = _boo.GlobalPosition - mouth;
                float reach = Mathf.Max(1f, to.Length() - _boo.BodyReach * _size * 0.85f);
                Vector3 dir = to.LengthSquared() > 1e-4f ? to.Normalized() : Vector3.Forward;
                p.GlobalPosition = mouth + dir * 1.2f;
                if (p.ProcessMaterial is ParticleProcessMaterial pm)
                {
                    float life = (float)p.Lifetime;
                    pm.Direction = dir; pm.InitialVelocityMin = reach / life * 0.9f; pm.InitialVelocityMax = reach / life * 1.05f;
                }
            }
            if (p.Emitting != on) p.Emitting = on;
        }
    }
    private GpuParticles3D MakeStream()
    {
        Color col = Boss.SplitMistColor;
        var scale = new Curve { MinValue = 0f, MaxValue = 8f }; scale.AddPoint(new Vector2(0f, 1.4f)); scale.AddPoint(new Vector2(1f, 4.2f));
        var fade = new Gradient { Offsets = new float[] { 0f, 0.1f, 0.7f, 1f }, Colors = new Color[] { new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.7f), new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f) } };
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = 0.7f, Direction = Vector3.Forward, Spread = 5f,
            InitialVelocityMin = 10f, InitialVelocityMax = 12f, Gravity = Vector3.Zero,
            ScaleMin = 0.8f, ScaleMax = 1.4f, ScaleCurve = new CurveTexture { Curve = scale }, AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -60f, AngularVelocityMax = 60f,
            Color = new Color(col.R, col.G, col.B, 1f), ColorRamp = new GradientTexture1D { Gradient = fade }
        };
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Mix, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, AlbedoTexture = SmsFireballs.Tex("kemuball3_raw"), DisableReceiveShadows = true };
        var p = new GpuParticles3D { Name = "BigOneStream", TopLevel = true, Amount = 56, Lifetime = 0.5, OneShot = false, Emitting = false, LocalCoords = false, FixedFps = 60, Interpolate = true, DrawOrder = GpuParticles3D.DrawOrderEnum.ViewDepth, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = Vector2.One, Material = mat }, VisibilityAabb = new Aabb(new Vector3(-30f, -15f, -30f), new Vector3(60f, 30f, 60f)), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        FxParent.AddChild(p);
        return p;
    }

    /// <summary>A fake hit through the puffs has laughed it off: back to its spot and into the puff where it has got to.</summary>
    public override void Rejoin(SmsKingBooRematch fake)
    {
        int i = _all.IndexOf(fake); if (i < 0 || !Running) return;
        fake.UltPlace(_spots[i], YawToMiddle(_spots[i]));
        fake.UltHittable(Stage == 1);
        if (Stage == 1) PuffClip(fake);
        else if (Stage >= 2) fake.UltLaugh(1f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage})");
    }

    protected override void OnOver(bool aborted)
    {
        // the streams: off, and gone once their last puffs have died
        foreach (var p in _streams) if (p != null && IsInstanceValid(p)) { p.Emitting = false; var gone = p; gone.GetTree().CreateTimer(1.0).Timeout += () => { if (IsInstanceValid(gone)) gone.QueueFree(); }; }
        _streams.Clear();
        if (_mark != null && IsInstanceValid(_mark)) { _mark.FadeOut(0.4f); _mark = null; }
        if (aborted && Boss != null && IsInstanceValid(Boss)) Boss.UltSoundStop(BlowSe);
        if (Boo != null)
        {
            _boo.Blasted -= OnBlasted;
            if (aborted && !Blasted) { _boo.BigFizzle(0.8f); Fizzled = true; }                   // called off (the real one was hit): the air goes out of it
        }
    }
}
