using Godot;
using System;

/// <summary>
/// THE GOOP'S ENEMIES -- TConductor::generateEnemy (Enemy/conductor.cpp 268-322) with the stage's TAreaCylinder (ナメクリ出現エリアマネージャー, "the
/// Namekuri appear area"): every GenerateTime movement ticks (conductor.prm: 300 = 2.5 s) the conductor picks a point around Mario at a random
/// distance in GenerateRadiusMin..Max (200..1000 u) and heading, drops it onto the floor, and -- if the floor there IS POLLUTED -- with the
/// probability of the area cylinder the point lies in (else GenerateProp, 0.01) takes a far-out body from the stage's pollution-spawn manager
/// (TStageEnemyInfo flag 1: biancoBoss's ナメクリマネージャー, 20 Goobles) and resetToPosition()s it there: a Gooble pops up out of the goop (its
/// Generate nerve). biancoBoss's cylinder: (21.5, -743, -15.6) u, radius 1500 u (20 m), height 2500 u, rate 120 % -- every pick on goop spawns.
/// SMS 271. The pool is <see cref="SmsEnemyPool"/>'s (the generators' and launchers' way); killChildren (Petey's PreDie: killSmallEnemies) through
/// <see cref="KillChildren"/> -- the node is in the group sms_namekuri_manager for it.
/// Knobs: EnemyScene, Capacity, GenerateTime, RadiusMinUnits / RadiusMaxUnits, Prop, the cylinder (this node's position, RadiusUnits, HeightUnits,
/// Probability), RecycleDistance, Enabled, DebugPrint. Readouts: Spawned, Picks, Alive, LastSpawn, Bodies (368: the pool's bodies, for the cave's
/// Petey -- his body and theirs pass through one another, and his rays do not stop at them).
/// </summary>
[GlobalClass]
public partial class SmsPollutionSpawner : Node3D
{
    [Export] public bool Enabled = true;
    [Export] public PackedScene EnemyScene;
    /// <summary>The manager's capacity (scene.bin: the Namekuri manager's 20).</summary>
    [Export(PropertyHint.Range, "1,40,1")] public int Capacity = 20;
    /// <summary>conductor.prm mGenerateTime: ticks between picks (300).</summary>
    [Export(PropertyHint.Range, "30,3000,10")] public int GenerateTime = 300;
    /// <summary>mGenerateRadiusMin / Max: the pick's distance from Mario, units (200 / 1000).</summary>
    [Export] public float RadiusMinUnits = 200f, RadiusMaxUnits = 1000f;
    /// <summary>mGenerateProp: the chance outside any area cylinder (0.01).</summary>
    [Export(PropertyHint.Range, "0,1.5,0.01")] public float Prop = 0.01f;
    [ExportGroup("The area cylinder")]
    /// <summary>TAreaCylinder: this node's position is its base; mRadius / mHeight (the scene.bin values x 50); the rate / 100 (120 % here: always).</summary>
    [Export] public float RadiusUnits = 1500f, HeightUnits = 2500f;
    [Export(PropertyHint.Range, "0,2,0.01")] public float Probability = 1.2f;
    [ExportGroup("")]
    /// <summary>getFarOutEnemy's live-body recycling distance (metres): a live one farther than this from Mario may be taken when none is dead.</summary>
    [Export] public float RecycleDistance = 40f;
    [Export] public bool DebugPrint = false;

    public int Spawned { get; private set; }
    public int Picks { get; private set; }
    public int Alive => _pool.Alive;
    public int PoolCount => _pool.Count;
    public System.Collections.Generic.IReadOnlyList<SmsSmallEnemy> Bodies => _pool.Bodies;
    public Vector3 LastSpawn { get; private set; }

    private readonly SmsEnemyPool _pool = new();
    private float _accum; private int _tick; private bool _filled;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        if (Engine.IsEditorHint()) return;
        AddToGroup("sms_namekuri_manager");
        _rng.Randomize();
        CallDeferred(MethodName.FillPool);
    }
    private void FillPool()
    {
        if (_filled || EnemyScene == null) return;
        _filled = true;
        int made = _pool.Fill(GetParent(), EnemyScene, Capacity, GlobalPosition + Vector3.Up * (HeightUnits * 0.5f / SmsUnits.UnitsPerMetre), DebugPrint, Name);
        if (DebugPrint) GD.Print($"[SMS goop spawner] {Name}: {made} pooled {EnemyScene.ResourcePath.GetFile()}");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint() || !Enabled || !_filled) return;
        int n = SmsUnits.TicksFor(delta, ref _accum);
        for (int i = 0; i < n; i++)
        {
            _tick++;
            if (_tick % GenerateTime != 1) continue;             // getMoveTickCount() % mGenerateTime != 1 -> return
            Generate();
        }
    }

    /// <summary>One pick of generateEnemy.</summary>
    private void Generate()
    {
        var mario = GetTree().GetFirstNodeInGroup("player") as Node3D;
        if (mario == null) return;
        float u = SmsUnits.UnitsPerMetre;
        float r = _rng.RandfRange(RadiusMinUnits, RadiusMaxUnits) / u;
        float theta = _rng.Randf() * Mathf.Tau;
        Vector3 target = mario.GlobalPosition + new Vector3(r * MathF.Sin(theta), 0f, r * MathF.Cos(theta));
        Picks++;
        // gpMap->checkGround + 1: the floor under the point
        var space = GetWorld3D().DirectSpaceState;
        var rq = PhysicsRayQueryParameters3D.Create(target + Vector3.Up * 3f, target + Vector3.Down * 30f, 1);
        var hit = space.IntersectRay(rq);
        if (hit.Count == 0) return;
        target.Y = ((Vector3)hit["position"]).Y + 1f / u;
        if (!SmsPollutionMap.IsPolluted(target)) return;
        float chance = InCylinder(target) ? Probability : Prop;
        if (_rng.Randf() > chance) return;
        var e = _pool.FarOut(mario.GlobalPosition, RecycleDistance);
        if (e == null) return;
        e.SmsLaunch(target, 0f, new Vector3(0f, 4f, 0f));      // resetToPosition: up out of the goop into its Generate (TNameKuriLauncher's (0, 4, 0))
        Spawned++; LastSpawn = target;
        if (DebugPrint) GD.Print($"[SMS goop spawner] {Name}: {e.Name} out of the goop at {target} ({_pool.Alive} alive)");
    }
    /// <summary>TAreaCylinder::contain.</summary>
    public bool InCylinder(Vector3 p)
    {
        float u = SmsUnits.UnitsPerMetre;
        Vector3 b = GlobalPosition;
        if (p.Y < b.Y || b.Y + HeightUnits / u < p.Y) return false;
        float dx = p.X - b.X, dz = p.Z - b.Z, rr = RadiusUnits / u;
        return dx * dx + dz * dz <= rr * rr;
    }
    /// <summary>TEnemyManager::killChildren (TBossPakkun::killSmallEnemies on PreDie).</summary>
    public void KillChildren() { _pool.KillAll(); if (DebugPrint) GD.Print($"[SMS goop spawner] {Name}: the children killed"); }
}
