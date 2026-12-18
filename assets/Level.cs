using Godot;

/// <summary>
/// Attach to a level's root node (opt-in, not required — only levels that need
/// special intro behavior get this). Currently handles the intro camera pan
/// ("Preview Shot"): when enabled, Mario is suppressed (hidden, frozen, not
/// holding the camera — he hasn't "spawned" yet) while a hand-keyframed
/// Camera3D/AnimationPlayer rig plays a tour of the level, then Mario is
/// revealed at a spawn point once the pan finishes.
///
/// The pan rig and Mario's suppress/reveal are deliberately kept as separate,
/// swappable pieces (see SpawnMario) so a future cutscene that includes Mario
/// (not just an empty-level pan) can reuse this same structure — it would just
/// reveal him earlier (e.g. at the start) and add tracks targeting him to the
/// same AnimationPlayer, rather than needing a different system.
/// </summary>
public partial class Level : Node3D
{
    public enum EntranceType
    {
        DirectSpawn, // Mario just appears at the spawn point, no effect
        SunshineBeam, // TODO: warp-beam spawn effect, not implemented yet
    }

    [Export] public bool PreviewShot = false;
    [Export] public EntranceType Entrance = EntranceType.DirectSpawn;

    [Export] public NodePath MarioPath = "Mario";

    /// <summary>344 (Jaysonn: "when i select luigi it plays the first fight normal but then when i load the rematch it loads with mario
    /// instead of luigi"): for a level that keeps its player as a node of its OWN scene (MarioPath, a child of this node) where the others
    /// have a PlayerSpawner -- the rematch arena, whose scripts, lights and drives all reach him as "Mario". On, that node is exchanged
    /// for the character picked on the Player Select as the level is added to the tree: the pick's scene under the same name, at the same
    /// place among the children, with the same transform (nothing else set on the node in the level's scene is carried over). Off, or
    /// with no pick (the level run straight from the editor), or when the pick IS that node's scene, the node stays as it is.</summary>
    [Export] public bool PlayerIsThePick = false;

    [Export] public NodePath IntroCameraPath;
    [Export] public NodePath IntroAnimationPlayerPath;
    [Export] public string IntroAnimationName = "intro_pan";
    [Export] public string SpawnAnimationName = "spawn_wipe";

    /// <summary>Where Mario appears once the intro finishes. Optional — if unset,
    /// he's revealed wherever he was already positioned in the scene.</summary>
    [Export] public NodePath MarioSpawnPointPath;

    /// <summary>Iris/barn-door transition ColorRects (see TransitionLayer in the
    /// level scene). Optional — if unset, the intro still plays, just without the
    /// transition overlay.</summary>
    [Export] public NodePath IrisRectPath;
    [Export] public NodePath BarnDoorVerticalRectPath;
    [Export] public NodePath BarnDoorHorizontalRectPath;

    /// <summary>The "GO!" banner shown after Mario lands (see GoTextPopup.cs).
    /// Text is configurable — same glyph-popup approach as Mario's Shine Get banner.</summary>
    [Export] public bool ShowGoText = true;

    [Export] public string GoText = "GO!";

    /// <summary>MARIO_FLAG_HAS_FLUDD for this stage. Off in a secret course (Shadow Mario has the pack): Mario comes without
    /// the FLUDD -- no pack on his back, no water gauge, R and X do nothing -- until he touches a FluddItem (assets/Sms/FluddItem.tscn,
    /// the FLUDD lying in the stage, as Pianta 3 has it) or a nozzle item. Mario.cs reads it at his setup.</summary>
    [Export] public bool HasFludd = true;

    /// <summary>The stage's Dolpic News (the console's telop, TGCConsole2 checkChangeTelopArray): the lines the ticker scrolls when Mario
    /// stands still -- the first after 5 s, then one a minute, stepping through the list. Empty = no ticker, as every stage but Delfino
    /// Plaza has it. The 20 D.E.B.S. ALERT lines and the game's per-episode picks are in assets/Sms/Console/dolpic_news.txt.</summary>
    [Export] public string[] News = System.Array.Empty<string>();

    /// <summary>Delay after the spawn barn door finishes opening before GO!
    /// starts rising — matched to the reference clip's gap between the reveal
    /// completing and GO! first appearing.</summary>
    [Export] public float GoTextDelayAfterSpawnWipe = 0f;

    /// <summary>Pressing the jump button (button_a / key_space, same as everywhere
    /// else in Mario.cs) while the intro pan is playing skips it: the camera
    /// freezes exactly where it is (no jump-cut to wherever the pan's own closing
    /// wipe happens to sit on its timeline), the barn door closes independently
    /// from whatever it's currently at, then Mario's reveal (spawn_wipe, GO!)
    /// follows exactly as it would have anyway.</summary>
    [Export] public bool AllowIntroSkip = true;

    /// <summary>The pause menu's bar (pause_1.blo 'map' / 'task'): the stage's name and the episode's, as stagename.bmg and
    /// scenarioname.bmg give them in the game. Empty: the bar shows no text.</summary>
    [Export] public string StageName = "";
    [Export] public string ScenarioName = "";
    /// <summary>What a miss says here (empty: the console's own MissText, TOO BAD!) and the pause menu's title (empty: PAUSE).</summary>
    [Export] public string MissText = "";
    [Export] public string PauseTitle = "";

    /// <summary>Fallback only, used if a BarnDoorVertical track can't be found on
    /// IntroAnimationName to read its authored close speed from — the skip path's
    /// independent wipe then closes over this many seconds instead.</summary>
    [Export] public float ClosingWipeDuration = 0.5f;

    /// <summary>Fires the instant Mario actually has control — right after
    /// RevealFromIntro (or immediately, deferred, if this level has no intro at
    /// all). Anything that shouldn't run during a non-interactive intro pan —
    /// e.g. a ShineTimer's AutoStart — should wait on this instead of assuming
    /// _Ready() means "the player can act now."</summary>
    [Signal] public delegate void MarioReadyEventHandler();

    private Mario _mario;
    private Camera3D _introCamera;
    private AnimationPlayer _introAnimPlayer;
    private Node3D _spawnPoint;
    private ColorRect _irisRect;
    private ColorRect _barnDoorVerticalRect;
    private ColorRect _barnDoorHorizontalRect;

    public override void _Notification(int what)
    {
        // 344: the level is given its parent -- every node of its scene is made, none of them is inside the tree yet
        if (what == NotificationParented && PlayerIsThePick && !Engine.IsEditorHint()) SwapPlayerForPick();
    }

    /// <summary>344: the level's own player node exchanged for the Player Select's pick (PlayerIsThePick). When and how it is done are the
    /// engine's doing. Godot (4.7) readies a node's children in the order they were ADDED, not in their order among the children: a
    /// child added later is readied LAST, wherever MoveChild puts it (measured: tools/projectshine/rematch157/pick344/ready_order.gd). The
    /// nodes after the player count on his _Ready having run -- the rematch's intro holds him and blacks his fader from its own -- so the
    /// new player is added and then every node that came after the old one is taken off and added again behind him, in order. It is done
    /// here, before the level is inside the tree: out of the tree, taking a node off and adding it again enters and leaves nothing and
    /// what is under it keeps its owner (inside the tree it would lose it). The node's own owner is put by while it is added, because
    /// Godot warns of an owner that is not an ancestor at that moment.</summary>
    private void SwapPlayerForPick()
    {
        PackedScene pick = GameData.Instance?.SelectedCharacterScene;
        Node3D placed = GetNodeOrNull<Node3D>(MarioPath);
        if (pick == null || placed == null || placed.GetParent() != this) return;
        if (placed.SceneFilePath == pick.ResourcePath) return;                               // the pick is the level's own player
        Node made = pick.Instantiate();
        if (made is not Mario player)
        {
            made?.QueueFree();
            GD.PushWarning($"Level '{Name}': the pick {pick.ResourcePath} is not a player's scene -- '{MarioPath}' stays as the scene has it");
            return;
        }
        var children = GetChildren();
        int at = placed.GetIndex();
        string was = placed.SceneFilePath;
        player.Name = placed.Name;
        player.Transform = placed.Transform;
        RemoveChild(placed);
        placed.QueueFree();
        AddChild(player);
        for (int i = at + 1; i < children.Count; i++)
        {
            Node after = children[i], owner = after.Owner;
            after.Owner = null;
            RemoveChild(after);
            AddChild(after);
            after.Owner = owner;
        }
        GD.Print($"[SMS 344] {Name}: the player '{MarioPath}' is the pick, {pick.ResourcePath.GetFile()} (the scene has {was.GetFile()}); "
            + $"the {children.Count - at - 1} node(s) after him added again behind him");
    }

    public override void _Ready()
    {
        _mario = GetNodeOrNull<Mario>(MarioPath);
        if (_mario == null)
        {
            GD.PushError($"Level: MarioPath '{MarioPath}' not found.");
            return;
        }

        // Resolve and CLEAR the transition rects before anything else — in
        // particular BEFORE the no-intro early-out below. These rects are
        // fullscreen black; whether they're covering the screen is entirely a
        // function of their shader `progress`, and nothing else in this scene
        // guarantees a sane starting value:
        //
        //   - intro_pan keys Iris at t=0, so Iris is self-correcting.
        //   - intro_pan NEVER touches BarnDoorHorizontal — it only has to
        //     already be open for the 7.5s pan to be visible at all.
        //   - With PreviewShot off, no animation runs, so NOTHING touches any
        //     of them.
        //
        // That left the start state implicitly inherited from whatever value
        // happened to be saved in the shared .tres, which is exactly how the
        // whole level came up black once BarnDoorHorizontalMat drifted to 0.
        // Assert it here instead of trusting the resource.
        _irisRect = GetNodeOrNull<ColorRect>(IrisRectPath);
        _barnDoorVerticalRect = GetNodeOrNull<ColorRect>(BarnDoorVerticalRectPath);
        _barnDoorHorizontalRect = GetNodeOrNull<ColorRect>(BarnDoorHorizontalRectPath);
        SizeTransitionRects();
        OpenTransitionRects();

        // After a miss the game brings the same stage back from its start with no intro, black, and a plain 0.4 s fade in
        // (TMarDirector: unkE4 = 0xF on the miss, startWipe(unkE4, 0.4f) at the next stage's start; flag 0x30002).
        // SMS pass 127: entered through an M gate -- the pause menu's bar takes the episode's name (scenarioname.bmg) when the level sets none
        if (GameData.Instance != null && GameData.Instance.PendingStage != null && GameData.Instance.Episode >= 0
            && SmsReturnSpot.ScenePath(GameData.Instance.PendingStage.Scene) == SceneFilePath)
        {
            if (string.IsNullOrEmpty(ScenarioName)) ScenarioName = GameData.Instance.PendingStage.EpisodeName(GameData.Instance.Episode);
            if (string.IsNullOrEmpty(StageName)) StageName = GameData.Instance.PendingStage.StageName;
        }

        if (GameData.Instance != null && GameData.Instance.CameFromMiss)
        {
            GameData.Instance.CameFromMiss = false;
            PreviewShot = false;
            if (SmsFader.Current != null)
            {
                SmsFader.Current.SetBlack();
                SmsFader.Current.FadeIn(0.4f);
            }
        }

        // SMS pass 119: back from a stage (an ExitLevel shine, the pause menu's Exit Area) -- the game runs no intro: TMarDirector::setMario puts
        // him at the return spot for the stage he left (SmsReturnSpot; Mario starts the gate-out demo on his first tick) and the screen comes in
        // with the spiral wipe (startWipe(7) = Hx_Test4 -- NOT ported: black and a plain fade in over the spiral's 38 wiper frames at 30 Hz, 1.27 s,
        // so the appear clip's invisible first 0.9 s passes under it as it does under the spiral).
        if (GameData.Instance != null && !string.IsNullOrEmpty(GameData.Instance.ReturnFromScene))
        {
            PreviewShot = false;
            if (SmsFader.Current != null)
            {
                SmsFader.Current.SetBlack();
                SmsFader.Current.FadeIn(38f / 30f);
            }
        }

        // An intro is about to run, so pre-cover the screen. OpenTransitionRects
        // leaves everything open and StartIntro is deferred, which means the
        // level renders in full for a frame or two before intro_pan's t=0 Iris
        // key lands — a visible flash of the level before the transition starts.
        // Assert the animation's own starting value here instead of waiting for
        // it. Re-opened below on every path where the intro doesn't actually run,
        // so a misconfigured level can never come up stuck black.
        if (PreviewShot)
            CoverForIntro();

        if (!PreviewShot)
        {
            // No intro — Mario already has control from frame one. Deferred so
            // anything subscribing in its own _Ready() (which runs this same
            // frame, possibly after this one) still catches it.
            CallDeferred(nameof(EmitMarioReady));
            return;
        }

        _introCamera = GetNodeOrNull<Camera3D>(IntroCameraPath);
        _introAnimPlayer = GetNodeOrNull<AnimationPlayer>(IntroAnimationPlayerPath);
        _spawnPoint = GetNodeOrNull<Node3D>(MarioSpawnPointPath);

        if (_introCamera == null || _introAnimPlayer == null)
        {
            GD.PushError(
                "Level: PreviewShot is on but IntroCameraPath/IntroAnimationPlayerPath "
                    + "aren't both set — skipping intro."
            );
            OpenTransitionRects();
            // Mario was never suppressed (that happens below) — he already has
            // control, so anything waiting on MarioReady still needs to hear it.
            CallDeferred(nameof(EmitMarioReady));
            return;
        }

        _mario.SuppressForIntro();
        _introAnimPlayer.AnimationFinished += OnIntroAnimationFinished;

        // Deferred so this wins even if Mario's own camera (current by default in
        // the scene file) or another _Ready() claims "current" this same frame.
        CallDeferred(nameof(StartIntro));
    }

    /// <summary>
    /// The transition ColorRects are laid out at an arbitrary editor-time size —
    /// stretch them to the actual runtime viewport here so the barn doors meet/part
    /// at screen center and the iris shader's rect_size (which controls how the
    /// circle radius maps to pixels) matches reality instead of stretching into an
    /// ellipse on a non-1920x1080 window.
    /// </summary>
    private void SizeTransitionRects()
    {
        Vector2 size = GetViewport().GetVisibleRect().Size;

        foreach (var rect in new[] { _irisRect, _barnDoorVerticalRect, _barnDoorHorizontalRect })
        {
            if (rect == null)
                continue;
            rect.Position = Vector2.Zero;
            rect.Size = size;
        }

        if (_irisRect?.Material is ShaderMaterial irisMat)
            irisMat.SetShaderParameter("rect_size", size);
    }

    /// <summary>
    /// Forces every transition rect fully OPEN (shader `progress = 1`), i.e.
    /// completely transparent. Both wipe shaders share the convention
    /// 0 = fully covered, 1 = fully open.
    ///
    /// Safe to call before playing intro_pan: that animation keys Iris to 0 at
    /// t=0 and only reaches BarnDoorVertical at t≈7.03, so it overrides this
    /// wherever it actually cares, while BarnDoorHorizontal — which it never
    /// touches — correctly stays open for the duration of the pan.
    /// </summary>
    private void OpenTransitionRects()
    {
        foreach (var rect in new[] { _irisRect, _barnDoorVerticalRect, _barnDoorHorizontalRect })
        {
            if (rect?.Material is ShaderMaterial mat)
                mat.SetShaderParameter("progress", 1.0f);
        }
    }

    /// <summary>
    /// Puts the Iris where intro_pan's t=0 key puts it, so the screen is already
    /// covered on the first rendered frame.
    /// </summary>
    private void CoverForIntro()
    {
        if (_irisRect?.Material is ShaderMaterial mat)
            mat.SetShaderParameter("progress", 0f);
    }

    private void StartIntro()
    {
        _introCamera.MakeCurrent();
        _introAnimPlayer.Play(IntroAnimationName);
    }

    private bool _introSkipRequested = false;

    public override void _Process(double delta)
    {
        if (!AllowIntroSkip || _introSkipRequested || _introAnimPlayer == null)
            return;
        if (!_introAnimPlayer.IsPlaying() || _introAnimPlayer.CurrentAnimation != IntroAnimationName)
            return;
        if (Input.IsActionJustPressed("button_a") || Input.IsActionJustPressed("key_space"))
            SkipIntro();
    }

    private void SkipIntro()
    {
        _introSkipRequested = true; // guard: keep this from firing again below
        _introAnimPlayer.AnimationFinished -= OnIntroAnimationFinished;

        // NOT snapping Iris here — IntroAnimationName is deliberately left
        // playing (see below), so if skip happens before its own Iris-in track
        // finishes (~0.4s), that track is still actively writing to the same
        // shader param every frame and would just overwrite a one-time set
        // made at this point on the very next tick. SpawnMario() does the
        // authoritative clear instead, at the one moment nothing can fight it.

        // Deliberately NOT stopping/seeking IntroAnimationName here — the camera
        // keeps panning exactly as authored, just hidden behind the wipe that's
        // about to cover it. It gets cut off a moment later anyway when
        // SpawnMario() below calls Play(SpawnAnimationName) on this same player
        // (replacing whatever's currently playing) — by then the screen is
        // already covered, so the cut is invisible. Earlier versions of this
        // either snapped the camera to match the pan's own closing-wipe
        // keyframes (jarring jump-cut) or froze it via Stop(keepState:true)
        // (fine, but the ask here was to let it keep moving).
        PlayClosingWipeThenSpawn();
    }

    /// <summary>
    /// Closes BarnDoorVertical independently of IntroAnimationName's timeline —
    /// from whatever value it's currently holding, over the same duration as its
    /// authored close track (see <see cref="GetAuthoredCloseDuration"/>) — then
    /// reveals Mario. This way the wipe always plays cleanly regardless of where
    /// in the pan the player skipped from.
    /// </summary>
    private void PlayClosingWipeThenSpawn()
    {
        if (_barnDoorVerticalRect?.Material is ShaderMaterial mat)
        {
            float from = (float)mat.GetShaderParameter("progress");
            float duration = GetAuthoredCloseDuration();

            var t = CreateTween();
            t.TweenMethod(
                Callable.From((float p) => mat.SetShaderParameter("progress", p)),
                from,
                0f,
                duration
            );
            t.TweenCallback(Callable.From(SpawnMario));
        }
        else
        {
            SpawnMario();
        }
    }

    /// <summary>How long IntroAnimationName's own BarnDoorVertical close track
    /// takes (its last key time minus its first), so the skip path's independent
    /// wipe matches the pan's authored closing speed. Falls back to
    /// ClosingWipeDuration if that track can't be found.</summary>
    private float GetAuthoredCloseDuration()
    {
        var anim = _introAnimPlayer.GetAnimation(IntroAnimationName);
        if (anim != null)
        {
            for (int i = 0; i < anim.GetTrackCount(); i++)
            {
                int keyCount = anim.TrackGetKeyCount(i);
                if (keyCount < 2 || !((string)anim.TrackGetPath(i)).Contains("BarnDoorVertical"))
                    continue;
                float first = (float)anim.TrackGetKeyTime(i, 0);
                float last = (float)anim.TrackGetKeyTime(i, keyCount - 1);
                return Mathf.Max(0.05f, last - first);
            }
        }
        return ClosingWipeDuration;
    }

    private void OnIntroAnimationFinished(StringName animName)
    {
        if (animName != IntroAnimationName)
            return;
        _introAnimPlayer.AnimationFinished -= OnIntroAnimationFinished;
        SpawnMario();
    }

    private void SpawnMario()
    {
        // Authoritative clear: whatever state IntroAnimationName's Iris-in
        // track left this in (finished normally, or cut short by a skip that
        // landed before it finished), this is the one moment nothing can fight
        // it — Play(SpawnAnimationName) below replaces IntroAnimationName on
        // this same player outright, so no other animation is still writing to
        // this shader param after this point.
        if (_irisRect?.Material is ShaderMaterial irisMat)
            irisMat.SetShaderParameter("progress", 1f);

        Transform3D? spawnXform = _spawnPoint?.GlobalTransform;

        switch (Entrance)
        {
            case EntranceType.SunshineBeam:
                // TODO: play the beam-down effect once it exists, then reveal.
                // Falls back to a plain reveal for now so the intro still works.
                _mario.RevealFromIntro(spawnXform);
                break;

            case EntranceType.DirectSpawn:
            default:
                _mario.RevealFromIntro(spawnXform);
                break;
        }

        // Mario is already positioned/visible underneath by this point — the
        // horizontal barn door just uncovers him, like he's landing in the level.
        _introAnimPlayer.Play(SpawnAnimationName);

        if (ShowGoText)
        {
            var spawnAnim = _introAnimPlayer.GetAnimation(SpawnAnimationName);
            float wipeLength = spawnAnim != null ? (float)spawnAnim.Length : 1.2f;
            GetTree().CreateTimer(wipeLength + GoTextDelayAfterSpawnWipe).Timeout += SpawnGoTextPopup;
        }

        // RevealFromIntro above already re-enabled Mario's input/physics — the
        // barn door and GO! banner are purely cosmetic overlays happening on
        // top of a Mario who can already move, so control starts here, not
        // whenever those finish.
        EmitMarioReady();
    }

    private void EmitMarioReady() => EmitSignal(SignalName.MarioReady);

    /// <summary>"GO!" banner seen when Mario lands — spawned fresh, frees itself
    /// when its animation finishes (see GoTextPopup.cs), not a persistent HUD element.</summary>
    private void SpawnGoTextPopup()
    {
        var popupScene = GD.Load<PackedScene>("res://Font/HudElements/GoTextPopup.tscn");
        if (popupScene == null)
            return;

        var popup = popupScene.Instantiate<GoTextPopup>();
        popup.PopupText = GoText; // dynamic word; set before entering the tree

        var layer = new CanvasLayer { Layer = 100 };
        layer.AddChild(popup);
        AddChild(layer);
    }
}
