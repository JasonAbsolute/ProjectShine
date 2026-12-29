using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 285: KING BOO THROWS THE SLOT MACHINE (Jaysonn: "one where he throws the slot machine as the first attack ... the vibe of 'I don't want Mario to use
/// a machine or King Boo to use the machine' ... seeing the slot machine get thrown around and break ... his first attack every time and then random from there").
/// The casino's own machine (TelesaSlot.tscn: the srot_waku frame, the srotRulet drums) comes down to the rematch with him. This node is the MACHINE through
/// the attack; SmsKingBooRematch drives it (his crown, his clip, his timing) and reads it. Its life:
///   HELD -- it hangs in his magic where he says (SetHold each frame: in front of him, low, facing Mario; it eases after the point with HoldLag and bobs), its
///     reels SPINNING (the casino slot's own MoveStart) and stopping on a JACKPOT (the forced stop the casino uses, three of a kind: he wins, then throws it
///     anyway). Conjured mid-fight (Summon with rise) it comes up out of the floor first (RiseSeconds, a burst of black smoke on the stone).
///   WINDUP -- BeginWindup: it lifts to a point over his head, leaning back, over the wind-up's seconds. 299: or BeginCarry -- it is IN HIS HAND: he
///     sets its place himself each frame (Carry: where his swing's clip has the hand), and it goes where he swings it.
///   FLIGHT -- Throw: an arc from where it is to the TARGET on the floor (fixed at the release: the dodge is reading the arc), FlightSeconds long, ArcHeight over the
///     straight line, TUMBLING end over end toward the target (TumbleTurns); on the floor at the target its SHADOW grows and a RING pulses (MarkColor) -- the
///     casino's gold, not the Sleepy Boo's white nor the Bomb Boos' yellow. 299: thrown from a swing it keeps the swing's TURN about the vertical
///     (spinTurns) and leaves at the speed it had in his hand (fromSpeed), slowing to land when it would have: the flight's time is the same.
///   BROKEN -- the landing: Mario within HitRadius of the point (and under HitHeight) takes the common enemy hit (Mario.TakeDamage, the knock-back away from the
///     machine); a ring of light races out (RingColor), BLACK smoke bursts (SmokeColor: the dark ghost's palette), the crash sounds (CrashSe), a scorch stays on the
///     stone (SmsScorchMarks). The machine itself is gone and in its place: SHARDS of the frame (Shards boxes in the frame's black lacquer, red and gold, flung out
///     and up, tumbling, bouncing once, lying ShardSeconds, then shrinking away in a puff), its three REELS (copies of the drums, one drum each, the other two
///     collapsed to nothing in the skeleton) DROPPING OUT and ROLLING across the arena (ReelSpeed fading over ReelRollSeconds, ReelSpreadDeg apart; turning as
///     a wheel does, speed / radius) -- a rolling reel hurts Mario once (the same hit); one that runs off the stone's edge falls into the void; the rest shrink
///     away in a puff -- and a JACKPOT of coins (Coins yellow coins, the game's item life, popped up and out as an enemy's drop is).
///   DONE -- everything gone: Finished, and the node frees itself.
/// Drop() (he is hit while he holds it) lets it fall where it is and break there. Nothing of it collides: the hits are the tests above, as the Boolossus's are.
/// Readouts for the drives: State, IsHeld, IsThrown, Target, FloorY, LandingPoint, HitMario, FlightK, ShardsOut / ReelsOut / CoinsOut, ReelHits, MachineSize,
/// ReelRadius, MarkShown, HoldPoint, ReelsSpinning, Reel(i), ReelAngle(i), ReelDistance(i), ReelFalling(i).
/// </summary>
public partial class SmsSlotThrow : Node3D
{
    public enum Phase { Rising, Held, Windup, Flight, Broken, Done }
    [Signal] public delegate void ThrownEventHandler();
    [Signal] public delegate void LandedEventHandler(bool hitMario);
    [Signal] public delegate void FinishedEventHandler();

    // ---- the template (SmsKingBooRematch sets these from its knobs before Summon)
    public PackedScene SlotScene, CoinScene;
    public float HitRadius = 6f, HitHeight = 4f, RiseSeconds = 0.8f, HoldLag = 7f, HoldBob = 0.25f, HoldBobSeconds = 2.2f, WindupLeanDeg = 30f;
    public int Shards = 12, Coins = 12;
    public bool ReelsRoll = true, Scorch = true;
    /// <summary>The machine's finish under the arena's lights: the game paints its frame BLACK and draws it unlit, a hole in a dark room -- so the frame becomes the
    /// casino's LACQUER (per pixel, glossy: the moon and the bolts glint on it, its shape reads) and the drums matte, as SmsCasinoLights dresses the casino's.</summary>
    public bool LitFinish = true; public float LacquerRoughness = 0.28f, LacquerSpecular = 0.8f;
    public int MaterialsSet { get; private set; }
    public float ReelSpeed = 9f, ReelRollSeconds = 3.5f, ReelSpreadDeg = 35f, ShardSeconds = 2.2f, SpinReleaseSeconds = 0.3f;
    /// <summary>A reel hurts nobody for this long after the landing: Mario knocked back by the crash is not run over by its wheels in the same breath (he can outrun them: 9 m/s to his 13).</summary>
    public float ReelHitGraceSeconds = 1f;
    public Color MarkColor = new(1f, 0.78f, 0.25f, 0.9f), RingColor = new(1f, 0.72f, 0.3f, 0.9f), SmokeColor = new(0.1f, 0.08f, 0.12f, 0.95f);
    public string CrashSe = "MSD_SE_OBJ_GLASS_BREAK"; public float CrashDb = 2f;
    /// <summary>285b (Jaysonn: the break "feels like meh ... add some effect and maybe screen shake, making it feel like it has some weight behind it"): the WEIGHT
    /// of the landing -- the camera SHAKES (the game's super hip-drop shake x LandShake), a THUD under the glass (ThudSe: Petey's body-slam landing, + ThudDb), a
    /// FLASH of light on the floor (a white-gold ring in a quarter second), a wide DUST wave (DustPuffs grey puffs out along the floor, DustColor) under the black
    /// smoke, the floor's debris (DebrisCount stone chips kicked up), and the shards flung harder (ShardKick x).</summary>
    public float LandShake = 0.8f; public string ThudSe = "MSD_SE_BS_BSPAKU_FALL_END"; public float ThudDb = 6f;   // 285c: 0.8 from 1.6 (Jaysonn: "less screen shake")
    public int DustPuffs = 40, DebrisCount = 14; public Color DustColor = new(0.42f, 0.4f, 0.5f, 0.85f), FlashColor = new(1f, 0.92f, 0.7f, 1f);
    public float ShardKick = 1.35f;
    public int ShakesStarted { get; private set; }
    /// <summary>285d (Jaysonn: "a more quicker throw"): the WHOOSH at the release (FlySe: Petey's wings' rush, 0.6 s; empty = none; a drop makes none), from the
    /// machine as it leaves his magic.</summary>
    public string FlySe = "MSD_SE_BS_BSPAKU_FLY_NVOICE"; public float FlyDb = 2f;
    /// <summary>The flight's time as thrown (285d: King Boo sets it from his SlotThrowSpeed and the distance).</summary>
    public float FlightSeconds => _flightSeconds;
    /// <summary>299: CARRIED -- it is on his hand through the wind-up (BeginCarry) and he places it each frame (Carry). Readouts for the drives: its
    /// speed along the floor in his hand (m/s) and its velocity; from the release, the turns about the vertical it keeps through the flight, the
    /// speed it left his hand at against the flight's own even speed (FlightSpeedRatio, 1 = even), and how far along its path it is (FlightPathK:
    /// ahead of FlightK, the time's share, when it left quicker).</summary>
    public bool Carried { get; private set; }
    public float CarrySpeed { get; private set; }
    public Vector3 CarryVelocity { get; private set; }
    public Transform3D CarryFrom => _carryFrom;
    public float FlightSpinTurns => _spinTurns;
    public float FlightSpeedRatio { get; private set; } = 1f;
    public float FlightPathK { get; private set; }
    /// <summary>299: the most its speed off his hand may be over the flight's even speed (it slows from that to land on time): past this it would crawl
    /// in at the end.</summary>
    public float MaxCarryRatio = 1.5f;
    /// <summary>287 (Jaysonn: "the slot machine should have those cool lights you added in the original fight"): the casino's MARQUEE on this machine too
    /// (SmsSlotMarquee: 38 chasing bulbs round the reels' window and two pulsing glows, 282c's) -- a child of the machine, so it rides through the hold and the
    /// throw and goes out at the break. Lights off = the machine plain. The readout is the marquee node (null when off or not built).</summary>
    public bool Lights = true; public float LightsBulbBrightness = 6f, LightsGlowEnergy = 3f, LightsChaseHz = 6f;
    public SmsSlotMarquee Marquee { get; private set; }
    public Vector3 ArenaCentre; public float StoneRadius = 25f;
    public bool DebugPrint;

    // ---- readouts
    public Phase State { get; private set; } = Phase.Held;
    public bool IsHeld => State == Phase.Rising || State == Phase.Held || State == Phase.Windup;
    public bool IsThrown => State == Phase.Flight || State == Phase.Broken || State == Phase.Done;
    public Vector3 Target { get; private set; }
    public float FloorY { get; private set; } = float.NaN;
    public Vector3 LandingPoint { get; private set; }
    public bool HitMario { get; private set; }
    public float FlightK { get; private set; }
    public int ShardsOut { get; private set; }
    public int ReelsOut { get; private set; }
    public int CoinsOut { get; private set; }
    public int ReelHits { get; private set; }
    public Vector3 MachineSize { get; private set; }
    public float ReelRadius { get; private set; }
    public float Age { get; private set; }
    public bool MarkShown => _mark != null && _mark.Visible;
    public Vector3 HoldPoint { get; private set; }
    public float HoldYaw { get; private set; }
    public SmsTelesaSlot Machine => _machine;
    public bool ReelsSpinning => _machine != null && IsInstanceValid(_machine) && _machine.IsRolling;
    public bool JackpotForced { get; private set; }
    public int ReelsAlive { get { int n = 0; foreach (var r in _reels) if (r.Node != null && IsInstanceValid(r.Node)) n++; return n; } }
    public int ShardsAlive { get { int n = 0; foreach (var s in _shards) if (s.Node != null && IsInstanceValid(s.Node)) n++; return n; } }
    public Node3D Reel(int i) => i >= 0 && i < _reels.Count && _reels[i].Node != null && IsInstanceValid(_reels[i].Node) ? _reels[i].Node : null;
    public float ReelAngle(int i) => i >= 0 && i < _reels.Count ? _reels[i].Angle : 0f;
    public float ReelDistance(int i) => i >= 0 && i < _reels.Count ? _reels[i].Distance : 0f;
    public bool ReelFalling(int i) => i >= 0 && i < _reels.Count && _reels[i].Falling;
    public float ReelSpeedNow(int i) => i >= 0 && i < _reels.Count ? _reels[i].Speed : 0f;

    private SmsTelesaSlot _machine; private Node3D _drums;
    private Vector3 _centreLocal, _holdTarget; private float _halfH, _t, _riseT, _spinT, _windSeconds, _flightSeconds, _arcHeight, _tumbleTurns, _bobT;
    private Vector3 _from, _to, _start; private Basis _startBasis; private bool _spinReleased;
    private Transform3D _carryFrom = Transform3D.Identity; private bool _carryMoved; private float _spinTurns, _ease;   // 299
    private readonly Vector3[] _drumCentre = new Vector3[3]; private readonly Vector3[] _drumSize = new Vector3[3]; private Vector3 _drumAxis = Vector3.Right;
    private readonly ArrayMesh[] _reelMesh = new ArrayMesh[3]; private readonly List<int>[] _reelSurfaceSource = { new(), new(), new() }; private MeshInstance3D _drumMeshInstance; private Transform3D _drumMeshToMachine = Transform3D.Identity;
    private MeshInstance3D _shadow, _mark, _mark2; private StandardMaterial3D _shadowMat, _markMat; private Texture2D _ring;
    private readonly Random _rng = new();
    private readonly List<Shard> _shards = new(); private readonly List<RollingReel> _reels = new();
    private class Shard { public MeshInstance3D Node; public Vector3 Vel, Axis; public float Spin, Life, Half, Shrink; public bool Bounced; }
    private class RollingReel { public Node3D Node, Axle; public Vector3 Heading, Vel; public float Speed, Angle, Distance, T, Shrink; public bool OnFloor, Falling, Hit, Gone; }
    private const float U = 74.44f, Gravity = 24f;

    /// <summary>The machine made and held: under <paramref name="parent"/> (the scene), its reels set spinning; <paramref name="rise"/> = it comes up out of the floor
    /// at the hold point first (conjured mid-fight) rather than being there (the spawn rise carries it up with him). <paramref name="holdPoint"/> is where its
    /// CENTRE hangs; <paramref name="yaw"/> turns its front (+Z) that way.</summary>
    public void Summon(Node parent, Vector3 holdPoint, float yaw, bool rise)
    {
        parent.AddChild(this);
        var scene = SlotScene ?? (ResourceLoader.Exists("res://assets/Sms/Enemy/BossTelesa/TelesaSlot.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Enemy/BossTelesa/TelesaSlot.tscn") : null);
        if (scene == null) { GD.PushWarning("[SMS 285] no slot machine scene -- nothing to throw"); State = Phase.Done; QueueFree(); return; }
        _machine = scene.Instantiate<SmsTelesaSlot>();
        _machine.Name = "Machine";
        AddChild(_machine);
        Measure();
        if (LitFinish) Finish();
        if (Lights) Marquee = SmsSlotMarquee.Attach(_machine, 1f, LightsBulbBrightness, LightsGlowEnergy, LightsChaseHz, DebugPrint);   // 287: the casino's marquee, riding with it (the front is +Z)
        _machine.Position = -_centreLocal;                                                   // this node's origin is the machine's centre: it tumbles about it
        HoldPoint = _holdTarget = holdPoint; HoldYaw = yaw;
        GlobalBasis = new Basis(Vector3.Up, yaw);
        if (rise)
        {
            State = Phase.Rising; _riseT = 0f;
            GlobalPosition = holdPoint + Vector3.Down * (_halfH * 2f + 1.5f);
            float fy = holdPoint.Y - _halfH - 1.2f;
            SmsSmashFx.Smoke(parent, new Vector3(holdPoint.X, fy, holdPoint.Z), Mathf.Max(3f, MachineSize.X * 0.4f), 22, SmokeColor);
            SmsSmashFx.Ring(parent, new Vector3(holdPoint.X, fy, holdPoint.Z), 1f, MachineSize.X * 0.7f, 0.6f, RingColor);
        }
        else { State = Phase.Held; GlobalPosition = holdPoint; }
        BuildMark();
        _machine.MoveStart(); _spinT = 0f; _spinReleased = false;                            // the reels spin (the casino's own)
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: the slot machine {(rise ? "rises out of the floor" : "is held")} at {holdPoint} ({MachineSize.X:F1} x {MachineSize.Y:F1} x {MachineSize.Z:F1} m, reels {ReelRadius:F2} m), its reels spinning");
    }

    /// <summary>The frame's box (the machine's size and centre) and the drums' geometry -- each drum's centre and box from the vertices its bone carries, the
    /// roll axis from the bone's X -- in the machine's own space.</summary>
    private void Measure()
    {
        Transform3D inv = _machine.GlobalTransform.AffineInverse();
        bool haveFrame = false, haveDrums = false; Aabb frame = new(), drums = new();
        MeshInstance3D drumMesh = null;
        foreach (Node n in _machine.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || mi.Mesh == null) continue;
            Aabb box = (inv * mi.GlobalTransform) * mi.GetAabb();
            string path = _machine.GetPathTo(mi).ToString();
            if (path.Contains("Frame")) { frame = haveFrame ? frame.Merge(box) : box; haveFrame = true; }
            else if (path.Contains("Drums")) { drums = haveDrums ? drums.Merge(box) : box; haveDrums = true; drumMesh = mi; }
        }
        if (!haveFrame) frame = haveDrums ? drums.Grow(1f) : new Aabb(new Vector3(-6.5f, -0.4f, -1.3f), new Vector3(13f, 9f, 2.6f));
        if (!haveDrums) drums = frame.Grow(-0.25f * Mathf.Min(frame.Size.X, frame.Size.Y));
        MachineSize = frame.Size; _centreLocal = frame.GetCenter(); _halfH = frame.Size.Y * 0.5f;
        ReelRadius = drums.Size.Y * 0.5f;
        _drums = _machine.GetNodeOrNull<Node3D>("Drums");
        for (int i = 0; i < 3; i++) { _drumCentre[i] = new Vector3(Mathf.Lerp(drums.Position.X + drums.Size.X / 6f, drums.End.X - drums.Size.X / 6f, i / 2f), drums.GetCenter().Y, drums.GetCenter().Z); _drumSize[i] = new Vector3(drums.Size.X / 3f, drums.Size.Y, drums.Size.Z); }
        // the drums' skeleton: bones 1..3 are the reels (SmsTelesaSlot); each reel's centre from the vertices weighted to its bone
        Skeleton3D skel = null;
        if (_drums != null) foreach (Node n in _drums.FindChildren("*", "Skeleton3D", true, false)) { skel = n as Skeleton3D; break; }
        if (skel != null && skel.GetBoneCount() >= 4 && drumMesh != null)
        {
            Transform3D meshToMachine = inv * drumMesh.GlobalTransform;
            _drumMeshInstance = drumMesh; _drumMeshToMachine = meshToMachine;
            _drumAxis = ((inv * skel.GlobalTransform).Basis * skel.GetBoneRest(1).Basis.X).Normalized();
            var cnt = new int[4]; var mn = new Vector3[4]; var mx = new Vector3[4];
            for (int b = 0; b < 4; b++) { mn[b] = Vector3.Inf; mx[b] = -Vector3.Inf; }
            for (int i = 0; i < 3; i++) { _reelMesh[i] = new ArrayMesh(); _reelSurfaceSource[i].Clear(); }
            for (int s = 0; s < drumMesh.Mesh.GetSurfaceCount(); s++)
            {
                var arr = drumMesh.Mesh.SurfaceGetArrays(s);
                if (arr[(int)Mesh.ArrayType.Vertex].VariantType != Variant.Type.PackedVector3Array || arr[(int)Mesh.ArrayType.Bones].VariantType != Variant.Type.PackedInt32Array || arr[(int)Mesh.ArrayType.Weights].VariantType != Variant.Type.PackedFloat32Array) continue;
                var verts = arr[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var bones = arr[(int)Mesh.ArrayType.Bones].AsInt32Array();
                var weights = arr[(int)Mesh.ArrayType.Weights].AsFloat32Array();
                if (verts.Length == 0 || bones.Length == 0 || weights.Length != bones.Length) continue;
                int per = bones.Length / verts.Length;
                var owner = new int[verts.Length];
                for (int v = 0; v < verts.Length; v++)
                {
                    int best = -1; float bw = 0f;
                    for (int k = 0; k < per; k++) { float w = weights[v * per + k]; if (w > bw) { bw = w; best = bones[v * per + k]; } }
                    owner[v] = best;
                    if (best < 1 || best > 3) continue;
                    Vector3 p = meshToMachine * verts[v];
                    cnt[best]++; mn[best] = mn[best].Min(p); mx[best] = mx[best].Max(p);
                }
                // each reel's own plain mesh: the triangles whose vertices the reel's bone carries (a collapsed bone would drag the blended rim into a cone)
                bool hasIndex = arr[(int)Mesh.ArrayType.Index].VariantType == Variant.Type.PackedInt32Array;
                int[] index = hasIndex ? arr[(int)Mesh.ArrayType.Index].AsInt32Array() : null;
                int triCount = hasIndex ? index.Length / 3 : verts.Length / 3;
                var normals = arr[(int)Mesh.ArrayType.Normal].VariantType == Variant.Type.PackedVector3Array ? arr[(int)Mesh.ArrayType.Normal].AsVector3Array() : null;
                var uvs = arr[(int)Mesh.ArrayType.TexUV].VariantType == Variant.Type.PackedVector2Array ? arr[(int)Mesh.ArrayType.TexUV].AsVector2Array() : null;
                var colors = arr[(int)Mesh.ArrayType.Color].VariantType == Variant.Type.PackedColorArray ? arr[(int)Mesh.ArrayType.Color].AsColorArray() : null;
                for (int b = 1; b <= 3; b++)
                {
                    var map = new Dictionary<int, int>(); var nv = new List<Vector3>(); var nn = new List<Vector3>(); var nuv = new List<Vector2>(); var nc = new List<Color>(); var ni = new List<int>();
                    for (int t = 0; t < triCount; t++)
                    {
                        int i0 = hasIndex ? index[t * 3] : t * 3, i1 = hasIndex ? index[t * 3 + 1] : t * 3 + 1, i2 = hasIndex ? index[t * 3 + 2] : t * 3 + 2;
                        int votes = (owner[i0] == b ? 1 : 0) + (owner[i1] == b ? 1 : 0) + (owner[i2] == b ? 1 : 0);
                        if (votes < 2) continue;
                        foreach (int src in new[] { i0, i1, i2 })
                        {
                            if (!map.TryGetValue(src, out int dst))
                            {
                                dst = nv.Count; map[src] = dst;
                                nv.Add(verts[src]); if (normals != null) nn.Add(normals[src]); if (uvs != null) nuv.Add(uvs[src]); if (colors != null) nc.Add(colors[src]);
                            }
                            ni.Add(dst);
                        }
                    }
                    if (ni.Count == 0) continue;
                    var na = new Godot.Collections.Array(); na.Resize((int)Mesh.ArrayType.Max);
                    na[(int)Mesh.ArrayType.Vertex] = nv.ToArray();
                    if (normals != null) na[(int)Mesh.ArrayType.Normal] = nn.ToArray();
                    if (uvs != null) na[(int)Mesh.ArrayType.TexUV] = nuv.ToArray();
                    if (colors != null) na[(int)Mesh.ArrayType.Color] = nc.ToArray();
                    na[(int)Mesh.ArrayType.Index] = ni.ToArray();
                    _reelMesh[b - 1].AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, na);
                    _reelSurfaceSource[b - 1].Add(s);
                }
            }
            for (int i = 0; i < 3; i++) if (cnt[i + 1] > 0) { _drumCentre[i] = (mn[i + 1] + mx[i + 1]) * 0.5f; _drumSize[i] = mx[i + 1] - mn[i + 1]; }
            float r = 0f; for (int i = 0; i < 3; i++) r = Mathf.Max(r, _drumSize[i].Y * 0.5f);
            if (r > 0.1f) ReelRadius = r;
        }
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: frame {frame.Position} + {frame.Size}; drums {drums.Position} + {drums.Size}; reels at {_drumCentre[0]} / {_drumCentre[1]} / {_drumCentre[2]}, radius {ReelRadius:F2}, axis {_drumAxis}");
    }

    /// <summary>The casino's finish on the machine (SmsCasinoLights.ApplyMaterials for the Slot): the frame's surfaces a glossy lacquer, the drums' matte, both shaded
    /// per pixel with the game's texture and the paint off; the reels' copies inherit it (Duplicate carries the overrides).</summary>
    private void Finish()
    {
        MaterialsSet = 0;
        foreach (Node n in _machine.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || mi.Mesh == null) continue;
            bool frame = _machine.GetPathTo(mi).ToString().Contains("Frame");
            for (int s = 0; s < mi.Mesh.GetSurfaceCount(); s++)
            {
                if (mi.GetSurfaceOverrideMaterial(s) != null) continue;
                if (mi.GetActiveMaterial(s) is not StandardMaterial3D src) continue;
                var m = (StandardMaterial3D)src.Duplicate();
                m.ShadingMode = BaseMaterial3D.ShadingModeEnum.PerPixel; m.VertexColorUseAsAlbedo = false; m.Metallic = 0f;
                if (frame) { m.Roughness = LacquerRoughness; m.MetallicSpecular = LacquerSpecular; m.ResourceName = "285 Lit_lacquer " + s; }
                else { m.Roughness = 0.7f; m.MetallicSpecular = 0.3f; m.ResourceName = "285 Lit_drum " + s; }
                mi.SetSurfaceOverrideMaterial(s, m);
                MaterialsSet++;
            }
        }
    }

    /// <summary>The landing's marks, made once and hidden: the SHADOW (a soft dark disc) and the pulsing RING (the port's hamonring, additive, MarkColor).</summary>
    private void BuildMark()
    {
        var parent = GetParent();
        var img = Image.CreateEmpty(64, 64, false, Image.Format.Rgba8);
        for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
        {
            float d = new Vector2(x + 0.5f - 32f, y + 0.5f - 32f).Length() / 32f;
            float a = d < 0.8f ? 1f : Mathf.Clamp((1f - d) / 0.2f, 0f, 1f);
            img.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        _shadowMat = new StandardMaterial3D { AlbedoColor = new Color(0f, 0f, 0f, 0f), AlbedoTexture = ImageTexture.CreateFromImage(img), Transparency = BaseMaterial3D.TransparencyEnum.Alpha, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, RenderPriority = 1 };
        _shadow = new MeshInstance3D { Name = "SlotShadow", Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One * 2f }, MaterialOverride = _shadowMat };
        parent.AddChild(_shadow);
        _ring = ResourceLoader.Exists("res://assets/Sms/Fx/tex/hamonring3_flat.png") ? GD.Load<Texture2D>("res://assets/Sms/Fx/tex/hamonring3_flat.png") : null;
        _markMat = new StandardMaterial3D { AlbedoColor = MarkColor, AlbedoTexture = _ring, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, RenderPriority = 2 };
        _mark = new MeshInstance3D { Name = "SlotMark", Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One * 2f }, MaterialOverride = _markMat };
        parent.AddChild(_mark);
        _mark2 = new MeshInstance3D { Name = "SlotMarkInner", Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One * 2f }, MaterialOverride = _markMat };   // a second ring inside: a target, not a line
        parent.AddChild(_mark2);
    }

    /// <summary>Where he holds it this frame (its centre) and which way its front turns; the node eases after it.</summary>
    public void SetHold(Vector3 point, float yaw) { _holdTarget = point; HoldYaw = yaw; }

    /// <summary>The wind-up: up to <paramref name="overhead"/> (over his head), leaning back, over <paramref name="seconds"/>.</summary>
    public void BeginWindup(Vector3 overhead, float seconds)
    {
        if (!IsHeld) return;
        State = Phase.Windup; _t = 0f; _windSeconds = Mathf.Max(0.05f, seconds); _from = GlobalPosition; _to = overhead;
        if (ReelsSpinning) _machine.StopAll();
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: the wind-up -- lifted from {_from} to {_to} over {_windSeconds:F2} s");
    }

    /// <summary>299: he TAKES it in his hand -- from here to the throw its place is his (Carry, each frame); the wind-up's own lift is off. CarryFrom
    /// keeps where it hung, for him to bring it to the hand from.</summary>
    public void BeginCarry()
    {
        if (!IsHeld) return;
        State = Phase.Windup; Carried = true; _t = 0f; _carryFrom = GlobalTransform; _carryMoved = false; CarrySpeed = 0f; CarryVelocity = Vector3.Zero;
        if (ReelsSpinning) _machine.StopAll();
        if (DebugPrint) GD.Print($"[SMS 299] {Name}: taken in his hand at {GlobalPosition} -- carried from here");
    }

    /// <summary>299: where his hand has it this frame (its centre and its turn); <paramref name="dt"/> the frame's time, for its speed.</summary>
    public void Carry(Transform3D xf, float dt)
    {
        if (State != Phase.Windup || !Carried) return;
        Vector3 before = GlobalPosition;
        GlobalTransform = xf.Orthonormalized(); HoldPoint = xf.Origin;
        if (_carryMoved && dt > 1e-5f) { CarryVelocity = (xf.Origin - before) / dt; CarrySpeed = new Vector2(CarryVelocity.X, CarryVelocity.Z).Length(); }
        _carryMoved = true;
    }

    /// <summary>299: a rush of air from the machine as it goes by (the swing's passes): the whoosh's sound, quieter and at <paramref name="pitch"/>.</summary>
    public void Swish(string se, float db, float pitch)
    {
        if (string.IsNullOrEmpty(se)) return;
        var s = SmsActorSound.Stream(se); var parent = GetParent();
        if (s == null || parent == null) return;
        var p = new AudioStreamPlayer3D { Name = "Swish", Stream = s, Bus = SmsActorSound.SfxBus, VolumeDb = db, PitchScale = Mathf.Clamp(pitch, 0.25f, 4f), MaxDistance = 0f, AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled };
        parent.AddChild(p); p.GlobalPosition = GlobalPosition; p.Finished += p.QueueFree; p.Play();
    }

    /// <summary>THROWN at <paramref name="target"/> (a floor point; <paramref name="floorY"/> its floor): the arc, the tumble, the marks on the floor.
    /// 299: <paramref name="spinTurns"/> = the turns about the vertical it keeps through the flight (+ = to the left, seen from over it: a swing's own
    /// turn carried on); <paramref name="fromSpeed"/> = the speed along the floor it leaves at (m/s) -- over the flight's own even speed it starts
    /// that quick and slows (never more than MaxCarryRatio of it), landing at the same moment; 0 = the even speed, as 285 flew it.</summary>
    public void Throw(Vector3 target, float floorY, float seconds, float arcHeight, float tumbleTurns, bool whoosh = true, float spinTurns = 0f, float fromSpeed = 0f)
    {
        if (IsThrown) return;
        FloorY = float.IsNaN(floorY) ? target.Y : floorY;
        Target = new Vector3(target.X, FloorY + _halfH, target.Z);
        LandingPoint = new Vector3(target.X, FloorY, target.Z);
        _start = GlobalPosition; _startBasis = GlobalBasis; _flightSeconds = Mathf.Max(0.1f, seconds); _arcHeight = arcHeight; _tumbleTurns = tumbleTurns; _t = 0f; FlightK = 0f;
        Carried = false; _spinTurns = spinTurns; FlightPathK = 0f;
        float even = Flat(_start, Target) / _flightSeconds;                                                                                 // 299: the speed off his hand against the flight's even one
        FlightSpeedRatio = fromSpeed > even * 1.02f && even > 0.1f ? Mathf.Min(fromSpeed / even, Mathf.Max(1f, MaxCarryRatio)) : 1f;
        _ease = EaseFor(FlightSpeedRatio);
        State = Phase.Flight;
        if (ReelsSpinning) _machine.StopAll();
        if (_shadow != null) { _shadow.Visible = true; _mark.Visible = true; if (_mark2 != null) _mark2.Visible = true; PlaceMarks(0f); }
        if (whoosh) PlaySe(GetParent(), FlySe, FlyDb, "Fly", _start);                                                                        // 285d: the whoosh as it leaves his magic
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: THROWN from {_start} at {LandingPoint} ({Flat(_start, LandingPoint):F1} m) over {_flightSeconds:F2} s, arc {_arcHeight:F1} m, {_tumbleTurns:F2} turns{(MathF.Abs(_spinTurns) > 0.001f || FlightSpeedRatio > 1f ? $"; 299: {_spinTurns:F2} turns of the swing kept, off his hand at {fromSpeed:F1} m/s = {FlightSpeedRatio:F2} x the flight's {even:F1}" : "")}");
        EmitSignal(SignalName.Thrown);
    }

    /// <summary>He is hit while he holds it: it falls where it is and breaks there.</summary>
    public void Drop()
    {
        if (IsThrown) return;
        Vector3 p = GlobalPosition;
        float fy = FloorUnder(p); if (float.IsNaN(fy)) fy = p.Y - _halfH - 1f;
        Throw(new Vector3(p.X, fy, p.Z), fy, Mathf.Clamp(Mathf.Sqrt(Mathf.Max(0.1f, p.Y - _halfH - fy) * 2f / Gravity), 0.25f, 1.2f), 0f, 0.15f, whoosh: false);
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: DROPPED -- it falls where it is");
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint() || _machine == null) return;
        float dt = (float)delta; Age += dt;
        SpinTick(dt);
        switch (State)
        {
            case Phase.Rising:
                _riseT += dt;
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_riseT / Mathf.Max(0.05f, RiseSeconds), 0f, 1f));
                    GlobalPosition = _holdTarget + Vector3.Down * ((_halfH * 2f + 1.5f) * (1f - k));
                    GlobalBasis = new Basis(Vector3.Up, HoldYaw);
                    if (k >= 1f) { State = Phase.Held; HoldPoint = _holdTarget; }
                }
                break;
            case Phase.Held:
                _bobT += dt;
                {
                    Vector3 want = _holdTarget + Vector3.Up * (HoldBob * (0.5f + 0.5f * MathF.Sin(_bobT / Mathf.Max(0.1f, HoldBobSeconds) * MathF.Tau - MathF.PI / 2f)));   // 285b: the float only LIFTS it from the hold, never under it
                    float a = 1f - MathF.Exp(-HoldLag * dt);
                    GlobalPosition = GlobalPosition.Lerp(want, a); HoldPoint = GlobalPosition;
                    float yaw = Mathf.LerpAngle(GlobalBasis.GetEuler().Y, HoldYaw, a);
                    GlobalBasis = new Basis(Vector3.Up, yaw);
                }
                break;
            case Phase.Windup:
                _t += dt;
                if (Carried) break;                                                          // 299: in his hand -- he places it (Carry)
                {
                    float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_t / _windSeconds, 0f, 1f));
                    GlobalPosition = _from.Lerp(_to, k) + Vector3.Up * (2f * k * (1f - k));
                    GlobalBasis = new Basis(Vector3.Up, HoldYaw) * new Basis(Vector3.Right, -Mathf.DegToRad(WindupLeanDeg) * k);   // its top leans back, away from Mario
                    HoldPoint = GlobalPosition;
                }
                break;
            case Phase.Flight:
                _t += dt;
                {
                    float k = Mathf.Clamp(_t / _flightSeconds, 0f, 1f); FlightK = k;
                    float s = _ease > 1e-3f ? (1f - MathF.Exp(-_ease * k)) / (1f - MathF.Exp(-_ease)) : k; FlightPathK = s;   // 299: how far along the path -- quick off his hand, slowing; the same k = 1
                    GlobalPosition = _start.Lerp(Target, s) + Vector3.Up * (_arcHeight * 4f * s * (1f - s));
                    Vector3 dir = Target - _start; dir.Y = 0f;
                    Basis spun = MathF.Abs(_spinTurns) > 1e-4f ? new Basis(Vector3.Up, _spinTurns * MathF.Tau * k) * _startBasis : _startBasis;   // 299: the swing's turn carried on
                    if (dir.LengthSquared() > 1e-4f) { Vector3 axis = Vector3.Up.Cross(dir.Normalized()); GlobalBasis = new Basis(axis, _tumbleTurns * MathF.Tau * k) * spun; }
                    else GlobalBasis = spun;
                    PlaceMarks(k);
                    if (k >= 1f) Land();
                }
                break;
            case Phase.Broken:
                ShardsTick(dt); ReelsTick(dt);
                if (ShardsAlive == 0 && ReelsAlive == 0)
                {
                    State = Phase.Done;
                    if (_shadow != null && IsInstanceValid(_shadow)) _shadow.QueueFree(); if (_mark != null && IsInstanceValid(_mark)) _mark.QueueFree(); if (_mark2 != null && IsInstanceValid(_mark2)) _mark2.QueueFree();
                    EmitSignal(SignalName.Finished);
                    if (DebugPrint) GD.Print($"[SMS 285] {Name}: all of it gone after {Age:F1} s ({(HitMario ? "the landing hit Mario" : "the landing missed")}, {ReelHits} reel hit{(ReelHits == 1 ? "" : "s")}, {CoinsOut} coins)");
                    QueueFree();
                }
                break;
        }
    }

    /// <summary>The reels: spinning from the summon, the casino's forced stop SpinReleaseSeconds in with a JACKPOT as the target (SmsTelesaSlot.ForceStopSlot:
    /// every drum held until its forecast is three of a kind).</summary>
    private void SpinTick(float dt)
    {
        if (_spinReleased || !IsHeld || _machine == null) return;
        _spinT += dt;
        if (_spinT < SpinReleaseSeconds) return;
        _spinReleased = true; JackpotForced = true;
        _machine.ForcedResult = SmsTelesaSlot.Jackpot;
        _machine.ForceStopSlot(1, 1f, 8, -1, 1, _rng);
    }

    private void PlaceMarks(float k)
    {
        if (_shadow == null) return;
        var flat = new Basis(Vector3.Right, -MathF.PI / 2f);
        float r = HitRadius * Mathf.Lerp(0.45f, 1f, k);
        _shadow.GlobalTransform = new Transform3D(flat.Scaled(new Vector3(r, r, 1f)), new Vector3(LandingPoint.X, FloorY + 0.04f, LandingPoint.Z));
        _shadowMat.AlbedoColor = new Color(0f, 0f, 0f, Mathf.Lerp(0.45f, 0.8f, k));
        float pulse = 0.5f + 0.5f * MathF.Sin(_t * 3f * MathF.Tau);
        _mark.GlobalTransform = new Transform3D(flat.Scaled(new Vector3(HitRadius, HitRadius, 1f)), new Vector3(LandingPoint.X, FloorY + 0.07f, LandingPoint.Z));
        if (_mark2 != null) _mark2.GlobalTransform = new Transform3D(flat.Scaled(new Vector3(HitRadius * 0.62f, HitRadius * 0.62f, 1f)), new Vector3(LandingPoint.X, FloorY + 0.07f, LandingPoint.Z));
        _markMat.AlbedoColor = new Color(MarkColor.R, MarkColor.G, MarkColor.B, MarkColor.A * Mathf.Lerp(0.5f, 1f, pulse));
    }

    /// <summary>The LANDING: the hit, the ring, the black smoke, the crash, the scorch; the machine gone and its pieces out.</summary>
    private void Land()
    {
        State = Phase.Broken;
        Vector3 dir = Target - _start; dir.Y = 0f; dir = dir.LengthSquared() > 1e-4f ? dir.Normalized() : Vector3.Back;
        GlobalTransform = new Transform3D(new Basis(Vector3.Up, MathF.Atan2(dir.X, dir.Z)), Target);                                    // upright where it lands, its front the way it flew: the pieces come out of a standing machine
        var parent = GetParent();
        var mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        if (mario != null)
        {
            Vector3 m = mario.GlobalPosition;
            float r = HitRadius + SmsParams.Mario.DamageRadius / U;
            if (Flat(m, LandingPoint) <= r && m.Y < FloorY + HitHeight && m.Y > FloorY - 2f) { HitMario = true; mario.TakeDamage(LandingPoint + Vector3.Up * 1f, Mario.SmsDamageProfile.EnemyCommon); }
        }
        if (_shadow != null) { _shadow.Visible = false; _mark.Visible = false; if (_mark2 != null) _mark2.Visible = false; }
        // 285b: the weight -- the shake, the thud under the glass, the flash, the dust wave, the stone chips
        if (LandShake > 0f && SmsCameraShake.Current != null) { SmsCameraShake.Current.Start(SmsCameraShake.Kind.SuperHipDrop, LandShake); ShakesStarted++; }
        if (FlashColor.A > 0.01f) SmsSmashFx.Ring(parent, LandingPoint, HitRadius * 0.2f, HitRadius * 1.7f, 0.22f, FlashColor);
        if (RingColor.A > 0.01f) SmsSmashFx.Ring(parent, LandingPoint, HitRadius * 0.5f, HitRadius * 3.2f, 0.7f, RingColor);
        if (DustPuffs > 0) SmsSmashFx.Smoke(parent, LandingPoint, HitRadius * 1.5f, DustPuffs, DustColor);
        SmsSmashFx.Smoke(parent, LandingPoint, HitRadius * 0.9f, 28, SmokeColor);
        if (Scorch) SmsScorchMarks.MarkBlast(LandingPoint, HitRadius * 0.8f);
        PlaySe(parent, CrashSe, CrashDb, "Crash", LandingPoint);
        PlaySe(parent, ThudSe, ThudDb, "Thud", LandingPoint);
        BreakFrame(parent, dir);
        KickDebris(parent);
        if (ReelsRoll) FreeReels(parent, dir);
        PopCoins(parent);
        _machine.Visible = false;
        if (DebugPrint) GD.Print($"[SMS 285] {Name}: LANDS at {LandingPoint} ({(HitMario ? "ON Mario" : "a miss")}; Mario at {(mario != null ? mario.GlobalPosition.ToString() : "?")}) -> {ShardsOut} shards, {ReelsOut} reels rolling, {CoinsOut} coins");
        EmitSignal(SignalName.Landed, HitMario);
    }

    private void PlaySe(Node parent, string se, float db, string name, Vector3 at)
    {
        if (parent == null || string.IsNullOrEmpty(se)) return;
        var s = SmsActorSound.Stream(se);
        if (s == null) return;
        var p = new AudioStreamPlayer3D { Name = name, Stream = s, Bus = SmsActorSound.SfxBus, VolumeDb = db, MaxDistance = 0f, AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.Disabled };
        parent.AddChild(p); p.GlobalPosition = at; p.Finished += p.QueueFree; p.Play();
    }

    /// <summary>285b: the floor's own debris -- DebrisCount small stone chips (the arena's grey) kicked up and out from under the machine, tumbling like the shards
    /// and gone a little sooner.</summary>
    private void KickDebris(Node parent)
    {
        if (DebrisCount <= 0) return;
        var stone = new StandardMaterial3D { AlbedoColor = new Color(0.46f, 0.45f, 0.55f), Roughness = 0.9f, Metallic = 0f };
        for (int i = 0; i < DebrisCount; i++)
        {
            var size = new Vector3(Rnd(0.3f, 0.8f), Rnd(0.2f, 0.45f), Rnd(0.3f, 0.7f));
            var mi = new MeshInstance3D { Name = $"Debris{i}", Mesh = new BoxMesh { Size = size, Material = stone }, CastShadow = GeometryInstance3D.ShadowCastingSetting.On };
            parent.AddChild(mi);
            float a = Rnd(0f, MathF.Tau); float r = Rnd(1f, HitRadius * 0.8f);
            Vector3 p = LandingPoint + new Vector3(MathF.Sin(a) * r, 0.3f, MathF.Cos(a) * r);
            Vector3 outward = new Vector3(MathF.Sin(a), 0f, MathF.Cos(a));
            mi.GlobalTransform = new Transform3D(new Basis(new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Rnd(0f, MathF.Tau)), p);
            _shards.Add(new Shard { Node = mi, Vel = outward * Rnd(3f, 9f) + Vector3.Up * Rnd(7f, 14f), Axis = new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Spin = Rnd(4f, 12f), Life = ShardSeconds * 0.7f + Rnd(0f, 0.5f), Half = size.Y * 0.5f });
        }
    }

    /// <summary>The frame's shards: boxes in its colours (black lacquer mostly, red, gold), flung out of its volume and up, tumbling.</summary>
    private void BreakFrame(Node parent, Vector3 dir)
    {
        var lacquer = new StandardMaterial3D { AlbedoColor = new Color(0.035f, 0.03f, 0.04f), Roughness = 0.3f, Metallic = 0f, MetallicSpecular = 0.8f };
        var red = new StandardMaterial3D { AlbedoColor = new Color(0.72f, 0.08f, 0.06f), Roughness = 0.45f, Metallic = 0f, MetallicSpecular = 0.5f };
        var gold = new StandardMaterial3D { AlbedoColor = new Color(0.9f, 0.68f, 0.22f), Roughness = 0.5f, Metallic = 0.25f, MetallicSpecular = 0.4f };
        Vector3 half = MachineSize * 0.5f;
        for (int i = 0; i < Shards; i++)
        {
            float u = (float)_rng.NextDouble();
            var mat = u < 0.6f ? lacquer : u < 0.85f ? red : gold;
            var size = new Vector3(Rnd(1.1f, 2.8f), Rnd(0.18f, 0.3f), Rnd(0.8f, 2.2f));
            var mi = new MeshInstance3D { Name = $"Shard{i}", Mesh = new BoxMesh { Size = size, Material = mat }, CastShadow = GeometryInstance3D.ShadowCastingSetting.On };
            parent.AddChild(mi);
            Vector3 local = new Vector3(Rnd(-half.X, half.X) * 0.85f, Rnd(-half.Y, half.Y) * 0.85f, Rnd(-half.Z, half.Z));
            Vector3 p = Target + local;
            Vector3 outward = new Vector3(local.X, 0f, local.Z); outward = outward.LengthSquared() > 1e-3f ? outward.Normalized() : new Vector3(Rnd(-1f, 1f), 0f, Rnd(-1f, 1f)).Normalized();
            Vector3 vel = (outward * Rnd(5f, 12f) + dir * Rnd(1f, 4f) + Vector3.Up * Rnd(6f, 12f)) * Mathf.Max(0.2f, ShardKick);   // 285b: flung harder (ShardKick)
            mi.GlobalTransform = new Transform3D(new Basis(new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Rnd(0f, MathF.Tau)), p);
            _shards.Add(new Shard { Node = mi, Vel = vel, Axis = new Vector3(Rnd(-1f, 1f), Rnd(-1f, 1f), Rnd(-1f, 1f)).Normalized(), Spin = Rnd(3f, 9f), Life = ShardSeconds + Rnd(0f, 0.7f), Half = size.Y * 0.5f });
            ShardsOut++;
        }
    }

    /// <summary>The three reels drop out and ROLL: each its own plain mesh -- the drums' triangles its bone carries, cut out of the skinned mesh at the summon (Measure),
    /// with the drums' materials -- on an AXLE at the reel's centre (the wrapper's origin), the wrapper turned so the axle's roll direction is the heading (the throw's
    /// way, ReelSpreadDeg apart); rolling as a wheel does (the axle turns by the way over the radius).</summary>
    private void FreeReels(Node parent, Vector3 dir)
    {
        if (_drumMeshInstance == null) return;
        Vector3 rollLocal = _drumAxis.Cross(Vector3.Up); if (rollLocal.LengthSquared() < 1e-4f) rollLocal = Vector3.Back; rollLocal = rollLocal.Normalized();   // the way a wheel on that axle rolls for a positive turn
        for (int k = 0; k < 3; k++)
        {
            if (_reelMesh[k] == null || _reelMesh[k].GetSurfaceCount() == 0) { GD.PushWarning($"[SMS 285] {Name}: reel {k} has no mesh of its own (the drums' skin gave it no triangles) -- not rolled"); continue; }
            float spread = Mathf.DegToRad(ReelSpreadDeg) * (k - 1) + Mathf.DegToRad(Rnd(-6f, 6f));
            Vector3 heading = new Basis(Vector3.Up, spread) * dir;
            var wrap = new Node3D { Name = $"Reel{k}" };
            parent.AddChild(wrap);
            Vector3 centreWorld = GlobalTransform * (_drumCentre[k] - _centreLocal);
            float yaw = MathF.Atan2(heading.X, heading.Z) - MathF.Atan2(rollLocal.X, rollLocal.Z);                                     // local rollLocal onto the heading
            wrap.GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw), centreWorld);
            var axle = new Node3D { Name = "Axle" };
            wrap.AddChild(axle);
            var mi = new MeshInstance3D { Name = "Drum", Mesh = _reelMesh[k], CastShadow = GeometryInstance3D.ShadowCastingSetting.On };
            axle.AddChild(mi);
            mi.Transform = new Transform3D(_drumMeshToMachine.Basis, _drumMeshToMachine.Origin - _drumCentre[k]);                        // the reel's centre at the axle's origin
            for (int j = 0; j < _reelMesh[k].GetSurfaceCount() && j < _reelSurfaceSource[k].Count; j++) mi.SetSurfaceOverrideMaterial(j, _drumMeshInstance.GetActiveMaterial(_reelSurfaceSource[k][j]));
            var reel = new RollingReel { Node = wrap, Axle = axle, Heading = heading, Speed = ReelSpeed, Vel = Vector3.Zero, OnFloor = false };
            _reels.Add(reel);
            ReelsOut++;
        }
    }

    /// <summary>The jackpot: Coins yellow coins out of the machine, popped up and out the game's way (the item life, the pop's units a tick).</summary>
    private void PopCoins(Node parent)
    {
        if (Coins <= 0) return;
        var scene = CoinScene ?? (ResourceLoader.Exists("res://yellow_coin.tscn") ? GD.Load<PackedScene>("res://yellow_coin.tscn") : null);
        if (scene == null) { if (DebugPrint) GD.Print("[SMS 285] no coin scene -- no jackpot"); return; }
        for (int i = 0; i < Coins; i++)
        {
            if (scene.Instantiate() is not Node3D coin) continue;
            parent.AddChild(coin);
            float a = MathF.Tau * i / Coins + Rnd(-0.3f, 0.3f);
            coin.GlobalPosition = Target + new Vector3(MathF.Sin(a) * Rnd(0.5f, 1.5f), Rnd(-1f, 1.5f), MathF.Cos(a) * Rnd(0.5f, 1.5f));
            Vector3 vel = new Vector3(MathF.Sin(a) * Rnd(4f, 9f), Rnd(22f, 30f), MathF.Cos(a) * Rnd(4f, 9f));                             // SMS units a tick (the drop's pop is (0, 20, 0))
            SmsDropTable.Launch(coin, vel, 0, 0f);
            CoinsOut++;
        }
    }

    private void ShardsTick(float dt)
    {
        for (int i = _shards.Count - 1; i >= 0; i--)
        {
            var s = _shards[i];
            if (s.Node == null || !IsInstanceValid(s.Node)) { _shards.RemoveAt(i); continue; }
            s.Life -= dt;
            if (s.Life <= 0f)
            {
                if (s.Shrink <= 0f) SmsSmashFx.Smoke(GetParent(), s.Node.GlobalPosition, 0.5f, 3, SmokeColor);
                s.Shrink += dt;
                float k = 1f - Mathf.Clamp(s.Shrink / 0.3f, 0f, 1f);
                if (k <= 0.01f) { s.Node.QueueFree(); _shards.RemoveAt(i); continue; }
                s.Node.Scale = Vector3.One * Mathf.Max(0.01f, k);
                continue;
            }
            s.Vel.Y -= Gravity * dt;
            Vector3 p = s.Node.GlobalPosition + s.Vel * dt;
            if (p.Y - s.Half < FloorY && s.Vel.Y < 0f)
            {
                p.Y = FloorY + s.Half;
                if (!s.Bounced) { s.Vel.Y = -s.Vel.Y * 0.35f; s.Vel.X *= 0.6f; s.Vel.Z *= 0.6f; s.Spin *= 0.5f; s.Bounced = true; }
                else { s.Vel.Y = 0f; s.Vel.X *= MathF.Exp(-6f * dt); s.Vel.Z *= MathF.Exp(-6f * dt); s.Spin *= MathF.Exp(-8f * dt); }
            }
            s.Node.GlobalTransform = new Transform3D(new Basis(s.Axis, s.Spin * dt) * s.Node.GlobalBasis, p);
        }
    }

    private void ReelsTick(float dt)
    {
        var mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        for (int i = 0; i < _reels.Count; i++)
        {
            var r = _reels[i];
            if (r.Gone || r.Node == null || !IsInstanceValid(r.Node)) { r.Gone = true; continue; }
            r.T += dt;
            Vector3 p = r.Node.GlobalPosition;
            if (r.Falling)                                                                                    // off the stone's edge: down into the void
            {
                r.Vel.Y -= Gravity * dt;
                p += r.Heading * r.Speed * dt + Vector3.Up * r.Vel.Y * dt;
                r.Angle += r.Speed / Mathf.Max(0.3f, ReelRadius) * dt;
                r.Node.GlobalPosition = p; PoseReel(r);
                if (p.Y < FloorY - 60f) { r.Node.QueueFree(); r.Gone = true; }
                continue;
            }
            if (r.T >= ReelRollSeconds)                                                                       // its roll run out: it shrinks away in a puff
            {
                if (r.Shrink <= 0f) SmsSmashFx.Smoke(GetParent(), p, Mathf.Max(0.8f, ReelRadius * 0.6f), 6, SmokeColor);
                r.Shrink += dt;
                float k = 1f - Mathf.Clamp(r.Shrink / 0.4f, 0f, 1f);
                if (k <= 0.01f) { r.Node.QueueFree(); r.Gone = true; continue; }
                r.Node.Scale = Vector3.One * Mathf.Max(0.01f, k);
                continue;
            }
            r.Speed = ReelSpeed * (1f - r.T / Mathf.Max(0.1f, ReelRollSeconds));
            if (!r.OnFloor)
            {
                r.Vel.Y -= Gravity * dt;
                p.Y += r.Vel.Y * dt;
                if (p.Y <= FloorY + ReelRadius) { p.Y = FloorY + ReelRadius; r.OnFloor = true; r.Vel.Y = 0f; }
            }
            float step = r.Speed * dt;
            p += r.Heading * step; r.Distance += step;
            r.Angle += step / Mathf.Max(0.3f, ReelRadius);                                                   // a wheel: the turn is the way over the radius
            r.Node.GlobalPosition = p; PoseReel(r);
            if (StoneRadius > 1f && StoneRadius - Flat(p, ArenaCentre) < -ReelRadius * 0.4f) { r.Falling = true; r.Vel.Y = 0f; if (DebugPrint) GD.Print($"[SMS 285] {Name}: reel {i} runs off the edge at {p}"); }
            if (!r.Hit && mario != null && r.OnFloor && r.Distance > ReelRadius && r.T >= ReelHitGraceSeconds)       // rolling on the floor, clear of the wreck, past the grace (the landing's own hit is not doubled)
            {
                Vector3 m = mario.GlobalPosition;
                float reach = ReelRadius * 0.9f + SmsParams.Mario.DamageRadius / U;
                if (Flat(m, p) <= reach && m.Y < p.Y + ReelRadius && m.Y + SmsParams.Mario.DamageHeight / U > p.Y - ReelRadius)
                {
                    r.Hit = true; ReelHits++;
                    mario.TakeDamage(new Vector3(p.X, m.Y + 0.5f, p.Z), Mario.SmsDamageProfile.EnemyCommon);
                    if (DebugPrint) GD.Print($"[SMS 285] {Name}: reel {i} runs over Mario at {m} (reel at {p}, {r.Speed:F1} m/s)");
                }
            }
        }
    }

    /// <summary>The reel turned on its axle by its angle (about the drums' axis, the casino's partsRollCallback X).</summary>
    private void PoseReel(RollingReel r)
    {
        if (r.Axle == null || !IsInstanceValid(r.Axle)) return;
        r.Axle.Basis = new Basis(_drumAxis, r.Angle);
    }

    private float FloorUnder(Vector3 p)
    {
        var space = GetWorld3D()?.DirectSpaceState; if (space == null) return float.NaN;
        var q = PhysicsRayQueryParameters3D.Create(p + Vector3.Up * 2f, p + Vector3.Down * 200f);
        q.CollideWithAreas = false; q.CollideWithBodies = true;
        var hit = space.IntersectRay(q);
        return hit.Count > 0 ? hit["position"].AsVector3().Y : float.NaN;
    }
    /// <summary>299: the flight's slowing for a start <paramref name="ratio"/> times its even speed: the path's share after the time's share k is
    /// (1 - e^(-a k)) / (1 - e^(-a)), whose speed at k = 0 is a / (1 - e^(-a)) of the even one -- solved for a (0 = even).</summary>
    private static float EaseFor(float ratio)
    {
        if (ratio <= 1.001f) return 0f;
        float lo = 0f, hi = 6f;
        for (int i = 0; i < 40; i++) { float a = 0.5f * (lo + hi); if (a / (1f - MathF.Exp(-a)) < ratio) lo = a; else hi = a; }
        return 0.5f * (lo + hi);
    }
    private float Rnd(float a, float b) => a + (float)_rng.NextDouble() * (b - a);
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();
}
