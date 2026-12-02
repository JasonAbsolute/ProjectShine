using Godot;

/// <summary>
/// SMS pass 282: a GHOST'S OWN LIGHT -- an OmniLight3D that rides along with King Boo (the casino's BossTelesa, the rematch's KingBooRematch) and
/// lights the room from him: the table under him, Mario's face when he comes near, the wall behind him. The game draws his pale glow as a sprite
/// (ms_btls_glow) that lights nothing; here the glow is a light too. Nothing is drawn: his own glow sprite stays the picture of it.
///   Follow      the node to ride (a Node3D); Offset is added in the world (his glow sits a little under his middle)
///   Energy      the light at full show; the light fades to 0 while he is HIDDEN (the followed node's IsHidden, or its Model not visible) over FadeSeconds
///   UseGlow     x the followed node's Glow knob (the rematch's SmsKingBooRematch has one; the casino's boss has none -- 1 then)
///   UseOpacity  x the followed node's GhostOpacity (a more solid ghost, a stronger light): off = the opacity does not count
///   Breath      a slow breathing of the energy (the glow sprite's own pulse is 0.12), BreathSeconds a cycle
/// Shadows are the inspector's (off by default: a ghost's light throws none). Readouts: Shown, EnergyNow, Target.
/// </summary>
[GlobalClass]
public partial class SmsGhostLight : OmniLight3D
{
    [ExportGroup("Who")]
    [Export] public NodePath Follow = "../KingBooArena/BossTelesa";
    [Export] public Vector3 Offset = new(0f, -0.5f, 0f);
    [ExportGroup("The light")]
    /// <summary>The light at full show (the inspector's Light Energy is overwritten every frame: set this one).</summary>
    [Export(PropertyHint.Range, "0,32,0.1")] public float Energy = 6f;
    [Export(PropertyHint.Range, "0,2,0.01")] public float FadeSeconds = 0.35f;
    [Export] public bool UseGlow = true;
    [Export] public bool UseOpacity = false;
    [Export(PropertyHint.Range, "0,1,0.01")] public float Breath = 0.12f;
    [Export(PropertyHint.Range, "0.2,10,0.1")] public float BreathSeconds = 2.6f;
    [Export] public bool DebugPrint;

    public bool Shown { get; private set; }
    public float EnergyNow { get; private set; }
    public Node3D Target { get; private set; }

    private float _k, _t;

    public override void _Ready()
    {
        Target = GetNodeOrNull<Node3D>(Follow);
        if (Target == null) GD.PushWarning($"[SMS 282] {GetPath()}: nothing to follow at {Follow}");
        _k = 0f; LightEnergy = 0f;
        if (DebugPrint) GD.Print($"[SMS 282] {GetPath()}: a ghost light on {Target?.Name ?? "nobody"} at {Energy}");
    }

    public override void _Process(double delta)
    {
        if (Target == null || !IsInstanceValid(Target)) { Shown = false; LightEnergy = 0f; return; }
        GlobalPosition = Target.GlobalPosition + Offset;
        Shown = IsShown(Target);
        float want = Shown ? 1f : 0f;
        _k = FadeSeconds <= 0.001f ? want : Mathf.MoveToward(_k, want, (float)delta / FadeSeconds);
        _t += (float)delta;
        float breath = 1f - Breath * 0.5f * (1f - Mathf.Cos(Mathf.Tau * _t / Mathf.Max(0.2f, BreathSeconds)));
        float glow = 1f;
        if (UseGlow) { Variant g = Target.Get("Glow"); if (g.VariantType == Variant.Type.Float) glow = Mathf.Clamp((float)g.AsDouble(), 0f, 4f); }
        float op = 1f;
        if (UseOpacity) { Variant o = Target.Get("GhostOpacity"); if (o.VariantType == Variant.Type.Float) op = Mathf.Clamp((float)o.AsDouble(), 0f, 1f); }
        EnergyNow = Energy * _k * breath * glow * op;
        LightEnergy = EnergyNow;
    }

    /// <summary>Hidden = the followed node says IsHidden, or is not visible, or its Model child is not.</summary>
    private static bool IsShown(Node3D t)
    {
        if (!t.Visible) return false;
        Variant h = t.Get("IsHidden");
        if (h.VariantType == Variant.Type.Bool && h.AsBool()) return false;
        if (t.GetNodeOrNull<Node3D>("Model") is Node3D model && !model.Visible) return false;
        return true;
    }
}
