using Godot;
using System;

/// <summary>
/// SMS 373: THE LEDGE'S THORNY VINES of the cave's Petey (the remade fight, <see cref="SmsPeteyCaveBoss"/>). Jaysonn, of the fight:
/// "kinda boring what else should we do?" -- and of five things put to him, "go and do all of these i like them all"; this is the
/// second. The cave's ledge was out of reach of four of his six attacks, and the drive of the whole fight stood on it 40 s at a
/// time, untouched. Now the ledge is a place to JUMP TO -- for the spin, which cannot stop; for the huge rock, which breaks
/// against it -- and NOT A PLACE TO WAIT: a Mario who stays up there has the cave's own thorny vines come for him.
/// Petey counts how long Mario has been on the ledge (SmsPeteyCaveBoss.LedgeTick) and sends them where he stands. They come up
/// IN A RING ROUND HIM, eight of them, and over TellSeconds grow up and CURL IN OVER HIM like the fingers of a hand closing --
/// the tell, seen from wherever the camera is: those before him stand up into the player's picture (a first build crept
/// flat across the ledge from the wall behind him, and through the game's camera, which is behind him, nothing of it was to
/// be seen), and the ring is turned so that the camera looks in between two of them, not at the back of one -- with a dark
/// patch on the ledge under them, as wide as they will catch (Reach). Then they LASH: their tips
/// come down on the spot, and a Mario on the ledge within Reach of it, his feet under LashClear over it, is hurt and thrown
/// down onto the sand, steeply, by a way that is clear. They go back down.
/// GET DOWN (a hop: the ledge's curb is a wall to a running Mario), or get out of the ring; a jump at the lash clears them too.
/// Built here of SmsPeteyCage's thorny length of vine, in the cave's own vine material. Made by SmsPeteyCaveBoss, the level's
/// child; it has no body and meets nothing of the map: each creeper stands on whatever the ground is under its foot.
/// </summary>
public partial class SmsPeteyLedgeVines : Node3D
{
    /// <summary>Not there; coming up round him and curling in (the tell); the lash; going back down.</summary>
    public enum Phase { Idle, Creeping, Lashing, Going }
    private const int Creepers = 8, Parts = 7;
    /// <summary>How long a creeper is and how thick at its foot (its thorny length of vine is 0.16 m in radius, times this); how far
    /// it bends over as it stands curled in at the end of the tell, and as it has come down in the lash (degrees: its length
    /// lies along an arc of that much); how long the lash lasts and how long they take back down; how high over the spot
    /// Mario's feet have to be for the lash to go under him; and how far from the cave's middle the ledge's edge is (a creeper
    /// whose foot would be beyond it stands on it).</summary>
    public const float Length = 4.4f, Thick = 1.5f, CurlDeg = 100f, LashDeg = 172f, LashSeconds = 0.3f, GoSeconds = 0.7f, LashClear = 1.5f, EdgeRadius = 36.5f;

    public SmsPeteyCaveBoss Boss;
    public Mario Mario;
    /// <summary>The sand's height; how long they grow before they lash; how far round their spot they catch; how hard the lash
    /// throws Mario (the game's units a tick, as his bite's throw).</summary>
    public float FloorY, TellSeconds = 1.2f, Reach = 3.5f, ThrowSpeed = 30f;
    public Vector3 ArenaCentre;

    public Phase Now { get; private set; } = Phase.Idle;
    /// <summary>Where on the ledge's top they came for him; how far up they have grown (0 to 1); the times they have come, lashed,
    /// and hurt Mario; whether their patch is on the ledge now; how far from their spot their feet stand.</summary>
    public Vector3 Spot { get; private set; }
    public float Grown { get; private set; }
    public int Creeps { get; private set; }
    public int Lashes { get; private set; }
    public int Hits { get; private set; }
    public bool MarkOn => _mark != null && IsInstanceValid(_mark) && _mark.Visible;
    public float RingRadius => MathF.Max(1.2f, Reach - 0.6f);
    /// <summary>For the drives: how many creepers there are, and where creeper <paramref name="i"/> stands.</summary>
    public int Count => Creepers;
    public Vector3 FootOf(int i) => i >= 0 && i < Creepers ? _foot[i] : Vector3.Zero;

    private readonly MeshInstance3D[] _parts = new MeshInstance3D[Creepers * Parts];
    private readonly Vector3[] _foot = new Vector3[Creepers], _in = new Vector3[Creepers];
    private MeshInstance3D _mark;
    private Vector3 _out;
    private float _t;

    public override void _Ready()
    {
        for (int k = 0; k < _parts.Length; k++)
        {
            _parts[k] = new MeshInstance3D { Name = $"Creeper{k / Parts}_{k % Parts}", Mesh = SmsPeteyCage.ThornVineMesh(), MaterialOverride = SmsPeteyCage.Vine(), TopLevel = true,
                Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(_parts[k]);
        }
    }

    /// <summary>They come for a Mario who stands at <paramref name="at"/> on the ledge: up out of it in a ring round him. False when
    /// they are out already.</summary>
    public bool Creep(Vector3 at)
    {
        if (Now != Phase.Idle || !IsInsideTree()) return false;
        Vector3 r = at - ArenaCentre; r.Y = 0f;
        _out = r.LengthSquared() > 1f ? r.Normalized() : Vector3.Forward;
        Spot = at;
        var space = GetWorld3D().DirectSpaceState;
        // (the ring is turned so that the game's camera looks in BETWEEN two of them: on the ledge the camera is close behind
        // him, and a creeper whose foot is on its line to him stands before the lens -- seen: it hid him for the last third
        // of the tell)
        float turn = 0f;
        Camera3D cam = GetViewport()?.GetCamera3D();
        if (cam != null) { Vector3 c = cam.GlobalPosition - at; if (c.X * c.X + c.Z * c.Z > 0.04f) turn = MathF.Atan2(c.Z, c.X); }
        for (int i = 0; i < Creepers; i++)
        {
            float a = turn + Mathf.Tau * (i + 0.5f) / Creepers;
            Vector3 p = at + new Vector3(MathF.Cos(a), 0f, MathF.Sin(a)) * RingRadius;
            // (one whose foot would be out over the sand stands on the ledge's edge)
            Vector3 fromMiddle = p - ArenaCentre; fromMiddle.Y = 0f;
            if (fromMiddle.Length() < EdgeRadius) { fromMiddle = fromMiddle.Normalized() * EdgeRadius; p = new Vector3(ArenaCentre.X + fromMiddle.X, p.Y, ArenaCentre.Z + fromMiddle.Z); }
            // (it stands on whatever the ground is there: a stone of the ledge, its curb, or the ledge itself; failing all, at Mario's height)
            var ray = PhysicsRayQueryParameters3D.Create(new Vector3(p.X, at.Y + 4f, p.Z), new Vector3(p.X, at.Y - 1.2f, p.Z), 1);
            var hit = space.IntersectRay(ray);
            p.Y = hit.Count > 0 && ((Vector3)hit["normal"]).Y > 0.5f ? ((Vector3)hit["position"]).Y : at.Y;
            _foot[i] = p;
            Vector3 n = at - p; n.Y = 0f;
            _in[i] = n.LengthSquared() > 0.01f ? n.Normalized() : -_out;
        }
        _mark = SmsCaveSandFx.Blot(GetParent(), 0f);
        Now = Phase.Creeping; _t = 0f; Grown = 0f; Creeps++;
        Place(0f, 0f);
        if (Boss != null && IsInstanceValid(Boss)) Boss.VinesCame(this);
        return true;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Now == Phase.Idle) return;
        _t += (float)delta;
        switch (Now)
        {
            case Phase.Creeping:
                Grown = Mathf.Clamp(_t / MathF.Max(0.2f, TellSeconds), 0f, 1f);
                Place(Grown, 0f);
                if (Grown >= 1f) { Now = Phase.Lashing; _t = 0f; Lash(); }
                break;
            case Phase.Lashing:
                // (down onto the spot in a third of the lash, and held there)
                Place(1f, Mathf.Clamp(_t / (0.33f * LashSeconds), 0f, 1f));
                if (_t >= LashSeconds) { Now = Phase.Going; _t = 0f; }
                break;
            case Phase.Going:
                Grown = 1f - Mathf.Clamp(_t / GoSeconds, 0f, 1f);
                Place(Grown, Grown);
                if (Grown <= 0f) Off();
                break;
        }
    }

    /// <summary>The lash: a Mario on the ledge within Reach of their spot, his feet under LashClear over it, is hurt and thrown off
    /// the ledge, toward the cave's middle -- while Petey still minds him up there (not at his end, nor once he spins).</summary>
    private void Lash()
    {
        Lashes++;
        bool hit = false;
        bool minds = Boss == null || !IsInstanceValid(Boss) || Boss.VinesMindNow;
        if (minds && Mario != null && IsInstanceValid(Mario) && Mario.stateOfMario != Mario.MarioState.hurt && Mario.stateOfMario != Mario.MarioState.dead)
        {
            Vector3 m = Mario.GlobalPosition;
            float over = m.Y - Spot.Y;
            if (new Vector2(m.X - Spot.X, m.Z - Spot.Z).Length() <= Reach && over > -0.6f && over < LashClear)
            {
                int hp = Mario.SmsHP;
                Mario.TakeDamage(m + _out, Mario.SmsDamageProfile.EnemyCommon);
                if (Mario.SmsHP < hp)
                {
                    hit = true; Hits++;
                    // thrown toward the cave's middle -- by the first way in that is clear at his chest's height for 7 m, straight in
                    // or up to 75 degrees to either side of it (driven: thrown straight in at one spot he met a stone of the ledge,
                    // and came down on the ledge again)
                    Vector3 way = -_out, chest = m + Vector3.Up * 0.9f;
                    var space = GetWorld3D().DirectSpaceState;
                    foreach (float deg in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f })
                    {
                        Vector3 d = (-_out).Rotated(Vector3.Up, Mathf.DegToRad(deg));
                        var ray = PhysicsRayQueryParameters3D.Create(chest, chest + d * 7f, 1);
                        ray.Exclude = new Godot.Collections.Array<Rid> { Mario.GetRid() };
                        if (space.IntersectRay(ray).Count > 0) continue;
                        way = d;
                        break;
                    }
                    // (and steeply, more up than in: the ledge's curb stands 0.8 m over its top a metre and a half from where
                    // he is likely to stand, and on a flatter throw -- driven -- he met it and came down on top of it)
                    Mario.SmsThrowMario(way * 0.65f + Vector3.Up, ThrowSpeed, Boss);
                }
            }
        }
        Node parent = GetParent();
        if (parent != null) SmsCaveSandFx.Burst(parent, Spot + Vector3.Up * 0.5f, 1.1f, 70, SmsPeteyCage.VineDark, SmsPeteyCage.VinePale, false, 1.6f);
        if (Boss != null && IsInstanceValid(Boss)) Boss.VinesLashed(this, hit);
    }

    /// <summary>Each creeper grown to <paramref name="grown"/> of its length, up from its foot along an arc that bends in over the
    /// spot -- CurlDeg of it at the end of the tell, LashDeg as <paramref name="lash"/> goes to 1 (its tip down on the spot) --
    /// and the patch under them.</summary>
    private void Place(float grown, float lash)
    {
        float bend = Mathf.DegToRad(Mathf.Lerp(CurlDeg, LashDeg, lash)), arc = Length / bend;
        for (int i = 0; i < Creepers; i++)
        {
            // (they do not come quite together: each a little ahead of or behind its neighbours)
            float g = Parts * Mathf.Clamp(grown * (1f + 0.14f * MathF.Sin(i * 2.3f)), 0f, 1f);
            for (int j = 0; j < Parts; j++)
            {
                MeshInstance3D part = _parts[i * Parts + j];
                float share = Mathf.Clamp(g - j, 0f, 1f);
                part.Visible = share > 0.02f;
                if (!part.Visible) continue;
                Vector3 a = On(i, arc, bend * j / Parts), tip = On(i, arc, bend * (j + share) / Parts);
                Vector3 v = tip - a;
                float l = v.Length();
                if (l < 0.01f) { part.Visible = false; continue; }
                Vector3 y = v / l, x = y.Cross(MathF.Abs(y.Y) < 0.95f ? Vector3.Up : Vector3.Right).Normalized();
                // (thick at its foot, thinner to its tip; its growing tip thinner still)
                float thick = Thick * Mathf.Lerp(1f, 0.55f, (j + 0.5f) / Parts) * (0.6f + 0.4f * share);
                part.GlobalTransform = new Transform3D(new Basis(x * thick, y * l, x.Cross(y) * thick), a);
            }
        }
        if (_mark == null || !IsInstanceValid(_mark)) return;
        _mark.Visible = grown > 0f || Now == Phase.Creeping;
        _mark.GlobalPosition = new Vector3(Spot.X, Spot.Y + SmsCaveSandFx.BlotLift, Spot.Z);
        _mark.Scale = Vector3.One * (2f * Reach / SmsCaveSandFx.BlotEdge * (Now == Phase.Creeping ? 0.6f + 0.4f * grown : 1f));
        SmsCaveSandFx.BlotAlpha(_mark, Now == Phase.Going ? 0.9f * grown : 0.62f + 0.3f * grown);
    }
    /// <summary>The point of creeper <paramref name="i"/> that is <paramref name="angle"/> round its arc from its foot (radians; the
    /// arc's radius <paramref name="arc"/>): up from the foot, and in toward the spot.</summary>
    private Vector3 On(int i, float arc, float angle) => _foot[i] + Vector3.Up * (arc * MathF.Sin(angle)) + _in[i] * (arc * (1f - MathF.Cos(angle)));

    /// <summary>Gone back down: nothing of them is left on the ledge.</summary>
    private void Off()
    {
        Now = Phase.Idle; Grown = 0f;
        foreach (var p in _parts) if (p != null) p.Visible = false;
        if (_mark != null && IsInstanceValid(_mark)) _mark.QueueFree();
        _mark = null;
    }

    /// <summary>They are called off at once (his end, his spin): no lash to come.</summary>
    public void CallOff() { if (Now == Phase.Creeping) { Now = Phase.Going; _t = GoSeconds * (1f - Grown); } }

    public override void _ExitTree()
    {
        if (_mark != null && IsInstanceValid(_mark)) _mark.QueueFree();   // (the level left with them out)
    }
}
