using Godot;
using System.Collections.Generic;

/// <summary>
/// SMS pass 276: a CHARACTER lit the stylised ("Nintendo") way under Godot's sun -- for PeteyFightLights (Jaysonn: "mario has a lot of shadows
/// casting on himself and looks odd ... Do the Nintendo way with the shade check"). The world's sun paints its shadow map on everything in its
/// cull mask; a character that RECEIVES it gets his own cap, nose and arms stair-stepped across his face. Stylised games (Odyssey, Zelda, Splatoon)
/// split the two jobs: the character CASTS a real shadow onto the world but never receives the map on his own body, and whether he stands in the
/// shade is decided ONCE per character and applied to the whole of him. Here, when the actor appears:
///   1. his meshes move to their own visual layer (ActorLayer, layer 2) and the world sun's cull mask drops that layer: the sun neither lights nor
///      shadows him any more;
///   2. a second DirectionalLight3D (CharacterSun, under this node) lights that layer only, from the world sun's direction, with no shadow map, no
///      fog, no GI: his light. The Environment's ambient and bounce still reach him, so in the shade he is lit as the floor round him is;
///   3. for every mesh of his a SHADOW-ONLY proxy (the same mesh, skin and skeleton, cast_shadow Shadows Only, on the world layer) is added as its
///      child, so the world sun still draws his shadow on the floor, following his pose and his hands' swaps;
///   4. a probe: a ray from his chest toward the sun against a collider built from the room's roof (and the blocks round the top; ShadeBatches),
///      on a spare physics layer (ProbeLayer, 32) nothing else looks at. A hit = the shade: CharacterSun's energy fades (FadeSeconds) from
///      SunEnergy to SunEnergy x ShadeEnergy -- the direct light goes, the ambient stays -- and back as he walks into the pool.
/// Nothing in Player.tscn changes; the other levels light him as before. Enabled off = the plain Godot way (for A/B in play). Readouts for the
/// drives: Ready, InShade, Shade, LightEnergyNow, ProxyMeshes, ProbeTriangles.
/// </summary>
[GlobalClass]
public partial class SmsCharacterLight : Node3D
{
    [ExportGroup("Who")]
    /// <summary>Off = nothing happens: the actor is lit and shadowed by the world sun like any mesh.</summary>
    [Export] public bool Enabled = true;
    /// <summary>The character (found when it spawns; polled until then).</summary>
    [Export] public NodePath Actor = "../PlayerSpawner/Mario";
    /// <summary>The world's sun whose direction the character light copies and whose cull mask drops the actor's layer.</summary>
    [Export] public NodePath WorldSun = "../DirectionalLight3D";

    [ExportGroup("The light on him")]
    /// <summary>The visual layer his meshes move to (the character light's only layer; the world sun's mask loses it). Keep it within the camera's cull mask (layers 1-20).</summary>
    [Export(PropertyHint.Layers3DRender)] public uint ActorLayer = 1u << 1;
    /// <summary>His direct light in the sun; below 0 = the world sun's energy.</summary>
    [Export] public float SunEnergy = -1f;
    /// <summary>His direct light in the shade, as a fraction of SunEnergy (the ambient is untouched). Odyssey keeps its hero readable in shade: not 0. 276b shipped 0.4; Jaysonn: "too shadowy" -- 0.7.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float ShadeEnergy = 0.7f;
    /// <summary>The fade between sun and shade (games never pop it).</summary>
    [Export(PropertyHint.Range, "0,2,0.01")] public float FadeSeconds = 0.25f;
    /// <summary>His shadow on the world, by shadow-only proxies of his meshes.</summary>
    [Export] public bool CastsShadow = true;

    [ExportGroup("The shade probe")]
    /// <summary>The node whose MeshInstance3D children named in ShadeBatches make the probe's collider (the room's roof with its hole).</summary>
    [Export] public NodePath ShadeSource = "../PeteyArena/Map/Skeleton3D";
    /// <summary>Comma-separated mesh names copied into the collider: the roof (batch 8) and the blocks round the top (batch 1). The walls are left out: a near-vertical sun casts them onto themselves, and Mario's wall rays look at every layer.</summary>
    [Export] public string ShadeBatches = "batch 8,batch 1";
    /// <summary>The collider's physics layer: one nothing in the game queries (32).</summary>
    [Export(PropertyHint.Layers3DPhysics)] public uint ProbeLayer = 1u << 31;
    /// <summary>The ray starts this far over the actor's origin (his chest).</summary>
    [Export] public float ProbeHeightMeters = 1.0f;
    /// <summary>The ray's reach toward the sun (the roof is 60 m up).</summary>
    [Export] public float ProbeLengthMeters = 300f;
    [Export] public bool DebugPrint;

    public bool Ready { get; private set; }
    public bool InShade { get; private set; }
    /// <summary>0 = in the sun, 1 = in the shade, faded.</summary>
    public float Shade { get; private set; }
    public float LightEnergyNow => _light != null ? _light.LightEnergy : 0f;
    public int ProxyMeshes { get; private set; }
    public int ProbeTriangles { get; private set; }
    public int ActorMeshes { get; private set; }

    private Node3D _actor;
    private DirectionalLight3D _sun;
    private DirectionalLight3D _light;
    private StaticBody3D _probeBody;
    private PhysicsRayQueryParameters3D _ray;
    private readonly List<MeshInstance3D> _proxies = new();

    public override void _Ready()
    {
        if (Engine.IsEditorHint()) return;
        _sun = GetNodeOrNull<DirectionalLight3D>(WorldSun);
        if (_sun == null) GD.PushWarning($"[SMS 276] {GetPath()}: no DirectionalLight3D at {WorldSun}");
        SetPhysicsProcess(true);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!Enabled || _sun == null) return;
        if (!Ready)
        {
            _actor = GetNodeOrNull<Node3D>(Actor);
            if (_actor == null) return;              // the spawner has not placed him yet
            Setup();
            return;
        }
        if (!IsInstanceValid(_actor)) { Ready = false; return; }
        // the light follows the sun's direction and colour (Jaysonn may turn the sun in play; 280: SmsDayLight turns it and recolours it by the hour)
        _light.GlobalBasis = _sun.GlobalBasis;
        _light.LightColor = _sun.LightColor;
        // the probe: a ray from his chest toward the sun (the light's +Z: it shines along -Z), against the roof's collider alone
        Vector3 toSun = _sun.GlobalBasis.Z;
        _ray.From = _actor.GlobalPosition + Vector3.Up * ProbeHeightMeters;
        _ray.To = _ray.From + toSun * ProbeLengthMeters;
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(_ray);
        InShade = hit.Count > 0;
        float target = InShade ? 1f : 0f;
        Shade = FadeSeconds <= 0f ? target : Mathf.MoveToward(Shade, target, (float)delta / FadeSeconds);
        float full = SunEnergy < 0f ? _sun.LightEnergy : SunEnergy;
        _light.LightEnergy = Mathf.Lerp(full, full * ShadeEnergy, Shade);
    }

    private void Setup()
    {
        // 1. his meshes leave the sun's layer
        ActorMeshes = 0;
        var meshes = new List<MeshInstance3D>();
        foreach (Node n in _actor.FindChildren("*", "MeshInstance3D", true, false))
            if (n is MeshInstance3D mi && mi.Mesh != null) meshes.Add(mi);
        foreach (MeshInstance3D mi in meshes)
        {
            SmsLightTwin.SetLayers(mi, ActorLayer);     // 282: hidden for the instant of the change -- an omni / spot light that had paired him on layer 1 (the casino's sweeps) would otherwise keep a stale pair and crash the room's teardown (SmsLightTwin.SetLayers says why)
            ActorMeshes++;
        }
        SmsLightTwin.SetCullMask(_sun, _sun.LightCullMask & ~ActorLayer);

        // 2. his own sun: the same direction, no shadow map, no fog, no GI
        _light = new DirectionalLight3D
        {
            Name = "CharacterSun",
            LightCullMask = ActorLayer,
            ShadowEnabled = false,
            LightVolumetricFogEnergy = 0f,
            LightBakeMode = Light3D.BakeMode.Disabled,
            LightEnergy = SunEnergy < 0f ? _sun.LightEnergy : SunEnergy,
            LightColor = _sun.LightColor,
            LightSpecular = _sun.LightSpecular,
        };
        AddChild(_light);
        _light.GlobalBasis = _sun.GlobalBasis;

        // 3. shadow-only proxies, children of his meshes (they follow their transform and their visibility: the hands swap)
        ProxyMeshes = 0;
        if (CastsShadow)
        {
            foreach (MeshInstance3D mi in meshes)
            {
                if (mi.CastShadow == GeometryInstance3D.ShadowCastingSetting.Off) continue;   // his effect trails cast nothing, as before
                var p = new MeshInstance3D
                {
                    Name = mi.Name + "_shadow",
                    Mesh = mi.Mesh,
                    Skin = mi.Skin,
                    CastShadow = GeometryInstance3D.ShadowCastingSetting.ShadowsOnly,
                    Layers = ~ActorLayer & 0xFFFFFu,     // the world's layers: the world sun's shadow pass sees it, the character light does not
                    GIMode = GeometryInstance3D.GIModeEnum.Disabled,
                };
                mi.AddChild(p);
                p.Transform = Transform3D.Identity;
                if (mi.Skin != null && !mi.Skeleton.IsEmpty)
                {
                    var skel = mi.GetNodeOrNull<Skeleton3D>(mi.Skeleton);
                    if (skel != null) p.Skeleton = p.GetPathTo(skel);
                }
                _proxies.Add(p);
                ProxyMeshes++;
            }
        }

        // 4. the probe's collider: the roof's triangles in world space, on the spare layer
        ProbeTriangles = 0;
        var faces = new List<Vector3>();
        var src = GetNodeOrNull<Node>(ShadeSource);
        if (src != null)
        {
            foreach (string raw in ShadeBatches.Split(','))
            {
                string nm = raw.Trim();
                if (nm.Length == 0) continue;
                var mi = src.GetNodeOrNull<MeshInstance3D>(nm);
                if (mi == null || mi.Mesh == null) { GD.PushWarning($"[SMS 276] {GetPath()}: no mesh '{nm}' under {ShadeSource}"); continue; }
                Transform3D xf = mi.GlobalTransform;
                Vector3[] tri = mi.Mesh.GetFaces();
                for (int i = 0; i < tri.Length; i++) faces.Add(xf * tri[i]);
            }
        }
        else GD.PushWarning($"[SMS 276] {GetPath()}: no node at {ShadeSource} -- the probe has nothing to hit, he is always in the sun");
        ProbeTriangles = faces.Count / 3;
        _probeBody = new StaticBody3D { Name = "ShadeProbeCollider", CollisionLayer = ProbeLayer, CollisionMask = 0 };
        var shape = new CollisionShape3D { Shape = new ConcavePolygonShape3D { Data = faces.ToArray() } };
        _probeBody.AddChild(shape);
        AddChild(_probeBody);
        _probeBody.GlobalTransform = Transform3D.Identity;
        _ray = new PhysicsRayQueryParameters3D { CollisionMask = ProbeLayer, CollideWithAreas = false, CollideWithBodies = true };

        Ready = true;
        if (DebugPrint)
            GD.Print($"[SMS 276] {GetPath()}: {_actor.Name} lit the stylised way -- {ActorMeshes} meshes on layer {ActorLayer}, {ProxyMeshes} shadow proxies, the probe's collider {ProbeTriangles} triangles on layer {ProbeLayer}, the sun's mask now {_sun.LightCullMask}");
    }
}
