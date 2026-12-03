using Godot;
using System.Collections.Generic;

/// <summary>
/// SMS pass 287 (Jaysonn: "the slot machine should have those cool lights you added in the original fight for the sake of keeping it consistent"): the
/// casino's slot machine MARQUEE (282c, SmsCasinoLights) as a node of its own for the rematch's thrown machine (SmsSlotThrow) -- a child of the machine, so
/// its lights ride with it through the hold, the wind-up and the throw and go out with it at the break. The same dressing as the casino's: BulbsAcross
/// bulbs along the top band and the bottom band of the reels' window and BulbsDown down each pillar (one MultiMesh of unshaded BulbRadius spheres, warm
/// white and red by turns; every third LIT at BulbBrightness so the glow blooms it, the rest dim at BulbDim; the lit set stepping along at ChaseHz -- the
/// classic marquee), and two MARQUEE GLOWS (omni lights at the window's top corners, a little before the face, pulsing warm <-> red over PulseSeconds,
/// GlowEnergy / GlowRange). The window is measured live from the machine's Frame and Drums meshes, in its space; the front is +Z (frontSign -1 = -Z).
/// No follow spot here: the rematch's rig is its own. The casino keeps its own copy of this code (SmsCasinoLights.BuildSlotLights, with the follow spot).
/// Readouts for the drives: Bulbs, Step, Glows, BulbLit(i), BulbColour(i).
/// </summary>
public partial class SmsSlotMarquee : Node3D
{
    public int BulbsAcross = 12, BulbsDown = 7;
    public float BulbRadius = 0.3f, BulbBrightness = 6f, BulbDim = 0.3f, ChaseHz = 6f;
    public Color BulbWarm = new(1f, 0.86f, 0.55f), BulbRed = new(1f, 0.22f, 0.18f);
    public float GlowEnergy = 3f, GlowRange = 12f, PulseSeconds = 1.2f;
    public bool DebugPrint;

    public int Bulbs { get; private set; }
    public int Step { get; private set; }
    public int Glows => _glows.Count;
    public bool BulbLit(int i) => Bulbs > 0 && ((i + Step) % 3) == 0;
    public Color BulbColour(int i) => i >= 0 && i < _bulbBase.Count ? _bulbBase[i] : Colors.Black;

    private MultiMeshInstance3D _marquee; private readonly List<Color> _bulbBase = new(); private readonly List<OmniLight3D> _glows = new();
    private float _t; private int _lastStep = -1;

    /// <summary>The marquee hung on <paramref name="machine"/> (a TelesaSlot instance: its Frame and Drums children), built at once; null when it has no Frame.</summary>
    public static SmsSlotMarquee Attach(Node3D machine, float frontSign = 1f, float bulbBrightness = 6f, float glowEnergy = 3f, float chaseHz = 6f, bool debug = false)
    {
        var m = new SmsSlotMarquee { Name = "SmsSlotMarquee", BulbBrightness = bulbBrightness, GlowEnergy = glowEnergy, ChaseHz = chaseHz, DebugPrint = debug };
        machine.AddChild(m);
        m.Transform = Transform3D.Identity;
        if (!m.Build(machine, frontSign)) { m.QueueFree(); return null; }
        return m;
    }

    private bool Build(Node3D machine, float frontSign)
    {
        bool haveFrame = false, haveDrums = false;
        Aabb frame = new(), drums = new();
        Transform3D inv = machine.GlobalTransform.AffineInverse();
        foreach (Node n in machine.FindChildren("*", "MeshInstance3D", true, false))
        {
            if (n is not MeshInstance3D mi || mi.Mesh == null) continue;
            Aabb box = (inv * mi.GlobalTransform) * mi.GetAabb();
            string path = machine.GetPathTo(mi).ToString();
            if (path.Contains("Frame")) { frame = haveFrame ? frame.Merge(box) : box; haveFrame = true; }
            else if (path.Contains("Drums")) { drums = haveDrums ? drums.Merge(box) : box; haveDrums = true; }
        }
        if (!haveFrame) { GD.PushWarning($"[SMS 287] {machine.GetPath()}: no Frame mesh -- no marquee"); return false; }
        if (!haveDrums) drums = frame.Grow(-0.25f * Mathf.Min(frame.Size.X, frame.Size.Y));
        if (frontSign == 0f) frontSign = 1f;
        float zFront = (frontSign > 0f ? frame.End.Z : frame.Position.Z) + frontSign * BulbRadius * 0.6f;
        float xPillar = 0.5f * (drums.End.X + frame.End.X);
        float yTop = 0.5f * (drums.End.Y + frame.End.Y);
        float yBottom = Mathf.Lerp(frame.Position.Y, drums.Position.Y, 0.65f);
        var points = new List<Vector3>();
        int across = Mathf.Max(2, BulbsAcross), down = Mathf.Max(1, BulbsDown);
        for (int i = 0; i < across; i++) points.Add(new Vector3(Mathf.Lerp(-xPillar, xPillar, i / (float)(across - 1)), yTop, zFront));
        for (int i = 1; i <= down; i++) points.Add(new Vector3(xPillar, Mathf.Lerp(yTop, yBottom, i / (float)(down + 1)), zFront));
        for (int i = 0; i < across; i++) points.Add(new Vector3(Mathf.Lerp(xPillar, -xPillar, i / (float)(across - 1)), yBottom, zFront));
        for (int i = 1; i <= down; i++) points.Add(new Vector3(-xPillar, Mathf.Lerp(yBottom, yTop, i / (float)(down + 1)), zFront));
        var mm = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = new SphereMesh { Radius = BulbRadius, Height = BulbRadius * 2f, RadialSegments = 12, Rings = 6 },
            InstanceCount = points.Count,
        };
        _bulbBase.Clear();
        for (int i = 0; i < points.Count; i++) { mm.SetInstanceTransform(i, new Transform3D(Basis.Identity, points[i])); _bulbBase.Add((i & 1) == 0 ? BulbWarm : BulbRed); }
        _marquee = new MultiMeshInstance3D
        {
            Name = "SmsMarquee",
            Multimesh = mm,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            GIMode = GeometryInstance3D.GIModeEnum.Disabled,
            MaterialOverride = new StandardMaterial3D
            {
                ResourceName = "287 marquee bulb: unshaded, the instance colour as the albedo (over 1 the glow blooms it)",
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                VertexColorUseAsAlbedo = true,
                VertexColorIsSrgb = false,
            },
        };
        AddChild(_marquee);
        Bulbs = points.Count; _lastStep = -1; Step = 0;
        Paint();
        _glows.Clear();
        if (GlowEnergy > 0f)
        {
            for (int k = 0; k < 2; k++)
            {
                var g = new OmniLight3D
                {
                    Name = $"SmsMarqueeGlow{k}",
                    Position = new Vector3(k == 0 ? -xPillar : xPillar, yTop, zFront + frontSign * 1.2f),
                    OmniRange = GlowRange, OmniAttenuation = 1.5f,
                    LightEnergy = GlowEnergy, LightColor = k == 0 ? BulbWarm : BulbRed, LightSpecular = 0.4f,
                    ShadowEnabled = false, LightVolumetricFogEnergy = 0.25f, LightBakeMode = Light3D.BakeMode.Disabled,
                };
                AddChild(g); _glows.Add(g);
            }
        }
        if (DebugPrint) GD.Print($"[SMS 287] {GetPath()}: the marquee -- {Bulbs} bulbs round a {2 * xPillar:F1} x {yTop - yBottom:F1} m window (front {(frontSign > 0 ? "+z" : "-z")}), {_glows.Count} glows");
        return true;
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint()) return;
        _t += (float)delta;
        if (_marquee != null && IsInstanceValid(_marquee))
        {
            int step = ChaseHz > 0f ? (int)Mathf.Floor(_t * ChaseHz) % 3 : 0;
            if (step != _lastStep) { Step = step; Paint(); }
        }
        if (_glows.Count > 0 && PulseSeconds > 0f)
        {
            float w = 0.5f + 0.5f * Mathf.Sin(Mathf.Tau * _t / PulseSeconds);
            for (int k = 0; k < _glows.Count; k++)
            {
                var g = _glows[k]; if (!IsInstanceValid(g)) continue;
                float wk = k == 0 ? w : 1f - w;
                g.LightColor = BulbRed.Lerp(BulbWarm, wk);
                g.LightEnergy = GlowEnergy * (0.6f + 0.4f * wk);
            }
        }
    }

    private void Paint()
    {
        if (_marquee == null || !IsInstanceValid(_marquee) || _marquee.Multimesh == null) return;
        _lastStep = Step;
        MultiMesh mm = _marquee.Multimesh;
        for (int i = 0; i < mm.InstanceCount && i < _bulbBase.Count; i++)
        {
            Color c = _bulbBase[i]; float k = BulbLit(i) ? BulbBrightness : BulbDim;
            mm.SetInstanceColor(i, new Color(c.R * k, c.G * k, c.B * k, 1f));
        }
    }
}
