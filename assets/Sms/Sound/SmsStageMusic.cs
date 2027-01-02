using Godot;

/// <summary>
/// SMS 241: a stage's music, started as the game starts it (System/MSoundMainSide.cpp, MSMainProc::setMSoundEnterStage): every secret course --
/// stages 46-51, coro_ex0-5; the Hillside Cave Secret is 47 (coro_ex1), the Secret of Ricco Tower 48 (coro_ex2) -- has demoBgm = stageBgm =
/// MSD_BGM_EXTRA (k_ex.com, the Secret Course theme) with flags 0: startStageEntranceDemo starts it the moment the start camera's pan begins, the
/// pan's end neither stops it (flags bit 8) nor fades it (bit 4), and startStageBGM, when Mario takes control, does not start it again (bit 2), so
/// the one play carries straight on into the course and loops as the sequence loops (the WAV's loop region, assets/Sms/Sound/Music/MSD_BGM_EXTRA.wav:
/// a 6.8-s intro, then 82.3 s round and round). Put this on an AudioStreamPlayer in the level with the theme as its stream: it plays on the Music
/// bus at the boss themes' level (SmsActorSound.MusicDb; MSBgm plays BGMs at 0.75 of full) unless SmsActorSound.Music is off, and the miss, the
/// game over and the shine get cut it with every other music player (SmsActorSound.StopAllMusic), as MSBgm::startBGM's jingles cut every BGM; the
/// stage reloads after a miss, so it starts over with the course. Its level is the music slots' (SmsActorSound): MusicDb plus the sound table's
/// volume for the sound named by the stream's file (MSD_BGM_EXTRA: 100 of 127), the file itself on the boss theme's normalisation (level225.py) so
/// the game's balance between the themes holds.
///
/// SMS 377: IT LOOPS, WHATEVER SONG IS ON THE NODE (Jaysonn, having put his own song on the cave's player: "music needs to loop (i chnaged the
/// song)"). The game's themes loop by the loop region in their WAVs. A song put on the node by hand -- an MP3 or an Ogg, which Godot imports
/// with Loop off, or a WAV with no loop region -- played once and the level went silent (the cave's, 130 s long: silent from 2 min 10 s). With
/// Loops on (the game's way: a stage's music goes round) such a stream is made to loop when the level loads: its own loop is switched on, from
/// its end back to its start, and a stream that has no loop to switch on is started again when it ends. A stream that loops already is left
/// as it is. That is always right for a song that is one time round; A SONG WITH AN ENDING IN THE FILE (most rips: the tune twice and a last
/// chord or a fade) would play its ending every time. For such a one the node can hold THE LOOP'S OWN REGION, measured on that file
/// (tools: song_loop.py): LoopFromSeconds and LoopToSeconds, and LoopRegionOf, the file's name without its ending. As the play reaches
/// LoopToSeconds it goes back to LoopFromSeconds, by as much later as it was late, so the beat holds: the ending is never heard. The region is
/// used only while the stream on the node is the file it names -- put another song on the node and it loops end to start until it has been
/// given a region of its own.
/// Readouts for the drives: LoopsWholeFile, RegionOn, LoopsMade, LastLoopAt, LastLoopTo, RestartsMade.
/// </summary>
public partial class SmsStageMusic : AudioStreamPlayer
{
    /// <summary>The game's: demoBgm == stageBgm with flags 0 -- the theme starts as the level loads, through the intro pan. Off = nothing plays
    /// until something calls Play().</summary>
    [Export] public bool PlayOnLoad = true;

    /// <summary>Use the music slots' level -- SmsActorSound.MusicDb + the sound table's volume for the stream's sound -- as this player's volume;
    /// off = the volume_db set on the node.</summary>
    [Export] public bool ActorSoundLevel = true;

    [ExportGroup("The loop (377)")]
    /// <summary>377: a stage's music goes round. On: a stream with no loop of its own (an MP3 or an Ogg imported with Loop off, a WAV with no
    /// loop region) is made to loop, end to start. Off: the stream is played as it was imported (once, if it has no loop).</summary>
    [Export] public bool Loops = true;
    /// <summary>377: the file the loop's region below was measured on -- the stream's file name without its ending (M&amp;L2 Boss Battle Theme).
    /// The region is used only while that file is the node's stream; empty = no region.</summary>
    [Export] public string LoopRegionOf = "";
    /// <summary>377: where the play goes back to, in seconds from the file's start.</summary>
    [Export] public double LoopFromSeconds = 0.0;
    /// <summary>377: where it goes back from (before the song's ending begins). 0 = no region: the whole file, end to start.</summary>
    [Export] public double LoopToSeconds = 0.0;

    /// <summary>377, for the drives: this node switched the stream's own loop on (the whole file); the region is in use; how often the play
    /// has gone back over the region, from where and to where the last time; how often a stream with no loop of its own was started again.</summary>
    public bool LoopsWholeFile { get; private set; }
    public bool RegionOn { get; private set; }
    public int LoopsMade { get; private set; }
    public double LastLoopAt { get; private set; }
    public double LastLoopTo { get; private set; }
    public int RestartsMade { get; private set; }

    private ulong _loopedAtMs;

    public override void _Ready()
    {
        Bus = SmsActorSound.MusicBus;
        string sound = Stream != null ? System.IO.Path.GetFileNameWithoutExtension(Stream.ResourcePath) : "";
        if (ActorSoundLevel) VolumeDb = SmsActorSound.MusicDb + SmsActorSound.LevelDb(sound);
        SetUpLoop(sound);
        if (!PlayOnLoad || !SmsActorSound.Music || Stream == null) return;
        Play();
        if (SmsActorSound.DebugPrint) GD.Print($"[SMS stage music] {Name}: {sound} ({Stream.GetLength():F1} s) on the {Bus} bus at {VolumeDb:F1} dB");
    }

    /// <summary>377: the stream is made to go round (see the class note). Called once, as the level loads.</summary>
    private void SetUpLoop(string sound)
    {
        SetProcess(false);
        if (!Loops || Stream == null) return;
        double len = Stream.GetLength();
        // the whole file, by the stream's own loop where it has one to switch on
        switch (Stream)
        {
            case AudioStreamMP3 mp3: if (!mp3.Loop) { mp3.Loop = true; LoopsWholeFile = true; } break;
            case AudioStreamOggVorbis ogg: if (!ogg.Loop) { ogg.Loop = true; LoopsWholeFile = true; } break;
            case AudioStreamWav wav:
                if (wav.LoopMode == AudioStreamWav.LoopModeEnum.Disabled && len > 0.0)
                {
                    wav.LoopBegin = 0; wav.LoopEnd = Mathf.Max(1, (int)System.Math.Round(len * wav.MixRate));
                    wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward; LoopsWholeFile = true;
                }
                break;
        }
        // any other kind of stream has no loop to switch on: it is started again when it ends (Stop() does not raise Finished: the cuts hold)
        Finished += OnFinished;
        // the loop's own region: only for the file it was measured on
        RegionOn = LoopRegionOf.Length > 0 && string.Equals(LoopRegionOf, sound, System.StringComparison.OrdinalIgnoreCase)
            && LoopFromSeconds >= 0.0 && LoopToSeconds > LoopFromSeconds + 1.0 && (len <= 0.0 || LoopToSeconds < len);
        SetProcess(RegionOn);
        if (SmsActorSound.DebugPrint)
            GD.Print($"[SMS stage music] {Name}: {sound} loops{(LoopsWholeFile ? " (its own loop switched on: end to start)" : "")}"
                + (RegionOn ? $", over its region {LoopFromSeconds:F3} to {LoopToSeconds:F3} s of {len:F1} s" : LoopRegionOf.Length > 0 ? $"; the region on the node is {LoopRegionOf}'s and is not used" : ""));
    }

    private void OnFinished()
    {
        if (!Loops || Stream == null || !SmsActorSound.Music) return;
        Play(); RestartsMade++;
        if (SmsActorSound.DebugPrint) GD.Print($"[SMS stage music] {Name}: ended, started again ({RestartsMade})");
    }

    /// <summary>377: the region's loop. The stream's position is how far the mixer has read it: what lies before that is already on its way
    /// out, so the play goes back by exactly the region's length and no beat is lost or doubled.</summary>
    public override void _Process(double delta)
    {
        if (!RegionOn || !Playing || StreamPaused) return;
        if (Time.GetTicksMsec() - _loopedAtMs < 250) return;       // the position still reads the old place until the next mix
        double at = GetPlaybackPosition();
        if (at < LoopToSeconds) return;
        double to = LoopFromSeconds + (at - LoopToSeconds);
        Seek((float)to);
        LoopsMade++; LastLoopAt = at; LastLoopTo = to; _loopedAtMs = Time.GetTicksMsec();
        if (SmsActorSound.DebugPrint) GD.Print($"[SMS stage music] {Name}: loop {LoopsMade}: {at:F3} s -> {to:F3} s");
    }
}
