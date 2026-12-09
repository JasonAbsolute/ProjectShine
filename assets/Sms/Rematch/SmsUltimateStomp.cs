using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 324: THE DOUBLE STOMP -- phase 2's attack for the two of him in the big one's place (Jaysonn: "i think we can think of one new one for
/// the second phase the bomb one is kinda lame in the 2 boo phase"; of the ideas put to him: "Build the Double Stomp for phase 2"). One of
/// <see cref="SmsUltimate"/>'s kinds; the duo's alone. Its stages:
///   0  the gather (StompGatherSeconds): they laugh, their crowns glow, and they are gone.
///   1  the SLAMS: StompRounds rounds, each of them slamming once a round, turn and turn about. A slam: he comes in at his hover over a
///      spot -- Mario's, led by StompLead of his run -- and a CIRCLE lights on the floor under him: that is where he lands. He rears up
///      (StompRise), and StompTells seconds after the circle lit he DROPS. Mario inside the circle as he lands (less the grace of
///      StompHitK) is crushed. The landing sends a RING OF GHOST FIRE out across the whole floor at StompRingSpeed: Mario on the floor
///      as its band passes -- his feet under StompRingHitHeight -- is burned; a jump clears it. He lies squashed StompSitSeconds, springs
///      up and is gone. StompBreaths: the seconds from one slam's landing to the next one's circle lighting -- the time Mario needs to
///      come down from his jump over the ring (with less, the circle lights on a Mario who is still in the air and he lands with no
///      time left to run out of it). Then the FINALE (StompFinale): BOTH come down at once, side by side, into ONE big circle
///      (StompFinaleRadius) -- run for its edge -- and one ring goes out from the pair.
///   2  the after: once the last has gone they come back in over the arena, laugh, and -- the last ring off the stone -- go back to their
///      waits.
/// Neither can be hit through it. Their tongues are drawn in for it (a tongue that hangs five metres under him would go through the floor).
/// One of them that comes between the camera and Mario goes see-through (StompHideOpacity): he is big, and Mario has to be seen.
/// </summary>
public partial class SmsUltimateStomp : SmsUltimate
{
    public override string KindName => "Stomp";
    private const string WaitClip = "btelesa_wait", ShaderPath = "res://assets/Sms/Rematch/StompRing.gdshader", NoisePath = "res://assets/Sms/Rematch/Sky/lm_gaku_fire01.png";
    private const float AppearSeconds = 0.14f, LeaveSeconds = 0.38f, LeaveHop = 3f, RingStartK = 0.55f, MarioHalf = 0.3f, TongueIn = 0.15f, BodyRadius = 3.4f;
    private const int RingSegments = 128;

    private sealed class Slam
    {
        public int Index, Round; public SmsKingBooRematch Who; public float LockAt, LandAt, Tell, Radius, Side, Thin;
        public Vector3 Spot, Place; public float Yaw; public SmsFloorMark Mark; public bool Own;
        public Slam With;                                                   // (the finale: the slam whose circle this one shares -- he lands beside him in it)
        public bool Locked, Dropping, Landed, Leaving, Gone, Crushed;
    }
    private sealed class Ring
    {
        public int Id; public Node3D Root; public ShaderMaterial Flame, Glow; public Vector3 At; public float R, PrevR, Age, End, Arm; public bool Hit;
    }
    private readonly List<Slam> _slams = new(); private readonly List<Ring> _rings = new(); private readonly List<Vector3> _back = new();
    private Shader _shader; private Texture2D _noise; private ArrayMesh _mesh;
    private bool _poofedOut, _cameBack; private int _ringIds;

    // ---- for the drives ----
    public int Rounds => Mathf.Clamp(Boss.StompRounds, 1, 6);
    public bool Finale => Boss.StompFinale && _all.Count >= 2;
    public float Radius => Mathf.Max(1.5f, Boss.StompRadius);
    public float FinaleRadius => Mathf.Max(Radius, Boss.StompFinaleRadius);
    public float FinaleApart => Mathf.Clamp(Boss.StompFinaleApart, 4f, 14f);
    private float HitK => Mathf.Clamp(Boss.StompHitK, 0.5f, 1f);
    public float HitRadius => Radius * HitK;
    public float Drop => Mathf.Clamp(Boss.StompDropSeconds, 0.06f, 0.5f);
    public float Sit => Mathf.Clamp(Boss.StompSitSeconds, 0.05f, 2f);
    public float RingSpeed => Mathf.Max(2f, Boss.StompRingSpeed);
    public float RingWidth => Mathf.Clamp(Boss.StompRingWidth, 0.3f, 6f);
    /// <summary>How far either side of the ring's own radius Mario is in its band (half its width and his own half).</summary>
    public float RingHalf => RingWidth * 0.5f + MarioHalf;
    public float RingHitHeight => Mathf.Max(0.2f, Boss.StompRingHitHeight);
    public int SlamCount => _slams.Count;
    public int SlamsMade { get; private set; }
    public int CirclesMade { get; private set; }
    public int Crushes { get; private set; }
    public int RingHits { get; private set; }
    public int RingsMade { get; private set; }
    public bool CameBack => _cameBack;
    /// <summary>The slam being wound up now (its circle lit, he not yet down): its number, or -1.</summary>
    public int SlamNow { get { foreach (var s in _slams) if (s.Locked && !s.Landed) return s.Index; return -1; } }
    public Vector3 SlamSpot(int i) => i >= 0 && i < _slams.Count ? _slams[i].Spot : Vector3.Zero;
    public Vector3 SlamPlace(int i) => i >= 0 && i < _slams.Count ? _slams[i].Place : Vector3.Zero;
    public float SlamRadius(int i) => i >= 0 && i < _slams.Count ? _slams[i].Radius : 0f;
    public float SlamHitRadius(int i) => i >= 0 && i < _slams.Count ? _slams[i].Radius * HitK : 0f;
    public float SlamLockAt(int i) => i >= 0 && i < _slams.Count ? _slams[i].LockAt : -1f;
    public float SlamLandAt(int i) => i >= 0 && i < _slams.Count ? _slams[i].LandAt : -1f;
    public float SlamTell(int i) => i >= 0 && i < _slams.Count ? _slams[i].Tell : -1f;
    public bool SlamLocked(int i) => i >= 0 && i < _slams.Count && _slams[i].Locked;
    public bool SlamLanded(int i) => i >= 0 && i < _slams.Count && _slams[i].Landed;
    public bool SlamGone(int i) => i >= 0 && i < _slams.Count && _slams[i].Gone;
    public bool SlamCrushed(int i) => i >= 0 && i < _slams.Count && _slams[i].Crushed;
    /// <summary>Whether a slam shares another's circle (the finale's second: he lands beside the first in it).</summary>
    public bool SlamShares(int i) => i >= 0 && i < _slams.Count && _slams[i].With != null;
    public float SlamThin(int i) => i >= 0 && i < _slams.Count ? _slams[i].Thin : 0f;
    public int SlamRound(int i) => i >= 0 && i < _slams.Count ? _slams[i].Round : -1;
    public string SlamWho(int i) => i >= 0 && i < _slams.Count && _slams[i].Who != null && IsInstanceValid(_slams[i].Who) ? _slams[i].Who.Name : "";
    /// <summary>The slams' clock: seconds since the first round began (a slam's LockAt and LandAt are on it); -1 outside the slams.</summary>
    public float SlamClock => Stage == 1 ? StageTime : -1f;
    /// <summary>Whether one of him (by his node's name) is in a slam's blow now: from his drop to his going.</summary>
    public bool BlowOn(string who) { foreach (var s in _slams) if (s.Dropping && !s.Gone && s.Who != null && IsInstanceValid(s.Who) && s.Who.Name == who) return true; return false; }
    public int RingCount => _rings.Count;
    public int RingId(int i) => i >= 0 && i < _rings.Count ? _rings[i].Id : -1;
    public Vector3 RingAt(int i) => i >= 0 && i < _rings.Count ? _rings[i].At : Vector3.Zero;
    public float RingRadius(int i) => i >= 0 && i < _rings.Count ? _rings[i].R : -1f;
    /// <summary>The radius a ring burns from (inside it is the slam's own reach: the ring comes out from under him).</summary>
    public float RingArm(int i) => i >= 0 && i < _rings.Count ? _rings[i].Arm : 0f;
    public bool RingSpent(int i) => i >= 0 && i < _rings.Count && _rings[i].Hit;

    private static float Pick(float[] list, int i, float otherwise) => list == null || list.Length == 0 ? otherwise : list[Mathf.Min(i, list.Length - 1)];
    private string Clip => Boss.StompOwnClip;

    protected override void OnBegin()
    {
        _shader = ResourceLoader.Exists(ShaderPath) ? GD.Load<Shader>(ShaderPath) : null;
        _noise = ResourceLoader.Exists(NoisePath) ? GD.Load<Texture2D>(NoisePath) : null;
        if (_shader == null) GD.PushWarning($"[SMS ultimate] {Name}: no {ShaderPath} -- the rings are plain bands");
        _mesh = RingMesh(RingSegments);
        Chorus(bossClip: false, fakeClips: false);
        foreach (var b in _all) b.UltGlow(Boss.StompRingColorDeep, 1.6f);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: the DOUBLE STOMP -- {_all.Count} of him, {Rounds} round(s){(Finale ? " and the finale" : "")}; the circle {Radius:F1} m in radius (his body reaches {HitRadius:F1}){(Finale ? $", the finale's {FinaleRadius:F1} (they reach {FinaleRadius * HitK:F1})" : "")}; the ring {RingSpeed:F0} m/s, its band {RingWidth:F1} m wide, burning under {RingHitHeight:F1} m");
    }

    /// <summary>A ring of unit radius, its vertices all on the circle: StompRing.gdshader puts them where the ring is now -- by their UV's v
    /// up the flames, or across the band on the floor.</summary>
    private static ArrayMesh RingMesh(int segs)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        for (int i = 0; i < segs; i++)
        {
            float a0 = i * MathF.Tau / segs, a1 = (i + 1) * MathF.Tau / segs, u0 = i / (float)segs, u1 = (i + 1) / (float)segs;
            Vector3 p0 = new(MathF.Cos(a0), 0f, MathF.Sin(a0)), p1 = new(MathF.Cos(a1), 0f, MathF.Sin(a1));
            st.SetUV(new Vector2(u0, 0f)); st.AddVertex(p0); st.SetUV(new Vector2(u1, 0f)); st.AddVertex(p1); st.SetUV(new Vector2(u1, 1f)); st.AddVertex(p1);
            st.SetUV(new Vector2(u0, 0f)); st.AddVertex(p0); st.SetUV(new Vector2(u1, 1f)); st.AddVertex(p1); st.SetUV(new Vector2(u0, 1f)); st.AddVertex(p0);
        }
        return st.Commit();
    }

    protected override void Tick(float dt)
    {
        float t = StageTime;
        switch (Stage)
        {
            case 0: GatherTick(t); break;
            case 1: SlamsTick(t, dt); break;
            case 2: AfterTick(t); break;
        }
        RingsTick(dt);
    }

    // ---- 0: the gather: the chorus, the crowns, and gone ----
    private void GatherTick(float t)
    {
        float g = Mathf.Max(0.8f, Boss.StompGatherSeconds);
        float tOut = 0.4f * g, tGone = 0.75f * g;
        if (t < tGone)
        {
            float k = Ease(t, tOut, tGone), flare = 1.6f * (1f - Ease(t, 0f, tGone));
            foreach (var b in _all) if (InIt(b)) { b.UltFade(1f - k); b.UltGlow(Boss.StompRingColorDeep, flare); }
        }
        else if (!_poofedOut)
        {
            _poofedOut = true;
            // (gone: and their tongues drawn in while nobody sees it -- he comes down on his underside, and his tongue hangs far under it)
            foreach (var b in _all) if (InIt(b)) { b.UltPoofOut(); b.UltFade(0f); b.UltGlow(Boss.StompRingColorDeep, 0f); b.UltHittable(false); b.UltClip(WaitClip); b.UltTongue(TongueIn, 1f); }
        }
        if (t >= g) { NextStage(1); BeginSlams(); }
    }

    // ---- 1: the slams ----
    /// <summary>The slams laid out on the slams' clock: who, in which round, when his circle lights and when he lands. Who goes first is drawn
    /// afresh. One of him is through with his last slam before his next begins.</summary>
    private void BeginSlams()
    {
        _slams.Clear();
        var them = new List<SmsKingBooRematch>();
        foreach (var b in _all) if (InIt(b)) them.Add(b);
        if (them.Count == 0) { NextStage(2); return; }
        int n = them.Count, first = _rng.Next(n);
        float land = 0f, through = Sit + LeaveSeconds + 0.1f;
        // the rounds: one after another. A slam's circle lights the round's BREATH after the slam before it landed -- time enough for Mario
        // to come down from his jump over that one's ring before he has a circle to run out of
        for (int r = 0; r < Rounds; r++)
            for (int i = 0; i < n; i++)
            {
                float tell = Mathf.Max(0.35f, Pick(Boss.StompTells, r, 0.9f)), breath = Mathf.Max(0f, Pick(Boss.StompBreaths, r, 0.6f));
                int k = _slams.Count;
                land = k == 0 ? tell + 0.1f : land + breath + tell;
                if (k >= n) land = Mathf.Max(land, _slams[k - n].LandAt + through + tell);                // (he is through with his last one first)
                _slams.Add(new Slam { Index = k, Round = r, Who = them[(first + i) % n], Tell = tell, Radius = Radius, LandAt = land, LockAt = land - tell });
            }
        // the FINALE: both at once, side by side, into one big circle
        if (Finale && n >= 2)
        {
            float tell = Mathf.Max(0.35f, Boss.StompFinaleTell), breath = Mathf.Max(0f, Pick(Boss.StompBreaths, Rounds, 0.6f));
            int k0 = _slams.Count;
            land = k0 == 0 ? tell + 0.1f : land + breath + tell;
            for (int j = Mathf.Max(0, k0 - n); j < k0; j++) land = Mathf.Max(land, _slams[j].LandAt + through + tell);
            Slam lead = null;
            for (int i = 0; i < n; i++)
            {
                // (side by side across the camera's view, about the circle's middle)
                float side = n == 1 ? 0f : Mathf.Lerp(-0.5f, 0.5f, i / (float)(n - 1));
                var s = new Slam { Index = _slams.Count, Round = Rounds, Who = them[(first + i) % n], Tell = tell, Radius = FinaleRadius, Side = side, LandAt = land, LockAt = land - tell, With = lead };
                lead ??= s;
                _slams.Add(s);
            }
        }
        if (Debug)
        {
            var list = new List<string>(); foreach (var s in _slams) list.Add($"{s.Who.Name} {s.LockAt:F2}>{s.LandAt:F2}");
            GD.Print($"[SMS ultimate] {Name}: {_slams.Count} slam(s) (who, his circle's light > his landing, seconds): {string.Join(", ", list)}");
        }
    }
    private void SlamsTick(float t, float dt)
    {
        bool all = true;
        foreach (var s in _slams)
        {
            if (s.Gone) continue;
            all = false;
            if (!InIt(s.Who)) { LetGo(s); continue; }                                                     // (he is out of it: his slam is let go)
            if (!s.Locked) { if (t < s.LockAt) continue; Lock(s); }
            // (between the camera and Mario he goes see-through; back to solid as he clears the line)
            s.Thin = Mathf.MoveToward(s.Thin, Hides(s.Who) ? 1f : 0f, dt / 0.12f);
            if (!s.Landed) { if (t >= s.LandAt) Land(s); else WindTick(s, t - s.LockAt); }
            if (s.Landed) DownTick(s, t - s.LandAt);
        }
        if (all) NextStage(2);
    }
    private void LetGo(Slam s)
    {
        if (s.Mark != null && IsInstanceValid(s.Mark) && !s.Mark.Fading) s.Mark.FadeOut(0.15f);
        s.Mark = null; s.Gone = true;
    }
    /// <summary>Whether one of him is BETWEEN the camera and Mario: his body (as he is squashed now) across the line from the lens to
    /// Mario's middle.</summary>
    private bool Hides(SmsKingBooRematch b)
    {
        var cam = GetViewport()?.GetCamera3D(); if (cam == null) return false;
        Vector3 c = cam.GlobalPosition, m = _mario.GlobalPosition + Vector3.Up * 0.8f, k = b.BodyPoint, cm = m - c;
        float len2 = cm.LengthSquared(); if (len2 < 1f) return false;
        float u = (k - c).Dot(cm) / len2;
        if (u <= 0.05f || u >= 1f) return false;
        Vector3 off = k - (c + cm * u), sc = b.Scale;
        // (his body is a ball squashed as his node is scaled: the miss, measured in his own radii, flat and up)
        float flat = new Vector2(off.X, off.Z).Length() / (BodyRadius * Mathf.Max(0.1f, sc.X)), up = off.Y / (BodyRadius * Mathf.Max(0.1f, sc.Y));
        return flat * flat + up * up < 1.25f * 1.25f;
    }
    private float Shown(Slam s, float alpha) => alpha * Mathf.Lerp(1f, Mathf.Clamp(Boss.StompHideOpacity, 0.15f, 1f), s.Thin);
    /// <summary>His circle lights: on Mario's spot, led by StompLead of his run over the tell, its middle kept on the stone. He comes in over
    /// it at his hover, facing the camera, and begins to rear up. (The finale's second has no circle of his own: he comes in beside the
    /// first, over the same one.)</summary>
    private void Lock(Slam s)
    {
        s.Locked = true;
        Vector3 mp = _mario.GlobalPosition, v = _mario.Velocity; mp.Y = _floorY; v.Y = 0f;
        if (v.Length() > 12f) v = v.Normalized() * 12f;
        Vector3 fwd = CameraForwardFlat(), right = new Vector3(-fwd.Z, 0f, fwd.X);
        if (s.With != null && s.With.Locked) s.Spot = s.With.Spot;
        else
        {
            Vector3 spot = mp + v * (Mathf.Clamp(Boss.StompLead, 0f, 1f) * s.Tell);
            Vector3 off = spot - _centre; off.Y = 0f;
            float lim = Mathf.Max(1f, _stoneR - s.Radius * 0.6f);
            if (off.Length() > lim) spot = _centre + off.Normalized() * lim;
            spot.Y = _floorY; s.Spot = spot;
            s.Mark = SmsFloorMark.Disc(FxParent, spot, s.Radius, Boss.StompMarkColor, "StompMark");
            s.Mark.Param("fill", 0.12f); s.Mark.Param("edge", 1f); s.Mark.Param("edge_m", 0.45f);
        }
        s.Place = s.Spot + right * (s.Side * FinaleApart); s.Place.Y = _floorY;
        s.Yaw = MathF.Atan2(-fwd.X, -fwd.Z);
        var b = s.Who;
        b.UltSquash(1f, 1f); b.UltFade(0f); b.UltHittable(false);
        b.UltPlace(new Vector3(s.Place.X, _floorY + _hover, s.Place.Z), s.Yaw);
        s.Own = b.UltStretch(Clip, "", "up", Mathf.Max(0.1f, s.Tell - Mathf.Min(Drop, s.Tell * 0.5f)));
        if (!s.Own) b.UltClip(WaitClip);
        b.UltSound(Boss.StompAppearSe, Boss.StompDb, 1f + 0.05f * s.Round);
        if (Debug) GD.Print($"[SMS ultimate] {Name}: slam {s.Index + 1} of {_slams.Count} ({(s.Round >= Rounds ? "the finale" : $"round {s.Round + 1}")}, {b.Name}{(s.With != null ? $", beside slam {s.With.Index + 1} in its circle" : "")}): the circle {s.Radius:F1} m in radius lights {Flat(s.Spot, mp):F1} m from Mario (he runs {v.Length():F1} m/s), he lands in {s.Tell:F2} s");
    }
    /// <summary>From the circle's light to the landing: he fades in, draws himself up -- rising, taller and thinner, a shiver at the top --
    /// and drops, stretched, gathering speed.</summary>
    private void WindTick(Slam s, float at)
    {
        var b = s.Who;
        float drop = Mathf.Min(Drop, s.Tell * 0.5f), wind = Mathf.Max(0.05f, s.Tell - drop), rise = Mathf.Max(0f, Boss.StompRise);
        float y, wide, tall, k;
        if (at < wind)
        {
            k = at / wind;
            float st = Ease(at, wind * 0.3f, wind);
            y = _hover + rise * (1f - (1f - k) * (1f - k));                                               // up fast, slowing: he hangs at the top
            wide = Mathf.Lerp(1f, 0.9f, st); tall = Mathf.Lerp(1f, 1.14f, st);
            if (k > 0.7f) y += 0.07f * MathF.Sin(at * 70f) * (k - 0.7f) / 0.3f;
            b.UltGlow(Boss.StompRingColorDeep, 0.5f + 1.1f * k * k);
        }
        else
        {
            if (!s.Dropping)
            {
                s.Dropping = true;
                if (s.Own) b.UltStretch(Clip, "up", "back", drop);
                b.UltSound(Boss.StompDropSe, Boss.StompDb, 1.1f + 0.05f * s.Round);
            }
            k = Mathf.Clamp((at - wind) / drop, 0f, 1f);
            wide = Mathf.Lerp(0.9f, 0.8f, k); tall = Mathf.Lerp(1.14f, 1.3f, k);
            y = Mathf.Lerp(_hover + rise, RestHeight * 1.3f, k * k);
            b.UltGlow(Boss.StompRingColor, 1.6f);
        }
        b.UltSquash(wide, tall); b.UltFade(Shown(s, Ease(at, 0f, AppearSeconds)));
        b.UltPlace(new Vector3(s.Place.X, _floorY + y, s.Place.Z), s.Yaw);
        if (s.Mark != null && IsInstanceValid(s.Mark) && !s.Mark.Fading)
        {
            float q = Mathf.Clamp(at / s.Tell, 0f, 1f);
            s.Mark.Alpha(Ease(at, 0f, 0.08f) * Mathf.Lerp(0.8f, 1f, q)); s.Mark.Pulse(0.2f + 0.7f * q * q); s.Mark.Param("fill", Mathf.Lerp(0.12f, 0.4f, q * q));
        }
    }
    /// <summary>How high over the floor his middle rests when he is down, at his own height (his underside then sits on the stone).</summary>
    private float RestHeight => Mathf.Max(0.2f, Boss.StompRestHeight);
    /// <summary>He lands: the thud, the dust and a flash of light from under him. The one whose circle it is: the circle goes out, the
    /// shake; Mario inside their reach is crushed; and the ring of ghost fire sets out.</summary>
    private void Land(Slam s)
    {
        s.Landed = true; SlamsMade++;
        var b = s.Who;
        Color c = Boss.StompRingColor;
        b.UltSound(Boss.StompLandSe, Boss.StompDb, 0.92f + 0.04f * s.Round);
        b.UltGlow(c, 1.8f);
        var parent = FxParent;
        if (parent != null)
        {
            SmsSmashFx.Ring(parent, new Vector3(s.Place.X, _floorY, s.Place.Z), Radius * 0.7f, Radius * 1.8f, 0.3f, new Color(c.R, c.G, c.B, 0.9f));
            int puffs = Mathf.Clamp(Boss.StompDustPuffs, 0, 24);
            if (puffs > 0) SmsSmashFx.Smoke(parent, new Vector3(s.Place.X, _floorY, s.Place.Z), Radius, puffs, new Color(0.8f, 0.78f, 0.86f, 0.5f));
        }
        if (s.With != null) return;
        CirclesMade++;
        if (s.Mark != null && IsInstanceValid(s.Mark)) { s.Mark.Pulse(1f); s.Mark.Param("fill", 0.9f); s.Mark.FadeOut(0.25f); s.Mark = null; }
        Vector3 mp = _mario.GlobalPosition;
        float off = Flat(mp, s.Spot), feet = mp.Y - _floorY, reach = s.Radius * HitK;
        float shake = Mathf.Max(0f, Boss.StompShake) * (s.Round >= Rounds ? 1.35f : 1f);
        Vector3 from = new Vector3(s.Spot.X, mp.Y, s.Spot.Z);
        if (off < 0.3f) from += CameraForwardFlat() * 0.5f;                                               // (dead on its middle: he is thrown toward the camera)
        if (off <= reach && feet < 7f && HurtMario(from))
        {
            s.Crushed = true; Crushes++; shake *= 1.3f;
            if (Debug) GD.Print($"[SMS ultimate] {Name}: slam {s.Index + 1} CRUSHES Mario ({off:F1} m from its circle's middle; it reaches {reach:F1})");
        }
        if (shake > 0.001f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, shake);
        MakeRing(s);
    }
    /// <summary>Down: flat at once, then swelling back with a wobble while he lies there; then he springs up, drawn tall again, fades and
    /// is gone.</summary>
    private void DownTick(Slam s, float at)
    {
        var b = s.Who;
        float sit = Sit, sq = Mathf.Clamp(Boss.StompSquash, 0.3f, 1f);
        float u = Mathf.Max(0f, at - 0.05f);
        float lying = at < 0.05f ? Mathf.Lerp(1.3f, sq, at / 0.05f) : sq + (0.85f - sq) * 0.6f * (1f - MathF.Exp(-u * 9f)) + 0.07f * MathF.Exp(-u * 7f) * MathF.Sin(u * 34f);
        float tall = lying, hop = 0f, alpha = 1f;
        if (at >= sit)
        {
            if (!s.Leaving) { s.Leaving = true; b.UltSound(Boss.StompGoneSe, Boss.StompDb - 2f, 1f); }
            float k = Mathf.Clamp((at - sit) / LeaveSeconds, 0f, 1f);
            tall = Mathf.Lerp(lying, 1.2f, Ease(k, 0f, 0.6f)); hop = LeaveHop * k * (2f - k);
            alpha = 1f - Ease(k, 0.15f, 1f);
            if (k >= 1f)
            {
                s.Gone = true;
                b.UltFade(0f); b.UltGlow(Boss.StompRingColorDeep, 0f); b.UltSquash(1f, 1f); b.UltClip(WaitClip);
                return;
            }
        }
        float wide = Mathf.Clamp(1f / MathF.Sqrt(Mathf.Max(0.2f, tall)), 0.8f, 1.2f);                    // (no wider: in the finale the two lie side by side)
        b.UltSquash(wide, tall); b.UltFade(Shown(s, alpha));
        b.UltGlow(Boss.StompRingColor, 1.8f * (1f - Ease(at, 0f, 0.35f)));
        b.UltPlace(new Vector3(s.Place.X, _floorY + RestHeight * tall + hop, s.Place.Z), s.Yaw);
    }

    // ---- the rings of ghost fire ----
    private void MakeRing(Slam s)
    {
        var parent = FxParent; if (parent == null) return;
        var root = new Node3D { Name = "StompRing", TopLevel = true };
        parent.AddChild(root);
        root.GlobalPosition = new Vector3(s.Spot.X, _floorY + 0.06f, s.Spot.Z);
        float arm = s.Radius * HitK;
        var r = new Ring { Id = ++_ringIds, Root = root, At = new Vector3(s.Spot.X, _floorY, s.Spot.Z), R = arm * RingStartK, Arm = arm, End = Flat(s.Spot, _centre) + _stoneR + 1.5f };
        r.PrevR = r.R;
        r.Glow = RingPart(root, "Glow", true); r.Flame = RingPart(root, "Flame", false);
        _rings.Add(r); RingsMade++;
        ShowRing(r, 0f);
    }
    private ShaderMaterial RingPart(Node3D root, string name, bool band)
    {
        var mi = new MeshInstance3D { Name = name, Mesh = _mesh, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(new Vector3(-90f, -1f, -90f), new Vector3(180f, 10f, 180f)) };
        ShaderMaterial mat = null;
        if (_shader != null)
        {
            mat = new ShaderMaterial { Shader = _shader, RenderPriority = band ? 2 : 3 };
            mat.SetShaderParameter("floor_band", band ? 1f : 0f);
            mat.SetShaderParameter("height", Mathf.Max(0.2f, Boss.StompRingFlames)); mat.SetShaderParameter("width", band ? RingWidth * 1.9f : RingWidth);
            mat.SetShaderParameter("color_a", new Vector3(Boss.StompRingColor.R, Boss.StompRingColor.G, Boss.StompRingColor.B));
            mat.SetShaderParameter("color_b", new Vector3(Boss.StompRingColorDeep.R, Boss.StompRingColorDeep.G, Boss.StompRingColorDeep.B));
            mat.SetShaderParameter("noise_tex", _noise);
            mat.SetShaderParameter("stone_centre", _centre); mat.SetShaderParameter("stone_radius", _stoneR);
            mat.SetShaderParameter("alpha", 0f);
            mi.MaterialOverride = mat;
        }
        else
        {
            Color c = Boss.StompRingColor;
            mi.MaterialOverride = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, AlbedoColor = new Color(c.R, c.G, c.B, 0.5f) };
            mi.Visible = !band;
        }
        root.AddChild(mi);
        return mat;
    }
    private void ShowRing(Ring r, float alpha)
    {
        if (r.Root == null || !IsInstanceValid(r.Root)) return;
        if (r.Flame != null) { r.Flame.SetShaderParameter("radius", r.R); r.Flame.SetShaderParameter("alpha", alpha); }
        if (r.Glow != null) { r.Glow.SetShaderParameter("radius", r.R); r.Glow.SetShaderParameter("alpha", alpha * 0.8f); }
        if (r.Flame == null) r.Root.Scale = new Vector3(r.R, Mathf.Max(0.2f, Boss.StompRingFlames), r.R);            // (no shader: the plain band, scaled)
    }
    /// <summary>Every ring spreads at StompRingSpeed, to the far rim and off; Mario on the floor where its band is -- between where it was a
    /// frame ago and where it is now -- is burned, once a ring. It burns from the edge of the slam's own reach outward.</summary>
    private void RingsTick(float dt)
    {
        if (_rings.Count == 0) return;
        Vector3 mp = _mario.GlobalPosition;
        float feet = mp.Y - _floorY, half = RingHalf, top = RingHitHeight;
        bool onStone = Flat(mp, _centre) <= _stoneR + 0.5f;
        for (int i = _rings.Count - 1; i >= 0; i--)
        {
            var r = _rings[i];
            r.Age += dt; r.PrevR = r.R; r.R += RingSpeed * dt;
            if (r.R >= r.End) { if (r.Root != null && IsInstanceValid(r.Root)) r.Root.QueueFree(); _rings.RemoveAt(i); continue; }
            // (it comes up out from under him as it reaches the edge of his reach, and dies away past the far rim)
            ShowRing(r, Ease(r.R, r.Arm * 0.8f, r.Arm) * (1f - Ease(r.R, r.End - 3f, r.End)));
            if (r.Hit || r.R < r.Arm || !onStone || feet >= top) continue;
            float d = Flat(mp, r.At);
            if (d < r.PrevR - half || d > r.R + half) continue;
            if (HurtMario(new Vector3(r.At.X, mp.Y, r.At.Z)))
            {
                r.Hit = true; RingHits++;
                SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, 0.4f);
                if (Debug) GD.Print($"[SMS ultimate] {Name}: ring {r.Id} BURNS Mario ({d:F1} m from its middle, its radius {r.R:F1}; his feet {feet:F2} m up, it burns under {top:F1})");
            }
        }
    }
    private void FreeRings()
    {
        foreach (var r in _rings) if (r.Root != null && IsInstanceValid(r.Root)) r.Root.QueueFree();
        _rings.Clear();
    }

    // ---- 2: after: back over the arena, laughing; over once the last ring is off the stone ----
    private void AfterTick(float t)
    {
        if (!_cameBack)
        {
            _cameBack = true;
            if (_back.Count == 0) _back.AddRange(ReturnSpots(Mathf.Clamp(Boss.StompReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f))));
            for (int i = 0; i < _all.Count; i++)
            {
                var b = _all[i]; if (!InIt(b)) continue;
                b.UltSquash(1f, 1f); b.UltTongue(Boss.TongueStretch, 1f);
                b.UltPlace(_back[i % _back.Count], b.UltYaw); b.UltFace(_mario.GlobalPosition);
                b.UltHittable(false); b.UltGlow(Boss.StompRingColorDeep, 0f); b.UltFade(0f); b.UltClip(WaitClip);
                b.UltPoofIn();
            }
            Chorus();
        }
        foreach (var b in _all) if (InIt(b)) b.UltFade(Ease(t, 0f, 0.3f));
        if (t >= Mathf.Max(0.4f, Boss.StompAfterSeconds) && _rings.Count == 0) Finish();
    }

    protected override void OnOver(bool aborted)
    {
        foreach (var s in _slams) if (s.Mark != null && IsInstanceValid(s.Mark) && !s.Mark.Fading) s.Mark.FadeOut(0.2f);
        _slams.Clear();
        FreeRings();
        if (!aborted) return;
        // called off (someone is gone): whoever is still in it is put back over the arena as he is, shown
        if (!_cameBack && _mario != null && IsInstanceValid(_mario))
        {
            var spots = ReturnSpots(Mathf.Clamp(Boss.StompReturnRadius, 6f, Mathf.Max(6f, _stoneR - 3f)));
            for (int i = 0; i < _all.Count; i++) if (InIt(_all[i])) _all[i].UltPlace(spots[i % spots.Count], _all[i].UltYaw);
        }
        foreach (var b in _all) if (InIt(b)) { b.UltSquash(1f, 1f); b.UltFade(1f); b.UltGlow(Boss.StompRingColorDeep, 0f); b.UltClip(WaitClip); }
    }
}
