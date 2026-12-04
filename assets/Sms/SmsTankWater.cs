using Godot;
using System;

/// <summary>
/// The water in FLUDD's tank (290). Before this the tank held a flat pale-blue cylinder cut across; the game shows the level on a waterline quad with a
/// scrolling water texture (a BTK the rip lacks), so this is its stand-in: a body of water with deeper blue at the bottom, light streaks, bubbles rising
/// and a bright surface that ripples with a web of light and a foam edge -- and the surface sloshes. It stays level with the world while Mario's back
/// leans, and leans and settles with a spring when he starts, stops and turns, so the water moves like water.
/// Lives in Fludd.tscn under the tank's Skeleton3D (Tank/Node/Skeleton3D/TankWater) so every knob below shows in the inspector; Mario.cs finds it there
/// (or makes one with these defaults) and feeds it the fill with SetFill each time the level changes. Shader: SmsTankWater.gdshader.
/// </summary>
public partial class SmsTankWater : Node3D
{
    // ------------------------------------------------------------------------------------------------ the look
    [ExportGroup("Look")]
    /// <summary>The water at the bottom of the tank. Darker, deeper blue.</summary>
    [Export] public Color DeepColor { get; set; } = new Color(0.0f, 0.25f, 0.8f);
    /// <summary>The water near the top of the tank. Lighter aqua.</summary>
    [Export] public Color ShallowColor { get; set; } = new Color(0.1f, 0.6f, 1.0f);
    /// <summary>The surface of the water, and the bright band just under it.</summary>
    [Export] public Color SurfaceColor { get; set; } = new Color(0.45f, 0.88f, 1.0f);
    /// <summary>The foam at the tank wall and the lines of light drifting over the surface.</summary>
    [Export] public Color FoamColor { get; set; } = new Color(0.95f, 1.0f, 1.0f);
    /// <summary>How solid the body of water looks (0 = clear glass, 1 = solid colour).</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float BodyOpacity { get; set; } = 0.86f;
    /// <summary>How solid the surface looks.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float SurfaceOpacity { get; set; } = 0.92f;
    /// <summary>How many bubbles rise through the water (0 = none).</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float Bubbles { get; set; } = 1.0f;
    /// <summary>How strong the slow light streaks on the water are (0 = plain).</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float Streaks { get; set; } = 0.5f;

    // ------------------------------------------------------------------------------------------------ the motion
    [ExportGroup("Motion")]
    /// <summary>How tall the ripples on the surface are, in tank units (the tank is about 36 tall and 35 across). 0 = a still surface.</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float RippleHeight { get; set; } = 0.55f;
    /// <summary>How fast the ripples and the web of light move.</summary>
    [Export(PropertyHint.Range, "0,4,0.05")] public float RippleSpeed { get; set; } = 1.0f;
    /// <summary>Tick: the water leans and sloshes when Mario speeds up, stops or turns. Off: it stays flat across the tank.</summary>
    [Export] public bool Slosh { get; set; } = true;
    /// <summary>How much Mario's push tips the water (1 = what the physics says, 2 = double, 0 = none).</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float SloshAmount { get; set; } = 1.0f;
    /// <summary>How quickly the water chases the lean (higher = snappier).</summary>
    [Export(PropertyHint.Range, "5,300,1")] public float SloshSpring { get; set; } = 70f;
    /// <summary>How quickly the sloshing dies down (higher = settles sooner, lower = keeps sloshing).</summary>
    [Export(PropertyHint.Range, "0,40,0.5")] public float SloshDamping { get; set; } = 5f;
    /// <summary>The furthest the surface may lean, in degrees.</summary>
    [Export(PropertyHint.Range, "0,60,1")] public float SloshMaxDegrees { get; set; } = 30f;

    // ------------------------------------------------------------------------------------------------ the tank (game units, see Mario.cs)
    public const float Radius = 17.6f;
    private const float Bottom = -2.96f, Top = 33.33f, AxisY = -40f;
    private const float Len = Top - Bottom;

    private MeshInstance3D _body, _surface;
    private ShaderMaterial _bodyMat, _surfMat;
    private float _frac = 1f;
    private Vector2 _tilt, _tiltVel;
    private Vector3 _prevPos, _prevVel, _smoothVel, _accel;
    private bool _havePrev;
    private Node3D _host;

    /// <summary>The body the tank rides on (Mario's CharacterBody3D), so the slosh reads his motion, not the pack bone's.</summary>
    private Node3D FindHost()
    {
        for (Node n = GetParent(); n != null; n = n.GetParent())
            if (n is CharacterBody3D cb)
                return cb;
        return null;
    }

    public override void _Ready()
    {
        if (_body != null)
            return;
        // the cylinder's axis (local Y) lies along the tank's X: this node sits at the middle of the shell with Y turned onto X
        Transform = new Transform3D(Basis.FromEuler(new Vector3(0f, 0f, -Mathf.Pi * 0.5f)), new Vector3(Bottom + Len * 0.5f, AxisY, 0f));
        var shader = GD.Load<Shader>("res://assets/Sms/SmsTankWater.gdshader");
        _bodyMat = new ShaderMaterial { Shader = shader, ResourceName = "sms tank water (body)" };
        _surfMat = new ShaderMaterial { Shader = shader, ResourceName = "sms tank water (surface)" };
        _bodyMat.SetShaderParameter("surface_pass", false);
        _surfMat.SetShaderParameter("surface_pass", true);
        _body = new MeshInstance3D
        {
            Name = "Body",
            Mesh = new CylinderMesh { TopRadius = Radius, BottomRadius = Radius, Height = Len, RadialSegments = 32, Rings = 1, CapTop = false, CapBottom = false },
            MaterialOverride = _bodyMat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            // the shader moves the surface vertices: keep the culling box generous
            ExtraCullMargin = 8f,
        };
        _surface = new MeshInstance3D
        {
            Name = "Surface",
            Mesh = new PlaneMesh { Size = new Vector2(Radius * 2f + 1f, Radius * 2f + 1f), SubdivideWidth = 32, SubdivideDepth = 32 },
            MaterialOverride = _surfMat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            ExtraCullMargin = 8f,
        };
        AddChild(_body);
        AddChild(_surface);
        SetFill(_frac);
        PushParams();
    }

    /// <summary>The tank's level, 0..1 of what it holds.</summary>
    public void SetFill(float frac)
    {
        _frac = Mathf.Clamp(frac, 0f, 1f);
        Visible = _frac > 0.002f;
        PushParams();
    }

    /// <summary>Settles the water flat (a respawn, a teleport).</summary>
    public void Reset()
    {
        _tilt = Vector2.Zero; _tiltVel = Vector2.Zero; _accel = Vector3.Zero; _havePrev = false;
        PushParams();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_body == null || !Visible)
            return;
        float dt = (float)delta;
        if (dt <= 0f)
            return;
        Vector2 target = Vector2.Zero;
        if (Slosh)
        {
            // Mario's own body, not the tank: the pack's bone jitters with the animation and that noise is not a push
            _host ??= FindHost();
            Vector3 gp = _host != null ? _host.GlobalPosition : GlobalPosition;
            if (!_havePrev) { _prevPos = gp; _prevVel = Vector3.Zero; _smoothVel = Vector3.Zero; _havePrev = true; }
            Vector3 v = (gp - _prevPos) / dt;
            _prevPos = gp;
            if (v.Length() > 60f) { v = Vector3.Zero; _prevVel = Vector3.Zero; _smoothVel = Vector3.Zero; _accel = Vector3.Zero; } // a teleport, not a push
            _smoothVel = _smoothVel.Lerp(v, 0.25f);
            Vector3 a = (_smoothVel - _prevVel) / dt;
            _prevVel = _smoothVel;
            if (a.Length() > 40f) a = a.Normalized() * 40f;
            _accel = _accel.Lerp(a, 0.3f);
            if (_accel.Length() < 0.6f) _accel = Vector3.Zero; // standing still: numeric dust, not a push
            // the surface stands square to the pull of gravity minus the tank's own acceleration
            Vector3 nWorld = (_accel * SloshAmount + new Vector3(0f, 9.8f, 0f)).Normalized();
            Vector3 n = GlobalBasis.Orthonormalized().Inverse() * nWorld;
            if (n.Y < 0.3f) { n = new Vector3(n.X, 0.3f, n.Z).Normalized(); } // a tank on its head: don't flip the water
            target = new Vector2(-n.X / n.Y, -n.Z / n.Y);
        }
        // a spring toward the lean: it overshoots and settles, which is the slosh
        float k = SloshSpring, c = SloshDamping;
        _tiltVel += ((target - _tilt) * k - _tiltVel * c) * dt;
        _tilt += _tiltVel * dt;
        float maxT = Mathf.Tan(Mathf.DegToRad(Mathf.Max(0f, SloshMaxDegrees)));
        if (_tilt.Length() > maxT)
        {
            _tilt = _tilt.Normalized() * maxT;
            _tiltVel *= 0.5f;
        }
        PushParams();
    }

    private void PushParams()
    {
        if (_bodyMat == null)
            return;
        float half = Len * 0.5f;
        float level = Mathf.Min(-half + Len * _frac, half - 0.3f);
        // ripples grow a little while the water is moving
        float amp = RippleHeight * (1f + Mathf.Min(2.5f, _tiltVel.Length() * 0.6f));
        foreach (var m in new[] { _bodyMat, _surfMat })
        {
            m.SetShaderParameter("radius", Radius);
            m.SetShaderParameter("half_len", half);
            m.SetShaderParameter("level", level);
            m.SetShaderParameter("tilt", _tilt);
            m.SetShaderParameter("wave_amp", amp);
            m.SetShaderParameter("wave_speed", RippleSpeed);
            m.SetShaderParameter("deep_color", DeepColor);
            m.SetShaderParameter("shallow_color", ShallowColor);
            m.SetShaderParameter("surface_color", SurfaceColor);
            m.SetShaderParameter("foam_color", FoamColor);
            m.SetShaderParameter("body_alpha", BodyOpacity);
            m.SetShaderParameter("surface_alpha", SurfaceOpacity);
            m.SetShaderParameter("bubbles", Bubbles);
            m.SetShaderParameter("streaks", Streaks);
        }
    }
}
