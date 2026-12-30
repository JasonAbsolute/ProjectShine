using Godot;

/// <summary>SMS 348: the sand of Petey's cave thrown up -- what the remade fight raises when he comes up out of the floor, goes into it and lands on it.
/// One call makes one burst at a spot and frees it when it has settled: clumps of sand flung up and out that fall back, and a haze that hangs a
/// moment (the cave's own haze material, Cave/CaveHaze.tres). Not the game's: Sunshine's Petey never digs. Everything is built here, so a level
/// needs no scene for it; the caller gives the size and the colour.</summary>
public static class SmsCaveSandFx
{
    /// <summary>The cave's sand (the DS game's #10C6DE) and its paler streak (#39EFF7), linear.</summary>
    public static readonly Color Sand = new(0.063f, 0.776f, 0.871f), SandPale = new(0.224f, 0.937f, 0.969f);
    /// <summary>His goop (the melt's brown-black), for the pieces of the last burst.</summary>
    public static readonly Color Goop = new(0.11f, 0.06f, 0.03f), GoopPale = new(0.30f, 0.17f, 0.07f);
    public const string HazeMaterial = "res://assets/Sms/Enemy/BossPakkun/Cave/CaveHaze.tres";
    /// <summary>The bursts made so far (the drives).</summary>
    public static int Bursts { get; private set; }

    /// <summary>A burst at <paramref name="at"/> (world, on the sand): <paramref name="size"/> 1 = a ring 1.6 m in radius thrown 3 to 6 m up;
    /// <paramref name="clumps"/> pieces in the colours <paramref name="dark"/> .. <paramref name="pale"/>; <paramref name="haze"/> = the hanging
    /// dust as well. Returns the burst's node (freed after <paramref name="lifeSeconds"/>).</summary>
    public static Node3D Burst(Node parent, Vector3 at, float size, int clumps, Color dark, Color pale, bool haze = true, float lifeSeconds = 3.4f)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var root = new Node3D { Name = "CaveSandBurst" };
        parent.AddChild(root);
        root.GlobalPosition = at;
        float s = Mathf.Max(0.2f, size);

        var p = new GpuParticles3D { Name = "Clumps", Amount = Mathf.Max(4, clumps), Lifetime = 1.9f, OneShot = true, Explosiveness = 0.93f, Randomness = 1f, LocalCoords = false };
        p.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        p.VisibilityAabb = new Aabb(new Vector3(-22f, -4f, -22f) * s, new Vector3(44f, 30f, 44f) * s);
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Ring, EmissionRingAxis = Vector3.Up, EmissionRingRadius = 1.6f * s, EmissionRingInnerRadius = 0.3f * s,
            EmissionRingHeight = 0.3f, Direction = Vector3.Up, Spread = 52f, InitialVelocityMin = 7f * Mathf.Sqrt(s), InitialVelocityMax = 15f * Mathf.Sqrt(s),
            Gravity = new Vector3(0f, -24f, 0f), ScaleMin = 0.45f * s, ScaleMax = 1.5f * s, AngularVelocityMin = -220f, AngularVelocityMax = 220f,
        };
        var shrink = new Curve();
        shrink.AddPoint(new Vector2(0f, 1f)); shrink.AddPoint(new Vector2(0.75f, 0.9f)); shrink.AddPoint(new Vector2(1f, 0f));
        pm.ScaleCurve = new CurveTexture { Curve = shrink };
        var tones = new Gradient { Offsets = new[] { 0f, 1f }, Colors = new[] { dark, pale } };
        pm.ColorInitialRamp = new GradientTexture1D { Gradient = tones };
        p.ProcessMaterial = pm;
        var ball = new SphereMesh { Radius = 0.22f, Height = 0.4f, RadialSegments = 8, Rings = 4 };
        ball.Material = new StandardMaterial3D { VertexColorUseAsAlbedo = true, Roughness = 1f, MetallicSpecular = 0.1f, EmissionEnabled = true, Emission = dark * 0.35f };
        p.DrawPass1 = ball;
        root.AddChild(p);
        p.Restart();

        if (haze && ResourceLoader.Exists(HazeMaterial))
        {
            var h = new GpuParticles3D { Name = "Haze", Amount = 26, Lifetime = 2.6f, OneShot = true, Explosiveness = 0.8f, Randomness = 1f, LocalCoords = false };
            h.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            h.VisibilityAabb = new Aabb(new Vector3(-14f, -2f, -14f) * s, new Vector3(28f, 22f, 28f) * s);
            var hm = new ParticleProcessMaterial
            {
                EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = 1.8f * s, Direction = Vector3.Up, Spread = 80f,
                InitialVelocityMin = 1.5f * s, InitialVelocityMax = 4.5f * s, Gravity = new Vector3(0f, -0.7f, 0f), DampingMin = 1.2f, DampingMax = 2.2f,
                ScaleMin = 2.4f * s, ScaleMax = 5f * s,
            };
            var fade = new Gradient { Offsets = new[] { 0f, 0.12f, 1f }, Colors = new[] { new Color(1, 1, 1, 0), new Color(1, 1, 1, 1), new Color(1, 1, 1, 0) } };
            hm.ColorRamp = new GradientTexture1D { Gradient = fade };
            h.ProcessMaterial = hm;
            h.DrawPass1 = new QuadMesh { Size = Vector2.One, Material = GD.Load<Material>(HazeMaterial) };
            root.AddChild(h);
            h.Restart();
        }
        Bursts++;
        parent.GetTree().CreateTimer(lifeSeconds).Timeout += () => { if (GodotObject.IsInstanceValid(root)) root.QueueFree(); };
        return root;
    }

    /// <summary>A burst of the cave's own sand.</summary>
    public static Node3D Sandy(Node parent, Vector3 at, float size, int clumps = 90, bool haze = true) => Burst(parent, at, size, clumps, Sand, SandPale, haze);
}
