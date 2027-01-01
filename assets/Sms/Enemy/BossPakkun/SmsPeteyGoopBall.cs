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
///   ON MARIO in the air it bursts on him (and the puddle is left under him when he is near the sand).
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

    private Vector3 _vel;
    private float _age, _flight = 1f;
    private MeshInstance3D _ball, _blot;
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
        _ball.Scale = Vector3.One * Radius * 0.6f;
        _blot = SmsCaveSandFx.Blot(GetParent(), 0f);
        Place(0f);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Ended || _ball == null) return;
        float dt = (float)delta;
        _age += dt;
        Vector3 from = GlobalPosition;
        _vel.Y -= Gravity * dt;
        Vector3 to = from + _vel * dt;
        Place(_age);
        // Mario in its way
        if (Mario != null && IsInstanceValid(Mario) && (Mario.GlobalPosition + Vector3.Up * 0.9f - to).Length() < Radius + 0.55f) { End(to, Ending.Mario); return; }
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
    }

    /// <summary>The ball's wobble and growth out of his mouth, and the patch on the sand where it will come down.</summary>
    private void Place(float age)
    {
        float grown = Mathf.Clamp(0.6f + age * 4f, 0.6f, 1f), w = 0.1f * MathF.Sin(age * 21f);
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
        if (leaves) SmsPollutionMap.Pollute(new Vector3(puddle.X, FloorY + 0.05f, puddle.Z), PuddleUnits);
        if (how != Ending.Lost && parent != null) SmsCaveSandFx.Burst(parent, at + Vector3.Up * 0.1f, 0.5f + 0.5f * Radius, 46, Dark, Pale, false, 2.4f);
        if (hurt) Mario.TakeDamage(at, Mario.SmsDamageProfile.EnemyCommon);
        if (Boss != null && IsInstanceValid(Boss)) Boss.BallEnded(at, how, hurt, leaves);
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();
        QueueFree();
    }

    public override void _ExitTree()
    {
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();   // (the level left with the ball still in the air)
    }
}
