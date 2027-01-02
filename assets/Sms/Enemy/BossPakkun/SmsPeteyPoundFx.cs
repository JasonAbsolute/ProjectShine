using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 375: THE POUND FELT, of the cave's Petey (the remade fight, <see cref="SmsPeteyCaveBoss"/>). Jaysonn, of the fight: "kinda
/// boring what else should we do?" -- and of five things put to him, "go and do all of these i like them all"; this is the
/// fourth: "Each pound gets a short freeze-frame and a camera kick, and he loses a petal per hit so his health shows."
/// THE FREEZE is a true one, King Boo's way (SmsKingBooRematch.FinalBlowBegin): the game's clock is put to a hundredth of what
/// it was for the hold, counted on the WALL clock, and then put back to exactly what it was. It is not a slowing of the whole
/// game, which reads as lag: for the hold everything that moves by the frame's time stands -- every clip, Petey in his place,
/// Mario's own movement, the sand in the air, a goop ball, his hanging head. (Driven: the game's own time goes 0.009 s in a
/// hold of 0.16 s, one frame's worth and a hundredth of the rest. What is counted in the game's 120 Hz TICKS goes on at one
/// tick a frame, SmsUnits.TicksFor's least -- Mario's state and the small fry's steps: Mario creeps 2 to 4 cm in it. That
/// least is not to be taken away: Mario divides by the count.) What does move through it runs on the wall clock, here: a
/// white BURST on the spot and a RING running out from it, both facing the camera and drawn over everything; and Petey
/// SHUDDERS about his place. As the clock runs again the camera is KICKED (SmsCameraShake's own damage shake).
/// THE PETALS that come off him with the hit fall from where they were (Drop): each a quad of the petal's own third of his
/// petal texture, in his petals' own material, thrown out and up, tumbling, fluttering down, and gone a moment after it lies.
/// They are the game's own things and move on the game's clock: through the freeze they hang where they came off.
/// It is Petey's child, made once as the fight begins -- its two materials are drawn then, unseen, so that their pipelines are
/// not made on the frame of the first pound (King Boo's first freeze-frame stood 0.4 s for that) -- and it runs while the
/// tree is paused (ProcessMode Always): a freeze is never left standing.
/// </summary>
public partial class SmsPeteyPoundFx : Node3D
{
    /// <summary>The game's clock through the freeze, of what it was (never 0: a frame of no time at all is divided by).</summary>
    public const double Clock = 0.01;
    /// <summary>How long the burst and the ring take, on the wall clock; how long a fallen petal is there, how fast it comes
    /// down at the most (metres a second: it flutters), and its size (metres).</summary>
    public const float BurstSeconds = 0.16f, RingSeconds = 0.34f, PetalSeconds = 3.4f, PetalFall = 2.8f, PetalWide = 1.25f, PetalLong = 1.9f;

    public SmsPeteyCaveBoss Boss;
    /// <summary>His model, which shudders through the freeze; the sand's height (a petal lies on it).</summary>
    public Node3D Model;
    public float FloorY;

    /// <summary>For the drives: the freeze is on now; how many there have been; how long the last was held, by the wall clock;
    /// the game's clock at its least in it; the burst's and the ring's width now (metres; 0 = not there); how far out of his
    /// place he is now (the shudder); the camera's kicks; the petals in the air or on the sand now, and all that ever fell.</summary>
    public bool Holding => _on;
    public int Freezes { get; private set; }
    public float HeldSeconds { get; private set; } = -1f;
    public double LeastClock { get; private set; } = 1.0;
    public float BurstNow { get; private set; }
    public float RingNow { get; private set; }
    public float ShudderNow { get; private set; }
    public int Kicks { get; private set; }
    public int PetalsFalling => _petals.Count;
    public int PetalsDropped { get; private set; }
    /// <summary>385: the freezes and the camera's kicks that were his spin's bonk, not a pound's.</summary>
    public int Bonks { get; private set; }
    public int BonkKicks { get; private set; }

    private MeshInstance3D _burst, _ring;
    private StandardMaterial3D _burstMat, _ringMat;
    private bool _on, _fx, _modelHeld, _bonk;
    private ulong _began, _warmFrom;
    private double _scaleWas = 1.0;
    private float _hold, _burstSize, _ringSize, _shudder, _kick;
    private Vector3 _at, _modelWas;
    private sealed class Petal { public MeshInstance3D Mi; public Vector3 Vel, Axis; public float Spin, Age, Phase; public bool Down; }
    private readonly List<Petal> _petals = new();
    private static ArrayMesh _petalMesh;
    private static ImageTexture _ringTex, _burstTex;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _burstMat = Mat(BurstTex()); _ringMat = Mat(RingTex());
        _burst = Quad("PoundBurst", _burstMat); _ring = Quad("PoundRing", _ringMat);
        // (drawn for the fight's first moments, a speck with almost no light in it: the pipelines are made now)
        _warmFrom = Time.GetTicksUsec();
        foreach (var q in new[] { _burst, _ring }) { q.Visible = true; q.Scale = Vector3.One * 0.02f; q.GlobalPosition = GlobalPosition; }
        _burstMat.AlbedoColor = new Color(1f, 1f, 1f, 0.004f); _ringMat.AlbedoColor = new Color(1f, 1f, 1f, 0.004f);
    }

    private MeshInstance3D Quad(string name, Material mat)
    {
        var q = new MeshInstance3D { Name = name, Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = mat, TopLevel = true, Visible = false,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, ExtraCullMargin = 200f };
        AddChild(q);
        return q;
    }
    /// <summary>White light that faces the camera and is drawn over everything, added to what is behind it.</summary>
    private static StandardMaterial3D Mat(Texture2D tex) => new()
    {
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add,
        BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled, BillboardKeepScale = true, NoDepthTest = true, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
        DisableFog = true, DisableReceiveShadows = true, AlbedoTexture = tex, AlbedoColor = new Color(1f, 1f, 1f, 0f), RenderPriority = 20
    };
    /// <summary>A soft white ball of light, and a soft white ring (soft on its inside, a harder edge outside), each made once.</summary>
    private static Texture2D BurstTex()
    {
        if (_burstTex != null && IsInstanceValid(_burstTex)) return _burstTex;
        _burstTex = Made((r) => { float k = MathF.Max(0f, 1f - r); return k * k; });
        return _burstTex;
    }
    private static Texture2D RingTex()
    {
        if (_ringTex != null && IsInstanceValid(_ringTex)) return _ringTex;
        _ringTex = Made((r) => { float d = (r - 0.84f) / (r < 0.84f ? 0.13f : 0.05f); return MathF.Exp(-d * d); });
        return _ringTex;
    }
    private static ImageTexture Made(Func<float, float> alphaAt)
    {
        const int n = 128; var img = Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                img.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp(alphaAt(MathF.Sqrt(u * u + v * v)), 0f, 1f)));
            }
        return ImageTexture.CreateFromImage(img);
    }

    /// <summary>A pound has landed at <paramref name="at"/>: the game stops for <paramref name="hold"/> seconds of the wall clock
    /// (0 = no freeze: the burst, the ring and the kick at once), the burst and the ring go out from the spot, he shudders
    /// <paramref name="shudder"/> metres about his place, and as the clock runs again the camera is kicked.</summary>
    /// <summary>385: <paramref name="bonk"/> -- it is not a pound but his spin meeting stone (SmsPeteyCaveBoss.SpinBonk): the
    /// same freeze, burst, shudder and kick, counted as a bonk (Bonks, BonkKicks) and not among the pounds' (Freezes, Kicks).</summary>
    public void Begin(Vector3 at, float hold, float burstSize, float ringSize, float shudder, float kick, bool bonk = false)
    {
        if (!IsInsideTree()) return;
        if (_on) End();                                        // (never two at once: the first is over, the clock put back)
        _began = Time.GetTicksUsec(); _warmFrom = 0;
        _at = at; _hold = hold; _burstSize = burstSize; _ringSize = ringSize; _shudder = shudder; _kick = kick; _fx = true; _bonk = bonk;
        if (hold > 0.001f)
        {
            _on = true; HeldSeconds = -1f;
            if (bonk) Bonks++; else Freezes++;
            _scaleWas = Engine.TimeScale; Engine.TimeScale = _scaleWas * Clock; LeastClock = Engine.TimeScale;
            _modelHeld = Model != null && IsInstanceValid(Model) && Model.IsInsideTree();
            if (_modelHeld) _modelWas = Model.GlobalPosition;
        }
        else Kick();
        Show(0f);
    }

    public override void _Process(double delta)
    {
        if (_warmFrom != 0 && Time.GetTicksUsec() - _warmFrom > 800000) { _warmFrom = 0; if (!_fx) { _burst.Visible = false; _ring.Visible = false; } }
        if (_fx)
        {
            float t = (float)((Time.GetTicksUsec() - _began) / 1e6);
            if (_on)
            {
                if (t >= _hold) End();
                else
                {
                    Engine.TimeScale = _scaleWas * Clock;                              // (it is the freeze's while it lasts)
                    if (Engine.TimeScale < LeastClock) LeastClock = Engine.TimeScale;
                    if (_modelHeld && Model != null && IsInstanceValid(Model) && Model.IsInsideTree())
                    {
                        Vector3 off = Shudder(t) * (MathF.Max(0f, _shudder) * (1f - 0.6f * t / _hold));
                        Model.GlobalPosition = _modelWas + off; ShudderNow = off.Length();
                    }
                }
            }
            Show(t);
            if (!_on && t >= MathF.Max(BurstSeconds, RingSeconds)) { _fx = false; _burst.Visible = false; _ring.Visible = false; BurstNow = 0f; RingNow = 0f; }
        }
        PetalsTick((float)delta);
    }

    /// <summary>The burst and the ring, <paramref name="t"/> seconds of the wall clock after the pound.</summary>
    private void Show(float t)
    {
        float u = Mathf.Clamp(t / BurstSeconds, 0f, 1f), u2 = Mathf.Clamp(t / RingSeconds, 0f, 1f);
        BurstNow = u < 1f ? _burstSize * (0.3f + 0.7f * (1f - (1f - u) * (1f - u))) : 0f;
        RingNow = u2 < 1f ? _ringSize * (0.12f + 0.88f * (1f - (1f - u2) * (1f - u2))) : 0f;
        _burst.Visible = BurstNow > 0.01f; _ring.Visible = RingNow > 0.01f;
        if (_burst.Visible) { _burst.GlobalPosition = _at; _burst.Scale = Vector3.One * BurstNow; _burstMat.AlbedoColor = new Color(1f, 0.98f, 0.86f, MathF.Pow(1f - u, 1.4f)); }
        if (_ring.Visible) { _ring.GlobalPosition = _at; _ring.Scale = Vector3.One * RingNow; _ringMat.AlbedoColor = new Color(1f, 1f, 1f, 1f - u2); }
    }
    /// <summary>A shudder: three sines that never line up, about 30 Hz (King Boo's own).</summary>
    private static Vector3 Shudder(float t) => new(MathF.Sin(t * 173f), 0.7f * MathF.Sin(t * 211f + 1.3f), MathF.Sin(t * 191f + 2.1f));

    /// <summary>The freeze is over: the game's clock back to exactly what it was, he back in his place, and the camera's kick.</summary>
    private void End()
    {
        if (!_on) return;
        _on = false; Engine.TimeScale = _scaleWas;
        HeldSeconds = (float)((Time.GetTicksUsec() - _began) / 1e6);
        if (_modelHeld && Model != null && IsInstanceValid(Model) && Model.IsInsideTree()) Model.GlobalPosition = _modelWas;
        _modelHeld = false; ShudderNow = 0f;
        Kick();
    }
    private void Kick()
    {
        if (_kick <= 0f) return;
        SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, _kick);
        if (_bonk) BonkKicks++; else Kicks++;
    }

    // ------------------------------------------------------------------------------------------------------------------ his petals
    /// <summary>One petal's length of his petal texture: its lower third (the upper two are his leaves), on a quad that stands on
    /// its foot.</summary>
    private static ArrayMesh PetalMesh()
    {
        if (_petalMesh != null && IsInstanceValid(_petalMesh)) return _petalMesh;
        float w = 0.5f * PetalWide, h = PetalLong;
        var arrays = new Godot.Collections.Array(); arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = new[] { new Vector3(-w, 0f, 0f), new Vector3(w, 0f, 0f), new Vector3(w, h, 0f), new Vector3(-w, h, 0f) };
        arrays[(int)Mesh.ArrayType.Normal] = new[] { Vector3.Back, Vector3.Back, Vector3.Back, Vector3.Back };
        arrays[(int)Mesh.ArrayType.TexUV] = new[] { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0.672f), new Vector2(0f, 0.672f) };
        arrays[(int)Mesh.ArrayType.Index] = new[] { 0, 1, 2, 0, 2, 3 };
        _petalMesh = new ArrayMesh();
        _petalMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return _petalMesh;
    }

    /// <summary>A petal comes off him at <paramref name="at"/> (where it grew), the way <paramref name="outward"/> points.</summary>
    public void Drop(Vector3 at, Vector3 outward, Material petals)
    {
        if (!IsInsideTree() || petals == null) return;
        outward = outward.LengthSquared() > 1e-4f ? outward.Normalized() : Vector3.Up;
        var mi = new MeshInstance3D { Name = "PeteyPetal", Mesh = PetalMesh(), MaterialOverride = petals, TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(mi);
        // (it stands out from his head as it did on him: its foot at the joint, its length along the way out)
        Vector3 y = outward, x = y.Cross(MathF.Abs(y.Y) < 0.9f ? Vector3.Up : Vector3.Right).Normalized();
        mi.GlobalTransform = new Transform3D(new Basis(x, y, x.Cross(y)), at);
        Vector3 flat = new(outward.X, 0f, outward.Z);
        _petals.Add(new Petal
        {
            Mi = mi, Vel = flat * (3.5f + 3f * GD.Randf()) + Vector3.Up * (5.5f + 2.5f * GD.Randf()),
            Axis = new Vector3(GD.Randf() - 0.5f, GD.Randf() - 0.5f, GD.Randf() - 0.5f).Normalized(), Spin = 4f + 5f * GD.Randf(), Phase = GD.Randf() * Mathf.Tau
        });
        PetalsDropped++;
    }

    private void PetalsTick(float dt)
    {
        for (int i = _petals.Count - 1; i >= 0; i--)
        {
            Petal p = _petals[i];
            if (p.Mi == null || !IsInstanceValid(p.Mi)) { _petals.RemoveAt(i); continue; }
            p.Age += dt;
            if (!p.Down)
            {
                p.Vel.Y = MathF.Max(p.Vel.Y - 16f * dt, -PetalFall);
                float drag = MathF.Max(0f, 1f - 1.6f * dt);
                p.Vel.X *= drag; p.Vel.Z *= drag;
                Vector3 pos = p.Mi.GlobalPosition + p.Vel * dt;
                // (it flutters: once it is falling it sways from side to side)
                if (p.Vel.Y < 0f) pos += new Vector3(MathF.Cos(p.Phase), 0f, MathF.Sin(p.Phase)) * (1.3f * MathF.Sin(p.Age * 5.5f + p.Phase) * dt);
                Basis b = p.Mi.GlobalTransform.Basis.Orthonormalized().Rotated(p.Axis, p.Spin * dt);
                if (pos.Y <= FloorY + 0.06f)
                {
                    // (it lies on the sand where it came down, flat)
                    pos.Y = FloorY + 0.06f; p.Down = true; p.Age = MathF.Max(p.Age, PetalSeconds - 1.1f);
                    Vector3 along = new Vector3(b.Y.X, 0f, b.Y.Z);
                    along = along.LengthSquared() > 1e-4f ? along.Normalized() : Vector3.Forward;
                    b = new Basis(along.Cross(Vector3.Up).Normalized(), along, Vector3.Up);
                }
                p.Mi.GlobalTransform = new Transform3D(b, pos);
            }
            float left = PetalSeconds - p.Age;
            if (left <= 0f) { p.Mi.QueueFree(); _petals.RemoveAt(i); continue; }
            if (left < 0.5f) p.Mi.Scale = Vector3.One * MathF.Max(0.02f, left / 0.5f);
        }
    }

    public override void _ExitTree()
    {
        // (the level left inside a freeze: the game's clock is never left slowed)
        if (_on) { _on = false; Engine.TimeScale = _scaleWas; }
    }
}
