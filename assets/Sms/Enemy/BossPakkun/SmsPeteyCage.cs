using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 353: ONE OF THE CAGES of the cave's Petey (the remade fight, <see cref="SmsPeteyCaveBoss"/>; Brawl's Petey holds a cage in each
/// hand and "attacks by swinging the cages"). Built here: a tall round cage woven of the cave's own vine (Cave/CaveVine.tres) -- ten
/// bars winding up to a knot, three hoops, thorns on the hoops -- with one of the island's people shut in it (PrisonerScene: a Pianta),
/// and the vine it hangs by. It is his: he hauls it up out of the sand, carries it and (365) THROWS it -- it flies, tumbles on along
/// the sand and rights itself, all as he puts it (<see cref="Carry"/>) -- and it does only what it is told. What it is, by turns:
///   UNDER   in the sand, not seen (before he has hauled it up, and when the sand has taken it back).
///   HELD    in his leaf, or thrown and not yet at rest: he puts it where it is every physics frame (<see cref="Carry"/>) and says
///           where its vine leaves his leaf (<see cref="VineFrom"/>). It has no body; what it does to Mario is his to decide.
///   STUCK   fast in the sand where his throw left it (<see cref="Stick"/>), deep enough that its top can be jumped onto. Solid: Mario stands
///           on it. LYING is the same thing, come about another way: let fall as he went over (<see cref="Drop"/>, by way of FALLING).
///   SINKING the sand takes it back (<see cref="SinkAway"/>): down out of sight, then UNDER again, its prisoner with it.
///   BROKEN  burst open (<see cref="Burst"/>: Mario's ground pound on it while it stands in the sand, or Petey's end): pieces of vine
///           fly, and the prisoner is OUT -- a jump for joy where he stands, then a great leap to the cave's ledge, where he is put
///           down as the islander he is (SmsNpc.SmsPutDown: alive again, dancing). The cage then frees itself.
/// The prisoner is NOT a child of the cage (he outlives it): he is made beside it, switched off (no processing, no body) and carried
/// about by it until he is free. A cage made with no PrisonerScene is an empty one.
/// </summary>
public partial class SmsPeteyCage : Node3D
{
    public enum State { Under, Held, Stuck, Lying, Falling, Sinking, Broken }
    /// <summary>The cage's size, metres: its radius and its height (a Pianta stands 3.1 m tall with his tree, and is 2.7 m through).</summary>
    public const float Radius = 1.6f, Height = 4.2f;
    /// <summary>How deep a cage stands in the sand (its top is then 2.3 m over it: a jump lands on it); metres a second the sand takes
    /// it down; metres a second squared it falls; seconds its freed prisoner jumps for joy before he leaps, and how far up the cage
    /// he stands.</summary>
    public const float RestSink = 1.9f, SinkSpeed = 4.5f, FallGravity = 30f, CheerSeconds = 1.1f, PrisonerLift = 0.18f;
    private const int VineParts = 7;
    private const string VineMaterial = "res://assets/Sms/Enemy/BossPakkun/Cave/CaveVine.tres";
    /// <summary>The vine's colours for the pieces a cage bursts into (CaveVine's dark and its pale), as they are seen.</summary>
    public static readonly Color VineDark = new(0.03f, 0.16f, 0.16f), VinePale = new(0.09f, 0.48f, 0.45f);

    public SmsPeteyCaveBoss Boss;
    public PackedScene PrisonerScene;
    /// <summary>The sand's height; the cave's middle and how far from it the ledge's free strip is (where a freed prisoner lands), and
    /// the spots already taken there (one list for all of Petey's cages).</summary>
    public float FloorY, PerchRadius = 39.5f;
    public Vector3 ArenaCentre;
    public List<Vector3> Perches = new();
    public bool DebugPrint;

    public State Now { get; private set; } = State.Under;
    /// <summary>He has had it up out of the sand at least once.</summary>
    public bool EverHauled { get; private set; }
    /// <summary>It stands in the sand and Mario can stand on it.</summary>
    public bool Solid => _solid != null && _solid.CollisionLayer != 0;
    public StaticBody3D SolidBody => _solid;
    /// <summary>The prisoner: the node (null = an empty cage), whether he is out of the cage, and whether he has come to rest on the ledge.</summary>
    public Node3D Prisoner => _prisoner;
    public bool PrisonerFreed { get; private set; }
    public bool PrisonerSettled { get; private set; }
    public Vector3 PerchSpot { get; private set; }
    /// <summary>Its foot, its middle, its top and the knot its vine is tied to, in the world.</summary>
    public Vector3 Foot => GlobalPosition;
    public Vector3 Centre => GlobalTransform * new Vector3(0f, Height * 0.5f, 0f);
    public Vector3 Top => GlobalTransform * new Vector3(0f, Height, 0f);
    public Vector3 Knot => GlobalTransform * new Vector3(0f, Height + 0.12f, 0f);
    public Vector3 UpAxis => GlobalTransform.Basis.Y.Normalized();

    private MeshInstance3D _mesh; private StaticBody3D _solid;
    private readonly MeshInstance3D[] _vine = new MeshInstance3D[VineParts];
    private Node3D _prisoner; private AnimationPlayer _prisonerAnim; private uint _prisonerLayer, _prisonerMask;
    private Vector3 _restFoot, _restUp = Vector3.Up, _leapFrom;
    private float _fallV, _wobble, _wobbleT, _cheerLeft, _leapT, _leapSeconds = 1f, _leapRise = 5f;
    private bool _burstInSand, _done;
    private static ArrayMesh _cageMesh, _vineMesh;
    private static Material _vineMat;

    // ------------------------------------------------------------------------------------------------------------------ the look
    /// <summary>The cage's and the vine's look: the cave's vine.</summary>
    public static Material Vine() => _vineMat ??= ResourceLoader.Exists(VineMaterial) ? GD.Load<Material>(VineMaterial) : new StandardMaterial3D { AlbedoColor = new Color(0.06f, 0.35f, 0.35f), Roughness = 1f };

    /// <summary>A mesh put together by hand: points with their normals and their colours, and triangles that face the way their points'
    /// normals do (the engine's front face is the one whose points go round clockwise as it is looked at).</summary>
    private sealed class Builder
    {
        public readonly List<Vector3> V = new(), N = new();
        public readonly List<Color> C = new();
        public readonly List<int> I = new();
        public int Add(Vector3 v, Vector3 n, Color c) { V.Add(v); N.Add(n); C.Add(c); return V.Count - 1; }
        public void Tri(int a, int b, int c)
        {
            if ((V[b] - V[a]).Cross(V[c] - V[a]).Dot(N[a] + N[b] + N[c]) > 0f) (b, c) = (c, b);
            I.Add(a); I.Add(b); I.Add(c);
        }
        public void Quad(int a, int b, int c, int d) { Tri(a, b, c); Tri(b, d, c); }
        /// <summary>A round rod along a line: <paramref name="at"/> gives the line (0..1; a ring's goes on round past both ends),
        /// <paramref name="side"/> is any way that never lies along it.</summary>
        public void Tube(Func<float, Vector3> at, int segs, float radius, int sides, Vector3 side, Color c, bool ring)
        {
            int first = V.Count, rings = ring ? segs : segs + 1;
            for (int j = 0; j < rings; j++)
            {
                float u = j / (float)segs;
                Vector3 p = at(u);
                Vector3 t = (at(ring ? u + 0.01f : MathF.Min(u + 0.01f, 1f)) - at(ring ? u - 0.01f : MathF.Max(u - 0.01f, 0f))).Normalized();
                Vector3 n1 = t.Cross(side).Normalized(), n2 = t.Cross(n1).Normalized();
                for (int k = 0; k < sides; k++)
                {
                    float a = Mathf.Tau * k / sides;
                    Vector3 n = n1 * MathF.Cos(a) + n2 * MathF.Sin(a);
                    Add(p + n * radius, n, c);
                }
            }
            for (int j = 0; j < segs; j++)
            {
                int r0 = first + j * sides, r1 = first + (j + 1) % rings * sides;
                for (int k = 0; k < sides; k++) Quad(r0 + k, r0 + (k + 1) % sides, r1 + k, r1 + (k + 1) % sides);
            }
        }
        /// <summary>A thorn: a cone from <paramref name="foot"/> to <paramref name="tip"/>.</summary>
        public void Thorn(Vector3 foot, Vector3 tip, float radius, Color c)
        {
            Vector3 t = (tip - foot).Normalized();
            Vector3 n1 = t.Cross(MathF.Abs(t.Y) < 0.9f ? Vector3.Up : Vector3.Right).Normalized(), n2 = t.Cross(n1).Normalized();
            int first = V.Count;
            const int sides = 5;
            for (int k = 0; k < sides; k++)
            {
                float a = Mathf.Tau * k / sides;
                Vector3 n = n1 * MathF.Cos(a) + n2 * MathF.Sin(a);
                Add(foot + n * radius, (n + t * 0.3f).Normalized(), c);
            }
            int apex = Add(tip, t, c);
            for (int k = 0; k < sides; k++) Tri(first + k, first + (k + 1) % sides, apex);
        }
        /// <summary>A ball.</summary>
        public void Ball(Vector3 mid, float radius, Color c)
        {
            const int around = 9, up = 6;
            int first = V.Count;
            for (int i = 0; i <= up; i++)
            {
                float v = -MathF.PI * 0.5f + MathF.PI * i / up;
                for (int j = 0; j < around; j++)
                {
                    float u = Mathf.Tau * j / around;
                    var n = new Vector3(MathF.Cos(v) * MathF.Cos(u), MathF.Sin(v), MathF.Cos(v) * MathF.Sin(u));
                    Add(mid + n * radius, n, c);
                }
            }
            for (int i = 0; i < up; i++)
                for (int j = 0; j < around; j++)
                    Quad(first + i * around + j, first + i * around + (j + 1) % around, first + (i + 1) * around + j, first + (i + 1) * around + (j + 1) % around);
        }
        /// <summary>A flat round plate lying level at <paramref name="y"/>, seen from above and from below.</summary>
        public void Plate(float y, float radius, Color c)
        {
            const int around = 20;
            foreach (float way in new[] { 1f, -1f })
            {
                var n = new Vector3(0f, way, 0f);
                int mid = Add(new Vector3(0f, y + 0.02f * way, 0f), n, c), first = V.Count;
                for (int j = 0; j < around; j++) { float u = Mathf.Tau * j / around; Add(new Vector3(MathF.Cos(u) * radius, y + 0.02f * way, MathF.Sin(u) * radius), n, c); }
                for (int j = 0; j < around; j++) Tri(mid, first + j, first + (j + 1) % around);
            }
        }
        public ArrayMesh Commit()
        {
            var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = V.ToArray();
            arrays[(int)Mesh.ArrayType.Normal] = N.ToArray();
            arrays[(int)Mesh.ArrayType.Color] = C.ToArray();
            arrays[(int)Mesh.ArrayType.Index] = I.ToArray();
            var mesh = new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            return mesh;
        }
    }

    /// <summary>How wide the cage is at a height (metres from its foot): it widens a little from its foot, stands straight, and closes
    /// in a dome to the knot.</summary>
    private static float WidthAt(float y)
    {
        float h = Mathf.Clamp(y / Height, 0f, 1f);
        if (h < 0.16f) return Radius * (0.84f + 0.16f * Mathf.SmoothStep(0f, 0.16f, h));
        if (h < 0.60f) return Radius;
        float k = (h - 0.60f) / 0.40f;
        return Radius * (0.05f + 0.95f * MathF.Sqrt(MathF.Max(0f, 1f - k * k)));
    }

    /// <summary>The cage, its foot at the origin and its knot Height up, made once. Its points carry what CaveRock reads from a mesh:
    /// red = how open to the light (all of it the same: a cage that turns must not carry a dark side round with it), green = how high in
    /// the cave (low: it is not darkened as the roof is), blue = its share of the vines' sway (none: it does not wave in the draught),
    /// alpha = its share of the paler colour.</summary>
    public static ArrayMesh CageMesh()
    {
        if (_cageMesh != null) return _cageMesh;
        var b = new Builder();
        Color bar = new(0.86f, 0.12f, 0f, 0.45f), hoop = new(0.86f, 0.12f, 0f, 0.2f), floor = new(0.5f, 0.12f, 0f, 0.05f), thorn = new(0.95f, 0.12f, 0f, 0.9f);
        const int bars = 10;
        float wind = Mathf.DegToRad(26f);
        for (int i = 0; i < bars; i++)
        {
            float a0 = Mathf.Tau * i / bars;
            // (a bar's "side" is the way round the cage at its foot: a bar goes up, in and a little round, never that way)
            var side = new Vector3(-MathF.Sin(a0), 0f, MathF.Cos(a0));
            b.Tube(u => { float y = 0.03f + (Height - 0.03f) * u, a = a0 + wind * u, r = WidthAt(y); return new Vector3(MathF.Cos(a) * r, y, MathF.Sin(a) * r); },
                18, 0.115f, 6, side, bar, false);
        }
        foreach ((float h, float thick) in new[] { (0.02f, 0.15f), (0.33f, 0.1f), (0.60f, 0.12f) })
        {
            float y = Height * h, r = WidthAt(y);
            b.Tube(u => new Vector3(MathF.Cos(Mathf.Tau * u) * r, y, MathF.Sin(Mathf.Tau * u) * r), 30, thick, 6, Vector3.Up, hoop, true);
            if (h < 0.1f) continue;
            // thorns between the bars, pointing out and a little up
            for (int i = 0; i < bars; i++)
            {
                float a = Mathf.Tau * (i + 0.5f) / bars + wind * h;
                var outward = new Vector3(MathF.Cos(a), 0f, MathF.Sin(a));
                b.Thorn(outward * (r + thick * 0.5f) + Vector3.Up * y, outward * (r + 0.55f) + Vector3.Up * (y + 0.16f), 0.11f, thorn);
            }
        }
        b.Plate(Height * 0.02f, WidthAt(Height * 0.02f), floor);
        b.Ball(new Vector3(0f, Height + 0.04f, 0f), 0.34f, hoop);
        return _cageMesh = b.Commit();
    }

    /// <summary>373: a length of THORNY vine for the ledge's creepers (SmsPeteyLedgeVines): a rod a metre long standing on the origin,
    /// thicker than a cage's, with five thorns round it pointing out and a little along it. Made once; its points carry what
    /// CaveRock reads from a mesh, as the cage's do.</summary>
    public static ArrayMesh ThornVineMesh()
    {
        if (_thornVineMesh != null) return _thornVineMesh;
        var b = new Builder();
        Color rod = new(0.86f, 0.12f, 0f, 0.35f), thorn = new(0.95f, 0.12f, 0f, 0.9f);
        b.Tube(u => new Vector3(0f, u, 0f), 2, 0.16f, 7, Vector3.Right, rod, false);
        for (int k = 0; k < 5; k++)
        {
            float a = Mathf.Tau * (k * 0.382f + 0.1f), y = 0.12f + 0.19f * k;
            var outward = new Vector3(MathF.Cos(a), 0f, MathF.Sin(a));
            b.Thorn(outward * 0.13f + Vector3.Up * y, outward * 0.55f + Vector3.Up * (y + 0.14f), 0.1f, thorn);
        }
        return _thornVineMesh = b.Commit();
    }
    private static ArrayMesh _thornVineMesh;

    /// <summary>A length of vine: a rod a metre long standing on the origin (the game stretches and turns one for each part of the vine).</summary>
    public static ArrayMesh VineMesh()
    {
        if (_vineMesh != null) return _vineMesh;
        var b = new Builder();
        b.Tube(u => new Vector3(0f, u, 0f), 1, 0.12f, 6, Vector3.Right, new Color(0.86f, 0.12f, 0f, 0.3f), false);
        return _vineMesh = b.Commit();
    }

    public override void _Ready()
    {
        _mesh = new MeshInstance3D { Name = "Cage", Mesh = CageMesh(), MaterialOverride = Vine(), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(_mesh);
        _solid = new StaticBody3D { Name = "Solid", CollisionLayer = 0, CollisionMask = 0 };
        _solid.AddChild(new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = Radius, Height = Height }, Position = new Vector3(0f, Height * 0.5f, 0f) });
        AddChild(_solid);
        for (int j = 0; j < VineParts; j++)
        {
            _vine[j] = new MeshInstance3D { Name = $"Vine{j}", Mesh = VineMesh(), MaterialOverride = Vine(), TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(_vine[j]);
        }
        Visible = false;
        CallDeferred(nameof(MakePrisoner));                     // (beside the cage, not in it: the level may still be adding the cage itself)
    }

    // ------------------------------------------------------------------------------------------------------------------ the prisoner
    /// <summary>The prisoner, made beside the cage and switched off: no processing (his clip still runs) and no body. The cage carries him.</summary>
    private void MakePrisoner()
    {
        if (PrisonerScene == null || !IsInsideTree() || _prisoner != null) return;
        Node made = PrisonerScene.Instantiate();
        if (made is not Node3D body) { made.QueueFree(); return; }
        _prisoner = body;
        _prisoner.Name = "CagedPianta";
        var npc = _prisoner as SmsNpc;
        if (npc != null) { npc.CanTalk = false; npc.Wander = false; npc.Idle = SmsNpc.IdleStyle.Angry; }
        GetParent().AddChild(_prisoner);
        if (_prisoner is CollisionObject3D co) { _prisonerLayer = co.CollisionLayer; _prisonerMask = co.CollisionMask; co.CollisionLayer = 0; co.CollisionMask = 0; }
        _prisoner.ProcessMode = ProcessModeEnum.Disabled;
        foreach (Node n in _prisoner.FindChildren("*", "AnimationPlayer", true, false)) { _prisonerAnim = n as AnimationPlayer; break; }
        if (_prisonerAnim != null) _prisonerAnim.ProcessMode = ProcessModeEnum.Pausable;
        PlayPrisoner(npc?.Profile?.ClipMadLoop ?? "mom_madloop");
        SyncPrisoner();
    }
    private void PlayPrisoner(string clip, float speed = 1f)
    {
        if (_prisonerAnim == null || string.IsNullOrEmpty(clip) || !_prisonerAnim.HasAnimation(clip)) return;
        _prisonerAnim.Play(clip, 0.15f, speed);
    }
    /// <summary>The prisoner stands on the cage's floor and goes where it goes, until he is out of it.</summary>
    private void SyncPrisoner()
    {
        if (_prisoner == null || !IsInstanceValid(_prisoner) || PrisonerFreed) return;
        _prisoner.GlobalTransform = GlobalTransform * new Transform3D(Basis.Identity, new Vector3(0f, PrisonerLift, 0f));
        _prisoner.Visible = Visible && Now != State.Under;
    }

    // ------------------------------------------------------------------------------------------------------------------ what he does with it
    /// <summary>In his leaf: its middle at <paramref name="centre"/>, standing along <paramref name="up"/> (it keeps the way it is turned
    /// about that: it does not spin on its vine). Call every physics frame while he has it.</summary>
    public void Carry(Vector3 centre, Vector3 up)
    {
        if (Now == State.Broken) return;
        if (Now != State.Held) { Now = State.Held; SetSolid(false); EverHauled = true; }
        Visible = true;
        Place(centre - Stand(up) * (Height * 0.5f), up);
        SyncPrisoner();
    }
    /// <summary>Where its vine leaves his leaf (the world), and how many metres it hangs slack at its middle. Call every physics frame
    /// while it hangs by it; <see cref="HideVine"/> when it does not.</summary>
    public void VineFrom(Vector3 from, float slack)
    {
        Vector3 to = Knot;
        for (int j = 0; j < VineParts; j++)
        {
            Vector3 a = VinePoint(from, to, slack, j / (float)VineParts), d = VinePoint(from, to, slack, (j + 1) / (float)VineParts) - a;
            float len = d.Length();
            _vine[j].Visible = Visible && len > 0.01f;
            if (len <= 0.01f) continue;
            Vector3 y = d / len, x = y.Cross(MathF.Abs(y.Y) < 0.95f ? Vector3.Up : Vector3.Right).Normalized();
            _vine[j].GlobalTransform = new Transform3D(new Basis(x, y * len, x.Cross(y)), a);
        }
    }
    private static Vector3 VinePoint(Vector3 a, Vector3 b, float slack, float u) => a.Lerp(b, u) + Vector3.Down * (slack * 4f * u * (1f - u));
    public void HideVine() { foreach (var v in _vine) if (v != null) v.Visible = false; }

    /// <summary>Driven into the sand at <paramref name="spot"/> (on the floor), leaning a little <paramref name="toward"/> him: it stands
    /// there, RestSink deep, solid, until it is burst, or the sand takes it.</summary>
    public void Stick(Vector3 spot, Vector3 toward)
    {
        if (Now == State.Broken) return;
        Now = State.Stuck; Visible = true; EverHauled = true;
        Vector3 lean = new(toward.X, 0f, toward.Z);
        _restUp = (Vector3.Up + (lean.LengthSquared() > 1e-6f ? lean.Normalized() * 0.16f : Vector3.Zero)).Normalized();
        _restFoot = new Vector3(spot.X, FloorY - RestSink, spot.Z);
        _wobble = 0.09f; _wobbleT = 0f;
        Place(_restFoot, _restUp);
        SetSolid(true);
        SyncPrisoner();
    }
    /// <summary>He hauls at it: it rocks in the sand.</summary>
    public void Tug(float strength) { if (Now == State.Stuck) _wobble = MathF.Max(_wobble, strength); }

    /// <summary>Let fall from his leaf: it comes down where it is and stands in the sand as a stuck one does.</summary>
    public void Drop()
    {
        if (Now != State.Held) return;
        Now = State.Falling; _fallV = 0f; HideVine();
        _restUp = (Vector3.Up + new Vector3(UpAxis.X, 0f, UpAxis.Z) * 0.3f).Normalized();
    }

    /// <summary>The sand takes it back: down out of sight, its prisoner with it (out of his leaf it falls to the sand first).</summary>
    public void SinkAway()
    {
        if (Now == State.Under || Now == State.Broken || Now == State.Sinking) return;
        if (Now == State.Stuck || Now == State.Lying) Puff(0.7f, 40);
        Now = State.Sinking; _fallV = 0f; HideVine(); SetSolid(false);
    }

    /// <summary>It bursts: pieces of vine fly, and whoever was in it is out. <paramref name="cheer"/>: he jumps for joy where he stands
    /// before he leaps to the ledge (not when it is Petey's end that opens it). A cage the sand had taken comes up where it went down.</summary>
    public void Burst(bool cheer)
    {
        if (Now == State.Broken) return;
        if (Now == State.Under) Place(new Vector3(_restFoot.X, FloorY - RestSink, _restFoot.Z), Vector3.Up);
        _burstInSand = Foot.Y < FloorY - 0.3f;
        Vector3 mid = Centre;
        Now = State.Broken; HideVine(); SetSolid(false);
        Visible = true; _mesh.Visible = false;
        Node parent = GetParent();
        if (parent != null)
        {
            SmsCaveSandFx.Burst(parent, new Vector3(mid.X, MathF.Max(mid.Y, FloorY + 1f), mid.Z), 1.5f, 110, VineDark, VinePale, false, 2.4f);
            if (_burstInSand) SmsCaveSandFx.Sandy(parent, new Vector3(mid.X, FloorY, mid.Z), 1.1f, 70, false);
        }
        FreePrisoner(cheer);
    }

    // ------------------------------------------------------------------------------------------------------------------ on its own
    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        switch (Now)
        {
            case State.Stuck:
            case State.Lying:
                if (_wobble > 0.002f)
                {
                    // it rocks about its foot and settles
                    _wobbleT += dt; _wobble *= MathF.Exp(-3.2f * dt);
                    Vector3 axis = _restUp.Cross(Vector3.Right).Normalized();
                    Place(_restFoot, new Basis(axis, _wobble * MathF.Sin(_wobbleT * 15f)) * _restUp);
                }
                break;
            case State.Falling:
            {
                _fallV -= FallGravity * dt;
                Vector3 foot = Foot + Vector3.Up * (_fallV * dt);
                float rest = FloorY - RestSink;
                if (Foot.Y > FloorY && foot.Y <= FloorY) Puff(1.0f, 60);                 // it meets the sand
                if (foot.Y <= rest)
                {
                    _restFoot = new Vector3(foot.X, rest, foot.Z);
                    Now = State.Lying; _wobble = 0.08f; _wobbleT = 0f;
                    Place(_restFoot, _restUp);
                    SetSolid(true);
                    break;
                }
                Place(foot, UpAxis.Slerp(_restUp, MathF.Min(1f, 6f * dt)));
                break;
            }
            case State.Sinking:
            {
                Vector3 foot = Foot;
                if (foot.Y > FloorY - 0.2f)
                {
                    _fallV -= FallGravity * dt;
                    float y = foot.Y + _fallV * dt;
                    if (foot.Y > FloorY && y <= FloorY) Puff(0.9f, 50);
                    foot.Y = y;
                }
                else foot.Y -= SinkSpeed * dt;
                if (foot.Y <= FloorY - Height - 0.6f)
                {
                    _restFoot = foot;
                    Now = State.Under; Visible = false;
                    SyncPrisoner();
                    break;
                }
                Place(foot, UpAxis.Slerp(Vector3.Up, MathF.Min(1f, 3f * dt)));
                break;
            }
            case State.Broken:
                PrisonerTick(dt);
                break;
        }
        SyncPrisoner();
    }

    /// <summary>The cage put with its foot at <paramref name="foot"/>, standing along <paramref name="up"/>: turned from where it was by
    /// the least that does it, so that it keeps the way it faces round its own axis.</summary>
    private void Place(Vector3 foot, Vector3 up)
    {
        up = Stand(up);
        Basis was = GlobalTransform.Basis.Orthonormalized();
        Vector3 axis = was.Y.Cross(up);
        Basis now = axis.LengthSquared() > 1e-10f ? new Basis(axis.Normalized(), was.Y.AngleTo(up)) * was : was;
        GlobalTransform = new Transform3D(now.Orthonormalized(), foot);
    }
    private static Vector3 Stand(Vector3 up) => up.LengthSquared() > 1e-8f ? up.Normalized() : Vector3.Up;
    private void SetSolid(bool on) { if (_solid != null) _solid.CollisionLayer = on ? 1u : 0u; }
    private void Puff(float size, int clumps)
    {
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Sandy(parent, new Vector3(GlobalPosition.X, FloorY, GlobalPosition.Z), size, clumps, false);
    }

    // ------------------------------------------------------------------------------------------------------------------ the prisoner, free
    /// <summary>He is out: on his feet where the cage stood, facing Mario. His perch on the ledge is picked now.</summary>
    private void FreePrisoner(bool cheer)
    {
        if (_prisoner == null || !IsInstanceValid(_prisoner)) { _done = true; return; }
        Vector3 mid = Centre;
        var at = new Vector3(mid.X, MathF.Max(FloorY, MathF.Min(Foot.Y + PrisonerLift, FloorY + 6f)), mid.Z);
        PrisonerFreed = true;
        _prisoner.Visible = true;
        PerchSpot = FindPerch(at);
        Vector3 face = Boss != null && IsInstanceValid(Boss) ? Boss.MarioSpotNow - at : PerchSpot - at;
        _prisoner.GlobalTransform = new Transform3D(new Basis(Vector3.Up, NpcYaw(face)), at);
        _leapFrom = at; _leapT = 0f; _cheerLeft = cheer ? CheerSeconds : 0.12f;
        float far = new Vector2(PerchSpot.X - at.X, PerchSpot.Z - at.Z).Length();
        _leapSeconds = Mathf.Clamp(0.8f + far / 30f, 0.9f, 2.0f);
        _leapRise = 4f + far / 7f;
        var npc = _prisoner as SmsNpc;
        PlayPrisoner(npc?.Profile?.ClipHappy ?? "mom_happy", 1.3f);
        if (DebugPrint) GD.Print($"[SMS petey cage] {Name}: the prisoner is OUT at {at}; his perch on the ledge {PerchSpot} ({far:F1} m off)");
    }
    /// <summary>An islander faces along -Z: the Rotation.Y that turns him to look along <paramref name="way"/>.</summary>
    private static float NpcYaw(Vector3 way) => new Vector2(way.X, way.Z).LengthSquared() > 1e-6f ? MathF.Atan2(-way.X, -way.Z) : 0f;

    /// <summary>The freed prisoner: he jumps for joy where the cage stood, then leaps to his perch on the ledge and is put down there as
    /// the islander he is -- alive again, facing the cave's middle, dancing. Then the cage is done and frees itself.</summary>
    private void PrisonerTick(float dt)
    {
        if (_done) { QueueFree(); return; }
        if (_prisoner == null || !IsInstanceValid(_prisoner)) { _done = true; return; }
        if (_cheerLeft > 0f)
        {
            _cheerLeft -= dt;
            if (_cheerLeft <= 0f)
            {
                _prisoner.GlobalTransform = new Transform3D(new Basis(Vector3.Up, NpcYaw(PerchSpot - _leapFrom)), _leapFrom);
                var p = _prisoner as SmsNpc;
                PlayPrisoner(p?.Profile?.ClipFall ?? "mom_fall", 1f);
            }
            return;
        }
        _leapT += dt;
        float u = Mathf.Clamp(_leapT / _leapSeconds, 0f, 1f);
        Vector3 pos = _leapFrom.Lerp(PerchSpot, u) + Vector3.Up * (4f * _leapRise * u * (1f - u));
        if (u < 1f) { _prisoner.GlobalPosition = pos; return; }
        // down on the ledge: himself again
        float yaw = NpcYaw(ArenaCentre - PerchSpot);
        if (_prisoner is CollisionObject3D co) { co.CollisionLayer = _prisonerLayer; co.CollisionMask = _prisonerMask; }
        if (_prisonerAnim != null) _prisonerAnim.ProcessMode = ProcessModeEnum.Inherit;
        _prisoner.ProcessMode = ProcessModeEnum.Inherit;
        if (_prisoner is SmsNpc npc) { npc.Idle = SmsNpc.IdleStyle.Dance; npc.SmsPutDown(PerchSpot, yaw); }
        else _prisoner.GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw), PerchSpot);
        PrisonerSettled = true; _done = true;
        if (Boss != null && IsInstanceValid(Boss)) Boss.PrisonerDown(this);
        if (DebugPrint) GD.Print($"[SMS petey cage] {Name}: the prisoner is DOWN on the ledge at {PerchSpot}, his own again");
    }

    /// <summary>A free place on the cave's ledge for him: straight out from where he stands, PerchRadius from the cave's middle -- or as
    /// near round from that as the ledge is level, clear of the trunks and the stones, and not taken by another.</summary>
    private Vector3 FindPerch(Vector3 from)
    {
        Vector3 d = from - ArenaCentre; d.Y = 0f;
        float out0 = d.LengthSquared() > 0.01f ? MathF.Atan2(d.X, d.Z) : 0f;
        var space = GetWorld3D().DirectSpaceState;
        var room = new SphereShape3D { Radius = 1.5f };
        var fallback = new Vector3(ArenaCentre.X + MathF.Sin(out0) * PerchRadius, FloorY + 1.92f, ArenaCentre.Z + MathF.Cos(out0) * PerchRadius);
        for (int k = 0; k <= 24; k++)
        {
            float yaw = out0 + Mathf.DegToRad(6f * ((k + 1) / 2) * ((k & 1) == 0 ? 1 : -1));
            var p = new Vector3(ArenaCentre.X + MathF.Sin(yaw) * PerchRadius, FloorY, ArenaCentre.Z + MathF.Cos(yaw) * PerchRadius);
            var hit = space.IntersectRay(PhysicsRayQueryParameters3D.Create(p + Vector3.Up * 9f, p + Vector3.Down, 1));
            if (hit.Count == 0) continue;
            float y = ((Vector3)hit["position"]).Y;
            if (y < FloorY + 1f || y > FloorY + 3f || ((Vector3)hit["normal"]).Y < 0.8f) continue;
            var q = new PhysicsShapeQueryParameters3D { Shape = room, Transform = new Transform3D(Basis.Identity, new Vector3(p.X, y + 1.9f, p.Z)), CollisionMask = 1 };
            if (space.IntersectShape(q, 1).Count > 0) continue;
            bool taken = false;
            foreach (Vector3 t in Perches) if (new Vector2(t.X - p.X, t.Z - p.Z).Length() < 5f) { taken = true; break; }
            if (taken) continue;
            var perch = new Vector3(p.X, y, p.Z);
            Perches.Add(perch);
            return perch;
        }
        Perches.Add(fallback);
        return fallback;
    }

    public override void _ExitTree()
    {
        // (a prisoner still shut in goes with his cage; one who is out stays in the level)
        if (!PrisonerFreed && _prisoner != null && IsInstanceValid(_prisoner)) _prisoner.QueueFree();
    }
}
