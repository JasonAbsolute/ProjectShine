using Godot;
using System;

/// <summary>
/// SMS 351: A ROCK the cave's Petey throws up out of the sand after he has dived into it (the remade fight, <see cref="SmsPeteyCaveBoss"/>;
/// Partners in Time's Petey "dives into the sand and ejects rocks", and how he dives tells which way they come). Built here: a lump of the
/// cave's own stone (the ledge's boulders' shape and their material, Cave/CaveStone.tres). Two ways, as his dive was (358: the front
/// flip's spread is lobbed, the sailor dive's one rock is rolled):
///   LOBBED: thrown high from where he is under the sand to a spot that is marked on the floor by a dark patch
///   from the moment it leaves. It comes down there, breaks, and hurts Mario within HurtRadius of the spot. Anything upright in its way
///   (a trunk, a stone's side) breaks it in the air.
///   ROLLED: it comes up out of the sand and rolls over the floor the way it was sent, a furrow of grains behind it.
///   It hurts Mario it runs into unless his feet are over it (a jump clears a small one), and it breaks against the ledge or any
///   stone -- or crumbles when it has rolled RollMetres.
///   371 (Jaysonn: "lets make the one rock huge for the streight dive"): the rolled one is now HUGE, 3 m in radius, and no jump
///   clears it. So ITS WAY IS MARKED: a dark LANE on the sand, as wide as the rock catches, from the rock to where it will
///   break, there from the moment it begins to come up: be off it. A bigger rock is longer coming up out of the sand (the 3 m
///   one a second; it hurts with as much of it as is out), rocks with longer steps, and breaks into more; and its way is tested for anything upright no higher than
///   just under the ledge's top, so that a rock taller than the ledge breaks against the ledge's edge and not inside it.
/// Made and sent by SmsPeteyCaveBoss (ThrowRock), which is told how it ended; it frees itself. It has no body of its own: each physics
/// frame its way is tested against the map (a ray on the map's layer) and against Mario.
/// </summary>
public partial class SmsPeteyRock : Node3D
{
    public enum Kind { Lob, Roll }
    /// <summary>How it ended: on the ground (a lob landing), against something upright, on Mario, or rolled out.</summary>
    public enum Ending { Ground, Stone, Mario, Spent }
    /// <summary>Metres a second squared a lobbed rock falls at (a 1.25 s throw rises 5 m over the straight line).</summary>
    public const float Gravity = 26f;
    private const string StoneMaterial = "res://assets/Sms/Enemy/BossPakkun/Cave/CaveStone.tres";
    /// <summary>The stone's colours for the pieces it breaks into (CaveStone's dark and its pale), as they are seen.</summary>
    public static readonly Color StoneDark = new(0f, 0.26f, 0.23f), StonePale = new(0.13f, 0.68f, 0.58f);

    public SmsPeteyCaveBoss Boss;
    public Mario Mario;
    /// <summary>The sand's height; the rock's radius; how far round a lob's landing it hurts; a rolled rock's speed (metres a second), how far it
    /// rolls before it crumbles, and the middle and radius of the floor it rolls on (past that it has met the ledge).</summary>
    public float FloorY, Radius = 0.8f, HurtRadius = 1.8f, RollSpeed = 11f, RollMetres = 44f, RoomRadius = 35.6f;
    public Vector3 RoomCentre;
    /// <summary>371, a ROLLED rock: how much wider than itself it catches Mario to each side (his own body); how high over the sand
    /// his feet have to be for it to go under him, as a share of its radius; the seconds a rock RiseRadius in radius takes up
    /// out of the sand (a bigger one longer, by its radius to the power one and a half); the height over the sand, at the most, at which its way
    /// is tested for anything upright (just under the ledge's top, 1.92 m); and from what radius a rock is built of more
    /// points (a big one's outline shows its corners).</summary>
    public const float CatchBeside = 0.42f, ClearShare = 1.7f, RiseSeconds = 0.25f, RiseRadius = 1.2f, FeelAtMost = 1.8f, FineFrom = 2f;
    public Kind How { get; private set; }
    public Vector3 Target { get; private set; }
    public bool Ended { get; private set; }
    /// <summary>371, a rolled rock's LANE: whether it is marked on the sand now; how far to each side of its middle line it catches
    /// Mario (the lane's half width); where on the sand it came up, the way it rolls, how far from there it will break (metres),
    /// and how far it has rolled; how high his feet have to be to clear it; whether it is wholly up out of the sand.</summary>
    public bool LaneOn => _lane != null && IsInstanceValid(_lane) && _lane.Visible;
    public float LaneHalf => Radius + CatchBeside;
    public Vector3 LaneFrom { get; private set; }
    public Vector3 Way => _dir;
    public float LaneMetres { get; private set; }
    public float Rolled => _rolled;
    public float ClearHeight => ClearShare * Radius;
    public bool IsUp => How == Kind.Roll && _age >= _rise;
    /// <summary>How long a rolled rock is coming up out of the sand (seconds).</summary>
    public float RiseTakes => _rise;

    private Vector3 _vel, _dir, _spinAxis = Vector3.Right;
    private float _age, _flight = 1f, _rolled, _spin, _gravity = Gravity, _rise = RiseSeconds;
    private MeshInstance3D _rock, _blot, _lane;
    private GpuParticles3D _trail;
    private static readonly ArrayMesh[] _meshes = new ArrayMesh[6];
    private static Material _stone;
    private static int _made;

    /// <summary>The rock's look: the cave's stone.</summary>
    public static Material Stone() => _stone ??= ResourceLoader.Exists(StoneMaterial) ? GD.Load<Material>(StoneMaterial) : new StandardMaterial3D { AlbedoColor = new Color(0f, 0.45f, 0.39f), Roughness = 1f };

    /// <summary>A lump of rock a metre in radius, one of three: a rounded block (between a ball and a box) with lumps, as the ledge's boulders are
    /// built (tools/cave/gen_petey_cave.gd, build_boulders). Its points carry what CaveRock reads from a mesh: red = how open to the light
    /// (all of it the same: a rock that turns must not carry a dark side round with it), alpha = its share of the paler colour.
    /// 371: <paramref name="fine"/> = the same lump of twice as many points each way, for a rock big enough to show its corners.</summary>
    public static ArrayMesh RockMesh(int variant, bool fine = false)
    {
        variant = ((variant % 3) + 3) % 3;
        int slot = variant + (fine ? 3 : 0);
        if (_meshes[slot] != null) return _meshes[slot];
        int around = fine ? 28 : 14, up = fine ? 18 : 9;
        float e = 2f / 2.6f, wob = 0.24f;
        var noise = new FastNoiseLite { Seed = 351 + variant * 17, Frequency = 0.9f, NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex };
        Vector3 half = variant switch { 0 => new Vector3(1f, 0.82f, 0.9f), 1 => new Vector3(0.92f, 0.9f, 1f), _ => new Vector3(1f, 0.74f, 0.84f) };
        static float Sp(float x, float p) => MathF.Sign(x) * MathF.Pow(MathF.Abs(x), p);
        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);
        st.SetSmoothGroup(0);
        for (int i = 0; i <= up; i++)
        {
            float v = -MathF.PI * 0.5f + MathF.PI * i / up;
            float cv = MathF.Pow(MathF.Max(MathF.Cos(v), 0f), e), sv = Sp(MathF.Sin(v), e);
            for (int j = 0; j < around; j++)
            {
                float u = MathF.Tau * j / around;
                var p = new Vector3(half.X * cv * Sp(MathF.Cos(u), e), half.Y * sv, half.Z * cv * Sp(MathF.Sin(u), e));
                p *= 1f + wob * noise.GetNoise3Dv(p * 1.7f);
                st.SetColor(new Color(0.86f, 0.5f, 0f, 0.3f + 0.2f * (variant % 2)));
                st.AddVertex(p);
            }
        }
        for (int i = 0; i < up; i++)
            for (int j = 0; j < around; j++)
            {
                // (the engine's front face is the one whose points go round clockwise as it is looked at: from outside, a -> b -> c)
                int a = i * around + j, b = i * around + (j + 1) % around, c = (i + 1) * around + j, d = (i + 1) * around + (j + 1) % around;
                st.AddIndex(a); st.AddIndex(b); st.AddIndex(c);
                st.AddIndex(b); st.AddIndex(d); st.AddIndex(c);
            }
        st.GenerateNormals();
        return _meshes[slot] = st.Commit();
    }

    private void Dress()
    {
        _rock = new MeshInstance3D { Name = "Rock", Mesh = RockMesh(_made, Radius >= FineFrom), MaterialOverride = Stone(), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(_rock);
        _rock.Scale = Vector3.One * Radius;
        _rock.Rotation = new Vector3(_made * 1.3f, _made * 2.1f, _made * 0.7f);
        _made++;
    }

    /// <summary>LOBBED from <paramref name="from"/> to come down at <paramref name="target"/> after <paramref name="seconds"/>, going
    /// <paramref name="height"/> metres over the straight line between them on its way (358: a spread goes up HIGH and comes down steeply
    /// on its mark -- on a flat arc a rock bound for a mark beyond Mario went through him on its way there; 0 = as high as the game's
    /// gravity takes it in that time). Call once, after it is in the tree.</summary>
    public void Lob(Vector3 from, Vector3 target, float seconds, float height = 0f)
    {
        How = Kind.Lob;
        _flight = MathF.Max(0.3f, seconds);
        _gravity = height > 0.1f ? 8f * height / (_flight * _flight) : Gravity;
        Target = target;
        GlobalPosition = from;
        _vel = (target - from) / _flight + Vector3.Up * (0.5f * _gravity * _flight);
        _spinAxis = new Vector3(_vel.Z, 0f, -_vel.X).LengthSquared() > 0.01f ? new Vector3(_vel.Z, 0f, -_vel.X).Normalized() : Vector3.Right;
        Dress();
        _blot = SmsCaveSandFx.Blot(GetParent(), 0f);
        PlaceBlot(0f);
    }

    /// <summary>ROLLED from <paramref name="from"/> (a spot on the sand: it comes up out of it there) along <paramref name="dir"/>. Call once, after it is in the tree.</summary>
    public void Roll(Vector3 from, Vector3 dir, float speed)
    {
        How = Kind.Roll;
        _dir = new Vector3(dir.X, 0f, dir.Z).Normalized();
        RollSpeed = speed;
        GlobalPosition = new Vector3(from.X, FloorY - Radius, from.Z);
        _spinAxis = new Vector3(_dir.Z, 0f, -_dir.X);
        Target = from + _dir * RollMetres;
        // (a bigger rock is longer coming up, and more than in proportion: a six-metre one heaved up in 0.6 s looked shot out of the
        // sand, and left a Mario who stood on its line 0.75 s to be 3.4 m to the side -- driven: clear by 0.4 m with a player's 0.3 s
        // to see it. By the radius to the power one and a half it is a second, for the 3 m rock)
        _rise = RiseSeconds * MathF.Pow(MathF.Max(1f, Radius / RiseRadius), 1.5f);
        Dress();
        _trail = SmsCaveSandFx.Trail(this, Radius);
        // 371: its lane, on the sand from now on
        LaneFrom = new Vector3(from.X, FloorY, from.Z);
        LaneMetres = WayAhead();
        _lane = SmsCaveSandFx.Band(GetParent(), 0f);
        PlaceLane();
    }

    /// <summary>How high over the sand a rolled rock's way is tested for anything upright, and how far ahead of its middle the rock
    /// reaches at that height (a ball: its own radius at its middle's height, less lower down).</summary>
    private float FeelHeight => MathF.Min(Radius, FeelAtMost);
    private float FeelAhead { get { float under = Radius - FeelHeight; return MathF.Sqrt(MathF.Max(0f, Radius * Radius - under * under)); } }

    /// <summary>371: how far from where it came up a rolled rock's front will get: to the first upright thing in its way (the ledge's
    /// face, a stone, a trunk), no farther than the floor it rolls on reaches that way, nor than it rolls before it crumbles.</summary>
    private float WayAhead()
    {
        float most = RollMetres + Radius;
        Vector3 at = new(LaneFrom.X, FloorY + FeelHeight, LaneFrom.Z);
        var ray = PhysicsRayQueryParameters3D.Create(at, at + _dir * most, 1);
        ray.Exclude = Skip();
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        if (hit.Count > 0 && ((Vector3)hit["normal"]).Y < 0.7f)
        {
            Vector3 p = (Vector3)hit["position"];
            most = MathF.Min(most, new Vector2(p.X - at.X, p.Z - at.Z).Length());
        }
        Vector2 o = new(LaneFrom.X - RoomCentre.X, LaneFrom.Z - RoomCentre.Z), d = new(_dir.X, _dir.Z);
        float b = o.Dot(d), disc = b * b - (o.LengthSquared() - RoomRadius * RoomRadius);
        if (disc > 0f) most = MathF.Min(most, MathF.Max(0f, -b + MathF.Sqrt(disc)) + Radius);
        return most;
    }

    /// <summary>371: the lane on the sand: from the rock, along its way, to where it will break; as wide as it catches (the band's
    /// edge is where it hurts). It comes up with the rock and is shorter as the rock rolls along it. (A band, whole along its
    /// length: as a long dark patch it faded toward its ends and was faintest between the rock and Mario -- seen in the
    /// pictures of the first build.)</summary>
    private void PlaceLane()
    {
        if (_lane == null || !IsInstanceValid(_lane)) return;
        float left = LaneMetres - _rolled;
        _lane.Visible = left > 0.3f;
        if (!_lane.Visible) return;
        Vector3 across = new(_dir.Z, 0f, -_dir.X), mid = LaneFrom + _dir * (_rolled + 0.5f * left);
        _lane.GlobalTransform = new Transform3D(new Basis(across * (2f * LaneHalf / SmsCaveSandFx.BlotEdge), Vector3.Up, _dir * left),
            new Vector3(mid.X, FloorY + SmsCaveSandFx.BlotLift, mid.Z));
        // (a shadow's darkness from its first moment -- on one of the floor's pools of light anything under 0.85 is pale -- and darker as the rock comes up)
        SmsCaveSandFx.BlotAlpha(_lane, 0.85f + 0.1f * Mathf.Clamp(_age / _rise, 0f, 1f));
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Ended || _rock == null) return;
        float dt = (float)delta;
        _age += dt;
        if (How == Kind.Lob) LobStep(dt); else RollStep(dt);
    }

    private void LobStep(float dt)
    {
        Vector3 from = GlobalPosition;
        _vel.Y -= _gravity * dt;
        Vector3 to = from + _vel * dt;
        _spin += 5.5f * dt;
        _rock.Rotation = Vector3.Zero; _rock.Rotate(_spinAxis, _spin);
        PlaceBlot(_age);
        bool live = Mario != null && IsInstanceValid(Mario);
        if (live && (Mario.GlobalPosition + Vector3.Up * 0.9f - to).Length() < Radius + 0.5f) { End(to, Ending.Mario); return; }
        // (on its way UP out of the sand it is not tested: it starts in the floor)
        if (_vel.Y < 0f || to.Y > FloorY + 2f * Radius)
        {
            var ray = PhysicsRayQueryParameters3D.Create(from, to + _vel.Normalized() * (0.7f * Radius), 1);
            ray.Exclude = Skip();
            var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
            if (hit.Count > 0) { End((Vector3)hit["position"], ((Vector3)hit["normal"]).Y > 0.7f ? Ending.Ground : Ending.Stone); return; }
        }
        if (to.Y < FloorY - 3f || _age > _flight + 5f) { End(to, Ending.Spent); return; }
        GlobalPosition = to;
    }

    private void RollStep(float dt)
    {
        // up out of the sand over its first quarter of a second (371: a bigger one as much longer as it is bigger), already on its way
        float up = Mathf.Clamp(_age / _rise, 0f, 1f);
        float step = RollSpeed * dt * (0.35f + 0.65f * up);
        Vector3 from = GlobalPosition;
        Vector3 to = from + _dir * step;
        // (it hops a little as it goes: a rock, not a wheel -- 371: a bigger one with longer steps)
        to.Y = FloorY - Radius + 2f * Radius * up * up * (3f - 2f * up) + 0.12f * Radius * MathF.Abs(MathF.Sin(_rolled * 1.9f * RiseRadius / MathF.Max(RiseRadius, Radius)));
        _rolled += step;
        _spin += step / Radius;
        _rock.Rotation = Vector3.Zero; _rock.Rotate(_spinAxis, _spin);
        PlaceLane();
        bool live = Mario != null && IsInstanceValid(Mario);
        // It takes Mario it runs into. 371: AS MUCH OF IT AS IS OUT OF THE SAND does, from the first: a rock that is a second
        // coming up is a long way along its lane by then, and one that hurt only when it was wholly up went through a Mario who
        // stood near where it came up. Its reach is as wide as it is at the sand's height while its middle is still under
        // the sand, and it goes under him whose feet are over ClearShare of half its height out of the sand (wholly up:
        // its radius and a body to each side, and ClearShare times its radius -- as before)
        float top = to.Y + Radius - FloorY;
        if (live && top > 0.3f)
        {
            Vector3 m = Mario.GlobalPosition;
            bool down = Mario.stateOfMario == Mario.MarioState.hurt || Mario.stateOfMario == Mario.MarioState.dead;
            float under = MathF.Max(0f, FloorY - to.Y), reach = MathF.Sqrt(MathF.Max(0f, Radius * Radius - under * under)) + CatchBeside;
            if (!down && new Vector2(m.X - to.X, m.Z - to.Z).Length() < reach && m.Y - FloorY < 0.5f * ClearShare * top) { End(to, Ending.Mario); return; }
        }
        // the ledge's face, a stone: anything upright in its way breaks it (371: tested no higher than just under the ledge's top,
        // and as far ahead as the rock reaches at that height: a rock taller than the ledge meets its edge)
        float feel = FloorY + FeelHeight;
        var ray = PhysicsRayQueryParameters3D.Create(new Vector3(from.X, feel, from.Z), new Vector3(to.X, feel, to.Z) + _dir * FeelAhead, 1);
        ray.Exclude = Skip();
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        if (hit.Count > 0 && ((Vector3)hit["normal"]).Y < 0.7f) { End((Vector3)hit["position"], Ending.Stone); return; }
        if (_rolled >= RollMetres || new Vector2(to.X - RoomCentre.X, to.Z - RoomCentre.Z).Length() > RoomRadius) { End(to, Ending.Spent); return; }
        GlobalPosition = to;
    }

    private Godot.Collections.Array<Rid> Skip()
    {
        var skip = new Godot.Collections.Array<Rid>();
        if (Mario != null && IsInstanceValid(Mario)) skip.Add(Mario.GetRid());
        if (Boss != null && IsInstanceValid(Boss))
        {
            skip.Add(Boss.GetRid());
            // (363, 366: a rock leaves the sand where his head goes in, inside the ball of his buried head, and is not stopped by it)
            Rid head = Boss.HeadBlockRid;
            if (head.IsValid) skip.Add(head);
            Boss.SkipSmallFry(skip, true);                       // (368: nor by the goop's Goobles and his own piranhas: they are no shield)
        }
        return skip;
    }

    /// <summary>The patch where a lobbed rock will come down: there from the moment it is thrown, growing; its edge is where it hurts.</summary>
    private void PlaceBlot(float age)
    {
        if (_blot == null || !IsInstanceValid(_blot)) return;
        float k = Mathf.Clamp(age / _flight, 0f, 1f);
        _blot.GlobalPosition = new Vector3(Target.X, MathF.Max(Target.Y, FloorY) + SmsCaveSandFx.BlotLift, Target.Z);
        _blot.Scale = Vector3.One * (2f * HurtRadius / SmsCaveSandFx.BlotEdge * (0.55f + 0.45f * k));
        SmsCaveSandFx.BlotAlpha(_blot, 0.72f + 0.23f * k);
    }

    private void End(Vector3 at, Ending how)
    {
        Ended = true;
        Node parent = GetParent();
        bool live = Mario != null && IsInstanceValid(Mario);
        Vector3 m = live ? Mario.GlobalPosition : Vector3.Zero;
        bool hurt = how == Ending.Mario;
        if (how == Ending.Ground && live)
            hurt = new Vector2(m.X - at.X, m.Z - at.Z).Length() <= HurtRadius && MathF.Abs(m.Y - at.Y) < 1.7f
                && Mario.stateOfMario != Mario.MarioState.hurt && Mario.stateOfMario != Mario.MarioState.dead;
        if (parent != null)
        {
            // it breaks: pieces of stone (371: a bigger rock into more), and on the floor the sand it throws up
            SmsCaveSandFx.Burst(parent, at + Vector3.Up * 0.2f, 0.45f + 0.5f * Radius, (int)(44f * MathF.Max(1f, Radius / RiseRadius)), StoneDark, StonePale, false, 2.2f);
            if (how == Ending.Ground && at.Y < FloorY + 0.4f) SmsCaveSandFx.Sandy(parent, new Vector3(at.X, FloorY, at.Z), 0.8f, 46, false);
        }
        if (hurt) Mario.TakeDamage(at, Mario.SmsDamageProfile.EnemyCommon);
        if (Boss != null && IsInstanceValid(Boss)) Boss.RockEnded(at, How, how, hurt);
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();
        if (_lane != null && IsInstanceValid(_lane)) _lane.QueueFree();
        QueueFree();
    }

    public override void _ExitTree()
    {
        if (_blot != null && IsInstanceValid(_blot)) _blot.QueueFree();   // (the level left with the rock still in the air)
        if (_lane != null && IsInstanceValid(_lane)) _lane.QueueFree();
    }
}
