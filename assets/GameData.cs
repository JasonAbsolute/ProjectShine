using Godot;
using System.Collections.Generic;

public partial class GameData : Node
{
    public static GameData Instance { get; private set; }

    private const string SavePath = "user://save_data.json";
    private readonly HashSet<string> _collectedBlueCoins = new();
    private readonly HashSet<string> _collectedShines = new();

    public override void _Ready()
    {
        Instance = this;
        Load();
    }

    /// <summary>TFlagManager::setBlueCoinFlag: the flag set in RAM; the write is the card save's (pass 124: fireGetBlueCoin's
    /// CARD_SAVE_PENDING -> the dialog, "Save and Continue" writes).</summary>
    public void CollectBlueCoin(string id)
    {
        _collectedBlueCoins.Add(id);
    }

    public bool IsBlueCoinCollected(string id)
    {
        return _collectedBlueCoins.Contains(id);
    }

    public int BlueCoinCount => _collectedBlueCoins.Count;

    // ------------------------------------------------------------------ shines (SMS pass 118c) --

    /// <summary>TFlagManager::setShineFlag (FlagManager.cpp 308): the shine's flag set, and MSF_SHINE_COUNT up by one only when it was clear --
    /// in RAM: the card save after the demo writes it (pass 124, SmsCardSave; "Continue" leaves it unsaved, as the game). True when the flag was new.</summary>
    public bool CollectShine(string id)
    {
        return _collectedShines.Add(id);
    }

    // ------------------------------------------------------------------- the card's bookmark (SMS pass 124, TCardBookmarkInfo) --

    /// <summary>unk18: a save file exists (user://save_data.json) -- else the card save's windows read "New".</summary>
    public bool HasSaveFile { get; private set; }
    /// <summary>unk1C: the shine count AS SAVED (the file's), shown by the card save before the write; the live count after.</summary>
    public int SavedShineCount { get; private set; }

    /// <summary>TFlagManager::getShineFlag: TShine loads shine_empty.bmd for a set flag.</summary>
    public bool IsShineCollected(string id) => _collectedShines.Contains(id);

    /// <summary>MSF_SHINE_COUNT: the shines collected, as saved. Mario's count starts from it.</summary>
    public int ShineCount => _collectedShines.Count;

    // ----------------------------------------------------- character select --

    /// <summary>
    /// Who the player picked on the Player Select screen. Set by
    /// CharacterSelect.cs before it changes scene; read by PlayerSpawner in
    /// whatever level loads next.
    ///
    /// Deliberately NOT saved to disk — a character choice belongs to the run,
    /// not the save file, and persisting it would silently override the menu.
    /// </summary>
    public CharacterEntry SelectedCharacter { get; set; }

    /// <summary>258: the colour picked on the Player Select for SelectedCharacter (an index into its Colors; 0 = the default look). Kept for the
    /// session: a level reload, a miss and the way back to the selects all keep the colour; the Player Select starts on it again.</summary>
    public int SelectedColor;

    /// <summary>The picked colour's resource (null = the default look or a character with no colours).</summary>
    public CharacterColor SelectedColorEntry =>
        SelectedCharacter != null && SelectedCharacter.Colors != null && SelectedColor > 0 && SelectedColor < SelectedCharacter.Colors.Count
            ? SelectedCharacter.Colors[SelectedColor] : null;

    /// <summary>Convenience for PlayerSpawner. Null when nothing is selected yet.</summary>
    public PackedScene SelectedCharacterScene => SelectedCharacter?.PlayerScene;

    /// <summary>Display name of the current pick, or "None" if a level was run directly.</summary>
    public string SelectedCharacterName => SelectedCharacter?.DisplayName ?? "None";

    // ----------------------------------------------------------------- the run --

    /// <summary>The lives (the game's TFlagManager flag 0x20001): they outlive a stage reload after a miss. -1 = not started (Mario takes
    /// his StartingLives). Not saved to disk -- lives belong to the run, as in the game.</summary>
    public int Lives = -1;

    /// <summary>The game's flag 0x30002: the next stage load follows a miss -- no intro, a plain fade in. Level.cs clears it.</summary>
    public bool CameFromMiss;

    /// <summary>SMS pass 119: the stage he just left (its scene path; null = a plain start) and whether a shine sent him
    /// (MSF_GOT_SHINE_IN_PREV_STAGE). Mario's ExitLevel exit and the pause menu's Exit Area set them; the next level starts him at its
    /// SmsReturnSpot for that stage in the gate-out demo and skips its intro. Mario clears them once used. Not saved -- the run's.</summary>
    public string ReturnFromScene;
    public bool ReturnWithShine;

    // ------------------------------------------------------- the M gate -> stage hand-off (SMS pass 127, TApplication::mNextArea) --

    /// <summary>The stage a gate opened on (its SmsStageInfo: the level, its episodes, the select screen's art), carried through the episode
    /// select and the character select to the level. Set by Mario's warp-in; the next gate replaces it. Not saved -- the run's.</summary>
    public SmsStageInfo PendingStage;
    /// <summary>The episode the select screen picked for <see cref="PendingStage"/> (0-based; -1 = not picked yet).</summary>
    public int PendingEpisode = -1;
    /// <summary>MSF_EPISODE: the episode the level runs (0-based; -1 = none -- a level run on its own shows everything). The select screen sets
    /// it as the game does (TSelectDir::direct); SmsEpisodeOnly nodes read it.</summary>
    public int Episode = -1;
    /// <summary>The screen the next scene fades in from (the select screen leaves white behind it, TSelectDir's startWipe(0xf) with the white
    /// fader); null = the scene's own start. Whoever starts clears it.</summary>
    public Color? FadeInFrom;
    /// <summary>SMS pass 157: the stage King Boo's rematch was entered from (the casino's scene path, SmsRematchExit) -- for the arena and a way back;
    /// null = the arena was opened on its own. Not saved -- the run's.</summary>
    public string RematchFrom;
    /// <summary>SMS 346: the stage Petey Piranha SWALLOWED him in (his room's scene path, SmsPeteySwallow) -- his cave reads it (the black before the drop
    /// through its roof, SmsPeteyCaveIntro) and it is a way back for later; null = the cave was opened on its own. Not saved -- the run's.</summary>
    public string SwallowedFrom;
    /// <summary>SMS 242: the Level Select screen the current level was picked on (its scene path). Null = the level was run on its own. Not saved -- the run's.
    /// 266: the level's WAY BACK is <see cref="LevelWayBack"/> (this when <see cref="AfterLevelScene"/> is not set).</summary>
    public string LevelSelectScene;
    /// <summary>SMS 266: where a finished level goes -- a Shine's exit, the pause menu's Exit Area, the game over's Continue, when they have no
    /// destination of their own. The Level Select writes it on a pick from its AfterLevelScene knob (the Player Select by default: the demo's
    /// round is character -> level -> play -> character -> level ...). Empty = back to the Level Select it was picked on. Not saved -- the run's.</summary>
    public string AfterLevelScene;
    /// <summary>The scene a finished level returns to: <see cref="AfterLevelScene"/>, else <see cref="LevelSelectScene"/>, else "" (the level was
    /// run on its own: the callers reload it, the Plaza's decideNextStage).</summary>
    public string LevelWayBack => !string.IsNullOrEmpty(AfterLevelScene) ? AfterLevelScene : LevelSelectScene ?? "";
    /// <summary>SMS 288: the menus cut down for a recording (Jaysonn's video: no Yoshi on the Player Select, only King Boo on the Level Select). The
    /// Player Select's VideoMode knob writes it as that screen loads (on or off), so the Level Select reached through it follows with its VideoLevels.
    /// Not saved -- the run's.</summary>
    public bool VideoMode;

    /// <summary>The card save's write (TFlagManager::saveSuccess): the pause menu's SAVE, a shine's "Save and ...", a blue coin's "Save and Continue".</summary>
    public void SaveNow() => Save();

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.F8)
            ClearSave();
    }

    public void ClearSave()
    {
        _collectedBlueCoins.Clear();
        _collectedShines.Clear();
        using (var dir = DirAccess.Open("user://"))
            if (dir != null && dir.FileExists("save_data.json")) dir.Remove("save_data.json");   // no file: the card save reads "New" (pass 124)
        HasSaveFile = false; SavedShineCount = 0;
        GetTree().ReloadCurrentScene();
    }

    /// <summary>262: TFlagManager::restore() -- the game over's "Continue" (MarDirectorDirect.cpp 386) puts the flags back to the last save: the
    /// shines and blue coins taken since are gone again (the file on disk unchanged; no file = nothing). The lives are the Miss state's (-1: a new
    /// game's next time).</summary>
    public void RestoreFromSave()
    {
        _collectedBlueCoins.Clear();
        _collectedShines.Clear();
        HasSaveFile = false; SavedShineCount = 0;
        Load();
    }

    private void Save()
    {
        var coinArray = new Godot.Collections.Array();
        foreach (var id in _collectedBlueCoins)
            coinArray.Add(id);

        var shineArray = new Godot.Collections.Array();
        foreach (var id in _collectedShines)
            shineArray.Add(id);

        var data = new Godot.Collections.Dictionary { ["blue_coins"] = coinArray, ["shines"] = shineArray };

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
        if (file != null)
        {
            file.StoreString(Json.Stringify(data));
            HasSaveFile = true; SavedShineCount = _collectedShines.Count;   // the bookmark follows the file
        }
    }

    private void Load()
    {
        if (!FileAccess.FileExists(SavePath)) return;

        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        if (file == null) return;

        var json = new Json();
        if (json.Parse(file.GetAsText()) != Error.Ok) return;

        if (json.Data.AsGodotDictionary() is Godot.Collections.Dictionary data)
        {
            if (data.TryGetValue("blue_coins", out var coinsVar))
                foreach (var coin in coinsVar.AsGodotArray())
                    _collectedBlueCoins.Add(coin.AsString());
            if (data.TryGetValue("shines", out var shinesVar))
                foreach (var shine in shinesVar.AsGodotArray())
                    _collectedShines.Add(shine.AsString());
        }
        HasSaveFile = true; SavedShineCount = _collectedShines.Count;
    }

}
