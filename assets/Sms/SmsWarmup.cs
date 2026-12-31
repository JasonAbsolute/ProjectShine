using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 267 -- the SHADER WARM-UP at boot. The demo froze for a second or two the first time each effect appeared (Mario hurt: 1.4 s; a hit on
/// King Boo's rematch: 1.9 s; the hot-spring bubbles; measured on Jaysonn's PC with an empty shader cache, tools/.../stall267/stalldrive267.gd):
/// Godot compiles a shader the first time a material using it is created and drawn, synchronously, and on Windows (Vulkan) a cold compile of an
/// effect's particle shaders and materials costs hundreds of milliseconds each -- on a fresh machine (the demo laptop's first run) every effect's
/// first appearance is a freeze. The game's own answer to this class of thing is the loading screen: everything is in memory before play.
/// This autoload does that for the effects: on the first frames of the game, under a black cover (the Player Select loads beneath it), it loads
/// every effect scene in <see cref="SceneDirs"/> + <see cref="ExtraScenes"/> and every .gdshader under <see cref="ShaderDirs"/>, instantiates
/// them into a small off-screen viewport (a Camera3D looking at them; the canvas ones under the cover), starts their particles, DRAWS them for
/// <see cref="DrawFrames"/> frames -- the compiles happen then -- and frees the instances. The PackedScenes and Shaders are KEPT referenced for
/// the run (<see cref="_keep"/>), so the compiled shaders stay resident: a later HitBurst, bubble or Bomb Boo burst finds its shader ready. The
/// Master bus is muted meanwhile (an effect's sound in its _Ready). With the shader cache warm (every run after the first on a machine) the whole
/// thing takes well under a second. Knobs: Enabled, DrawFrames, CoverFadeSeconds, the lists, SkipScenes (a scene that misbehaves out of a level),
/// DebugPrint. Readouts for the drives: Done, ScenesWarmed, CodeEffectsWarmed, ShadersWarmed, Skipped, Seconds, Report.
/// 348b: an effect built in code (no scene, its particle shaders in no file) is made once here as well -- the sand of Petey's cave (SmsCaveSandFx).
/// </summary>
public partial class SmsWarmup : Node
{
    public static SmsWarmup Instance { get; private set; }

    [Export] public bool Enabled = true;
    /// <summary>Frames the warm instances are drawn for (the first draw compiles; a second catches what the first frame queued).</summary>
    [Export(PropertyHint.Range, "1,10,1")] public int DrawFrames = 3;
    /// <summary>The black cover's fade once the warm-up is done (0 = a cut).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float CoverFadeSeconds = 0.3f;
    /// <summary>Directories whose .tscn files are all effect scenes: instantiated and drawn once.</summary>
    [Export] public string[] SceneDirs = { "res://assets/Sms/Fx", "res://assets/Sms/Enemy/Fx131", "res://assets/Sms/Gate/fx" };
    /// <summary>Effect scenes outside those directories.</summary>
    [Export] public string[] ExtraScenes = {
        "res://assets/Sms/Enemy/BossTelesa/OsenBubble.tscn",       // 232: the hot-spring bubbles ("loading bubbles")
        "res://assets/Sms/Enemy/BossTelesa/BtlsFubuki.tscn",       // 233: the casino fanfare's confetti
        "res://assets/Sms/Enemy/Bomb/BombExplosion.tscn",          // the Bomb Boo's and the Bob-omb's burst
        "res://assets/Sms/Enemy/Bomb/BombFuse.tscn",
        "res://assets/RedCoinSpawnPuff.tscn",
        "res://Font/HudElements/ShineGetPopup.tscn",               // the Shine get's letters (canvas)
        "res://Font/HudElements/GoTextPopup.tscn",
    };
    /// <summary>Scenes left out (an effect that cannot stand on its own outside a level).</summary>
    [Export] public string[] SkipScenes = Array.Empty<string>();
    /// <summary>Directories searched (recursively) for .gdshader files: each gets a material on a quad (spatial), a rect (canvas) or a particle
    /// system (particles) and is drawn once. Sky and fog shaders are left to their scenes.</summary>
    [Export] public string[] ShaderDirs = { "res://assets" };
    /// <summary>The word on the cover while the effects warm up (a cold machine's first boot takes several seconds of it).</summary>
    [Export] public string LoadingText = "Loading...";
    [Export] public bool DebugPrint = false;

    public const string BuildMarker = "SMS267_WARMUP_A";

    public bool Done { get; private set; }
    public int ScenesWarmed { get; private set; }
    public int CodeEffectsWarmed { get; private set; }
    public int ShadersWarmed { get; private set; }
    public int Skipped { get; private set; }
    public float Seconds { get; private set; }
    public string Report { get; private set; } = "";

    private readonly List<Resource> _keep = new();          // the PackedScenes and Shaders: alive for the run, their compiled shaders with them
    private readonly List<string> _skippedNames = new();
    private CanvasLayer _coverLayer; private ColorRect _cover;
    private SubViewport _vp; private Node3D _stage; private CanvasLayer _canvasStage;
    private int _state;        // 0 build on the first frame, 1.. drawing, then free, then the fade
    private int _framesLeft;
    private ulong _t0;
    private bool _wasMuted;

    public override void _Ready()
    {
        Instance = this;
        ProcessMode = ProcessModeEnum.Always;
        if (!Enabled || Engine.IsEditorHint() || DisplayServer.GetName() == "headless") { Done = true; return; }
        _t0 = Time.GetTicksMsec();
        // the cover first: the main scene's _Ready runs after the autoloads', under it
        _coverLayer = new CanvasLayer { Name = "SmsWarmupCover", Layer = 127 };
        _cover = new ColorRect { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore };
        _cover.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _coverLayer.AddChild(_cover);
        var label = new Label { Text = LoadingText, Modulate = new Color(1f, 1f, 1f, 0.85f), MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", 28);
        if (ResourceLoader.Exists("res://Font/Delfino.ttf")) label.AddThemeFontOverride("font", GD.Load<Font>("res://Font/Delfino.ttf"));
        label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomRight, Control.LayoutPresetMode.KeepSize, 36);
        label.GrowHorizontal = Control.GrowDirection.Begin; label.GrowVertical = Control.GrowDirection.Begin;
        _cover.AddChild(label);
        AddChild(_coverLayer);
        _wasMuted = AudioServer.IsBusMute(0);
        AudioServer.SetBusMute(0, true);
    }

    public override void _Process(double delta)
    {
        if (Done || !Enabled || Engine.IsEditorHint()) return;
        switch (_state)
        {
            case 0:
                Build();
                _framesLeft = DrawFrames;
                _state = 1;
                break;
            case 1:
            {
                ulong now = Time.GetTicksUsec();
                _frameMs.Add((now - _lastFrameStart) / 1000f);   // the frame just drawn (its compiles in it)
                _lastFrameStart = now;
                if (--_framesLeft > 0) break;
                Teardown();
                _state = 2;
                break;
            }
            case 2:
                Finish();
                break;
        }
    }

    // ---- the warm instances ------------------------------------------------------------------------------------------------------------------
    private float _buildMs;                                  // the loads and instantiations
    private float _loadMs, _instMs;                          // ... split: ResourceLoader's part, the scenes' Instantiate + _Ready part
    private readonly List<float> _frameMs = new();           // each draw frame's length

    private void Build()
    {
        ulong tb = Time.GetTicksMsec();
        BuildInner();
        _buildMs = Time.GetTicksMsec() - tb;
        _lastFrameStart = Time.GetTicksUsec();
    }
    private ulong _lastFrameStart;

    private void BuildInner()
    {
        // a small off-screen 3D viewport of its own: a camera at the origin, the effects spread in front of it
        _vp = new SubViewport { Name = "SmsWarmupViewport", Size = new Vector2I(256, 256), OwnWorld3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always, TransparentBg = false };
        AddChild(_vp);
        var cam = new Camera3D { Current = true, Fov = 70f, Near = 0.05f, Far = 200f };
        _vp.AddChild(cam);
        cam.GlobalPosition = Vector3.Zero;
        var light = new DirectionalLight3D(); _vp.AddChild(light); light.RotationDegrees = new Vector3(-50f, 30f, 0f);
        var env = new WorldEnvironment { Environment = new Godot.Environment { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = Colors.DarkSlateGray } };
        _vp.AddChild(env);
        _stage = new Node3D { Name = "Stage" }; _vp.AddChild(_stage);
        _canvasStage = new CanvasLayer { Name = "SmsWarmupCanvas", Layer = 126 };   // under the cover (127): drawn, unseen
        AddChild(_canvasStage);

        int slot = 0;
        Vector3 Place() { int i = slot++; return new Vector3((i % 8) - 3.5f, (i / 8 % 8) - 3.5f, -6f - (i / 64) * 0.5f); }

        var skip = new HashSet<string>(SkipScenes);
        var scenes = new List<string>();
        foreach (string dir in SceneDirs) foreach (string f in ListFiles(dir, ".tscn", false)) scenes.Add(f);
        foreach (string s in ExtraScenes) scenes.Add(s);
        foreach (string path in scenes)
        {
            if (skip.Contains(path) || skip.Contains(path.GetFile())) { _skippedNames.Add(path.GetFile() + " (SkipScenes)"); Skipped++; continue; }
            if (!ResourceLoader.Exists(path)) { if (DebugPrint) GD.Print($"[SMS warmup] not there: {path}"); continue; }
            try
            {
                ulong t1 = Time.GetTicksUsec();
                var ps = GD.Load<PackedScene>(path);
                ulong t2 = Time.GetTicksUsec(); _loadMs += (t2 - t1) / 1000f;
                if (ps == null) continue;
                _keep.Add(ps);
                var inst = ps.Instantiate();
                _instMs += (Time.GetTicksUsec() - t2) / 1000f;
                if (inst is Node3D n3)
                {
                    _stage.AddChild(inst);
                    n3.Position = Place();
                    if (inst is SmsFxBurst burst) burst.Play(n3.GlobalTransform);
                    StartParticles(inst);
                }
                else if (inst is CanvasItem ci)
                {
                    _canvasStage.AddChild(inst);
                    if (ci is Control c) c.Position = new Vector2(8, 8);
                    StartParticles(inst);
                }
                else { _stage.AddChild(inst); StartParticles(inst); }
                ScenesWarmed++;
            }
            catch (Exception ex) { _skippedNames.Add($"{path.GetFile()} ({ex.GetType().Name})"); Skipped++; }
        }

        // An effect built in code has no scene to instantiate, and its particle systems are in no shader file: one of each is made here, with
        // everything it can have in it. (348b: the sand of Petey's cave -- on a cold shader cache its first burst, as he rises, froze the game
        // for about a second.)
        try { if (SmsCaveSandFx.Sandy(_stage, Place(), 1.3f, 30) != null) CodeEffectsWarmed++; }
        catch (Exception ex) { _skippedNames.Add($"SmsCaveSandFx ({ex.GetType().Name})"); Skipped++; }
        // 350: his body slam's wave of sand (its ridge is drawn by CaveSandRing, its lumps and grains keep coming instead of bursting once),
        // the dark patch on the sand, and a goop ball
        try
        {
            Vector3 at = Place();
            if (SmsCaveSandFx.Ring(_stage, at, 0.3f, 0.9f, 2f, 0.2f, 0.4f) != null) CodeEffectsWarmed++;
            var blot = SmsCaveSandFx.Blot(_stage, 0.5f);
            if (blot != null) { blot.GlobalPosition = at; blot.Scale = Vector3.One * 0.5f; CodeEffectsWarmed++; }
            // (any texture will do for its skin: it is the material's kind -- a skin wrapped round the ball -- that has to be compiled)
            var ball = new MeshInstance3D { Mesh = SmsPeteyGoopBall.BallMesh(), MaterialOverride = SmsPeteyGoopBall.MakeMaterial(new GradientTexture2D { Width = 4, Height = 4 }, SmsCaveSandFx.Goop, SmsCaveSandFx.GoopPale) };
            _stage.AddChild(ball); ball.GlobalPosition = at; ball.Scale = Vector3.One * 0.2f;
            CodeEffectsWarmed++;
        }
        catch (Exception ex) { _skippedNames.Add($"the cave Petey's attacks ({ex.GetType().Name})"); Skipped++; }
        // 351: a rock of his dive (the cave's stone on a mesh built in code), the furrow a rolling one throws up, and one of his seeds
        try
        {
            Vector3 at = Place();
            var rock = new MeshInstance3D { Mesh = SmsPeteyRock.RockMesh(0), MaterialOverride = SmsPeteyRock.Stone() };
            _stage.AddChild(rock); rock.GlobalPosition = at; rock.Scale = Vector3.One * 0.2f;
            CodeEffectsWarmed++;
            if (SmsCaveSandFx.Trail(rock, 0.2f) != null) CodeEffectsWarmed++;
            Node3D seed = SmsPeteySeed.MakeSeed(0.2f);
            if (seed != null) { _stage.AddChild(seed); seed.GlobalPosition = at + Vector3.Right * 0.3f; CodeEffectsWarmed++; }
        }
        catch (Exception ex) { _skippedNames.Add($"the cave Petey's dive ({ex.GetType().Name})"); Skipped++; }
        // 352: his pit's whirl of sand (CaveSandWhirl on a disc that only darkens the floor, grains running in from its rim) and the sand
        // his spin throws up
        try
        {
            Vector3 at = Place();
            Node3D whirl = SmsCaveSandFx.Whirl(_stage);
            if (whirl != null) { SmsCaveSandFx.WhirlSet(whirl, at, 0.3f, 1f); CodeEffectsWarmed++; }
            var top = new Node3D { Name = "SpinDustWarm" };
            _stage.AddChild(top); top.GlobalPosition = at;
            Node3D dust = SmsCaveSandFx.SpinDust(top, 0.3f);
            if (dust != null) { SmsCaveSandFx.SpinDustOn(dust, true); CodeEffectsWarmed++; }
        }
        catch (Exception ex) { _skippedNames.Add($"the cave Petey's pit and spin ({ex.GetType().Name})"); Skipped++; }
        // 353: one of his cages (the cave's vine on a mesh built in code) with a length of its vine, and the mark of a sweep on the sand
        try
        {
            Vector3 at = Place();
            var cage = new MeshInstance3D { Mesh = SmsPeteyCage.CageMesh(), MaterialOverride = SmsPeteyCage.Vine() };
            _stage.AddChild(cage); cage.GlobalPosition = at; cage.Scale = Vector3.One * 0.1f;
            var vine = new MeshInstance3D { Mesh = SmsPeteyCage.VineMesh(), MaterialOverride = SmsPeteyCage.Vine() };
            _stage.AddChild(vine); vine.GlobalPosition = at + Vector3.Right * 0.3f; vine.Scale = Vector3.One * 0.3f;
            CodeEffectsWarmed++;
            MeshInstance3D mark = SmsCaveSandFx.SweepMark(_stage);
            if (mark != null) { SmsCaveSandFx.SweepMarkSet(mark, at, 0f, 0.4f, 0.05f, 0.25f, -115f, 50f, 1f); CodeEffectsWarmed++; }
        }
        catch (Exception ex) { _skippedNames.Add($"the cave Petey's cages ({ex.GetType().Name})"); Skipped++; }

        var quad = new QuadMesh { Size = new Vector2(0.6f, 0.6f) };
        foreach (string dir in ShaderDirs) foreach (string path in ListFiles(dir, ".gdshader", true))
        {
            try
            {
                ulong t1 = Time.GetTicksUsec();
                var sh = GD.Load<Shader>(path);
                _loadMs += (Time.GetTicksUsec() - t1) / 1000f;
                if (sh == null) continue;
                var mode = sh.GetMode();
                if (mode == Shader.Mode.Sky || mode == Shader.Mode.Fog) continue;
                _keep.Add(sh);
                var mat = new ShaderMaterial { Shader = sh };
                switch (mode)
                {
                    case Shader.Mode.Spatial:
                    {
                        var mi = new MeshInstance3D { Mesh = quad, MaterialOverride = mat };
                        _stage.AddChild(mi); mi.Position = Place();
                        break;
                    }
                    case Shader.Mode.CanvasItem:
                    {
                        var r = new ColorRect { Material = mat, Size = new Vector2(8, 8), Position = new Vector2(8, 8), MouseFilter = Control.MouseFilterEnum.Ignore };
                        _canvasStage.AddChild(r);
                        break;
                    }
                    case Shader.Mode.Particles:
                    {
                        var gp = new GpuParticles3D { ProcessMaterial = mat, DrawPass1 = quad, Amount = 8, Lifetime = 1.0, Emitting = true };
                        _stage.AddChild(gp); gp.Position = Place();
                        break;
                    }
                }
                ShadersWarmed++;
            }
            catch (Exception ex) { _skippedNames.Add($"{path.GetFile()} ({ex.GetType().Name})"); Skipped++; }
        }
        if (DebugPrint) GD.Print($"[SMS warmup] built: {ScenesWarmed} scenes, {ShadersWarmed} shaders, {Skipped} skipped, {_stage.GetChildCount()} on the stage, {_canvasStage.GetChildCount()} on the canvas");
    }

    private static void StartParticles(Node root)
    {
        foreach (Node n in root.FindChildren("*", "GPUParticles3D", true, false)) if (n is GpuParticles3D p) { p.Emitting = true; p.Restart(); }
        foreach (Node n in root.FindChildren("*", "GPUParticles2D", true, false)) if (n is GpuParticles2D p) { p.Emitting = true; p.Restart(); }
        foreach (Node n in root.FindChildren("*", "CPUParticles3D", true, false)) if (n is CpuParticles3D p) { p.Emitting = true; p.Restart(); }
    }

    /// <summary>The files with <paramref name="ext"/> under <paramref name="dir"/> (res://); an export's ".remap" names are read as their originals.</summary>
    private static List<string> ListFiles(string dir, string ext, bool recursive)
    {
        var found = new List<string>();
        using var d = DirAccess.Open(dir);
        if (d == null) return found;
        d.ListDirBegin();
        for (string f = d.GetNext(); f != ""; f = d.GetNext())
        {
            if (d.CurrentIsDir())
            {
                if (recursive && f != "." && f != "..") found.AddRange(ListFiles(dir.PathJoin(f), ext, true));
                continue;
            }
            string name = f.EndsWith(".remap") ? f[..^6] : f;
            if (name.EndsWith(ext)) found.Add(dir.PathJoin(name));
        }
        d.ListDirEnd();
        found.Sort(StringComparer.Ordinal);
        return found;
    }

    private void Teardown()
    {
        _vp?.QueueFree(); _vp = null; _stage = null;
        _canvasStage?.QueueFree(); _canvasStage = null;
        AudioServer.SetBusMute(0, _wasMuted);
        Seconds = (Time.GetTicksMsec() - _t0) / 1000f;
        var frames = new List<string>(); foreach (float f in _frameMs) frames.Add($"{f:F0}");
        Report = $"{ScenesWarmed} effect scenes and {ShadersWarmed} shaders drawn for {DrawFrames} frames in {Seconds:F2} s (load + instantiate {_buildMs:F0} ms: loads {_loadMs:F0}, Instantiate {_instMs:F0}; draw frames {string.Join(" / ", frames)} ms)" + (CodeEffectsWarmed > 0 ? $"; effects built in code: {CodeEffectsWarmed}" : "") + (Skipped > 0 ? $"; skipped {Skipped}: {string.Join(", ", _skippedNames)}" : "");
        GD.Print($"[SMS warmup] {Report}");
    }

    private void Finish()
    {
        Done = true;
        if (_coverLayer == null) return;
        if (CoverFadeSeconds <= 0f) { _coverLayer.QueueFree(); _coverLayer = null; return; }
        var layer = _coverLayer; _coverLayer = null;
        var tween = CreateTween();
        tween.TweenProperty(_cover, "color:a", 0f, CoverFadeSeconds);
        tween.TweenCallback(Callable.From(() => { if (IsInstanceValid(layer)) layer.QueueFree(); }));
    }
}
