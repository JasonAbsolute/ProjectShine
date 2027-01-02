using Godot;

/// <summary>SMS 348: the sand of Petey's cave thrown up -- what the remade fight raises when he comes up out of the floor, goes into it and lands on it.
/// One call makes one burst at a spot and frees it when it has settled. Not the game's: Sunshine's Petey never digs.
/// 348b (Jaysonn: "the effect when he falls in the sand we can def make that look more like sand" -- the first version threw a few dozen round,
/// pale balls and a glowing haze, which read as foam): a burst is now SAND, grains and nothing else, in the floor's own colour where the light
/// is on it and DARKER in its shadow, never paler --
///   Heave: large lumps of packed sand that rise a little way round the spot and fall back, the heap the rest comes out of;
///   Gouts: smaller lumps thrown high in a crown. A lump is solid and speckled while it is packed, lit on top and shaded underneath, and
///          crumbles away as it flies, from its outside in, down to a few grains (CaveSandGout);
///   Grains: single specks among and above them (CaveSandGrain), and a low, fast sheet of them over the floor;
///   Drift: the dust -- the finest grains, which keep coming up round the spot for a moment and sink slowly;
///   Lip: a heaped, uneven ring of sand round the spot, thrown up at once. It never runs OUT over the floor (a ring that runs out is water):
///        it sinks where it is, or draws in with the hole as the hole fills;
///   Pit: the dark hollow where he went in, closing with the lip (the larger bursts).
/// 350, for his attacks from the air: <see cref="Ring"/>, the WAVE of sand his body slam sends out over the floor (a low ridge that travels, the
/// floor's own colour where it goes -- the pools of light included -- with lumps and grains coming off its crest), and <see cref="Blot"/>, a DARK
/// PATCH flat on the sand (his shadow while he is up for the slam; where a ball of goop will come down).
/// 357, for his spin: <see cref="SpinWhirl"/>, the streaks that lie round him as he turns (his leaves' smear, the blur of his own colours,
/// the wind), and <see cref="Swirl"/>, the dark arms that go round on the sand under him.
/// Everything is built here, so a level needs no scene for it; the caller gives the size and the colours.</summary>
public static class SmsCaveSandFx
{
    /// <summary>The cave's sand (the DS game's #10C6DE), its paler streak (#39EFF7) and the colour inside a dimple -- as they are seen (sRGB).</summary>
    public static readonly Color Sand = new(0.063f, 0.776f, 0.871f), SandPale = new(0.224f, 0.937f, 0.969f), SandDeep = new(0.04f, 0.60f, 0.74f);
    /// <summary>His goop (the melt's brown-black), for the pieces of the last burst.</summary>
    public static readonly Color Goop = new(0.11f, 0.06f, 0.03f), GoopPale = new(0.30f, 0.17f, 0.07f);
    private const string Dir = "res://assets/Sms/Enemy/BossPakkun/Cave/";
    public const string GrainShader = Dir + "CaveSandGrain.gdshader", GoutShader = Dir + "CaveSandGout.gdshader";
    /// <summary>A thrown gout's quad and a heaved lump's: height over width (the gout shader's `tall`). A gout is a streak, a heaved lump nearly round.</summary>
    private const float GoutTall = 2.0f, HeapTall = 1.1f;
    /// <summary>The bursts made so far (each one's lip lies another way round).</summary>
    private static int _bursts;

    private static ShaderMaterial _grainMat;
    private static readonly ShaderMaterial[] _lumpMat = new ShaderMaterial[2];
    private static ArrayMesh _lipMesh;
    private static GradientTexture2D _hollowTex;
    /// <summary>The first process material of each kind (lumps, specks, the dust), kept for the run: a burst's own materials die with it, and the
    /// particle shader they share would be thrown away and compiled again at the next burst. (The first compile of all is at boot: SmsWarmup.)</summary>
    private static readonly ParticleProcessMaterial[] _resident = new ParticleProcessMaterial[3];
    private static ShaderMaterial GrainMat() => _grainMat ??= new ShaderMaterial { Shader = GD.Load<Shader>(GrainShader) };
    /// <summary>The lump shader's two uses, each its own material: a thrown gout (a long quad, a drop with a tail) and a heaved lump (nearly round).</summary>
    private static ShaderMaterial LumpMat(bool heap)
    {
        int use = heap ? 1 : 0;
        if (_lumpMat[use] != null) return _lumpMat[use];
        var m = new ShaderMaterial { Shader = GD.Load<Shader>(GoutShader) };
        m.SetShaderParameter("tall", heap ? HeapTall : GoutTall);
        m.SetShaderParameter("tail", heap ? 0.3f : 1f);
        return _lumpMat[use] = m;
    }
    /// <summary>A round patch: whole out to a little over half its radius, thinning to nothing at its edge (the hollow's shape, made once).</summary>
    private static GradientTexture2D HollowTex() => _hollowTex ??= new GradientTexture2D
    {
        Width = 64, Height = 64, Fill = GradientTexture2D.FillEnum.Radial, FillFrom = new Vector2(0.5f, 0.5f), FillTo = new Vector2(1f, 0.5f),
        Gradient = new Gradient { Offsets = new[] { 0f, 0.55f, 1f }, Colors = new[] { Colors.White, Colors.White, new Color(1, 1, 1, 0) } },
    };

    /// <summary>A curve over a particle's life from pairs (age 0..1, value).</summary>
    private static CurveTexture Over(params float[] pairs)
    {
        var c = new Curve { MaxValue = 2f };
        for (int i = 0; i + 1 < pairs.Length; i += 2) c.AddPoint(new Vector2(pairs[i], pairs[i + 1]));
        return new CurveTexture { Curve = c };
    }
    /// <summary>The colours one particle may start in, dark..pale. A particle's colour reaches its shader as it is, and the shader's colours are
    /// linear: given as they are seen, every grain drew paler and greyer than the floor (which read as slush), so they are made linear here.</summary>
    private static GradientTexture1D Shades(Color dark, Color pale) => new()
    {
        UseHdr = true,
        Gradient = new Gradient { Offsets = new[] { 0f, 0.6f, 1f }, Colors = new[] { dark.SrgbToLinear(), dark.Lerp(pale, 0.5f).SrgbToLinear(), pale.SrgbToLinear() } },
    };
    /// <summary>How whole a lump is over its life (its particle's alpha): pairs (age 0..1, 1 = packed .. 0 = nothing left).</summary>
    private static GradientTexture1D Whole(params float[] pairs)
    {
        var g = new Gradient();
        var offsets = new float[pairs.Length / 2]; var colors = new Color[pairs.Length / 2];
        for (int i = 0; i + 1 < pairs.Length; i += 2) { offsets[i / 2] = pairs[i]; colors[i / 2] = new Color(1, 1, 1, pairs[i + 1]); }
        g.Offsets = offsets; g.Colors = colors;
        return new GradientTexture1D { Gradient = g };
    }

    /// <summary>What a burst throws: a single speck that shrinks away at its end; a gout, a streak of packed grains (its length along its flight)
    /// that crumbles away; a heap, the same but a nearly round lump.</summary>
    private enum Kind { Speck, Gout, Heap }

    /// <summary>Sand thrown up from a ring round the spot: up at <paramref name="vMin"/>..<paramref name="vMax"/> m a second within <paramref name="spread"/>
    /// degrees, pushed outward as well, falling back under gravity, in the colours dark..pale. <paramref name="explosive"/> 1 = all at once,
    /// less = over that much of its life (sand keeps coming for a moment). <paramref name="drift"/> above 0 = fine sand that the air holds:
    /// it is slowed that much a second and falls slowly.</summary>
    private static GpuParticles3D Thrown(string name, Kind kind, int amount, float life, float explosive, float ring, float vMin, float vMax, float spread, float outMin, float outMax, float sizeMin, float sizeMax, Color dark, Color pale, float reach, float drift = 0f)
    {
        var p = new GpuParticles3D { Name = name, Amount = amount, Lifetime = life, OneShot = true, Explosiveness = explosive, Randomness = 1f, LocalCoords = false };
        p.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        p.VisibilityAabb = new Aabb(new Vector3(-reach, -3f, -reach), new Vector3(2f * reach, reach + 6f, 2f * reach));
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Ring, EmissionRingAxis = Vector3.Up, EmissionRingRadius = ring, EmissionRingInnerRadius = ring * 0.25f, EmissionRingHeight = 0.25f,
            Direction = Vector3.Up, Spread = spread, InitialVelocityMin = vMin, InitialVelocityMax = vMax, RadialVelocityMin = outMin, RadialVelocityMax = outMax,
            Gravity = new Vector3(0f, drift > 0f ? -7f : -26f, 0f), ScaleMin = sizeMin, ScaleMax = sizeMax, LifetimeRandomness = 0.35f,
        };
        if (drift > 0f) { pm.DampingMin = drift; pm.DampingMax = drift * 1.8f; }
        pm.ColorInitialRamp = Shades(dark, pale);
        if (kind == Kind.Speck)
        {
            pm.ScaleCurve = Over(0f, 1f, 0.8f, 0.9f, 1f, 0f);
            p.DrawPass1 = new QuadMesh { Size = Vector2.One, Material = GrainMat() };
        }
        else
        {
            // packed as it leaves the floor and still mostly so at the top of its flight, coming apart on its way down
            pm.ScaleCurve = Over(0f, 0.8f, 0.3f, 1f, 1f, 1.25f);
            pm.ColorRamp = Whole(0f, 1f, 0.3f, 0.9f, 0.6f, 0.5f, 0.85f, 0.2f, 1f, 0f);
            p.TransformAlign = GpuParticles3D.TransformAlignEnum.ZBillboardYToVelocity;
            p.DrawPass1 = new QuadMesh { Size = new Vector2(1f, kind == Kind.Heap ? HeapTall : GoutTall), Material = LumpMat(kind == Kind.Heap) };
        }
        p.ProcessMaterial = pm;
        _resident[kind != Kind.Speck ? 0 : drift > 0f ? 2 : 1] ??= pm;
        return p;
    }

    /// <summary>A point of the lip: <paramref name="a"/> round the ring, <paramref name="u"/> 0 at its foot in the hole .. 1 at its foot outside. The crest is
    /// 1 high and about 1 out, nearer the hole than the outside (steep to the hole, long to the outside), and uneven round its length.</summary>
    private static Vector3 LipPoint(float a, float u)
    {
        float lump = 1f + 0.28f * Mathf.Sin(a * 5f + 0.7f) + 0.17f * Mathf.Sin(a * 11f + 2.1f) + 0.09f * Mathf.Sin(a * 17f + 4.4f);
        float wob = 0.05f * Mathf.Sin(a * 7f + 1.3f) + 0.03f * Mathf.Sin(a * 13f + 0.2f);
        float r = Mathf.Lerp(0.72f, 1.45f, u) + wob;
        float h = Mathf.Sin(Mathf.Pi * Mathf.Pow(Mathf.Clamp(u, 0f, 1f), 0.62f)) * lump;
        return new Vector3(Mathf.Cos(a) * r, Mathf.Max(0f, h), Mathf.Sin(a) * r);
    }
    /// <summary>The lip of the hole: a ring of heaped sand (see LipPoint), made once. Its light is painted on it, since the cave's sand is not lit
    /// by the cave's lamps (a lit heap drew dark): each point's colour is how much of the sand's colour it shows -- in shadow on the slope into
    /// the hole, full from the crest outward -- and its alpha runs out to nothing at the outer foot, so the heap comes up out of the floor.</summary>
    private static ArrayMesh LipMesh()
    {
        if (_lipMesh != null) return _lipMesh;
        const int around = 64, across = 10;
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        void V(int i, int j)
        {
            float a = Mathf.Tau * i / around, u = (float)j / across;
            float k = Mathf.Lerp(0.42f, 1f, Mathf.SmoothStep(0f, 0.36f, u));
            st.SetColor(new Color(k, k, k, 1f - Mathf.SmoothStep(0.45f, 1f, u)));
            st.SetNormal(Vector3.Up);
            st.AddVertex(LipPoint(a, u));
        }
        for (int i = 0; i < around; i++)
            for (int j = 0; j < across; j++)
            {
                V(i, j); V(i + 1, j); V(i + 1, j + 1);
                V(i, j); V(i + 1, j + 1); V(i, j + 1);
            }
        return _lipMesh = st.Commit();
    }

    /// <summary>A burst at <paramref name="at"/> (world, on the sand). <paramref name="size"/> 1 = a crown 1.3 m in radius thrown 1 to 5 m up;
    /// <paramref name="clumps"/> is how much is thrown (150 = 30 lumps heaved, 82 thrown, 2,100 loose grains and 1,050 more in the low sheet); the sand's colours are
    /// <paramref name="dark"/> (in a dimple) and <paramref name="pale"/> (its palest streak), as they are seen; <paramref name="haze"/> = the dust,
    /// the lip and the hollow as well. Returns the burst's node (freed after <paramref name="lifeSeconds"/>).</summary>
    public static Node3D Burst(Node parent, Vector3 at, float size, int clumps, Color dark, Color pale, bool haze = true, float lifeSeconds = 3.6f)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var root = new Node3D { Name = "CaveSandBurst" };
        parent.AddChild(root);
        root.GlobalPosition = at;
        float s = Mathf.Max(0.2f, size), v = Mathf.Sqrt(s);
        // thrown sand is the floor's colour where the light is on it and darker in its own shadow -- never paler than the floor (that is foam).
        // A lump shades itself grain by grain (its shader): its own colour is its lit top, a little under the floor's so that it shows against
        // the floor. A single speck is lit or in shadow as a whole.
        Color lit = dark.Lerp(pale, 0.55f), shadow = lit.Darkened(0.32f), lumpDark = lit.Darkened(0.14f), lumpPale = lit.Darkened(0.04f);
        int heave = Mathf.Clamp(clumps / 5, 4, 36), gouts = Mathf.Clamp(clumps * 11 / 20, 6, 110), grains = Mathf.Clamp(clumps * 14, 100, 3200);

        var heap = Thrown("Heave", Kind.Heap, heave, 1.0f, 0.85f, 0.9f * s, 2.5f * v, 6f * v, 35f, 0.5f * v, 2.5f * v, 0.8f * v, 1.4f * v, lumpDark, lumpPale, 12f * s);
        root.AddChild(heap); heap.Restart();
        var body = Thrown("Gouts", Kind.Gout, gouts, 1.5f, 0.8f, 1.25f * s, 6f * v, 13f * v, 28f, 1.5f * v, 5f * v, 0.35f * v, 0.9f * v, lumpDark, lumpPale, 18f * s);
        root.AddChild(body); body.Restart();
        var g = Thrown("Grains", Kind.Speck, grains, 1.9f, 0.9f, 1.3f * s, 6f * v, 17f * v, 30f, 1.5f * v, 6.5f * v, 0.03f, 0.08f, shadow, lit, 20f * s);
        root.AddChild(g); g.Restart();
        // the sheet thrown out low and fast over the floor, the crown's foot
        var sheet = Thrown("Spray", Kind.Speck, grains / 2, 1.1f, 0.9f, 1.5f * s, 1.5f * v, 6f * v, 24f, 6f * v, 13f * v, 0.03f, 0.07f, shadow, lit, 22f * s);
        root.AddChild(sheet); sheet.Restart();

        if (haze)
        {
            // the dust: the finest of the sand, which the air holds for a moment -- it keeps coming up round the spot after the gouts have
            // gone and sinks slowly. (Single grains, each on its own way: a sheet of them that moves as one reads as a swarm, and a
            // see-through haze as steam.)
            var dust = Thrown("Drift", Kind.Speck, Mathf.Clamp(clumps * 6, 60, 1400), 2.0f, 0.7f, 1.6f * s, 1f * v, 5f * v, 50f, 0.5f * v, 3f * v, 0.02f, 0.045f, shadow, lit, 14f * s, 1.2f);
            root.AddChild(dust); dust.Restart();

            // The lip: sand heaped round the spot at once. A larger burst leaves a hole inside it, and the two CLOSE together as the sand runs
            // back in (the lip draws in to the middle as it sinks); a smaller one leaves only the heap, which sinks where it is.
            const float riseSeconds = 0.14f, holdSeconds = 0.5f, closeSeconds = 1.6f, fadeSeconds = 0.7f;
            bool hole = s >= 1.2f;
            float lr = 1.45f * s, lh = 0.42f * Mathf.Min(s, 1.6f);
            var lip = new MeshInstance3D { Name = "Lip", Mesh = LipMesh(), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            var lipMat = new StandardMaterial3D
            {
                AlbedoColor = lit, VertexColorUseAsAlbedo = true, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            };
            lip.MaterialOverride = lipMat;
            root.AddChild(lip);
            lip.Position = new Vector3(0f, -0.03f, 0f);                                  // its feet are in the floor, not on it
            lip.Rotation = new Vector3(0f, (_bursts * 2.399f) % Mathf.Tau, 0f);          // each burst's lip lies another way round
            lip.Scale = new Vector3(0.8f * lr, 0.01f, 0.8f * lr);
            float end = hole ? 0.35f * lr : 1.1f * lr;
            var tw = lip.CreateTween();
            tw.TweenProperty(lip, "scale", new Vector3(lr, lh, lr), riseSeconds).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            tw.TweenInterval(holdSeconds);
            tw.TweenProperty(lip, "scale", new Vector3(end, 0.02f, end), closeSeconds).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
            tw.Parallel().TweenProperty(lipMat, "albedo_color:a", 0f, fadeSeconds).SetDelay(closeSeconds - fadeSeconds);
            tw.TweenCallback(Callable.From(() => { if (GodotObject.IsInstanceValid(lip)) lip.Visible = false; }));

            if (hole)
            {
                // the hollow where he went in: a dark patch flat on the floor, out to the lip's crest, drawn under the lip
                var pit = new MeshInstance3D { Name = "Pit", Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y }, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                var pitMat = new StandardMaterial3D
                {
                    AlbedoColor = new Color(dark.Darkened(0.5f), 0.9f), AlbedoTexture = HollowTex(), ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    Transparency = BaseMaterial3D.TransparencyEnum.Alpha, CullMode = BaseMaterial3D.CullModeEnum.Disabled, RenderPriority = -1,
                };
                pit.MaterialOverride = pitMat;
                root.AddChild(pit);
                pit.Position = new Vector3(0f, 0.04f, 0f);
                pit.Scale = Vector3.One * (2f * lr);
                var tp = pit.CreateTween();
                tp.TweenInterval(riseSeconds + holdSeconds);
                tp.TweenProperty(pit, "scale", Vector3.One * (2f * end), closeSeconds).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
                tp.Parallel().TweenProperty(pitMat, "albedo_color:a", 0f, fadeSeconds).SetDelay(closeSeconds - fadeSeconds);
                tp.TweenCallback(Callable.From(() => { if (GodotObject.IsInstanceValid(pit)) pit.Visible = false; }));
            }
        }
        _bursts++;
        parent.GetTree().CreateTimer(lifeSeconds).Timeout += () => { if (GodotObject.IsInstanceValid(root)) root.QueueFree(); };
        return root;
    }

    /// <summary>A burst of the cave's own sand (its dimple colour up to its pale streak).</summary>
    public static Node3D Sandy(Node parent, Vector3 at, float size, int clumps = 90, bool haze = true) => Burst(parent, at, size, clumps, SandDeep, SandPale, haze);

    // ------------------------------------------------------------------------------------------------------------------ 350: the wave, the dark patch
    public const string RingShader = Dir + "CaveSandRing.gdshader";
    /// <summary>The floor's own material: the wave reads the floor's pools of light from it, so that it is the pool's colour where it crosses one.</summary>
    public const string FloorMaterial = Dir + "CaveSand.tres";
    /// <summary>What the floor's shader knows of its pools (CaveSand.gdshader), which the wave's shader has under the same names.</summary>
    private static readonly string[] PoolParams = { "pools", "pool_tint", "pool_core", "pool_breathe", "pool_rate" };
    private static ArrayMesh _ringMesh;
    /// <summary>The wave's ridge as a strip the shader places: each vertex carries where it is round the ring (UV.x) and across it (UV.y).</summary>
    private static ArrayMesh RingMesh()
    {
        if (_ringMesh != null) return _ringMesh;
        const int around = 160, across = 8;
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        void V(int i, int j)
        {
            float a = Mathf.Tau * i / around;
            st.SetUV(new Vector2((float)i / around, (float)j / across));
            st.SetNormal(Vector3.Up);
            st.AddVertex(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
        }
        for (int i = 0; i < around; i++)
            for (int j = 0; j < across; j++)
            {
                V(i, j); V(i + 1, j); V(i + 1, j + 1);
                V(i, j); V(i + 1, j + 1); V(i, j + 1);
            }
        return _ringMesh = st.Commit();
    }

    /// <summary>350: A WAVE OF SAND that runs out over the floor from <paramref name="at"/> -- what his body slam sends out: a low ridge of sand
    /// (CaveSandRing: <paramref name="height"/> tall, <paramref name="width"/> foot to foot) on a circle that grows from <paramref name="fromRadius"/>
    /// to <paramref name="toRadius"/> at <paramref name="speed"/> metres a second, throwing lumps and grains off its crest as it goes, and sinking
    /// away over the last fifth of its run. (348b's "a ring that runs out is water" was the LIP of a hole, a line drawn on the floor. This is a
    /// heap that travels, with sand coming off it.) It is only the look: what it does to Mario is the caller's, on the same radius. Returns its
    /// node (freed when the sand it threw has fallen).</summary>
    public static Node3D Ring(Node parent, Vector3 at, float fromRadius, float toRadius, float speed, float height = 0.5f, float width = 1.9f)
    {
        if (parent == null || !parent.IsInsideTree() || toRadius <= fromRadius || speed <= 0f) return null;
        var root = new Node3D { Name = "CaveSandRing" };
        parent.AddChild(root);
        root.GlobalPosition = at;
        float seconds = (toRadius - fromRadius) / speed, reach = toRadius + 6f;
        Color lit = SandDeep.Lerp(SandPale, 0.55f), shadow = lit.Darkened(0.32f), lumpDark = lit.Darkened(0.14f), lumpPale = lit.Darkened(0.04f);

        var mat = new ShaderMaterial { Shader = GD.Load<Shader>(RingShader) };
        mat.SetShaderParameter("radius", fromRadius); mat.SetShaderParameter("width", width); mat.SetShaderParameter("height", 0f);
        mat.SetShaderParameter("lit", lit); mat.SetShaderParameter("shade", lit.Darkened(0.36f)); mat.SetShaderParameter("seed", (_bursts * 2.399f) % Mathf.Tau);
        // the floor's pools of light, as the floor has them (one it leaves at its shader's own value is left at this shader's, which is the same)
        if (ResourceLoader.Exists(FloorMaterial) && GD.Load<Material>(FloorMaterial) is ShaderMaterial floor)
            foreach (string name in PoolParams)
            {
                Variant v = floor.GetShaderParameter(name);
                if (v.VariantType != Variant.Type.Nil) mat.SetShaderParameter(name, v);
            }
        var ridge = new MeshInstance3D { Name = "Ridge", Mesh = RingMesh(), MaterialOverride = mat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        ridge.CustomAabb = new Aabb(new Vector3(-reach, -1f, -reach), new Vector3(2f * reach, 4f, 2f * reach));
        root.AddChild(ridge);
        ridge.Position = new Vector3(0f, -0.02f, 0f);

        // what comes off its crest: lumps tossed a little way, and grains. Both keep coming all the way out (not one burst), from the ring
        // where the crest is now. The farther out, the longer the ring: the same sand a second is spread thinner, as a wave's is.
        var lumps = Thrown("RingLumps", Kind.Gout, 220, 0.8f, 0f, fromRadius, 2.5f, 5.5f, 24f, 0.35f * speed, 0.8f * speed, 0.3f, 0.75f, lumpDark, lumpPale, reach);
        var grains = Thrown("RingGrains", Kind.Speck, 5200, 0.75f, 0f, fromRadius, 2f, 6.5f, 32f, 0.3f * speed, 0.9f * speed, 0.04f, 0.11f, shadow, lit, reach);
        foreach (var p in new[] { lumps, grains }) { p.OneShot = false; root.AddChild(p); p.Emitting = true; }
        var lumpsAt = (ParticleProcessMaterial)lumps.ProcessMaterial; var grainsAt = (ParticleProcessMaterial)grains.ProcessMaterial;

        void At(float r)
        {
            float k = Mathf.Clamp((r - fromRadius) / (toRadius - fromRadius), 0f, 1f);
            float tall = height * Mathf.SmoothStep(0f, 0.06f, k) * (1f - Mathf.SmoothStep(0.8f, 1f, k));
            mat.SetShaderParameter("radius", r); mat.SetShaderParameter("height", tall);
            foreach (var pm in new[] { lumpsAt, grainsAt }) { pm.EmissionRingRadius = r + 0.3f; pm.EmissionRingInnerRadius = Mathf.Max(0f, r - 0.5f); }
        }
        At(fromRadius);
        var tw = root.CreateTween();
        tw.TweenMethod(Callable.From<float>(At), fromRadius, toRadius, seconds);
        tw.TweenCallback(Callable.From(() =>
        {
            if (!GodotObject.IsInstanceValid(root)) return;
            ridge.Visible = false; lumps.Emitting = false; grains.Emitting = false;
        }));
        _bursts++;
        parent.GetTree().CreateTimer(seconds + 1.6f).Timeout += () => { if (GodotObject.IsInstanceValid(root)) root.QueueFree(); };
        return root;
    }

    /// <summary>351: THE FURROW of something heavy rolling over the sand -- grains thrown up at its foot for as long as it rolls. It is made a
    /// child of <paramref name="rider"/> (the thing that rolls, whose middle is <paramref name="radius"/> over the sand) and goes with it; the
    /// grains it has thrown stay where they were thrown. Freed with the rider.</summary>
    public static GpuParticles3D Trail(Node3D rider, float radius)
    {
        if (rider == null || !rider.IsInsideTree()) return null;
        Color lit = SandDeep.Lerp(SandPale, 0.55f), shadow = lit.Darkened(0.32f);
        var p = Thrown("RollTrail", Kind.Speck, 420, 0.7f, 0f, 0.7f * radius, 1.5f, 4.5f, 40f, 0.3f, 1.6f, 0.035f, 0.09f, shadow, lit, 11f);
        p.OneShot = false;
        rider.AddChild(p);
        p.Position = new Vector3(0f, -radius, 0f);
        p.Emitting = true;
        return p;
    }

    // ------------------------------------------------------------------------------------------------------------------ 352: the pit, the spin
    public const string WhirlShader = Dir + "CaveSandWhirl.gdshader";
    /// <summary>352: THE SAND RUNNING IN to his open mouth -- his pit. A flat disc over the floor that darkens it in arms winding in to the
    /// middle (CaveSandWhirl: the floor, its pools of light and any goop on it show through), and loose grains breaking off all round its
    /// rim and running in. The caller owns it: <see cref="WhirlSet"/> every frame (where it is, how wide, how strong), and frees it. It is
    /// only the look: the pull is the caller's, on the same radius -- the rim is where the pull begins.</summary>
    public static Node3D Whirl(Node parent)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var root = new Node3D { Name = "CaveSandWhirl" };
        parent.AddChild(root);
        var mat = new ShaderMaterial { Shader = GD.Load<Shader>(WhirlShader), RenderPriority = -1 };
        mat.SetShaderParameter("strength", 0f); mat.SetShaderParameter("dark", SandDeep.Darkened(0.75f));
        var disc = new MeshInstance3D { Name = "Disc", CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, MaterialOverride = mat, Visible = false,
            Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y } };
        root.AddChild(disc);
        Color lit = SandDeep.Lerp(SandPale, 0.55f), shadow = lit.Darkened(0.32f);
        var grains = Thrown("WhirlGrains", Kind.Speck, 1400, 0.8f, 0f, 1f, 0.8f, 2.2f, 34f, -6.5f, -2.5f, 0.035f, 0.09f, shadow, lit, 40f);
        grains.OneShot = false;
        root.AddChild(grains);
        grains.Emitting = false;
        return root;
    }
    /// <summary>The pit's whirl put where it is now: its middle on the sand at <paramref name="at"/>, <paramref name="radius"/> metres to its
    /// rim, <paramref name="strength"/> 0 (not there) .. 1.</summary>
    public static void WhirlSet(Node3D whirl, Vector3 at, float radius, float strength)
    {
        if (whirl == null || !GodotObject.IsInstanceValid(whirl)) return;
        whirl.GlobalPosition = new Vector3(at.X, at.Y + BlotLift, at.Z);
        float wide = 2f * Mathf.Max(radius, 0.05f);
        if (whirl.GetNodeOrNull<MeshInstance3D>("Disc") is MeshInstance3D disc)
        {
            disc.Scale = new Vector3(wide, 1f, wide);
            disc.Visible = strength > 0.005f;
            if (disc.MaterialOverride is ShaderMaterial m) m.SetShaderParameter("strength", Mathf.Clamp(strength, 0f, 1f));
        }
        if (whirl.GetNodeOrNull<GpuParticles3D>("WhirlGrains") is GpuParticles3D g && g.ProcessMaterial is ParticleProcessMaterial pm)
        {
            pm.EmissionRingRadius = radius; pm.EmissionRingInnerRadius = Mathf.Max(0f, radius - 0.7f);
            g.Emitting = strength > 0.3f && radius > 1.5f;
        }
    }

    /// <summary>352: THE SAND HIS SPIN THROWS UP -- grains and small lumps flung out from a ring round his feet (<paramref name="radius"/>:
    /// where his leaves' tips sweep the sand) for as long as he turns. Made a child of <paramref name="rider"/> at its feet; what it has
    /// thrown stays where it was thrown. The caller switches it on and off (Emitting) and frees it.</summary>
    public static Node3D SpinDust(Node3D rider, float radius)
    {
        if (rider == null || !rider.IsInsideTree()) return null;
        var root = new Node3D { Name = "CaveSpinDust" };
        rider.AddChild(root);
        root.Position = new Vector3(0f, 0.1f, 0f);
        Color lit = SandDeep.Lerp(SandPale, 0.55f), shadow = lit.Darkened(0.32f), lumpDark = lit.Darkened(0.14f), lumpPale = lit.Darkened(0.04f);
        var grains = Thrown("SpinGrains", Kind.Speck, 2600, 0.8f, 0f, radius, 2.5f, 7f, 38f, 2f, 7f, 0.04f, 0.11f, shadow, lit, 14f);
        var lumps = Thrown("SpinLumps", Kind.Gout, 90, 0.7f, 0f, radius, 2.5f, 5f, 26f, 2f, 5f, 0.3f, 0.7f, lumpDark, lumpPale, 14f);
        foreach (var p in new[] { grains, lumps }) { p.OneShot = false; root.AddChild(p); p.Emitting = false; }
        return root;
    }
    /// <summary>The spin's sand on or off.</summary>
    public static void SpinDustOn(Node3D dust, bool on)
    {
        if (dust == null || !GodotObject.IsInstanceValid(dust)) return;
        foreach (Node n in dust.GetChildren()) if (n is GpuParticles3D p) p.Emitting = on;
    }

    // ------------------------------------------------------------------------------------------------------------------ 357: the spin's whirl
    public const string SpinWhirlShader = Dir + "CaveSpinWhirl.gdshader";
    /// <summary>What his two leaves sweep as he spins (the clip "spin", read off his skeleton joint by joint, the mean of both leaves
    /// over the clip): metres out from his upright axis and metres over his feet, from a little way out along a leaf to past its
    /// tip. 364: his leaves are straightened arms held out, 20 degrees below level (they were a drooping arch): the surface is
    /// all but a shallow cone, from 1.3 m out to one piece past the tip.</summary>
    private static readonly Vector2[] LeafSweep = { new(1.3f, 3.33f), new(2.16f, 3.02f), new(2.85f, 2.77f), new(3.58f, 2.49f), new(4.32f, 2.2f), new(4.8f, 2.02f), new(5.28f, 1.84f) };
    /// <summary>How far round from his front his LEFT leaf lies as he spins (turns; his right leaf is half a turn on): 116 degrees.
    /// 364: it reaches AHEAD of his turning, past his side toward his back (its joints lie 103 to 115 degrees round; it trailed,
    /// at 71).</summary>
    private const float LeafLead = 0.322f;
    /// <summary>The wind round him, foot to top: wide where his leaves' tips sweep the air over the sand, drawn in at his neck, out again
    /// round his head and its petals (his head's middle is 8 m up, its petals 3 m out from it).</summary>
    private static readonly Vector2[] WindBell = { new(5.3f, 0.35f), new(4.5f, 1.5f), new(3.3f, 3.0f), new(2.4f, 4.6f), new(2.7f, 6.0f), new(3.6f, 7.4f), new(3.9f, 8.8f), new(3.4f, 10.2f) };
    /// <summary>How far up that surface, by its length, his head begins (his lips: 5.5 m up).</summary>
    private const float WindBellNeck = 0.52f;
    /// <summary>His own colours, as they are seen, for the streaks of his spin: his leaves and stem, their paler green, his head, his petals.</summary>
    private static readonly Color LeafGreen = new(0.17f, 0.46f, 0.17f), LeafGreenPale = new(0.42f, 0.74f, 0.36f), HeadRed = new(0.86f, 0.13f, 0.1f), PetalOrange = new(1f, 0.6f, 0.16f);
    private static ArrayMesh _smearMesh, _windMesh;
    /// <summary>A surface that goes round the upright axis through a profile of points (x = metres out, y = metres up), foot to top. Its UV:
    /// x once round, growing from his front toward his left -- the way he turns; y 0 at the profile's foot .. 1 at its top, by its length.</summary>
    private static ArrayMesh Revolved(Vector2[] profile, int around = 72)
    {
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        var along = new float[profile.Length];
        for (int j = 1; j < profile.Length; j++) along[j] = along[j - 1] + profile[j].DistanceTo(profile[j - 1]);
        float length = Mathf.Max(along[^1], 1e-4f);
        void V(int i, int j)
        {
            float a = Mathf.Tau * i / around;
            st.SetUV(new Vector2((float)i / around, along[j] / length));
            st.SetNormal(Vector3.Up);
            st.AddVertex(new Vector3(Mathf.Sin(a) * profile[j].X, profile[j].Y, Mathf.Cos(a) * profile[j].X));
        }
        for (int i = 0; i < around; i++)
            for (int j = 0; j + 1 < profile.Length; j++)
            {
                V(i, j); V(i + 1, j); V(i + 1, j + 1);
                V(i, j); V(i + 1, j + 1); V(i, j + 1);
            }
        return st.Commit();
    }
    /// <summary>357 (Jaysonn: "the spin attack should look more like hes spinning"): THE WHIRL OF HIS SPIN -- streaks that lie round him
    /// (CaveSpinWhirl), in three parts. The SMEAR of his leaves: on the surface his two leaves sweep, a comb of streaks trailing behind
    /// each leaf in the leaves' own green -- what a leaf that goes round faster than the eye leaves behind it. His BLUR: on a surface
    /// round his body and his head, broad streaks of his own colours going round with him. The WIND: on the same surface a little
    /// farther out, thin pale streaks of the air and the sand it carries, running round him faster than he turns. Made a child
    /// of <paramref name="rider"/> (freed with it) but put where it belongs by the caller, every frame, with <see cref="SpinWhirlSet"/>.
    /// It is only the look: what his leaves catch is the caller's.</summary>
    public static Node3D SpinWhirl(Node3D rider)
    {
        if (rider == null || !rider.IsInsideTree()) return null;
        var root = new Node3D { Name = "CaveSpinWhirl", TopLevel = true, Visible = false };
        rider.AddChild(root);
        var shader = GD.Load<Shader>(SpinWhirlShader);
        ShaderMaterial Streaks(float rows, float perRow, float lead, float stagger, float scatter, float run, float tail, float thick, float alpha, Color head, Color end)
        {
            var m = new ShaderMaterial { Shader = shader };
            m.SetShaderParameter("strength", 0f); m.SetShaderParameter("rows", rows); m.SetShaderParameter("per_row", perRow);
            m.SetShaderParameter("lead", lead); m.SetShaderParameter("stagger", stagger); m.SetShaderParameter("scatter", scatter);
            m.SetShaderParameter("run", run); m.SetShaderParameter("tail", tail); m.SetShaderParameter("thick", thick);
            m.SetShaderParameter("alpha", alpha); m.SetShaderParameter("tint", head); m.SetShaderParameter("tint_tail", end);
            return m;
        }
        MeshInstance3D Part(string name, ArrayMesh mesh, ShaderMaterial mat)
        {
            var part = new MeshInstance3D { Name = name, Mesh = mesh, MaterialOverride = mat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            root.AddChild(part);
            return part;
        }
        // the leaves' smear: two combs of nine streaks, their heads on the leaves, standing on a surface that turns with him
        Part("Smear", _smearMesh ??= Revolved(LeafSweep), Streaks(9f, 2f, LeafLead, 0f, 0.02f, 0f, 0.8f, 0.8f, 0.62f, LeafGreen, LeafGreenPale));
        // his blur: ten rows of three broad streaks in his own colours -- his stem's and leaves' green up to his neck, his head's red and
        // his petals' orange over it -- all but standing on the surface, so that they go round with him
        ShaderMaterial blur = Streaks(10f, 3f, 0f, 0.13f, 1f, 0.25f, 0.9f, 0.85f, 0.6f, LeafGreen, LeafGreenPale);
        blur.SetShaderParameter("tint_top", HeadRed); blur.SetShaderParameter("tint_tail_top", PetalOrange); blur.SetShaderParameter("top_from", WindBellNeck);
        Part("Blur", _windMesh ??= Revolved(WindBell), blur);
        // the wind: nine rows of three thin pale streaks a little farther out, each row where it likes, running round faster than he turns
        Part("Wind", _windMesh, Streaks(9f, 3f, 0f, 0.19f, 1f, 1.2f, 0.75f, 0.32f, 0.85f, new Color(0.93f, 1f, 1f), SandPale)).Scale = new Vector3(1.12f, 1f, 1.12f);
        return root;
    }
    /// <summary>The spin's whirl put where it belongs: <paramref name="frame"/> is his model's own place and facing (its upright axis his,
    /// leaning as he leans; its front his front), so the smear's heads stay on his leaves. <paramref name="wind"/> 0 (not there) .. 1:
    /// how much of the wind's streaks there is; <paramref name="turning"/> 0 .. 1: how much of his leaves' smear and of his blur.</summary>
    public static void SpinWhirlSet(Node3D whirl, Transform3D frame, float wind, float turning)
    {
        if (whirl == null || !GodotObject.IsInstanceValid(whirl)) return;
        whirl.GlobalTransform = frame;
        whirl.Visible = wind > 0.005f || turning > 0.005f;
        void Part(string name, float much)
        {
            if (whirl.GetNodeOrNull<MeshInstance3D>(name) is not MeshInstance3D part) return;
            part.Visible = much > 0.005f;
            if (part.MaterialOverride is ShaderMaterial m) m.SetShaderParameter("strength", Mathf.Clamp(much, 0f, 1f));
        }
        Part("Wind", wind); Part("Smear", turning); Part("Blur", turning);
    }

    /// <summary>357: THE SAND TURNING UNDER HIS SPIN -- the pit's flat disc (CaveSandWhirl) with other numbers: four dark arms that go round
    /// the way he turns, bent back as a pinwheel's are, the sand in them running OUT to the rim instead of in. It only darkens the
    /// floor. Its rim is where his leaves catch Mario (it stands where the spin's plain dark patch stood). The caller owns it:
    /// <see cref="SwirlSet"/> every tick, and frees it.</summary>
    public static MeshInstance3D Swirl(Node parent)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var mat = new ShaderMaterial { Shader = GD.Load<Shader>(WhirlShader), RenderPriority = -1 };
        mat.SetShaderParameter("strength", 0f); mat.SetShaderParameter("dark", SandDeep.Darkened(0.75f));
        // (the disc's angle grows from the world's x toward its z, and he turns from z toward x: a flow above 0 takes the arms round
        // his way, 1.2 turns a second with four arms; a wind under 0 bends them back from that way and runs them outward)
        mat.SetShaderParameter("arms", 4f); mat.SetShaderParameter("wind", -1.3f); mat.SetShaderParameter("flow", 4.8f);
        mat.SetShaderParameter("deep", 0.6f); mat.SetShaderParameter("streak", 0.88f); mat.SetShaderParameter("grain", 0.15f);
        var disc = new MeshInstance3D { Name = "CaveSpinSwirl", TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, MaterialOverride = mat,
            Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y } };
        parent.AddChild(disc);
        return disc;
    }
    /// <summary>The spin's swirl put where it is now: its middle on the sand at <paramref name="at"/>, <paramref name="radius"/> metres to its
    /// rim, <paramref name="strength"/> 0 (not there) .. 1.</summary>
    public static void SwirlSet(MeshInstance3D swirl, Vector3 at, float radius, float strength)
    {
        if (swirl == null || !GodotObject.IsInstanceValid(swirl)) return;
        swirl.GlobalPosition = new Vector3(at.X, at.Y + BlotLift, at.Z);
        float wide = 2f * Mathf.Max(radius, 0.05f);
        swirl.Scale = new Vector3(wide, 1f, wide);
        swirl.Visible = strength > 0.005f;
        if (swirl.MaterialOverride is ShaderMaterial m) m.SetShaderParameter("strength", Mathf.Clamp(strength, 0f, 1f));
    }

    // ------------------------------------------------------------------------------------------------------------------ 353, 381: a cage's sweep
    // (365 took the sweep and its mark away -- a thrown cage is marked by a patch, as a rock is; 381 brought the sweep back, before
    // the throws, and its mark with it)
    public const string SweepShader = Dir + "CaveSweepMark.gdshader";
    /// <summary>353, 381: WHERE A CAGE IS ABOUT TO SWEEP THE SAND -- a slice of a ring round him that only darkens the floor
    /// (CaveSweepMark): paler from near his feet out to the band (the vine, low over the sand), dark in the band at its rim (the
    /// cage). The caller owns it: <see cref="SweepMarkSet"/> when it changes, and frees it. It is only the look: what it marks is
    /// the caller's.</summary>
    public static MeshInstance3D SweepMark(Node parent)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var mat = new ShaderMaterial { Shader = GD.Load<Shader>(SweepShader), RenderPriority = -1 };
        mat.SetShaderParameter("strength", 0f); mat.SetShaderParameter("dark", SandDeep.Darkened(0.75f));
        var mark = new MeshInstance3D { Name = "CaveSweepMark", TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, MaterialOverride = mat,
            Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y } };
        parent.AddChild(mark);
        return mark;
    }
    /// <summary>The sweep's mark put where it belongs: its middle on the sand at <paramref name="at"/> (where he stands), turned the
    /// way he faces (<paramref name="yawDeg"/>), <paramref name="reach"/> metres to its rim; the paler part from
    /// <paramref name="inner"/> metres out, the dark band from <paramref name="band"/> metres out; the slice from
    /// <paramref name="fromDeg"/> to <paramref name="toDeg"/> (degrees from straight ahead of him, + = to his left; either way
    /// round); <paramref name="strength"/> 0 (not there) .. 1.</summary>
    public static void SweepMarkSet(MeshInstance3D mark, Vector3 at, float yawDeg, float reach, float inner, float band, float fromDeg, float toDeg, float strength)
    {
        if (mark == null || !GodotObject.IsInstanceValid(mark)) return;
        reach = Mathf.Max(reach, 0.5f);
        mark.GlobalPosition = new Vector3(at.X, at.Y + BlotLift, at.Z);
        mark.Rotation = new Vector3(0f, Mathf.DegToRad(yawDeg), 0f);
        mark.Scale = new Vector3(2f * reach, 1f, 2f * reach);
        mark.Visible = strength > 0.005f;
        if (mark.MaterialOverride is not ShaderMaterial m) return;
        m.SetShaderParameter("a_from", Mathf.DegToRad(Mathf.Min(fromDeg, toDeg)));
        m.SetShaderParameter("a_to", Mathf.DegToRad(Mathf.Max(fromDeg, toDeg)));
        m.SetShaderParameter("r_in", Mathf.Clamp(inner / reach, 0f, 1f));
        m.SetShaderParameter("r_band", Mathf.Clamp(band / reach, 0f, 1f));
        m.SetShaderParameter("strength", Mathf.Clamp(strength, 0f, 1f));
    }

    // ------------------------------------------------------------------------------------------------------------------ dark patches
    /// <summary>350: A DARK PATCH flat on the sand -- the shadow of something over it, or where something is about to come down. The caller puts
    /// it where it belongs (its middle ON the sand: it is drawn a little over it), sizes it (its Scale is its width in metres), darkens it
    /// (<see cref="BlotAlpha"/>) and frees it. How dark: the floor's pools of light are far brighter than the picture can show, so a patch
    /// that lets half of a pool through is still pale there. Tried in the cave on a pool and on plain sand: 0.5 is all but invisible on a
    /// pool, 0.7 is faint, 0.85 is a shadow and 0.95 a dark one -- and on plain sand 0.95 is still a dark teal, not a hole.</summary>
    public static MeshInstance3D Blot(Node parent, float alpha)
    {
        if (parent == null || !parent.IsInsideTree()) return null;
        var blot = new MeshInstance3D { Name = "CaveBlot", TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y } };
        blot.MaterialOverride = new StandardMaterial3D
        {
            AlbedoColor = new Color(SandDeep.Darkened(0.75f), alpha), AlbedoTexture = HollowTex(), ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha, CullMode = BaseMaterial3D.CullModeEnum.Disabled, RenderPriority = -1,
        };
        parent.AddChild(blot);
        return blot;
    }
    // (378: the dark BAND, 371's lane for the huge rock's way, went with the lane: its way is not marked)
    /// <summary>How dark a patch is: 0 = not there .. 1.</summary>
    public static void BlotAlpha(MeshInstance3D blot, float alpha)
    {
        if (blot != null && GodotObject.IsInstanceValid(blot) && blot.MaterialOverride is StandardMaterial3D m) m.AlbedoColor = new Color(m.AlbedoColor, Mathf.Clamp(alpha, 0f, 1f));
    }
    /// <summary>How high over the sand a patch is drawn (metres): over the sand's own swell (5 cm) and the goop that may lie on it (6 cm).</summary>
    public const float BlotLift = 0.08f;
    /// <summary>Where a patch's edge is to the eye, as a part of its half width: it is whole out to 0.55 and gone at 1, so half as dark here.
    /// A patch that marks where something hurts is sized so that THIS is the hurting radius: its Scale = 2 x radius / BlotEdge.</summary>
    public const float BlotEdge = 0.775f;
}
