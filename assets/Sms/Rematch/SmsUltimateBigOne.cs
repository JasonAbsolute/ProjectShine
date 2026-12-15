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
/// 334 (Jaysonn: "i want to either replace the bomb boo attack or make it harder" ... "can we make it a 3 stage attack that does all three of
/// these?" ... "Go, build it at about 18 seconds"): THE BOMB BOO ULTIMATE IN THREE STAGES, the bombs bigger each time -- the big one is its last.
///   THE SPIRAL (stages 10-12; the boss's BigOneSpiral): they come in back to back over the middle and turn once together, each spitting lit
///      Bomb Boos as he turns; they come down in three arms winding outward, each on its own lit ring.
///   THE PACK (stages 20-21; BigOnePack): they come in at three sides and each spits lit Bomb Boos that CHASE Mario, a disc under each; they go
///      off one after another.
///   THE BIG ONE (stages 0-2, as above), which then HOPS after Mario (stages 30-32; BigOneHops) -- each landing on its own lit disc -- and
///      blasts where it comes to rest: stages 3 and 4 as above, the blast about the Boo itself. With no hops it is dropped on the middle.
/// A stage that has hurt Mario cannot hurt him again (BigOneOneHitAStage). The knobs: "The ULTIMATE (334): the Bomb Boo ultimate's THREE STAGES".
/// What hunts Mario over the floor is never hidden from him by one of its own: the King Boos are OUT OF THE PICTURE while the pack chases and
/// while the big one hops (BigOneKingsLeave), and the big one on its hops is drawn SEE-THROUGH while it lies between the fight's camera and
/// Mario (BigOneSeeThrough) -- solid at every other moment.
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
    private SmsBombBoo _boo; private SmsFloorMark _mark; private PackedScene _scene; private Node _booParent; private SmsBombBooSpawner _supply;
    /// <summary>334: where the blast is -- the arena's middle (dropped on it), or where the big one came to rest after its hops.</summary>
    private Vector3 _blastAt;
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
        for (int i = 0; i < _all.Count; i++) { _toWait.Add(-1f); _leaveAt.Add(-1f); _backAt.Add(-1f); _gone.Add(false); }
        // the Boos: of the supply's kind, taken as they are made (none is one of the supply's)
        foreach (Node node in FxParent.FindChildren("*", "", true, false)) if (node is SmsBombBooSpawner s) { _supply = s; break; }
        _scene = _supply?.BombBooScene ?? (ResourceLoader.Exists("res://assets/Sms/Rematch/BombBoo.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/BombBoo.tscn") : null);
        _booParent = _supply?.GetParent() ?? FxParent;
        // the chorus (heard; the laugh's own clip is not played -- they are gone in half a second, and each is given the spit's clip as he comes in:
        // cross-faded into it out of the laugh, his tongue is whipped about), the crowns
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) b.UltGlow(Boss.UltimateCrownColor, 1.6f);
        // 334: the stages before the big one, where they are on
        if (Boss.BigOneSpiral) BeginSpiral(); else if (Boss.BigOnePack) BeginPack(); else BeginBig();
    }
    /// <summary>The big one's own beats begin (316's gather, stage 0): at once, or (334) after the stages before it -- their spots are drawn
    /// from where Mario stands NOW.</summary>
    private void BeginBig()
    {
        // (334: one the pack's chase sent out of the picture is not there to flare his crown -- the gather brings him in at his spot)
        if (Stage != 0) { NextStage(0); for (int i = 0; i < _all.Count; i++) if (InIt(_all[i]) && !_gone[i]) _all[i].UltGlow(Boss.UltimateCrownColor, 1.6f); }
        _spots.Clear(); _feeds.Clear(); _poofedOut = false; _cameIn = false; _rose = false;
        for (int i = 0; i < _toWait.Count; i++) { _toWait[i] = -1f; _leaveAt[i] = -1f; _backAt[i] = -1f; }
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
        }
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (_spots[i], _spots[j]) = (_spots[j], _spots[i]); }      // (the list is in everyone's order: the real one's is _spots[0])
        RealSlot = 0;
        _hang = new Vector3(_centre.X, _floorY + Mathf.Max(2f, Boss.BigOneHangHeight), _centre.Z);
        // (334: with its hops the blast is about the Boo where it comes to rest, HopBlastRadius; dropped on the middle, the whole floor but the rim)
        BlastRadius = Boss.BigOneHops > 0 ? Mathf.Max(3f, Boss.HopBlastRadius) : Mathf.Max(3f, _stoneR - Mathf.Max(0f, Boss.BigOneSafeRim));
        _blastAt = _centre;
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
        // the big one now, under the floor at the middle till it rises; the ones it is fed one at a time through the gather (FeedBoosTick), hidden
        // till they are spat
        _boo = MakeBoo("BigOneBoo");
        if (_boo != null) _boo.Blasted += OnBlasted;
        else GD.PushWarning($"[SMS ultimate] {Name}: no Bomb Boo scene -- the big one runs with nothing to feed");
        if (Boss.BigOneAskForBoo && _supply != null) AskedForBoo = _supply.SpawnSoon(0.3f, evenInSpecial: true);       // (328: the knob is the one exception to the supply's hold through a special)
        // the mark: the blast's reach, from now (334: with its hops there is no such reach to show yet -- each landing lights a disc of its own)
        if (Boss.BigOneHops <= 0)
        {
            _mark = SmsFloorMark.Disc(FxParent, _centre, BlastRadius, Boss.BigOneMarkColor, "BigOneMark");
            _mark.Param("fill", 0.22f); _mark.Param("edge", 1.0f); _mark.Param("edge_m", 0.8f);
        }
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
            // 334: the spiral (10-12), the pack (20-21), the big one's hops (30-32)
            case 10: SpiralGatherTick(t); break;
            case 11: SpiralTurnTick(t); break;
            case 12: if (t >= Mathf.Max(0f, Boss.SpiralAfterSeconds)) { if (Boss.BigOnePack) BeginPack(); else BeginBig(); } break;
            case 20: PackApartTick(t); break;
            case 21: PackTick(t, dt); break;
            case 30: HopTick(t); break;
            case 31: Boo?.BigPlace(_bigPos, _size, HopFuse(1f)); if (t >= Mathf.Max(0f, Boss.HopBeat)) { _hopFrom = _bigPos; NextHop(); } break;
            case 32: LastSitTick(t); break;
        }
        LeaveTick(); SeeTick(dt);                                                               // 334: what the fight's camera sees of it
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
            // (334: one already out of the picture -- the pack's chase sent him -- stays out till he comes in at his spot)
            for (int i = 0; i < _all.Count; i++) { var b = _all[i]; if (InIt(b) && !_gone[i]) { b.UltFade(1f - k); b.UltGlow(Boss.UltimateCrownColor, flare); } }
        }
        else
        {
            if (!_poofedOut)
            {
                _poofedOut = true;
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    if (!_gone[i]) b.UltPoofOut();                                              // the poof where he was (334: one already gone is not there to poof) ...
                    _gone[i] = false;
                    b.UltPlace(_spots[i], YawToMiddle(_spots[i])); b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f);
                    b.UltPoofIn();                                                              // ... the flash and the poof where he comes in
                }
                _kingsOut = false;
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
        if (Boss.BigOneHops > 0 && Boo != null) { BeginHops(); return; }              // 334: it is not dropped on the middle -- it hops after Mario
        NextStage(3); Dropped = true;
        if (Boo != null) _boo.BigDrop(_floorY, BlastRadius, Mathf.Max(1f, Boss.BigOneBlastHeight), Mathf.Max(1f, Boss.BigOneFxScale));
        if (Debug) GD.Print($"[SMS ultimate] {Name}: LET GO -- the blast will reach {BlastRadius:F1} m");
    }

    // ---- 3: the blast (the Boo's own Detonate: the puff, the explosion, the ring, Mario's hit) ----
    private void OnBlasted(bool hitMario)
    {
        Blasted = true; BlastHitMario = hitMario; if (hitMario) { MarioHits++; _hitBig = true; }
        if (!Running) return;
        // the blast's own ring runs to its edge; two more behind it, and the dust (334: about the Boo where it is -- the middle, or where its hops ended)
        var parent = FxParent;
        Color c = Boss.BigOneMarkColor;
        SmsSmashFx.Ring(parent, _blastAt + Vector3.Up * 0.12f, 1f, BlastRadius * 0.85f, 0.55f, new Color(1f, 0.85f, 0.5f, 0.9f));
        SmsSmashFx.Ring(parent, _blastAt + Vector3.Up * 0.14f, 0.5f, BlastRadius * 0.6f, 0.8f, new Color(c.R, c.G, c.B, 0.8f));
        SmsSmashFx.Smoke(parent, _blastAt + Vector3.Up * 0.5f, BlastRadius * 0.45f, 36, new Color(0.12f, 0.1f, 0.1f, 0.85f));
        if (_mark != null && IsInstanceValid(_mark)) { _mark.Alpha(1.8f); _mark.FadeOut(0.5f); _mark = null; }
        ComeBack();                                                                             // (334: gone through its hops, they are back to laugh at it)
        Chorus();
        if (Debug)
        {
            // (334: within its reach and unhurt = the stage had had him already -- a hop's landing -- and its blast came for show)
            float off = Flat(_mario.GlobalPosition, _blastAt); bool spared = !hitMario && off <= BlastRadius && Boss.BigOneOneHitAStage && _hitBig;
            GD.Print($"[SMS ultimate] {Name}: the BLAST at {Time:F2} s -- Mario {(hitMario ? "HIT" : spared ? $"within it ({off:F1} m of its {BlastRadius:F1}), NOT HURT AGAIN: the stage has had him" : $"clear ({off:F1} m from it; it reached {BlastRadius:F1})")}");
        }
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
        // 334: back in while the rest are out of the picture (the pack chasing, the big one on its hops): it goes as they went
        if (_kingsOut) { fake.UltHittable(false); LeaveAt(i, Time); if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage}) -- and goes out of the picture with the rest"); return; }
        if (i >= _spots.Count) return;                                                          // (none can be hit before the big one's own beats, where the spots are drawn)
        fake.UltPlace(_spots[i], YawToMiddle(_spots[i]));
        fake.UltHittable(Stage == 1);
        if (Stage == 1) { foreach (var f in _feeds) if (f.Who == i && f.Told && !f.Spat) { TellClip(f, StageTime); break; } }
        else if (Stage >= 2) fake.UltLaugh(1f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {fake.Name} is back in (stage {Stage})");
    }

    // =====================================================================================================================================
    // 334: THE STAGES BEFORE THE BIG ONE -- THE SPIRAL AND THE PACK -- AND THE BIG ONE'S HOPS
    // =====================================================================================================================================
    /// <summary>For the drives (334). Whether each stage has hurt Mario. THE SPIRAL: the way they turn (+1 / -1), the spot each hangs at as it
    /// begins, how many Boos have been spat, how many of them have blasted, how many were aimed at Mario, and of each: its Boo (while it lives),
    /// who spat it and which of his it was, where it comes down, the second of the ultimate it left the mouth. THE PACK: how many there are to
    /// be, how many have been spat, set off, have blasted, let their air out; and of each: its Boo, where it is, whether it is chasing, has been set
    /// off, its disc. THE HOPS: how many there are to be, the one under way (-1 before the first), how many have landed, how many landings got
    /// Mario, where each lands, the disc of the one under way, where the big one is now.</summary>
    public bool SpiralHit => _hitSpiral;
    public bool PackHit => _hitPack;
    public bool BigHit => _hitBig;
    public float SpinWay => _spinWay;
    public Vector3 SpinSpot(int i) => i >= 0 && i < _spinSpots.Count ? _spinSpots[i] : Vector3.Zero;
    public int SpiralSpat => _spiral.Count;
    public int SpiralBlasts { get; private set; }
    public int SpiralAimed { get; private set; }
    public SmsBombBoo SpiralBoo(int i) => i >= 0 && i < _spiral.Count && _spiral[i].Boo != null && IsInstanceValid(_spiral[i].Boo) ? _spiral[i].Boo : null;
    public int SpiralBy(int i) => i >= 0 && i < _spiral.Count ? _spiral[i].Who : -1;
    public int SpiralNth(int i) => i >= 0 && i < _spiral.Count ? _spiral[i].Nth : -1;
    public bool SpiralWasAimed(int i) => i >= 0 && i < _spiral.Count && _spiral[i].Aimed;
    public Vector3 SpiralTarget(int i) => i >= 0 && i < _spiral.Count ? _spiral[i].Target : Vector3.Zero;
    public float SpiralSpatAt(int i) => i >= 0 && i < _spiral.Count ? _spiral[i].At : -1f;
    public int PackCount => _pack.Count;
    public int PackOut { get; private set; }
    public int PackBlown { get; private set; }
    public int PackBlasts { get; private set; }
    public int PackFizzled { get; private set; }
    public SmsBombBoo PackBoo(int i) => i >= 0 && i < _pack.Count && _pack[i].Boo != null && IsInstanceValid(_pack[i].Boo) ? _pack[i].Boo : null;
    public Vector3 PackPos(int i) => i >= 0 && i < _pack.Count ? _pack[i].Pos : Vector3.Zero;
    public bool PackChasing(int i) => i >= 0 && i < _pack.Count && _pack[i].Chasing && !_pack[i].Blown;
    public bool PackIsBlown(int i) => i >= 0 && i < _pack.Count && _pack[i].Blown;
    public float PackBlowAt(int i) => i >= 0 && i < _pack.Count ? _pack[i].BlowAt : -1f;
    public SmsFloorMark PackMark(int i) => i >= 0 && i < _pack.Count && _pack[i].Mark != null && IsInstanceValid(_pack[i].Mark) ? _pack[i].Mark : null;
    public Vector3 PackSpot(int i) => i >= 0 && i < _packSpots.Count ? _packSpots[i] : Vector3.Zero;
    public int HopsToDo => _hops;
    public int HopNow => _hop;
    public int HopLandings { get; private set; }
    public int HopHits { get; private set; }
    public Vector3 HopSpot(int i) => i >= 0 && i < _hopSpots.Count ? _hopSpots[i] : Vector3.Zero;
    public SmsFloorMark HopMark => _hopMark != null && IsInstanceValid(_hopMark) ? _hopMark : null;
    public Vector3 BigPoint => _bigPos;
    public Vector3 BlastPoint => _blastAt;
    /// <summary>For the drives (334, what the fight's camera sees): whether the King Boos are out of the picture now (or going); how many times
    /// one of them has gone and has come back at the blast; whether one of them is gone now; how much of the big one is drawn now (1 = all of
    /// it) and the least it has been.</summary>
    public bool KingsOut => _kingsOut;
    public int KingsLeft { get; private set; }
    public int KingsBack { get; private set; }
    public bool KingGone(int i) => i >= 0 && i < _gone.Count && _gone[i];
    public float SeeNow => _see;
    public float SeeLeast { get; private set; } = 1f;

    private sealed class Spat { public SmsBombBoo Boo; public Vector3 Target; public float At; public int Who, Nth; public bool Aimed; }
    private sealed class Chaser
    {
        public int Who, Nth; public float SpitAt, ChaseAt, BlowAt, T, Tumble, Yaw;
        public SmsBombBoo Boo; public SmsFloorMark Mark; public Vector3 Pos, From, To;
        public bool Spat, Chasing, Blown, Fizzled, Done;
    }
    private readonly List<Spat> _spiral = new();
    private readonly List<Vector3> _spinSpots = new();
    private readonly List<int> _spinDone = new();
    private readonly List<bool> _spinTold = new();
    private readonly List<Chaser> _pack = new();
    private readonly List<Vector3> _packSpots = new();
    private readonly List<Vector3> _hopSpots = new();
    private float _spinWay = 1f, _spinA0, _spinT = 3f, _spinBeat = 0.5f, _packOverAt = -1f, _hopLen = 1f, _hopArc, _restY;
    private int _spinPer = 6, _hops, _hop = -1;
    private bool _hitSpiral, _hitPack, _hitBig, _spinPoofed, _packPoofed;
    private Vector3 _hopFrom, _hopTo, _bigPos;
    private SmsFloorMark _hopMark;
    /// <summary>Out of the picture, one of each a King Boo: the second of the ultimate his going begins (under 0: he stays), the second his coming
    /// back began (under 0: none under way), whether he is gone; whether they are out (or going) now; how much of the big one is drawn.</summary>
    private readonly List<float> _leaveAt = new(), _backAt = new();
    private readonly List<bool> _gone = new();
    private bool _kingsOut;
    private float _see = 1f;
    /// <summary>How long one of them takes to fade as he goes, and to fill as he comes back.</summary>
    private const float LeaveFade = 0.3f;

    /// <summary>His clip for a spit of the spiral's or the pack's, as the big one's feeds have it: his first the clip's start .. "spit" (he rears
    /// back, blown up full, and thrusts), a later one of his "spit" .. "again", over `seconds`.</summary>
    private void SpitTell(int who, bool first, float seconds)
    {
        var b = _all[who]; if (!InIt(b)) return;
        float left = Mathf.Max(0.05f, seconds);
        bool own = first ? b.UltStretch(Boss.BigOneOwnClip, "", "spit", left) : b.UltStretch(Boss.BigOneOwnClip, "spit", "again", left);
        if (!own && first) b.UltClip(Boss.VolleyClip);
        _toWait[who] = -1f;
    }
    /// <summary>His clip on from his LAST spit of a stage: a touch further and down into his wait.</summary>
    private void SpitLast(int who)
    {
        var b = _all[who]; if (!InIt(b)) return;
        b.UltStretch(Boss.BigOneOwnClip, "last", "", 0.5f); _toWait[who] = Time + 0.5f;
    }

    // ---- 10-12: THE SPIRAL ----
    /// <summary>The way one of them faces `t` seconds into the turn (the real one, 0, toward where Mario stood as it began; the rest a share of a
    /// turn on, the way they turn), where he hangs then, and the second of the turn his nth Boo leaves him.</summary>
    private float SpinAngle(int who, float t) => _spinA0 + _spinWay * MathF.Tau * (who / (float)Mathf.Max(1, _all.Count) + Mathf.Clamp(t / _spinT, 0f, 1f));
    private Vector3 SpinPoint(int who, float t)
    {
        float a = SpinAngle(who, t), r = Mathf.Max(1f, Boss.SpiralHangRadius);
        return new Vector3(_centre.X + MathF.Sin(a) * r, _floorY + _hover, _centre.Z + MathF.Cos(a) * r);
    }
    private float SpitTime(int who, int nth) => (nth + who / (float)Mathf.Max(1, _all.Count)) * _spinBeat;

    private void BeginSpiral()
    {
        NextStage(10);
        _spinWay = _rng.Next(2) == 0 ? 1f : -1f;
        Vector3 toM = _mario.GlobalPosition - _centre; toM.Y = 0f;
        _spinA0 = toM.LengthSquared() > 1f ? MathF.Atan2(toM.X, toM.Z) : (float)(_rng.NextDouble() * Math.Tau);
        _spinPer = Mathf.Max(1, Boss.SpiralPerKing); _spinT = Mathf.Max(0.6f, Boss.SpiralTurnSeconds); _spinBeat = _spinT / _spinPer;
        _spinSpots.Clear(); _spinDone.Clear(); _spinTold.Clear(); _spinPoofed = false;
        for (int i = 0; i < _all.Count; i++) { _spinSpots.Add(SpinPoint(i, 0f)); _spinDone.Add(0); _spinTold.Add(false); }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the SPIRAL -- {_all.Count} of him back to back {Boss.SpiralHangRadius:F1} m from the middle, one turn {(_spinWay > 0f ? "to the left" : "to the right")} in {_spinT:F1} s, {_spinPer} Bomb Boos each ({_spinBeat:F2} s from one of his to his next), coming down {Boss.SpiralFromRadius:F1} .. {Boss.SpiralToRadius:F1} m out, each blast {Boss.SpiralBlastRadius:F1} m");
    }
    private void SpiralGatherTick(float t)
    {
        float g = Mathf.Max(0.7f, Boss.SpiralGatherSeconds * Pace), tOut = 0.3f * g, tGone = 0.5f * g, tIn = 0.82f * g;
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone), flare = 1.6f * (1f - Ease(t, 0f, tGone));
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.UltimateCrownColor, flare); }
        }
        else
        {
            if (!_spinPoofed)
            {
                _spinPoofed = true;
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    b.UltPoofOut();
                    b.UltPlace(_spinSpots[i], SpinAngle(i, 0f)); b.UltFade(0f); b.UltGlow(Boss.UltimateCrownColor, 0f);
                    b.UltPoofIn();
                }
            }
            float k = Ease(t, tGone, tIn);
            foreach (var b in _all) if (InIt(b)) b.UltFade(k);
            // each one's rearing back for his first: begun so that its thrust comes as his first Boo leaves him
            float spit = Mathf.Max(0.2f, Boss.BigOneSpitSeconds);
            for (int i = 0; i < _all.Count; i++)
            {
                float left = (g - t) + SpitTime(i, 0);
                if (!_spinTold[i] && left <= spit) { _spinTold[i] = true; SpitTell(i, true, left); }
            }
        }
        if (t < g) return;
        NextStage(11);
        foreach (var b in _all) if (InIt(b)) b.UltFade(1f);
    }
    private void SpiralTurnTick(float t)
    {
        bool all = true;
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i]; if (!InIt(b)) continue;
            b.UltPlace(SpinPoint(i, t), SpinAngle(i, t));
            if (!_spinTold[i]) { _spinTold[i] = true; SpitTell(i, true, SpitTime(i, 0) - t); }
            while (_spinDone[i] < _spinPer && t >= SpitTime(i, _spinDone[i])) { SpiralSpit(i, _spinDone[i]); _spinDone[i]++; }
            if (_spinDone[i] < _spinPer) all = false;
        }
        if (all && t >= _spinT) NextStage(12);
    }
    /// <summary>One Boo out of his mouth: lobbed the way he faces now, his nth of them that much further out -- or ON Mario: the real one's
    /// first, and any spat while Mario stands nearer the middle than the arms begin.</summary>
    private void SpiralSpit(int who, int nth)
    {
        var by = _all[who];
        float a = SpinAngle(who, StageTime), blast = Mathf.Max(0.5f, Boss.SpiralBlastRadius), wall = Mathf.Max(3f, _stoneR - 2f);
        float from = Mathf.Max(2f, Boss.SpiralFromRadius), to = Mathf.Max(from, Boss.SpiralToRadius);
        float r = Mathf.Min(wall, _spinPer > 1 ? Mathf.Lerp(from, to, nth / (float)(_spinPer - 1)) : from);
        Vector3 target = new Vector3(_centre.X + MathF.Sin(a) * r, _floorY, _centre.Z + MathF.Cos(a) * r);
        Vector3 m = _mario.GlobalPosition; float mr = Flat(m, _centre);
        bool aimed = Boss.SpiralOnMario && ((who == 0 && nth == 0) || mr < from - blast);
        if (aimed)
        {
            float k = mr > wall && mr > 1e-3f ? wall / mr : 1f;
            target = new Vector3(_centre.X + (m.X - _centre.X) * k, _floorY, _centre.Z + (m.Z - _centre.Z) * k);
            SpiralAimed++;
        }
        if (Flat(target, _centre) < _insetR) target.Y = _midFloorY;                              // (the middle platform lies a little lower)
        var s = new Spat { Target = target, At = Time, Who = who, Nth = nth, Aimed = aimed };
        _spiral.Add(s);
        Vector3 mouth = by.MouthPoint;
        if (_scene != null && _booParent != null && IsInstanceValid(_booParent))
        {
            var boo = _scene.Instantiate<SmsBombBoo>();
            boo.Name = $"BigOneSpiral{_spiral.Count}";
            _booParent.AddChild(boo);
            boo.GlobalPosition = mouth;
            boo.ExplosionScale *= blast / 3.5f; boo.ExplosionShake *= 0.5f;                      // (eighteen of them in three seconds: each shakes the camera half as hard)
            boo.Harmless = Boss.BigOneOneHitAStage && _hitSpiral;
            boo.Lob(mouth, target, Mathf.Max(0.5f, Boss.SpiralLobHeight), false, blast, Mathf.Max(0.2f, Boss.SpiralBlastHeight), 0f);
            boo.Blasted += OnSpiralBlast;
            s.Boo = boo;
        }
        by.UltSound(Boss.BigOneSpitSe, Boss.BigOneSpitDb, 0.92f + 0.03f * nth);
        if (nth + 1 < _spinPer) SpitTell(who, false, _spinBeat); else SpitLast(who);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: spiral Boo {_spiral.Count} SPAT by {by.Name} (his {nth + 1} of {_spinPer}) at {Time:F2} s, facing {Mathf.RadToDeg(Mathf.Wrap(a, 0f, MathF.Tau)):F0} degrees -- down {Flat(target, _centre):F1} m from the middle{(aimed ? ", ON MARIO" : "")}");
    }
    private void OnSpiralBlast(bool hitMario)
    {
        if (!IsInstanceValid(this) || IsQueuedForDeletion()) return;
        SpiralBlasts++;
        if (!hitMario) return;
        MarioHits++; _hitSpiral = true;
        if (Boss == null || !IsInstanceValid(Boss) || !Boss.BigOneOneHitAStage) return;
        foreach (var s in _spiral) if (s.Boo != null && IsInstanceValid(s.Boo)) s.Boo.Harmless = true;      // it has had him: the rest come down for show
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the spiral has HIT Mario at {Time:F2} s -- what is still in the air comes down harmless");
    }

    // ---- 20-21: THE PACK ----
    private void BeginPack()
    {
        NextStage(20);
        _packSpots.Clear(); _packSpots.AddRange(ReturnSpots(Mathf.Clamp(Boss.PackRingRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
        _pack.Clear(); _packPoofed = false; _packOverAt = -1f;
        for (int i = 0; i < _toWait.Count; i++) _toWait[i] = -1f;
        int n = _all.Count, per = Mathf.Max(1, Boss.PackPerKing);
        float tell = Mathf.Max(0.1f, Boss.PackTellSeconds), gap = Mathf.Max(0.1f, Boss.PackSpitGap), outS = Mathf.Max(0.1f, Boss.PackOutSeconds);
        // spat turn and turn about (each of them his first, then each his second ...); they go off in the order they were spat
        for (int j = 0; j < per; j++)
            for (int k = 0; k < n; k++)
            {
                float spitAt = tell + j * gap + k * gap / n;
                _pack.Add(new Chaser { Who = k, Nth = j, SpitAt = spitAt, ChaseAt = spitAt + outS, BlowAt = tell + outS + Mathf.Max(0.3f, Boss.PackFirstFuse) + _pack.Count * Mathf.Max(0.05f, Boss.PackFuseGap) });
            }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the PACK -- {n} of him {Boss.PackRingRadius:F1} m from the middle, {per} lit Bomb Boos each ({_pack.Count} in all), chasing at {Boss.PackSpeed:F1} m/s; the first goes off {_pack[0].BlowAt:F2} s after they are in, the last {_pack[^1].BlowAt:F2} s; each blast {Boss.PackBlastRadius:F1} m");
    }
    private void PackApartTick(float t)
    {
        float g = Mathf.Max(0.4f, Boss.PackApartSeconds * Pace), tGone = 0.45f * g;
        if (t < tGone)
        {
            float k = Ease(t, 0f, tGone);
            foreach (var b in _all) if (InIt(b)) b.UltFade(1f - k);
        }
        else
        {
            if (!_packPoofed)
            {
                _packPoofed = true;
                for (int i = 0; i < _all.Count; i++)
                {
                    var b = _all[i]; if (!InIt(b)) continue;
                    b.UltPoofOut();
                    b.UltPlace(_packSpots[i], YawToMiddle(_packSpots[i])); b.UltFace(_mario.GlobalPosition); b.UltFade(0f);
                    b.UltPoofIn();
                    // his rearing back for his first begins as he comes in
                    foreach (var c in _pack) if (c.Who == i && c.Nth == 0) { SpitTell(i, true, (g - t) + c.SpitAt); break; }
                }
            }
            float k = Ease(t, tGone, g);
            foreach (var b in _all) if (InIt(b)) { b.UltFade(k); b.UltFace(_mario.GlobalPosition); }
        }
        if (t < g) return;
        NextStage(21);
        foreach (var b in _all) if (InIt(b)) b.UltFade(1f);
    }
    private void MoveMark(Chaser c, Vector3 p)
    {
        if (c.Mark == null || !IsInstanceValid(c.Mark)) return;
        float y = float.IsNaN(SmsFloorMark.FloorY) ? _floorY : SmsFloorMark.FloorY;
        c.Mark.GlobalPosition = new Vector3(p.X, y + SmsFloorMark.Lift, p.Z);
    }
    private static void EndMark(Chaser c, float seconds)
    {
        var mk = c.Mark; c.Mark = null;
        if (mk != null && IsInstanceValid(mk)) mk.FadeOut(seconds);
    }
    private void PackTick(float t, float dt)
    {
        Vector3 m = _mario.GlobalPosition;
        foreach (var b in _all) if (InIt(b)) b.UltFace(m);
        float speed = Mathf.Max(0f, Boss.PackSpeed), turn = Mathf.DegToRad(Mathf.Max(10f, Boss.PackTurnDegPerSec)), apart = Mathf.Max(0.01f, Boss.PackApart);
        float fl = _floorY + Mathf.Max(0.3f, Boss.PackFloat), touch = Mathf.Max(0f, Boss.PackTouch), outS = Mathf.Max(0.1f, Boss.PackOutSeconds), lim = Mathf.Max(2f, _stoneR - 1.2f);
        float size = Mathf.Max(0.3f, Boss.PackSize);
        bool allDone = true;
        for (int i = 0; i < _pack.Count; i++)
        {
            var c = _pack[i];
            if (c.Done) continue;
            if (!c.Spat) { allDone = false; if (t < c.SpitAt) continue; PackSpit(c, i); }
            if (c.Boo == null || !IsInstanceValid(c.Boo) || c.Boo.State == SmsBombBoo.Phase.Gone) { c.Blown = true; c.Done = true; EndMark(c, 0.3f); continue; }
            allDone = false;
            if (c.Blown) continue;                                                              // (set off or letting its air out: the Boo's own from here)
            if (!c.Chasing)
            {
                // out of his mouth and down to where its chase begins
                c.T += dt;
                float u = Mathf.Clamp(c.T / outS, 0f, 1f);
                Vector3 d = c.To - c.From;
                c.Pos = c.From.Lerp(c.To, u) + Vector3.Up * (0.8f * 4f * u * (1f - u));
                c.Tumble += dt * 540f * (1f - u);
                c.Yaw = MathF.Atan2(d.X, d.Z);
                c.Boo.BigFly(c.Pos, c.Yaw, c.Tumble * (1f - Ease(u, 0.55f, 1f)), Mathf.Lerp(0.6f, size, Ease(u, 0f, 0.6f)), 0.2f);
                MoveMark(c, c.To); c.Mark?.Alpha(Ease(u, 0.2f, 1f));
                if (u >= 1f) { c.Chasing = true; c.Pos = c.To; }
                continue;
            }
            // the chase: toward Mario, turning no faster than it can, keeping off the others
            Vector3 want = new Vector3(m.X - c.Pos.X, 0f, m.Z - c.Pos.Z); float dist = want.Length();
            if (dist > 1e-3f) want /= dist;
            foreach (var o in _pack)
            {
                if (o == c || !o.Chasing || o.Blown) continue;
                Vector3 off = new Vector3(c.Pos.X - o.Pos.X, 0f, c.Pos.Z - o.Pos.Z); float od = off.Length();
                if (od < apart && od > 1e-3f) want += off / od * ((apart - od) / apart * 1.5f);
            }
            if (want.LengthSquared() > 1e-6f) c.Yaw += Mathf.Clamp(Mathf.AngleDifference(c.Yaw, MathF.Atan2(want.X, want.Z)), -turn * dt, turn * dt);
            // it gathers speed: PackSpeedFrom as its chase begins, PackSpeed PackRampSeconds on
            float sp = Mathf.Lerp(Mathf.Min(speed, Mathf.Max(0f, Boss.PackSpeedFrom)), speed, Boss.PackRampSeconds > 0.01f ? Mathf.Clamp((t - c.ChaseAt) / Boss.PackRampSeconds, 0f, 1f) : 1f);
            Vector3 np = c.Pos + new Vector3(MathF.Sin(c.Yaw), 0f, MathF.Cos(c.Yaw)) * (sp * dt);
            Vector3 cd = new Vector3(np.X - _centre.X, 0f, np.Z - _centre.Z); float cl = cd.Length();
            if (cl > lim && cl > 1e-3f) { np.X = _centre.X + cd.X / cl * lim; np.Z = _centre.Z + cd.Z / cl * lim; }      // never off the stone
            np.Y = fl + 0.12f * MathF.Sin(Time * 5f + i * 1.7f);
            c.Pos = np;
            float fuse = Mathf.Clamp((t - c.ChaseAt) / Mathf.Max(0.1f, c.BlowAt - c.ChaseAt), 0f, 1f);
            c.Boo.BigFly(np, c.Yaw, 0f, size, Mathf.Lerp(0.2f, 1f, fuse));
            MoveMark(c, np);
            c.Mark?.Alpha(1f);
            c.Mark?.Pulse(Mathf.Lerp(0.1f, 0.9f, fuse) * (0.5f + 0.5f * MathF.Sin(Time * MathF.Tau * Mathf.Lerp(1.5f, 6f, fuse))));
            bool touched = touch > 0f && Flat(np, m) <= touch && m.Y - _floorY < 3f;
            if (t >= c.BlowAt || touched) PackBlow(c, i, touched);
        }
        if (allDone && _packOverAt < 0f) { _packOverAt = t; if (Debug) GD.Print($"[SMS ultimate] {Name}: the pack is spent at {Time:F2} s -- {PackBlasts} blast(s), {PackFizzled} let their air out, Mario {(_hitPack ? "HIT" : "clear")}"); }
        if ((_packOverAt >= 0f && t - _packOverAt >= 0.35f) || t > 30f) BeginBig();
    }
    /// <summary>One out of his mouth: it flies down to the floor PackOutMetres out toward Mario (his three side by side), and chases from there.</summary>
    private void PackSpit(Chaser c, int i)
    {
        var by = _all[c.Who]; bool his = InIt(by); if (!his) by = Boss;
        c.Spat = true; c.T = 0f; PackOut++;
        int per = Mathf.Max(1, Boss.PackPerKing);
        Vector3 kp = by.GlobalPosition, m = _mario.GlobalPosition;
        Vector3 toM = new Vector3(m.X - kp.X, 0f, m.Z - kp.Z); float dm = toM.Length();
        toM = dm > 1e-3f ? toM / dm : new Vector3(MathF.Sin(by.UltYaw), 0f, MathF.Cos(by.UltYaw));
        Vector3 side = new Vector3(toM.Z, 0f, -toM.X);
        float outM = Mathf.Min(Mathf.Max(1f, Boss.PackOutMetres), Mathf.Max(1f, dm - 7f));       // (never spat onto him: 7 m short of him at the least)
        Vector3 to = kp + toM * outM + side * ((c.Nth - (per - 1) * 0.5f) * 2.6f);
        Vector3 cd = new Vector3(to.X - _centre.X, 0f, to.Z - _centre.Z); float cl = cd.Length(), lim = Mathf.Max(2f, _stoneR - 1.5f);
        if (cl > lim && cl > 1e-3f) { to.X = _centre.X + cd.X / cl * lim; to.Z = _centre.Z + cd.Z / cl * lim; }
        to.Y = _floorY + Mathf.Max(0.3f, Boss.PackFloat);
        c.From = by.MouthPoint; c.To = to; c.Pos = c.From;
        c.Boo = MakeBoo($"BigOnePack{i + 1}");
        if (c.Boo != null)
        {
            float blast = Mathf.Max(0.5f, Boss.PackBlastRadius);
            c.Boo.Visible = true; c.Boo.ExplosionScale *= blast / 3.5f; c.Boo.ExplosionShake *= 0.6f;
            Vector3 d = c.To - c.From;
            c.Boo.BigFly(c.From, MathF.Atan2(d.X, d.Z), 0f, 0.6f, 0.2f);
            c.Boo.Blasted += OnPackBlast;
            c.Mark = SmsFloorMark.Disc(FxParent, c.To, blast, Boss.PackMarkColor, "BigOnePackMark");
            c.Mark.Param("fill", 0.12f); c.Mark.Param("edge", 1.0f); c.Mark.Param("edge_m", 0.5f);
        }
        by.UltSound(Boss.BigOneSpitSe, Boss.BigOneSpitDb, 0.95f + 0.05f * c.Nth);
        if (his)
        {
            if (c.Nth + 1 < per) SpitTell(c.Who, false, Mathf.Max(0.1f, Boss.PackSpitGap));
            else
            {
                SpitLast(c.Who);
                // his last is out: he goes out of the picture for the chase (a King Boo hanging by the ring is 8.6 m of white between the fight's
                // camera and a Mario running round past him -- Mario and the discs behind him were hidden for a second and a half)
                if (Boss.BigOneKingsLeave) { _kingsOut = true; LeaveAt(c.Who, Time + Mathf.Max(0f, Boss.PackLeaveAfter)); }
            }
        }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: pack Boo {i + 1} of {_pack.Count} SPAT by {by.Name} at {Time:F2} s -- it begins its chase {Flat(to, m):F1} m from Mario and goes off {c.BlowAt - c.ChaseAt:F2} s on");
    }
    /// <summary>Its turn (or it has touched him): it stops, drops and blasts where it is -- the Boo's own drop and Detonate.</summary>
    private void PackBlow(Chaser c, int i, bool touched)
    {
        c.Blown = true; PackBlown++;
        c.Boo.Harmless = Boss.BigOneOneHitAStage && _hitPack;
        c.Boo.BigDrop(_floorY, Mathf.Max(0.5f, Boss.PackBlastRadius), Mathf.Max(0.2f, Boss.PackBlastHeight), 1f);
        if (c.Mark != null && IsInstanceValid(c.Mark)) c.Mark.Alpha(1.7f);
        EndMark(c, 0.45f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: pack Boo {i + 1} GOES OFF at {Time:F2} s{(touched ? " (it touched him)" : "")}, {Flat(c.Pos, _mario.GlobalPosition):F1} m from Mario");
    }
    private void OnPackBlast(bool hitMario)
    {
        if (!IsInstanceValid(this) || IsQueuedForDeletion()) return;
        PackBlasts++;
        if (!hitMario) return;
        MarioHits++; _hitPack = true;
        if (!Running || Boss == null || !IsInstanceValid(Boss) || !Boss.BigOneOneHitAStage) return;
        // it has had him: what is left of the pack lets its air out (one already set off blasts for show; one not yet spat never is)
        foreach (var c in _pack)
        {
            if (c.Done) continue;
            if (!c.Spat) { c.Spat = true; c.Blown = true; c.Done = true; continue; }
            if (c.Boo == null || !IsInstanceValid(c.Boo)) continue;
            if (c.Blown) { c.Boo.Harmless = true; continue; }
            c.Blown = true; c.Fizzled = true; PackFizzled++;
            c.Boo.BigFizzle(0.5f);
            EndMark(c, 0.3f);
        }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the pack has HIT Mario at {Time:F2} s -- {PackFizzled} of them let their air out");
    }

    // ---- 30-32: THE BIG ONE'S HOPS ----
    private void BeginHops()
    {
        _hops = Mathf.Max(1, Boss.BigOneHops); _hop = -1; _hopSpots.Clear();
        _restY = _floorY + _boo.BodyReach * _size * 0.6f;                                        // (where a dropped big one comes to rest: SmsBombBoo's own rule)
        _bigPos = _hang; _hopFrom = _hang;
        // their part is done: they go out of the picture as it comes for him, and are back at its blast (ComeBack)
        if (Boss.BigOneKingsLeave) { _kingsOut = true; for (int i = 0; i < _all.Count; i++) if (InIt(_all[i])) LeaveAt(i, Time); }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: full -- it HOPS after Mario, {_hops} time(s), each landing {Boss.HopRadius:F1} m across the middle to its edge; then it blasts {BlastRadius:F1} m about where it stops");
        NextHop();
    }
    /// <summary>A hop begins: its disc lights where it will land -- on Mario, led by his run, its middle kept on the stone.</summary>
    private void NextHop()
    {
        _hop++;
        NextStage(30);
        Vector3 mp = _mario.GlobalPosition, v = _mario.Velocity; mp.Y = _floorY; v.Y = 0f;
        Vector3 spot = mp + v * Mathf.Max(0f, Boss.HopLead);
        Vector3 cd = new Vector3(spot.X - _centre.X, 0f, spot.Z - _centre.Z); float cl = cd.Length(), lim = Mathf.Max(1f, _stoneR - 4f);
        if (cl > lim && cl > 1e-3f) spot = new Vector3(_centre.X + cd.X / cl * lim, _floorY, _centre.Z + cd.Z / cl * lim);
        spot.Y = _floorY;
        _hopTo = new Vector3(spot.X, _restY, spot.Z);
        var secs = Boss.HopSeconds;
        _hopLen = Mathf.Max(0.3f, secs != null && secs.Length > 0 ? secs[Mathf.Min(_hop, secs.Length - 1)] : 1.1f);
        _hopArc = _hop == 0 ? Mathf.Max(0f, Boss.HopFirstHeight) : Mathf.Max(0f, Boss.HopHeight);
        _hopMark = SmsFloorMark.Disc(FxParent, spot, Mathf.Max(2f, Boss.HopRadius), Boss.BigOneMarkColor, "BigOneHopMark");
        _hopMark.Param("fill", 0.22f); _hopMark.Param("edge", 1.0f); _hopMark.Param("edge_m", 0.7f);
        _hopSpots.Add(spot);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: hop {_hop + 1} of {_hops} at {Time:F2} s -- it will land {Flat(spot, mp):F1} m from Mario ({Flat(spot, _centre):F1} m from the middle) in {_hopLen:F2} s");
    }
    /// <summary>The big one's fuse through its hops (0 unlit .. 1 about to blow): from a slow blink on its first to a quick one by its last landing.</summary>
    private float HopFuse(float u) => Mathf.Lerp(0.3f, 0.7f, Mathf.Clamp((_hop + u) / Mathf.Max(1, _hops), 0f, 1f));
    private void HopTick(float t)
    {
        float u = Mathf.Clamp(t / _hopLen, 0f, 1f);
        Vector3 p = _hopFrom.Lerp(_hopTo, u); p.Y += _hopArc * 4f * u * (1f - u);
        _bigPos = p;
        // (its fuse a slow blink through its hops, quicker with each: at the full blink the whole of it was one flat red shape from the fight's
        // camera for three seconds -- its black body and its eyes are to be seen as it comes; solid red is kept for where it sits to blow)
        Boo?.BigPlace(p, _size, HopFuse(u));
        if (_hopMark != null && IsInstanceValid(_hopMark))
        {
            _hopMark.Alpha(Ease(t, 0f, 0.15f));
            _hopMark.Pulse(Mathf.Lerp(0.2f, 0.9f, u) * (0.5f + 0.5f * MathF.Sin(Time * MathF.Tau * Mathf.Lerp(2f, 7f, u))));
        }
        if (u >= 1f) HopLand();
    }
    /// <summary>It lands: the thud, the ring and the dust, and Mario within its disc is hit.</summary>
    private void HopLand()
    {
        HopLandings++;
        _bigPos = _hopTo;
        Vector3 spot = new Vector3(_hopTo.X, _floorY, _hopTo.Z); float radius = Mathf.Max(2f, Boss.HopRadius);
        var parent = FxParent; Color c = Boss.BigOneMarkColor;
        SmsSmashFx.Ring(parent, spot + Vector3.Up * 0.12f, radius * 0.4f, radius * 1.15f, 0.4f, new Color(c.R, c.G, c.B, 0.85f));
        SmsSmashFx.Smoke(parent, spot + Vector3.Up * 0.4f, radius * 0.7f, 22, new Color(0.1f, 0.09f, 0.1f, 0.85f));
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.7f);
        SoundWide(Boss.HopThudSe, Boss.HopThudDb, 0.9f + 0.08f * _hop);
        if (_hopMark != null && IsInstanceValid(_hopMark)) { _hopMark.Alpha(1.8f); _hopMark.FadeOut(0.35f); }
        _hopMark = null;
        Vector3 m = _mario.GlobalPosition; float off = Flat(m, spot);
        bool under = off <= radius * Mathf.Clamp(Boss.HopHitK, 0.3f, 1.2f), hurt = false;
        if (under && !(Boss.BigOneOneHitAStage && _hitBig)) { hurt = HurtMario(spot + Vector3.Up); if (hurt) { _hitBig = true; HopHits++; } }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: hop {_hop + 1} LANDS at {Time:F2} s -- Mario {off:F1} m from its middle (the disc {radius:F1} m): {(hurt ? "HIT" : under ? "under it, not hurt again" : "clear")}");
        if (_hop + 1 < _hops) NextStage(31); else BeginLastSit();
    }
    /// <summary>Its last landing: it sits there, solid red and shaking, the blast's disc lit about it.</summary>
    private void BeginLastSit()
    {
        NextStage(32);
        _blastAt = new Vector3(_hopTo.X, _floorY, _hopTo.Z);
        _mark = SmsFloorMark.Disc(FxParent, _blastAt, BlastRadius, Boss.BigOneMarkColor, "BigOneMark");
        _mark.Param("fill", 0.22f); _mark.Param("edge", 1.0f); _mark.Param("edge_m", 0.8f); _mark.Alpha(1f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: it SITS {Flat(_blastAt, _centre):F1} m from the middle, {Flat(_blastAt, _mario.GlobalPosition):F1} m from Mario -- held {Boss.HopSitSeconds:F1} s, then the blast ({BlastRadius:F1} m about it)");
    }
    private void LastSitTick(float t)
    {
        float h = Mathf.Max(0.2f, Boss.HopSitSeconds);
        Boo?.BigPlace(_bigPos, _size * (1f + 0.03f * MathF.Sin(t * MathF.Tau * 9f)), 1f, 0.16f * Mathf.Clamp(t / h, 0f, 1f));
        if (t < h) return;
        NextStage(3); Dropped = true;
        if (Boo != null)
        {
            _boo.Harmless = Boss.BigOneOneHitAStage && _hitBig;
            _boo.BigDrop(_floorY, BlastRadius, Mathf.Max(1f, Boss.BigOneBlastHeight), Mathf.Max(1f, Boss.BigOneFxScale));
        }
        if (Debug) GD.Print($"[SMS ultimate] {Name}: it BLOWS where it sits -- the blast will reach {BlastRadius:F1} m");
    }

    // ---- 334: WHAT THE FIGHT'S CAMERA SEES OF IT ----
    /// <summary>One of them is to go out of the picture at a second of the ultimate: he fades over LeaveFade and is gone in his teleport's poof
    /// (LeaveTick). The big one's gather (GatherTick) or its blast (ComeBack) brings him back.</summary>
    private void LeaveAt(int who, float at)
    {
        if (who < 0 || who >= _leaveAt.Count || _gone[who]) return;
        _leaveAt[who] = at; _backAt[who] = -1f;
    }
    private void LeaveTick()
    {
        for (int i = 0; i < _all.Count; i++)
        {
            var b = _all[i];
            if (_backAt[i] >= 0f)                                                               // coming back: he fills
            {
                float k = Ease(Time, _backAt[i], _backAt[i] + LeaveFade);
                if (InIt(b)) b.UltFade(k);
                if (k >= 1f) _backAt[i] = -1f;
                continue;
            }
            if (_gone[i] || _leaveAt[i] < 0f || Time < _leaveAt[i]) continue;
            if (!InIt(b)) { _leaveAt[i] = -1f; continue; }
            float g = Ease(Time, _leaveAt[i], _leaveAt[i] + LeaveFade);                          // going: he fades, and the poof where he was
            b.UltFade(1f - g);
            if (g < 1f) continue;
            _gone[i] = true; _leaveAt[i] = -1f; KingsLeft++;
            b.UltPoofOut();
            if (Debug) GD.Print($"[SMS ultimate] {Name}: {b.Name} is OUT OF THE PICTURE at {Time:F2} s (stage {Stage})");
        }
    }
    /// <summary>They are back where they hung (the big one's blast: to laugh at it) -- the teleport's flash and poof, and each fills over
    /// LeaveFade. One still fading as it blew comes back the same way.</summary>
    private void ComeBack()
    {
        _kingsOut = false;
        for (int i = 0; i < _all.Count; i++)
        {
            bool was = _gone[i] || (_leaveAt[i] >= 0f && Time >= _leaveAt[i]);
            _gone[i] = false; _leaveAt[i] = -1f;
            var b = _all[i];
            if (!was || !InIt(b)) continue;
            b.UltFade(0f); b.UltPoofIn(); _backAt[i] = Time; KingsBack++;
        }
        if (Debug && KingsBack > 0) GD.Print($"[SMS ultimate] {Name}: {KingsBack} of him BACK IN THE PICTURE at {Time:F2} s");
    }
    /// <summary>THE BIG ONE IN THE WAY: on its hops, while it lies between the fight's camera and Mario, it is drawn as a screen-door (the Boo's BigSee) --
    /// BigOneSeeThrough of its pixels, thinner again right at the lens -- and it fills as it clears the line. In the way: its middle within 0.9
    /// of its reach of the line from the camera to him (eased out to 1.4), and nearer the camera than he is by half its reach at the least.
    /// (Hopping after him it comes down by the camera that trails him: for the whole of both hops he was not to be seen, nor the disc lit under
    /// him.)</summary>
    private void SeeTick(float dt)
    {
        var boo = Boo;
        if (boo == null) { _see = 1f; return; }
        float thin = Mathf.Clamp(Boss.BigOneSeeThrough, 0.05f, 1f), want = 1f;
        // (only while it HUNTS him -- its hops and its last sit. Through the gather, the feeds and the held beat nothing of it can hurt him, and
        // its swelling is the show: thinned there, full and about to leap, it was a faint veil over the middle)
        bool hunts = Stage == 30 || Stage == 31 || Stage == 32;
        var cam = thin < 0.999f && hunts ? GetViewport()?.GetCamera3D() : null;
        if (cam != null && !boo.BigFizzling)
        {
            Vector3 c = cam.GlobalPosition, p = boo.GlobalPosition, m = _mario.GlobalPosition + Vector3.Up * 0.8f, cm = m - c;
            float len = cm.Length(), r = Mathf.Max(0.5f, boo.BodyReach * boo.BigSize);
            if (len > 0.5f)
            {
                Vector3 dir = cm / len; float along = (p - c).Dot(dir);
                if (along < len)
                {
                    float off = (p - (c + dir * Mathf.Max(0f, along))).Length();
                    float k = (1f - Mathf.SmoothStep(0.9f * r, 1.4f * r, off)) * Mathf.Clamp((len - along) / (0.5f * r), 0f, 1f);
                    float close = Mathf.Clamp(1f - ((p - c).Length() - r) / 4f, 0f, 1f);         // (the camera within 4 m of its skin, or inside it)
                    want = Mathf.Lerp(1f, thin * Mathf.Lerp(1f, 0.45f, close), k);
                }
            }
        }
        _see = Mathf.MoveToward(_see, want, dt / Mathf.Max(0.02f, Boss.BigOneSeeSeconds));
        boo.BigSee = _see;
        if (_see < SeeLeast) SeeLeast = _see;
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
        // 334: the spiral's Boos still in the air come down on their own (called off: they are gone at once); what is left of the pack lets its
        // air out; the hop's disc goes
        bool mercy = Boss != null && IsInstanceValid(Boss) && Boss.BigOneOneHitAStage;
        foreach (var s in _spiral)
        {
            if (s.Boo == null || !IsInstanceValid(s.Boo)) continue;
            if (aborted) s.Boo.VanishIfSpat(); else if (mercy && _hitSpiral) s.Boo.Harmless = true;
        }
        foreach (var c in _pack)
        {
            EndMark(c, 0.3f);
            if (c.Boo == null || !IsInstanceValid(c.Boo)) continue;
            if (!c.Blown && c.Boo.State == SmsBombBoo.Phase.Big) { c.Blown = true; c.Fizzled = true; c.Boo.BigFizzle(0.5f); }
            else if (aborted || (mercy && _hitPack)) c.Boo.Harmless = true;
        }
        if (_hopMark != null && IsInstanceValid(_hopMark)) { _hopMark.FadeOut(0.3f); _hopMark = null; }
        if (Boo != null)
        {
            _boo.Blasted -= OnBlasted;
            if (aborted && !Blasted) { _boo.BigFizzle(0.8f); Fizzled = true; }                   // called off (the real one was hit): the air goes out of it
        }
    }
}
