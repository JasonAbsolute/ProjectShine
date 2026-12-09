using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// The water in FLUDD's tank (290). Before this the tank held a flat pale-blue cylinder cut across; the game shows the level on a waterline quad with a
/// scrolling water texture (a BTK the rip lacks), so this is its stand-in: a body of water with deeper blue at the bottom, light streaks, bubbles rising
/// and a bright surface that ripples with a web of light and a foam edge -- and the surface sloshes. It stays level with the world while Mario's back
/// leans, and leans and settles with a spring when he starts, stops and turns, so the water moves like water.
/// 318: it read as too shiny, so its white highlights (the web, the foam, the glint on the bubbles, the pale band and edge) hang on one dial,
/// Shine, set low: ordinary water with a faint web and soft bubbles. Shine 1 is the water of 290 again.
/// The body is the tank shell's own geometry (_mat_G_main_tank, a pot that narrows at the lid and the base), drawn a hair inside it, and it RIDES THE
/// SHELL'S BONE (jnt_G_main, on a BoneAttachment3D): the pack's clips pose that bone away from its rest (housed, it sits 15 u lower), and water placed
/// in rest space floated out of the top of the pot. The surface is a disc clipped to the pot's radius at its own height (the shell's profile, a 1-D
/// texture), so it fits the neck and the belly alike.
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
    /// <summary>The surface of the water at its palest (Shine 1), and the bright band just under it. With Shine turned down the surface is a mix
    /// of this and ShallowColor, so it sits nearer the water's own colour.</summary>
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
    /// <summary>How shiny the water is: one dial for its white highlights -- the web of light and the foam on the surface, the glint on the bubbles,
    /// the pale band under the surface and the pale edge where the tank curves away -- and for how pale the surface is (turned down, the surface
    /// sits nearer the water's own colour). 1 = the sparkly water of pass 290, 0 = plain water with no highlights. (318: 0.15; it was 1.)</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float Shine { get; set; } = 0.15f;
    /// <summary>How far inside the glass the water is drawn, in tank units (the tank is about 36 tall and 38 across). Bigger = a thicker glass wall.</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float WallInset { get; set; } = 0.5f;

    // ------------------------------------------------------------------------------------------------ the motion
    [ExportGroup("Motion")]
    /// <summary>How tall the ripples on the surface are, in tank units. 0 = a still surface.</summary>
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
    /// <summary>The furthest the surface may lean off level, in degrees. Mario runs off and stops at 5 g, so every start and stop swings the water to
    /// this cap: it is the size of the slosh. 18 = a clear swing; 30 = the water climbs one wall of a half-full tank.</summary>
    [Export(PropertyHint.Range, "0,60,1")] public float SloshMaxDegrees { get; set; } = 18f;

    // ------------------------------------------------------------------------------------------------ the tank, when its shell cannot be read (game units, skeleton rest space; see Mario.cs)
    public const float Radius = 17.6f;
    private const float DefaultBottom = -2.96f, DefaultTop = 33.33f, DefaultAxisY = -40f;
    private const string ShellMaterial = "_mat_G_main_tank";
    private const int ProfileSamples = 64;

    private MeshInstance3D _body, _surface;
    private ShaderMaterial _bodyMat, _surfMat;
    private Node3D _frame;                 // the water's own frame: the tank's axis is its local Y; under the shell's bone when there is one
    private BoneAttachment3D _rig;         // the shell's bone, when the water rides it
    private float _half = (DefaultTop - DefaultBottom) * 0.5f;
    private float _radius = Radius;
    private ImageTexture _profile;         // the pot's radius by height, -half..+half
    private float _frac = 1f;
    private Vector2 _lean, _leanVel;       // the surface's slope in the WORLD (dy/dx, dy/dz) and its rate: the sprung state
    private Vector2 _tilt, _tiltVel;       // the same in the tank's frame, what the shader takes
    private Vector3 _prevPos, _prevVel, _smoothVel, _accel;
    private bool _havePrev;
    private Node3D _host;
    // which end of the axis is the bottom of the tank in the world: +1 = the -Y end (local +Y points up), -1 = the +Y end. Read from the world once
    // the tank has been seen standing (FLUDD's is +1), so a re-rigged pack still fills from its floor. 0 = not known yet.
    private float _upSign = 0f;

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
        var shader = GD.Load<Shader>("res://assets/Sms/SmsTankWater.gdshader");
        _bodyMat = new ShaderMaterial { Shader = shader, ResourceName = "sms tank water (body)" };
        _surfMat = new ShaderMaterial { Shader = shader, ResourceName = "sms tank water (surface)" };
        _bodyMat.SetShaderParameter("surface_pass", false);
        _surfMat.SetShaderParameter("surface_pass", true);

        // the shell: its rest-space geometry, its bone, and the pot's extent
        var skel = GetParent() as Skeleton3D;
        var shell = ReadShell(skel, out int shellBone, out Vector3[] shellVerts, out int[] shellIdx, out Vector3[] shellNorms);
        float bottom = DefaultBottom, top = DefaultTop, axisY = DefaultAxisY, axisZ = 0f;
        if (shell)
        {
            Vector3 lo = shellVerts[0], hi = shellVerts[0];
            foreach (var v in shellVerts) { lo = lo.Min(v); hi = hi.Max(v); }
            bottom = lo.X; top = hi.X; axisY = (lo.Y + hi.Y) * 0.5f; axisZ = (lo.Z + hi.Z) * 0.5f;
        }
        _half = (top - bottom) * 0.5f;
        // the water's frame in skeleton rest space: the shell's axis (skeleton X) turned onto local Y, the origin at the middle of the shell
        var baseXf = new Transform3D(Basis.FromEuler(new Vector3(0f, 0f, -Mathf.Pi * 0.5f)), new Vector3(bottom + _half, axisY, axisZ));
        Transform = baseXf;
        _frame = this;
        if (shell && skel != null && shellBone >= 0)
        {
            // ride the shell's bone: the pack's clips pose it away from its rest, and the water must go with the pot. The rig is built detached and
            // hung on the skeleton deferred: this _Ready runs while the skeleton is still adding its own children, when add_child is refused
            _rig = new BoneAttachment3D { Name = "TankWaterRig", BoneName = skel.GetBoneName(shellBone) };
            _frame = new Node3D { Name = "Frame", Transform = skel.GetBoneGlobalRest(shellBone).AffineInverse() * baseXf };
            _rig.AddChild(_frame);
            skel.CallDeferred(Node.MethodName.AddChild, _rig);
        }

        Mesh bodyMesh = null;
        if (shell)
        {
            bodyMesh = BuildBodyFromShell(baseXf, shellVerts, shellIdx, shellNorms, out float rMax);
            _radius = rMax;
            _profile = BuildProfile(baseXf, shellVerts);
        }
        bodyMesh ??= new CylinderMesh { TopRadius = Radius, BottomRadius = Radius, Height = _half * 2f, RadialSegments = 32, Rings = 1, CapTop = false, CapBottom = false };
        _body = new MeshInstance3D
        {
            Name = "Body",
            Mesh = bodyMesh,
            MaterialOverride = _bodyMat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            // the shader moves the surface vertices: keep the culling box generous
            ExtraCullMargin = 8f,
        };
        _surface = new MeshInstance3D
        {
            Name = "Surface",
            Mesh = new PlaneMesh { Size = new Vector2(_radius * 2f + 1f, _radius * 2f + 1f), SubdivideWidth = 32, SubdivideDepth = 32 },
            MaterialOverride = _surfMat,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            ExtraCullMargin = 8f,
        };
        _frame.AddChild(_body);
        _frame.AddChild(_surface);
        if (_profile != null)
        {
            _surfMat.SetShaderParameter("profile_tex", _profile);
            _bodyMat.SetShaderParameter("profile_tex", _profile);
        }
        SetFill(_frac);
        PushParams();
    }

    /// <summary>The shell surface (_mat_G_main_tank) of the sibling Mesh, skinned to the skeleton's REST: its vertices in skeleton space, its index list
    /// (triangles), its normals (skeleton space), and the bone it hangs on. False when any of it is missing (an older scene, another pack).</summary>
    private bool ReadShell(Skeleton3D skel, out int bone, out Vector3[] verts, out int[] idx, out Vector3[] norms)
    {
        bone = -1; verts = null; idx = null; norms = null;
        if (skel == null)
            return false;
        MeshInstance3D mi = null;
        int surf = -1;
        foreach (var child in skel.GetChildren())
        {
            if (child is not MeshInstance3D m || m.Mesh == null || m == _body || m == _surface)
                continue;
            for (int s = 0; s < m.Mesh.GetSurfaceCount(); s++)
            {
                string name = m.GetActiveMaterial(s)?.ResourceName ?? "";
                if (name.Length == 0 && m.Mesh is ArrayMesh am) name = am.SurfaceGetName(s);
                if (name.StartsWith(ShellMaterial)) { mi = m; surf = s; break; }
            }
            if (mi != null) break;
        }
        if (mi == null)
            return false;
        var arrays = mi.Mesh.SurfaceGetArrays(surf);
        var vRaw = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        if (vRaw == null || vRaw.Length < 3)
            return false;
        var iRaw = arrays[(int)Mesh.ArrayType.Index].VariantType == Variant.Type.Nil ? null : arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
        if (iRaw == null || iRaw.Length == 0)
        {
            iRaw = new int[vRaw.Length];
            for (int i = 0; i < iRaw.Length; i++) iRaw[i] = i;
        }
        var nRaw = arrays[(int)Mesh.ArrayType.Normal].VariantType == Variant.Type.Nil ? null : arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        // the skin: the shell is rigid on one bone; every vertex goes through rest(bone) * bind
        var boneV = arrays[(int)Mesh.ArrayType.Bones];
        var weightV = arrays[(int)Mesh.ArrayType.Weights];
        var xf = mi.Transform;
        var skin = mi.Skin;
        if (skin != null && boneV.VariantType != Variant.Type.Nil && weightV.VariantType != Variant.Type.Nil)
        {
            int[] bones = boneV.VariantType == Variant.Type.PackedInt32Array ? boneV.AsInt32Array() : Array.ConvertAll(boneV.AsFloat32Array(), f => (int)f);
            float[] weights = weightV.VariantType == Variant.Type.PackedFloat32Array ? weightV.AsFloat32Array() : Array.ConvertAll(weightV.AsFloat64Array(), d => (float)d);
            int per = bones.Length == vRaw.Length * 8 ? 8 : 4;
            // the heaviest bind of the first vertex is the shell's bone
            int best = 0;
            for (int k = 1; k < per; k++) if (weights[k] > weights[best]) best = k;
            int bind = bones[best];
            bone = skin.GetBindBone(bind);
            if (bone < 0) bone = skel.FindBone(skin.GetBindName(bind));
            if (bone < 0)
                return false;
            xf = skel.GetBoneGlobalRest(bone) * skin.GetBindPose(bind);
        }
        else
        {
            // not skinned: hang on the bone named for the shell if there is one, else the frame stays in skeleton space
            bone = skel.FindBone("jnt_G_main");
        }
        verts = new Vector3[vRaw.Length];
        for (int i = 0; i < vRaw.Length; i++) verts[i] = xf * vRaw[i];
        if (nRaw != null && nRaw.Length == vRaw.Length)
        {
            norms = new Vector3[nRaw.Length];
            var nb = xf.Basis.Orthonormalized();
            for (int i = 0; i < nRaw.Length; i++) norms[i] = (nb * nRaw[i]).Normalized();
        }
        idx = iRaw;
        return true;
    }

    /// <summary>The body of water: the shell's own triangles in the water's frame (the axis = local Y), pulled WallInset toward the axis so the water
    /// sits inside the glass, the shell's winding kept (outward faces).</summary>
    private ArrayMesh BuildBodyFromShell(Transform3D baseXf, Vector3[] verts, int[] idx, Vector3[] norms, out float rMax)
    {
        var inv = baseXf.AffineInverse();
        var pos = new Vector3[verts.Length];
        var nrm = new Vector3[verts.Length];
        rMax = 0f;
        for (int i = 0; i < verts.Length; i++)
        {
            Vector3 p = inv * verts[i];
            float r = new Vector2(p.X, p.Z).Length();
            rMax = MathF.Max(rMax, r);
            float rIn = MathF.Max(0.5f, r - WallInset);
            float k = r > 1e-4f ? rIn / r : 1f;
            pos[i] = new Vector3(p.X * k, p.Y, p.Z * k);
            Vector3 n = norms != null ? inv.Basis.Orthonormalized() * norms[i] : new Vector3(p.X, 0f, p.Z);
            nrm[i] = n.LengthSquared() > 1e-6f ? n.Normalized() : Vector3.Up;
        }
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = pos;
        arrays[(int)Mesh.ArrayType.Normal] = nrm;
        arrays[(int)Mesh.ArrayType.Index] = idx;
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    /// <summary>The pot's radius by height, ProfileSamples wide over -half..+half (local Y), as a float texture the surface shader clips against. Each
    /// sample is the smallest vertex radius of the ring nearest below and above it, lerped, so the disc never reaches past the glass.</summary>
    private ImageTexture BuildProfile(Transform3D baseXf, Vector3[] verts)
    {
        var inv = baseXf.AffineInverse();
        // rings: vertices grouped by height
        var rings = new SortedDictionary<int, float>();
        foreach (var v in verts)
        {
            Vector3 p = inv * v;
            int key = Mathf.RoundToInt(p.Y * 20f); // 0.05 u bins
            float r = new Vector2(p.X, p.Z).Length();
            rings[key] = rings.TryGetValue(key, out float cur) ? MathF.Min(cur, r) : r;
        }
        var hs = new List<float>(); var rs = new List<float>();
        foreach (var kv in rings) { hs.Add(kv.Key / 20f); rs.Add(kv.Value); }
        var img = Image.CreateEmpty(ProfileSamples, 1, false, Image.Format.Rf);
        for (int i = 0; i < ProfileSamples; i++)
        {
            float h = -_half + 2f * _half * i / (ProfileSamples - 1);
            float r;
            if (h <= hs[0]) r = rs[0];
            else if (h >= hs[hs.Count - 1]) r = rs[rs.Count - 1];
            else
            {
                int j = 0;
                while (j < hs.Count - 2 && hs[j + 1] < h) j++;
                float t = (h - hs[j]) / MathF.Max(1e-4f, hs[j + 1] - hs[j]);
                r = Mathf.Lerp(rs[j], rs[j + 1], t);
            }
            img.SetPixel(i, 0, new Color(r, 0f, 0f, 1f));
        }
        return ImageTexture.CreateFromImage(img);
    }

    /// <summary>The tank's level, 0..1 of what it holds.</summary>
    public void SetFill(float frac)
    {
        _frac = Mathf.Clamp(frac, 0f, 1f);
        bool show = _frac > 0.002f;
        Visible = show;
        if (_frame != this && _frame != null) _frame.Visible = show;
        PushParams();
    }

    /// <summary>Settles the water flat (a respawn, a teleport).</summary>
    public void Reset()
    {
        _lean = Vector2.Zero; _leanVel = Vector2.Zero; _tiltVel = Vector2.Zero; _accel = Vector3.Zero; _havePrev = false;
        // level in the world from the first frame, not flat across a leaning tank
        _tilt = _frame != null && _frame.IsInsideTree() && UpSign != 0f ? SlopeOf(Vector3.Up, UpSign) : Vector2.Zero;
        PushParams();
    }

    public override void _Notification(int what)
    {
        // the rig hangs on the skeleton, not on this node: when this node is freed on its own, take the rig along (when the whole pack goes, the
        // skeleton frees the rig first and there is nothing left to do)
        if (what == NotificationPredelete && _rig != null && IsInstanceValid(_rig))
            _rig.QueueFree();
    }

    /// <summary>Which way along the axis is up in the world, +1 or -1 (0 while the tank has not yet stood near upright, e.g. before the first pose).</summary>
    private float UpSign
    {
        get
        {
            if (_upSign == 0f && _frame != null && _frame.IsInsideTree())
            {
                float dot = _frame.GlobalBasis.Y.Normalized().Dot(Vector3.Up);
                // decided once, standing: a somersault later must not flip the water to the other end of the tank
                if (Mathf.Abs(dot) > 0.5f)
                    _upSign = dot < 0f ? -1f : 1f;
            }
            return _upSign;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_body == null || !Visible)
            return;
        float dt = (float)delta;
        if (dt <= 0f)
            return;
        float up = UpSign;
        if (up == 0f)
            return; // not posed yet: the water stays as last pushed
        // the slosh lives in the WORLD: the surface's slope across the world's x / z chases level (or the lean a push asks for) on a spring, and
        // is turned into the tank's frame each tick. So the tank swaying under it (his breathing, a skid, a turn) leaves the water level, as
        // water is -- a spring run in the tank's own frame followed the tank and re-levelled after, which read as the water lurching whenever he moved
        Vector2 target = Vector2.Zero;
        if (Slosh)
        {
            // Mario's own body, not the tank: the pack's bone jitters with the animation and that noise is not a push. His POSITION, not his
            // Velocity field: that keeps reading a speed while a deck's ride or a wall holds him still (and the test level kicked it to 11 m/s with
            // him standing), and the eye only sees him move
            _host ??= FindHost();
            Vector3 gp = _host != null ? _host.GlobalPosition : _frame.GlobalPosition;
            if (!_havePrev) { _prevPos = gp; _prevVel = Vector3.Zero; _smoothVel = Vector3.Zero; _havePrev = true; }
            Vector3 v = (gp - _prevPos) / dt;
            _prevPos = gp;
            v.Y = 0f; // the push across the tank tips the surface; a jump or a landing would only press it flat
            if (v.Length() > 60f) v = _smoothVel; // a teleport, not a push
            _smoothVel = _smoothVel.Lerp(v, 0.35f);
            Vector3 a = (_smoothVel - _prevVel) / dt;
            _prevVel = _smoothVel;
            if (a.Length() > 40f) a = a.Normalized() * 40f;
            _accel = _accel.Lerp(a, 0.4f);
            if (_accel.Length() < 0.6f) _accel = Vector3.Zero; // standing still: numeric dust, not a push
            // the surface stands square to the pull of gravity minus the tank's own acceleration -- Mario runs off at 5 g, so the lean is capped
            // (the angle off level), where the eye reads it
            Vector3 nWorld = LimitLean((_accel * SloshAmount + new Vector3(0f, 9.8f, 0f)).Normalized(), SloshMaxDegrees);
            target = new Vector2(-nWorld.X / nWorld.Y, -nWorld.Z / nWorld.Y);   // the world slope: dy/dx, dy/dz
        }
        // a spring toward the lean: it overshoots and settles, which is the slosh
        float k = SloshSpring, c = SloshDamping;
        _leanVel += ((target - _lean) * k - _leanVel * c) * dt;
        _lean += _leanVel * dt;
        // the overshoot too stays within the cap
        float maxSlope = MathF.Tan(Mathf.DegToRad(Mathf.Clamp(SloshMaxDegrees, 0f, 85f)));
        if (_lean.Length() > maxSlope)
        {
            _lean = _lean.Normalized() * maxSlope;
            _leanVel *= 0.5f;
        }
        // into the tank's frame for the shader
        Vector3 nowWorld = new Vector3(-_lean.X, 1f, -_lean.Y).Normalized();
        _tilt = SlopeOf(nowWorld, up);
        _tiltVel = _leanVel; // only its size is read (the ripples grow while the water moves)
        LeanDegrees = Mathf.RadToDeg(MathF.Acos(Mathf.Clamp(nowWorld.Y, -1f, 1f)));
        LeanDirection = new Vector3(nowWorld.X, 0f, nowWorld.Z);
        PushParams();
    }

    /// <summary>For the drives: how far off level the surface stands this tick, in degrees, and which way its normal tips (world, horizontal, unnormalised),
    /// as the water itself reckons them; the push it is answering to and the velocity it read.</summary>
    public float LeanDegrees { get; private set; }
    public Vector3 LeanDirection { get; private set; }
    public Vector3 DebugAccel => _accel;
    public Vector3 DebugVelocity => _prevVel;

    /// <summary>A surface normal (world, pointing up) brought within <paramref name="maxDeg"/> of level.</summary>
    private static Vector3 LimitLean(Vector3 n, float maxDeg)
    {
        float maxRad = Mathf.DegToRad(Mathf.Clamp(maxDeg, 0f, 85f));
        if (n.Y >= MathF.Cos(maxRad))
            return n;
        var h = new Vector3(n.X, 0f, n.Z);
        if (h.LengthSquared() < 1e-10f)
            return Vector3.Up;
        return (Vector3.Up * MathF.Cos(maxRad) + h.Normalized() * MathF.Sin(maxRad)).Normalized();
    }

    /// <summary>The plane slope (tilt.x along local x, tilt.y along local z) whose surface stands square to the world normal <paramref name="nWorld"/>:
    /// y = level - (n.x x + n.z z) / n.y in the water's frame, whichever way the axis points. A tank on its head keeps the water from flipping.</summary>
    private Vector2 SlopeOf(Vector3 nWorld, float up)
    {
        Vector3 n = _frame.GlobalBasis.Orthonormalized().Inverse() * nWorld;
        // n.Y * up is how upright the tank is (1 = standing); past 72 degrees over the plane is no longer a surface
        if (n.Y * up < 0.3f) n = new Vector3(n.X, 0.3f * up, n.Z).Normalized();
        return new Vector2(-n.X / n.Y, -n.Z / n.Y);
    }



    private void PushParams()
    {
        if (_bodyMat == null)
            return;
        float half = _half;
        // the water stands on the end of the axis that is down in the world and rises from there (the sign is +1 until the tank has been seen
        // standing, so before the first pose the fill is drawn from the -Y end, and corrected on the first physics tick)
        float up = UpSign == 0f ? 1f : UpSign;
        float level = up * Mathf.Min(-half + 2f * half * _frac, half - 0.3f);
        // ripples grow a little while the water is moving
        float amp = RippleHeight * (1f + Mathf.Min(2.5f, _tiltVel.Length() * 0.6f));
        foreach (var m in new[] { _bodyMat, _surfMat })
        {
            m.SetShaderParameter("radius", _radius);
            m.SetShaderParameter("half_len", half);
            m.SetShaderParameter("up_sign", up);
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
            m.SetShaderParameter("shine", Shine);
            m.SetShaderParameter("has_profile", _profile != null);
            // the disc stops a little short of the glass so a flat-sided ring never pokes through between the shell's vertices
            m.SetShaderParameter("profile_inset", WallInset + 0.5f);
        }
    }
}
