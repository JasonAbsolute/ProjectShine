using Godot;
using System;

/// <summary>
/// SMS pass 338: KING BOO'S CROWN, LEFT BEHIND. (Jaysonn: "alright what is your opionon on the ending?" -- told that nothing in it is King Boo's
/// own, his crown gone with him in the casino boss's stock burst: "yes do all of that".) As the real one bursts his crown is NOT gone with him:
/// it is tossed up out of the flash where it sat on his head, tumbles down righting itself, comes down on the arena's stone and RINGS, bounces
/// (each bounce a quieter, higher ring), rocks on its rim like a dropped coin and stands still -- and the Shine comes OUT OF IT. It stays on the
/// stone after, his and no one else's.
/// It is a mesh of its own, CUT FROM HIS MODEL (<see cref="Make"/>): the crown is one surface of btelesa.glb's mesh, every vertex of it riding
/// the one joint jnt_crown, so the surface taken through that joint's bind pose is the crown by itself -- turned so that its own axis is +Y and
/// sat with its base at y = 0, at the size he is drawn. It wears a copy of his crown's own material, solid, and glows by that shader's own SHINE
/// (crown_glow x crown_glow_k: the sheen that slides over it in his attacks' tells) -- no halo quad (on his crown it "read as a bulb") and no
/// sparkles (Jaysonn: "not a fan of the crown sparkle effect").
/// Made AHEAD at the fight's start (King Boo's MakeCrownAhead) and drawn for three frames far under the arena, so its pipeline is compiled long
/// before the frame of his burst; <see cref="Leave"/> puts it where his crown is and lets it go. Its motion is its own small reckoning (no
/// physics body): a flight is a toss under gravity with the orientation eased from where it is to nearly upright; a landing is the frame its
/// low rim meets the stone. It runs through the Shine's stop-the-world (ProcessMode Always).
/// </summary>
public partial class SmsCrownDrop : Node3D
{
    public enum Stage { Parked, Air, Rock, Rest }
    /// <summary>For the drives: where it is in its fall; how many times it has landed and rung; whether it stands still, and how long after it
    /// was let go; the least its low rim was ever over the floor (never under it) and the most its middle was; whether it can be stood on now;
    /// whether the Shine has come out of it; how bright its shine is now; its size as cut (metres).</summary>
    public Stage Now { get; private set; } = Stage.Parked;
    public int Landings { get; private set; }
    public int Rings { get; private set; }
    public int RingsHeard { get; private set; }
    public float CutScale { get; private set; } = 1f;
    public bool Out => Now != Stage.Parked;
    public bool Settled => Now == Stage.Rest;
    public float SettledAfter { get; private set; } = -1f;
    public float LowestClear { get; private set; } = 999f;
    public float HighestOverFloor { get; private set; }
    public bool SolidNow => _shape != null && !_shape.Disabled;
    public bool GaveShine { get; private set; }
    public float ShineNow => _shineK;
    public float Height { get; private set; } = 1.8f;
    public float BaseRadius { get; private set; } = 1f;
    public float Widest { get; private set; } = 1.54f;
    public float FloorY { get; private set; }
    public Vector3 LandSpot { get; private set; }
    public float TiltDeg => Mathf.RadToDeg(GlobalTransform.Basis.Y.Normalized().AngleTo(Vector3.Up));
    /// <summary>The middle of it (half its height up its own axis): where the Shine's star comes out.</summary>
    public Vector3 Middle => GlobalPosition + GlobalTransform.Basis.Y.Normalized() * (Height * 0.5f);

    // ---- how it falls (King Boo's knobs, "The end (338)", copied in by its maker)
    public float Gravity = 16f, Toss = 5f, Bounce = 0.42f, MinBounce = 1.2f, FirstTiltDeg = 16f, RockSeconds = 0.9f, RockHz = 3.2f;
    public int Bounces = 2;
    public string RingSe = "CROWN_RING"; public float RingDb = 0f, RingPitch = 0.62f, RingStepDb = 5f, RingPitchStep = 0.14f;
    public float LandShake = 0.35f;
    public Color ShineColor = new(1f, 0.9f, 0.55f);
    public float AirShine = 1.1f, WaitShine = 0.45f, RestShine = 0.12f;
    public bool Solid = true;
    public Node3D Mario;

    private MeshInstance3D _mesh; private ShaderMaterial _mat; private CollisionShape3D _shape;
    private float _t, _shineK, _gaveT = -1f;
    private int _parkFrames;
    private Vector3 _p; private Quaternion _q = Quaternion.Identity, _qFrom = Quaternion.Identity, _qTo = Quaternion.Identity;
    private float _y0, _vy0, _airT, _airLen, _landY, _yaw, _tilt, _tiltDir, _spins;
    private Vector2 _xzFrom, _xzTo;
    private int _bounce; private float _rockT, _rockA;

    /// <summary>The joint's space to the crown's own: its axis (the joint's +X) stood up as +Y. And back.</summary>
    private static Vector3 Stand(Vector3 v) => new(-v.Y, v.X, v.Z);
    private static readonly Basis Lie = new(new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f));

    /// <summary>The crown cut from his model: `surface` of `source` (his mesh), every vertex of which must ride `bone` alone, taken through that
    /// joint's bind pose into the joint's own space, stood up (+Y its axis), scaled to `scale` (the model's units to metres, as he is drawn) and
    /// sat with its base at y = 0. `material`: a copy of his crown's. `floorLayer`: the collision layer it is solid on once it rests (the
    /// arena floor's own). Null where the model is not as expected -- no crown is left then, and his death is as it was.</summary>
    public static SmsCrownDrop Make(Node parent, MeshInstance3D source, int surface, string bone, float scale, ShaderMaterial material, uint floorLayer)
    {
        if (parent == null || source?.Mesh == null || source.Skin == null || surface < 0 || surface >= source.Mesh.GetSurfaceCount() || scale <= 0f) return null;
        int bind = -1;
        for (int i = 0; i < source.Skin.GetBindCount(); i++) if (source.Skin.GetBindName(i) == bone) { bind = i; break; }
        if (bind < 0) return null;
        Transform3D pose = source.Skin.GetBindPose(bind);
        var arrays = source.Mesh.SurfaceGetArrays(surface);
        if (arrays[(int)Mesh.ArrayType.Vertex].VariantType == Variant.Type.Nil || arrays[(int)Mesh.ArrayType.Index].VariantType == Variant.Type.Nil) return null;
        Vector3[] verts = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        // every vertex on the crown's joint alone: else it is not a thing that can be taken off him whole
        if (arrays[(int)Mesh.ArrayType.Bones].VariantType != Variant.Type.Nil && arrays[(int)Mesh.ArrayType.Weights].VariantType != Variant.Type.Nil && verts.Length > 0)
        {
            int[] bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array(); float[] weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
            int per = bones.Length / verts.Length;
            for (int v = 0; v < verts.Length; v++)
            {
                float own = 0f;
                for (int k = 0; k < per; k++) if (bones[v * per + k] == bind) own += weights[v * per + k];
                if (own < 0.98f) return null;
            }
        }
        var outVerts = new Vector3[verts.Length];
        float lo = float.MaxValue, hi = float.MinValue;
        for (int i = 0; i < verts.Length; i++) { Vector3 p = Stand(pose * verts[i]) * scale; outVerts[i] = p; lo = Mathf.Min(lo, p.Y); hi = Mathf.Max(hi, p.Y); }
        float height = hi - lo, widest = 0f, baseSum = 0f; int baseN = 0;
        for (int i = 0; i < outVerts.Length; i++)
        {
            outVerts[i].Y -= lo;
            float r = new Vector2(outVerts[i].X, outVerts[i].Z).Length();
            widest = Mathf.Max(widest, r);
            if (outVerts[i].Y < 0.1f * height) { baseSum += r; baseN++; }
        }
        var cut = new Godot.Collections.Array(); cut.Resize((int)Mesh.ArrayType.Max);
        cut[(int)Mesh.ArrayType.Vertex] = outVerts;
        Basis turn = pose.Basis.Orthonormalized();
        if (arrays[(int)Mesh.ArrayType.Normal].VariantType != Variant.Type.Nil)
        {
            Vector3[] n = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array(); var o = new Vector3[n.Length];
            for (int i = 0; i < n.Length; i++) o[i] = Stand(turn * n[i]).Normalized();
            cut[(int)Mesh.ArrayType.Normal] = o;
        }
        if (arrays[(int)Mesh.ArrayType.Tangent].VariantType != Variant.Type.Nil)
        {
            float[] tg = arrays[(int)Mesh.ArrayType.Tangent].AsFloat32Array(); var o = new float[tg.Length];
            for (int i = 0; i + 3 < tg.Length; i += 4) { Vector3 v = Stand(turn * new Vector3(tg[i], tg[i + 1], tg[i + 2])).Normalized(); o[i] = v.X; o[i + 1] = v.Y; o[i + 2] = v.Z; o[i + 3] = tg[i + 3]; }
            cut[(int)Mesh.ArrayType.Tangent] = o;
        }
        foreach (var keep in new[] { Mesh.ArrayType.Color, Mesh.ArrayType.TexUV, Mesh.ArrayType.TexUV2, Mesh.ArrayType.Index })
            if (arrays[(int)keep].VariantType != Variant.Type.Nil) cut[(int)keep] = arrays[(int)keep];
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, cut);
        // (`lo`: how far along its axis from the joint its base lies -- a little under the joint, as cut: the node is put that far along it, OnHead)
        var crown = new SmsCrownDrop { Name = "KingBooCrown", ProcessMode = ProcessModeEnum.Always, Height = height, Widest = widest, BaseRadius = baseN > 0 ? baseSum / baseN : widest * 0.65f, CutScale = scale, _baseOverJoint = lo, _mat = material };
        crown._mesh = new MeshInstance3D { Name = "Crown", Mesh = mesh, MaterialOverride = material, CastShadow = source.CastShadow };
        crown.AddChild(crown._mesh);
        // solid once it rests: a short drum about its base, on the floor's own layer, off until then
        var body = new StaticBody3D { Name = "CrownBody", CollisionLayer = floorLayer == 0 ? 1u : floorLayer, CollisionMask = 0 };
        float solidH = height * 0.88f;
        crown._shape = new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = Mathf.Lerp(crown.BaseRadius, widest, 0.45f), Height = solidH }, Position = new Vector3(0f, solidH * 0.5f, 0f), Disabled = true };
        body.AddChild(crown._shape); crown.AddChild(body);
        parent.AddChild(crown);
        return crown;
    }

    /// <summary>Parked till his burst: drawn for three frames far under the arena (its pipeline compiled now, not on the frame it is let go),
    /// then hidden.</summary>
    public void Park(Vector3 under)
    {
        Now = Stage.Parked; GlobalTransform = new Transform3D(Basis.Identity, under);
        Visible = true; _parkFrames = 3;
        SetShine(WaitShine);
    }
    /// <summary>Where his crown is: the crown's joint in the world (the skeleton's transform x the joint's pose -- his size in it) gives this
    /// node's place, turned as the joint is, its base where the joint's crown's base is.</summary>
    private Transform3D OnHead(Transform3D joint)
    {
        Basis b = joint.Basis.Orthonormalized() * Lie;
        // (the cut sat the base at y = 0: the base lies where the mesh's lowest point was along the joint's axis -- measured from the joint)
        return new Transform3D(b, joint.Origin + b.Y * _baseOverJoint);
    }
    private float _baseOverJoint;
    /// <summary>For the drives: where this node would be put for a crown's joint so placed (what Leave begins from).</summary>
    public Transform3D PlaceFor(Transform3D joint) => OnHead(joint);

    /// <summary>LET GO: put where his crown is now (`joint`: the crown's joint in the world), tossed up, to come down on the stone at `landAt`
    /// (the floor there at `floorY`).</summary>
    public void Leave(Transform3D joint, Vector3 landAt, float floorY)
    {
        Transform3D at = OnHead(joint);
        FloorY = floorY; LandSpot = new Vector3(landAt.X, floorY, landAt.Z);
        _p = at.Origin; _q = at.Basis.GetRotationQuaternion();
        // (his tumble can end with his head down: a crown that would begin in the stone is lifted clear of it)
        float clear = RimClear(_p, _q);
        if (clear < 0.4f) _p.Y += 0.4f - clear;
        Landings = 0; Rings = 0; _bounce = 0; _t = 0f; SettledAfter = -1f; LowestClear = 999f; HighestOverFloor = 0f; GaveShine = false; _gaveT = -1f;
        _xzFrom = new Vector2(_p.X, _p.Z); _xzTo = new Vector2(landAt.X, landAt.Z);
        Vector3 fwd = at.Basis.Z; fwd.Y = 0f;
        _yaw = fwd.LengthSquared() > 1e-4f ? MathF.Atan2(fwd.X, fwd.Z) : 0f;
        _tiltDir = (float)(GD.Randf() * Math.Tau);
        Visible = true; _parkFrames = 0; Now = Stage.Air;
        if (_shape != null) _shape.Disabled = true;
        BeginFlight(Mathf.Max(0f, Toss), Mathf.DegToRad(Mathf.Clamp(FirstTiltDeg, 0f, 35f)), Mathf.DegToRad(140f), 1f);
        Apply();
    }
    /// <summary>A flight: up at `vy` from where it is, to come down `tilt` off level (its low rim on the stone), turned `yawTurn` further round,
    /// spinning `spins` whole turns about its own axis on the way.</summary>
    private void BeginFlight(float vy, float tilt, float yawTurn, float spins)
    {
        float g = Mathf.Max(1f, Gravity);
        _vy0 = vy; _y0 = _p.Y; _airT = 0f; _qFrom = _q; _spins = spins;
        _tilt = tilt; _yaw += yawTurn;
        _landY = FloorY + BaseRadius * MathF.Sin(MathF.Abs(tilt));
        float h = Mathf.Max(0f, _y0 - _landY);
        _airLen = Mathf.Max(0.05f, (vy + MathF.Sqrt(vy * vy + 2f * g * h)) / g);
        _qTo = Tilted(_tilt, _tiltDir, _yaw);
    }
    /// <summary>Upright and turned `yaw`, then tipped `tilt` about the level line that points `dir` round.</summary>
    private static Quaternion Tilted(float tilt, float dir, float yaw)
    {
        var axis = new Vector3(MathF.Sin(dir), 0f, MathF.Cos(dir));
        return (new Quaternion(axis, tilt) * new Quaternion(Vector3.Up, yaw)).Normalized();
    }

    public override void _Process(double delta)
    {
        if (Now == Stage.Parked) { if (_parkFrames > 0 && --_parkFrames == 0) Visible = false; return; }
        float dt = (float)delta; _t += dt;
        switch (Now)
        {
            case Stage.Air: AirTick(dt); break;
            case Stage.Rock: RockTick(dt); break;
            case Stage.Rest: RestTick(dt); break;
        }
        Apply();
    }
    private void AirTick(float dt)
    {
        _airT += dt;
        float g = Mathf.Max(1f, Gravity), t = Mathf.Min(_airT, _airLen), u = t / _airLen;
        _p.Y = _y0 + _vy0 * t - 0.5f * g * t * t;
        if (_bounce == 0 && Landings == 0) { Vector2 xz = _xzFrom.Lerp(_xzTo, Mathf.SmoothStep(0f, 1f, u)); _p.X = xz.X; _p.Z = xz.Y; }
        _q = (_qFrom.Slerp(_qTo, u) * new Quaternion(Vector3.Up, _spins * MathF.Tau * (1f - u))).Normalized();
        SetShine(AirShine);
        if (_airT < _airLen) return;
        // it comes down: its low rim on the stone -- the ring, quieter and higher with every bounce
        _p.Y = _landY; _q = _qTo;
        float speed = MathF.Abs(_vy0 - g * _airLen);
        int n = Landings; Landings++;
        Ring(RingDb - RingStepDb * n, RingPitch * (1f + RingPitchStep * n));
        if (n == 0)
        {
            if (LandShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, LandShake);
            var fx = GetParent();
            if (fx != null) SmsSmashFx.Smoke(fx, new Vector3(_p.X, FloorY + 0.3f, _p.Z), Widest * 0.9f, 10, new Color(0.75f, 0.7f, 0.68f, 0.6f));
        }
        float up = speed * Mathf.Clamp(Bounce, 0f, 0.9f);
        if (_bounce < Bounces && up >= MinBounce)
        {
            // up again, to come down rocked over the other way and a little less
            _bounce++; _tiltDir += Mathf.DegToRad(160f);
            BeginFlight(up, _tilt * 0.55f, Mathf.DegToRad(18f), 0f);
        }
        else { Now = Stage.Rock; _rockT = 0f; _rockA = _tilt; }
    }
    /// <summary>The settle: it rocks on its rim as a dropped coin does -- the tilt dying away, the line it rocks about running round -- and stands.</summary>
    private void RockTick(float dt)
    {
        _rockT += dt;
        float len = Mathf.Max(0.05f, RockSeconds), k = Mathf.Clamp(_rockT / len, 0f, 1f);
        float a = _rockA * MathF.Exp(-4.5f * k) * MathF.Cos(MathF.Tau * RockHz * _rockT) * (1f - Mathf.SmoothStep(0.8f, 1f, k));
        _q = Tilted(a, _tiltDir + Mathf.DegToRad(250f) * _rockT, _yaw);
        _p.Y = FloorY + BaseRadius * MathF.Sin(MathF.Abs(a));
        SetShine(Mathf.Lerp(AirShine, WaitShine, k));
        if (k < 1f) return;
        Now = Stage.Rest; _q = Tilted(0f, 0f, _yaw); _p.Y = FloorY; SettledAfter = _t;
    }
    /// <summary>At rest: it shines softly, waiting; the Shine out of it, it flares and dies down to a glint; solid once Mario is clear of it.</summary>
    private void RestTick(float dt)
    {
        if (_gaveT < 0f) SetShine(WaitShine * (1f + 0.35f * MathF.Sin(_t * MathF.Tau * 0.8f)));
        else
        {
            _gaveT += dt;
            SetShine(_gaveT < 0.35f ? Mathf.Lerp(WaitShine, 1.8f, _gaveT / 0.35f) : Mathf.Lerp(1.8f, RestShine, Mathf.SmoothStep(0f, 1f, (_gaveT - 0.35f) / 3f)));
        }
        if (!Solid || _shape == null || !_shape.Disabled) return;
        if (Mario != null && IsInstanceValid(Mario))
        {
            Vector3 m = Mario.GlobalPosition;
            bool clear = new Vector2(m.X - _p.X, m.Z - _p.Z).Length() > Widest + 0.9f || m.Y > _p.Y + Height + 0.3f;
            if (!clear) return;
        }
        _shape.Disabled = false;
    }
    /// <summary>The Shine comes out of it now (King Boo's SpawnShine).</summary>
    public void GiveShine() { if (GaveShine) return; GaveShine = true; _gaveT = 0f; }

    /// <summary>How far its lowest point is over the floor, placed and turned so: its base's rim and its tips' ring, eight points of each.</summary>
    private float RimClear(Vector3 p, Quaternion q)
    {
        var b = new Basis(q); float low = float.MaxValue;
        for (int i = 0; i < 8; i++)
        {
            float a = i * MathF.Tau / 8f; var round = new Vector3(MathF.Cos(a), 0f, MathF.Sin(a));
            low = Mathf.Min(low, (p + b * (round * BaseRadius)).Y);
            low = Mathf.Min(low, (p + b * (round * Widest + Vector3.Up * Height)).Y);
        }
        return low - FloorY;
    }
    private void Apply()
    {
        GlobalTransform = new Transform3D(new Basis(_q), _p);
        float clear = RimClear(_p, _q);
        if (clear < LowestClear) LowestClear = clear;
        HighestOverFloor = Mathf.Max(HighestOverFloor, _p.Y + Height * 0.5f - FloorY);
    }
    private void SetShine(float k)
    {
        _shineK = k;
        if (_mat == null) return;
        _mat.SetShaderParameter("crown_glow", new Vector3(ShineColor.R, ShineColor.G, ShineColor.B));
        _mat.SetShaderParameter("crown_glow_k", Mathf.Clamp(k, 0f, 2f));
    }
    /// <summary>Its ring, heard all over the arena at its own level (the plain player of a set piece: an actor's sound fades with its distance
    /// from the camera, and this one is the ending's own beat). The demo mode still silences it.</summary>
    private void Ring(float db, float pitch)
    {
        Rings++;
        if (string.IsNullOrEmpty(RingSe) || SmsActorSound.Muted(RingSe)) return;
        var stream = SmsActorSound.Stream(RingSe); if (stream == null) return;
        var p = new AudioStreamPlayer { Name = "CrownRing", Stream = stream, Bus = SmsActorSound.SfxBus, VolumeDb = SmsActorSound.MasterDb + SmsActorSound.LevelDb(RingSe) + db, PitchScale = Mathf.Clamp(pitch, 0.2f, 3f) };
        AddChild(p); p.Finished += p.QueueFree; p.Play();
        RingsHeard++;
    }
}
