using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS pass 313: THE ULTIMATE (Jaysonn: "an desperatio attack in the final phase would be very cool as a all three cordinated attack ... an ultimate attack
/// for the final phase. that happens rarely but is triggered before the final hit if it hasent happened yet"; then, of the three concepts put to him, "can you
/// make all three?"). In the final phase the real King Boo and both fakes do ONE BIG ATTACK TOGETHER. <see cref="SmsKingBooRematch"/> decides WHEN (its
/// knobs: UltimateOn, UltimateKind, UltimateFromHp, UltimateChance, UltimateForceAtHp, UltimatesPerFight, UltimateTest) and makes one of these; this node
/// runs it, in play -- the world is not frozen, Mario dodges -- as the split's cutscene runs its line: it takes the real one and every fake out of whatever
/// they were doing (UltBegin: their Ultimate phase), places, shows and poses them through their Ult hooks, and hands them back to their waits when it is
/// over (UltEnd). Every attack still live in the arena is faded as it begins (SmsRematchField.Fade).
/// 317: the same node runs phase 2's DUO (IsDuo) -- the real one and his one fake do one of the duo's own kinds together (the boss's knobs
/// DuoOn, DuoKind, DuoFromHp, DuoChance, DuoForceAtHp, DuosPerFight, DuoTest, DuoPace).
/// This is the part every special shares; each KIND is a class of its own on top of it. The final phase's: <see cref="SmsUltimateBigOne"/> (313),
/// <see cref="SmsUltimateGiant"/> (315), <see cref="SmsUltimatePainting"/> (322). The duo's: <see cref="SmsUltimateBolts"/> (320),
/// <see cref="SmsUltimateWall"/> (321), <see cref="SmsUltimateStomp"/> (324).
/// A hit on the real one calls it off (Abort) where the kind lets him be hit; a fake hit in it laughs the hit off and comes back in (Rejoin).
/// Signals Finished(aborted).
/// </summary>
public abstract partial class SmsUltimate : Node
{
    [Signal] public delegate void FinishedEventHandler(bool aborted);

    public SmsKingBooRematch Boss { get; private set; }
    /// <summary>317: it is phase 2's DUO -- the real one and his one fake -- not the final phase's ultimate. Each kind runs with however many of him
    /// there are; as a duo it reads the few numbers that differ for two from the boss's Duo knobs. Set by the boss before Begin.</summary>
    public bool IsDuo { get; set; }
    /// <summary>For the drives: how many of him are in it (the real one and the fakes taken into it as it began).</summary>
    public int HowMany => _all.Count;
    /// <summary>317: how much of its own time a kind's beginning and end take -- the gathering before the attack, the coming back after it. 1 for the
    /// ultimate; the boss's DuoPace for the duo, which is brisker about both. The attack itself (every tell, speed and hit) is never scaled.</summary>
    public float Pace => IsDuo && Boss != null ? Mathf.Clamp(Boss.DuoPace, 0.4f, 1f) : 1f;
    /// <summary>The fakes in it, and everyone in it (the real one first).</summary>
    public IReadOnlyList<SmsKingBooRematch> Fakes => _fakes;
    public IReadOnlyList<SmsKingBooRematch> Everyone => _all;
    public abstract string KindName { get; }
    /// <summary>For the drives: running now; called off (and why); its seconds so far; its stage (each kind's own numbers) and the seconds in it; how many
    /// times a piece of it has hurt Mario; how many live attack pieces were faded as it began.</summary>
    public bool Running { get; private set; }
    public bool Aborted { get; private set; }
    public string AbortReason { get; private set; } = "";
    public float Time { get; private set; }
    public int Stage { get; private set; }
    public float StageTime { get; private set; }
    public int MarioHits { get; protected set; }
    public int FieldFaded { get; private set; } = -1;
    public string FieldFadedNote { get; private set; } = "";

    protected Mario _mario;
    protected readonly List<SmsKingBooRematch> _fakes = new(), _all = new();
    /// <summary>The arena as it was read: the stone's middle on the floor, the floor's height (the stone proper), the stone's radius, his hover over the
    /// floor; and the arena's middle platform -- its own height (a little lower) and how far out from the middle it reaches.</summary>
    protected Vector3 _centre; protected float _floorY, _stoneR, _hover, _midFloorY, _insetR;
    public float FloorY => _floorY;
    public float MiddleFloorY => _midFloorY;
    public float MiddleRadius => _insetR;
    protected readonly Random _rng = new();
    protected bool Debug => Boss != null && IsInstanceValid(Boss) && Boss.DebugPrint;

    /// <summary>Begun by the real one: everyone taken into it, the field faded, the kind's own start.</summary>
    public void Begin(SmsKingBooRematch boss, Mario mario)
    {
        Boss = boss; _mario = mario;
        ProcessPriority = -5;                                           // (before every King Boo each frame: where it puts him and the clip it asks of him are that frame's, as his own attacks' are)
        _all.Add(boss);
        foreach (var c in boss.Copies) if (Live(c)) { _fakes.Add(c); _all.Add(c); }
        var floor = SmsArenaFloor.Current;
        bool stone = floor != null && IsInstanceValid(floor) && floor.StoneRadius > 1f;
        _centre = stone ? floor.StoneCentre : boss.ArenaCentre;
        _stoneR = stone ? floor.StoneRadius : boss.ArenaRadius;
        // the floor: the stone proper (the highest of four readings four tenths of the way out) and the arena's MIDDLE PLATFORM, which lies a little lower
        // (0.1 m, out to about 5.4 m) -- how much lower, and how far out it reaches (eight ways, each bisected)
        float fMid = boss.FloorYAt(_centre), fMain = float.NaN;
        for (int k = 0; k < 4; k++)
        {
            float a = k * MathF.PI * 0.5f + 0.4f, y = boss.FloorYAt(_centre + new Vector3(MathF.Sin(a), 0f, MathF.Cos(a)) * (_stoneR * 0.4f));
            if (!float.IsNaN(y) && (float.IsNaN(fMain) || y > fMain)) fMain = y;
        }
        if (float.IsNaN(fMain)) fMain = !float.IsNaN(fMid) ? fMid : stone && !float.IsNaN(floor.StoneY) ? floor.StoneY : mario.GlobalPosition.Y;
        if (float.IsNaN(fMid)) fMid = fMain;
        _floorY = fMain; _midFloorY = fMid; _centre.Y = _floorY; _hover = boss.HoverOverFloor;
        float drop = fMain - fMid; _insetR = 0f;
        if (drop > 0.005f)
            for (int k = 0; k < 8; k++)
            {
                Vector3 dir = new Vector3(MathF.Sin(k * MathF.Tau / 8f), 0f, MathF.Cos(k * MathF.Tau / 8f));
                float lo = 0f, hi = _stoneR * 0.4f;
                for (int i = 0; i < 9; i++) { float mid = 0.5f * (lo + hi), y = boss.FloorYAt(_centre + dir * mid); if (!float.IsNaN(y) && y >= fMain - 0.01f) hi = mid; else lo = mid; }
                _insetR = Mathf.Max(_insetR, hi);
            }
        SmsFloorMark.ReadFloor(_centre, _stoneR, _floorY, _insetR, drop);
        SmsFloorMark.EdgeGlow = boss.UltimateMarkGlow;
        FieldFaded = SmsRematchField.Fade(mario, Name, Debug); FieldFadedNote = SmsRematchField.LastNote;
        foreach (var b in _all) b.UltBegin(this);
        Running = true; Time = 0f; Stage = 0; StageTime = 0f;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: {KindName} begins -- {_all.Count} of him (the real one and {_fakes.Count} fake(s)); the stone's middle {_centre}, its radius {_stoneR:F1} m, the floor at {_floorY:F2} (the middle platform {_floorY - _midFloorY:F2} m lower, out to {_insetR:F1} m), his hover {_hover:F1} m; {FieldFaded} live attack piece(s) faded ({FieldFadedNote})");
        OnBegin();
    }
    /// <summary>One of him that is still about (not gone, not being freed); one that is IN the ultimate now (a fake hit in it is out until its mock is over).</summary>
    protected static bool Live(SmsKingBooRematch b) => b != null && IsInstanceValid(b) && !b.IsQueuedForDeletion() && b.State != SmsKingBooRematch.Phase.Gone && b.State != SmsKingBooRematch.Phase.Hidden;
    protected static bool InIt(SmsKingBooRematch b) => Live(b) && b.State == SmsKingBooRematch.Phase.Ultimate;

    public override void _Process(double delta)
    {
        if (!Running) return;
        if (Boss == null || !IsInstanceValid(Boss) || !Boss.IsAlive) { Abort("King Boo is gone", bossTaken: true); return; }
        if (_mario == null || !IsInstanceValid(_mario)) { Abort("Mario is gone"); return; }
        float dt = (float)delta; Time += dt; StageTime += dt;
        Tick(dt);
    }
    protected void NextStage(int stage)
    {
        if (Debug) GD.Print($"[SMS ultimate] {Name}: stage {Stage} -> {stage} at {Time:F2} s");
        Stage = stage; StageTime = 0f;
    }
    protected abstract void OnBegin();
    protected abstract void Tick(float dt);
    /// <summary>It is over: the kind's own pieces go (called off: at once, each in its own way; ended: whatever is left).</summary>
    protected virtual void OnOver(bool aborted) { }
    /// <summary>A fake hit in it has laughed the hit off and is back in its Ultimate phase: the kind puts it back to its place and its part.</summary>
    public virtual void Rejoin(SmsKingBooRematch fake) { }

    /// <summary>Called off. bossTaken: the real one's state is someone else's now (a hit has him: his hurt runs on) -- only what the ultimate changed on him is
    /// put back; otherwise he goes back to his wait as the fakes do.</summary>
    public void Abort(string why, bool bossTaken = false)
    {
        if (!Running) return;
        Running = false; Aborted = true; AbortReason = why; BossTaken = bossTaken;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: CALLED OFF at {Time:F2} s (stage {Stage}) -- {why}");
        OnOver(true);
        foreach (var f in _fakes) if (Live(f)) f.UltEnd();
        if (Boss != null && IsInstanceValid(Boss)) { if (bossTaken) Boss.UltRelease(); else Boss.UltEnd(); Boss.UltimateOver(this, true); }
        EmitSignal(SignalName.Finished, true);
        QueueFree();
    }
    /// <summary>Run to its end: everyone back to his wait where he hangs.</summary>
    protected void Finish()
    {
        if (!Running) return;
        Running = false;
        if (Debug) GD.Print($"[SMS ultimate] {Name}: over at {Time:F2} s -- {MarioHits} hit(s) on Mario; everyone back to his wait");
        OnOver(false);
        foreach (var b in _all) if (Live(b)) b.UltEnd();
        if (Boss != null && IsInstanceValid(Boss)) Boss.UltimateOver(this, false);
        EmitSignal(SignalName.Finished, false);
        QueueFree();
    }

    /// <summary>Called off with the real one in a hit's hands (his hurt runs on where he is): the kind leaves him be (OnOver reads it).</summary>
    protected bool BossTaken { get; private set; }
    /// <summary>314: spots to come back in at, over the arena -- `ring` metres from its middle, at his hover, as many as there are of him and that
    /// much of a turn apart, one across the middle from Mario (so none comes in over his head); who has which is drawn afresh.</summary>
    protected List<Vector3> ReturnSpots(float ring)
    {
        int n = Mathf.Max(1, _all.Count);
        Vector3 away = _centre - _mario.GlobalPosition; away.Y = 0f;
        float a0 = away.LengthSquared() > 1f ? MathF.Atan2(away.X, away.Z) : (float)(_rng.NextDouble() * Math.Tau);
        if (n == 2) a0 += MathF.PI * 0.5f;
        var spots = new List<Vector3>();
        for (int i = 0; i < n; i++) { float a = a0 + i * MathF.Tau / n; spots.Add(new Vector3(_centre.X + MathF.Sin(a) * ring, _floorY + _hover, _centre.Z + MathF.Cos(a) * ring)); }
        for (int i = n - 1; i > 0; i--) { int j = _rng.Next(i + 1); (spots[i], spots[j]) = (spots[j], spots[i]); }
        return spots;
    }
    /// <summary>A piece of it has Mario (from a point): the common enemy damage -- unless he is hurt or down already. True = it landed.</summary>
    protected bool HurtMario(Vector3 from)
    {
        var m = _mario;
        if (m == null || !IsInstanceValid(m) || m.stateOfMario == Mario.MarioState.hurt || m.stateOfMario == Mario.MarioState.dead) return false;
        int hp = m.SmsHP;
        m.TakeDamage(from, Mario.SmsDamageProfile.EnemyCommon);
        bool hit = m.SmsHP < hp || m.stateOfMario == Mario.MarioState.hurt;
        if (hit) MarioHits++;
        return hit;
    }
    /// <summary>All of them in it laugh together -- the fakes a shade off his pitch either way, as in the split's cutscene: a chorus of him.</summary>
    protected void Chorus(bool bossClip = true, bool fakeClips = true)
    {
        int k = 0;
        foreach (var b in _all)
        {
            if (!InIt(b)) continue;
            float pitch = 1f;
            if (b != Boss) { pitch = 1f + (k % 2 == 0 ? 1f : -1f) * Boss.SplitLaughSpread * (1 + k / 2); k++; }
            // (315, bossClip off: the real one's laugh is heard and his laugh's clip is not played -- he is about to be given a clip of his own, and
            // would be cross-faded into it out of the laugh, which whips his tongue about. 316, fakeClips off: the same for the fakes)
            if (b == Boss ? !bossClip : !fakeClips) b.UltSound(Boss.LaughSe, Boss.LaughDb, pitch); else b.UltLaugh(pitch);
        }
    }
    /// <summary>329 (Jaysonn: "the tounge attack needs sounds same with the painting"): a sound heard ALL OVER the arena at its own level -- the plain
    /// player of a set piece. The giant and the painting stand beyond the far rim, 75 to 80 m from the camera, and the game's own distance rule (every
    /// sound of an actor fades to nothing by 80 m, SmsActorSound.DistanceDbFor) left theirs at about -40 dB: all there, none heard. This one has no
    /// distance in it; its level is the sound's own (SmsActorSound.LevelDb) and `db` over it. The demo mode still silences it.</summary>
    protected void SoundWide(string se, float db = 0f, float pitch = 1f)
    {
        if (string.IsNullOrEmpty(se) || SmsActorSound.Muted(se)) return;
        var stream = SmsActorSound.Stream(se); if (stream == null) return;
        float level = SmsActorSound.MasterDb + SmsActorSound.LevelDb(se) + db;
        var p = new AudioStreamPlayer { Name = "Wide_" + se, Stream = stream, Bus = SmsActorSound.SfxBus, VolumeDb = level, PitchScale = pitch };
        AddChild(p); p.Finished += p.QueueFree; p.Play();
        WidePlays++; WideLast = $"{se} at {level:F1} dB";
        if (Debug) GD.Print($"[SMS ultimate] {Name}: heard all over the arena: {WideLast}, pitch {pitch:F2}");
    }
    /// <summary>For the drives: how many wide sounds this ultimate has played, and the last (its name and its level).</summary>
    public int WidePlays { get; private set; }
    public string WideLast { get; private set; } = "";
    /// <summary>The way the game's camera looks, flat (the ultimate is staged where the player is looking).</summary>
    protected Vector3 CameraForwardFlat()
    {
        var cam = GetViewport()?.GetCamera3D();
        Vector3 f = cam != null ? -cam.GlobalTransform.Basis.Z : Vector3.Forward; f.Y = 0f;
        return f.LengthSquared() > 1e-4f ? f.Normalized() : Vector3.Forward;
    }
    protected static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();
    /// <summary>0..1 through a stretch of time, eased (smoothstep).</summary>
    protected static float Ease(float t, float from, float to) => to > from ? Mathf.SmoothStep(0f, 1f, Mathf.Clamp((t - from) / (to - from), 0f, 1f)) : (t >= to ? 1f : 0f);
    /// <summary>Where the ultimate's own effects and marks live: the scene (they outlast this node where they fade on their own).</summary>
    protected Node FxParent => GetTree()?.CurrentScene ?? GetParent();
}

/// <summary>313: A MARK OF LIGHT ON THE ARENA'S FLOOR -- a disc (everything inside it will be hit), a strip (a lane) or (322) a rectangle -- for the ultimates' tells: a flat
/// quad lying just over the stone with FloorMark.gdshader on it (measured in metres; clipped to the stone's edge). Made by <see cref="Disc"/> /
/// <see cref="Strip"/> / <see cref="Rect"/>, shown with <see cref="Alpha"/> and <see cref="Pulse"/>, and let go with <see cref="FadeOut"/> (it fades and frees itself, whoever
/// made it).</summary>
public partial class SmsFloorMark : MeshInstance3D
{
    public const string ShaderPath = "res://assets/Sms/Rematch/FloorMark.gdshader";
    public const float Lift = 0.07f;                                    // over the floor (the Bomb Boos' marks lie at 0.08)
    private ShaderMaterial _mat; private float _alpha, _fadeFrom, _fadeT = -1f, _fadeLen;
    /// <summary>For the drives: its alpha now, its size on the floor (a disc: its diameter twice), whether it is fading out.</summary>
    public float AlphaNow => _alpha;
    public Vector2 SizeMetres { get; private set; }
    public bool Fading => _fadeT >= 0f;
    public static int Made { get; private set; }

    /// <summary>The floor the marks lie on, as the ultimate measured it (SmsUltimate.Begin): the stone's middle and radius (nothing is drawn beyond it), the
    /// floor's height, and the arena's middle platform -- within InsetRadius of the middle the floor lies InsetDrop lower, and a mark is let down onto it.</summary>
    public static Vector3 StoneCentre { get; private set; }
    public static float StoneRadius { get; private set; }
    public static float FloorY { get; private set; } = float.NaN;
    public static float InsetRadius { get; private set; }
    public static float InsetDrop { get; private set; }
    public static void ReadFloor(Vector3 stoneCentre, float stoneRadius, float floorY, float insetRadius, float insetDrop)
    {
        StoneCentre = stoneCentre; StoneRadius = stoneRadius; FloorY = floorY; InsetRadius = insetDrop > 0.005f ? insetRadius : 0f; InsetDrop = insetDrop > 0.005f ? insetDrop : 0f;
    }
    /// <summary>326: how much every mark's edge line GLOWS (the boss's UltimateMarkGlow, read as an ultimate begins): 0 = the flat band it was;
    /// 1 = a hot line right on the edge with its glow dying away inward.</summary>
    public static float EdgeGlow { get; set; } = 1f;
    /// <summary>A floor point at the height a mark lies at.</summary>
    private static Vector3 OnFloor(Vector3 p) => float.IsNaN(FloorY) ? p + Vector3.Up * Lift : new Vector3(p.X, FloorY + Lift, p.Z);

    private static SmsFloorMark Make(Node parent, string name, Vector2 size, float shape, Color color)
    {
        var shader = ResourceLoader.Exists(ShaderPath) ? GD.Load<Shader>(ShaderPath) : null;
        // (cut into squares about 0.6 m across: the quad is let down onto the middle platform by its own vertices)
        var quad = new QuadMesh { Size = size, Orientation = PlaneMesh.OrientationEnum.Y, SubdivideWidth = Mathf.Clamp(Mathf.RoundToInt(size.X / 0.6f), 1, 96), SubdivideDepth = Mathf.Clamp(Mathf.RoundToInt(size.Y / 0.6f), 1, 128) };
        var m = new SmsFloorMark { Name = name, TopLevel = true, CastShadow = ShadowCastingSetting.Off, Mesh = quad, SizeMetres = size };
        if (shader != null)
        {
            m._mat = new ShaderMaterial { Shader = shader, RenderPriority = 2 };
            m._mat.SetShaderParameter("color", color); m._mat.SetShaderParameter("shape", shape); m._mat.SetShaderParameter("size_m", size); m._mat.SetShaderParameter("alpha", 0f);
            m._mat.SetShaderParameter("glow", Mathf.Clamp(EdgeGlow, 0f, 1f));
            if (StoneRadius > 1f)
            {
                m._mat.SetShaderParameter("stone_centre", StoneCentre); m._mat.SetShaderParameter("stone_radius", StoneRadius);
                m._mat.SetShaderParameter("inset_radius", InsetRadius); m._mat.SetShaderParameter("inset_drop", InsetDrop);
            }
            m.MaterialOverride = m._mat;
        }
        else
        {
            GD.PushWarning($"[SMS floor mark] no {ShaderPath} -- a plain quad stands in");
            m.MaterialOverride = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, AlbedoColor = new Color(color.R, color.G, color.B, 0.2f) };
        }
        parent.AddChild(m);
        Made++;
        return m;
    }
    /// <summary>A disc of `radius` metres about a floor point.</summary>
    public static SmsFloorMark Disc(Node parent, Vector3 floorPoint, float radius, Color color, string name = "FloorMarkDisc")
    {
        var m = Make(parent, name, Vector2.One * (radius * 2f), 0f, color);
        m.GlobalTransform = new Transform3D(Basis.Identity, OnFloor(floorPoint));
        return m;
    }
    /// <summary>A strip `width` metres across from one floor point to another (it runs along its own +Z: from -> to).</summary>
    public static SmsFloorMark Strip(Node parent, Vector3 from, Vector3 to, float width, Color color, string name = "FloorMarkStrip")
    {
        Vector3 d = to - from; d.Y = 0f; float len = Mathf.Max(0.1f, d.Length());
        var m = Make(parent, name, new Vector2(width, len), 1f, color);
        m.Place(from, to);
        return m;
    }
    /// <summary>322: a RECTANGLE about a floor point, `along` metres long the way `yaw` points and `across` metres wide -- everything inside it
    /// will be hit; its line runs round all four edges.</summary>
    public static SmsFloorMark Rect(Node parent, Vector3 floorPoint, float across, float along, float yaw, Color color, string name = "FloorMarkRect")
    {
        var m = Make(parent, name, new Vector2(across, along), 2f, color);
        m.GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw), OnFloor(floorPoint));
        return m;
    }
    /// <summary>A strip moved: from one floor point to another (its length stays what it was made with).</summary>
    public void Place(Vector3 from, Vector3 to)
    {
        Vector3 d = to - from; d.Y = 0f;
        float yaw = d.LengthSquared() > 1e-6f ? MathF.Atan2(d.X, d.Z) : 0f;
        GlobalTransform = new Transform3D(new Basis(Vector3.Up, yaw), OnFloor((from + to) * 0.5f));
    }
    public void Alpha(float a) { _alpha = Mathf.Max(0f, a); _mat?.SetShaderParameter("alpha", _alpha); }
    public void Pulse(float p) => _mat?.SetShaderParameter("pulse", Mathf.Max(0f, p));
    public void Run(float metres) => _mat?.SetShaderParameter("run", metres);
    /// <summary>One of the shader's own numbers (fill, edge, edge_m, soft_m, chevron, chevron_m).</summary>
    public void Param(string uniform, Variant value) => _mat?.SetShaderParameter(uniform, value);
    /// <summary>It fades away over `seconds` and frees itself.</summary>
    public void FadeOut(float seconds)
    {
        if (_fadeT >= 0f) return;
        _fadeT = 0f; _fadeLen = Mathf.Max(0.02f, seconds); _fadeFrom = _alpha;
    }
    public override void _Process(double delta)
    {
        if (_fadeT < 0f) return;
        _fadeT += (float)delta;
        float k = Mathf.Clamp(_fadeT / _fadeLen, 0f, 1f);
        Alpha(_fadeFrom * (1f - k));
        if (k >= 1f) QueueFree();
    }
}
