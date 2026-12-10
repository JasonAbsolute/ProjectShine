using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 313, redone in 316: THE BIG ONE -- an ultimate (<see cref="SmsUltimate"/>). The King Boos gather about the arena's middle and FEED ONE BOMB
/// BOO between them: one after another each spits a Bomb Boo into it, and it swells a size with every one it swallows; full, it drops and blasts the
/// whole floor but the rim.
/// (316, Jaysonn: "for the bomb one we need to make it much faster and we need to use a different effect rather then the blowing attack"; of the forms
/// put to him, "Go with feed it". 313 had them BLOW it up -- the freeze breath's own clip, mist and sound, three puffs of 2.6 s: ten seconds to the
/// blast. Fed, it is under four, and nothing of the breath is in it.)
/// The beats (King Boo's knobs, "The ULTIMATE (313, 316): the BIG ONE"):
///   0  the GATHER (BigOneGatherSeconds): they laugh together, every crown flaring (UltimateCrownColor); they vanish and come in at spots
///      BigOneRingRadius from the middle, as much of a turn apart as there are of them, facing it -- one across the middle from Mario, the others off
///      to his left and his right (none comes in over his head); the real one at any of them. A Bomb Boo comes up out of the floor at the middle in
///      its black smoke and floats up to hang between them (BigOneHangHeight). A red disc on the floor shows the blast's reach.
///   1  the FEEDS (BigOneFeeds): one after another, the real one first, each rears back (BigOneOwnClip, its start .. "spit", over BigOneSpitSeconds
///      -- the first begins his as they come in, so that his Boo leaves his mouth BigOneFeedTell after the gather) and SPITS a Bomb Boo into the
///      big one -- BigOneFeedGap from one spit to the next, each BigOneFeedFlight in the air, tumbling, black smoke behind it. As it goes in (a puff of black smoke, its burst's sound) the big one SWELLS a size (BigOneSizes, over BigOneSwellSeconds: quick, a
///      little over, and back) and its fuse blinks red quicker. Through the feeds every one of them can be hit by a swung Bomb Boo: the REAL one
///      hit, the big one FIZZLES and the ultimate is over (he takes the hit as ever); a fake hit laughs it off where it hangs -- the real one spits
///      its share -- and comes back in.
///   2  the HELD BEAT (BigOneHoldSeconds): full -- it flashes solid red and shakes.
///   3  the DROP: it falls on the middle and BLASTS. Mario anywhere on the stone is hit, but within BigOneSafeRim of its edge.
///   4  AFTER (BigOneAfterSeconds): they laugh; then everyone is back in his wait where he hangs.
/// With BigOneAskForBoo on, if no Bomb Boo is out or forming as it begins the supply is asked for one at once, so there is always one to stop it
/// with. 328: that knob is OFF by default -- no Bomb Boo comes up during a special -- so it is stopped only with a Boo that was already out.
/// </summary>
public partial class SmsUltimateBigOne : SmsUltimate
{
    public override string KindName => "BigOne";
    /// <summary>For the drives: the big Boo (while it lives); its size now (x a Boo's own) and whether it is swelling; the feeds -- how many there are
    /// to be, how many have been spat, how many have gone in, the one in the air (-1 none), and of each: its Boo (while it lives), who spat it, the
    /// second of the ultimate it left his mouth and went in (-1 not yet), where it left from and where it went in; whether the big one has been let
    /// go, has blasted, whether the blast got Mario, whether it fizzled; the blast's reach on the floor; where each of them hangs; which of the
    /// spots is the real one's; the mark.</summary>
    public SmsBombBoo Boo => _boo != null && IsInstanceValid(_boo) ? _boo : null;
    public float SizeNow => _size;
    public bool Swelling => _swellT >= 0f;
    public int FeedCount => _feeds.Count;
    public int FeedsSpat { get; private set; }
    public int FeedsIn { get; private set; }
    public int FeedNow { get { for (int i = 0; i < _feeds.Count; i++) if (_feeds[i].Spat && !_feeds[i].In) return i; return -1; } }
    public SmsBombBoo FeedBoo(int i) => i >= 0 && i < _feeds.Count && _feeds[i].Boo != null && IsInstanceValid(_feeds[i].Boo) ? _feeds[i].Boo : null;
    public SmsKingBooRematch FeedBy(int i) => i >= 0 && i < _feeds.Count ? _feeds[i].By : null;
    public float FeedSpatAt(int i) => i >= 0 && i < _feeds.Count ? _feeds[i].SpatAt : -1f;
    public float FeedInAt(int i) => i >= 0 && i < _feeds.Count ? _feeds[i].InAt : -1f;
    public Vector3 FeedFrom(int i) => i >= 0 && i < _feeds.Count ? _feeds[i].From : Vector3.Zero;
    public Vector3 FeedTo(int i) => i >= 0 && i < _feeds.Count ? _feeds[i].To : Vector3.Zero;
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
    public bool AskedForBoo { get; private set; }

    /// <summary>One Boo the big one is fed: who spits it (his place in everyone's list), stage 1's second his tell for it begins and the second it
    /// leaves his mouth; whether it is his first (the clip's start .. "spit"; a later one of his: "spit" .. "again") and his last (the clip's "last" ..
    /// its end after it); the Boo (made hidden through the gather), its smoke, who spat it in the end, and its flight.</summary>
    private sealed class Feed
    {
        public int Who; public float TellAt, Leaves; public bool First, Last;
        public SmsBombBoo Boo; public GpuParticles3D Trail; public SmsKingBooRematch By;
        public Vector3 From, To; public float T, Tumble, SpatAt = -1f, InAt = -1f;
        public bool Told, Spat, In;
    }
    /// <summary>A fed Boo's size in the air (x a Boo's own; it shrinks as it goes in), how far its path bows up at its middle, and its tumble.</summary>
    private const float FeedSize = 1.3f, FeedArc = 0.9f, FeedTumbleDegPerSec = 620f;
    private const string WaitClip = "btelesa_wait";
    private SmsBombBoo _boo; private SmsFloorMark _mark; private PackedScene _scene; private Node _booParent;
    private readonly List<Vector3> _spots = new();
    private readonly List<Feed> _feeds = new();
    private readonly List<float> _toWait = new();
    private Vector3 _hang;
    private float _size = 1f, _sizeFrom = 1f, _sizeTo = 1f, _swellT = -1f, _tell, _gap, _flight, _swell, _feedsLen;
    private bool _poofedOut, _cameIn, _rose;

    /// <summary>Its size once a feed is in: BigOneSizes, one a feed -- or, where there are not as many sizes as feeds (317: the duo's four), even
    /// steps from the size it came up at to the last of them.</summary>
    private float SizeAfter(int feed)
    {
        var sizes = Boss.BigOneSizes; int feeds = _feeds.Count;
        if (sizes == null || sizes.Length == 0) return 1f + 2f * (feed + 1);
        if (sizes.Length == feeds) return Mathf.Max(1f, sizes[Mathf.Min(feed, sizes.Length - 1)]);
        float start = Mathf.Max(0.5f, Boss.BigOneStartSize), full = Mathf.Max(start, sizes[^1]);
        return Mathf.Lerp(start, full, Mathf.Clamp((feed + 1f) / Mathf.Max(1, feeds), 0f, 1f));
    }

    protected override void OnBegin()
    {
        int n = _all.Count;
        // the spots: at his hover, in an arc ACROSS THE MIDDLE FROM MARIO, BigOneSpread degrees from one to the next (316: side by side, all of them
        // facing him over the Boo, so every mouth is in the picture and the Boos they spit fly toward it -- 313 had them an even ring about the
        // middle, and the fight's camera saw two of the three from behind; the knob set to a third of a turn or more is that ring again). None
        // comes in over his head, between him and the Boo; who hangs where is drawn afresh
        Vector3 away = _centre - _mario.GlobalPosition; away.Y = 0f;
        float a0 = away.LengthSquared() > 1f ? MathF.Atan2(away.X, away.Z) : (float)(_rng.NextDouble() * Math.Tau);
        float apart = Mathf.Min(Mathf.DegToRad(Mathf.Max(20f, Boss.BigOneSpread)), MathF.Tau / Mathf.Max(1, n));
        float ring = Mathf.Clamp(Boss.BigOneRingRadius, 8f, Mathf.Max(8f, _stoneR - 3f));
        for (int i = 0; i < n; i++)
        {
            float a = a0 + (i - (n - 1) * 0.5f) * apart;
            _spots.Add(new Vector3(_centre.X + MathF.Sin(a) * ring, _floorY + _hover, _centre.Z + MathF.Cos(a) * ring));
            _toWait.Add(-1f);
        }
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (_spots[i], _spots[j]) = (_spots[j], _spots[i]); }      // (the list is in everyone's order: the real one's is _spots[0])
        RealSlot = 0;
        _hang = new Vector3(_centre.X, _floorY + Mathf.Max(2f, Boss.BigOneHangHeight), _centre.Z);
        BlastRadius = Mathf.Max(3f, _stoneR - Mathf.Max(0f, Boss.BigOneSafeRim));
        _size = _sizeFrom = _sizeTo = Mathf.Max(0.5f, Boss.BigOneStartSize);
        // the feeds: the real one first, then each fake in turn, round again if there are more feeds than there are of them
        _tell = Mathf.Max(0.05f, Boss.BigOneFeedTell); _gap = Mathf.Max(0.1f, Boss.BigOneFeedGap); _flight = Mathf.Max(0.1f, Boss.BigOneFeedFlight); _swell = Mathf.Max(0.05f, Boss.BigOneSwellSeconds);
        // (his rearing back and thrust take BigOneSpitSeconds -- 0.8 s, a touch slower than the clip's own 0.7: each begins that long before his
        // spit, the first one's while they are still coming in at their spots, so the first Boo leaves a mouth BigOneFeedTell after the gather)
        float spit = Mathf.Max(0.2f, Boss.BigOneSpitSeconds);
        int feeds = Mathf.Max(1, Boss.BigOneFeeds);
        var lastOf = new int[n]; for (int i = 0; i < n; i++) lastOf[i] = -1;
        for (int k = 0; k < feeds; k++)
        {
            int who = k % n, before = lastOf[who]; float leaves = _tell + k * _gap;
            if (before >= 0) _feeds[before].Last = false;
            _feeds.Add(new Feed { Who = who, Leaves = leaves, First = before < 0, Last = true, TellAt = before < 0 ? leaves - spit : _feeds[before].Leaves });
            lastOf[who] = k;
        }
        _feedsLen = _tell + (feeds - 1) * _gap + _flight + _swell;
        // the Boos: of the supply's kind, taken as they are made (none is one of the supply's). The big one now, under the floor at the middle till it
        // rises; the ones it is fed one at a time through the gather (FeedBoosTick), hidden till they are spat
        SmsBombBooSpawner supply = null;
        foreach (Node node in FxParent.FindChildren("*", "", true, false)) if (node is SmsBombBooSpawner s) { supply = s; break; }
        _scene = supply?.BombBooScene ?? (ResourceLoader.Exists("res://assets/Sms/Rematch/BombBoo.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/BombBoo.tscn") : null);
        _booParent = supply?.GetParent() ?? FxParent;
        _boo = MakeBoo("BigOneBoo");
        if (_boo != null) _boo.Blasted += OnBlasted;
        else GD.PushWarning($"[SMS ultimate] {Name}: no Bomb Boo scene -- the big one runs with nothing to feed");
        if (Boss.BigOneAskForBoo && supply != null) AskedForBoo = supply.SpawnSoon(0.3f, evenInSpecial: true);       // (328: the knob is the one exception to the supply's hold through a special)
        // the mark: the blast's reach, from now
        _mark = SmsFloorMark.Disc(FxParent, _centre, BlastRadius, Boss.BigOneMarkColor, "BigOneMark");
        _mark.Param("fill", 0.22f); _mark.Param("edge", 1.0f); _mark.Param("edge_m", 0.8f);
        // the chorus (heard; the laugh's own clip is not played -- they are gone in half a second, and each is given the spit's clip as he comes in:
        // cross-faded into it out of the laugh, his tongue is whipped about), the crowns
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the BIG ONE -- {n} spot(s) {ring:F1} m from the middle (the real one's {_spots[0]}); the Boo hangs at {_hang}; the blast reaches {BlastRadius:F1} m (the stone {_stoneR:F1} m: {Boss.BigOneSafeRim:F1} m of rim is safe); {feeds} feed(s): a tell of {_tell:F2} s, {_gap:F2} s apart, {_flight:F2} s in the air, the swell {_swell:F2} s ({_feedsLen:F2} s in all); asked the supply for a Boo: {AskedForBoo}");
    }
    /// <summary>One Bomb Boo of the ultimate's own (the big one, or one it is fed): made under the floor at the middle, hidden, doing nothing of its own.</summary>
    private SmsBombBoo MakeBoo(string name)
    {
        if (_scene == null || _booParent == null || !IsInstanceValid(_booParent)) return null;
        var boo = _scene.Instantiate<SmsBombBoo>();
        boo.Name = name; if (Debug) boo.DebugPrint = true;
        _booParent.AddChild(boo);
        if (!boo.BigBegin(_centre + Vector3.Down * 2.5f)) { boo.QueueFree(); return null; }
        boo.Visible = false;
        return boo;
    }

    private float YawToMiddle(Vector3 from) => MathF.Atan2(_centre.X - from.X, _centre.Z - from.Z);

    protected override void Tick(float dt)
    {
        float t = StageTime;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: FeedsTick(t, dt); break;
            case 2: HoldTick(t); break;
            case 3: if (Blasted || Boo == null) NextStage(4); else if (t > 4f) { if (Debug) GD.Print($"[SMS ultimate] {Name}: the big one never landed -- on"); NextStage(4); } break;
            case 4: if (t >= Mathf.Max(0.2f, Boss.BigOneAfterSeconds * Pace)) Finish(); break;
        }
        MarkTick();
        // a spitter whose clip has run to its end: his wait's clip (he is never left frozen in the clip's last frame)
        for (int i = 0; i < _toWait.Count; i++)
        {
            if (_toWait[i] < 0f || Time < _toWait[i]) continue;
            _toWait[i] = -1f;
            var b = _all[i];
            if (InIt(b) && b.ClipNow.EndsWith("/" + Boss.BigOneOwnClip)) b.UltClip(WaitClip);
        }
    }

    // ---- 0: the gather ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.8f, Boss.BigOneGatherSeconds * Pace);                  // (317: the duo's gather and after are brisker, DuoPace of them)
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
            _boo.BigPlace(new Vector3(_hang.X, Mathf.Lerp(_floorY - 1.3f * _size, _hang.Y, k), _hang.Z), _size, 0f);
        }
        // the Boos it is to be fed: one made every tenth of a second (no frame makes more than one)
        for (int k = 0; k < _feeds.Count; k++)
            if (_feeds[k].Boo == null && t >= 0.12f + 0.1f * k) { _feeds[k].Boo = MakeBoo($"BigOneFeed{k + 1}"); break; }
        // a spitter whose rearing back begins before the gather is over (the first, as a rule): from the moment he is at his spot
        if (_poofedOut) foreach (var f in _feeds) if (!f.Told && t - g >= f.TellAt) { f.Told = true; TellClip(f, t - g); }
        _mark?.Alpha(Ease(t, 0f, g * 0.6f));
        if (t >= g) BeginFeeds();
    }

    // ---- 1: the feeds ----
    private void BeginFeeds()
    {
        NextStage(1);
        foreach (var b in _all) if (InIt(b)) { b.UltHittable(true); b.UltGlow(Boss.UltimateCrownColor, 0f); }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the FEEDS -- {_feeds.Count} of them, the first out of a mouth in {_tell:F2} s");
    }
    /// <summary>His clip for a feed, from wherever its tell has got to: his first of them the clip's start .. "spit" (he rears back, blown up full, and
    /// thrusts), a later one of his "spit" .. "again" (back, full again, and the next thrust). Every marker of the clip is the thrust's own pose.</summary>
    private void TellClip(Feed f, float t)
    {
        var b = _all[f.Who]; if (!InIt(b)) return;
        float left = Mathf.Max(0.05f, f.Leaves - t);
        bool own = f.First ? b.UltStretch(Boss.BigOneOwnClip, "", "spit", left) : b.UltStretch(Boss.BigOneOwnClip, "spit", "again", left);
        if (!own && f.First) b.UltClip(Boss.VolleyClip);                                         // (no clip of his own for it: the old spit)
        _toWait[f.Who] = -1f;
    }
    private void FeedsTick(float t, float dt)
    {
        for (int k = 0; k < _feeds.Count; k++)
        {
            var f = _feeds[k];
            if (!f.Told && t >= f.TellAt) { f.Told = true; TellClip(f, t); }
            if (!f.Spat && t >= f.Leaves) Spit(f, k);
            if (f.Spat && !f.In) Fly(f, k, dt);
        }
        SizeTick(dt);
        Boo?.BigPlace(_hang, _size, Mathf.Lerp(0.12f, 0.92f, Mathf.Clamp(t / Mathf.Max(0.1f, _feedsLen), 0f, 1f)));
        if (FeedsIn >= _feeds.Count && _swellT < 0f) BeginHold();
    }
    /// <summary>It leaves his mouth (a fake out of it, laughing a hit off: the real one spits its share).</summary>
    private void Spit(Feed f, int k)
    {
        var by = _all[f.Who]; bool his = InIt(by); if (!his) by = Boss;
        f.By = by; f.Spat = true; f.T = 0f; f.SpatAt = Time; f.From = by.MouthPoint; f.To = SkinPoint(f.From); FeedsSpat++;
        by.UltSound(Boss.BigOneSpitSe, Boss.BigOneSpitDb, 0.95f + 0.08f * k);
        if (f.Boo == null || !IsInstanceValid(f.Boo)) f.Boo = MakeBoo($"BigOneFeed{k + 1}");
        if (f.Boo != null)
        {
            Vector3 d = f.To - f.From;
            f.Boo.Visible = true; f.Boo.BigFly(f.From, MathF.Atan2(d.X, d.Z), 0f, FeedSize * 0.6f, 0.6f);
            f.Trail = MakeTrail(); f.Trail.GlobalPosition = f.From; f.Trail.Emitting = true;
        }
        // his clip on from the thrust: his last of them -- a touch further and down into his wait ("last" .. the clip's end); a later one of his is
        // begun by its own tell, this frame
        if (his && f.Last) { by.UltStretch(Boss.BigOneOwnClip, "last", "", 0.5f); _toWait[f.Who] = Time + 0.5f; }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: feed {k + 1} of {_feeds.Count} SPAT by {by.Name}{(his ? "" : " (for a fake that is out of it)")} at {Time:F2} s, from {f.From}");
    }
    /// <summary>Where a fed Boo goes in: the big one's skin, on the side it comes from (as big as it is now).</summary>
    private Vector3 SkinPoint(Vector3 from)
    {
        Vector3 to = _hang - from; float d = to.Length();
        if (d < 0.01f) return _hang;
        float reach = (Boo != null ? _boo.BodyReach : 0.9f) * _size * 0.8f;
        return _hang - to / d * Mathf.Min(reach, d * 0.9f);
    }
    private void Fly(Feed f, int k, float dt)
    {
        f.T += dt;
        float u = Mathf.Clamp(f.T / _flight, 0f, 1f);
        f.To = SkinPoint(f.From);
        Vector3 p = f.From.Lerp(f.To, u) + Vector3.Up * (FeedArc * 4f * u * (1f - u)), d = f.To - f.From;
        f.Tumble += dt * FeedTumbleDegPerSec;
        // out of his mouth small, full size in the air, and smaller again as it goes in
        float size = FeedSize * Mathf.Lerp(0.6f, 1f, Ease(u, 0f, 0.2f)) * Mathf.Lerp(1f, 0.5f, Ease(u, 0.75f, 1f));
        if (f.Boo != null && IsInstanceValid(f.Boo)) f.Boo.BigFly(p, MathF.Atan2(d.X, d.Z), f.Tumble, size, 0.6f);
        if (f.Trail != null && IsInstanceValid(f.Trail)) f.Trail.GlobalPosition = p;
        if (u >= 1f) Swallow(f, k);
    }
    /// <summary>It goes in: its puff, and the big one swells a size.</summary>
    private void Swallow(Feed f, int k)
    {
        f.In = true; f.InAt = Time; FeedsIn++;
        if (f.Boo != null && IsInstanceValid(f.Boo)) f.Boo.BigSwallowed(1.1f + 0.25f * k);
        f.Boo = null;
        EndTrail(f);
        SmsSmashFx.Smoke(FxParent, f.To, 2.0f + 0.6f * k, 12, new Color(0.08f, 0.07f, 0.09f, 0.9f));   // a ring of black puffs thrown out where it went in
        _sizeFrom = _size; _sizeTo = SizeAfter(FeedsIn - 1); _swellT = 0f;
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, Mathf.Min(0.3f, 0.12f + 0.05f * k));
        if (Debug) GD.Print($"[SMS ultimate] {Name}: feed {k + 1} goes IN at {Time:F2} s ({f.T:F2} s in the air, {(f.To - f.From).Length():F1} m) -- the big one swells from {_sizeFrom:F1} to {_sizeTo:F1} x a Boo's size");
    }
    /// <summary>A fed Boo's smoke: black puffs shed where it flies -- they stay in the world where they were shed, swell a little and fade, so the way
    /// it flew stands in the air behind it for a moment. (A plain blend, not light added: the spat Boos' own trail adds its black to the picture, which
    /// is nothing.)</summary>
    private GpuParticles3D MakeTrail()
    {
        var scale = new Curve { MinValue = 0f, MaxValue = 4f }; scale.AddPoint(new Vector2(0f, 0.8f)); scale.AddPoint(new Vector2(1f, 1.9f));
        var fade = new Gradient { Offsets = new float[] { 0f, 0.12f, 0.55f, 1f }, Colors = new Color[] { new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.9f), new Color(1f, 1f, 1f, 0.6f), new Color(1f, 1f, 1f, 0f) } };
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = 0.5f, Direction = Vector3.Up, Spread = 180f,
            InitialVelocityMin = 0.2f, InitialVelocityMax = 1.1f, Gravity = new Vector3(0f, 0.8f, 0f),
            ScaleMin = 0.8f, ScaleMax = 1.3f, ScaleCurve = new CurveTexture { Curve = scale }, AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -50f, AngularVelocityMax = 50f,
            Color = new Color(0.07f, 0.06f, 0.08f, 1f), ColorRamp = new GradientTexture1D { Gradient = fade }
        };
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Mix, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, AlbedoTexture = SmsFireballs.Tex("kemuball3_raw"), DisableReceiveShadows = true };
        var p = new GpuParticles3D { Name = "BigOneFeedTrail", TopLevel = true, Amount = 96, Lifetime = 0.8, OneShot = false, Emitting = false, LocalCoords = false, FixedFps = 60, Interpolate = true, DrawOrder = GpuParticles3D.DrawOrderEnum.ViewDepth, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = Vector2.One * 2.1f, Material = mat }, VisibilityAabb = new Aabb(new Vector3(-30f, -15f, -30f), new Vector3(60f, 30f, 60f)), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        FxParent.AddChild(p);
        return p;
    }
    private static void EndTrail(Feed f)
    {
        var tr = f.Trail; f.Trail = null;
        if (tr == null || !IsInstanceValid(tr)) return;
        tr.Emitting = false;
        tr.GetTree().CreateTimer(1.0).Timeout += () => { if (IsInstanceValid(tr)) tr.QueueFree(); };
    }
    /// <summary>The big one's size: a balloon's as it swells -- quick, a little over, and back (an ease out with a hair of overshoot) -- and a slow
    /// breathing between.</summary>
    private void SizeTick(float dt)
    {
        if (_swellT >= 0f)
        {
            _swellT += dt;
            float u = Mathf.Clamp(_swellT / _swell, 0f, 1f), v = u - 1f;
            _size = _sizeFrom + (_sizeTo - _sizeFrom) * (1f + 2.2f * v * v * v + 1.2f * v * v);
            if (u >= 1f) { _size = _sizeTo; _swellT = -1f; }
        }
        else _size = _sizeTo * (1f + 0.015f * MathF.Sin(Time * MathF.Tau * 2f));
    }

    // ---- 2: the held beat ----
    private void BeginHold()
    {
        NextStage(2);
        _size = _sizeTo;
        foreach (var b in _all) if (Live(b)) b.UltHittable(false);
        // (no laugh here: the held beat is half a second, and they laugh as it blasts -- 313's, held 0.7 s after ten seconds of blowing, had one)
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

    // ---- the mark, every frame ----
    private void MarkTick()
    {
        if (_mark == null || !IsInstanceValid(_mark) || _mark.Fading) return;
        if (Stage == 0) { _mark.Pulse(0f); return; }
        float done = Stage == 1 ? Mathf.Clamp(StageTime / Mathf.Max(0.1f, _feedsLen), 0f, 1f) : 1f;
        _mark.Alpha(1f);
        _mark.Pulse(Mathf.Lerp(0.15f, 0.9f, done) * (0.5f + 0.5f * MathF.Sin(Time * MathF.Tau * Mathf.Lerp(1.5f, 6f, done))));
    }

    /// <summary>A fake hit through the feeds has laughed it off: back to its spot, and on with a tell of its own if one is under way (the feed it
    /// missed was spat for it).</summary>
    public override void Rejoin(SmsKingBooRematch fake)
    {
        int i = _all.IndexOf(fake); if (i < 0 || !Running) return;
        fake.UltPlace(_spots[i], YawToMiddle(_spots[i]));
        fake.UltHittable(Stage == 1);
        if (Stage == 1) { foreach (var f in _feeds) if (f.Who == i && f.Told && !f.Spat) { TellClip(f, StageTime); break; } }
        else if (Stage >= 2) fake.UltLaugh(1f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage})");
    }

    protected override void OnOver(bool aborted)
    {
        // the fed Boos still about: one in the air goes out in its own puff, one never spat is simply taken away; their smoke with them
        foreach (var f in _feeds)
        {
            EndTrail(f);
            if (f.Boo == null || !IsInstanceValid(f.Boo)) continue;
            if (f.Spat && !f.In) f.Boo.BigSwallowed(0.8f); else f.Boo.QueueFree();
            f.Boo = null;
        }
        if (_mark != null && IsInstanceValid(_mark)) { _mark.FadeOut(0.4f); _mark = null; }
        if (Boo != null)
        {
            _boo.Blasted -= OnBlasted;
            if (aborted && !Blasted) { _boo.BigFizzle(0.8f); Fizzled = true; }                   // called off (the real one was hit): the air goes out of it
        }
    }
}
