using Godot;
using System;

/// <summary>
/// SMS 386: ONE OF THE CAVE'S THREE STONE PIRANHA HEADS, WOKEN (Jaysonn, of the attacks put to him after playtest 8: "8 for sure
/// would be really cool"; the plaza's goop Piranhas are the game's own: a head that spits goop until water is put down its
/// throat). The heads are the cave's scenery, on its ledge: <c>tools/cave/gen_petey_cave.gd</c> builds each one's UPPER JAW apart,
/// on a node of its own at the head's middle (<c>HeadJaw0..2</c>, the group <c>sms_cave_head_jaw</c>), and this works that node.
///
/// Asleep it is the stone it was. WOKEN by the cave's Petey (<see cref="SmsPeteyCaveBoss"/>: the roar that opens his last
/// round, and then his nerve CaveStoneHeads while he hangs over the cave's middle) it shakes its
/// dust off, goop wells up in its mouth and glows, and it GNASHES. Every <see cref="SpitSeconds"/> it SHUTS ITS MOUTH, A
/// BUBBLE OF GOOP SWELLS AT ITS LIPS, and it SNAPS OPEN: the bubble leaves it as a ball for the place Mario stands on (the
/// boss makes the ball -- the goop ball of his volleys, with its own dark patch on the sand -- where the bubble was and of
/// its size). FLUDD'S WATER ON IT (a ball round the whole head, on the hose's own layer)
/// WASHES THE GOOP OUT OF IT: it breaks its spit off, the goop in its mouth shrinks with every drop, and <see cref="ShutDrops"/>
/// drops SHUT IT -- it claps its jaws together and is stone again, and stays shut until the boss lets it sleep. Its goop's
/// colours are the goop layer's own, handed down by the boss.
/// </summary>
public partial class SmsPeteyStoneHead : Node3D
{
    public enum Mode { Asleep, Waking, Awake, Spitting, Shut }

    public SmsPeteyCaveBoss Boss;
    /// <summary>The arena's node that carries its upper jaw, at the head's middle; the axis from cheek to cheek that jaw turns
    /// about (a negative turn opens it), the way the head faces, and its radius -- all the generator's.</summary>
    public Node3D Jaw;
    public Vector3 Axis = Vector3.Right, Front = Vector3.Back;
    public float Radius = 3f;
    public int Index;
    /// <summary>Handed down each time it is woken: how often it spits, the water that shuts it, and its ball's radius.</summary>
    public float SpitSeconds = 7f;
    public int ShutDrops = 90;
    public float BallRadius = 1.5f;
    public Color Dark = SmsCaveSandFx.Goop, Pale = SmsCaveSandFx.GoopPale;
    public Texture2D Skin;

    /// <summary>For the drives.</summary>
    public Mode ModeNow { get; private set; } = Mode.Asleep;
    public bool Awake => ModeNow is Mode.Waking or Mode.Awake or Mode.Spitting;
    public bool IsShut => ModeNow == Mode.Shut;
    public int Wakes { get; private set; }
    public int Spits { get; private set; }
    public int Shuts { get; private set; }
    /// <summary>The water in its mouth since it was last woken, and ever.</summary>
    public int Drops { get; private set; }
    public int DropsEver { get; private set; }
    /// <summary>How far its upper jaw is turned open from the stone's own grin, degrees (-40 = shut on the lower jaw).</summary>
    public float JawOpenNow { get; private set; }
    /// <summary>Seconds to its next spit (awake); -1 otherwise.</summary>
    public float SpitInNow => ModeNow == Mode.Awake ? MathF.Max(0f, _spitIn) : -1f;
    public float GoopNow { get; private set; }
    /// <summary>The bubble of goop at its shut lips before a spit: 0 none, 1 full -- the ball that leaves it, as it leaves.
    /// (A first build swelled the goop inside its mouth instead: with the jaw down on it, it stood out through the stone's
    /// brow like a window in it.)</summary>
    public float BubbleNow { get; private set; }
    public int BubblesPopped { get; private set; }
    /// <summary>Where its last ball left it (SpitSpot as its jaw stood then).</summary>
    public Vector3 LastSpitFrom { get; private set; }

    /// <summary>Its middle; the way its mouth looks (between its two jaws); the middle of its mouth; and the ball the hose
    /// meets: the whole head, a little wider than the stone is solid.
    /// (A first build had the hose's ball before its lips alone, 4 to 7 m over the sand: driven, with the stick pulled back
    /// to bring the stream up, it was in that ball for a sixth of a second as it went by. The water washes the goop out of
    /// it wherever it meets the head: from the sand a short pull on the stick clears the ledge's curb and is on it, and from
    /// the ledge beside it the plain stream is.)</summary>
    public Vector3 Middle => Jaw != null && IsInstanceValid(Jaw) ? Jaw.GlobalPosition : GlobalPosition;
    public Vector3 MouthDir => Front.Rotated(Axis, Mathf.DegToRad(-6f)).Normalized();
    public Vector3 MouthSpot => Middle + MouthDir * (Radius * 0.55f);
    public Vector3 WaterSpot => Middle;
    public float WaterRadius => Radius * 1.12f;
    /// <summary>Where its two lips meet as its jaw stands now (the stone's grin is 26 degrees up and 14 down of its front);
    /// the bubble's middle -- on its lips as it begins, and out before them by 0.7 of its own radius as it swells, so that it
    /// stands between them like a bubble blown; and where a ball leaves it: the full bubble's middle. (A first bubble went up
    /// from its lips to the middle of its grin as it swelled, and sat on the stone's brow.)</summary>
    private Vector3 SeamDir => Front.Rotated(Axis, Mathf.DegToRad(-(12f + JawOpenNow) * 0.5f)).Normalized();
    public Vector3 BubbleSpot => Middle + SeamDir * (Radius + 0.7f * BallRadius * Mathf.Clamp(BubbleNow, 0f, 1f));
    public Vector3 SpitSpot => Middle + SeamDir * (Radius + 0.7f * BallRadius);

    /// <summary>The spit: the mouth is shut and the bubble swells for SpitAt seconds (the bubble from BubbleFrom on, its jaw
    /// being down by then) to the ball's own size, then it snaps open and the ball is where the bubble was; the whole spit is
    /// SpitSecondsLong. WATER ON IT HOLDS ITS NEXT SPIT OFF for WaterHoldsSpit seconds after the last drop: a Mario who has to
    /// step off another head's patch is back at it before it spits in his face. (It was 0.9 s, then 2.5: driven, each step
    /// away from a head brought that head's own ball as he came back -- off a patch and back is three seconds and a half --
    /// and the last head alone, with no other left to spit, took three goes and 17 s.)</summary>
    private const float WakeSeconds = 1.1f, SpitAt = 0.8f, BubbleFrom = 0.14f, SpitSecondsLong = 1.3f, ShutAngle = -40f, WideAngle = 26f, WaterHoldsSpit = 4f;
    private float _t, _spitIn, _gnash;
    private bool _spat;
    private MeshInstance3D _goop, _bubble;
    private OmniLight3D _glow;
    private SmsPeteyStoneHeadMouth _water;

    public override void _Ready()
    {
        _goop = new MeshInstance3D { Name = "MouthGoop", Mesh = SmsPeteyGoopBall.BallMesh(), MaterialOverride = SmsPeteyGoopBall.MakeMaterial(Skin, Dark, Pale),
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false };
        AddChild(_goop);
        _bubble = new MeshInstance3D { Name = "SpitBubble", Mesh = SmsPeteyGoopBall.BallMesh(), MaterialOverride = _goop.MaterialOverride,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Visible = false };
        AddChild(_bubble);
        _glow = new OmniLight3D { Name = "MouthGlow", LightColor = Pale.Lightened(0.35f), LightEnergy = 0f, OmniRange = Radius * 3.2f, ShadowEnabled = false, Visible = false };
        AddChild(_glow);
        _water = new SmsPeteyStoneHeadMouth { Name = "MouthWater", Head = this, CollisionLayer = 0, CollisionMask = 0 };
        _water.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = WaterRadius } });
        AddChild(_water);
        Place();
    }

    /// <summary>WOKEN: its dust off, its water count begun again, its first spit <paramref name="firstSpitIn"/> seconds on.</summary>
    public void Wake(float firstSpitIn)
    {
        if (Awake) return;
        ModeNow = Mode.Waking; _t = 0f; _spat = false; Drops = 0; Wakes++;
        _spitIn = MathF.Max(0.2f, firstSpitIn);
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Burst(parent, Middle + Vector3.Up * (Radius * 0.6f), 1.3f, 70, SmsPeteyRock.StoneDark, SmsPeteyRock.StonePale, true, 2.6f);
    }

    /// <summary>Let go by the boss: stone again, its jaw back to the grin it was carved with.</summary>
    public void Sleep() { ModeNow = Mode.Asleep; _t = 0f; }

    /// <summary>One of FLUDD's drops on it.</summary>
    public bool Sprayed(Vector3 at)
    {
        if (!Awake) return false;
        Drops++; DropsEver++;
        if (Drops % 3 == 0) SmsWaterHitMarks.Emit(this, at);
        _spitIn = MathF.Max(_spitIn, WaterHoldsSpit);           // (it cannot spit through the water, nor for a while after it)
        if (ModeNow == Mode.Spitting && !_spat) { ModeNow = Mode.Awake; _t = 0f; PopBubble(); }
        if (Drops >= ShutDrops) Shut();
        return true;
    }

    /// <summary>The water has broken its spit off: the bubble at its lips bursts (a spatter of goop; nothing comes of it).</summary>
    private void PopBubble()
    {
        if (BubbleNow < 0.15f) return;
        BubblesPopped++;
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Burst(parent, BubbleSpot, 0.4f + 0.5f * BubbleNow, 24, Dark, Pale, false, 1.6f);
        BubbleNow = 0f;
    }

    private void Shut()
    {
        PopBubble();
        ModeNow = Mode.Shut; _t = 0f; Shuts++;
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Burst(parent, SpitSpot, 0.9f, 50, Dark, Pale, false, 2.2f);
        if (Boss != null && IsInstanceValid(Boss)) Boss.StoneHeadShut(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        if (Jaw == null || !IsInstanceValid(Jaw)) { QueueFree(); return; }
        if (Boss == null || !IsInstanceValid(Boss))
        {
            // (its Petey is gone: stone again, and when its jaw is back where it was carved this goes too)
            if (ModeNow != Mode.Asleep) Sleep();
            if (MathF.Abs(JawOpenNow) < 0.05f && GoopNow < 0.01f) { Jaw.Basis = Basis.Identity; QueueFree(); return; }
        }
        _t += dt;
        float want = 0f, speed = 40f, goop = 0f, bubble = 0f;
        switch (ModeNow)
        {
            case Mode.Waking:                                   // it shudders the dust off and its mouth comes open
                want = 10f * Mathf.Clamp(_t / WakeSeconds, 0f, 1f) + 5f * MathF.Sin(_t * 38f) * (1f - Mathf.Clamp(_t / WakeSeconds, 0f, 1f));
                speed = 400f; goop = Mathf.Clamp(_t / WakeSeconds, 0f, 1f);
                if (_t >= WakeSeconds) { ModeNow = Mode.Awake; _t = 0f; _gnash = 0f; }
                break;
            case Mode.Awake:                                    // it gnashes, goop in its mouth
                _gnash += dt;
                want = 6f + 7f * MathF.Sin(_gnash * Mathf.Tau * 0.9f);
                speed = 90f; goop = 0.94f + 0.06f * MathF.Sin(_gnash * 5f);
                _spitIn -= dt;
                if (_spitIn <= 0f) { ModeNow = Mode.Spitting; _t = 0f; _spat = false; }
                break;
            case Mode.Spitting:                                 // THE TELL: it shuts its mouth and a bubble of goop swells at its lips; then it snaps open and the ball is gone
                if (_t < SpitAt)
                {
                    want = -30f; speed = 160f; goop = 1f;
                    bubble = Mathf.SmoothStep(0f, 1f, Mathf.Clamp((_t - BubbleFrom) / (SpitAt - BubbleFrom - 0.04f), 0f, 1f));
                }
                else
                {
                    want = WideAngle; speed = 700f; goop = 0.55f;
                    if (!_spat)
                    {
                        _spat = true; Spits++;                  // (the ball leaves it where the full bubble is: SpitSpot)
                        LastSpitFrom = SpitSpot;
                        Node parent = GetParent();
                        if (parent != null) SmsCaveSandFx.Burst(parent, SpitSpot, 0.7f, 36, Dark, Pale, false, 2.0f);
                        if (Boss != null && IsInstanceValid(Boss)) Boss.StoneHeadSpits(this);
                        BubbleNow = 0f;                         // (and the bubble is that ball now)
                    }
                }
                if (_t >= SpitSecondsLong) { ModeNow = Mode.Awake; _t = 0f; _spitIn = MathF.Max(0.5f, SpitSeconds); }
                break;
            case Mode.Shut:                                     // its jaws clapped together on the water, and a shiver
                want = ShutAngle + (_t < 0.8f ? 1.2f * MathF.Sin(_t * 60f) * (1f - _t / 0.8f) : 0f);
                speed = 520f;
                break;
            default:                                            // asleep: back to the grin it was carved with
                speed = 30f;
                break;
        }
        // (the water washes its goop out: what is left in its mouth shows how near it is to shutting)
        if (Awake && ShutDrops > 0) goop *= 1f - 0.6f * Mathf.Clamp(Drops / (float)ShutDrops, 0f, 1f);
        JawOpenNow = Mathf.MoveToward(JawOpenNow, want, speed * dt);
        GoopNow = Mathf.MoveToward(GoopNow, goop, 2.4f * dt);
        // (the bubble swells as the spit's clock says; let go of any other way, it is gone within a tenth of a second)
        BubbleNow = bubble >= BubbleNow ? bubble : Mathf.MoveToward(BubbleNow, bubble, 10f * dt);
        Place();
    }

    /// <summary>Its jaw turned as it stands now; the goop in its mouth and its glow; the hose's ball there while it is awake.</summary>
    private void Place()
    {
        if (Jaw == null || !IsInstanceValid(Jaw)) return;
        Jaw.Basis = MathF.Abs(JawOpenNow) < 0.01f ? Basis.Identity : new Basis(Axis, Mathf.DegToRad(-JawOpenNow));
        bool lit = GoopNow > 0.02f, blown = BubbleNow > 0.02f;
        if (_goop != null)
        {
            // (the goop in its mouth is never through the stone: at its fullest it reaches the head's own ball at its lips and
            // no farther, and as the jaw comes down on it, it is pressed small)
            float fit = Mathf.Clamp((JawOpenNow - ShutAngle) / -ShutAngle, 0f, 1f);
            _goop.Visible = lit && fit > 0.02f;
            _goop.GlobalPosition = MouthSpot;
            _goop.Scale = Vector3.One * MathF.Max(0.01f, Radius * 0.44f * MathF.Min(GoopNow, 1f) * fit);
        }
        if (_bubble != null)
        {
            float w = 0.07f * MathF.Sin(_t * 31f);
            _bubble.Visible = blown;
            _bubble.GlobalPosition = BubbleSpot;
            _bubble.Scale = new Vector3(1f - w, 1f + w, 1f - w) * MathF.Max(0.01f, BallRadius * BubbleNow);
        }
        if (_glow != null)
        {
            _glow.Visible = lit || blown;
            _glow.GlobalPosition = (Middle + MouthDir * (Radius * 0.8f)).Lerp(BubbleSpot, Mathf.Clamp(BubbleNow, 0f, 1f));
            _glow.LightEnergy = 2.6f * GoopNow + 3.4f * BubbleNow;
        }
        if (_water != null)
        {
            _water.GlobalPosition = WaterSpot;
            _water.CollisionLayer = Awake ? SmsHiddenCoin.HideLayer : 0u;
        }
    }
}

/// <summary>SMS 386: the ball round a woken stone head that FLUDD's drops meet, on the hose's own layer (Mario passes through it).
/// Each drop is handed to the head (<see cref="SmsPeteyStoneHead.Sprayed"/>).</summary>
public partial class SmsPeteyStoneHeadMouth : StaticBody3D, ISmsSprayTarget
{
    public SmsPeteyStoneHead Head;
    public int Hits { get; private set; }
    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Head != null && IsInstanceValid(Head) && Head.Sprayed(hitPos);
    }
}
