using Godot;
using System;

/// <summary>
/// SMS 351: A SEED the cave's Petey spits while he is stuck in the sand and awake (the remade fight, <see cref="SmsPeteyCaveBoss"/>; Partners in
/// Time's Petey spits seeds that sprout). It is the game's own seed (seed.glb, the fixed piranha's), far larger, thrown in a high arc to a
/// spot on the sand near Mario. Where it lands it leaves a small puddle of goop on the level's goop layer -- and in that puddle one of the
/// game's FIXED PIRANHAS (<see cref="SmsStayPakkun"/>, StayPakkun.tscn) is planted, which comes up out of goop by its own rule, spits its
/// three seeds at Mario, and at a spray of FLUDD's water or a stomp ducks under and cleans its own spot (the boss clears it away then).
/// Against anything that is not flat ground it bursts and plants nothing. It hurts nobody itself.
/// Made and thrown by SmsPeteyCaveBoss (SpitSeed), which is told where it landed; it frees itself.
/// </summary>
public partial class SmsPeteySeed : Node3D
{
    public const float Gravity = 22f;
    private const string SeedModel = "res://models/Eniemes/StayPakkun/seed.glb";

    public SmsPeteyCaveBoss Boss;
    public Mario Mario;
    /// <summary>The sand's height; how long the seed is (metres: the model is scaled to it); the width of the puddle it leaves, in the game's
    /// units; the goop's colours for its splash.</summary>
    public float FloorY, Length = 0.9f, PuddleUnits = 240f;
    public Color Dark = SmsCaveSandFx.Goop, Pale = SmsCaveSandFx.GoopPale;
    public Vector3 Target { get; private set; }
    public bool Ended { get; private set; }

    private Vector3 _vel;
    private float _age, _flight = 1f, _spin;
    private Node3D _seed;
    private MeshInstance3D _blot;

    /// <summary>The seed's model, sized so that its longest side is <paramref name="length"/> metres, its two materials opaque (seed.bmd's reach
    /// the glb as a 20 % blend, their TEV's konst alpha). Null when the model is missing.</summary>
    public static Node3D MakeSeed(float length)
    {
        if (!ResourceLoader.Exists(SeedModel)) return null;
        var seed = GD.Load<PackedScene>(SeedModel).Instantiate<Node3D>();
        var box = new Aabb(); bool any = false;
        foreach (Node n in seed.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            if (mi.Mesh == null) continue;
            // (its box in the model's own space: the nodes between may be scaled, and the model is not in the tree yet)
            Transform3D toRoot = Transform3D.Identity;
            for (Node3D p = mi; p != null && p != seed; p = p.GetParent() as Node3D) toRoot = p.Transform * toRoot;
            Aabb b = toRoot * mi.Mesh.GetAabb();
            box = any ? box.Merge(b) : b; any = true;
            mi.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            for (int k = 0; k < mi.GetSurfaceOverrideMaterialCount(); k++)
                if (mi.GetActiveMaterial(k) is BaseMaterial3D bm)
                {
                    var m2 = (BaseMaterial3D)bm.Duplicate();
                    m2.Transparency = BaseMaterial3D.TransparencyEnum.Disabled; m2.AlbedoColor = new Color(m2.AlbedoColor.R, m2.AlbedoColor.G, m2.AlbedoColor.B, 1f);
                    m2.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
                    mi.SetSurfaceOverrideMaterial(k, m2);
                }
        }
        float longest = any ? MathF.Max(box.Size.X, MathF.Max(box.Size.Y, box.Size.Z)) : 1f;
        seed.Scale = Vector3.One * (length / MathF.Max(0.001f, longest));
        return seed;
    }

    /// <summary>Thrown from <paramref name="from"/> to come down at <paramref name="target"/> after <paramref name="seconds"/>. Call once, after it is in the tree.</summary>
    public void Fire(Vector3 from, Vector3 target, float seconds)
    {
        _flight = MathF.Max(0.3f, seconds);
        Target = target;
        GlobalPosition = from;
        _vel = (target - from) / _flight + Vector3.Up * (0.5f * Gravity * _flight);
        _seed = MakeSeed(Length);
        if (_seed == null)
        {
            // (no model: a plain ball in the goop's colour, so the fight still plays)
            var ball = new MeshInstance3D { Mesh = new SphereMesh { Radius = 0.5f, Height = 1f }, MaterialOverride = new StandardMaterial3D { AlbedoColor = Pale } };
            ball.Scale = Vector3.One * Length;
            _seed = ball;
        }
        AddChild(_seed);
        _blot = SmsCaveSandFx.Blot(GetParent(), 0f);
        PlaceBlot(0f);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Ended || _seed == null) return;
        float dt = (float)delta;
        _age += dt;
        Vector3 from = GlobalPosition;
        _vel.Y -= Gravity * dt;
        Vector3 to = from + _vel * dt;
        _spin += 9f * dt;
        _seed.Rotation = new Vector3(_spin, MathF.Atan2(_vel.X, _vel.Z), 0f);
        PlaceBlot(_age);
        var ray = PhysicsRayQueryParameters3D.Create(from, to + _vel.Normalized() * (0.4f * Length), 1);
        var skip = new Godot.Collections.Array<Rid>();
        if (Mario != null && IsInstanceValid(Mario)) skip.Add(Mario.GetRid());
        // (368: nor a Gooble; it still bursts on a piranha already planted, as it did)
        if (Boss != null && IsInstanceValid(Boss)) { skip.Add(Boss.GetRid()); if (Boss.HeadBlockRid.IsValid) skip.Add(Boss.HeadBlockRid); Boss.SkipSmallFry(skip, false); }
        ray.Exclude = skip;
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        if (hit.Count > 0)
        {
            Vector3 at = (Vector3)hit["position"];
            End(at, ((Vector3)hit["normal"]).Y > 0.7f && at.Y < FloorY + 0.35f);
            return;
        }
        if (to.Y < FloorY - 3f || _age > _flight + 5f) { End(to, false); return; }
        GlobalPosition = to;
    }

    /// <summary>The small patch where it will come down (a seed hurts nobody: the patch says where the piranha will be).</summary>
    private void PlaceBlot(float age)
    {
        if (_blot == null || !IsInstanceValid(_blot)) return;
        float k = Mathf.Clamp(age / _flight, 0f, 1f);
        _blot.GlobalPosition = new Vector3(Target.X, FloorY + SmsCaveSandFx.BlotLift, Target.Z);
        _blot.Scale = Vector3.One * (1.2f + 1.2f * k);
        SmsCaveSandFx.BlotAlpha(_blot, 0.6f + 0.25f * k);
    }

    private void End(Vector3 at, bool onSand)
    {
        Ended = true;
        Node parent = GetParent();
        var spot = new Vector3(at.X, FloorY, at.Z);
        if (onSand) SmsPollutionMap.Pollute(spot + Vector3.Up * 0.05f, PuddleUnits);
        if (parent != null) SmsCaveSandFx.Burst(parent, at + Vector3.Up * 0.1f, 0.55f, 30, Dark, Pale, false, 2.0f);
        if (Boss != null && IsInstanceValid(Boss)) Boss.SeedEnded(onSand ? spot : at, onSand);
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();
        QueueFree();
    }

    public override void _ExitTree()
    {
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();   // (the level left with the seed still in the air)
    }
}
