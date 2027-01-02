using Godot;
using System;

/// <summary>
/// SMS 350: A BALL OF GOOP the cave's Petey spits while he hovers (the remade fight, <see cref="SmsPeteyCaveBoss"/>). The game's own episode-5
/// Petey spits one too -- "pollut_ball", a model this port's rip of him does not have -- so this one is built here: a wobbling ball in his
/// goop's own skin (the texture the level's goop layer is painted with), flying an arc from his mouth to WHERE MARIO STOOD when it was spat.
/// Where it will come down is marked on the sand by a dark patch that grows and darkens as the ball comes.
///   ON THE SAND it bursts and leaves a puddle on the level's goop layer (the level's Pollution node: Mario slips in it, FLUDD washes it away),
///   and Mario within HurtRadius of the spot is hurt.
///   AGAINST ANYTHING ELSE of the map -- the ledge, a stone, a trunk -- it bursts there and leaves nothing, and hurts no one: stone blocks it.
///   ON MARIO in the air it bursts on him (and the puddle is left under him when he is near the sand) -- 374: OVER ITS PATCH only.
///   The patch is its tell: a Mario within its reach in the air but outside the patch is gone by (with Petey's hanging head
///   swinging while he spits, Mario has to jump; driven, a jump 7 m from the patch met the ball 3 m up on its way down).
///   372, SPRAYED BACK: it comes down on a Mario whose spray nozzle is running, turned its way -- and the water THROWS IT BACK: it
///   flies back into Petey's mouth in BackSeconds, bursts there and leaves no puddle, and he chokes on it
///   (SmsPeteyCaveBoss.BallCameBack). It hurts no one on its way back. FLUDD's drops on it in the air do the same, BackDrops of
///   them (a ball of its own size on the hose's own layer goes with it) -- but his plain stream runs low, 27 degrees under
///   level, and a ball comes down from over him: only a stream aimed up meets it before it is on him (driven: one drop).
///   383: the balls of his storm are these too (SmsPeteyCaveBoss.StormBall) -- smaller ones in its spiral and its packs, one
///   as big as his head for its last stage -- with no water to turn them round (BackDrops 0); a ball can be told not to
///   raise a piranha (Plants), and one given a puddle of no width leaves none.
/// Made and fired by SmsPeteyCaveBoss (LaunchBall), which is told how it ended; it frees itself. It has no body of its own: each physics frame
/// its path is tested against the map (a ray on the map's layer) and against Mario (a ball round him).
/// </summary>
public partial class SmsPeteyGoopBall : Node3D
{
    public enum Ending { Sand, Stone, Mario, Lost }
    /// <summary>Metres a second squared it falls at (the arc's height: a 1.2 s throw rises 4 m over the straight line).</summary>
    public const float Gravity = 22f;

    public SmsPeteyCaveBoss Boss;
    public Mario Mario;
    /// <summary>The sand's height; its radius; how far round its landing it hurts; the puddle's width in the game's units; its colours and skin.</summary>
    public float FloorY, Radius = 0.85f, HurtRadius = 2.0f, PuddleUnits = 380f;
    public Color Dark = SmsCaveSandFx.Goop, Pale = SmsCaveSandFx.GoopPale;
    public Texture2D Skin;
    public Vector3 Target { get; private set; }
    public bool Ended { get; private set; }
    /// <summary>372: how many of FLUDD's drops on it turn it round (0 = the water does nothing to it), and how long it is on its way
    /// back to his mouth; the drops it has taken; whether it is on its way back.</summary>
    public int BackDrops;
    public float BackSeconds = 0.3f;
    public int Drops { get; private set; }
    public bool GoingBack { get; private set; }
    /// <summary>It was turned round as it came down on a Mario who was spraying its way (not by drops counted on it in the air);
    /// and how far to each side of the way to it his facing may be for that (degrees).</summary>
    public bool MetSpray { get; private set; }
    public const float SprayTurnDeg = 60f;
    /// <summary>380b: how long ago Mario's spray nozzle last put out water (seconds), and for how long after that he still counts
    /// as spraying. His hose puts out four drops in five of the game's ticks: the fifth tick has none, and the game's own
    /// "he is spraying" (SmsHoseSpraying: water out THIS tick) is then false. A ball that came down on a spraying Mario in
    /// such a tick burst on him instead of being thrown back -- one time in five, by nothing the player did (found by the
    /// drive open372, which had passed it until then by the luck of the tick).</summary>
    public float SprayAgo { get; private set; } = 9f;
    public const float SprayGrace = 0.12f;
    /// <summary>374: in the air it has gone by a Mario who was within its reach but not over its patch (it tells Petey, once).</summary>
    public bool WentBy { get; private set; }
    /// <summary>383: whether its puddle may raise a piranha (368's rule, Petey's to apply). Off for the balls of his storm's
    /// spiral: twenty-one of them come down in four seconds.</summary>
    public bool Plants = true;
    /// <summary>386: the share of its radius it leaves with, growing to the whole of it in a tenth of a second. Out of his
    /// mouth that is 0.6; a stone head's ball is the bubble that stood full at its lips: 1.</summary>
    public float StartScale = 0.6f;
    /// <summary>374: whether a point is over its patch -- within HurtRadius of where it will come down, level with the sand.</summary>
    private bool OverPatch(Vector3 p) => new Vector2(p.X - Target.X, p.Z - Target.Z).Length() <= HurtRadius;
    /// <summary>The water's own colours, for the splash as it is turned round.</summary>
    private static readonly Color WaterDeep = new(0.55f, 0.8f, 0.98f), WaterPale = new(0.95f, 0.99f, 1f);

    private Vector3 _vel, _backFrom;
    private float _age, _flight = 1f, _backT;
    private MeshInstance3D _ball, _blot;
    private SmsPeteyGoopBallHit _hit;
    private static SphereMesh _mesh;

    /// <summary>The ball's look: his goop's skin wrapped round it (so it is the colour of the puddle it leaves), wet.</summary>
    public static Material MakeMaterial(Texture2D skin, Color dark, Color pale) => new StandardMaterial3D
    {
        AlbedoColor = skin != null ? Colors.White : pale, AlbedoTexture = skin, Uv1Triplanar = skin != null, Uv1Scale = Vector3.One * 0.45f,
        Roughness = 0.22f, MetallicSpecular = 0.7f, EmissionEnabled = true, Emission = dark.Lerp(pale, 0.5f), EmissionEnergyMultiplier = 0.55f,
    };
    public static SphereMesh BallMesh() => _mesh ??= new SphereMesh { Radius = 1f, Height = 2f, RadialSegments = 24, Rings = 12 };

    /// <summary>Thrown from <paramref name="from"/> to come down at <paramref name="target"/> after <paramref name="seconds"/>. Call once, after it is in the tree.</summary>
    public void Fire(Vector3 from, Vector3 target, float seconds)
    {
        _flight = MathF.Max(0.25f, seconds);
        Target = target;
        GlobalPosition = from;
        _vel = (target - from) / _flight + Vector3.Up * (0.5f * Gravity * _flight);
        _ball = new MeshInstance3D { Name = "Ball", Mesh = BallMesh(), MaterialOverride = MakeMaterial(Skin, Dark, Pale), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(_ball);
        _ball.Scale = Vector3.One * Radius * StartScale;
        _blot = SmsCaveSandFx.Blot(GetParent(), 0f);
        // 372: what FLUDD's drops meet -- a ball of its own size on the hose's own layer (Mario passes through it), moved with it
        if (BackDrops > 0)
        {
            _hit = new SmsPeteyGoopBallHit { Name = "Hit", Ball = this, SyncToPhysics = false, TopLevel = true, CollisionLayer = SmsHiddenCoin.HideLayer, CollisionMask = 0 };
            _hit.AddChild(new CollisionShape3D { Name = "Shape", Shape = new SphereShape3D { Radius = Radius } });
            AddChild(_hit);
            _hit.GlobalPosition = from;
        }
        Place(0f);
    }

    /// <summary>372: the ball, at <paramref name="at"/>, has reached a Mario whose spray nozzle is running with him turned its way
    /// (within SprayTurnDeg of it, on the sand's plane; right over him, any way he faces).</summary>
    private bool SprayedAtMario(Vector3 at)
    {
        if (SprayAgo > SprayGrace) return false;                 // (380b: water out within the last eighth of a second, not "this very tick")
        Vector3 to = at - Mario.GlobalPosition; to.Y = 0f;
        if (to.LengthSquared() < 0.25f) return true;
        Vector3 face = Mario.SmsFacingDir(); face.Y = 0f;
        return face.LengthSquared() > 1e-4f && face.Normalized().Dot(to.Normalized()) >= MathF.Cos(Mathf.DegToRad(SprayTurnDeg));
    }

    /// <summary>372: one of FLUDD's drops on it (its hit ball hands it on). The drop is spent; BackDrops of them turn it round.</summary>
    public bool Sprayed(Vector3 at)
    {
        if (Ended || GoingBack) return false;
        Drops++;
        if (Boss != null && IsInstanceValid(Boss)) Boss.BallDropsSeen(Drops);
        if (Drops >= BackDrops) TurnBack(at);
        return true;
    }

    /// <summary>372: the water has turned it round -- a splash where it was met, no patch on the sand any more, and back it goes.</summary>
    private void TurnBack(Vector3 at)
    {
        GoingBack = true; _backFrom = GlobalPosition; _backT = 0f;
        if (_hit != null && IsInstanceValid(_hit)) _hit.CollisionLayer = 0;
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();
        _blot = null;
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Burst(parent, at, 0.5f + 0.3f * Radius, 40, WaterDeep, WaterPale, false, 1.4f);
        if (Boss != null && IsInstanceValid(Boss)) Boss.BallTurned(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Ended || _ball == null) return;
        float dt = (float)delta;
        _age += dt;
        if (GoingBack)
        {
            // back into his mouth, wherever that is by now, on a low arc
            _backT += dt;
            float k = Mathf.Clamp(_backT / MathF.Max(0.1f, BackSeconds), 0f, 1f);
            Vector3 mouth = Boss != null && IsInstanceValid(Boss) ? Boss.MouthSpotNow : _backFrom + Vector3.Up * 4f;
            GlobalPosition = _backFrom.Lerp(mouth, k) + Vector3.Up * (1.2f * 4f * k * (1f - k));
            Place(_age);
            if (k < 1f) return;
            Ended = true;
            Node parent = GetParent();
            if (parent != null) SmsCaveSandFx.Burst(parent, mouth, 0.5f + 0.5f * Radius, 46, Dark, Pale, false, 2.4f);
            if (Boss != null && IsInstanceValid(Boss)) Boss.BallCameBack(this, mouth);
            QueueFree();
            return;
        }
        // (380b: when his hose last put out water: it misses a tick in five)
        SprayAgo = Mario != null && IsInstanceValid(Mario) && Mario.SmsHoseSpraying ? 0f : SprayAgo + dt;
        Vector3 from = GlobalPosition;
        _vel.Y -= Gravity * dt;
        Vector3 to = from + _vel * dt;
        Place(_age);
        // Mario in its way -- OVER ITS OWN PATCH (374: the patch on the sand is its tell, and where it hurts as it lands. Driven, his
        // hanging head swinging while he spits: Mario has to jump the head, and a jump 7 m from the patch, under the ball's
        // way, met the ball 3 m up. Outside its patch it goes by him; on the sand he is under its reach only inside the patch)
        bool near = Mario != null && IsInstanceValid(Mario) && (Mario.GlobalPosition + Vector3.Up * 0.9f - to).Length() < Radius + 0.55f;
        if (near && !OverPatch(Mario.GlobalPosition))
        {
            if (!WentBy) { WentBy = true; if (Boss != null && IsInstanceValid(Boss)) Boss.BallWentBy(this); }
            near = false;
        }
        if (near)
        {
            // 372: it comes down on a Mario whose hose is SPRAYING ITS WAY -- the water throws it back (the game's own rule for what
            // he touches while he sprays: it is sprayed). His plain stream runs low and a ball comes down from over him: it is at
            // him before it is in the water, so this is where the two meet
            if (BackDrops > 0 && SprayedAtMario(to))
            {
                GlobalPosition = to; MetSpray = true;
                TurnBack(Mario.GlobalPosition + Vector3.Up * 1.2f + (to - Mario.GlobalPosition).Normalized() * 0.9f);
                return;
            }
            End(to, Ending.Mario); return;
        }
        // the map in its way: the sand (it lands), or anything else (it is blocked)
        var ray = PhysicsRayQueryParameters3D.Create(from, to + _vel.Normalized() * (0.6f * Radius), 1);
        var skip = new Godot.Collections.Array<Rid>();
        if (Mario != null && IsInstanceValid(Mario)) skip.Add(Mario.GetRid());
        // (368: nor the goop's Goobles and his own piranhas -- one of his plants beside Mario is no shield from his goop)
        if (Boss != null && IsInstanceValid(Boss)) { skip.Add(Boss.GetRid()); Boss.SkipSmallFry(skip, true); }
        ray.Exclude = skip;
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        if (hit.Count > 0)
        {
            Vector3 at = (Vector3)hit["position"], n = (Vector3)hit["normal"];
            End(at, n.Y > 0.7f && at.Y < FloorY + 0.35f ? Ending.Sand : Ending.Stone);
            return;
        }
        if (to.Y < FloorY - 3f || _age > _flight + 5f) { End(to, Ending.Lost); return; }
        GlobalPosition = to;
        if (_hit != null && IsInstanceValid(_hit)) _hit.GlobalPosition = to;
    }

    /// <summary>The ball's wobble and growth out of his mouth, and the patch on the sand where it will come down.</summary>
    private void Place(float age)
    {
        float grown = Mathf.Clamp(StartScale + age * 4f, MathF.Min(StartScale, 1f), 1f), w = 0.1f * MathF.Sin(age * 21f);
        _ball.Scale = new Vector3(1f - w, 1f + w, 1f - w) * (Radius * grown);
        _ball.RotateObjectLocal(Vector3.Right, 0.11f);
        if (_blot == null || !IsInstanceValid(_blot)) return;
        float k = Mathf.Clamp(age / _flight, 0f, 1f);
        _blot.GlobalPosition = new Vector3(Target.X, MathF.Max(Target.Y, FloorY) + SmsCaveSandFx.BlotLift, Target.Z);
        // (it is there to be seen from the moment the ball leaves his mouth, on the pale pools of light as well: from 0.2, and then from
        // 0.5, it did not show on a pool -- see SmsCaveSandFx.Blot)
        // (as the ball lands the patch's edge is where it hurts)
        _blot.Scale = Vector3.One * (2f * HurtRadius / SmsCaveSandFx.BlotEdge * (0.55f + 0.45f * k));
        SmsCaveSandFx.BlotAlpha(_blot, 0.72f + 0.23f * k);
    }

    private void End(Vector3 at, Ending how)
    {
        Ended = true;
        Node parent = GetParent();
        bool live = Mario != null && IsInstanceValid(Mario);
        Vector3 m = live ? Mario.GlobalPosition : Vector3.Zero;
        bool hurt = false;
        Vector3 puddle = at;
        bool leaves = how == Ending.Sand;
        if (how == Ending.Mario)
        {
            hurt = true;
            leaves = m.Y - FloorY < 2.5f;                       // on him near the sand: it runs off him onto it
            puddle = new Vector3(m.X, FloorY, m.Z);
        }
        else if (how == Ending.Sand && live)
            hurt = new Vector2(m.X - at.X, m.Z - at.Z).Length() <= HurtRadius && m.Y - FloorY < 1.6f;
        leaves = leaves && PuddleUnits > 0f;                    // (383: a ball told to leave none leaves none)
        if (leaves) SmsPollutionMap.Pollute(new Vector3(puddle.X, FloorY + 0.05f, puddle.Z), PuddleUnits);
        if (how != Ending.Lost && parent != null) SmsCaveSandFx.Burst(parent, at + Vector3.Up * 0.1f, 0.5f + 0.5f * Radius, 46, Dark, Pale, false, 2.4f);
        if (hurt) Mario.TakeDamage(at, Mario.SmsDamageProfile.EnemyCommon);
        if (Boss != null && IsInstanceValid(Boss)) Boss.BallEnded(at, how, hurt, leaves, this);
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();
        QueueFree();
    }

    public override void _ExitTree()
    {
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();   // (the level left with the ball still in the air)
    }
}

/// <summary>SMS 372: a goop ball of the cave's Petey as FLUDD's drops meet it -- a ball of its size on the hose's own layer (the hidden
/// coins' HideLayer, as his own hit bodies are), so Mario passes through it. Built and moved by <see cref="SmsPeteyGoopBall"/>; a
/// drop on it is the ball's Sprayed.</summary>
public partial class SmsPeteyGoopBallHit : AnimatableBody3D, ISmsSprayTarget
{
    public SmsPeteyGoopBall Ball;
    public bool SmsSprayedByWater(Vector3 hitPos) => Ball != null && IsInstanceValid(Ball) && Ball.Sprayed(hitPos);
}
