using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// SMS pass 157: KING BOO as the REMATCH fights him (KINGBOO_REMATCH_gdoc.txt) -- the arena's own actor, apart from the casino's
/// SmsBossTelesa (the roulette fight stays as it is). This pass is his ENTRANCE: hidden until <see cref="Spawn"/>, then the appear clip, the
/// laugh clip with the long laugh (MSD_SE_BS_TELESA_V_LAUGH1), and the wait loop -- hovering (HoverBob), turning to face Mario (FaceMario),
/// the soft glow and the twinkle at his body (the casino boss's GlowFx / ChikaFx, "a slight glow on him throughout"), the blink loop on his
/// eyes (btelesa_twait's 150-frame table), the ghost's screen mix at GhostOpacity. Pass 158: HIS HIT POINTS -- a thrown Bomb Boo bursting on him
/// (SmsBombBoo; 159: SWUNG into his body's hit cylinder, HitRadius / HitBelow / HitAbove) is <see cref="TakeHit"/>: a point off, the hit clip
/// with a full turn about himself (the doc's hurt flip, until its own animation comes), a flash, more solid (OpacityPerHit); at none left the
/// down clip and he is gone (Defeated).
/// Pass 162: THE TELEPORTS AND THE LICK (the doc: "quick and light... teleports between spots... does not walk"; "he teleports directly in front of
/// Mario and licks, with half a second of wind-up before it lands. The wind-up is the whole tell and a jump clears it"). While he waits a gap runs
/// down (GapAtStart at the first hit point to GapAtLastHit at the last, +- GapJitter: the doc's pace, shorter per hit); at its end a MOVE: he
/// VANISHES (the hide clip -- its hop up -- under a fade of TeleportOutSeconds, MSD_SE_BS_TELESA_DISAPPEAR), and ARRIVES somewhere else (a fade in
/// of TeleportInSeconds, settling down TeleportInDrop, the appear voice): usually LickDistance in front of Mario, facing him, at LickHeight over the
/// floor, for the LICK; by RepositionChance just another spot of the arena (SpotRadius about its middle, SpotMinFromMario to SpotMaxFromMario from
/// Mario) and a half gap. The lick is a casino clip (LickClip: btelesa_roll, the roulette spin, at LickClipSpeed): he rears up with the tongue
/// raised overhead (the tell, MSD_SE_BS_TELESA_V_ROLL), then plunges as the tongue WHIPS across the front of him, left to right, low -- the wet whip
/// (163: Jaysonn; 162 had re-aimed the tongue onto Mario, which looked wrong) -- with the tongue a bit longer than the clips have it
/// (<see cref="SmsTongueStretch"/>, TongueStretch). The HIT: over the whip's front crossing (clip frames LickHitFromFrame..LickHitToFrame,
/// MSD_SE_BS_TELESA_LICK at its start) any tongue joint, or the point between two, inside Mario's damage cylinder (42 u across, 130 u tall from his
/// feet) grown by LickThickness is the plain hit -- Mario.TakeDamage with the common enemy profile, the knockdown -- once per lick; the whip comes
/// through at Mario's legs from LickHeight (the tip skimming the floor), so a jump at the tell clears it. The clip is cut at LickEndFrame for the wait; AfterLickSeconds later he
/// vanishes to another spot and the gap runs again. He can be hit by a swung Bomb Boo while he waits AND through the lick (the hit breaks the lick
/// off: the hurt as before); not while he is between spots.
/// Pass 164: THE BOOLOSSUS SMASH (the doc's attack 2: "Crown glows white. A Boolossus falls from above Mario and tries to slam down on him. On landing it
/// splits into 15 Boos that spread out as a shockwave, then vanish after one second"). A move is now one of three (the doc's near-random pick):
/// a hop to another spot (RepositionChance), else an attack by weight (166; 164 had a SmashChance). The smash is made where he stands: the laugh clip
/// (SmashClip, the second laugh voice) with his CROWN SHINING the attack's colour (the doc: white for the smash; 165, Jaysonn: "king boo's crown should
/// glow the color listed in the doc to show that's the attack he's using ... a shiny glow, not a light-bulb glow") -- the crown shader's shine
/// (crown_glow / crown_glow_k: the sphere map's highlights sliding over it and a rim, in the colour), its colour register, SPARKLES at the crown (the
/// twinkle stars in the colour, CrownSparkles) and a faint halo (CrownGlowSize), all flashing up at the activation (CrownFlashSeconds) and then pulsing,
/// quicker and quicker, through SmashTellSeconds, the tell, then held -- then the Boolossi: 165, SmashCount of them (three), SmashStagger apart, each the Boolossus scene (SmashScene:
/// <see cref="SmsBoolossus"/>, its own knobs) DIVING in at Mario from its own direction (SmashSpreadDeg apart about a random first; from where King
/// Boo stands when SmashFromKingBoo) and running on its own (the dive, the slam, the wave of Boos); he watches SmashWatchSeconds past the last, the
/// crown dark again, and the wait and the gap run again. A swung Bomb Boo hits him through the tell (the smash is called off; Boolossi already out
/// carry on). The lick has no crown colour (the doc).
/// Pass 166: GHOST LIGHTNING (the doc's attack 3: "Crown glows red. Two walls of lightning close in on Mario from either side and try to squash him.
/// Three times in a row, fast"). The attacks are picked by WEIGHT now (LickWeight / SmashWeight / LightningWeight; the doc: near-random), a hop first by
/// RepositionChance. The lightning is made where he stands: the crown RED (LightningCrownColor) through LightningTellSeconds with the laugh, then an
/// <see cref="SmsGhostLightning"/> about Mario (its own knobs: the walls, the three squeezes, the shock) watched to its end, LightningWatchSeconds more,
/// the crown dark, the wait and the gap. A swung Bomb Boo hits him through it (the walls go). The faces and the other attacks are
/// later passes; the animations another hand's. The model is the casino boss's (btelesa.glb at 1 / 74.44) with its shader materials
/// (BossTelesaBody/Crown/Ha/Mouth.tres: opacity, tint, mask_k, base_tex), copied per instance. Signals: Spawned (the appear starts), Laughed
/// (the laugh starts), ReadyForFight (the wait begins -- the fight may start), Hit, Defeated; 162: Teleported (he has arrived somewhere), LickStarted
/// (the wind-up), Licked(hit) (the whip has passed, with whether it got him); 164: SmashStarted (the tell), Smashed(hit) (the Boolossus has landed); 166:
/// LightningStarted (the tell), LightningSqueezed(hit) per squeeze.
/// Pass 167: GHOST BREATH (the doc's attack 4: "Crown glows frosty blue. He blows cold breath in a sweep across the arena, left to right or right to left. A
/// hit freezes Mario for one second"; "the one reaction Sunshine does not have ... the one second freeze is a new state"). Made where he stands: the crown
/// FROSTY BLUE (BreathCrownColor) through BreathTellSeconds as the casino spit clip rears his head back, the body turning from Mario toward the side the
/// sweep starts from (the tell shows the way), then the thrust -- the clip held at it -- and the COLD out of his mouth (<see cref="SmsGhostBreath"/>, its own
/// knobs: the stream of mist that rolls along the floor, the sweep, the hit) sweeping through SweepDeg over SweepSeconds with his body turning with it,
/// from Mario's left or right (SweepWay). The hit is the FREEZE: Mario.SmsFreezeFor(FreezeSeconds) -- the kick freeze's skip of his move held for the
/// doc's second with his pose held and the frost fog on him, no HP -- and the ICE about him (<see cref="SmsIceBlock"/>) that shatters as he thaws; the
/// cold hugs the floor, so a jump as it reaches him clears it. BreathWatchSeconds after the sweep, the wait and the gap (the cold still rolling). A swung
/// Bomb Boo hits him through it (the breath cuts off). Signals BreathStarted (the tell), Breathed(hit) (the sweep is over).
/// Pass 168: FIREBALLS (the doc's attack 5: "Crown glows red. Fireballs shoot off in random directions and bounce off the arena walls. They shrink as
/// they travel and fade out"; the hit "the burn ... fireDown on the profile": Mario.SmsDamageProfile.Fire). Made where he stands: the crown RED-ORANGE
/// (FireballCrownColor; the lightning's red is deeper -- the doc has both red) through FireballTellSeconds as the spit clip rears, then the thrust (the
/// clip held at it) and -- 172, Jaysonn: "more like molten lava balls ... from the crown popping a few out at once" -- POPS of LAVA BALLS out of the CROWN
/// (<see cref="SmsFireballs"/>, its own knobs: the pops and how many each, the lob, where they come down about Mario, the size, the life, the roll, the
/// bounces, the burn), FireballPopSeconds apart, facing Mario throughout; FireballWatchSeconds after the last pop, the wait (the balls rolling on their
/// own). A swung Bomb Boo hits him through it (the balls fizzle out). Signals FireballsStarted (the tell), FireballsShot (the last pop is out),
/// FireballBurned (a ball got Mario), FireballsDone(burns) (the last ball has died).
/// Pass 169: GHOST WIND (the doc's attack 6: "Crown glows pink, for now. Tornados come at Mario and fling him around the arena"; the hit "knocked back and
/// flung": the port's fling since pass 94, Mario.SmsThrowMario -- the Cataquack's). Made where he stands: the crown PINK (WindCrownColor) through
/// WindTellSeconds with the laugh, then <see cref="SmsGhostWind"/> (its own knobs: the tornados' count, where they rise, their speed and turning, their
/// life; the funnel; the fling) -- TornadoCount tornados rising out of the floor away from Mario and coming at him for TornadoSeconds -- watched
/// WindWatchSeconds, then the wait (the tornados hunting on their own). A swung Bomb Boo hits him through it (the tornados dissipate). Signals WindStarted
/// (the tell), WindSpawned(count), Flung (a tornado got Mario), WindDone(flings).
/// Pass 177 (Jaysonn: "make king boo do his flip when hurt like in the normal fight" / "every 3 hits king boo will make a copy of himself like in luigis
/// mansion 3 ... mario has to hit the real one for it to do any damage. this king boo however tends to stay away and more known to throw attacks not as fast
/// or commonly"): the HURT is the casino boss's tumble (HurtClip btelesa_damage at HurtClipSpeed: head over heels, down and back up) -- and as he recovers
/// from every CopyEveryHits-th hit a COPY splits off (a flash; a duplicate of this node, IsCopy, fading in at a far spot, laughing; MaxCopies out at once).
/// A copy looks and moves like him, keeps CopyMinFromMario from Mario, waits CopyGapScale longer and only THROWS (the lava balls / the breath, at
/// CopySpeedScale). HitPoints 9. His defeat takes his copies with him (DismissCopy: a laugh, a fade). Every King Boo is in the group sms_rematch_boo (the
/// Bomb Boos' targets); only the real one in sms_rematch_boss. Signals CopyMade(copy), CopyHit(copy); readouts IsCopy, Original, CopiesAlive, CopiesMade, Copies.
/// Pass 178 (Jaysonn: "the king boo should not disappear thats fake he should just take a hit and then vanish to a new spot ... once we hit king boo 3 more
/// times there's 3 of them ... a way to tell them apart ... every time king boo gets hit he should be teleporting away once the hit animation is done to
/// give the fight a 'reset' feel"): a hit on a COPY is the same tumble and no damage (CopyHit); MaxCopies 2 (three of him by the sixth hit); the TELL
/// (CopyTell: the copy's crown CopyCrownColor instead of gold, or no fangs, or both, or none); and after every hurt -- his and a copy's -- the teleport to
/// another spot with a full gap there (TeleportAfterHit).
/// 285 (Jaysonn: "one where he throws the slot machine as the first attack ... the vibe of 'I don't want Mario to use a machine or King Boo to use the machine'"):
/// THE SLOT MACHINE THROW, his OPENER every fight -- the casino's machine rises out of the floor with him at the fight's start, hangs in his magic before him with
/// its reels spinning to a jackpot, and his first move lifts it over his head and HURLS it at Mario: an arc, a tumble, a gold ring on the floor, the crash --
/// the frame in shards, the three reels rolling off across the arena, a jackpot of coins (SmsSlotThrow). Then the roster as before (SlotThrowWeight 0 = never again).
/// 313 (Jaysonn: "an desperatio attack in the final phase would be very cool as a all three cordinated attack ... an ultimate attack for the final phase. that
/// happens rarely but is triggered before the final hit if it hasent happened yet"): THE ULTIMATE -- in the final phase (UltimateFromHp hit points left, three of
/// him) the real one and both fakes do one big attack together, once a fight: by UltimateChance each move of his, and for certain straight out of the tumble of
/// the hit that leaves him UltimateForceAtHp. He begins it (BeginUltimate) and a node of its own runs it (<see cref="SmsUltimate"/>; the kinds:
/// <see cref="SmsUltimateBigOne"/>, 315's <see cref="SmsUltimateGiant"/>, 322's <see cref="SmsUltimatePainting"/>) through the Ult hooks here, as the split's cutscene runs through its own; his phase through it is Ultimate. UltimateTest
/// starts a fight in the final phase with the ultimate his first move. Signals UltimateStarted(kind), UltimateEnded(aborted).
/// 331 (Jaysonn: "what about an ult for just the solo phase? after the seocnd hit he does an ultimate attack" ... "i kinda like the boo snake lets make
/// it and see how it feels"): PHASE 1 has a special of its own too, once a fight, straight out of the tumble of the hit that leaves him SoloAtHp:
/// THE BOO SNAKE (<see cref="SmsUltimateSnake"/>; SoloOn, SoloAtHp, SoloTest and the Snake knobs) -- he alone, run by the same node and hooks.
/// </summary>
public partial class SmsKingBooRematch : Node3D
{
    /// <summary>The ghost's screen mix (the casino boss's GhostOpacity; the game's ghost is 0.588).</summary>
    [Export(PropertyHint.Range, "0.1,1,0.01")] public float GhostOpacity = 0.72f;
    /// <summary>198 (Jaysonn: "a setting for King Boo's animations to blend together a little better?"): every clip change CROSS-FADES over this long -- the pose he is in
    /// melts into the new clip's first frames (the wait into the laugh, the laugh into the dive, the hurt tumble into the wait, the laugh's own loop) instead of the
    /// game's hard cut between bcks. 0.25 s reads as one body moving; 0 = the hard cut as before; over 0.4 the quick clips (the hit, the lick's thrust) go mushy.</summary>
    [Export(PropertyHint.Range, "0,0.6,0.05")] public float ClipBlendSeconds = 0.25f;
    /// <summary>The glow quad's strength (x his opacity) and whether the twinkle stars show.</summary>
    [Export(PropertyHint.Range, "0,2,0.05")] public float Glow = 0.9f;
    [Export] public bool Twinkle = true;
    /// <summary>The hover: he bobs this many metres up and down over this many seconds (0 = still).</summary>
    [Export] public float HoverBob = 0.35f, HoverBobSeconds = 2.4f;
    /// <summary>173 (Jaysonn: "king boo sits kinda low and his tongue is going into the stage"): he hovers this many metres HIGHER than where he was put
    /// in the scene -- at the spawn, at every spot he teleports to (the lick's own LickHeight is not touched). 0 = as placed.</summary>
    [Export] public float HoverLift = 4.5f;   // 3 m left the tongue's tip 0.8 m into the floor; 4.5 puts it about 0.75 m over it (the bob is 0.35)
    [ExportGroup("The intro (174)")]
    /// <summary>174 (Jaysonn: "king boo appears just like the casino fight, laughs and then goes underground and the fight starts"): the intro's SURFACE --
    /// he rises out of the floor (from IntroSinkDepth under it, over IntroRiseSeconds, the appear clip and voice, as the casino boss surfaces from his table),
    /// LAUGHS for IntroLaughSeconds (the laugh clip looping, the long laugh voice), SINKS back (over IntroSinkSeconds, the vanish voice) and is hidden. The
    /// fight then starts with SpawnRising: up out of the floor at his spot over SpawnRiseSeconds, no second laugh.</summary>
    [Export] public float IntroRiseSeconds = 1.6f, IntroLaughSeconds = 3f, IntroSinkSeconds = 1.1f, IntroSinkDepth = 7f, SpawnRiseSeconds = 1.2f;   // 186: the laugh 3.4 -> 4.6 (the chuckle's run); 193 (Jaysonn: "the laugh doesn't have to be that long"): 4.6 -> 3 (192's climb runs over whatever the length is)
    /// <summary>182 (Jaysonn: "during the intro king boo gets stuck on the floor for a second; make the appear animation clean and smooth"): the appear clip
    /// (btelesa_appear, 0.97 s) is itself a LEAP -- the body spins up from 17 m under the node to 11 m over it by 0.33 s and lands back at the node by 0.6 s --
    /// and 174's node, lerping up from 7 m under the floor meanwhile, let the body pop out, fall back under the stone and sit at floor level for half a second
    /// before the lerp caught up. Now the node waits AT the hover height and the clip's own leap is the rise: the body comes up from 9 m under the floor and
    /// lands at the hover in one arc, the clip at IntroAppearClipSpeed (0.6: 1.6 s), its overshoot over the hover damped by RiseLeapDamp (0 = the clip's full 11 m
    /// leap, 1 = none: the node moves down to meet it). The same at the fight's spawn. IntroRiseSeconds / SpawnRiseSeconds only time the old lerp when the clip
    /// is missing.</summary>
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float IntroAppearClipSpeed = 0.6f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float RiseLeapDamp = 0.6f;
    /// <summary>296 (Jaysonn: "can you make king boo appearing from the ground look a bit more smooth?"): the rise's PATH. Measured (riseprobe296): 198's
    /// cross-fade had been melting the tell's wait pose into the appear clip, so he showed WHOLE IN MID-AIR at the hover height, dipped 2.4 m and leapt -- he
    /// never came out of the floor at all -- and 182's damp bent the leap's speed where the body passed the hover (30 m/s to 16 in a frame going up, 13 to 22
    /// coming down, then the clip's hard bounce under it). Now the appear clip CUTS in (he is under the stone: nothing to blend from) and his body follows a
    /// smooth path, the node placed against the clip's own lift each frame as the pose is applied (the player's mixer_applied: no frame of lag): from
    /// RiseStartDepth under the floor (5 m: the top of his head just under the stone), SWELLING up out of the glow for a tenth of a second, launching (the
    /// floor's burst as he does; the body out of the stone in about fourteen frames -- the clip's own start crossed it in four, at 86 m/s), slowing into the
    /// top of the leap (the clip's 11 m over the hover less RiseLeapDamp, as before), floating back down, a soft dip of RiseSettleDip m under the hover as the
    /// crown lands on him, and up to rest -- no corner in its speed anywhere. The clip's spin, stretch and crown play as they did and when they did: the rise
    /// is as long as it was (IntroFixedSeconds, the music's cue untouched). The fight's spawn and the ambush's eruption rise the same way. Off = 182's leap as
    /// the clip plays it (still cut in, never cross-faded).</summary>
    [Export] public bool RiseSmooth = true;
    [Export(PropertyHint.Range, "3,12,0.1")] public float RiseStartDepth = 5f;
    [Export(PropertyHint.Range, "0,2,0.05")] public float RiseSettleDip = 0.5f;
    /// <summary>The laugh clip carries his body 3.6 m up over his node (the crown 9.6): through the intro's laugh the node is lowered by that (smoothed over
    /// IntroLaughHoldSeconds, so the clip's own bounce stays) and his body laughs at the hover height, where it rose to.</summary>
    [Export] public bool IntroLaughBodyHeld = true;
    [Export] public float IntroLaughHoldSeconds = 0.35f;
    /// <summary>180 (Jaysonn: "in the cutscene when king boo goes down use the animation of him hiding, and give it effects, let's make it look good"): the
    /// intro's sink is his HIDE clip (IntroDiveClip, btelesa_hide: the body leaps 6 m up and plunges 10 m down through the floor in 0.72 s) at IntroDiveClipSpeed,
    /// the node held at the laugh height -- with effects: a burst of his twinkle stars at the top of the leap (DiveSparkles), his glow swelling DiveGlowBoost x
    /// through the leap, and as the body comes down to DiveSplashAt over the floor a FLASH of light on the stone (DiveFlashSize m, DiveFlashSeconds), a RING of
    /// ghost mist racing out along the floor (DiveRingPuffs), a SPLASH of it thrown up (DiveSplashPuffs), a shock ring (DiveShockRing), the camera kicked (DiveShake)
    /// and the vanish voice at that moment; everything in DiveColor. "" = 174's plain sink (the wait clip lowered over IntroSinkSeconds).</summary>
    [Export] public string IntroDiveClip = "btelesa_hide";
    [Export(PropertyHint.Range, "0.3,2,0.05")] public float IntroDiveClipSpeed = 0.85f;
    [Export(PropertyHint.Range, "0,120,1")] public int DiveSparkles = 80, DiveRingPuffs = 44, DiveSplashPuffs = 36;
    [Export] public float DiveSplashAt = 2.2f, DiveFlashSize = 16f, DiveFlashSeconds = 0.45f, DiveShake = 0.6f;
    /// <summary>181: the flashes' and the rise glow's brightness over the colour (an additive quad brighter than its texture: 1 = the colour as is; the first shots' flashes
    /// read as a faint ring on a 6 m ghost).</summary>
    [Export(PropertyHint.Range, "0.5,4,0.1")] public float FlashBoost = 1.8f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float DiveGlowBoost = 2.5f;
    [Export] public bool DiveShockRing = true;
    [Export] public Color DiveColor = new Color(0.8f, 0.7f, 1f);
    [ExportGroup("The rise and the teleports (181: effects)")]
    /// <summary>181 (Jaysonn: "we also need effects of him coming from the ground; we basically want everything to have some type of effect, make it flashy"): the
    /// RISES -- the intro's surface and the fight's spawn -- from the rise's start a GLOW pulses on the stone where he will come up (RiseGlowSize m at RiseGlowHz,
    /// growing) with wisps of ghost mist seeping up out of it (RiseWisps a second), and as the body breaks the floor (its middle RiseBreakAt m under it) the
    /// dive's splash in reverse: a FLASH there, a SHOCK RING, a RING of mist along the floor, a SPLASH of it thrown up, the camera kicked (RiseShake), his glow
    /// swelling RiseGlowBoost x and settling, and twinkle stars SHED off his body till he is up (RiseSparkles a second; 182: flung out and down, falling, not 181's column up past his crown). The TELEPORTS (TeleportFx) -- a
    /// poof of ghost mist and a burst of stars at his body as he fades out, and a flash, a poof and stars where he fades in (a copy's arrival, the found-out copy's
    /// fade and his split the same), TeleportPuffs / TeleportSparkles each, TeleportFxScale against the dive's sizes. All in DiveColor. Off: 174's bare rises
    /// and 162's bare fades.</summary>
    [Export] public bool RiseFx = true;
    /// <summary>The TELL before a rise: the glow and the wisps alone on the stone this long before the appear clip starts and he comes up (the appear clip's own first
    /// fifth of a second rushes the body up from 23 m under; without the tell the glow had 0.19 s). 0 = he comes up at once.</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float RiseTellSeconds = 0.7f;
    [Export] public float RiseGlowSize = 14f, RiseGlowHz = 3f, RiseBreakAt = 2.2f, RiseShake = 0.5f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float RiseGlowBoost = 2f;
    [Export(PropertyHint.Range, "0,120,1")] public int RiseWisps = 30, RiseSparkles = 50;
    [Export] public bool TeleportFx = true;
    [Export(PropertyHint.Range, "0,80,1")] public int TeleportPuffs = 20, TeleportSparkles = 30;
    /// <summary>182: the arrival's stars (they clustered at his crown -- Jaysonn: "not a fan of the crown sparkle effect"); off = the flash and the poof alone.</summary>
    [Export] public bool TeleportInStars = false;
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float TeleportFxScale = 1f;
    [ExportGroup("The end: the defeat and the Shine (183)")]
    /// <summary>183 (Jaysonn: "lets do the ending of the fight also spawning the shine and such"): his DEFEAT and the SHINE. The last hit's hurt ends in the down clip
    /// (btelesa_down, 3.3 s: a spinning tumble that climbs 2.6 m by its end) with DeathFx -- his body blinking the hurt flash (DeathBlinkHz), ghost mist boiling off
    /// him (DeathMist alive) and twinkle stars shed off him (DeathSparkles alive), his glow swelling to DeathGlowBoost x, the crown flaring white, quicker and quicker,
    /// the camera rumbling (DeathRumble every 0.4 s), the node SINKING DeathSink m so the tumble ends low -- and at the clip's end he BURSTS: a flash DeathFlashSize m across, a shock ring on the floor under him, a
    /// poof of DeathPuffs and a burst of DeathStars (DeathFxScale x the dive's sizes), the camera kicked (DeathShake), an afterglow fading over
    /// DeathAfterglowSeconds where he was; Gone, Defeated (the supply stops). ShineDelaySeconds after the burst -- 223: after his effects are OUT (ShineAfterDeathFx: the
    /// afterglow is the last, 2.5 s) -- the SHINE, and the cut to the death camera with it: the ShineScene (empty =
    /// res://shine_sprite.tscn) added beside him, placed at ShineSpawnPoint, else ShineOverFloor m over the floor at the arena's middle, its back to Mario (so
    /// its demo camera, before it, looks past it at him); it materialises in a GOLDEN flash and stars (ShineFlashSize, ShineStars, ShineFlashColor) and appears
    /// the game's way (makeShineAppearWithDemo: TShine::appearWithDemo, ShineSprite's SmsAppear) FROM where he burst (ShineFromBurst; else at its spot) -- up
    /// 2 s, a loop down onto its spot, the settle -- with the demo (ShineDemo: the world
    /// frozen, the Shine's camera watching from ShineCamOffset at ShineCamFov -- 221: the wide shot instead, DeathCamWide; ShineDemoTicks 600 = 5 s: up 2, the loop 1,
    /// the settle 2, Petey's (183 had 720); 0 = the Shine scene's own 1200, 10 s; 223: his effects are over before it -- ShineAfterDeathFx off: they run on through it). ShineExitLevel /
    /// ShineExitScene set the Shine's exit (the save card, then that scene); off = the Shine scene's own (the card, control back). The casino boss's Shine came
    /// 240 ticks into his down, at his point, no burst.</summary>
    [Export] public bool DeathFx = true;
    /// <summary>He SINKS this far through the down clip (smoothed; the body kept 2 m over the floor), so the tumble ends low and the burst and the Shine's flight are
    /// down by the floor, not 13 m up in the black sky (the clip itself climbs 2.6 m). 0 = he dies where he hovered.</summary>
    [Export(PropertyHint.Range, "0,12,0.5")] public float DeathSink = 6f;
    [Export(PropertyHint.Range, "0,30,0.5")] public float DeathBlinkHz = 8f;
    [Export(PropertyHint.Range, "0,120,1")] public int DeathMist = 40, DeathSparkles = 40;
    [Export(PropertyHint.Range, "1,6,0.1")] public float DeathGlowBoost = 3f;
    [Export] public bool DeathCrownFlare = true;
    [Export(PropertyHint.Range, "0,2,0.05")] public float DeathRumble = 0.25f, DeathShake = 1.2f;
    [Export] public float DeathFlashSize = 30f, DeathFlashSeconds = 0.6f, DeathAfterglowSeconds = 2.5f;
    [Export(PropertyHint.Range, "0,200,1")] public int DeathPuffs = 60, DeathStars = 150;
    [Export(PropertyHint.Range, "0.2,3,0.05")] public float DeathFxScale = 1.6f;
    [Export] public PackedScene ShineScene;
    [Export] public Node3D ShineSpawnPoint;
    /// <summary>223 (Jaysonn: "i want king boo to full die animations and all like effects then the shine cutscene plays"): the Shine (and the cut to the death
    /// camera) WAIT for his death to play out -- the burst's flash, afterglow, shock ring, puffs and stars and the down's mist and twinkle emitters all gone --
    /// then ShineDelaySeconds more; off = 183's: ShineDelaySeconds after the burst, his effects running on under the Shine's demo.</summary>
    [Export] public bool ShineAfterDeathFx = true;
    /// <summary>224: the Shine is MADE AHEAD -- instanced, hidden and without its pickup zone, at the fight's start (its scene's instantiate and its _Ready, the
    /// effects and their materials, ran 100 ms on the main thread: a 135-ms frame right at the cut) -- so the frame it appears on only places and shows it.
    /// Off = made on that frame, as before.</summary>
    [Export] public bool ShineMadeAhead = true;
    [Export] public float ShineOverFloor = 1.2f, ShineDelaySeconds = 0.5f;   // 223: 0.5 after the effects (183: 1 s after the burst)
    [Export] public bool ShineFromBurst = true, ShineDemo = true;
    [Export(PropertyHint.Range, "0,2400,10")] public int ShineDemoTicks = 600;   // 221: Petey's -- biancoBoss's boss Shine camera (ボスシャインカメラ) runs 600: up 2 s, the jump 1 s, the settle 2 s (183 had 720: a 2-s glide)
    /// <summary>The Shine's demo camera (221: only with DeathCamWide off): where it sits in the Shine's placed frame (x right, y up, z forward -- its back is to Mario, so the camera looks past the Shine at him)
    /// and its field of view. The Shine scene's own (0, 2.5, 7) at 75 degrees showed a speck in the black sky through the flight from 13 m up. Zero = the Shine's own.</summary>
    [Export] public Vector3 ShineCamOffset = new Vector3(0f, 7f, 9f);
    [Export(PropertyHint.Range, "0,120,1")] public float ShineCamFov = 40f;
    /// <summary>The Shine's appearance: a GOLDEN flash (ShineFlashSize m) and a burst of golden stars (ShineStars) where it materialises.</summary>
    [Export] public float ShineFlashSize = 12f;
    [Export(PropertyHint.Range, "0,200,1")] public int ShineStars = 60;
    [Export] public Color ShineFlashColor = new Color(1f, 0.85f, 0.35f);
    [Export] public bool ShineExitLevel = false;
    [Export(PropertyHint.File, "*.tscn")] public string ShineExitScene = "";
    /// <summary>217 (Jaysonn: "can you make the shine bigger when it spawns? its very samll right now"): the Shine's size over its scene's own (the game's 1.5 m star:
    /// small in this 60-m arena) -- its glow, light and sparkles grow with it, its centre kept at the normal one's height over the floor (so Mario still walks into
    /// it; with ShineSpawnPoint the root goes where that node is), its demo camera looking at the bigger star's middle. In his hands at the shine-get it is the
    /// game's size again (the get demo drives it at the game's scale). 1 = the scene's own.</summary>
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float ShineScale = 2.5f;
    /// <summary>221 (Jaysonn: "when king boo dies the cam pans out like petey phriana when he dies. where its almost looking at the entire aerna then the shine jumps
    /// to the middle"; 222: "it shouldnt pan it should cut"; 223: "king boo to full die animations and all like effects then the shine cutscene plays"): once his
    /// death has played out (ShineAfterDeathFx) the camera CUTS to a wide shot of the arena as the Shine comes -- out from the middle along the gameplay
    /// camera's own bearing: DeathCamDistance m out, DeathCamHeight m over the floor, looking at DeathCamLookUp m over the middle, DeathCamFov
    /// degrees (42 / 22 / 3 / 50: 97 % of the floor in frame, 24 degrees down, and the Shine's whole flight -- a burst anywhere out to 0.9 of the floor's radius,
    /// its loop up to half that distance high, the star's top and bottom -- in frame: tools/projectshine/rematch157/widecam221b.py; a burst farther out pulls the
    /// shot back along its line of sight till the flight fits, DeathCamFit). It holds there while the Shine comes out where he burst and jumps to the middle (the
    /// Shine's own demo camera off), and when the Shine's demo is over it CUTS back to the gameplay camera -- as the game cuts to and from Petey's placed Shine
    /// camera. DeathCamPanSeconds / DeathCamBackSeconds over 0 = 221's eased pan out and glide back instead. Off = 183's: the Shine's own camera
    /// (ShineCamOffset / ShineCamFov).</summary>
    [Export] public bool DeathCamWide = true;
    [Export(PropertyHint.Range, "10,80,0.5")] public float DeathCamDistance = 42f;
    [Export(PropertyHint.Range, "2,40,0.5")] public float DeathCamHeight = 22f;
    [Export(PropertyHint.Range, "-5,10,0.1")] public float DeathCamLookUp = 3f;
    [Export(PropertyHint.Range, "20,90,1")] public float DeathCamFov = 50f;
    [Export(PropertyHint.Range, "0,5,0.05")] public float DeathCamPanSeconds = 0f, DeathCamBackSeconds = 0f;   // 222: cuts (221 had 1.2 / 0.8)
    [ExportGroup("The end (338): the last hit's weight, the fakes' panic, his crown left behind")]
    /// <summary>338 (Jaysonn: "alright what is your opionon on the ending?" -- told it was the casino boss's stock death after a fight that is all
    /// his own: the last hit landing like the eight before it, the two fakes LAUGHING as he dies, nothing of his left -- "yes do all of that").
    /// THE LAST HIT'S WEIGHT (FinalBlow; off = it lands as every hit does): a white flash FinalBlowFlashSize m across on him, the camera kicked
    /// FinalBlowShake, and a thud under the blast (FinalBlowSe at FinalBlowPitch, FinalBlowDb). 338 also HELD the whole picture (the game's
    /// clock at x0.05 for 0.28 s, eased back over 0.45 s) -- Jaysonn: "the impact frame feels more like lag": the flash, the kick and the
    /// blast ran on that clock and froze with it, so the wide picture only sat still. 339 took that hold out; its freeze-frame is below.</summary>
    [Export] public bool FinalBlow = true;
    [Export] public float FinalBlowFlashSize = 26f, FinalBlowShake = 1.5f;
    [Export] public string FinalBlowSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export] public float FinalBlowDb = -2f, FinalBlowPitch = 0.7f;
    /// <summary>THE FAKES PANIC (CopiesPanic; off = 177's: each laughs and fades as his down begins). On the last hit each fake drops what it is
    /// doing, turns to the real one and PANICS -- CopyPanicClip (the casino boss's own, the pepper in his mouth) looped, trembling
    /// CopyPanicShake m about its spot, its yelp (CopyPanicSe, CopyPanicDb; each a shade off the other's pitch). As his down begins they POP one
    /// after the other: the first CopyPopFirst seconds into it, the next CopyPopGap after -- each swells white to CopyPopSize over CopyPopSwell
    /// seconds and bursts: a flash CopyPopFlash m across, its puffs and stars, CopyPopSe (CopyPopDb, CopyPopPitch), the camera kicked
    /// CopyPopShake.</summary>
    [Export] public bool CopiesPanic = true;
    [Export] public string CopyPanicClip = "btelesa_spicy";
    [Export] public string CopyPanicSe = "MSD_SE_BS_TELESA_SPICY_HIT";
    [Export] public float CopyPanicDb = -3f, CopyPanicShake = 0.12f;
    [Export] public float CopyPopFirst = 0.7f, CopyPopGap = 0.8f, CopyPopSwell = 0.25f, CopyPopSize = 1.25f, CopyPopFlash = 14f, CopyPopShake = 0.45f;
    [Export] public string CopyPopSe = "BOOLOSSUS_PON";
    [Export] public float CopyPopDb = 3f, CopyPopPitch = 0.8f;
    /// <summary>HIS CROWN IS LEFT BEHIND (CrownLeft; off = it goes with him, and the Shine comes out of where he burst). As he bursts the
    /// crown stays: tossed up CrownToss m/s out of the flash, it tumbles down under CrownGravity righting itself, comes down on the stone (never
    /// off it, never where the Shine will hang: CrownFromShine m from that at the least; never on Mario) tipped CrownTiltDeg on its rim, and
    /// RINGS (CrownRingSe, CrownRingDb, pitched CrownRingPitch: a bell struck once, low); it bounces CrownBounces times (each CrownBounce of the
    /// speed it came down at; each ring quieter and higher), rocks on its rim for CrownRockSeconds and stands. The Shine waits for it -- and
    /// comes OUT OF IT (the star's middle from the crown's): the wide shot is fitted to that. It shines by its own shader's sheen, softly while
    /// it waits, a flare as the Shine leaves it, then a glint. It STAYS on the stone, and is solid once Mario is clear of it (CrownSolid: off =
    /// he walks through it). SmsCrownDrop.cs.</summary>
    [Export] public bool CrownLeft = true;
    [Export] public float CrownToss = 5f, CrownGravity = 16f, CrownTiltDeg = 16f, CrownBounce = 0.42f, CrownRockSeconds = 0.9f, CrownFromShine = 5f;
    [Export(PropertyHint.Range, "0,4,1")] public int CrownBounces = 2;
    [Export] public string CrownRingSe = "CROWN_RING";
    [Export] public float CrownRingDb = 0f, CrownRingPitch = 0.62f, CrownLandShake = 0.35f;
    [Export] public bool CrownSolid = true;
    [ExportGroup("The end, second go (339): the freeze-frame, the music cut, the quicker fall, his swell")]
    /// <summary>339 (Jaysonn: "the ending could still be better lets workshop it a bit. i do like the crown falling but the impact frame feels
    /// more like lag" -- offered a freeze-frame close-up or no freeze, the music cut on the hit, a tighter first half, a bigger burst: "yeah
    /// lets try all of that"). THE FREEZE-FRAME (FinalBlowCloseUp; it needs FinalBlow): on the last hit the game stops dead for FinalBlowHold
    /// seconds of the wall clock (its clock at a hundredth; put back to exactly what it was) and the picture CUTS to a close shot of him
    /// caught in the hit -- his FACE: FinalBlowCamDistance m from his middle, FinalBlowCamAngle degrees round from straight ahead of him
    /// toward the gameplay camera's side (other bearings about him where a fake is in the way), FinalBlowCamRise m over his middle,
    /// FinalBlowCamFov degrees, pushing in FinalBlowCamPush of the way; the world behind him DIMMED (FinalBlowDim: 1 = black; the three of
    /// him and the effects keep their light); a white burst FinalBlowBurstSize m across on him, out in FinalBlowBurstSeconds, and a ring
    /// that runs out to FinalBlowRingSize m in FinalBlowRingSeconds; he SHUDDERS FinalBlowShudder m about his spot. All of it runs on
    /// the wall clock: the frame is never still. Then it CUTS back, and the hit's own flash and kick land in the game's picture as he
    /// is flung. Off = NO freeze: he alone sticks in the hit for FinalBlowStick seconds (his clip held, shuddering) while Mario, the
    /// camera and the blast run on.</summary>
    [Export] public bool FinalBlowCloseUp = true;
    [Export(PropertyHint.Range, "0,1.5,0.01")] public float FinalBlowHold = 0.45f;
    [Export(PropertyHint.Range, "6,40,0.5")] public float FinalBlowCamDistance = 16f;
    [Export(PropertyHint.Range, "0,90,1")] public float FinalBlowCamAngle = 30f;
    [Export(PropertyHint.Range, "-6,6,0.1")] public float FinalBlowCamRise = 1f;
    [Export(PropertyHint.Range, "20,80,1")] public float FinalBlowCamFov = 45f;
    [Export(PropertyHint.Range, "0,0.5,0.01")] public float FinalBlowCamPush = 0.12f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float FinalBlowDim = 0.75f;
    [Export] public float FinalBlowBurstSize = 30f, FinalBlowBurstSeconds = 0.22f, FinalBlowRingSize = 44f, FinalBlowRingSeconds = 0.4f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float FinalBlowShudder = 0.3f, FinalBlowStick = 0.2f;
    /// <summary>THE MUSIC CUT (MusicCutOnLastHit; off = it fades as his down begins, as it did): the boss music stops dead on the last hit.</summary>
    [Export] public bool MusicCutOnLastHit = true;
    /// <summary>THE QUICKER FALL. The last hit's tumble is CUT to his down LastHurtSeconds after the hit (the clip's own 2.9 s ends with him
    /// back up and bobbing, as after every other hit; 0 = the whole of it, as it was). The fakes' pops are counted from the HIT: the first
    /// begins to swell LastPopFirst seconds after it, the next LastPopGap after that (LastPopFirst under 0 = counted from his down by
    /// CopyPopFirst and CopyPopGap, as they were). 339 popped them inside his tumble (0.5 / 0.6: gone 0.75 and 1.35 s after the hit, while
    /// the eye is still on him) -- Jaysonn: "i feel like the other boos disappear too fast". 339b: they stay in their panic through his
    /// tumble and pop in his SPIRAL, 2.0 and 2.95 s after the hit -- a pop, a pop, then his own burst (3.94 s), about a second apart; both
    /// are gone before his swell begins (3.34 s). His down's spiral plays LastDownSpeed x as fast (1 = as it was).</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float LastHurtSeconds = 1.2f;
    [Export(PropertyHint.Range, "-1,6,0.05")] public float LastPopFirst = 1.75f;
    [Export(PropertyHint.Range, "0.1,3,0.05")] public float LastPopGap = 0.95f;
    [Export(PropertyHint.Range, "0.5,2.5,0.05")] public float LastDownSpeed = 1.35f;
    /// <summary>HIS SWELL (LastSwell; off = the down clip to its end: he shrinks to a third and bursts small, as he did). The down clip
    /// shrinks him to under half through its spiral, blows him back up in its last frames and drops him to a third. With this the clip's
    /// own blow-up (its 2.85 to 3.15 s) is stretched over LastSwellSeconds and carried on to LastSwellSize x his own size, about his body
    /// (he rises to keep his underside clear of the stone), flashing, trembling LastSwellShake m -- and he BURSTS at the top of it: his
    /// burst's flash (drawn AT its size: the old one is a 1 m dot, see FlashAt), ring, puffs and kick LastBurstScale x, under a pop of his
    /// own (LastBurstSe at LastBurstPitch, LastBurstDb: the fakes' pop, deeper). The crown is let go from the top of the swollen head.</summary>
    [Export] public bool LastSwell = true;
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float LastSwellSeconds = 0.6f;
    [Export(PropertyHint.Range, "1,2.5,0.05")] public float LastSwellSize = 1.5f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float LastSwellShake = 0.3f;
    [Export(PropertyHint.Range, "1,2.5,0.05")] public float LastBurstScale = 1.35f;
    [Export] public string LastBurstSe = "BOOLOSSUS_PON";
    [Export] public float LastBurstDb = 6f, LastBurstPitch = 0.55f;
    [ExportGroup("")]
    /// <summary>He turns to face Mario while he waits, at this many radians a second.</summary>
    [Export] public bool FaceMario = true;
    [Export] public float TurnSpeed = 3f;
    /// <summary>The long laugh at the laugh clip (through SmsActorSound: his sound node) and its gain -- the fight's laughs (a spawn with no intro, a copy
    /// found out, the smash's second laugh is its own).</summary>
    [Export] public string LaughSe = "MSD_SE_BS_TELESA_V_LAUGH1";
    [Export] public float LaughDb = 0f;
    /// <summary>186 (Jaysonn: "make the beginning laugh more high pitched like in the casino fight"): the INTRO's laugh is the casino intro's CHUCKLE --
    /// MSD_SE_BS_TELESA_V_LAUGH1B, the 6 s "hee-hee-hee" the casino plays whole as the roulette seats (its syllables climb 310 -> 360 Hz; the long laugh
    /// V_LAUGH1 sits flat at 300) -- at IntroLaughPitch (1 = as the casino plays it; over 1 higher and quicker), and it is CUT at his dive (IntroLaughStopsAtDive;
    /// off: it plays out over the dive and the splash). IntroLaughSeconds 3.4 -> 4.6 to hear the chuckle's run before the dive. "" = LaughSe as before.</summary>
    [Export] public string IntroLaughSe = "MSD_SE_BS_TELESA_V_LAUGH1B";
    [Export(PropertyHint.Range, "0.5,2,0.05")] public float IntroLaughPitch = 1f;
    [Export] public bool IntroLaughStopsAtDive = true;
    /// <summary>192 (Jaysonn: "have King Boo's laugh start low but then get higher in the intro cutscene; it doesn't need to scale back low"): the chuckle's pitch
    /// RISES through the laugh -- from IntroLaughPitchFrom to IntroLaughPitchTo (both x IntroLaughPitch) over IntroLaughSeconds, evenly in pitch (each second the
    /// same musical step: 0.75 -> 1.15 is seven semitones, a low chuckle climbing to a shade over the casino's own; 192's 0.7 -> 1.4 was an octave, shrill at the top), never back down. The clip itself climbs 308 -> 360 Hz
    /// over its first two seconds, then dips to 330 and wobbles; the ramp carries it over that. Higher is quicker too (the pitch scale), so the laugh gathers pace
    /// as it climbs. Both 1 = 186's flat laugh.</summary>
    [Export(PropertyHint.Range, "0.4,2,0.05")] public float IntroLaughPitchFrom = 0.75f, IntroLaughPitchTo = 1.15f;   // 194 (Jaysonn: "the laugh is too high pitched at the end"): 0.7 -> 1.4 (an octave) was shrill at the top; now it ends a shade over the casino's own
    /// <summary>192: the intro laugh's pitch now (From at the laugh's start, To at the dive).</summary>
    public float IntroLaughPitchNow => Mathf.Clamp(IntroLaughPitch, 0.25f, 4f) * IntroLaughPitchFrom * MathF.Pow(Mathf.Max(0.05f, IntroLaughPitchTo) / Mathf.Max(0.05f, IntroLaughPitchFrom), State == Phase.IntroLaugh ? Mathf.Clamp(_introT / Mathf.Max(0.05f, IntroLaughLength), 0f, 1f) : 0f);
    /// <summary>197: the intro laugh's length THIS time -- the intro director's trim to the music's cue (SmsRematchIntro.FightCueSeconds), else IntroLaughSeconds. NaN = the knob.</summary>
    public float IntroLaughOverride { get; set; } = float.NaN;
    public float IntroLaughLength => float.IsNaN(IntroLaughOverride) ? IntroLaughSeconds : Mathf.Max(0.3f, IntroLaughOverride);
    /// <summary>197: a clip's played length in seconds (its bck frames at 60; the clip's own length when the table has no row).</summary>
    public float ClipSeconds(string name) => Clips.TryGetValue(name, out var c) ? c.frames / 60f : (_anim != null && _anim.HasAnimation(name) ? (float)_anim.GetAnimation(name).Length : 1f);
    /// <summary>197: the intro's FIXED beats after the look-about and before the fight, for the director's cue: the rise tell, the appear clip's rise at its speed, the
    /// dive clip at its speed (IntroSinkSeconds when there is no dive clip) -- the laugh and the look-about are the trimmable rest.</summary>
    public float IntroFixedSeconds => RiseTellSeconds + ClipSeconds(BckAppear) / Mathf.Max(0.1f, IntroAppearClipSpeed)
        + (!string.IsNullOrEmpty(IntroDiveClip) && _anim != null && _anim.HasAnimation(IntroDiveClip) ? ClipSeconds(IntroDiveClip) / Mathf.Max(0.1f, IntroDiveClipSpeed) : IntroSinkSeconds);
    [Export] public bool Blink = true;
    [Export] public Texture2D EyeOpen, EyeHalf, EyeClose;
    [ExportGroup("The fight (158)")]
    /// <summary>The hits that take him down; each Bomb Boo burst on him takes one (177: 9 -- a copy of him every CopyEveryHits of them).</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int HitPoints = 9;
    /// <summary>The hurt: 177 (Jaysonn: "make king boo do his flip when hurt like in the normal fight") -- the casino boss's spicy-hit reaction
    /// btelesa_damage (he tumbles head over heels, drops and bounces back up over 3.6 s) at HurtClipSpeed; "" = the short flinch btelesa_hit with
    /// HurtTurns full turns about himself. Then the flash's colour, and how much more solid he gets per hit (the casino boss's +30 / 255 is 0.12).</summary>
    [Export] public string HurtClip = "btelesa_damage";
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float HurtClipSpeed = 1.25f;
    [Export] public float HurtTurns = 0f;
    [Export] public Color HurtFlash = new Color(1f, 0.35f, 0.35f);
    [Export(PropertyHint.Range, "0,0.3,0.01")] public float OpacityPerHit = 0.1f;
    /// <summary>The hurt's sound (the casino boss's damage cry) and the down's.</summary>
    [Export] public string HurtSe = "MSD_SE_BS_TELESA_DAMAGE", DownSe = "MSD_SE_BS_TELESA_DOWN";
    /// <summary>159: his BODY for the swung Bomb Boo -- a cylinder about jnt_body: this radius, this far under the joint to this far over it (metres; the
    /// game's body hit cylinder is 350 u across, 550 tall from 200 under the joint: 4.7 / 2.7 / 4.7). A little inside the visible body.</summary>
    [Export] public float HitRadius = 4f, HitBelow = 2.5f, HitAbove = 4.5f;
    [ExportGroup("The copies (177)")]
    /// <summary>177 (Jaysonn: "every 3 hits king boo will make a copy of himself like in luigis mansion 3 and will attack alongside the other one but mario
    /// has to hit the real one for it to do any damage. this king boo however tends to stay away and more known to throw attacks not as fast or commonly"):
    /// as he recovers from every CopyEveryHits-th hit (0 = never) a COPY of him splits off (a flash; it fades in at a far spot, laughing) while fewer than
    /// MaxCopies are out. A copy looks and moves like him but takes no hits -- a Bomb Boo swung into it bursts for nothing and the copy is REVEALED (a laugh,
    /// it fades away). It keeps CopyMinFromMario metres from Mario (its spots), waits CopyGapScale times longer between moves, and only THROWS: the lava
    /// balls (CopyFireballs) and the breath (CopyBreath) at CopySpeedScale of his speed -- no lick, smash, lightning or wind. His defeat takes the copies with him.</summary>
    [Export(PropertyHint.Range, "0,9,1")] public int CopyEveryHits = 3;
    [Export(PropertyHint.Range, "0,4,1")] public int MaxCopies = 2;   // 178: "once we hit king boo 3 more times there's 3 of them"
    [Export] public float CopyMinFromMario = 13f, CopyGapScale = 1.3f, CopySpeedScale = 0.75f, CopyFadeSeconds = 0.7f;   // 196: CopyGapScale 1.7 -> 1.3 (the copies move about more)
    /// <summary>196 (Jaysonn: "let the other fake Boos teleport around -- they tend to blob up and it makes the fight clustered for the wrong reason"): a copy's move is a
    /// TELEPORT to another spot by this chance (0.6; 177's 0.3), a throw otherwise; and every spot any of him picks -- his hops and the copies' -- keeps SpotMinFromBoos
    /// (11 m: his body is 9 m across) from every other King Boo, where it stands or where it is going. The copies wait CopyGapScale 1.3 x his gap (1.7 before).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float CopyRepositionChance = 0.6f;
    [Export(PropertyHint.Range, "0,25,0.5")] public float SpotMinFromBoos = 11f;
    [ExportGroup("The split's cutscene (188)")]
    /// <summary>188 (Jaysonn: "a little cutscene that plays when he splits into two, and three, showing three of him will now be attacking; make it King Boo
    /// themed"): as the hurt that earns a copy ends, the world FREEZES (the Shine demo's stop-the-world: Mario, the Boos, the supply held; he, his copies and
    /// the cutscene run on) and a cutscene camera cuts to a LINE across the arena's middle, facing Mario: he vanishes in a poof where he was and comes back at
    /// his place in the line out of a boil of violet-black ghost mist, laughing; his copies come in beside him one by one, each in a flash and the mist
    /// (SplitCopyEvery apart; a copy already out teleports to its place), SplitLineSpacing apart; then all of them turn on Mario and LAUGH TOGETHER (the copies
    /// a shade off his pitch, SplitLaughSpread: a chorus of him), a card line over it only when SplitLine2 / SplitLine3 have text (189: none -- "no need for the
    /// text on the screen"; the intro card's style), SplitHoldSeconds of the chorus, and the world runs again with every one of them in the wait at his place -- all attacking. A pressed
    /// skips to the end. The camera: Mario's side of the line, SplitCamDistance out (0 = far enough to frame the line), SplitCamHeight up. Off: 177's split
    /// (the copy fades in at a far spot while the fight runs).</summary>
    [Export] public bool SplitCutscene = true;
    [Export] public float SplitLineSpacing = 11f, SplitCopyEvery = 0.6f, SplitHoldSeconds = 1.3f, SplitCamDistance = 0f, SplitCamHeight = 4.5f, SplitCamFov = 50f;   // 11: his body is 9 m across (7 had two of him touching)
    /// <summary>190 (Jaysonn: "move them up a bit, they sit too low in the frame"): the point the camera looks at, this far over the hover height at the line's middle --
    /// lower = the line sits higher in the frame. 188's 4 (the middle of the laughing bodies) had them in the lower half; 1.5 lifts them about a seventh of the frame.</summary>
    [Export(PropertyHint.Range, "-4,8,0.5")] public float SplitCamLookUp = 1.5f;
    [Export(PropertyHint.Range, "0,0.3,0.01")] public float SplitLaughSpread = 0.08f;
    /// <summary>189 (Jaysonn: "no need for the text on the screen"): the card lines are EMPTY -- no card; the scene is the line of him and the chorus. 188's lines were
    /// "Now there are TWO of me!" and "THREE of me! Can you keep up, Mario?" -- put text here for the card back.</summary>
    [Export] public string SplitLine2 = "", SplitLine3 = "";
    [Export] public Color SplitMistColor = new Color(0.88f, 0.92f, 1f);     // 193 (Jaysonn: "the purple smoke -- I want that white so it looks ghostly"): a cold white; 188's violet (0.48, 0.22, 0.62) before
    [Export(PropertyHint.Range, "0,200,1")] public int SplitMistPuffs = 70;
    /// <summary>194 (Jaysonn: "the effects could be a little better for the splitting cutscene when he spawns 2 and 3"): each of him now GATHERS out of the mist --
    /// SplitGatherPuffs puffs from a shell SplitGatherRadius out are drawn into his middle over SplitFadeSeconds while the body fades in FLICKERING (SplitFlicker,
    /// 0 = a plain fade), a ring of cold light (SplitRing: to SplitRingRadius over SplitRingSeconds) races out over the stone under him with a glow there, and the
    /// moment he is solid the mist BOILS back out of him (SplitMistPuffs, as before) with a flash: the pop. 188-193: the arrival's teleport flash and the boil only.</summary>
    [Export(PropertyHint.Range, "0.2,1.5,0.05")] public float SplitFadeSeconds = 0.7f;
    [Export(PropertyHint.Range, "0,400,1")] public int SplitGatherPuffs = 160;
    [Export(PropertyHint.Range, "0,120,1")] public int SplitGatherStars = 40;
    [Export(PropertyHint.Range, "3,20,0.5")] public float SplitGatherRadius = 10f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float SplitFlicker = 0.3f;
    [Export] public bool SplitRing = true;
    [Export] public float SplitRingRadius = 13f, SplitRingSeconds = 0.8f;
    [Export] public bool SplitSkipAllowed = true;
    /// <summary>203 (Jaysonn: "when the cutscene plays for phase 2 and 3, all the attacks go away"): as the cutscene cuts in, EVERY attack live in the arena is gone
    /// at once -- his and his copies' thunder walls, tornados, fireballs, breath, the Bomb Boos he spat (in the air, or a dud on the floor), the Boo circle, the
    /// Boolossi and their wave, and the ice on Mario (he thaws) -- under the cut, no effects. The supply's Boos and the one in Mario's hand are his and stay.
    /// Off: 188-202's -- the attacks freeze with the world and run on (a tornado stands through the whole cutscene) when it ends.</summary>
    [Export] public bool SplitClearsAttacks = true;
    /// <summary>208b (Jaysonn: "in the final phase it does the final boss skybox, the red fiery one"): at the split cutscene that opens the FINAL PHASE (FinalSkyAtSplit: 2 = the
    /// second split, three of him; 1 = the first) the arena's sky cross-fades over FinalSkyBlendSeconds from Luigi's Mansion's boss-arena sky to its FINAL-BOSS sky -- the
    /// King Boo / Bowser roof fight's vrKoopa dome (RematchSky.gdshader's final_blend: the dark red, the two fire layers, the red-to-yellow streaks). The fade runs
    /// through the cutscene (the cutscene node ticks it while the world is frozen) and on after it. Off = the boss-arena sky through the whole fight.</summary>
    [ExportGroup("The final phase's sky (208b)")]
    [Export] public bool FinalSky = true;
    [Export(PropertyHint.Range, "1,3,1")] public int FinalSkyAtSplit = 2;
    [Export(PropertyHint.Range, "0,10,0.1")] public float FinalSkyBlendSeconds = 2.5f;
    /// <summary>217 (Jaysonn: "when the boss is beat we should have the skybbox transform to somthing nice like the aurua lights to signal its now peacefull"): at his
    /// BURST the sky cross-fades over PeaceSkySeconds to the PEACEFUL NIGHT -- RematchSky.gdshader's peace_blend: a clear sky of stars and the northern lights --
    /// from whichever sky the fight was under (the boss arena's or the final fire), the arena's lights going calm with it (ArenaLighting's Peace colours: the
    /// flashes and the thunder gone), the embers out. The fade runs through the Shine's stop-the-world (he keeps processing till it is done). Off = the fight's sky stays.</summary>
    [Export] public bool PeaceSky = true;
    [Export(PropertyHint.Range, "0,20,0.5")] public float PeaceSkySeconds = 6f;
    [ExportGroup("")]
    [Export] public bool CopyFireballs = true, CopyBreath = true;
    /// <summary>178 (Jaysonn: "the king boo should not disappear thats fake he should just take a hit and then vanish to a new spot ... we do need a way to tell
    /// them apart. like one doesn't have teeth? or like the crown is not the right color?"): a hit on a copy is the TUMBLE and the teleport like the real one's,
    /// no damage, no reveal -- the TELL is how the player knows: Crown = the copy's crown is CopyCrownColor instead of gold; Teeth = the copy has no fangs;
    /// CrownAndTeeth = both; None = no tell (the shell game).</summary>
    public enum Tell { None, Crown, Teeth, CrownAndTeeth }
    [Export] public Tell CopyTell = Tell.Crown;
    [Export] public Color CopyCrownColor = new Color(0.62f, 0.7f, 0.95f);   // a cold silver-blue against the real gold
    /// <summary>178 (Jaysonn: "every time king boo gets hit he should be teleporting away once the hit animation is done to give the fight a 'reset' feel"):
    /// after the hurt he vanishes and arrives at another spot (a full gap there) instead of waiting where he was hit. Copies too.</summary>
    [Export] public bool TeleportAfterHit = true;
    /// <summary>191 (Jaysonn: "something else for when Mario hits the fake King Boos -- the bomb explodes and the Boo doesn't flinch and just laughs"): a hit on a
    /// COPY is the MOCK -- the bomb bursts on it as ever, but it does not flinch: no tumble, no flash; it LAUGHS (the laugh clip and CopyMockSe, the short high
    /// cackle) with a mocking rock (CopyMockRockDeg either way at 3 Hz) and bob, PHASES see-through -- flickering between solid and CopyMockOpacity of its solid at
    /// CopyMockFlickerHz, the crown with it (a ghost: nothing to hit), its crown flaring its own colour and fading, for CopyMockSeconds; then it teleports off to another spot (CopyMockTeleports; off: back to the wait
    /// where it is). The real one keeps the tumble -- the contrast is the tell. Off: 178's -- the copy tumbles and teleports like him.</summary>
    [Export] public bool CopyMock = true, CopyMockTeleports = true;
    [Export] public string CopyMockSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    [Export(PropertyHint.Range, "0.4,3,0.05")] public float CopyMockSeconds = 1.3f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float CopyMockOpacity = 0.3f;
    [Export(PropertyHint.Range, "0,30,1")] public float CopyMockRockDeg = 9f;
    [Export(PropertyHint.Range, "0,1.5,0.05")] public float CopyMockBob = 0.45f;
    /// <summary>The see-through FLICKERS at this rate (the body phasing in and out, the crown with it); 0 = a steady dip (it read as a dark grey blob against the black sky).</summary>
    [Export(PropertyHint.Range, "0,12,0.5")] public float CopyMockFlickerHz = 5f;
    [ExportGroup("The fight (162): the teleports and the Lick")]
    /// <summary>The moves run at all (off: he waits as before, for the earlier passes' tests).</summary>
    [Export] public bool AttacksOn = true;
    /// <summary>Seconds from the fight's start (the wait begins) to his first move. 185 (Jaysonn: "speed up the rate at which king boo attacks, it feels too
    /// easy"): 3 -> 2.</summary>
    [Export] public float FirstAttackDelay = 2f;
    /// <summary>The gap between moves: this long with all his hit points, this long at his last one (the doc's pace: shorter per hit), give or take the jitter.
    /// 185: 3.5 / 1.8 / 0.6 -> 2.2 / 1.0 / 0.5 -- a move about every 2 s at the start, every second by the end.</summary>
    [Export] public float GapAtStart = 2.2f, GapAtLastHit = 1f, GapJitter = 0.5f;
    /// <summary>The chance a move is only a hop to another spot of the arena (no lick); the gap after one is half. 185: 0.3 -> 0.2 (more of the moves are attacks).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float RepositionChance = 0.2f;
    /// <summary>The teleport: the fade out (the hide clip plays under it: its hop up; longer than 0.5 s shows its dive down too), the fade in, how far he
    /// settles down as he fades in, and the clip for the vanish ("" = none).</summary>
    [Export] public float TeleportOutSeconds = 0.4f, TeleportInSeconds = 0.3f, TeleportInDrop = 1.2f;
    [Export] public string TeleportClip = "btelesa_hide";
    [Export] public string VanishSe = "MSD_SE_BS_TELESA_DISAPPEAR", ArriveSe = "MSD_SE_BS_TELESA_V_APPEAR";
    /// <summary>The spots: at least this far from Mario, at most this far (0 = no cap; the arena is 26 m across), within this radius of the arena's middle
    /// (0 = three quarters of the floor's own).</summary>
    [Export] public float SpotMinFromMario = 7f, SpotMaxFromMario = 16f, SpotRadius = 0f;
    /// <summary>The lick's spot: this far in front of Mario along his face, his body joint this high over the floor (0 = his hover height). The roll's
    /// whip crosses the front 8.7 m out from his body joint, its tip 5.7 m under the body origin as it passes straight ahead and 6.4 m under at its lowest
    /// (frame 62, to his right): at 8.7 / 6.4 the TIP skims the floor through Mario's legs, 0.7 m up, and nothing of the tongue goes into the floor; the
    /// shaft behind it is 2.8 m up, over a jumping Mario. Lower, and the tongue comes through higher up him but its tip digs into the floor.</summary>
    [Export] public float LickDistance = 8.7f, LickHeight = 6.4f;
    /// <summary>The clip for the lick and its speed (btelesa_roll, 139 frames: he rears up to frame 30 with the tongue overhead, the tongue whips across the
    /// front over frames 50-66 as he plunges, the body is back at its height by 80; at 1.5 the crossing starts 0.56 s in). The hit window: the clip
    /// frames the tongue is live (the front crossing). The frame the clip is cut at for the wait.</summary>
    [Export] public string LickClip = "btelesa_roll";
    [Export] public float LickClipSpeed = 1.5f;
    [Export] public int LickHitFromFrame = 50, LickHitToFrame = 66, LickEndFrame = 80;
    /// <summary>How long he stays in the wait after the lick before he vanishes.</summary>
    [Export] public float AfterLickSeconds = 0.4f;
    /// <summary>The tongue's thickness for the hit (added to Mario's damage cylinder, 0.56 m across), and how much longer than the clips' the tongue is (163:
    /// "stick out more, not much but a bit"; 1 = as the clips have it).</summary>
    [Export] public float LickThickness = 0.35f;
    [Export(PropertyHint.Range, "1,1.6,0.01")] public float TongueStretch = 1.15f;
    /// <summary>The body joint never dips closer than this to the floor through the lick clip's plunge (the node lifts).</summary>
    [Export] public float BodyMinOverFloor = 2.6f;
    [Export] public string LickWindSe = "MSD_SE_BS_TELESA_V_ROLL", LickSe = "MSD_SE_BS_TELESA_LICK";
    [ExportGroup("The fight (164): the Boolossus Smash")]
    /// <summary>The smash runs at all; the attacks' WEIGHTS (166: the doc's near-random pick -- an attack's chance is its weight over the sum; 0 = never).</summary>
    [Export] public bool SmashOn = true;
    [Export(PropertyHint.Range, "0,10,0.5")] public float LickWeight = 1f, SmashWeight = 1f, LightningWeight = 1f, BreathWeight = 1f, FireballWeight = 1f, WindWeight = 1f;
    /// <summary>The Boolossus (Boolossus.tscn carries its own knobs: the height, the fall, the wave).</summary>
    [Export] public PackedScene SmashScene;
    /// <summary>The tell: his crown glows this colour (the doc: white) pulsing at this rate for this long before the first Boolossus; the clip he plays
    /// through the smash and its voice; how long he watches after the last Boolossus is out before the wait and the gap run again.</summary>
    [Export] public Color SmashCrownColor = new Color(1f, 1f, 1f);
    [Export] public float SmashTellSeconds = 0.6f, CrownPulseHz = 6f, SmashWatchSeconds = 1f;
    [Export] public string SmashClip = "btelesa_laugh";
    /// <summary>301: HIS OWN CLIP for the smash (a clip of the rematch's own, played by its markers as 300's is): through the tell he rears up tall, arms
    /// thrown up, CALLING them; as each one comes he CASTS it down at Mario -- his whole body chopped forward and down, and up again for the next
    /// ("up" .. "back", in SmashStagger); after the last ("last" .. the end, through his watch) he comes down into his wait. "" = SmashClip looped.</summary>
    [Export] public string SmashOwnClip = "btelesa_smash_call";
    [Export] public string SmashSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    /// <summary>165: how many Boolossi a smash makes, how far apart in time, and their approach directions (the first at random, the rest this many
    /// degrees on; SmashFromKingBoo: the first from where he stands).</summary>
    [Export(PropertyHint.Range, "1,6,1")] public int SmashCount = 3;
    [Export] public float SmashStagger = 0.5f, SmashSpreadDeg = 120f;
    [Export] public bool SmashFromKingBoo = true;
    /// <summary>The crown's SHINE (165c): the activation flash (this long at white-hot; again at each Boolossus's launch), the pulse quickening from
    /// CrownPulseHz to this many times it by the end of the tell, the sparkles (how many; 0 = none) rising out of the crown this far over its joint, and a
    /// halo quad (metres across; 0 = none -- it read as a bulb) with its strength. The crown goes solid while it shines (its ghost mix kept it dim).</summary>
    [Export] public float CrownFlashSeconds = 0.15f, CrownPulseQuicken = 2f;
    /// <summary>How bright the crown's shine is (x the shader's term; 1 = as tuned from the screenshots: a bright white-gold at the pulse's peak, white at the flash).</summary>
    [Export(PropertyHint.Range, "0,3,0.05")] public float CrownShine = 1f;
    [Export(PropertyHint.Range, "0,64,1")] public int CrownSparkles = 0;   // 182 (Jaysonn: "not a fan of the crown sparkle effect"): off -- the tell is the crown's colour and halo alone; 165c's 36 puts them back
    [Export] public float CrownFxLift = 1.2f;
    [Export] public float CrownGlowSize = 0f, CrownGlowStrength = 0.35f;
    [ExportGroup("The fight (166): Ghost Lightning")]
    /// <summary>The lightning runs at all; the crown's colour for it (the doc: red); the tell before the walls appear; the clip and voice through it; how
    /// long he watches after the last squeeze. The walls and the squeezes are SmsGhostLightning's own knobs (set here as a template).</summary>
    [Export] public bool LightningOn = true;
    [Export] public Color LightningCrownColor = new Color(1f, 0.12f, 0.08f);
    [Export] public float LightningTellSeconds = 0.5f, LightningWatchSeconds = 0.3f;
    [Export] public string LightningClip = "btelesa_laugh", LightningSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    /// <summary>300 (Jaysonn, of the attacks whose body does not do them: "do them all and then i can judge them"): HIS OWN CLIP for the lightning, a clip of
    /// the rematch's own (the scene's Clips player), each stretch of it (between its markers "wide", "set", "clap", "open", "clap_out") played for as long
    /// as that beat of the walls lasts, so his body is on the walls' beats whatever the walls' knobs say. Three have been made; name one here:
    /// "btelesa_walls_jolt" -- 310 (Jaysonn, of the chomp: "not having the tounge looks off. lets try the jolt one"): HE IS THE LIGHTNING ROD. His tongue
    /// out all through, he goes stiff, crouches trembling as the walls close (the tremble quickening) and, as they meet, the strike SNAPS him tall and
    /// thin with a hard shake; three strikes.
    /// "btelesa_walls_chomp" -- 309 ("lets see the chomp"): the walls are his jaws -- his tongue drawn in, a gape as they stand, a SNAP shut as they meet.
    /// "btelesa_walls_clap" -- 300: he swells wide and claps himself shut. Both are kept beside the jolt while the walls are worked out.
    /// Any clip with those five markers plays here. "" = LightningClip looped through the attack, as before 300.</summary>
    [Export] public string LightningOwnClip = "btelesa_walls_jolt";
    /// <summary>The walls: each one's length, height, how far apart they start, how fast each closes; the squeezes: how many, the tell before each closes,
    /// the pause after each, the axis's turn between them. 185 (Jaysonn: "I want the thunder walls to be jump-over-able more easily, but make them longer"):
    /// WallHeight 5 -> 2.2 (a held jump's apex is 3.03 m, his feet over a 2.2 m wall for 0.37 s of it; 5 m took a spin or triple jump), WallLength 10 -> 18
    /// (the open ends were 5 m off: a run out; now 9 m -- the dodge is the jump).</summary>
    [Export] public float WallLength = 18f, WallHeight = 2.2f, WallGap = 12f, WallSpeed = 8f;
    /// <summary>192 (Jaysonn: "the hit boxes for the electric wall are still off from the visuals"): how far up the wall the shock reaches, as a part of WallHeight --
    /// 0.85 (1.87 m): the bolts fade out over the quad's top quarter, so feet already over them were shocked at 1. (Also in the walls' code this pass: a wall is a
    /// slab about its drawn face -- a Mario who jumped a wall and came down outside it is clear; before, everything beyond a face counted.)</summary>
    [Export(PropertyHint.Range, "0.3,1.2,0.05")] public float WallHitTopK = 0.85f;
    [Export(PropertyHint.Range, "1,6,1")] public int SqueezeCount = 3;
    [Export] public float WarnSeconds = 0.45f, SqueezePause = 0.2f, SqueezeTurnDeg = 60f;
    [Export] public bool OneShockPerAttack = true;
    [ExportGroup("The fight (167): Ghost Breath")]
    /// <summary>The breath runs at all; the crown's colour for it (the doc: frosty blue); the tell before the cold comes; how long he watches after the sweep
    /// before the wait. The clip: the casino spit (btelesa_spit, 99 frames: the head rears back by frame 24 and thrusts at 48), played so that BreathHoldFrame
    /// lands at the tell's end and HELD there through the sweep, then let run on.</summary>
    [Export] public bool BreathOn = true;
    [Export] public Color BreathCrownColor = new Color(0.35f, 0.68f, 1f);
    [Export] public float BreathTellSeconds = 0.7f, BreathWatchSeconds = 0.3f;
    [Export] public string BreathClip = "btelesa_spit";
    [Export] public int BreathHoldFrame = 50;
    /// <summary>306: HIS OWN CLIP for the breath (a clip of the rematch's own, played by its markers as 300's is): through the tell he rears back, swelling
    /// as he draws it in -- his tongue sucked up into his mouth with the air, the mouth shut on it -- and lunges, the mouth bursting open, as the cold
    /// leaves it and blows his tongue back out (the start .. "blow", in BreathTellSeconds); through the sweep he
    /// BLOWS HIMSELF EMPTY -- his cheeks going down, trembling with the strain, the tongue fluttering in the cold ("blow" .. "spent", in the sweep's
    /// seconds); then, spent, he sags and comes up into his wait ("spent" .. the end, through his watch). The cold leaves from his mouth, so through
    /// the blow the clip keeps the mouth where the old pose had it: the breath sweeps the floor it always swept. "" = BreathClip held at
    /// BreathHoldFrame through the sweep, as before 306.</summary>
    [Export] public string BreathOwnClip = "btelesa_breath_blow";
    /// <summary>The sweep (SmsGhostBreath's knobs, set here as a template): the arc (degrees, about the way to Mario), its seconds, which way (as Mario sees it,
    /// facing King Boo; Random: a coin), how far under level the cold is aimed (degrees); the cold's speed (m/s), how long a puff of it lives (the reach is the two
    /// multiplied), a puff's size as it leaves the mouth and at its end (metres across); how high over the floor the cold reaches (a Mario whose feet are higher is
    /// over it: the jump); the freeze's seconds; one freeze per attack.</summary>
    [Export] public float SweepDeg = 150f, SweepSeconds = 1.6f;
    [Export] public SmsGhostBreath.Way SweepWay = SmsGhostBreath.Way.Random;
    [Export] public float BreathDownDeg = 10f, BreathSpeed = 22f, PuffSeconds = 1.5f, PuffSizeStart = 3f, PuffSizeEnd = 8f, BreathHitHeight = 1f, FreezeSeconds = 1f;
    /// <summary>199 (Jaysonn: "the breath a bit wider -- King Boo has a wide mouth, one point of contact looks off"): the mouth the cold leaves, metres across and tall
    /// (his body is 9 m across; the mouth some 5), and how many lanes the cold that freezes runs in across it (SmsGhostBreath's MouthWidth / MouthHeight / HitLanes).</summary>
    [Export(PropertyHint.Range, "0.5,9,0.1")] public float BreathMouthWidth = 4.5f;
    [Export(PropertyHint.Range, "0.2,4,0.1")] public float BreathMouthHeight = 1.4f;
    [Export(PropertyHint.Range, "1,7,1")] public int BreathHitLanes = 3;
    /// <summary>192 (Jaysonn: "the hit boxes for the freeze breath are still off from the visuals"): how much the mist SLOWS once it rolls on the floor (the puffs'
    /// collision friction, taken off their speed every frame they touch the stone) -- 0: the mist slides out with the cold that freezes, as the hit maths always
    /// had it; 0.15 (before) stalled the visible mist about 10 m out while the freeze ran on to 25 m, so Mario was frozen with the mist still 5-10 m behind him.</summary>
    [Export(PropertyHint.Range, "0,1,0.01")] public float BreathFloorDrag = 0f;   // 172: the puffs 3 -> 8 m (thicker); 187: the jump clears the cold at 1 m (1.2)
    /// <summary>173: the breath is aimed so the stream meets the floor this many metres out from the mouth whatever his height (he sits higher now; a fixed
    /// 10 degrees from a mouth 5 m up would pass over a Mario standing near him). 0 = BreathDownDeg as it is.</summary>
    [Export] public float BreathAimFloorAt = 10f;
    /// <summary>The breath's aim as last launched (degrees under level), for the drives.</summary>
    public float BreathDownDegUsed { get; private set; }
    [Export] public bool OneFreezePerAttack = true;
    [ExportGroup("The fight (168): Fireballs")]
    /// <summary>The fireballs run at all; the crown's colour for them (the doc: red -- a red-orange here, the lightning's red being deeper); the tell before
    /// the first ball; how long he watches after the volley before the wait; the clip (the casino spit, held at FireballHoldFrame through the volley).</summary>
    [Export] public bool FireballsOn = true;
    [Export] public Color FireballCrownColor = new Color(1f, 0.32f, 0.02f);
    [Export] public float FireballTellSeconds = 0.6f, FireballWatchSeconds = 0.4f;
    [Export] public string FireballClip = "btelesa_spit";
    [Export] public int FireballHoldFrame = 50;
    /// <summary>303: HIS OWN CLIP for the fireballs (a clip of the rematch's own, played by its markers as 300's is). The balls pop out of his CROWN, so
    /// his body is the mortar under it: through the tell he crouches and SWELLS tall, loaded (the start .. "ready", in FireballTellSeconds); each pop
    /// punches him DOWN and wide, nodding it at Mario, the crown kicked up off his head, and he swells again for the next ("ready" .. "again", in the
    /// time between pops); after the last ("last" .. the end, through his watch) he comes down into his wait. "" = FireballClip held at
    /// FireballHoldFrame (the mouth's spit), as before 303.</summary>
    [Export] public string FireballOwnClip = "btelesa_fire_pop";
    /// <summary>The pops (SmsFireballs' knobs, set here as a template; 172): how many POPS out of the crown and how many lava balls each, the time between
    /// pops, how high over the crown they lob (metres), how far about Mario they come down (metres; one of each pop lands within 1.5 m of him), how fast a
    /// landed ball rolls on (m/s), a ball's size at birth (metres across), how long one lives (shrinking to nothing), how high over the floor the fire reaches
    /// (a Mario jumping higher is over it), whether a ball bursts on Mario.</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int FireballPops = 3;
    [Export(PropertyHint.Range, "1,8,1")] public int FireballPerPop = 3;
    [Export] public float FireballPopSeconds = 0.45f, FireballLobHeight = 6f, FireballScatter = 7f, FireballAimedWithin = 1.5f, FireballRollSpeed = 8f, FireballSize = 3f, FireballSeconds = 6f, FireballHitHeight = 1.6f;   // 173: 3 m balls (were 2)
    /// <summary>How many lava balls a Fireballs move pops in all.</summary>
    public int FireballCount => FireballPops * FireballPerPop;
    [Export] public bool FireballDiesOnHit = true;
    /// <summary>342 (Jaysonn: "lets replace the fire ball landing sound with FireStart.wav"): a lava ball coming down on the floor plays FireStart, the
    /// pop's sound (SmsFireballs.LandSe). FireballLandSeDb: how loud, in dB over the pop's own level (0 = as loud as the pop: -14 dB on the file;
    /// under 0 = quieter). A ball's second, smaller hop is 6 dB under this.</summary>
    [Export(PropertyHint.Range, "-30,12,0.5")] public float FireballLandSeDb = 0f;
    [ExportGroup("The fight (200): the Bomb Boo VOLLEY")]
    /// <summary>200 (Jaysonn: "one more attack involving boos somehow"): the volley runs at all and its weight among the attacks; the crown's colour for it (the
    /// Bomb Boo's eye yellow); the tell before the first Boo; how long he watches after the last leaves before the wait; the clip (the casino spit, held at
    /// VolleyHoldFrame through the spit, as the fireballs' is); whether a copy spits them too (its Boos are real: a dud of its is a weapon all the same).</summary>
    [Export] public bool VolleyOn = true;
    [Export(PropertyHint.Range, "0,10,0.5")] public float VolleyWeight = 1f;
    [Export] public Color VolleyCrownColor = new Color(1f, 0.82f, 0.2f);
    [Export] public float VolleyTellSeconds = 0.7f, VolleyWatchSeconds = 0.5f;
    [Export] public string VolleyClip = "btelesa_spit";
    [Export] public int VolleyHoldFrame = 50;
    /// <summary>304: HIS OWN CLIP for the Bomb Boo volley (a clip of the rematch's own, played by its markers as 300's is): through the tell he rears back
    /// and up, blown up full, and THRUSTS -- his whole body lunged at Mario, jaws wide, tongue flung out -- the thrust landing as the first Bomb Boo
    /// leaves his mouth (the start .. "spit", in VolleyTellSeconds); he goes back, fills and thrusts again for each Boo after ("spit" .. "again", in the
    /// time between Boos); after the last ("last" .. the end, through his watch) he comes down into his wait. "" = VolleyClip held at VolleyHoldFrame
    /// through the whole volley, as before 304.</summary>
    [Export] public string VolleyOwnClip = "btelesa_boo_spit";
    [Export] public bool CopyVolley = false;
    /// <summary>The spit (SmsBooVolley's knobs, set here as a template): how many Bomb Boos out of the MOUTH, the time between them, how high over the mouth they
    /// lob (metres), how far about Mario they come down (metres; the first within VolleyAimedWithin of him, the rest anywhere out to VolleyScatter), the
    /// blast's reach on the floor and how high it reaches (Mario's feet higher are over it: the jump), whether the LAST one is a DUD -- a live Bomb Boo that
    /// floats where it lands for Mario to grab, at least VolleyDudMinFromMario from him -- and how long its fuse burns once down (0 = it never blasts on its own).
    /// 203 (Jaysonn: "let's not have a dud for King Boo's Bomb Boo attack"): VolleyDud is OFF -- every Boo he spits is lit and blasts where it lands; on = 200's dud.
    /// 229: the volley's wall (its WallInset inside the arena's edge) is measured from the STONE's edge (SmsArenaFloor.StoneRadius, 25.1 m), not the model's span (26.4).</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int VolleyCount = 3;
    [Export] public float VolleySpacing = 0.4f, VolleyLobHeight = 9f, VolleyScatter = 5f, VolleyAimedWithin = 1f, VolleyBlastRadius = 3.5f, VolleyBlastHeight = 1.6f;
    [Export] public bool VolleyDud = false;
    [Export] public float VolleyDudSeconds = 6f, VolleyDudMinFromMario = 2.5f;
    [ExportGroup("The fight (311): the Bomb Boo RING")]
    /// <summary>311 (Jaysonn, of the volley: "i wanna redo it since its too easy to dodge" ... "king boo teleports to the middle that spits 6 of them out
    /// around him to give an AOE type feel"): his Bomb Boo attack is a RING. He vanishes and arrives over the MIDDLE of the arena (his teleport), rears
    /// back, and turns a full circle spitting lit Bomb Boos, a turn's share apart; they land in a ring around him and blast in the order he spat them.
    /// Off = the volley as it was before 311 (VolleyCount of them lobbed at Mario from where he stands). A copy never makes the ring (it spits the
    /// old volley, when CopyVolley lets it); a copy waiting near the middle is sent to another spot as he comes, and should one be BUSY there (in an
    /// attack of its own) he picks another move this time, so two of him never stand in one place.</summary>
    [Export] public bool VolleyRing = true;
    /// <summary>The ring: how many Bomb Boos; the seconds between them (he turns as he spits, easing into the turn and out of it: the whole turn
    /// takes RingCount + 1 times RingSpacing); how high over his mouth they lob, metres (lower = down sooner: 2 is about 1.4 s in the air, 9 -- the
    /// old volley's -- 2.25 s); each blast's reach on the floor, metres (the old volley's is 3.5), and how high it reaches, metres: Mario's feet
    /// higher than that are over it. 4 = NO standing jump is over it (his full jump tops out near 3.5 m): the ring is got out of, not jumped. 2.5 =
    /// a full jump is over it for some 0.4 s of its arc. 1.6 (the old volley's) = a hop is, for 0.6 s.</summary>
    [Export(PropertyHint.Range, "3,12,1")] public int RingCount = 6;
    [Export] public float RingSpacing = 0.18f, RingLobHeight = 2f, RingBlastRadius = 5.5f, RingBlastHeight = 4f;
    /// <summary>Where the ring lands. RingAtMario ON: at MARIO's distance from King Boo as the first Boo leaves, the first Boo coming down on Mario --
    /// so wherever Mario stands he is under one and has to move in toward King Boo or out; never nearer than RingMinRadius (closer than the blast's
    /// reach, the blasts cover the middle too: standing under him is no shelter) nor further than RingMaxRadius, metres (19.5 keeps the whole of a
    /// 5.5 m blast on the stone, whose edge is 25 m out). OFF: always RingRadius from him (a ring Mario can learn to stand clear of), the first Boo
    /// toward Mario all the same.</summary>
    [Export] public bool RingAtMario = true;
    [Export] public float RingRadius = 12f, RingMinRadius = 5f, RingMaxRadius = 19.5f;
    [ExportGroup("The fight (201): the AMBUSH from below")]
    /// <summary>201 (Jaysonn: "lets do 1" -- the ambush from below): he SINKS where he stands (the hide clip, the fade, his poof -- AmbushSinkSeconds) and his glow
    /// POOL (the rise's glow and wisps, AmbushPoolSize m across) HUNTS Mario across the stone for AmbushHuntSeconds -- sliding toward his feet at AmbushHuntSpeed,
    /// AmbushHuntQuicken times that by the end -- then STOPS and flares for AmbushTellSeconds (the tell), and he ERUPTS there (the appear clip's leap through
    /// the floor, the rise's burst, kick and stars) with a shock RING racing out to AmbushRingRadius over AmbushRingSeconds: a Mario within it whose feet are
    /// under AmbushRingHeight is hit (the common enemy damage) -- a jump at the break clears it. He is up at the pool's spot (the ambush moves him), the wait.
    /// Under the floor he cannot be hit. The weight among the attacks.</summary>
    [Export] public bool AmbushOn = true;
    [Export(PropertyHint.Range, "0,10,0.5")] public float AmbushWeight = 1f;
    [Export] public float AmbushSinkSeconds = 0.5f, AmbushHuntSeconds = 3f, AmbushHuntSpeed = 6f, AmbushHuntQuicken = 1.6f, AmbushTellSeconds = 0.45f;
    [Export] public float AmbushPoolSize = 7f, AmbushRingRadius = 5f, AmbushRingSeconds = 0.45f, AmbushRingHeight = 1.6f;
    [Export] public Color AmbushRingColor = new Color(0.8f, 0.7f, 1f, 0.9f);
    [ExportGroup("The fight (201): the BOO CIRCLE (Super Mario World's ghost houses)")]
    /// <summary>201 (Jaysonn: "a circle of boos attack similar to how ghost houses used to have them in super mario world"): his laugh through the tell (the crown
    /// CircleCrownColor, CircleTellSeconds), then a RING of hotel Boos (SmsBooCircle: CircleCount places, CircleGap of them empty -- the gap) forms about Mario,
    /// CircleRadius out, CircleHeight over the floor, turning once every CircleRevSeconds; it holds CircleHoldSeconds, then CLOSES to CircleMinRadius by
    /// CircleSeconds (drifting after him at CircleDriftSpeed), and fades. A Boo touching Mario hurts him (the common enemy damage); out through the gap, or over
    /// (a Boo's top is CircleHeight + its half height). CircleWatchSeconds after the ring is up, the wait (the ring runs on its own; one at a time). A hit on him
    /// through it fades the ring.</summary>
    [Export] public bool CircleOn = true;
    [Export(PropertyHint.Range, "0,10,0.5")] public float CircleWeight = 1f;
    [Export] public Color CircleCrownColor = new Color(0.75f, 0.55f, 1f);
    [Export] public float CircleTellSeconds = 0.8f, CircleWatchSeconds = 0.5f;
    [Export] public string CircleClip = "";
    /// <summary>305: HIS OWN CLIP for the Boo circle (a clip of the rematch's own, played by its markers as 300's is): through the tell he STIRS the ring
    /// up -- his whole body swung round once in a circle, the tongue its spoon -- gathers small, and bursts OPEN, arms flung wide, as the Boos appear
    /// about Mario (the start .. "ring", in CircleTellSeconds); through his watch he comes down into his wait ("ring" .. the end). "" = CircleClip
    /// (the laugh) looped, as before 305.</summary>
    [Export] public string CircleOwnClip = "btelesa_ring_stir";
    [Export(PropertyHint.Range, "3,16,1")] public int CircleCount = 8;
    [Export(PropertyHint.Range, "1,4,1")] public int CircleGap = 1;
    [Export] public float CircleRadius = 7f, CircleMinRadius = 1f, CircleHeight = 1.5f, CircleRevSeconds = 4f, CircleHoldSeconds = 2f, CircleSeconds = 8f, CircleDriftSpeed = 1f;
    private string CircleClipNow => string.IsNullOrEmpty(CircleClip) ? BckLaugh : CircleClip;
    [ExportGroup("The fight (169): Ghost Wind")]
    /// <summary>The wind runs at all; the crown's colour for it (the doc: pink, for now); the tell before the tornados rise; how long he watches after they
    /// have risen before the wait; the clip and voice through it.</summary>
    [Export] public bool WindOn = true;
    [Export] public Color WindCrownColor = new Color(1f, 0.45f, 0.8f);
    [Export] public float WindTellSeconds = 0.6f, WindWatchSeconds = 0.6f;
    [Export] public string WindClip = "btelesa_laugh", WindSe = "MSD_SE_BS_TELESA_V_LAUGH2";
    /// <summary>302: HIS OWN CLIP for the wind (a clip of the rematch's own, played by its markers as 300's is): through the tell he coils back and whips
    /// round like a TOP, spun out flat, arms and tongue streaming (the start .. "whirl", in WindTellSeconds); he is at full spin as the tornados break
    /// the floor, and spins down to a stop facing Mario as they rise ("whirl" .. the end, in WindWatchSeconds). "" = WindClip looped, as before 302.</summary>
    [Export] public string WindOwnClip = "btelesa_wind_whirl";
    /// <summary>The tornados (SmsGhostWind's knobs, set here as a template): how many, how far out from the arena's middle they rise (x its radius), how far from
    /// Mario at least, how long they live; how fast they come at him (m/s) and how quickly they can turn (degrees a second); the funnel's height; the wind's reach
    /// about the axis; the fling's speed (the game's throw units: 140 lifts Mario 33 m) and how much of it is up; the grace after a fling.</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int TornadoCount = 5;   // 195 (Jaysonn: "spawn 5 tornados"): 2 -> 5
    [Export] public float TornadoSpawnRadius = 0.7f, TornadoMinFromMario = 8f, TornadoSeconds = 7f, TornadoSpeed = 6f, TornadoTurnDegPerSec = 70f, TornadoHeight = 8f, TornadoRadius = 1.7f;
    /// <summary>195 (Jaysonn: "have the wind pattern go into the middle then back out while circling around the arena"): the tornados' PATTERN -- Spiral: the five rise
    /// evenly spaced on a ring TornadoSpawnRadius out and the ring CIRCLES the arena at TornadoSpeed along it (all one way, a random way each attack) while it
    /// breathes IN to TornadoInnerRadius (x the arena's: 0.12 of 26 m is 3 m -- they bunch at the middle without sitting on each other) and back OUT,
    /// TornadoSpiralCycles times over TornadoSeconds. Hunt: 169's -- each comes at Mario.</summary>
    [Export] public SmsGhostWind.Patterns TornadoPattern = SmsGhostWind.Patterns.Spiral;
    [Export(PropertyHint.Range, "0,0.6,0.01")] public float TornadoInnerRadius = 0.12f;
    [Export(PropertyHint.Range, "0.5,3,0.5")] public float TornadoSpiralCycles = 1f;
    [Export] public float FlingSpeed = 85f, FlingUpK = 0.75f, FlingGraceSeconds = 2f;
    [ExportGroup("The fight (285): the SLOT MACHINE THROW")]
    /// <summary>285 (Jaysonn: "one more attack for the rematch -- one where he throws the slot machine as the first attack; the vibe of 'I don't want Mario to use a
    /// machine or King Boo to use the machine'; the slot machine thrown around and breaking; his first attack every time and then random from there"): the casino's
    /// slot machine comes down with him. SlotThrowFirst: his FIRST move, every fight -- the machine rises out of the floor WITH him at the fight's start (his spawn
    /// rise), hangs in his magic in front of him (SlotHoldDistance toward Mario, its bottom SlotHoldClearance over the floor), its reels spinning to a JACKPOT
    /// through his wait; then the move: a beat (SlotHeldBeat), the wind-up (SlotWindupSeconds: it lifts SlotOverheadLift over his head, leaning back; his clip and
    /// voice SlotThrowClip / SlotThrowSe; the crown SlotCrownColor through it), the THROW at Mario -- where he is plus SlotLeadSeconds of his run, kept on the
    /// stone -- HURLED at SlotThrowSpeed (285d: by speed, SlotFlightMinSeconds..SlotFlightSeconds), SlotArcHeight over the line, SlotTumbleTurns end over end, a
    /// whoosh (SlotFlySe), its shadow and a gold ring pulsing on the floor; the landing
    /// hits within SlotHitRadius (Mario under SlotHitHeight), the machine BREAKS (SmsSlotThrow: SlotShards of the frame flung out, its three reels ROLLING off at
    /// SlotReelSpeed for SlotReelRollSeconds -- one running over Mario hurts him, one off the edge falls -- SlotCoins of jackpot, black smoke, a crash, a scorch).
    /// He goes back to the wait SlotWatchSeconds after the release; the pieces run on their own. It is gone after that: SlotThrowWeight (0) puts the throw in
    /// the random pool for later -- a fresh machine conjured up out of the floor in front of him (SlotRiseSeconds, spinning SlotSpinSeconds before the wind-up).
    /// Copies never throw it. A hit on him while he holds it drops it where it is. SlotThrowOn off = the fight as 284 left it.</summary>
    [Export] public bool SlotThrowOn = true;
    [Export] public bool SlotThrowFirst = true;
    /// <summary>285b: the opener after Mario DIED and the fight restarted (no card, no cutscene: he spawns in place) -- off: the fight opens with the roster, the
    /// machine never comes; on: it is conjured up out of the floor before him as a later throw's would be.</summary>
    [Export] public bool SlotThrowAfterMiss = false;
    [Export(PropertyHint.Range, "0,10,0.5")] public float SlotThrowWeight = 0f;
    [Export] public PackedScene SlotScene;
    [Export] public Color SlotCrownColor = new Color(1f, 0.8f, 0.25f);
    [Export] public string SlotThrowClip = "btelesa_laugh", SlotThrowSe = "MSD_SE_BS_TELESA_V_LAUGH2", SlotCrashSe = "MSD_SE_OBJ_GLASS_BREAK";
    /// <summary>The hold: SlotHoldDistance before him toward Mario; its bottom SlotHoldClearance over the floor -- 285b: measured from the FLOOR, not from him (his hover
    /// bob no longer carries it; Jaysonn: "bobbing up and down into the floor"), 2.0 from 1.2, and its own float only lifts it from there, never under.</summary>
    [Export] public float SlotHoldDistance = 10f, SlotHoldClearance = 2.0f, SlotHeldBeat = 0.4f, SlotRiseSeconds = 0.8f, SlotSpinSeconds = 1.6f;
    /// <summary>He throws once the reels have LANDED their jackpot (the casino's stop runs 3-5 s from the spin's start: one drum, then the other two), or after this
    /// much waiting past the beat / the spin -- whichever comes first.</summary>
    [Export(PropertyHint.Range, "0,8,0.1")] public float SlotJackpotWaitMax = 3f;
    /// <summary>285d (Jaysonn: "a more quicker throw. its too easy to dodge and should be like a more 'OH SHOOT HES THROWING THAT AT ME'"): the WIND-UP 0.55 s (0.9
    /// before) and the flight by SPEED -- SlotThrowSpeed m/s along the floor from over his head to the target (a far Mario gets a little longer, a near one less),
    /// never shorter than SlotFlightMinSeconds nor longer than SlotFlightSeconds (the cap; before 285d that was the whole flight's time, 1.5 s) -- on a flatter arc
    /// (SlotArcHeight 3 m over the line, 6 before), at where Mario will be SlotLeadSeconds into his run (0.3). Mario runs 11.5 m/s: the old 1.5 s let him jog 17 m
    /// clear of the 6 m hit; now (~0.6 s for a 20 m throw) he has to CUT or turn back at the release. A whoosh (SlotFlySe, from Petey's wings) goes with it.</summary>
    [Export] public float SlotWindupSeconds = 0.55f, SlotOverheadLift = 6f, SlotThrowSpeed = 30f, SlotFlightMinSeconds = 0.4f, SlotFlightSeconds = 0.85f, SlotArcHeight = 3f, SlotTumbleTurns = 1.25f, SlotLeadSeconds = 0.3f, SlotWatchSeconds = 0.4f;
    [Export] public string SlotFlySe = "MSD_SE_BS_BSPAKU_FLY_NVOICE";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float SlotFlyDb = 2f;
    [ExportGroup("The fight (299): the slot machine SWUNG and hurled")]
    /// <summary>299 (Jaysonn: "make it seem like king boo is throwing it rather than it just being launched ... hurl it around himself and making an animation
    /// of king boo swinging it around himself throwing it at mario"): the throw's wind-up is HIS -- a clip of his whole body (SlotSwingClip, in the scene's
    /// Clips player: assets/Sms/Rematch/Anims/btelesa_slot_swing.tres, made from tools/anim/slotswing_curves.py) with the machine ON HIS RIGHT HAND: it comes
    /// round his right side to the hand, he winds back with it, HEAVES it once round himself -- leaning away from it, the arm pulled long -- and lets go
    /// as it comes out on his right with its own heading on Mario; then the flight as before, the machine keeping the swing's turn and its speed off the
    /// hand. The clip's four markers are the beats the game reads ("take" / "caught": the machine leaves where it hung and is on the hand; "release" /
    /// "release_by": the window he may let go in -- he does when the machine is heading at Mario, or at the window's end). SlotSwingOn off = 285's
    /// throw (the machine lifted over his head on its own, his laugh clip, launched from there: SlotWindupSeconds, SlotOverheadLift).</summary>
    [Export] public bool SlotSwingOn = true;
    [Export] public string SlotSwingClip = "btelesa_slot_swing";
    /// <summary>How fast the swing's clip plays (1 = as made: 2.1 s to the release; 1.3 = a quicker swing, the machine quicker in his hand with it).</summary>
    [Export(PropertyHint.Range, "0.5,2,0.05")] public float SlotSwingSpeed = 1f;
    /// <summary>The carry: the machine's back is to SlotSwingHand (a joint of his), SlotSwingGap metres off it past its reels, SlotSwingLift over it; its
    /// bottom swings OUT with the turn, SlotSwingTiltDeg at 300 degrees a second.</summary>
    [Export] public string SlotSwingHand = "jnt_rhand2";
    [Export(PropertyHint.Range, "0,4,0.1")] public float SlotSwingGap = 0.3f;
    [Export(PropertyHint.Range, "-4,4,0.1")] public float SlotSwingLift = 0f;
    [Export(PropertyHint.Range, "0,40,1")] public float SlotSwingTiltDeg = 16f;
    /// <summary>The flight after a swing: SlotSwingSpinCarry of the swing's own turn kept about the vertical (1 = it goes on turning as it turned in his
    /// hand; 0 = only 285's end-over-end tumble), and how much quicker than the flight's even speed it may leave his hand (SlotSwingSpeedCarry: it
    /// slows from that and lands at the same moment, so the dodge is the same; 1 = the even speed whatever the swing's).</summary>
    [Export(PropertyHint.Range, "0,1.5,0.05")] public float SlotSwingSpinCarry = 1f;
    [Export(PropertyHint.Range, "1,2,0.05")] public float SlotSwingSpeedCarry = 1.5f;
    /// <summary>A rush of air each time the machine goes by in front of him and behind him (the release's whoosh is SlotFlySe as before); empty = none.</summary>
    [Export] public string SlotSwingSwishSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE";
    [Export(PropertyHint.Range, "-24,6,0.5")] public float SlotSwingSwishDb = -7f;
    [ExportGroup("The fight (285): the slot machine's lights, its landing and its pieces")]
    /// <summary>287 (Jaysonn: "the slot machine should have those cool lights you added in the original fight for the sake of keeping it consistent"): the casino's
    /// MARQUEE on the thrown machine (SmsSlotMarquee: 282c's 38 chasing bulbs round the reels' window, warm white and red, and the two pulsing glows at its top
    /// corners) -- it rides with the machine through the hold, the lift and the throw and goes out at the break. The bulbs' brightness (the lit ones; over 1
    /// the glow blooms them), the glows' energy, the chase's steps a second. SlotLightsOn off = the machine plain, as 285 had it.</summary>
    [Export] public bool SlotLightsOn = true;
    [Export(PropertyHint.Range, "1,10,0.1")] public float SlotLightsBulbBrightness = 6f;
    [Export(PropertyHint.Range, "0,20,0.1")] public float SlotLightsGlowEnergy = 3f;
    [Export(PropertyHint.Range, "0,20,0.5")] public float SlotLightsChaseHz = 6f;
    [Export] public float SlotHitRadius = 6f, SlotHitHeight = 4f;
    [Export(PropertyHint.Range, "0,40,1")] public int SlotShards = 12;
    [Export(PropertyHint.Range, "0,40,1")] public int SlotCoins = 12;
    [Export] public bool SlotReelsRoll = true;
    [Export] public float SlotReelSpeed = 9f, SlotReelRollSeconds = 3.5f, SlotReelSpreadDeg = 35f;
    /// <summary>The machine's finish here: the game draws its frame unlit and black (a hole in this dark arena), so it gets the casino's glossy LACQUER and matte drums
    /// (the lit casino's own treatment, SmsCasinoLights); off = the game's paint as is.</summary>
    [Export] public bool SlotLitFinish = true;
    [Export] public Color SlotMarkColor = new Color(1f, 0.78f, 0.25f, 0.9f), SlotRingColor = new Color(1f, 0.72f, 0.3f, 0.9f), SlotSmokeColor = new Color(0.1f, 0.08f, 0.12f, 0.95f);
    /// <summary>285b (Jaysonn: the break "feels like meh ... add some effect and maybe screen shake"): the landing's WEIGHT -- the camera shake (x the game's super
    /// hip-drop shake; 0 = none -- 285c: 0.8 from 1.6, Jaysonn: "less screen shake"), the thud under the glass break (Petey's body-slam landing; empty = none)
    /// and how loud, the floor's stone chips kicked up, how much harder the shards fly (x). The flash and the dust wave come with them.</summary>
    [Export(PropertyHint.Range, "0,4,0.1")] public float SlotLandShake = 0.8f;
    [Export] public string SlotThudSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float SlotThudDb = 6f;
    [Export(PropertyHint.Range, "0,40,1")] public int SlotDebris = 14;
    [Export(PropertyHint.Range, "0.2,3,0.05")] public float SlotShardKick = 1.35f;
    [ExportGroup("The SHOWCASE (319): every attack once, for a video")]
    /// <summary>319 (Jaysonn: "for the youtube video lets have king boo do at least every attack once, so in phase one go thru the normal attacks,
    /// phase 2 after every hit do one of the speical attacks and same for phase 3 so we can see them all"): FOR A VIDEO -- tick it and the fight
    /// shows everything he has. His own attacks come in ShowcaseOrder's order, each once before any comes round again (the slot machine is still his
    /// opener, and his teleports between attacks go on as ever); one that a hit CUTS SHORT comes again as his next attack. In PHASE 2 every hit is
    /// followed by one of the DUO's attacks, and in the FINAL PHASE by one of the ULTIMATE's -- three hits a phase, so every kind of each is
    /// seen, in ShowcaseSpecials' order (each phase has kinds of its own: 321, 322, 324 -- phase 2 shows Stomp, Wall, Bolts and the final phase
    /// BigOne, Painting, Giant). They begin straight out of the hit's tumble (on the hit that begins a phase: as his first move after the
    /// split's cutscene) and only then: no chance, no forcing; UltimateKind, DuoKind, UltimatesPerFight and DuosPerFight are not read. Hold your
    /// hits in phase 1 till he has been through the list and all of it is seen there; what is left of it comes between the specials otherwise.
    /// Leave it off to play the fight.</summary>
    [Export] public bool ShowcaseFight = false;
    /// <summary>The showcase's order, by name: Lick, Smash (the Sleepy Boo), Lightning (the walls), Breath (the freeze), Fireballs (the lava balls),
    /// Wind (the tornados), Volley (the Bomb Boo ring), Ambush (from below), Circle (the Boo circle) -- and SlotThrow, to see the slot machine
    /// again after his opener. Leave a name out and the showcase never does that one; one that is switched off is passed over. Then the order of
    /// the specials' kinds: Stomp, Wall, Bolts, BigOne, Painting, Giant -- each phase does those of them that are its own (the duo: Stomp, Wall,
    /// Bolts; the ultimate: BigOne, Painting, Giant).</summary>
    [Export] public string ShowcaseOrder = "Lick, Smash, Lightning, Breath, Fireballs, Wind, Volley, Ambush, Circle";
    [Export] public string ShowcaseSpecials = "Stomp, Wall, Bolts, BigOne, Painting, Giant";
    [ExportGroup("The SOLO (331): phase 1's BOO SNAKE")]
    /// <summary>331 (Jaysonn: "what about an ult for just the solo phase? after the seocnd hit he does an ultimate attack"; of the ideas put to
    /// him: "i kinda like the boo snake lets make it and see how it feels"): in PHASE 1 -- he is alone, no fake out yet -- King Boo does one big
    /// attack of his own, once a fight: THE BOO SNAKE. It begins straight out of the tumble of the hit that leaves him SoloAtHp hit points
    /// (7 = after his second hit; 0 = never). Off = never. It belongs to phase 1: keep SoloAtHp over the hit points at which his first fake
    /// splits off (9 hit points, a fake every 3 hits: 6) -- at that or under, the snake never comes. It is run by the same node as the duo
    /// and the ultimate (SmsUltimate; its kind is SmsUltimateSnake), so the Bomb Boo supply keeps away through it as through those.</summary>
    [Export] public bool SoloOn = true;
    [Export(PropertyHint.Range, "0,12,1")] public int SoloAtHp = 7;
    /// <summary>FOR TRYING IT: the fight starts as ever -- all his hit points, nobody split off -- but with no slot machine opener, and the Boo
    /// Snake is his first move. Leave it off to play the fight. (UltimateTest or DuoTest, ticked as well, wins.)</summary>
    [Export] public bool SoloTest = false;
    /// <summary>THE SNAKE. The gather (SnakeGatherSeconds): he laughs, vanishes, and comes back beyond the arena's far edge as the camera sees
    /// it (SnakeBeyondEdge metres out from the edge, SnakeHangHeight over the floor's level), rearing back. Then for SnakeSeconds a LINE OF
    /// BOOS pours out of his mouth, arcs over the arena (SnakeArcHeight: how high) and comes down on the spot Mario stood on as it began --
    /// and from there it FOLLOWS THE EXACT PATH MARIO RAN, its head SnakeDelay seconds behind him (SnakeDelayEnd by the end: it closes up;
    /// smaller = harder). Stand still that long and the head is on him. The line keeps growing as long as Boos are left to come out
    /// (SnakeBoos of them, SnakeSpacing metres apart: 40 at 2 m = a line 78 m long), so the floor fills with the road he ran. Touching a
    /// Boo hurts: do not cross your own trail -- or JUMP it (a Boo is 2 m to its top). After it he comes back over the arena
    /// (SnakeReturnRadius metres from its middle), laughs (SnakeAfterSeconds) and goes back to his wait. He cannot be hit through it.</summary>
    [Export] public float SnakeGatherSeconds = 1.5f, SnakeSeconds = 12f, SnakeAfterSeconds = 1f, SnakeReturnRadius = 16f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float SnakeDelay = 1.4f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float SnakeDelayEnd = 0.9f;
    [Export(PropertyHint.Range, "8,80,1")] public int SnakeBoos = 40;
    [Export(PropertyHint.Range, "1.2,4,0.1")] public float SnakeSpacing = 2f;
    /// <summary>A hit ENDS it (on): the Boo that touches Mario is the last -- they laugh and the whole line pops away, so the snake costs one
    /// hit at the most. Off: the line runs on to its time (it cannot hit again for SnakeHitGrace seconds).</summary>
    [Export] public bool SnakeEndsOnHit = true;
    [Export] public float SnakeHitGrace = 2.5f;
    /// <summary>The Boos: their size (x the hotel Boo's own 1.4 m: 1.25 = 1.75 m across, 2 m to its top -- the Double Stomp's ring's), how
    /// far over the floor their undersides ride (metres: small, so there is no way under), and how much of a Boo hits (0.85: a little inside
    /// its body, and its top lower by as much -- a touch that looks like a miss is a miss).</summary>
    [Export(PropertyHint.Range, "0.5,2.5,0.05")] public float SnakeBooScale = 1.25f;
    [Export] public float SnakeBooFloorGap = 0.2f;
    [Export(PropertyHint.Range, "0.5,1.2,0.05")] public float SnakeBooHitK = 0.85f;
    /// <summary>The FENCES (off = none): without them one big lap of the arena beats the snake. Every SnakeFenceEvery seconds (the first
    /// SnakeFenceFirst seconds in) a ROW of SnakeFenceBoos Boos breaks off in the air and drops shoulder to shoulder ACROSS THE WAY MARIO
    /// IS RUNNING, on a strip lit on the floor ahead of him SnakeFenceTell seconds before they are down -- where his run will have him
    /// SnakeFenceAhead seconds after that (smaller = it comes down closer in front of him = harder). Jump it or go round. It sits there
    /// SnakeFenceSit seconds and pops. The strip is exactly as wide as the Boos hit. None is dropped while he is hardly moving.</summary>
    [Export] public bool SnakeFences = true;
    [Export(PropertyHint.Range, "1,9,1")] public int SnakeFenceBoos = 5;
    [Export] public float SnakeFenceFirst = 3f, SnakeFenceEvery = 2.6f, SnakeFenceTell = 0.9f, SnakeFenceAhead = 0.35f, SnakeFenceSit = 2.5f;
    /// <summary>The look: SnakeTrail -- glowing dots on the floor along the road Mario ran, between him and the line's head: where the Boos
    /// are about to go. OFF as it comes (331b, Jaysonn: "lets not have the dotted trail line. since i feel like its taking awway from
    /// figuring out the attack"): nothing on the floor shows the road, the player works out for himself that the line runs where he ran.
    /// On = the dots are back. (The circle where the line first comes down and the fences' strips are not part of it: they stay.)
    /// SnakeColor: the dots', the circles' and his crown's colour through it. Where he hangs through it (see above), and how high the
    /// line arcs over the arena on its way down from his mouth.</summary>
    [Export] public bool SnakeTrail = false;
    [Export] public Color SnakeColor = new Color(0.62f, 0.82f, 1f);
    [Export(PropertyHint.Range, "11.5,18,0.5")] public float SnakeBeyondEdge = 12f;
    [Export(PropertyHint.Range, "0,12,0.5")] public float SnakeHangHeight = 1.5f;
    [Export(PropertyHint.Range, "2,16,0.5")] public float SnakeArcHeight = 7f;
    /// <summary>He KEEPS TO THE FAR SIDE (on): as the camera turns with Mario he glides round the arena, beyond its edge, to stay where
    /// the camera is looking -- in the picture, never beside the camera or between it and Mario. SnakeFarSideRate: how fast he may go
    /// round, in degrees of the arena a second (Mario's own lap near the edge turns the camera about 40). Off: he stays on the spot he
    /// came in on.</summary>
    [Export] public bool SnakeFarSide = true;
    [Export(PropertyHint.Range, "10,240,5")] public float SnakeFarSideRate = 120f;
    /// <summary>A Boo IN THE AIR cannot hurt, and looks it: on its way from his mouth -- the line's over the arena, a fence's to its strip
    /// -- it is a see-through ghost, this solid (0.45 = under half; 1 = as solid as one on the floor), and turns solid as it lands.</summary>
    [Export(PropertyHint.Range, "0.15,1,0.05")] public float SnakeAirOpacity = 0.45f;
    /// <summary>His own clip through it (he holds its thrust, mouth open, while the Boos come out). The sounds: the line setting out, a Boo
    /// leaving his mouth (one in three is heard), the head or a fence coming down, Boos popping away -- and their level. SnakeSoundWide: he
    /// hangs beyond the far rim, about 80 m from the camera, where the game's distance rule fades a sound to nothing: on, they are heard
    /// all over the arena at their own level.</summary>
    [Export] public string SnakeOwnClip = "btelesa_boo_spit";
    [Export] public string SnakeStartSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", SnakeBooSe = "MSD_SE_EN_TELESA_APPEAR", SnakeFenceSe = "BOOLOSSUS_PON", SnakePopSe = "MSD_SE_EN_TELESA_DISAPPEAR";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float SnakeDb = 0f;
    [Export] public bool SnakeSoundWide = true;
    [ExportGroup("The ULTIMATE (313): the final phase's all-three attack")]
    /// <summary>313 (Jaysonn: "an desperatio attack in the final phase would be very cool as a all three cordinated attack ... an ultimate attack for the final
    /// phase. that happens rarely but is triggered before the final hit if it hasent happened yet"; then, of the concepts put to him, "can you make all three?"):
    /// in the FINAL PHASE -- three of him out, his last UltimateFromHp hit points -- the real King Boo and both fakes do ONE BIG ATTACK TOGETHER, once a fight.
    /// Each move of his there it begins by UltimateChance (rare); and if he gets down to UltimateForceAtHp hit points without having done it, it begins
    /// straight out of that hit's tumble -- so it is always seen before the final hit. Whatever any of them was doing is called off for it, and every attack
    /// still live in the arena fades away. Off = never.</summary>
    [Export] public bool UltimateOn = true;
    /// <summary>WHICH ultimate. Random = one of them, picked afresh each fight. BigOne (313, 316): they gather about the arena's middle and feed one Bomb
    /// Boo, each spitting a Boo into it, till it is a giant -- hit the real King Boo before it is full and it fizzles; else it blasts the whole floor but the rim.
    /// Painting (322): from beyond the arena's far edge each of them slams a huge gold picture frame down flat where Mario is, one after another in a
    /// quick chain -- run out of the lit rectangle before it lands (its knobs are in their own group below). It has the place of the dash (314's
    /// star: Jaysonn, "i feel the dash attack is not vey good"), which is out of the game (327). Giant (315): the fakes
    /// fly into him and he swells to three times his size beyond the rim; he slams his tongue down on lit strips, then sweeps it across the whole
    /// floor -- jump it.</summary>
    public enum UltimateKinds { Random, BigOne, Painting, Giant }
    [Export] public UltimateKinds UltimateKind = UltimateKinds.Random;
    /// <summary>His hit points left when the ultimate may begin (3 = the final phase: both fakes are out by then), the chance it begins each time he picks a
    /// move there (0 = only when forced), the hit points at which it is forced if it has not happened (1 = before the final hit; 0 = never forced), and how
    /// many a fight may see.</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int UltimateFromHp = 3;
    [Export(PropertyHint.Range, "0,1,0.01")] public float UltimateChance = 0.1f;
    [Export(PropertyHint.Range, "0,12,1")] public int UltimateForceAtHp = 1;
    [Export(PropertyHint.Range, "1,3,1")] public int UltimatesPerFight = 1;
    /// <summary>All three crowns flare this colour as the ultimate begins (no other attack's: green).</summary>
    [Export] public Color UltimateCrownColor = new Color(0.4f, 1f, 0.35f);
    /// <summary>326 (Jaysonn: "can you make sure all the graphics your making with the attacks look good? ... giving a little glow maybe?"):
    /// the LIGHT ON THE FLOOR that shows where a special attack will hit -- the big one's disc, the painting's rectangle, the giant's strips,
    /// the stomp's circles, the wall's lane, the bolts' rings. Its edge was a flat band; it is a hot line right on the edge now, with its glow
    /// dying away inward (the same shape, the same place, the same timing). 1 = that; 0 = the flat band it was; between = between.</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float UltimateMarkGlow = 1f;
    /// <summary>FOR TRYING IT: the fight starts in the final phase -- his hit points down to UltimateFromHp, both fakes out, the final sky -- with no slot
    /// machine opener, and the ultimate is his first move. Leave it off to play the fight.</summary>
    [Export] public bool UltimateTest = false;
    [ExportGroup("The DUO (317): phase 2's attack for the two of him")]
    /// <summary>317 (Jaysonn: "we should also make attacks like this for phase 2 that invloce just the 2. the real and the fake. the tounge attack
    /// works and sliding attack but the bomb one should be different. mind you i still want these to be hard to dodge"): in PHASE 2 -- the real King Boo
    /// and his first fake, from DuoFromHp hit points down to the final phase's -- the TWO of them do one big attack of their own together (DuoKind:
    /// the double stomp, the wall of Boos or the bolts), once a fight. Each move of his there it begins by DuoChance (rare); and if he gets down to DuoForceAtHp hit points without having done it, it
    /// begins straight out of that hit's tumble -- so it is always seen before the hit that ends the phase. Off = never. It is run by the same node
    /// as the ultimate (SmsUltimate, told it is a duo) and uses each kind's own knobs, but for the few below.</summary>
    [Export] public bool DuoOn = true;
    /// <summary>WHICH one. Random = one of them, picked afresh each fight. Stomp (324): the DOUBLE STOMP -- the two take turns slamming down on
    /// Mario's spot, each slam sending a ring of Boos out across the floor to jump (its knobs are in their own group below). It has the
    /// place of the big one (Jaysonn: "the bomb one is kinda lame in the 2 boo phase"), which the duo no longer does -- the big one is the
    /// final phase's alone. Wall (321): the two hold the ends of a WALL OF BOOS and drive it across the whole floor -- one gap in it to run to (its knobs are
    /// in their own group below). It has the place of the dash (317's star for two: Jaysonn, "i feel the dash attack is not vey good"), which is
    /// out of the game (327). 317b (Jaysonn: "lets remove the tounge attack from the 2nd phase. since adding one boo to king wouldnt make much
    /// sense"): the GIANT is not one of the duo's either -- his tongue is the final phase's alone. Bolts (320): the duo's OWN -- they charge
    /// lightning between them and call bolts down on rings that light about the floor (its knobs are in their own group below).</summary>
    public enum DuoKinds { Random, Stomp, Wall, Bolts }
    [Export] public DuoKinds DuoKind = DuoKinds.Random;
    /// <summary>His hit points left when the duo may begin (6 = phase 2: his first fake is out by then; it may not begin once he is down to the
    /// ultimate's own UltimateFromHp), the chance it begins each time he picks a move there (0 = only when forced), the hit points at which it is
    /// forced if it has not happened (4 = before the hit that ends phase 2; 0 = never forced), and how many a fight may see.</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int DuoFromHp = 6;
    [Export(PropertyHint.Range, "0,1,0.01")] public float DuoChance = 0.1f;
    [Export(PropertyHint.Range, "0,12,1")] public int DuoForceAtHp = 4;
    [Export(PropertyHint.Range, "1,3,1")] public int DuosPerFight = 1;
    /// <summary>How brisk the duo is about its beginning and its end: the gathering before the attack and the coming back after it take this much of
    /// the ultimate's own time (1 = as long as the ultimate's; 0.6 = four tenths off). The attack itself -- every tell, speed and hit -- is as the
    /// ultimate's.</summary>
    [Export(PropertyHint.Range, "0.4,1,0.05")] public float DuoPace = 0.6f;
    /// <summary>FOR TRYING IT: the fight starts in phase 2 -- his hit points down to DuoFromHp, his first fake out -- with no slot machine opener, and
    /// the duo is his first move. Leave it off to play the fight. (UltimateTest, ticked as well, wins.)</summary>
    [Export] public bool DuoTest = false;
    [ExportGroup("The DUO (324): the DOUBLE STOMP")]
    /// <summary>324 (Jaysonn: "i think we can think of one new one for the second phase the bomb one is kinda lame in the 2 boo phase"; of the
    /// ideas put to him: "Build the Double Stomp for phase 2"): the duo's kind in the big one's place. The gather (StompGatherSeconds): the two
    /// laugh and vanish. Then StompRounds rounds; in a round each of them in turn SLAMS down on Mario: he comes in over the spot, a circle
    /// lights on the floor under him -- that is where he lands -- he rears up, and StompTells seconds after the circle lit (a number a round;
    /// the last is used for any round past the list; smaller = harder) he drops. Mario inside the circle as he lands is crushed. The slam
    /// sends a RING OF BOOS out across the whole floor (325): jump it. He lies squashed a moment and is gone. StompBreaths: the seconds
    /// from one slam's landing to the next one's circle lighting (a number a round; the one after the rounds' is the finale's) -- the time
    /// Mario needs to come down from his jump over the ring: under about 0.4 the circle lights on a Mario still in the air, who lands
    /// with no time left to run out of it (smaller = harder). After the last they come back in over the arena (StompReturnRadius metres
    /// from its middle), laugh (StompAfterSeconds) and go back to their waits. Neither can be hit through it.</summary>
    [Export] public float StompGatherSeconds = 1.1f;
    [Export(PropertyHint.Range, "1,6,1")] public int StompRounds = 2;
    [Export] public float[] StompTells = { 1.1f, 1.0f };
    [Export] public float[] StompBreaths = { 0.65f, 0.65f, 0.65f };
    [Export] public float StompAfterSeconds = 1.1f, StompReturnRadius = 16f;
    /// <summary>The FINALE, after the rounds: BOTH come down at once, side by side -- the DOUBLE stomp -- into ONE big circle
    /// (StompFinaleRadius metres: it has to hold the two of them) lit on Mario's spot: run for its edge. They land StompFinaleTell
    /// seconds after it lit, StompFinaleApart metres apart across the camera's view, and one ring goes out from the pair. Off = the
    /// rounds and no more.</summary>
    [Export] public bool StompFinale = true;
    [Export] public float StompFinaleTell = 1.35f, StompFinaleRadius = 7.8f, StompFinaleApart = 7.2f;
    /// <summary>WHERE he lands: on Mario's spot as the circle lights, led by StompLead of his run over the tell (0 = where he stands; 0.5 =
    /// halfway to where a straight run would have him by then, so running on in a straight line does not get clear). StompRadius: the
    /// circle's radius, metres; StompHitK: how much of it his body reaches (0.9: a little inside the light -- out of the light is always
    /// safe).</summary>
    [Export(PropertyHint.Range, "0,1,0.05")] public float StompLead = 0.5f;
    [Export] public float StompRadius = 4.4f;
    [Export(PropertyHint.Range, "0.5,1,0.05")] public float StompHitK = 0.9f;
    /// <summary>The slam itself: how far he rears up over his hover before he drops (metres), how long the drop takes (seconds), how long he
    /// lies squashed (seconds) and how flat (StompSquash: 1 = not at all, 0.5 = half his height), how see-through he goes while he is
    /// BETWEEN THE CAMERA AND MARIO (StompHideOpacity: 1 = he stays solid -- he is big, and a Mario behind him is hidden), the shake, the
    /// dust (0 = none), and how high over the floor his middle rests when he is down (StompRestHeight, metres at his own height: set so
    /// his underside sits on the stone).</summary>
    [Export] public float StompRise = 3f, StompDropSeconds = 0.16f, StompSitSeconds = 0.3f;
    [Export(PropertyHint.Range, "0.3,1,0.05")] public float StompSquash = 0.55f;
    [Export(PropertyHint.Range, "0.15,1,0.05")] public float StompHideOpacity = 0.4f;
    [Export] public float StompShake = 0.55f;
    [Export(PropertyHint.Range, "0,24,1")] public int StompDustPuffs = 10;
    [Export] public float StompRestHeight = 2.6f;
    /// <summary>325 (Jaysonn, of 324's ring of ghost fire: "do you think instead of ring of fire we use the boos like the boolouses attack?";
    /// then "yeah make the ring boos that go out"): the RING OF BOOS a slam sends out. As the Boolossus's wave, but they do not slow and
    /// hang: they go on out and pop away at the stone's edge. StompBoos: how many a slam sends, evenly round it (StompFinaleBoos: how many
    /// the finale's big circle sends). StompRingSpeed: how fast they go (metres a second: faster than Mario runs, so there is no outrunning
    /// them). StompBooScale: their size (x the hotel Boo's own 1.4 m: 1.25 = 1.75 m across, 2 m to its top). StompBooFloorGap: how far
    /// over the floor their undersides ride (metres: small, so there is no way under -- a jump clears them). StompBooLean: how far they
    /// tip into the rush (degrees). StompBooHitK: how much of a Boo hits (0.85: a little inside its body, and its top lower by as much;
    /// 1 = all of its body). Near the slam they are shoulder to shoulder, a wall to jump (24 of them: out to about 8 m from the slam; the
    /// finale's 32: about 10.5 m); further out there is room between two of them (more Boos = shut further out, and more to draw).
    /// StompBoosSe: the sound as they burst out.</summary>
    [Export(PropertyHint.Range, "4,40,1")] public int StompBoos = 24;
    [Export(PropertyHint.Range, "4,56,1")] public int StompFinaleBoos = 32;
    [Export] public float StompRingSpeed = 16f;
    [Export(PropertyHint.Range, "0.5,2.5,0.05")] public float StompBooScale = 1.25f;
    [Export] public float StompBooFloorGap = 0.2f, StompBooLean = 15f;
    [Export(PropertyHint.Range, "0.5,1.2,0.05")] public float StompBooHitK = 0.85f;
    [Export] public string StompBoosSe = "BOOLOSSUS_PON";
    /// <summary>The slam's own light -- his glow as he winds up and the flash under him as he lands: its bright and its deep. And the
    /// circle's colour.</summary>
    [Export] public Color StompGlowColor = new Color(0.78f, 1f, 0.9f), StompGlowColorDeep = new Color(0.08f, 0.85f, 0.5f);
    [Export] public Color StompMarkColor = new Color(0.35f, 1f, 0.7f, 0.85f);
    /// <summary>His own clip for it (the smash's call: he rears up, then chops down), and the sounds: as he comes in over the spot, the drop,
    /// the landing, as he goes -- with their level.</summary>
    [Export] public string StompOwnClip = "btelesa_smash_call";
    [Export] public string StompAppearSe = "MSD_SE_EN_TELESA_APPEAR", StompDropSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", StompLandSe = "MSD_SE_BS_BSPAKU_FALL_END", StompGoneSe = "MSD_SE_EN_TELESA_DISAPPEAR";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float StompDb = 0f;
    [ExportGroup("The DUO (321): the WALL OF BOOS")]
    /// <summary>321 (Jaysonn: "i feel the dash attack is not vey good do we have any other ideas?"; then, of the ideas put to him, "i do like wall
    /// of boos lets do that for the slide duo attack. since we only need two boos for that"): the two King Boos hold the ends of a WALL OF BOOS
    /// that spans the whole arena and drive it across the floor at Mario. There is ONE GAP in it; the wall is too tall to jump, so he runs to the
    /// gap. The gather (WallGatherSeconds): they laugh and vanish. Then WallPasses passes: the wall FORMS beyond the far rim as the camera looks
    /// (WallFormSeconds: the Boos pop in from its ends to its middle, the floor it will sweep lights -- all but the lane the gap runs down) and
    /// SWEEPS the stone toward the camera at the pass's speed (WallSpeeds: m/s, a number a pass; the last is used for any pass past the list).
    /// WallGapSeconds: the pause between two passes. After the last they come back in over the arena (WallReturnRadius from its middle) and
    /// laugh (WallAfterSeconds).</summary>
    [Export] public float WallGatherSeconds = 1.2f;
    [Export(PropertyHint.Range, "1,6,1")] public int WallPasses = 3;
    [Export] public float[] WallSpeeds = { 26f, 31f, 36f };
    [Export] public float WallFormSeconds = 0.7f, WallGapSeconds = 0.35f, WallAfterSeconds = 1.2f, WallReturnRadius = 16f;
    /// <summary>The GAP: how wide it is (WallGapWidth metres: Mario is safe a little inside its edges, where the floor is dark). It is picked
    /// afresh each pass, to one side of Mario or the other -- never where he stands, and on the stone at his depth -- as far off as a Mario who
    /// runs straight for it can make before the wall reaches him with WallSpareSeconds to spare (smaller = harder), and never further than
    /// WallGapReach metres from him.
    /// 337 (Jaysonn: "lets make the wall attack a bit harder to dodge ... smaller window to get thru just a tad smaller"): 5.2 m (it was 6) --
    /// Mario is safe within 2.2 m of its middle (2.6 before). How far off it is picked, and the time he has to reach it, are as they were.</summary>
    [Export] public float WallGapWidth = 5.2f, WallGapReach = 16f;
    [Export(PropertyHint.Range, "0.1,1.5,0.05")] public float WallSpareSeconds = 0.5f;
    /// <summary>The wall itself, its Boos packed as bricks are. WallBooScale: their size (x the hotel Boo's own 1.4 m: 1.6 = 2.2 m across).
    /// WallBooSpacing: how close they stand (1 = shoulder to shoulder; a little under = overlapping, no daylight between them; over = apart).
    /// WallRows: how many rows of them it stands, each row sat in the gaps of the one under it (3 = 6.4 m: there is no jumping it; more rows = more
    /// Boos to draw). WallFloorGap: how far over the floor the lowest hang (metres: small, so there is no way under). WallLean: how far they tip
    /// forward as it charges (degrees; 0 = upright). WallThickness: how far front to back it hits (metres). WallBeyond: how far outside the
    /// stone's edge it forms and ends. Then the colour of the lit floor; whether they laugh as every pass forms (else the first alone); the
    /// sounds as it forms, as it sets off and as it goes, and their level.</summary>
    [Export(PropertyHint.Range, "0.6,3,0.05")] public float WallBooScale = 1.6f;
    [Export(PropertyHint.Range, "0.6,1.6,0.05")] public float WallBooSpacing = 0.95f;
    [Export(PropertyHint.Range, "1,5,1")] public int WallRows = 3;
    [Export(PropertyHint.Range, "0,1.5,0.05")] public float WallFloorGap = 0.35f;
    [Export(PropertyHint.Range, "0,40,1")] public float WallLean = 14f;
    [Export] public float WallThickness = 2.4f, WallBeyond = 3f;
    [Export] public Color WallMarkColor = new Color(1f, 0.3f, 0.14f, 0.8f);
    /// <summary>321b (Jaysonn: "for the wall attack you have the ground in red i think we can have that for a shorter duration since we still want
    /// it to be hard and should only brefily show"): how long the lit floor shows, seconds from the moment a pass's wall begins to form (it lights
    /// at once and goes out over its last 0.15 s). After that the gap in the wall is all there is to read. The wall forms for WallFormSeconds, so
    /// 0.9 shows it through the forming and a breath of the sweep. 0 = the floor never lights; 4 or more = lit till the wall is through, as it was.</summary>
    [Export(PropertyHint.Range, "0,5,0.1")] public float WallMarkSeconds = 0.9f;
    [Export] public bool WallLaughEachPass = false;
    [Export] public string WallFormSe = "MSD_SE_EN_TELESA_APPEAR", WallSweepSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", WallGoneSe = "MSD_SE_EN_TELESA_DISAPPEAR";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float WallDb = 0f;
    [ExportGroup("The DUO (320): the BOLTS -- phase 2's own attack")]
    /// <summary>320 (Jaysonn: "we need a attack for phase two that only happens in phase two instead of the lick attack"; "they charge up lighting
    /// bolts and pick 8 rnadom spots on the battled field and then strike in those spots. like the lighting attack in luigis mansion 3"): the
    /// duo's third kind, and the duo's alone. The gather (BoltsGatherSeconds): the two laugh, vanish and come in side by side across the arena's
    /// middle from Mario. The CHARGE (BoltsChargeSeconds): they go stiff and sink into a crouch, their crowns pulsing quicker and quicker, and
    /// a ball of lightning swells between the two, fed by an arc from each crown. Then BoltsVolleys VOLLEYS: BoltsCount rings light on the floor one after another
    /// (BoltsMarkStagger seconds apart) and each is STRUCK by a bolt out of the sky the volley's tell after it lit (BoltsTells: seconds, a number
    /// a volley; the last is used for any volley past the list) -- they come down in the order they lit. BoltsGapSeconds: the pause between two
    /// volleys. After the last they laugh (BoltsAfterSeconds) and go back to their waits. From the charge on either of them can be hit by a
    /// swung Bomb Boo: the REAL one hit, it is called off. One volley and no more: BoltsVolleys 1.</summary>
    [Export] public float BoltsGatherSeconds = 1.2f, BoltsChargeSeconds = 1.3f;
    /// <summary>336 (Jaysonn: "for the lightnintg we can make it fire more and alittle bit more qucikly"): FOUR volleys (three) of 24 bolts (20),
    /// each tell a tenth to two tenths shorter (BoltsTells 1.0, 0.85, 0.75, 0.65; they were 1.1, 0.95, 0.85), the pause between two volleys
    /// 0.6 s (0.8), and three rings about Mario's own (two).</summary>
    [Export(PropertyHint.Range, "1,5,1")] public int BoltsVolleys = 4;
    /// <summary>320b (Jaysonn: "instead of 8 lets do like 20 since 8 doesnt cover much ground"): rings a volley, 20 now (it was 8). With so many the
    /// rings are let sit closer (BoltsApart 0.6 of a ring's width) and light a little quicker (BoltsMarkStagger 0.04), so a volley still comes down in about
    /// the same time.</summary>
    [Export(PropertyHint.Range, "1,32,1")] public int BoltsCount = 24;
    [Export] public float[] BoltsTells = { 1.0f, 0.85f, 0.75f, 0.65f };
    [Export(PropertyHint.Range, "0,0.3,0.01")] public float BoltsMarkStagger = 0.04f;
    [Export] public float BoltsGapSeconds = 0.6f, BoltsAfterSeconds = 0.9f;   // (at 0.8 they spring open and sink back into the crouch at their clip's own pace; at 0.6, 336, a third quicker)
    /// <summary>WHERE they strike. The spots are picked at random over the stone, afresh each volley -- but BoltsOnMario of them (1) is the spot
    /// Mario stands on as the volley begins (the first to light: standing still is no way out; 0 = every one of them at random) and BoltsNear of
    /// them (3; 2 before 336) fall within BoltsNearRadius metres of him, so there are bolts about him to run between. No two rings' middles are nearer than
    /// BoltsApart of a ring's width. BoltsRadius: a ring's radius, metres; BoltsHitK: how much of it the bolt reaches (0.9: a little inside the
    /// light -- out of the light is always safe). A bolt reaches from the floor to the sky: there is no jumping it.</summary>
    [Export(PropertyHint.Range, "0,3,1")] public int BoltsOnMario = 1;
    [Export(PropertyHint.Range, "0,8,1")] public int BoltsNear = 3;
    [Export] public float BoltsNearRadius = 8f, BoltsRadius = 3.2f, BoltsHitK = 0.9f, BoltsApart = 0.6f;
    /// <summary>Where the two hang (metres from the arena's middle, degrees apart), and the look: the lightning's two colours (its bright and its
    /// deep: the ghost lightning's own yellow), the rings' colour, a bolt's width and height in metres and how long it stands (seconds); the BALL
    /// OF LIGHTNING they charge between them -- how big it gets (metres), how far in front of them toward the arena's middle it hangs, and how
    /// far over their bodies' height (0 = level with them); their own clip for it (the ghost lightning's jolt: stiff, the crouch, the snap); and
    /// the sounds -- the crackle as they charge, the short crackles through it, the zap as a volley comes down, Mario's shock -- with the level
    /// of King Boo's three.</summary>
    [Export] public float BoltsRingRadius = 15f, BoltsSpread = 60f;
    [Export] public Color BoltsColor = new Color(1f, 0.95f, 0.5f), BoltsColorDeep = new Color(1f, 0.62f, 0.1f);
    [Export] public Color BoltsMarkColor = new Color(1f, 0.85f, 0.25f, 0.85f);
    [Export] public float BoltsBoltWidth = 3.4f, BoltsBoltHeight = 26f, BoltsBoltSeconds = 0.28f;
    [Export] public float BoltsOrbSize = 3f, BoltsOrbForward = 3.5f, BoltsOrbLift = 0f;
    [Export] public string BoltsOwnClip = "btelesa_walls_jolt";
    [Export] public string BoltsChargeSe = "ELECTRIC_CRACKLE", BoltsCrackleSe = "ELECTRIC_CRACKLE_SHORT", BoltsStrikeSe = "ELECTRIC_ZAP", BoltsHitSe = "MSD_SE_MA_DAMAGE_ELEC";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float BoltsDb = 0f;
    [ExportGroup("The ULTIMATE (313, 316): the BIG ONE")]
    /// <summary>The big one's beats (316: it is FED, not blown up -- Jaysonn: "we need to make it much faster and we need to use a different effect rather
    /// then the blowing attack"; about 4 seconds from its start to the blast, where the blowing took 10). The gather: they laugh together, vanish, and
    /// come in at spots BigOneRingRadius metres from the arena's middle, facing it (BigOneGatherSeconds in all), as a Bomb Boo comes up out of the floor
    /// between them. Then they FEED it, BigOneFeeds times: one after another (the real one first) each rears back and SPITS a Bomb Boo into it.
    /// BigOneFeedTell: the seconds from the gather's end to the first spit. BigOneFeedGap: the seconds from one spit to the next. BigOneFeedFlight: the
    /// seconds each is in the air. As each goes in, the big one swells a size in BigOneSwellSeconds (BigOneSizes: how many times a Boo's own size it is
    /// after each feed; the last is its full size; BigOneStartSize: its size as it comes up, before the first). BigOneSpitSeconds: how long each takes
    /// to rear back and thrust before his spit (0.7 is his clip's own pace; less = a quicker, harder thrust) -- the first begins his while they are
    /// still coming in. BigOneSpread: how far round the middle from one of them to the next, in degrees -- 55 = side by side across the arena from
    /// Mario, all of them facing him over the Boo; 120 or more = an even ring about the middle (the fight's camera then sees two of three from behind).</summary>
    [Export] public float BigOneGatherSeconds = 1.0f, BigOneRingRadius = 16f;
    [Export(PropertyHint.Range, "20,180,1")] public float BigOneSpread = 55f;
    [Export(PropertyHint.Range, "0.5,4,0.1")] public float BigOneStartSize = 1.5f;
    [Export(PropertyHint.Range, "1,6,1")] public int BigOneFeeds = 3;
    [Export(PropertyHint.Range, "0.05,3,0.05")] public float BigOneFeedTell = 0.4f;
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float BigOneSpitSeconds = 0.8f;
    [Export(PropertyHint.Range, "0.1,3,0.05")] public float BigOneFeedGap = 0.35f;
    [Export(PropertyHint.Range, "0.1,1.5,0.01")] public float BigOneFeedFlight = 0.3f;
    [Export(PropertyHint.Range, "0.05,1,0.01")] public float BigOneSwellSeconds = 0.22f;
    [Export] public float[] BigOneSizes = { 2.8f, 4.8f, 7f };
    /// <summary>The clip each of them spits with (his Bomb Boo volley's own: its start .. "spit" as he rears back and thrusts, "spit" .. "again" between
    /// two spits of the same one, "last" .. its end after his last), and each spit's sound and loudness (a little higher each time).</summary>
    [Export] public string BigOneOwnClip = "btelesa_boo_spit";
    [Export] public string BigOneSpitSe = "MSD_SE_EN_TELESA_APPEAR";
    [Export] public float BigOneSpitDb = -2f;
    /// <summary>Where the Boo hangs: its middle this far over the floor (8.5 = their own height: they spit straight across at it; full, at 7 times a
    /// Boo's size, it is 13 m across and its face is still in the fight camera's frame -- at 9 times, hung at 10.5, only its chin was). Full, it is
    /// held BigOneHoldSeconds flashing red and shaking, then drops and BLASTS: a Mario anywhere on the stone is hit, but within BigOneSafeRim metres of
    /// its edge (the red disc on the floor is the blast's reach, there from the moment it begins); BigOneBlastHeight is how high the blast reaches (30 =
    /// no jumping it). BigOneFxScale: its explosion's size against a Bomb Boo's own.</summary>
    [Export] public float BigOneHangHeight = 8.5f, BigOneHoldSeconds = 0.5f, BigOneSafeRim = 5f, BigOneBlastHeight = 30f, BigOneFxScale = 5f;
    [Export] public Color BigOneMarkColor = new Color(1f, 0.25f, 0.12f, 0.75f);
    /// <summary>Through the feeds every one of them can be hit by a swung Bomb Boo: a hit on the REAL one fizzles the big Boo (he takes the hit as ever); a
    /// fake laughs it off where it is and comes back in (the real one spits its share meanwhile). BigOneAskForBoo: if no Bomb Boo is out or on its way as it begins, the supply is asked for one at
    /// once -- so there is always one to stop it with. 328 (Jaysonn: "lets make it so the bomb boos dont spawn in during the ultimate attacks"): OFF now --
    /// no Bomb Boo comes up during a special, so the big one is stopped only with a Boo that was already out as it began; with none, run for the rim.
    /// On = the one exception to the supply's hold (SmsBombBooSpawner.HoldInSpecials). After the blast they laugh BigOneAfterSeconds and go back to their waits.</summary>
    [Export] public bool BigOneAskForBoo = false;
    [Export] public float BigOneAfterSeconds = 1.2f;
    [ExportGroup("The ULTIMATE (334): the Bomb Boo ultimate's THREE STAGES")]
    /// <summary>334 (Jaysonn, of the big one: "i want to either replace the bomb boo attack or make it harder"; of the three forms put to him -- all
    /// three spinning over the middle spitting Bomb Boos in spiral arms, a pack of lit Bomb Boos that chases Mario, the big one hopping after him --
    /// "can we make it a 3 stage attack that does all three of these?"; "Go, build it at about 18 seconds"): the big one is the LAST of three
    /// stages, the bombs bigger each time. Each stage has a switch of its own -- BigOneSpiral, BigOnePack, BigOneHops; all three off is 316's
    /// big one as it was (fed, dropped on the middle, the rim safe). BigOneOneHitAStage: a stage that has hurt Mario cannot hurt him again (what
    /// is left of it comes down, blows or fizzles for show), so the whole of it costs him three at the worst.
    /// STAGE 1, THE SPIRAL: they come in BACK TO BACK over the arena's middle (SpiralHangRadius from it, each facing out; SpiralGatherSeconds)
    /// and turn together through ONE whole turn (SpiralTurnSeconds; either way round, drawn afresh), each spitting SpiralPerKing lit Bomb Boos
    /// as he turns -- evenly through the turn, each of them a share of a beat after the one before him, so no two leave at once and the landing
    /// spots are spread evenly all the way round. Each Boo comes down the way he faces as it leaves him, further out with every one of his
    /// (SpiralFromRadius .. SpiralToRadius metres from the middle): three arms winding outward. Each lights its ring on the floor as it leaves
    /// the mouth and blasts as it lands (SpiralLobHeight over the mouth: 2 is about 1.4 s in the air; SpiralBlastRadius its reach; SpiralBlastHeight
    /// how high it reaches -- 4 = no jumping it). SpiralOnMario: the real one's first comes down ON Mario -- and so does every Boo spat while he
    /// stands nearer the middle than the arms begin (under them is no shelter). SpiralAfterSeconds after the last spit the next stage begins.</summary>
    [Export] public bool BigOneSpiral = true;
    [Export] public bool BigOneOneHitAStage = true;
    [Export(PropertyHint.Range, "1,12,1")] public int SpiralPerKing = 6;
    // (SpiralHangRadius 7.5: at 5 the three bodies, 8.6 m wide each, ran into one white mass from the fight's camera -- at 7.5 there is air between them)
    [Export] public float SpiralGatherSeconds = 1.1f, SpiralHangRadius = 7.5f, SpiralTurnSeconds = 3f, SpiralFromRadius = 12f, SpiralToRadius = 22f;
    [Export] public float SpiralLobHeight = 2f, SpiralBlastRadius = 4f, SpiralBlastHeight = 4f, SpiralAfterSeconds = 0.35f;
    [Export] public bool SpiralOnMario = true;
    /// <summary>STAGE 2, THE PACK: they vanish and come in at three sides of the arena (PackRingRadius from its middle, one across it from Mario;
    /// PackApartSeconds), each facing him, and each spits PackPerKing LIT Bomb Boos (the first PackTellSeconds after they are in, PackSpitGap from
    /// one of his to his next; each PackOutSeconds on its way down to the floor, PackOutMetres out toward Mario). They CHASE him -- PackSpeed m/s
    /// (his run is 12.9, measured), turning no faster than PackTurnDegPerSec, PackFloat over the floor, keeping PackApart from each other -- each with a
    /// disc on the floor under it: its blast's reach (PackBlastRadius; PackBlastHeight -- 4 = no jumping it; PackMarkColor). They go off ONE AFTER
    /// ANOTHER in the order they were spat: the first PackFirstFuse after it began to chase, then one every PackFuseGap -- its fuse blinks quicker
    /// as its turn nears; one that comes within PackTouch of Mario goes off at once. One going off stops, drops and blasts where it is.</summary>
    [Export] public bool BigOnePack = true;
    [Export(PropertyHint.Range, "1,6,1")] public int PackPerKing = 3;
    [Export] public float PackApartSeconds = 0.7f, PackRingRadius = 17f, PackTellSeconds = 0.4f, PackSpitGap = 0.18f, PackOutSeconds = 0.45f, PackOutMetres = 6f;   // (0.18: all nine are out within a second -- at 0.3 a Mario already running was spat at from the side)
    [Export] public float PackSpeed = 9f, PackTurnDegPerSec = 150f, PackFloat = 1.7f, PackApart = 3.2f, PackTouch = 1.3f;
    /// <summary>How big each of the pack is, x a Bomb Boo's own (1.6: at its own size one was a dot on its seven metre disc from the fight's camera).</summary>
    [Export(PropertyHint.Range, "0.5,3,0.1")] public float PackSize = 1.6f;
    /// <summary>Each of the pack GATHERS SPEED: it begins its chase at PackSpeedFrom m/s and is at PackSpeed PackRampSeconds on -- the three
    /// groups close slowly at first (the time to pick a way out between two of them), then run. (At its full speed from the first step a Mario
    /// who was near the rim as they came in was shut in between two groups before he could move: the drive's best runner was caught every time.)</summary>
    [Export] public float PackSpeedFrom = 4f, PackRampSeconds = 1.6f;
    [Export] public float PackFirstFuse = 1.8f, PackFuseGap = 0.35f, PackBlastRadius = 3.5f, PackBlastHeight = 4f;   // (3.5: the volley's own reach -- at 4.5 nine discs nine metres across left the drive's best runner no floor: hit three runs in five)
    [Export] public Color PackMarkColor = new Color(1f, 0.3f, 0.14f, 0.7f);
    /// <summary>STAGE 3, THE BIG ONE HOPS: fed and full (316's beats, as they were), it is not dropped on the middle -- it HOPS AFTER MARIO,
    /// BigOneHops times (0 = 316's drop: the whole floor but the rim). Each hop: a disc lights on the floor where it will land -- on Mario, led by
    /// HopLead seconds of his run, never off the stone -- HopRadius across the middle to its edge; it leaps (HopSeconds: how long each hop is in
    /// the air, a number a hop -- the last serves for any after it; HopHeight: how high its path bows, HopFirstHeight for the first, which comes
    /// down from where it hung) and lands with a thud (HopThudSe, HopThudDb): Mario within the disc (HopHitK of its radius) is hit -- there is no
    /// jumping a Boo thirteen metres across. It sits HopBeat between hops. After the last it SITS where it landed, solid red and shaking, a disc
    /// HopBlastRadius about it lit for HopSitSeconds -- and blasts: run from where it stopped. (The rim is no shelter any more.)</summary>
    [Export(PropertyHint.Range, "0,4,1")] public int BigOneHops = 2;
    [Export] public float[] HopSeconds = { 1.2f, 1.0f };
    [Export] public float HopHeight = 6f, HopFirstHeight = 1.5f, HopLead = 0.35f, HopRadius = 7.5f, HopHitK = 0.92f, HopBeat = 0.25f, HopSitSeconds = 0.9f, HopBlastRadius = 14f;
    [Export] public string HopThudSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export] public float HopThudDb = 4f;
    /// <summary>334, WHAT THE FIGHT'S CAMERA SEES of it. (The first build's pictures: a King Boo hanging by the ring is 8.6 m of white, the big
    /// one 13 m of black, and each came between the camera and a Mario running from the pack or from the hops -- he and the discs he must read
    /// were hidden for a second and more.) BigOneKingsLeave: while something HUNTS Mario over the floor the King Boos are OUT OF THE PICTURE --
    /// each fades and is gone in his teleport's poof PackLeaveAfter after his last spit of the pack, and the big one's gather brings them back
    /// in; all of them go again as the big one's first hop begins, and are back at its blast, laughing. BigOneSeeThrough: the big one ON ITS
    /// HOPS, while it lies BETWEEN THE CAMERA AND MARIO, is drawn as a screen-door -- that share of its pixels (1 = always solid; thinner again
    /// right at the lens) -- so he and the floor are seen through it; it fills again as it clears the line, and it is solid through its gather
    /// and its feeds whatever it hides (its swelling is the show, and nothing of it hurts him then). BigOneSeeSeconds: how quickly it thins and fills.</summary>
    [Export] public bool BigOneKingsLeave = true;
    [Export] public float PackLeaveAfter = 0.5f;
    [Export(PropertyHint.Range, "0.05,1,0.01")] public float BigOneSeeThrough = 0.35f;
    [Export] public float BigOneSeeSeconds = 0.15f;
    [ExportGroup("The ULTIMATE (322): the PAINTING TRAP")]
    /// <summary>322 (Jaysonn: "i feel the dash attack is not vey good do we have any other ideas?"; then, of the ideas put to him, "lets do
    /// painting trap for the 3rd phase"): Luigi's Mansion's portraits. The gather (PaintingGatherSeconds): the three laugh, vanish and come
    /// back in a row beyond the arena's far edge, each rearing up with a huge GOLD PICTURE FRAME standing beside him like a portrait.
    /// Then PaintingRounds rounds. In a round each of them in turn SLAMS his frame down flat on the floor where Mario is: a gold rectangle
    /// lights on the floor the moment he casts it -- that is where it lands -- and the frame flies over it and drops, PaintingFallSeconds after
    /// the rectangle lit (seconds, a number a round; the last is used for any round past the list; smaller = harder). One frame follows another
    /// PaintingChainGap seconds apart. Mario inside the rectangle as it lands is caught and hurt: run out of it. The frame lies where it
    /// landed PaintingStaySeconds and is gone; PaintingRoundGap: the pause between two rounds, as they bring out new frames. After the last
    /// they vanish and come back in over the arena (PaintingReturnRadius metres from its middle, at their hover), laugh PaintingAfterSeconds
    /// and go back to their waits. None of them can be hit through it.</summary>
    [Export] public float PaintingGatherSeconds = 1.6f;
    [Export(PropertyHint.Range, "1,4,1")] public int PaintingRounds = 3;                     // 340: three (it was 2)
    [Export] public float[] PaintingFallSeconds = { 1.1f, 1.0f, 0.9f };                      // 340: the third round's, a tenth quicker again
    [Export(PropertyHint.Range, "0.2,1.5,0.05")] public float PaintingChainGap = 0.55f;
    [Export] public float PaintingRoundGap = 0.7f, PaintingStaySeconds = 0.7f, PaintingAfterSeconds = 1f, PaintingReturnRadius = 17f;
    /// <summary>340 (Jaysonn: "ok the frame attack needs one more cycle to it and having the last frame being very big"): a THIRD round (above),
    /// and THE FINALE: the last frame of the last round is VERY BIG -- PaintingBigSize times a frame's size each way (2.5: 25 x 17.5 m, more
    /// than a fifth of the floor; 1 = no finale: a frame like the others). It is the real one's (he casts last in that round), and it waits:
    /// the round's other frames are down (a trap played out), PaintingBigPause seconds more, and then its rectangle lights -- on Mario, led
    /// PaintingBigLead of the way to where he is running (less than the others': he is inside it from the first, and the run out of it is
    /// 7.5 m at the least; by the rim it lies the way round that covers him best) -- and it lands PaintingBigFallSeconds later (smaller =
    /// harder). It grows to its size as it flies, climbs out of the top of the picture and hangs OVER THE CAMERA -- 4 m over the camera's
    /// own height (26 m over the floor in this fight), and PaintingBigDropHeight m over the floor at the least: so big a frame hung any
    /// lower lies between the camera and Mario, and by the far rim it filled the whole picture -- and drops into it. Its middle is drawn
    /// in until none of its corners lies more than 2.5 m beyond the stone's edge. One catch a round still: a Mario a frame of that round
    /// has caught is left be by it.
    /// 340b: it never comes down THROUGH THE CAMERA. The camera follows Mario for the second and a half after its rectangle lights, and
    /// a Mario who runs out of its far side carries the camera in over it: hung over its rectangle it then fell through the lens -- the
    /// picture all gold moulding and canvas for a tenth of a second. Where the camera's floor point is within 8 m of its outline it hangs
    /// ASIDE of its rectangle, the shortest way off the lens, drops past the camera's height there, and slides back in over its rectangle
    /// once it is under the lens: it lands on its rectangle as before, and comes down through the picture as a frame.
    /// THE BUILD (Jaysonn: "also lets make it when the 3rd cycle starts the real king boo is in the background making it bigger slowly
    /// untill he thorws it"): from the moment the round before the last is down, the real one -- in the middle of the row beyond the far
    /// edge -- makes the frame beside him BIGGER, slowly, all through the pause and the last round, until he throws it: from the size the
    /// others are held at (PaintingHeldSize) to PaintingBigHeldSize of a frame's size (1.4: twice as big as it was; it goes on to the
    /// finale's size as it flies), its picture burning brighter, three soft notes rising. If the camera has swung away from him by then
    /// the three poof and form their row again beyond the far edge as the camera sees it now, so that he is in the picture as it begins.</summary>
    [Export(PropertyHint.Range, "0.7,2.5,0.05")] public float PaintingBigHeldSize = 1.4f;
    [Export(PropertyHint.Range, "1,3.5,0.1")] public float PaintingBigSize = 2.5f;
    [Export(PropertyHint.Range, "0.8,4,0.05")] public float PaintingBigFallSeconds = 1.5f;
    [Export(PropertyHint.Range, "0,2,0.05")] public float PaintingBigPause = 0.4f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float PaintingBigLead = 0.3f;
    [Export(PropertyHint.Range, "4,40,0.5")] public float PaintingBigDropHeight = 16f;
    /// <summary>WHERE they hang through it: in a row along the arena's far edge as the camera sees it, so all three are in the picture and none
    /// of them stands between the camera and Mario. PaintingBeyondEdge: how far out beyond the stone's edge, metres (at least 11.5: out
    /// there no frame can come down on any of them, and his tongue, which his chop throws ten metres toward Mario, stops short of the
    /// stone). PaintingHangHeight: how high over the floor's level, metres -- LOW: the camera looks down on the arena, and at his usual
    /// hover out there the top of the screen cuts him off. PaintingSpread: how far apart along the edge, degrees of the arena's round (40
    /// to 70). PaintingHeldSize: how big the frame beside him is, of its full size (it grows to its full size as it flies).</summary>
    [Export(PropertyHint.Range, "11.5,18,0.5")] public float PaintingBeyondEdge = 12f;
    [Export(PropertyHint.Range, "0,12,0.5")] public float PaintingHangHeight = 1.5f;
    [Export(PropertyHint.Range, "40,70,1")] public float PaintingSpread = 50f;
    [Export(PropertyHint.Range, "0.3,1,0.05")] public float PaintingHeldSize = 0.7f;
    /// <summary>The frame: how long and how wide it is (metres: the lit rectangle is exactly its outline). PaintingLead: where it is aimed --
    /// 0 = the spot Mario stands on as it is cast; 1 = the spot he will have reached when it lands if he runs on as he is; between = between
    /// (0.65: a Mario who only keeps running straight is caught -- he has to turn out of its way; standing still it is on his own spot). Its
    /// long side lies the way he is running. PaintingGrace: how far inside the rectangle's edge he is still safe (metres). PaintingDropHeight:
    /// how high over the floor it hangs before it drops, and PaintingSlamSeconds: how long the drop itself takes.</summary>
    [Export(PropertyHint.Range, "4,16,0.5")] public float PaintingLong = 10f;
    [Export(PropertyHint.Range, "3,12,0.5")] public float PaintingShort = 7f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float PaintingLead = 0.65f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float PaintingGrace = 0.3f;
    [Export] public float PaintingDropHeight = 10f, PaintingSlamSeconds = 0.2f;
    /// <summary>Its look: the frame's gold and the brighter gold of its lights; the colour of the picture in it (the portraits' purple fire) and
    /// how bright that is; the colour of the rectangle lit on the floor; how hard the camera shakes as one lands (0 = not at all); and how
    /// much dust a landing throws out from under the frame -- puffs to a spot, six spots round it (0 = none).</summary>
    [Export] public Color PaintingGold = new Color(0.95f, 0.66f, 0.16f);
    [Export] public Color PaintingTrim = new Color(1f, 0.86f, 0.42f);
    [Export] public Color PaintingCanvasColor = new Color(0.5f, 0.14f, 0.82f);
    [Export(PropertyHint.Range, "0.2,2,0.05")] public float PaintingCanvasGlow = 1f;
    /// <summary>326 (Jaysonn: "can you make sure all the graphics your making with the attacks look good? Like making sure the painting frame
    /// has nice graphics on it? Like the oriole graphics giving a little glow maybe?"): the frame is a gilded picture frame (SmsPaintingFrame)
    /// -- a moulding with a rope edge, eggs and darts along its broad band and a row of pearls, a rosette at each corner with leaves running
    /// out along the bars, a crest at the middle of each bar. PaintingCarving: how deep the carving on its bars reads (0 = smooth gold; 1 =
    /// as made). PaintingSheen: how bright the glint that crosses the gold every few seconds is (0 = none). PaintingFrameGlow: how bright
    /// the soft glow round its outside is (0 = none), and PaintingGlowReach: how far out from the frame's edge that goes, metres.</summary>
    [Export(PropertyHint.Range, "0,2,0.05")] public float PaintingCarving = 1f;
    [Export(PropertyHint.Range, "0,3,0.05")] public float PaintingSheen = 1f;
    [Export(PropertyHint.Range, "0,3,0.05")] public float PaintingFrameGlow = 1f;
    [Export(PropertyHint.Range, "0.3,4,0.1")] public float PaintingGlowReach = 1.3f;
    [Export] public Color PaintingMarkColor = new Color(1f, 0.7f, 0.18f, 0.85f);
    [Export(PropertyHint.Range, "0,1,0.05")] public float PaintingShake = 0.3f;
    [Export(PropertyHint.Range, "0,12,1")] public int PaintingDustPuffs = 4;
    /// <summary>His own clip for it (the Sleepy Boo smash's: he rears up, arms thrown up, and chops his whole body forward and down as he casts
    /// the frame; empty, or not there: he casts it in his wait's pose). The sounds as a frame comes out, as it is cast, as it lands, as it
    /// catches Mario and as it goes, and their level.</summary>
    [Export] public string PaintingOwnClip = "btelesa_smash_call";
    [Export] public string PaintingAppearSe = "MSD_SE_EN_TELESA_APPEAR", PaintingThrowSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", PaintingSlamSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export] public string PaintingCaughtSe = "MSD_SE_EN_TELESA_FIX", PaintingGoneSe = "MSD_SE_EN_TELESA_DISAPPEAR";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float PaintingDb = 0f;
    /// <summary>330 (Jaysonn: "the tounge attack needs sounds same with the painting"): the painting's sounds were played, but they hang beyond the far
    /// rim, about 80 m from the camera, where the game's distance rule fades a sound to nothing. PaintingSoundWide plays them heard all over the
    /// arena at their own level (false = from each King Boo, as before).</summary>
    [Export] public bool PaintingSoundWide = true;
    /// <summary>330 (Jaysonn: "if you get hit mario get stuck in the painting the boos laugh and throw it at the ground shattering it and then mario
    /// takes damage"): THE TRAP. A frame that lands on Mario no longer hurts him there: he is STUCK IN THE PICTURE -- held still, his shocked pose,
    /// tinted the canvas's purple -- as the frame rises up off the floor and stands on end, PaintingTrapSize of its size, facing the camera
    /// (PaintingTrapRiseSeconds); it hangs there while they all LAUGH (PaintingTrapHoldSeconds); then the King Boo whose frame it is THROWS IT
    /// DOWN at the floor (PaintingTrapThrowSeconds) and it SHATTERS -- gold and purple shards and glass, the glass-break sound (PaintingShatterSe)
    /// -- and only then is Mario hurt, once. The next round waits for it. Off = the old catch: hurt as it lands.</summary>
    [Export] public bool PaintingTrap = true;
    [Export(PropertyHint.Range, "0.3,0.7,0.02")] public float PaintingTrapSize = 0.55f;
    [Export(PropertyHint.Range, "0.3,1.5,0.05")] public float PaintingTrapRiseSeconds = 0.6f;
    [Export(PropertyHint.Range, "0.4,2.5,0.05")] public float PaintingTrapHoldSeconds = 1.1f;
    [Export(PropertyHint.Range, "0.2,1,0.05")] public float PaintingTrapThrowSeconds = 0.45f;
    [Export(PropertyHint.Range, "0,80,1")] public int PaintingShards = 34;
    [Export] public string PaintingShatterSe = "MSD_SE_OBJ_GLASS_BREAK";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float PaintingShatterDb = 2f;
    [ExportGroup("The ULTIMATE (315): the GIANT")]
    /// <summary>The giant's size (x his own: 3 = he is 24 m across), and the merge: the real one glides out beyond the rim on the side the camera
    /// looks at (GiantGatherSeconds), each fake flies into him (GiantMergeSeconds a fake) and he swells a step with each (GiantSwellSeconds). How
    /// high and how far out he hangs, and how long his tongue is thrown, are worked out from his size: he hangs low beside the rock, his face
    /// over its edge, so that his lying tongue rests on the floor, and it ends just past the far rim. GiantLaughPitch: his laugh once he is whole
    /// (under 1 = deeper).</summary>
    [Export(PropertyHint.Range, "1.5,4,0.1")] public float GiantSize = 3f;
    [Export] public float GiantGatherSeconds = 1.2f, GiantMergeSeconds = 0.7f, GiantSwellSeconds = 0.35f;
    [Export(PropertyHint.Range, "0.4,1.5,0.05")] public float GiantLaughPitch = 0.75f;
    /// <summary>The SLAMS: how many; each one's tell (GiantTells: seconds, a number a slam -- the strip is lit, he turns to it), the throw
    /// (GiantSlamSeconds: the tongue comes over and down), how long it lies (GiantLieSeconds: a Mario on the strip is hit all the while) and the
    /// lift (GiantLiftSeconds). The strip goes through the spot Mario stands on as it lights and does not follow him. The tongue lies 6.9 m wide
    /// and 1.5 m high at his size 3; the strip of light is 0.6 m wider to each side.
    /// 335 (Jaysonn: "make the giant tounge attack harder"): FOUR slams, each tell a tenth shorter than it was and the last half a second
    /// (three at 0.9, 0.8, 0.7 before). A tell shorter than GiantWindSeconds is all wind-up: the tongue comes up as the strip lights. The
    /// wind-up is never played quicker than 0.6 s (the tip of his tongue snapped at half a second): under that, the tongue is on its way up
    /// the difference BEFORE the strip lights -- the strip's own warning is still the tell's number.</summary>
    [Export(PropertyHint.Range, "0,5,1")] public int GiantSlams = 4;
    [Export] public float[] GiantTells = { 0.8f, 0.7f, 0.6f, 0.5f };
    [Export] public float GiantSlamSeconds = 0.16f, GiantLieSeconds = 0.45f, GiantLiftSeconds = 0.8f;
    /// <summary>The SWEEP after the slams (off = none): a band of light wipes the floor once the way the tongue will come, at the tongue's own speed
    /// (the tell lasts at least GiantSweepTell); then the tongue comes down at that edge and sweeps the whole floor at GiantSweepDegPerSec, from
    /// GiantSweepHalfAngle degrees to one side of the arena's middle to as far the other (0 = worked out: where the whole tongue is just off the
    /// stone, about 40 degrees). It is faster than Mario everywhere on the floor: it is JUMPED. Slower than about 60 degrees a second and near
    /// the giant it is too slow to jump over and too fast to outrun.</summary>
    [Export] public bool GiantSweep = true;
    [Export] public float GiantSweepTell = 1.2f, GiantSweepDegPerSec = 75f, GiantSweepHalfAngle = 0f;
    /// <summary>335 (Jaysonn: "make the giant tounge attack harder"): the sweep COMES BACK (GiantSweepBack; off = it goes over once, as it did).
    /// At the far edge the tongue lies off the stone while a band of light wipes back the way it will come, at the speed it will come (that tell
    /// lasts GiantSweepBackTell at the least); then it sweeps back across the whole floor at GiantSweepBackDegPerSec -- quicker than it went
    /// over: a SECOND JUMP.</summary>
    [Export] public bool GiantSweepBack = true;
    [Export] public float GiantSweepBackDegPerSec = 90f, GiantSweepBackTell = 0.9f;
    [Export] public Color GiantStripColor = new Color(1f, 0.3f, 0.14f, 0.8f);
    /// <summary>His own clip for it (the rear, the slam, the lift); the slam's thud and its level. Then the BURST: he shrinks, the fakes fly out of
    /// him and all three come back in over the arena, GiantReturnRadius metres from its middle (GiantBurstSeconds), and wait GiantAfterSeconds. None
    /// of them can be hit through the giant, and a Bomb Boo his tongue lands on or sweeps through bursts where it is (no blast).</summary>
    [Export] public string GiantOwnClip = "btelesa_giant_tongue";
    [Export] public string GiantSlamSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float GiantSlamDb = 6f;
    [Export] public float GiantBurstSeconds = 1.4f, GiantReturnRadius = 16f, GiantAfterSeconds = 1f;
    /// <summary>329 (Jaysonn: "the tounge looks off sitting up and going over him he should have it normal and wind it up then it slams down for the
    /// slam ones"): his tongue HANGS out of his mouth as it does in his wait, through the merge and each tell; GiantWindSeconds before the throw he
    /// WINDS IT UP (brings it up over him), and the throw comes at the same moment as it always did -- the wind-up fills the end of the tell. After a
    /// slam the lift reels it in along the floor and then lets it drop down the rock's side to hang (GiantLiftSeconds, now 0.8; it was 0.44).
    /// (It was held up over him from the merge on.)
    /// 329 (Jaysonn: "the tounge on the tounge attack should be alittle longer. feels too short for how big he gets"): GiantReach -- how far past the
    /// far rim the lying tongue ends (it was 2.5 m); the strip lit for it and the hit follow. GiantTongueLong -- how much longer the outer part of his
    /// tongue is while it hangs and winds up (x; 1 = as it was).</summary>
    [Export(PropertyHint.Range, "0.2,1.2,0.05")] public float GiantWindSeconds = 0.8f;
    [Export(PropertyHint.Range, "0,14,0.5")] public float GiantReach = 5f;
    [Export(PropertyHint.Range, "1,2,0.05")] public float GiantTongueLong = 1.35f;
    /// <summary>329 (Jaysonn: "the tounge attack needs sounds"): the sounds were all played, and all but silent -- he hangs beyond the far rim, 80 m from
    /// the camera, and the game's distance rule fades a sound to nothing by then. GiantSoundWide plays them heard all over the arena at their own level
    /// (false = through his own sound, as before). GiantWindSe: the tongue brought up; GiantSlapSe: it lands (with GiantSlamSe's thud).</summary>
    [Export] public bool GiantSoundWide = true;
    [Export] public string GiantWindSe = "MSD_SE_BS_BSPAKU_SWING", GiantSlapSe = "MSD_SE_BS_BSPAKU_SLAP";
    [Export(PropertyHint.Range, "-12,12,0.5")] public float GiantWindDb = 0f, GiantSlapDb = 0f;
    [ExportGroup("The music and the mix (195)")]
    /// <summary>195 (Jaysonn: "lower the volume a bit and throw in the boss music now"): the BOSS MUSIC -- the casino King Boo's theme (MSD_BGM_BOSS, t_boss.com:
    /// 4.2 s in and a 95 s loop, rendered from the game's sequence) on the Music bus, filled into BossMusic by his sound node (set a stream by hand to use another),
    /// started at the cue BossMusicCue (197: the intro's first frame, Mario looking about; 196: the cut to the stance; 195: the fight) and FADED over BossMusicFadeSeconds
    /// as the last hit takes him down. BossMusicDb on top of the music's own level (SmsActorSound.MusicDb -4 and the game's volume for the track). Off: no music.</summary>
    [Export] public AudioStreamPlayer BossMusic;
    [Export] public bool BossMusicOn = true;
    /// <summary>197 (Jaysonn: "try a different song -- Antasma Final Battle; the music starts right when Mario looks around, and the fight starts within 7.5 s of the song
    /// starting to cue the proper music timing"): WHEN it starts -- LookAbout: the intro cutscene's first frame, Mario looking about for the laugh (the intro then trims
    /// its beats so the fight begins FightCueSeconds in: SmsRematchIntro); StanceCut: 196's, the cut to Mario in the battle stance as King Boo surfaces; Fight: 195's,
    /// his spawn rise after the dive. The fight is the last chance: with LookAbout or StanceCut set and no cutscene run, it starts at the fight.
    /// WHAT plays -- BossMusicStream (a stream set by hand), else the file BossMusicFile when it exists (the Antasma Final Battle mp3, 2:48, under
    /// assets/Sms/Sound/Music/), else the casino theme his sound node fills in (MSD_BGM_BOSS). A file or a hand-set stream loops (BossMusicLoop) back to
    /// BossMusicLoopOffset (7.5 s: past the song's quiet rise, to where it is going) and plays at SmsActorSound.MusicDb + BossMusicDb + BossMusicStreamDb (-1.3: the
    /// Antasma mp3 sits 1.2 dB under the casino theme's render -- RMS -19.5 against -18.3 dBFS -- so the two come out alike); the casino theme at its own level + BossMusicDb.</summary>
    /// <summary>293 (Jaysonn: the snatch "seems early silent -- maybe I need a new song with a longer start-up"): two EARLIER cues -- Landing: the song starts the moment
    /// Mario lands (the snatch runs under its start-up; the look-about comes about 5 s in, the fight about 12.5 s in -- a song whose quiet rise is that long fits);
    /// Snatch: as the Boos appear (0.8 s later). The intro counts what has played before the look-about into FightCueSeconds, so the fight still lands at
    /// FightCueSeconds of the song where the trims allow. With the Antasma track (its rise 7.5 s) LookAbout stays right: from the landing its drop would come in the
    /// look-about.</summary>
    public enum BossMusicCues { Fight, StanceCut, LookAbout, Landing, Snatch }
    [Export] public BossMusicCues BossMusicCue = BossMusicCues.LookAbout;
    [Export] public AudioStream BossMusicStream;
    [Export] public string BossMusicFile = "res://assets/Sms/Sound/Music/AntasmaFinalBattle.mp3";
    [Export] public bool BossMusicLoop = true;
    [Export(PropertyHint.Range, "0,60,0.1")] public float BossMusicLoopOffset = 7.5f;
    [Export(PropertyHint.Range, "-24,12,0.1")] public float BossMusicStreamDb = -1.3f;
    [Export(PropertyHint.Range, "-24,12,0.5")] public float BossMusicDb = 0f;
    [Export(PropertyHint.Range, "0.1,6,0.1")] public float BossMusicFadeSeconds = 2f;
    /// <summary>195: the rematch's SOUND EFFECTS level -- every SMS actor's sounds (his voice and attacks, the Bomb Boos, the Boolossi) through SmsActorSound.MasterDb while
    /// this arena is loaded (put back when it unloads); Mario's own sounds are not his. -4: "a bit" under the music. 0 = 157-194's level.</summary>
    [Export(PropertyHint.Range, "-24,6,0.5")] public float SfxDb = -4f;
    [ExportGroup("")]
    [Export] public bool DebugPrint;
    /// <summary>192 (Jaysonn: "the hit boxes for the electric wall and freeze breath are still off from the visuals"): the hits DRAWN, to judge them in play --
    /// Mario's damage cylinder (green: 42 u across, 130 u tall from his feet, the game's), each lightning wall's slab (red: its length, WallHitTopK of its height,
    /// its thickness) while it stands, and every live puff of the breath's cold at its hit radius (red balls). A hit is a red volume touching the green one
    /// (the breath's only with his feet under BreathHitHeight). Off for play.</summary>
    [Export] public bool ShowHitBoxes;

    [Signal] public delegate void SpawnedEventHandler();
    [Signal] public delegate void LaughedEventHandler();
    [Signal] public delegate void ReadyForFightEventHandler();
    /// <summary>174: the intro's surface begins (he breaks the floor), and he has sunk back under it (the intro may start the fight).</summary>
    [Signal] public delegate void IntroSurfacingEventHandler();
    [Signal] public delegate void IntroSunkEventHandler();
    /// <summary>158: a Bomb Boo burst on him (the hit points left) / the last one took him down.</summary>
    [Signal] public delegate void HitEventHandler(int hpLeft);
    [Signal] public delegate void DefeatedEventHandler();
    /// <summary>183: the Shine is in the arena (the fight's end), appearing.</summary>
    [Signal] public delegate void ShineAppearingEventHandler(Node3D shine);
    /// <summary>292: the WIN'S SCENE IS OVER -- the Shine is out, its appear demo done, the death camera (if it ran) handed back: the world is the player's again
    /// (SmsFluddSnatch brings the FLUDD back on it). Once.</summary>
    [Signal] public delegate void WinSceneOverEventHandler();
    public bool WinSceneOverSent { get; private set; }
    /// <summary>177: a copy of him split off / 178: a copy took a (harmless) hit (both from the REAL one).</summary>
    [Signal] public delegate void CopyMadeEventHandler(SmsKingBooRematch copy);
    [Signal] public delegate void CopyHitEventHandler(SmsKingBooRematch copy);
    /// <summary>162: he has arrived at a spot; the lick's wind-up begins; the tongue is pulled back (whether it got Mario).</summary>
    [Signal] public delegate void TeleportedEventHandler();
    [Signal] public delegate void LickStartedEventHandler();
    [Signal] public delegate void LickedEventHandler(bool hit);
    /// <summary>164: the smash's tell begins; the Boolossus has landed (whether its body got Mario).</summary>
    [Signal] public delegate void SmashStartedEventHandler();
    [Signal] public delegate void SmashedEventHandler(bool hitMario);
    /// <summary>285: the slot machine thrown (released), and landed (hit = on Mario).</summary>
    [Signal] public delegate void SlotThrownEventHandler();
    [Signal] public delegate void SlotLandedEventHandler(bool hitMario);
    /// <summary>166: the lightning's tell begins; a squeeze has met (whether it shocked Mario).</summary>
    [Signal] public delegate void LightningStartedEventHandler();
    [Signal] public delegate void LightningSqueezedEventHandler(bool hitMario);
    /// <summary>167: the breath's tell begins; the sweep is over (whether the cold froze Mario).</summary>
    [Signal] public delegate void BreathStartedEventHandler();
    [Signal] public delegate void BreathedEventHandler(bool hitMario);
    /// <summary>168: the fireballs' tell begins; the last ball is out; a ball burned Mario; the last ball has died (the burns in all).</summary>
    [Signal] public delegate void FireballsStartedEventHandler();
    [Signal] public delegate void FireballsShotEventHandler();
    [Signal] public delegate void FireballBurnedEventHandler();
    [Signal] public delegate void FireballsDoneEventHandler(int burns);
    /// <summary>200: the volley's tell; the last Boo has left the mouth (how many); a blast on the floor (whether it got Mario); the volley is over (the hits).</summary>
    [Signal] public delegate void VolleyStartedEventHandler();
    [Signal] public delegate void VolleySpatEventHandler(int count);
    [Signal] public delegate void VolleyBlastedEventHandler(bool hitMario);
    [Signal] public delegate void VolleyDoneEventHandler(int hits);
    /// <summary>201: the ambush -- he sinks; the pool stops hunting (the tell); he erupts (whether the ring got Mario); he is up (the hits). The circle -- the tell; the ring made (its Boos); a Boo got Mario; the ring is gone (the hits).</summary>
    [Signal] public delegate void AmbushStartedEventHandler();
    [Signal] public delegate void AmbushTellEventHandler();
    [Signal] public delegate void AmbushEruptedEventHandler(bool hitMario);
    [Signal] public delegate void AmbushDoneEventHandler(int hits);
    [Signal] public delegate void CircleStartedEventHandler();
    [Signal] public delegate void CircleMadeEventHandler(int boos);
    [Signal] public delegate void CircleHitEventHandler();
    [Signal] public delegate void CircleDoneEventHandler(int hits);
    /// <summary>169: the wind's tell begins; the tornados have risen; a tornado flung Mario; the last tornado is gone (the flings in all).</summary>
    [Signal] public delegate void WindStartedEventHandler();
    [Signal] public delegate void WindSpawnedEventHandler(int count);
    [Signal] public delegate void FlungEventHandler();
    [Signal] public delegate void WindDoneEventHandler(int flings);

    /// <summary>313: the ultimate has begun (which kind, as UltimateKinds); it is over (aborted: King Boo was hit out of it).</summary>
    [Signal] public delegate void UltimateStartedEventHandler(int kind);
    [Signal] public delegate void UltimateEndedEventHandler(bool aborted);

    public enum Phase { Hidden, Appear, Laugh, Wait, Hurt, Down, Gone, Vanish, Arrive, Lick, Smash, Lightning, Breath, Fireballs, Wind, IntroRise, IntroLaugh, IntroSink, Split, Mock, Volley, Ambush, Circle, SlotThrow, Ultimate, Panic }   // 313: Ultimate -- he (or a copy) is in the ultimate: its node places, shows and poses him; 338: Panic -- a fake, from the real one's last hit till it pops (last in the list: the numbers the drives know stand)
    public enum Move { None, Hop, Lick, Smash, Lightning, Breath, Fireballs, Wind, Volley, Ambush, Circle, SlotThrow, Ultimate }
    public Phase State { get; private set; } = Phase.Hidden;
    /// <summary>The clip he is on (the assigned one while it is held paused: 167).</summary>
    public string Clip => _anim != null ? (string)(_anim.IsPlaying() ? _anim.CurrentAnimation : _anim.AssignedAnimation) : "";
    public bool IsSpawned => State != Phase.Hidden;
    public bool LaughPlayed { get; private set; }
    /// <summary>186: the intro's laugh sound (IntroLaughSe, else LaughSe); whether his sound node is playing it now (for the drives).</summary>
    public string IntroLaughSeNow => !string.IsNullOrEmpty(IntroLaughSe) ? IntroLaughSe : LaughSe;
    public bool IntroLaughPlaying => _sound != null && !string.IsNullOrEmpty(IntroLaughSeNow) && _sound.IsPlaying(IntroLaughSeNow);
    public int Hp { get; private set; } = -1;
    public int HitsTaken { get; private set; }
    /// <summary>177: this one is a COPY (takes no hits) of Original; the real one's copies out now, and made in all.</summary>
    public bool IsCopy { get; private set; }
    public SmsKingBooRematch Original { get; private set; }
    public int CopiesAlive { get { int n = 0; foreach (var c in _copies) if (c != null && IsInstanceValid(c) && c.State != Phase.Gone) n++; return n; } }
    public int CopiesMade { get; private set; }
    public IReadOnlyList<SmsKingBooRematch> Copies => _copies;
    private readonly List<SmsKingBooRematch> _copies = new(); private bool _copyPending, _revealing, _afterHit;
    /// <summary>178, for the drives: the hits this copy has taken (no damage), and whether its fangs are hidden / its crown re-coloured by the tell.</summary>
    public int CopyHitsTaken { get; private set; }
    public bool TeethHidden => _teethMat != null && IsCopy && (CopyTell == Tell.Teeth || CopyTell == Tell.CrownAndTeeth);
    public Vector3 CrownRestColor => _crownRest;
    private ShaderMaterial _teethMat;
    /// <summary>A Bomb Boo bursts on him while he waits or licks (not between spots, through the hurt, the down, the entrance).</summary>
    public bool CanBeHit => State == Phase.Wait || State == Phase.Lick || State == Phase.Smash || State == Phase.Lightning || State == Phase.Breath || State == Phase.Fireballs || State == Phase.Wind || State == Phase.Volley || State == Phase.Circle || State == Phase.SlotThrow || (State == Phase.Ambush && _ambushStage == 3 && _riseBroke) || (State == Phase.Ultimate && _ultHittable);   // 201: under the floor he is out of reach; 285: a hit through the throw drops the machine; 313: in the ultimate only where its node says so
    public bool IsAlive => State != Phase.Down && State != Phase.Gone;
    public int MaterialsCopied => _mats.Count;
    /// <summary>162, for the drives: the lick's stage (-1 none, 0 wind-up, 1 the whip live, 2 the clip's tail, 3 the wait after), the counts, the gap left,
    /// the last spot, his hover height over the floor, the arena's middle and radius as he read them, the tongue.</summary>
    public int LickStage => State == Phase.Lick ? _lickStage : -1;
    public int MovesMade { get; private set; }
    public int TeleportsMade { get; private set; }
    public int LicksMade { get; private set; }
    public int LickHits { get; private set; }
    public int LickMisses { get; private set; }
    public float GapNow => _gapT;
    public float LastGap { get; private set; }
    public bool LastMoveWasLick => LastMove == Move.Lick;
    public Move LastMove { get; private set; }
    /// <summary>164: the smashes made, how many landed ON Mario, the last Boolossus (while it lives), the crown's colour register now (yellow at rest).</summary>
    public int SmashesMade { get; private set; }
    public int SmashHits { get; private set; }
    public SmsBoolossus Boolossus => _boolossus != null && IsInstanceValid(_boolossus) ? _boolossus : null;
    /// <summary>285, for the drives: the slot machine throws made and how many landed ON Mario; the machine while it lives (held, flying or in pieces); whether he holds
    /// one now; the move's stage (-1 none, 0 the beat / the spin, 1 the wind-up, 2 thrown, watching); whether the first throw is still due.</summary>
    public int SlotThrows { get; private set; }
    public int SlotThrowHits { get; private set; }
    public SmsSlotThrow SlotThrow => _slotThrow != null && IsInstanceValid(_slotThrow) ? _slotThrow : null;
    public bool SlotHeld => SlotThrow != null && _slotThrow.IsHeld;
    public int SlotStage => State == Phase.SlotThrow ? _slotStage : -1;
    public bool SlotFirstDue => !IsCopy && SlotThrowOn && SlotThrowFirst && SlotThrows == 0 && (SlotThrowAfterMiss || !FightAfterMiss) && !UltimateTest && !DuoTest && !SoloTest;   // (313, 317, 331: no opener in the ultimate's test fight, nor in the duo's or the solo's)
    /// <summary>285b: the fight restarted after Mario's death (the intro reads GameData.CameFromMiss and sets this before his spawn): no card, no cutscene, no
    /// slot machine opener unless SlotThrowAfterMiss (Jaysonn: after a death "it spawns in weird and looks unnatural").</summary>
    public bool FightAfterMiss { get; set; }
    /// <summary>285b: where he looks instead of at Mario while set (the split cutscene: its camera); null = Mario.</summary>
    public Vector3? FaceAt { get; private set; }
    public Vector3 CrownColorNow => _crownNow;
    public bool SmashLaunched => _smashLaunched;
    /// <summary>165: the crown's glow now (0 = dark, its colour), how many Boolossi this smash has launched, the last one's approach direction.</summary>
    public float CrownGlowK => _crownGlowK;
    public Color CrownGlowColor => _crownGlowColor;
    public bool CrownGlowShown => _crownGlow != null && _crownGlow.Visible;
    public bool CrownSparklesOn => _crownSpark != null && _crownSpark.Emitting;
    public float CrownShineK => _crownShineK;
    public int SmashLaunchedCount => _smashLaunchedCount;
    /// <summary>166: the lightnings made, the squeezes that shocked Mario, the one running (while it lives).</summary>
    public int LightningsMade { get; private set; }
    public int LightningHits { get; private set; }
    public SmsGhostLightning Lightning => _lightning != null && IsInstanceValid(_lightning) ? _lightning : null;
    public bool LightningLaunched => _lightningLaunched;
    /// <summary>167: the breaths made, the ones that froze Mario, the one running (while it lives), whether this breath's cold is out, the side it sweeps from (+1: Mario's left).</summary>
    public int BreathsMade { get; private set; }
    public int BreathHits { get; private set; }
    public SmsGhostBreath Breath => _breath != null && IsInstanceValid(_breath) ? _breath : null;
    public bool BreathLaunched => _breathLaunched;
    public int BreathSide => _breathSide;
    public bool BreathClipHeld => _breathClipHeld;
    /// <summary>168: the volleys made, the balls that burned Mario in all, the volley running (while it lives), whether this volley is out.</summary>
    public int FireballVolleys { get; private set; }
    public int FireballBurns { get; private set; }
    public SmsFireballs Fireballs => _fireballs != null && IsInstanceValid(_fireballs) ? _fireballs : null;
    public bool FireballsLaunched => _fireLaunched;
    /// <summary>200: the volleys made, the blasts that got Mario in all, the volley running (while it lives), whether this one's Boos are out of the mouth, the last dud.</summary>
    public int VolleysMade { get; private set; }
    public int VolleyHits { get; private set; }
    public SmsBooVolley Volley => _volley != null && IsInstanceValid(_volley) ? _volley : null;
    public bool VolleyLaunched => _volleyLaunched;
    public SmsBombBoo VolleyDudBoo { get; private set; }
    /// <summary>201: the ambushes made and their hits; the stage now (0 the sink, 1 the hunt, 2 the tell, 3 the erupt), the pool's floor point, how far through the hunt, the ring's radius now and
    /// whether it got him; the circles made and their hits, the circle running (while it lives), whether this one's ring is out.</summary>
    public int AmbushesMade { get; private set; }
    public int AmbushHits { get; private set; }
    public int AmbushStage => State == Phase.Ambush ? _ambushStage : -1;
    public Vector3 AmbushPool => _ambushPool;
    public float AmbushHuntK => AmbushHuntSeconds > 0f ? Mathf.Clamp(_ambushHuntT / AmbushHuntSeconds, 0f, 1f) : 1f;
    public float AmbushRingRadiusNow { get; private set; }
    public bool AmbushRingHit { get; private set; }
    public int AmbushBreaks { get; private set; }
    public int CirclesMade { get; private set; }
    public int CircleHits { get; private set; }
    public SmsBooCircle Circle => _circle != null && IsInstanceValid(_circle) ? _circle : null;
    public bool CircleLaunched => _circleLaunched;
    /// <summary>169: the winds made, the flings in all, the wind running (while it lives), whether this wind's tornados are up.</summary>
    public int WindsMade { get; private set; }
    public int WindFlings { get; private set; }
    public SmsGhostWind Wind => _wind != null && IsInstanceValid(_wind) ? _wind : null;
    public bool WindLaunched => _windLaunched;
    /// <summary>The mouth: the tongue's root joint (jnt_sita_1, at the lips) in the world, else a little ahead of and under the body joint.</summary>
    public Vector3 MouthPoint => _skel != null && _bSita >= 0 ? _skel.GlobalTransform * _skel.GetBoneGlobalPose(_bSita).Origin : BodyPoint + new Vector3(MathF.Sin(_yaw), 0f, MathF.Cos(_yaw)) * 2.2f - Vector3.Up * 0.8f;
    public Vector3 LastApproachDir => _lastApproach;
    public Vector3 LastSpot { get; private set; }
    public float HoverOverFloor => _hoverOverFloor;
    public Vector3 ArenaCentre => _arenaCentre;
    public float ArenaRadius => _arenaRadius;
    public SmsTongueStretch Tongue => _tongue;
    public float OpacityShown => _opacityShown;
    /// <summary>jnt_body's place in the world (where the glow sits).</summary>
    public Vector3 BodyPoint => _skel != null && _bBody >= 0 ? _skel.GlobalTransform * _skel.GetBoneGlobalPose(_bBody).Origin : GlobalPosition;
    /// <summary>159: a point (a swung Bomb Boo, with its own reach) is in his body's hit cylinder (HitRadius, HitBelow, HitAbove about jnt_body).</summary>
    public bool InHitCylinder(Vector3 p, float extra = 0f)
    {
        Vector3 b = BodyPoint;
        if (p.Y < b.Y - HitBelow - extra || p.Y > b.Y + HitAbove + extra) return false;
        return new Vector2(p.X - b.X, p.Z - b.Z).Length() <= HitRadius + extra;
    }
    /// <summary>The cylinder's lowest point over the world's floor, for the drives.</summary>
    public float HitBottomY => BodyPoint.Y - HitBelow;

    private const float U = 74.44f;
    // the clips used, their bck frame counts (one bck frame = 1 / 60 s) and loops -- SmsBossTelesa's table
    private const string BckAppear = "btelesa_appear", BckLaugh = "btelesa_laugh", BckWait = "btelesa_wait", BckHit = "btelesa_hit", BckDown = "btelesa_down";
    private static readonly Dictionary<string, (int frames, bool loop)> Clips = new()
    {
        [BckAppear] = (59, false), [BckLaugh] = (89, false), [BckWait] = (60, true), [BckHit] = (42, false), [BckDown] = (199, false),
        ["btelesa_hide"] = (44, false), ["btelesa_roll"] = (139, false), ["btelesa_lick"] = (140, false), ["btelesa_spit"] = (99, false), ["btelesa_bero_hit"] = (59, false), ["btelesa_damage"] = (219, false),
        ["btelesa_spicy"] = (29, true),                                                     // 338: the pepper in his mouth -- a fake's panic, looped
    };
    private static readonly int[] BlinkEnds = { 19, 21, 24, 26, 28, 30, 33, 35, 85, 87, 90, 92, 150 };   // the twait runs' ends (frames)
    private static readonly int[] BlinkEyes = { 0, 1, 2, 1, 0, 1, 2, 1, 0, 1, 2, 1, 0 };                   // open / half / close

    private Node3D _model; private AnimationPlayer _anim; private Skeleton3D _skel; private int _bBody = -1;
    private readonly List<ShaderMaterial> _mats = new(); private ShaderMaterial _bodyMat, _crownMat; private Vector3 _crownRest = new(1f, 1f, 0f), _crownNow = new(1f, 1f, 0f);
    private SmsBoolossus _boolossus; private float _smashT; private bool _smashLaunched, _smashClipEnded; private int _smashLaunchedCount, _bCrown = -1; private float _smashNextAt, _smashBaseAngle; private Vector3 _lastApproach;
    private SmsSlotThrow _slotThrow; private float _slotT, _slotSpinDue, _slotHoldDrop, _slotHoldY, _slotWindupAt, _slotThrownAt; private int _slotStage = -1;   // 285
    private MeshInstance3D _crownGlow; private StandardMaterial3D _crownGlowMat; private float _crownGlowK, _crownShineK, _pulsePhase; private Color _crownGlowColor = new(1f, 1f, 1f);
    private GpuParticles3D _crownSpark; private ParticleProcessMaterial _crownSparkMat; private float _crownFlashT;
    private SmsGhostLightning _lightning; private float _lightningT; private bool _lightningLaunched, _lightningDone;
    private SmsGhostBreath _breath; private float _breathT, _breathWatchT, _breathYawCentre; private bool _breathLaunched, _breathSwept, _breathClipHeld; private int _breathSide = 1, _bSita = -1;
    private SmsFireballs _fireballs; private float _fireT, _fireWatchT; private bool _fireLaunched, _fireShot, _fireClipHeld;
    private SmsBooVolley _volley; private float _volleyT, _volleyWatchT; private bool _volleyLaunched, _volleySpat, _volleyClipHeld;   // 200
    private int _ambushStage; private float _ambushT, _ambushHuntT, _ambushRingT = -1f, _riseGlowSizeNow = 14f, _riseGlowFlare = 1f; private Vector3 _ambushPool; private bool _ambushHitDone;   // 201
    private SmsBooCircle _circle; private float _circleT, _circleWatchT; private bool _circleLaunched;   // 201
    private SmsGhostWind _wind; private float _windT, _windWatchT; private bool _windLaunched, _windDone;
    /// <summary>Where the crown's sparkles and halo sit: the crown joint lifted CrownFxLift into the crown.</summary>
    public Vector3 CrownFxPoint => CrownPoint + Vector3.Up * CrownFxLift;
    private GpuParticles3D _chika; private Node3D _glow; private SmsActorSound _sound; private SmsTongueStretch _tongue;
    private Mario _mario; private float _yaw, _hoverT, _blinkT; private int _eyeNow = -1; private Vector3 _home; private bool _laughSounded;
    private float _introT, _introFloorY, _introBodyLift; private Vector3 _introTop; private bool _spawnRise, _spawnQuiet;   // 174
    public float IntroBodyLift => _introBodyLift;
    /// <summary>174, for the drives: the intro surface's floor (world y), his top (the hover), how far into the intro phase he is (seconds).</summary>
    public float IntroFloorY => _introFloorY;
    public Vector3 IntroTop => _introTop;
    public float IntroPhaseSeconds => _introT;
    public bool IsSpawnRising => _spawnRise;
    private float _hurtT, _hurtLen, _hurtYaw0; private bool _flashOn;
    // 162
    private readonly Random _rng = new(162);
    private float _gapT, _fadeT, _opacitySolid, _opacityShown, _hoverOverFloor = 4f, _arenaRadius = 12f, _stoneRadius = 12f, _floorAtSpot = float.NaN;
    private Vector3 _arenaCentre, _dest; private bool _moveIsLick, _lickHit, _lickClipEnded, _arenaRead;
    private int _lickStage = -1; private float _lickT, _stageT;

    public override void _Ready()
    {
        _model = GetNodeOrNull<Node3D>("Model");
        if (!IsCopy && !Engine.IsEditorHint()) CallDeferred(nameof(ResetFinalSky));                                // 208b: a fresh fight starts under the boss-arena sky (the sky material is a shared resource)
        if (!IsCopy && !Engine.IsEditorHint() && ShineMadeAhead) CallDeferred(nameof(MakeShineAhead));          // 224: the Shine instanced now (the load's frame), parked hidden till his death
        if (!IsCopy && !Engine.IsEditorHint() && CrownLeft) CallDeferred(nameof(MakeCrownAhead));                // 338: and the crown he will leave behind, cut from his model now
        if (!IsCopy && !Engine.IsEditorHint() && FinalBlow) CallDeferred(nameof(FinalBlowWarm));                 // 339: and the freeze-frame's materials drawn once, unseen (their pipelines made now)
        if (IsCopy)                                                                       // 177: a duplicate carries the real one's RUN-TIME children too -- made again below, so out they go
        {
            foreach (string n in new[] { "CrownGlowFx", "CrownSparkFx" }) { var old = GetNodeOrNull(n); if (old != null) { RemoveChild(old); old.QueueFree(); } }
            if (_model != null) foreach (Node n in _model.FindChildren("TongueStretch", "", true, false)) { n.GetParent().RemoveChild(n); n.QueueFree(); }
        }
        _anim = GetNodeOrNull<AnimationPlayer>("Model/AnimationPlayer");
        if (_model != null)
        {
            if (_anim == null) foreach (Node n in _model.FindChildren("*", "AnimationPlayer", true, false)) { _anim = n as AnimationPlayer; if (_anim != null) break; }
            if (!Engine.IsEditorHint()) TakeOwnClips();                                    // 299: the rematch's own clips (the scene's Clips player) into the model's player
            foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _skel = n as Skeleton3D; break; }
            if (_skel != null)
            {
                _bBody = _skel.FindBone("jnt_body"); if (_bBody < 0 && _skel.GetBoneCount() > 1) _bBody = 1;
                _bCrown = _skel.FindBone("jnt_crown");
                _bSita = _skel.FindBone("jnt_sita_1");
                _bSwingHand = _skel.FindBone(SlotSwingHand);                               // 299: the hand the swung slot machine rides
                if (!Engine.IsEditorHint()) { _tongue = new SmsTongueStretch { Name = "TongueStretch", Debug = DebugPrint, Stretch = TongueStretch }; _skel.AddChild(_tongue); }
            }
            foreach (Node n in _model.FindChildren("*", "MeshInstance3D", true, false))
            {
                var mi = (MeshInstance3D)n;
                if (mi.Mesh == null) continue;
                for (int i = 0; i < mi.Mesh.GetSurfaceCount(); i++)
                {
                    if (mi.GetActiveMaterial(i) is not ShaderMaterial sm) continue;
                    var copy = (ShaderMaterial)sm.Duplicate();
                    mi.SetSurfaceOverrideMaterial(i, copy);
                    _mats.Add(copy);
                    if ((sm.ResourceName ?? "").StartsWith("_mat_body") || _bodyMat == null) _bodyMat = copy;
                    if ((sm.ResourceName ?? "").StartsWith("_mat_crown")) { _crownMat = copy; _crownMeshNode = mi; _crownSurface = i; var c0 = copy.GetShaderParameter("crown_c0"); if (c0.VariantType == Variant.Type.Vector3) _crownRest = _crownNow = c0.AsVector3(); }   // (338: and where the crown is in his mesh, for the one left behind)
                    if ((sm.ResourceName ?? "").StartsWith("_mat_ha")) _teethMat = copy;                                                               // 178: the fangs (the copy's tell)
                }
            }
        }
        else GD.PushWarning($"[SMS kingboo] {GetPath()}: no Model child (btelesa.glb)");
        if (_anim != null) { _anim.AnimationFinished += OnClipEnd; _anim.MixerApplied += OnMixerApplied; }   // 296: the rise's path is placed as each pose is applied
        AddToGroup("sms_rematch_boo");                                                   // 177: every King Boo on the field, the real one and his copies (the Bomb Boos' targets)
        if (IsCopy) RemoveFromGroup("sms_rematch_boss");                                 // 177: the boss group is the REAL one's alone (the supply, the intro, the Bomb Boos' default)
        EyeOpen ??= LoadTex("res://models/Eniemes/BossTelesa/N_nbtelesa_eye_open.png");
        EyeHalf ??= LoadTex("res://models/Eniemes/BossTelesa/N_nbtelesa_eye_half.png");
        EyeClose ??= LoadTex("res://models/Eniemes/BossTelesa/N_nbtelesa_eye_close.png");
        _chika = GetNodeOrNull<GpuParticles3D>("ChikaFx"); _glow = GetNodeOrNull<Node3D>("GlowFx");
        foreach (Node3D fx in new Node3D[] { _chika, _glow }) if (fx != null) { fx.TopLevel = true; fx.Visible = false; }
        if (!Engine.IsEditorHint() && CrownGlowSize > 0f)                                 // 165: the crown's light -- a camera-facing additive quad of the port's radial gradient
        {
            var tex = ResourceLoader.Exists("res://assets/Sms/Fx/tex/radgrad_raw.png") ? GD.Load<Texture2D>("res://assets/Sms/Fx/tex/radgrad_raw.png") : null;
            _crownGlowMat = new StandardMaterial3D
            {
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                BillboardMode = BaseMaterial3D.BillboardModeEnum.Enabled, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, NoDepthTest = true,
                AlbedoTexture = tex, AlbedoColor = new Color(1f, 1f, 1f, 0f), RenderPriority = 3
            };
            _crownGlow = new MeshInstance3D { Name = "CrownGlowFx", TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One * CrownGlowSize }, MaterialOverride = _crownGlowMat };
            AddChild(_crownGlow);
        }
        if (!Engine.IsEditorHint() && CrownSparkles > 0 && _chika != null && _chika.ProcessMaterial is ParticleProcessMaterial chikaMat)   // 165c: the sparkles -- the twinkle stars, smaller, rising off the crown, in the colour
        {
            _crownSpark = (GpuParticles3D)_chika.Duplicate();
            _crownSpark.Name = "CrownSparkFx"; _crownSpark.TopLevel = true; _crownSpark.Visible = false; _crownSpark.Emitting = false; _crownSpark.Amount = CrownSparkles; _crownSpark.Lifetime = 0.55; _crownSpark.OneShot = false;
            _crownSparkMat = (ParticleProcessMaterial)chikaMat.Duplicate();
            _crownSparkMat.EmissionSphereRadius = 1.5f; _crownSparkMat.ScaleMin = 0.4f; _crownSparkMat.ScaleMax = 0.95f; _crownSparkMat.Direction = new Vector3(0f, 1f, 0f); _crownSparkMat.Spread = 70f; _crownSparkMat.InitialVelocityMin = 1.5f; _crownSparkMat.InitialVelocityMax = 4f; _crownSparkMat.Gravity = new Vector3(0f, 2f, 0f);
            _crownSpark.ProcessMaterial = _crownSparkMat;
            AddChild(_crownSpark);
        }
        _opacitySolid = GhostOpacity;
        foreach (var m in _mats) { m.SetShaderParameter("tint", new Vector3(1f, 1f, 1f)); m.SetShaderParameter("mask_k", 0f); }
        SetOpacity(GhostOpacity);
        ApplyEye(0);
        _sound = SmsActorSound.Attach(this);
        if (!IsCopy) { _sfxDbWas = SmsActorSound.MasterDb; _sfxDbSet = true; SmsActorSound.MasterDb = SfxDb; }                                       // 195: the rematch's effects level
        SmashScene ??= ResourceLoader.Exists("res://assets/Sms/Rematch/Boolossus.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/Boolossus.tscn") : null;
        _yaw = Rotation.Y; _home = Position;
        if (_model != null) _model.Visible = false;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: {_mats.Count} materials, clips {(_anim != null ? string.Join(",", _anim.GetAnimationList()) : "none")}, body joint {_bBody}, tongue {(_tongue != null && _tongue.Bound ? "bound" : "none")}, crown material {(_crownMat != null ? "found" : "NONE")}, crown joint {_bCrown}, Boolossus scene {(SmashScene != null ? "loaded" : "NONE")}");
        SmsKingBooDriveHook();
    }
    partial void SmsKingBooDriveHook();
    private static Texture2D LoadTex(string path) => ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;

    /// <summary>174: the fight's start after the intro's surface -- he rises out of the floor at his spot (the appear clip and voice, over SpawnRiseSeconds)
    /// straight into the wait: no laugh (the intro had it).</summary>
    public void SpawnRising()
    {
        if (State != Phase.Hidden || Engine.IsEditorHint() || CopyMayNot("spawn")) return;
        _spawnRise = true; _spawnQuiet = true;
        Spawn();
    }
    /// <summary>He appears: the appear clip, then the laugh with the long laugh, then the wait. Nothing happens twice.</summary>
    public void Spawn()
    {
        if (State != Phase.Hidden || Engine.IsEditorHint() || CopyMayNot("spawn")) return;
        State = Phase.Appear; _home = Position; _hoverT = 0f;   // the hover bobs about where he was put
        _showBag.Clear(); _showNow = Move.None; _showSpecialDue = false;   // 319: the showcase starts afresh with the fight
        Hp = Math.Max(1, HitPoints); HitsTaken = 0;
        if (_model != null) _model.Visible = true;
        if (_tongue != null) { _tongue.Stretch = TongueStretch; _tongue.OuterStretch = 1f; _tongue.On = TongueStretch > 1.001f; }
        SetCrownGlow(_crownGlowColor, 0f);
        PlayClip(BckAppear);
        ReadArena();
        if (HoverLift != 0f) { Position += Vector3.Up * HoverLift; _home = Position; _hoverOverFloor += HoverLift; }   // 173: he sits higher than placed
        if (_spawnRise)                                                                                                  // 174: up out of the floor
        {
            _introTop = Position; _introFloorY = Position.Y - _hoverOverFloor; _introT = 0f;
            Position = new Vector3(Position.X, _introFloorY - IntroSinkDepth, Position.Z);
            _riseClipPending = RiseFx && RiseTellSeconds > 0f; _riseClipStarted = false; RiseLeapTopY = float.NegativeInfinity;   // 181: the tell first (the appear clip played above is replaced till then)
            if (_riseClipPending) { _introT = -RiseTellSeconds; PlayClip(BckWait); }
            else StartAppearClip();
            RiseFxBegin(new Vector3(_introTop.X, _introFloorY, _introTop.Z));                                            // 181: the glow on the stone, the wisps
        }
        if (SlotFirstDue && SlotThrow == null) SummonSlot(rise: !_spawnRise);                                             // 285: the casino's slot machine comes up out of the floor with him (it follows his hold point through his rise); 285b: spawned in place (no rise of his own), it rises by itself
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: appears at {GlobalPosition} ({_hoverOverFloor:F2} m over the floor{(HoverLift != 0f ? $", lifted {HoverLift:F1}" : "")}{(_spawnRise ? $", rising out of the floor over {SpawnRiseSeconds:F1} s" : "")}; the arena's middle {_arenaCentre}, radius {_arenaRadius:F1})");
        MusicCue(BossMusicCues.Fight, "the fight begins");                                                                                         // 195 / 197: the fight's cue (the last chance when the cutscene's never came)
        EmitSignal(SignalName.Spawned);
    }

    /// <summary>174: the intro's SURFACE at a spot (placedAt: the hover height as the intro places him, the lift added here), facing yaw -- the rise
    /// out of the floor, the laugh, the sink; IntroSurfacing now, IntroSunk at the end (he is Hidden again: SpawnRising starts the fight).</summary>
    public void IntroSurface(Vector3 placedAt, float yaw)
    {
        if (State != Phase.Hidden || Engine.IsEditorHint() || CopyMayNot("surface for the intro")) return;
        GlobalPosition = placedAt; _yaw = yaw; Rotation = new Vector3(0f, yaw, 0f);
        Hp = Math.Max(1, HitPoints); HitsTaken = 0;
        ReadArena();
        if (HoverLift != 0f) { Position += Vector3.Up * HoverLift; _hoverOverFloor += HoverLift; }
        _introTop = Position; _introFloorY = Position.Y - _hoverOverFloor; _introT = 0f; _hoverT = 0f; _introBodyLift = 0f;
        Position = new Vector3(Position.X, _introFloorY - IntroSinkDepth, Position.Z);
        if (_model != null) _model.Visible = true;
        if (_tongue != null) { _tongue.Stretch = TongueStretch; _tongue.OuterStretch = 1f; _tongue.On = TongueStretch > 1.001f; }
        SetCrownGlow(_crownGlowColor, 0f);
        State = Phase.IntroRise;
        MusicCue(BossMusicCues.StanceCut, "the intro's cut to the stance");                                                                        // 196 / 197
        _riseClipPending = RiseFx && RiseTellSeconds > 0f; _riseClipStarted = false; RiseLeapTopY = float.NegativeInfinity;   // 181: the tell first -- the glow and the wisps alone, then the clip and the rise
        if (_riseClipPending) { _introT = -RiseTellSeconds; PlayClip(BckWait); }
        else StartAppearClip();
        RiseFxBegin(new Vector3(_introTop.X, _introFloorY, _introTop.Z));                                                // 181: the glow on the stone, the wisps
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO -- surfaces at {_introTop} ({_hoverOverFloor:F2} m over the floor at {_introFloorY:F2}) from {IntroSinkDepth} m under, over {IntroRiseSeconds:F1} s; laughs {IntroLaughSeconds:F1} s; sinks over {IntroSinkSeconds:F1} s");
        EmitSignal(SignalName.IntroSurfacing);
    }
    /// <summary>174: the intro cut short (the player skipped): under the floor at once, hidden; IntroSunk.</summary>
    public void IntroAbort()
    {
        if (State != Phase.IntroRise && State != Phase.IntroLaugh && State != Phase.IntroSink) return;
        Position = new Vector3(Position.X, _introFloorY - IntroSinkDepth, Position.Z);
        if (_model != null) _model.Visible = false;
        State = Phase.Hidden; _glowBoost = 1f; RiseFxEnd(); _riseClipPending = false; _risePathOn = false;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO cut short -- under the floor");
        EmitSignal(SignalName.IntroSunk);
    }
    /// <summary>174: a voice from his sound node for the intro (the laugh before he shows).</summary>
    public void PlayVoice(string se, float db = 0f) { if (_sound == null) _sound = SmsActorSound.Attach(this); if (_sound != null && !string.IsNullOrEmpty(se)) _sound.Play(se, db); }
    private void IntroTick(float dt)
    {
        _introT += dt;
        if (State == Phase.IntroRise)
        {
            RiseClipWhenDue();
            if (_riseClipStarted) RiseNodeTick();                                                                                       // 182: the clip's own leap is the rise
            else if (!_riseClipPending)
            {
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_introT / Mathf.Max(0.1f, IntroRiseSeconds), 0f, 1f));                  // 174's lerp: no appear clip
                Position = new Vector3(_introTop.X, Mathf.Lerp(_introFloorY - IntroSinkDepth, _introTop.Y, k), _introTop.Z);
            }
            FaceTick(dt);
            RiseFxTick(dt);
            if (_introT >= RiseLength)
            {
                RiseFxEnd();
                State = Phase.IntroLaugh; _introT = 0f; _hoverT = 0f; LaughPlayed = true;
                PlayClip(BckLaugh);
                string laugh = IntroLaughSeNow;                                                                                                  // 186: the casino intro's chuckle, pitched
                if (_sound != null && !string.IsNullOrEmpty(laugh)) _sound.Play(laugh, LaughDb, IntroLaughPitchNow);                             // 192: from the ramp's low start
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO -- up; the laugh {laugh} at pitch {IntroLaughPitchNow:F2} rising to {IntroLaughPitch * IntroLaughPitchTo:F2} ({IntroLaughLength:F1} s{(float.IsNaN(IntroLaughOverride) ? "" : $", trimmed from {IntroLaughSeconds:F1} for the music's cue")})");
                EmitSignal(SignalName.Laughed);
            }
        }
        else if (State == Phase.IntroLaugh)
        {
            _hoverT += dt;
            if (_sound != null && (IntroLaughPitchFrom != 1f || IntroLaughPitchTo != 1f) && !string.IsNullOrEmpty(IntroLaughSeNow)) _sound.SetPitch(IntroLaughSeNow, IntroLaughPitchNow);   // 192: the chuckle climbs
            if (IntroLaughBodyHeld) _introBodyLift = Mathf.Lerp(_introBodyLift, BodyPoint.Y - GlobalPosition.Y, 1f - MathF.Exp(-dt / Mathf.Max(0.05f, IntroLaughHoldSeconds)));   // the clip's lift of the body, taken out
            Position = _introTop + Vector3.Up * ((HoverBob > 0f && HoverBobSeconds > 0f ? MathF.Sin(_hoverT / HoverBobSeconds * MathF.Tau) * HoverBob : 0f) - _introBodyLift);
            FaceTick(dt);
            if (_introT >= IntroLaughLength)                                                                                                 // 197: the director's trim, else the knob
            {
                State = Phase.IntroSink; _introT = 0f; _introTop = new Vector3(_introTop.X, Position.Y, _introTop.Z); _introBodyLift = 0f;
                if (IntroLaughStopsAtDive && _sound != null && !string.IsNullOrEmpty(IntroLaughSeNow)) _sound.Stop(IntroLaughSeNow);           // 186: the chuckle cut at the dive
                _diveOn = !string.IsNullOrEmpty(IntroDiveClip) && _anim != null && _anim.HasAnimation(IntroDiveClip);                       // 180: the hide clip's dive
                if (_diveOn)
                {
                    PlayClip(IntroDiveClip); _anim.SpeedScale *= Mathf.Max(0.1f, IntroDiveClipSpeed);
                    _diveLen = (float)(_anim.GetAnimation(IntroDiveClip).Length / Mathf.Max(0.01f, _anim.SpeedScale));
                    _diveSparkled = _diveSplashed = false; _diveBodyTop = float.NegativeInfinity; _diveLastBodyY = BodyPoint.Y; DiveSplashT = -1f;
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO -- the DIVE: {IntroDiveClip} over {_diveLen:F2} s (the body at {BodyPoint.Y:F2}, the floor {_introFloorY:F2})");
                }
                else
                {
                    PlayClip(BckWait);
                    if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO -- sinks");
                }
            }
        }
        else if (State == Phase.IntroSink)
        {
            if (_diveOn) DiveTick();
            else
            {
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_introT / Mathf.Max(0.1f, IntroSinkSeconds), 0f, 1f));
                Position = new Vector3(_introTop.X, Mathf.Lerp(_introTop.Y, _introFloorY - IntroSinkDepth, k), _introTop.Z);
            }
            if (_introT >= (_diveOn ? _diveLen : IntroSinkSeconds))
            {
                if (_model != null) _model.Visible = false;
                State = Phase.Hidden; _glowBoost = 1f;
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: INTRO -- under the floor, hidden; the fight may be started (SpawnRising){(_diveOn ? $" -- the dive: the body topped at {_diveBodyTop:F2}, the splash at {DiveSplashT:F2} s" : "")}");
                EmitSignal(SignalName.IntroSunk);
            }
        }
    }
    private bool _diveOn, _diveSparkled, _diveSplashed; private float _diveLen, _diveBodyTop = float.NegativeInfinity, _diveLastBodyY, _glowBoost = 1f;
    private sealed class Flash { public MeshInstance3D Mi; public StandardMaterial3D Mat; public float T, Size, Seconds, From, To; public Color? Col; public bool Wall; }   // 183: Col = its own colour (the Shine's gold), else DiveColor; 339: Wall = it runs on the wall clock (the freeze-frame's burst)
    private readonly List<Flash> _flashes = new();                                                            // 181: the flashes alive (the dive's, a rise's, the teleports')
    private MeshInstance3D _diveRing; private StandardMaterial3D _diveRingMat; private float _diveFxT;
    private bool _riseFxOn, _riseBroke; private float _riseT, _riseFloorY, _riseBreakT = -1f, _riseGlowT, _riseGlowBreakT = -1f; private Vector3 _riseSpot; private MeshInstance3D _riseGlow; private StandardMaterial3D _riseGlowMat; private GpuParticles3D _riseWisps, _riseStars;
    /// <summary>180, for the drives: the dive (on, the twinkle burst fired, the splash fired and when, how high the body leapt, a flash alive); 181: the rise
    /// (its effects running, the floor glow up, the body broken through and when, the stars streaming), the teleports' effects fired.</summary>
    public bool DiveOn => _diveOn;
    public bool DiveSparkled => _diveSparkled;
    public bool DiveSplashed => _diveSplashed;
    public float DiveSplashT { get; private set; } = -1f;
    public float DiveBodyTopY => _diveBodyTop;
    public bool DiveFlashUp => _flashes.Count > 0;
    public bool RiseFxOn => _riseFxOn;
    public bool RiseGlowUp => _riseGlow != null && IsInstanceValid(_riseGlow) && _riseGlow.Visible;
    public bool RiseBroke => _riseBroke;
    public float RiseBreakT => _riseBreakT;
    public bool RiseStarsOn => _riseStars != null && IsInstanceValid(_riseStars) && _riseStars.Emitting;
    public int TeleportOutFxFired { get; private set; }
    public int TeleportInFxFired { get; private set; }
    /// <summary>180: the intro's DIVE -- the node holds at the laugh height while the hide clip leaps the body up and plunges it through the floor; the twinkle burst
    /// at the top of the leap (the body starts down, or 0.3 of the clip in), the glow swelling through the leap and out once the body is under, the SPLASH as the body
    /// comes down to DiveSplashAt over the floor.</summary>
    private void DiveTick()
    {
        Position = _introTop;
        float by = BodyPoint.Y;
        if (by > _diveBodyTop) _diveBodyTop = by;
        float leap = Mathf.Clamp(_introT / Mathf.Max(0.05f, 0.25f * _diveLen), 0f, 1f);
        _glowBoost = by > _introFloorY + 1f ? 1f + (DiveGlowBoost - 1f) * leap : 0f;
        if (!_diveSparkled && _introT > 0.08f && (by < _diveLastBodyY - 0.01f || _introT >= 0.3f * _diveLen)) { _diveSparkled = true; DiveSparkle(BodyPoint); }
        if (!_diveSplashed && by <= _introFloorY + DiveSplashAt) { _diveSplashed = true; DiveSplashT = _introT; DiveSplash(new Vector3(BodyPoint.X, _introFloorY, BodyPoint.Z)); }
        _diveLastBodyY = by;
    }
    /// <summary>The twinkle stars burst off him at the top of the leap: his ChikaFx emitter copied as a one-shot, flung every way under a light gravity.</summary>
    private void DiveSparkle(Vector3 at) { StarBurst("DiveSparkFx", at, DiveSparkles, 1f); if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the DIVE's twinkle burst at {at} ({_introT:F2} s in)"); }
    /// <summary>A one-shot burst of his twinkle stars (his ChikaFx emitter copied): count, at a point, the dive's sizes x scale (he is 6 m across: big stars).</summary>
    private GpuParticles3D StarBurst(string name, Vector3 at, int count, float scale, Color? col = null)
    {
        if (count <= 0 || _chika == null || _chika.ProcessMaterial is not ParticleProcessMaterial chikaMat) return null;
        var p = (GpuParticles3D)_chika.Duplicate();
        p.Name = name; p.TopLevel = true; p.Visible = true; p.Amount = count; p.Lifetime = 0.9; p.OneShot = true; p.Explosiveness = 1f; p.Emitting = false; p.LocalCoords = false;
        var pm = (ParticleProcessMaterial)chikaMat.Duplicate();
        pm.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere; pm.EmissionSphereRadius = 2.2f * scale; pm.Direction = Vector3.Up; pm.Spread = 180f;
        pm.InitialVelocityMin = 4f * scale; pm.InitialVelocityMax = 10f * scale; pm.Gravity = new Vector3(0f, -4f, 0f); pm.ScaleMin = 1.6f * scale; pm.ScaleMax = 3f * scale;
        if (col.HasValue) pm.Color = new Color(col.Value.R, col.Value.G, col.Value.B, 1f);                                                   // 183: the Shine's gold
        p.ProcessMaterial = pm;
        AddChild(p); p.GlobalPosition = at; p.Finished += p.QueueFree; p.Emitting = true;
        return p;
    }
    /// <summary>A flash of light: a flat additive radial on the stone (flat) or a camera-facing one at a point, size m, growing from -> to of it and fading over
    /// seconds (FxTick). Drawn over the depth: the arena's floor is a shallow dome -- a flat quad this wide dipped under it and was cut in chunks.</summary>
    private void FlashAt(string name, Vector3 at, float size, float seconds, bool flat, float from = 0.5f, float to = 1.1f, Color? col = null, bool wall = false, string look = "radgrad_raw", bool sized = false)
    {
        // 339: `sized` = a camera-facing flash drawn AT its size. Without it one is drawn 1 m across whatever `size` says: a billboard drops its
        // node's scale unless its material is told to keep it, and none was -- so the camera-facing flashes of the fight (a teleport's, a split's,
        // a fake's pop's, his burst's, the Shine's, 338's last hit's) have always been 1 m dots. They are left as they have been seen and judged.
        var tex = look == RingLook ? RingTex() : (FxTex(look) ?? FxTex("radgrad_raw")); if (size <= 0f || tex == null) return;   // (339: `look` = another texture: the freeze-frame's ring)
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, NoDepthTest = true, AlbedoTexture = tex, AlbedoColor = col.HasValue ? Bright(col.Value, 0.95f) : Bright(0.95f), RenderPriority = 4, BillboardMode = flat ? BaseMaterial3D.BillboardModeEnum.Disabled : BaseMaterial3D.BillboardModeEnum.Enabled, BillboardKeepScale = sized && !flat };
        var mi = new MeshInstance3D { Name = name, TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One, Orientation = flat ? PlaneMesh.OrientationEnum.Y : PlaneMesh.OrientationEnum.Z, Material = mat }, Scale = Vector3.One * size * from };
        AddChild(mi); mi.GlobalPosition = at + (flat ? Vector3.Up * 0.06f : Vector3.Zero);
        _flashes.Add(new Flash { Mi = mi, Mat = mat, T = 0f, Size = size, Seconds = Mathf.Max(0.01f, seconds), From = from, To = to, Col = col, Wall = wall });
    }
    /// <summary>The shock ring racing out along the floor from a point to `size` x 2.2 over seconds x 1.8, fading (FxTick); one at a time.</summary>
    private void ShockRingAt(Vector3 at, float size, float seconds)
    {
        var ringTex = FxTex("hamonring2_add") ?? FxTex("hamonring2"); if (ringTex == null) return;
        if (_diveRing != null && IsInstanceValid(_diveRing)) { _diveRing.QueueFree(); _diveRing = null; }
        _diveRingMat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, NoDepthTest = true, AlbedoTexture = ringTex, AlbedoColor = Bright(0.9f), RenderPriority = 4 };
        _diveRing = new MeshInstance3D { Name = "ShockRingFx", TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y, Material = _diveRingMat }, Scale = Vector3.One * 2f };
        AddChild(_diveRing); _diveRing.GlobalPosition = at + Vector3.Up * 0.1f;
        _diveFxT = 0f; _ringSize = size; _ringSeconds = Mathf.Max(0.01f, seconds);
    }
    private float _ringSize = 12f, _ringSeconds = 0.45f;
    /// <summary>The floor BURST where his body meets the stone (the dive's splash; 181: the rise's breakthrough too): the flash, the shock ring, a ring of ghost mist
    /// racing out along the floor, a splash of it thrown up.</summary>
    private void FloorBurst(string name, Vector3 at)
    {
        FlashAt(name + "Flash", at, DiveFlashSize, DiveFlashSeconds, flat: true);
        if (DiveShockRing) ShockRingAt(at, DiveFlashSize, DiveFlashSeconds);
        Color mist = MistColor;
        if (DiveRingPuffs > 0) DiveBurst(name + "RingPuffs", DiveRingPuffs, at + Vector3.Up * 0.5f, Vector3.Up * 0.05f, 180f, 8f, 15f, 2.5f, 6f, mist, 0.75f, 1.0, 4f, 0.3f, flat: true);   // a 6 m ghost: the mist races out wide
        if (DiveSplashPuffs > 0) DiveBurst(name + "SplashPuffs", DiveSplashPuffs, at + Vector3.Up * 0.8f, Vector3.Up, 35f, 7f, 15f, 2f, 5f, mist, 0.75f, 1.1, 2.5f, -6f);
    }
    private Color MistColor => new Color(Mathf.Lerp(DiveColor.R, 1f, 0.3f), Mathf.Lerp(DiveColor.G, 1f, 0.3f), Mathf.Lerp(DiveColor.B, 1f, 0.3f));
    /// <summary>The body goes through the floor: the floor burst, the camera kicked, the vanish voice.</summary>
    private void DiveSplash(Vector3 at)
    {
        FloorBurst("Dive", at);
        if (DiveShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, DiveShake);
        if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the DIVE's splash at {at} ({_introT:F2} s in; the body at {BodyPoint.Y:F2})");
    }
    /// <summary>The flashes and the shock ring run out: a flash grows from -> to of its size and fades over its seconds; the ring races out and fades. 181: the rise's
    /// floor glow pulses and grows while it is up.</summary>
    private void FxTick(float dt)
    {
        for (int i = _flashes.Count - 1; i >= 0; i--)
        {
            var fl = _flashes[i];
            if (fl.Mi == null || !IsInstanceValid(fl.Mi)) { _flashes.RemoveAt(i); continue; }
            fl.T += fl.Wall ? _wallDt : dt; float f = Mathf.Clamp(fl.T / fl.Seconds, 0f, 1f);                                                   // (339: a flash of the freeze-frame's runs on the wall clock -- the game's own is stopped)
            fl.Mi.Scale = Vector3.One * fl.Size * Mathf.Lerp(fl.From, fl.To, f);
            fl.Mat.AlbedoColor = fl.Col.HasValue ? Bright(fl.Col.Value, (1f - f) * (1f - f) * 0.95f) : Bright((1f - f) * (1f - f) * 0.95f);
            if (f >= 1f) { fl.Mi.QueueFree(); _flashes.RemoveAt(i); }
        }
        if (_diveRing != null && IsInstanceValid(_diveRing))
        {
            _diveFxT += dt;
            float r = Mathf.Clamp(_diveFxT / (_ringSeconds * 1.8f), 0f, 1f);
            _diveRing.Scale = Vector3.One * Mathf.Lerp(2f, _ringSize * 2.2f, Mathf.SmoothStep(0f, 1f, r));
            _diveRingMat.AlbedoColor = Bright((1f - r) * 0.9f);
            if (r >= 1f) { _diveRing.QueueFree(); _diveRing = null; }
        }
        if (_riseGlow != null && IsInstanceValid(_riseGlow) && _riseGlow.Visible)
        {
            _riseGlowT += dt;                                                                                                                   // its own clock: it fades on after the rise is over
            float a = _riseGlowBreakT >= 0f ? Mathf.Max(0f, 1f - (_riseGlowT - _riseGlowBreakT) / 0.4f) : Mathf.Clamp(_riseGlowT / 0.3f, 0f, 1f);   // in over 0.3 s, out over 0.4 s after the break
            float pulse = 0.75f + 0.25f * MathF.Sin(MathF.Tau * RiseGlowHz * _riseGlowT);
            _riseGlow.Scale = Vector3.One * _riseGlowSizeNow * _riseGlowFlare * (0.7f + 0.3f * Mathf.Clamp(_riseGlowT / 1.2f, 0f, 1f)) * (0.92f + 0.08f * pulse);   // 201: the ambush's pool is smaller (AmbushPoolSize) and flares at its tell
            _riseGlowMat.AlbedoColor = Bright(Mathf.Min(1f, a * pulse * _riseGlowFlare));
            if (_riseGlowBreakT >= 0f && a <= 0f) _riseGlow.Visible = false;
        }
    }
    private bool AnyFxAlive => _flashes.Count > 0 || _diveRing != null || (_riseGlow != null && IsInstanceValid(_riseGlow) && _riseGlow.Visible);
    /// <summary>DiveColor x FlashBoost (over 1: an additive quad brighter than its texture) at an alpha.</summary>
    private Color Bright(float alpha) => new Color(DiveColor.R * FlashBoost, DiveColor.G * FlashBoost, DiveColor.B * FlashBoost, alpha);
    private Color Bright(Color c, float alpha) => new Color(c.R * FlashBoost, c.G * FlashBoost, c.B * FlashBoost, alpha);
    private bool _riseClipPending, _riseClipStarted; private float _riseLen;
    /// <summary>182, for the drives: the highest the body got in the rise's leap; the rise's length (the clip's at its speed).</summary>
    public float RiseLeapTopY { get; private set; } = float.NegativeInfinity;
    public float RiseLength => _riseClipStarted ? _riseLen : IntroRiseSeconds;
    /// <summary>181: the tell is over (the rise clock has reached 0): the appear clip and the appear voice start -- the body comes up.</summary>
    private void RiseClipWhenDue()
    {
        if (!_riseClipPending || _introT < 0f) return;
        StartAppearClip();
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the RISE's tell is over -- the appear clip, he comes up");
    }
    /// <summary>182: the appear clip at IntroAppearClipSpeed, the node put at the hover height (the clip's own leap carries the body from 17 m under the node up
    /// and back to it), the appear voice; the rise lasts the clip. No clip: 174's lerp (IntroRiseSeconds / SpawnRiseSeconds).</summary>
    private void StartAppearClip()
    {
        _riseClipPending = false;
        bool has = _anim != null && _anim.HasAnimation(BckAppear);
        _riseClipStarted = has; _risePathOn = has && RiseSmooth;
        PlayClip(BckAppear, cut: true);                                                    // 296: a CUT -- he is under the stone; a cross-fade from the tell's wait pose showed him whole at the hover height
        if (has)
        {
            _anim.SpeedScale *= Mathf.Max(0.1f, IntroAppearClipSpeed);
            _riseLen = (float)(_anim.GetAnimation(BckAppear).Length / Mathf.Max(0.01f, _anim.SpeedScale));
            if (_risePathOn) RisePathPlace(); else Position = _introTop;
        }
        if (_sound != null && !string.IsNullOrEmpty(ArriveSe)) _sound.Play(ArriveSe);
    }
    /// <summary>182: the node through the rise -- at the hover height, dropped by RiseLeapDamp of the clip's lift of the body over it, so the leap's overshoot is
    /// damped and the body lands at the hover as the clip settles (the lift read off the pose: the body joint over the node). 296: with RiseSmooth the node is
    /// placed on the path as the pose is applied (OnMixerApplied -> RisePathPlace), not here; once the appear clip is over it rests at the hover.</summary>
    private void RiseNodeTick()
    {
        if (RiseSmooth) { if (!_risePathOn) Position = _introTop; }
        else
        {
            float lift = BodyPoint.Y - GlobalPosition.Y;
            Position = new Vector3(_introTop.X, _introTop.Y - RiseLeapDamp * Mathf.Max(0f, lift), _introTop.Z);
        }
        if (BodyPoint.Y > RiseLeapTopY) RiseLeapTopY = BodyPoint.Y;
    }
    // ---- 296: the rise's smooth path
    private bool _risePathOn;
    /// <summary>The appear clip's own leap: its body joint's top over the node (metres; btelesa_appear at 0.37 s).</summary>
    private const float AppearClipLeap = 11.1f;
    // the path in the appear clip's own time (seconds of its 0.967): up to the top (RiseKeyTop) each value is a share of the climb from the start depth to the
    // leap's top; after it a share of the leap's height over the hover, or -- under 0 -- of the settle's dip under the hover. The top sits at 0.40 s (the
    // clip's at 0.37), the dip's bottom at 0.72 (the crown lands on his head at 0.68), at rest from 0.88.
    private static readonly float[] RiseKeyT = { 0f, 0.06f, 0.12f, 0.20f, 0.28f, 0.34f, 0.40f, 0.47f, 0.54f, 0.60f, 0.66f, 0.72f, 0.80f, 0.88f, 0.9667f };
    private static readonly float[] RiseKeyV = { 0f, 0.07f, 0.24f, 0.58f, 0.85f, 0.96f, 1f, 0.86f, 0.50f, 0.20f, 0.02f, -1f, -0.55f, 0f, 0f };
    private const int RiseKeyTop = 6;
    /// <summary>296, for the drives: a rise is on the smooth path now; the path's height for the body joint over the floor at a time of the appear clip.</summary>
    public bool RisePathOn => _risePathOn && RisingNow;
    public float RisePathHeight(float clipSeconds)
    {
        float hover = _hoverOverFloor, over = (1f - RiseLeapDamp) * AppearClipLeap, top = hover + over, depth = RiseStartDepth;
        Span<float> ys = stackalloc float[RiseKeyT.Length];
        for (int i = 0; i < ys.Length; i++)
        {
            float v = RiseKeyV[i];
            ys[i] = i <= RiseKeyTop ? -depth + v * (top + depth) : v >= 0f ? hover + v * over : hover + v * RiseSettleDip;
        }
        return Pchip(RiseKeyT, ys, clipSeconds);
    }
    private bool RisingNow => State == Phase.IntroRise || (State == Phase.Appear && _spawnRise) || (State == Phase.Ambush && _ambushStage == 3);
    /// <summary>The player has just applied a pose (AnimationMixer.mixer_applied: after this node's own _Process in the frame): through a rise on the path the
    /// node is placed against that very pose, so what is drawn is the path to the millimetre whatever the frame's length.</summary>
    private void OnMixerApplied()
    {
        if (_risePathOn && RisingNow) { RisePathPlace(); PlaceFx(); }   // his glow and stars after the node (they were placed in _Process, before it moved)
        if (_swingOn) SwingCarryTick();                                 // 299: the machine onto the hand the pose has just put somewhere
        if (_swellOn && State == Phase.Down) SwellPlace();              // 339: his swell, about his body as the pose has just put it
    }
    private void RisePathPlace()
    {
        if (_anim == null) return;
        float lift = BodyPoint.Y - GlobalPosition.Y;                                        // the clip's own lift of the body joint over the node, as posed now
        float floorY = _introTop.Y - _hoverOverFloor;
        Position = new Vector3(_introTop.X, floorY + RisePathHeight((float)_anim.CurrentAnimationPosition) - lift, _introTop.Z);
    }
    /// <summary>A monotone cubic through (xs, ys) at x -- Fritsch-Carlson tangents, flat at both ends: no overshoot, the speed continuous.</summary>
    private static float Pchip(ReadOnlySpan<float> xs, ReadOnlySpan<float> ys, float x)
    {
        int n = xs.Length;
        if (x <= xs[0]) return ys[0];
        if (x >= xs[n - 1]) return ys[n - 1];
        int i = 0; while (i < n - 2 && x > xs[i + 1]) i++;
        float h = xs[i + 1] - xs[i], t = (x - xs[i]) / h, t2 = t * t, t3 = t2 * t;
        float m0 = PchipSlope(xs, ys, i), m1 = PchipSlope(xs, ys, i + 1);
        return (2f * t3 - 3f * t2 + 1f) * ys[i] + (t3 - 2f * t2 + t) * h * m0 + (-2f * t3 + 3f * t2) * ys[i + 1] + (t3 - t2) * h * m1;
    }
    private static float PchipSlope(ReadOnlySpan<float> xs, ReadOnlySpan<float> ys, int i)
    {
        if (i <= 0 || i >= xs.Length - 1) return 0f;
        float h0 = xs[i] - xs[i - 1], h1 = xs[i + 1] - xs[i], d0 = (ys[i] - ys[i - 1]) / h0, d1 = (ys[i + 1] - ys[i]) / h1;
        if (d0 * d1 <= 0f) return 0f;
        float w1 = 2f * h1 + h0, w2 = h1 + 2f * h0;
        return (w1 + w2) / (w1 / d0 + w2 / d1);
    }
    /// <summary>181: a rise begins (the intro's surface, the fight's spawn): the glow on the stone where he will come up and the wisps seeping out of it.</summary>
    private void RiseFxBegin(Vector3 floorSpot)
    {
        if (!RiseFx) return;
        _riseFxOn = true; _riseBroke = false; _riseT = 0f; _riseBreakT = -1f; _riseGlowT = 0f; _riseGlowBreakT = -1f; _riseSpot = floorSpot; _riseFloorY = floorSpot.Y; _riseGlowSizeNow = RiseGlowSize; _riseGlowFlare = 1f;
        var tex = FxTex("radgrad_raw");
        if (RiseGlowSize > 0f && tex != null)
        {
            if (_riseGlow == null || !IsInstanceValid(_riseGlow))
            {
                _riseGlowMat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Add, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, NoDepthTest = true, AlbedoTexture = tex, AlbedoColor = new Color(DiveColor.R, DiveColor.G, DiveColor.B, 0f), RenderPriority = 3 };
                _riseGlow = new MeshInstance3D { Name = "RiseGlowFx", TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = Vector2.One, Orientation = PlaneMesh.OrientationEnum.Y, Material = _riseGlowMat } };
                AddChild(_riseGlow);
            }
            _riseGlow.GlobalPosition = floorSpot + Vector3.Up * 0.05f; _riseGlow.Scale = Vector3.One * RiseGlowSize * 0.7f; _riseGlow.Visible = true;
            _riseGlowMat.AlbedoColor = Bright(0f);
        }
        if (RiseWisps > 0)
        {
            if (_riseWisps != null && IsInstanceValid(_riseWisps)) { _riseWisps.QueueFree(); _riseWisps = null; }
            _riseWisps = Emitter("RiseWispsFx", RiseWisps, 1.1, floorSpot + Vector3.Up * 0.3f, Vector3.Up, 70f, 1.5f, 3.2f, 2f, 4.5f, MistColor, 0.6f, 1.5f, 0.4f, 2.2f);
        }
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the RISE's glow and wisps at {floorSpot}");
    }
    /// <summary>181: a rise's tick -- the body breaking the floor fires the floor burst, the kick, the glow's swell and the stars streaming up round him.</summary>
    private void RiseFxTick(float dt)
    {
        if (!_riseFxOn) return;
        _riseT += dt;
        if (!_riseBroke && BodyPoint.Y > _riseFloorY - RiseBreakAt)
        {
            _riseBroke = true; _riseBreakT = _riseT; _riseGlowBreakT = _riseGlowT;
            Vector3 at = new Vector3(BodyPoint.X, _riseFloorY, BodyPoint.Z);
            FloorBurst("Rise", at);
            if (RiseShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, RiseShake);
            if (_riseWisps != null && IsInstanceValid(_riseWisps)) _riseWisps.Emitting = false;
            if (RiseSparkles > 0 && _chika != null && _chika.ProcessMaterial is ParticleProcessMaterial chikaMat)
            {
                if (_riseStars != null && IsInstanceValid(_riseStars)) { _riseStars.QueueFree(); _riseStars = null; }
                _riseStars = (GpuParticles3D)_chika.Duplicate();
                _riseStars.Name = "RiseStarsFx"; _riseStars.TopLevel = true; _riseStars.Visible = true; _riseStars.Amount = RiseSparkles; _riseStars.Lifetime = 1.0; _riseStars.OneShot = false; _riseStars.Emitting = false; _riseStars.LocalCoords = false;
                var pm = (ParticleProcessMaterial)chikaMat.Duplicate();
                // 182: sparks shed OUT and DOWN off his body as he rises (Jaysonn: "not a fan of the crown sparkle effect" -- 181's column of stars rose up past his
                // crown, and stars sent up off the body gathered at the crown as he landed): flung sideways and down out of the sphere about his body, falling
                pm.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere; pm.EmissionSphereRadius = 3.5f; pm.Direction = Vector3.Down; pm.Spread = 100f;
                pm.InitialVelocityMin = 2f; pm.InitialVelocityMax = 6f; pm.Gravity = new Vector3(0f, -8f, 0f); pm.ScaleMin = 1.2f; pm.ScaleMax = 2.2f;
                _riseStars.ProcessMaterial = pm; _riseStars.Lifetime = 0.8;
                AddChild(_riseStars); _riseStars.GlobalPosition = BodyPoint + Vector3.Up * 1.5f; _riseStars.Emitting = true;                  // the body's middle (the joint sits low in the sphere)
            }
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the RISE breaks the floor at {at} ({_riseT:F2} s in; the body at {BodyPoint.Y:F2})");
        }
        if (_riseBroke)
        {
            _glowBoost = 1f + (RiseGlowBoost - 1f) * Mathf.Max(0f, 1f - (_riseT - _riseBreakT) / 0.6f);
            if (_riseStars != null && IsInstanceValid(_riseStars))
            {
                _riseStars.GlobalPosition = BodyPoint + Vector3.Up * 1.5f;
                // 182: the stars stream off him only while he shoots UP to his hover height -- stars shed over it (the leap's 4 m overshoot and the drop back,
                // half a second) sank slower than he did, and he left them hanging about his crown as he landed
                if (_riseStars.Emitting && (BodyPoint.Y > _introTop.Y || BodyPoint.Y < RiseLeapTopY - 0.3f)) _riseStars.Emitting = false;
            }
        }
    }
    /// <summary>181: the rise is over (he is up, or the intro was cut): the stars stop streaming (the live ones finish), the wisps too, the glow on the stone goes out.</summary>
    private void RiseFxEnd()
    {
        if (!_riseFxOn) return;
        _riseFxOn = false; _glowBoost = 1f;
        if (_riseStars != null && IsInstanceValid(_riseStars)) { var s = _riseStars; s.Emitting = false; GetTree().CreateTimer(1.2).Timeout += () => { if (IsInstanceValid(s)) s.QueueFree(); }; _riseStars = null; }
        if (_riseWisps != null && IsInstanceValid(_riseWisps)) { var w = _riseWisps; w.Emitting = false; GetTree().CreateTimer(1.8).Timeout += () => { if (IsInstanceValid(w)) w.QueueFree(); }; _riseWisps = null; }
        if (_riseGlow != null && IsInstanceValid(_riseGlow) && !_riseBroke) _riseGlow.Visible = false;
    }
    /// <summary>181: the teleports' effects -- a poof of ghost mist and a burst of stars at his body the moment he is gone.</summary>
    private void TeleportOutFx()
    {
        if (!TeleportFx) return;
        Vector3 at = BodyPoint + Vector3.Up * 1.5f; float s = TeleportFxScale;                                        // the body joint sits low in the sphere
        if (TeleportPuffs > 0) DiveBurst("TeleportOutPuffs", TeleportPuffs, at, Vector3.Up, 180f, 3f * s, 6f * s, 2f * s, 4.5f * s, MistColor, 0.8f, 0.8, 3f, 0.5f);
        StarBurst("TeleportOutStars", at, TeleportSparkles, s);
        TeleportOutFxFired++;
    }
    /// <summary>181: a flash and a poof where he fades in (the arrival; a copy's too) -- at his body's middle. 182 (Jaysonn: "not a fan of the crown sparkle effect"):
    /// no stars here, and the flash down off the crown; TeleportInStars puts the stars back.</summary>
    private void TeleportInFx()
    {
        if (!TeleportFx) return;
        Vector3 at = Position + Vector3.Up * 2f; float s = TeleportFxScale;
        FlashAt("TeleportInFlash", at, DiveFlashSize * 0.8f * s, DiveFlashSeconds, flat: false, 0.5f, 1.2f);
        if (TeleportPuffs > 0) DiveBurst("TeleportInPuffs", TeleportPuffs, at, Vector3.Up, 180f, 3f * s, 6f * s, 2f * s, 4.5f * s, MistColor, 0.8f, 0.8, 3f, 0.5f);
        if (TeleportInStars) StarBurst("TeleportInStars", at, TeleportSparkles, s);
        TeleportInFxFired++;
    }

    // ---- 183: THE END -- the defeat and the Shine ---------------------------------------------------------------------------------------------
    private bool _deathOn, _shinePending; private float _deathT, _deathLen, _deathRumbleT, _shineT; private GpuParticles3D _deathMist, _deathStars; private Vector3 _burstAt, _deathHome; private Node3D _shine;
    /// <summary>183, for the drives: the death effects running (through the down clip); he burst (where); the Shine node once it is in the arena.</summary>
    public bool DeathFxOn => _deathOn;
    public bool Burst { get; private set; }
    public Vector3 BurstAt => _burstAt;
    public Node3D Shine => _shine != null && IsInstanceValid(_shine) ? _shine : null;
    public bool ShineSpawned { get; private set; }
    /// <summary>221, for the drives: the death camera's phase (0 off, 1 the pan out, 2 the hold, 3 the glide back), its node (null when off), the camera it took
    /// the picture from and hands it back to, the wide shot's spot (after the fit), its spot as the knobs put it, how far the fit pulled it back, its look point.</summary>
    public int DeathCamPhase => _deathCamPhase;
    public Camera3D DeathCamNode => _deathCam != null && IsInstanceValid(_deathCam) ? _deathCam : null;
    public Camera3D DeathCamReturnTo => _deathCamWas != null && IsInstanceValid(_deathCamWas) ? _deathCamWas : null;
    public Vector3 DeathCamWidePos => _dcWidePos;
    public Vector3 DeathCamWideBase => _dcWideBase;
    public float DeathCamPushedBack => _dcPushedBack;
    public Vector3 DeathCamWideLook => _dcWideLook;
    public bool HurtFlashOn => _flashOn;
    public float GlowBoostNow => _glowBoost;
    public float OpacitySolidNow => _opacitySolid;
    // ---- 195: the boss music and the mix ------------------------------------------------------------------------------------------------------------------
    private float _sfxDbWas; private bool _sfxDbSet;
    /// <summary>195, for the drives: the music started (and is playing now); faded out.</summary>
    public bool BossMusicStarted { get; private set; }
    public bool BossMusicPlaying => BossMusic != null && IsInstanceValid(BossMusic) && BossMusic.Playing;
    public bool BossMusicFaded { get; private set; }
    public float BossMusicVolumeDb => BossMusic != null && IsInstanceValid(BossMusic) ? BossMusic.VolumeDb : float.NaN;
    /// <summary>197: a cue of the intro or the fight reached -- the music starts when it is the cue set (the fight: the last chance when none came).</summary>
    public void MusicCue(BossMusicCues cue, string why)
    {
        if (cue == BossMusicCue || (cue == BossMusicCues.Fight && !BossMusicStarted)) StartBossMusic(why);
    }
    /// <summary>197, for the drives: what plays -- the file's name, "stream" for a hand-set one, "casino" for the filled theme; its length.</summary>
    public string BossMusicStreamName { get; private set; } = "";
    public float BossMusicLength => BossMusic != null && IsInstanceValid(BossMusic) && BossMusic.Stream != null ? (float)BossMusic.Stream.GetLength() : 0f;
    /// <summary>The boss music starts (once; the real one's alone): the stream set, the file, or the casino theme; looped; at its level plus BossMusicDb.</summary>
    private void StartBossMusic(string why)
    {
        if (IsCopy || !BossMusicOn || BossMusicStarted) return;
        if (BossMusic == null || !IsInstanceValid(BossMusic)) { BossMusic = new AudioStreamPlayer { Name = "Music_BossMusic", Bus = SmsActorSound.MusicBus }; AddChild(BossMusic); }
        ReadMusicBase();
        AudioStream own = BossMusicStream ?? (!string.IsNullOrEmpty(BossMusicFile) && ResourceLoader.Exists(BossMusicFile) ? GD.Load<AudioStream>(BossMusicFile) : null);
        if (own != null)
        {
            if (own is AudioStreamMP3 mp3) { mp3.Loop = BossMusicLoop; mp3.LoopOffset = BossMusicLoopOffset; }
            else if (own is AudioStreamOggVorbis ogg) { ogg.Loop = BossMusicLoop; ogg.LoopOffset = BossMusicLoopOffset; }
            BossMusic.Stream = own; BossMusic.VolumeDb = SmsActorSound.MusicDb + BossMusicDb + BossMusicStreamDb;
            BossMusicStreamName = BossMusicStream != null ? "stream" : BossMusicFile.GetFile();
        }
        else if (BossMusic.Stream != null) { BossMusic.VolumeDb = (float.IsNaN(_musicBaseDb) ? SmsActorSound.MusicDb : _musicBaseDb) + BossMusicDb; BossMusicStreamName = "casino"; }
        else return;
        BossMusicStarted = true; BossMusicFaded = false;
        BossMusic.Play();
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the BOSS MUSIC starts ({why}): {BossMusicStreamName}, {BossMusicLength:F1} s{(own != null && BossMusicLoop ? $", looping to {BossMusicLoopOffset:F1} s" : "")}, at {BossMusic.VolumeDb:F1} dB");
    }
    /// <summary>The boss music fades out over BossMusicFadeSeconds and stops (the last hit's down; the arena unloading).</summary>
    private void FadeBossMusic(string why)
    {
        if (!BossMusicPlaying || BossMusicFaded) return;
        BossMusicFaded = true;
        var tw = CreateTween(); tw.TweenProperty(BossMusic, "volume_db", -60f, Mathf.Max(0.05f, BossMusicFadeSeconds)); tw.TweenCallback(Callable.From(() => { if (BossMusic != null && IsInstanceValid(BossMusic)) BossMusic.Stop(); }));
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the boss music fades over {BossMusicFadeSeconds:F1} s ({why})");
    }
    private float _musicBaseDb = float.NaN;
    /// <summary>The music player's level as his sound node filled it (SmsActorSound.MusicDb + the track's own), read once before anything changes it.</summary>
    private void ReadMusicBase() { if (float.IsNaN(_musicBaseDb) && BossMusic != null && IsInstanceValid(BossMusic)) _musicBaseDb = BossMusic.VolumeDb; }
    public override void _ExitTree()
    {
        if (_sfxDbSet) { SmsActorSound.MasterDb = _sfxDbWas; _sfxDbSet = false; }                                                            // 195: the effects level put back
        if (BossMusicPlaying) BossMusic.Stop();
        if (!IsCopy && FinalSkyBlend > 0f) SetFinalSky(0f);                                                                                   // 208b: the shared sky material back to the boss-arena sky
        if (!IsCopy && PeaceSkyBlend > 0f) SetPeaceSky(0f);                                                                                   // 217: and off the night
        if (_deathCamPhase != 0) DeathCamEnd();                                                                                               // 221: the picture back to the gameplay camera
        if (_shineReady != null && IsInstanceValid(_shineReady) && !_shineReady.IsQueuedForDeletion()) { _shineReady.QueueFree(); _shineReady = null; }   // 224: a Shine made ahead and never brought out goes with him
        if (_crownDrop != null && IsInstanceValid(_crownDrop) && !_crownDrop.IsQueuedForDeletion() && !_crownDrop.Out) { _crownDrop.QueueFree(); _crownDrop = null; }   // 338: and so does a crown made ahead and never left
        FinalBlowEnd(leaving: true);                                                                                                          // 338 / 339: the game's clock put back and the close camera freed, should he leave the tree inside the freeze-frame
        bool held = _gcQuiet;
        GcQuietEnd("he leaves the tree");                                                                                                     // 226
        // 313: ...and what the collector held back through the region is collected HERE, at once, while the engine is whole. Left to the collector's own
        // time it came due moments later -- and when he leaves the tree because the GAME IS QUITTING, that is while the engine is being taken down: the
        // freed effects' materials and meshes were then released on the collector's thread into a renderer that was half gone, and the game ended in a
        // crash on its way out (libc++: "mutex lock failed"). Run x8, the final blow struck in the ultimate and the game quit 2.2 s on: 2 of 3 runs, none
        // of 3 with the region off; the ultimate's own leftovers at that hit are what made it likely.
        if (held) { try { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); } catch (Exception) { } }
    }
    /// <summary>The down clip begins (the last hit's hurt is over): the mist and the stars boil off his body, the blink, the glow and the crown's flare run in DeathTick.</summary>
    private void DeathBegin()
    {
        FadeBossMusic("the down");                                                                                                                 // 195
        _deathT = 0f; _deathRumbleT = 0f; _deathHome = Position;
        _deathLen = _anim != null && _anim.HasAnimation(BckDown) ? (float)(_anim.GetAnimation(BckDown).Length / Mathf.Max(0.01f, _anim.SpeedScale)) : 3.3f;
        _swellOn = false; _swellK = 0f; _swellT = 0f; _swellP0 = GlobalPosition; SwellNow = 1f; SwellPeak = 0f; SwellLowestClear = 999f; SwellSeconds = -1f;
        if (SwellSet && _anim != null && _anim.HasAnimation(BckDown)) _deathLen = (float)(SwellFromClip / Mathf.Max(0.01f, _anim.SpeedScale)) + Mathf.Max(0.05f, LastSwellSeconds);   // 339: the spiral to where his swell begins, then the swell
        if (!DeathFx) return;
        _deathOn = true;
        Vector3 at = BodyPoint + Vector3.Up * 1.5f;                                                                                       // the body's middle (the joint sits low in the sphere)
        if (DeathMist > 0) _deathMist = Emitter("DeathMistFx", DeathMist, 1.0, at, Vector3.Up, 180f, 1.5f, 4f, 2.5f, 5f, MistColor, 0.7f, 1.2f, 0.5f, 2.5f);
        if (DeathSparkles > 0 && _chika != null && _chika.ProcessMaterial is ParticleProcessMaterial chikaMat)
        {
            _deathStars = (GpuParticles3D)_chika.Duplicate();
            _deathStars.Name = "DeathStarsFx"; _deathStars.TopLevel = true; _deathStars.Visible = true; _deathStars.Amount = DeathSparkles; _deathStars.Lifetime = 0.9; _deathStars.OneShot = false; _deathStars.Emitting = false; _deathStars.LocalCoords = false;
            var pm = (ParticleProcessMaterial)chikaMat.Duplicate();
            pm.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere; pm.EmissionSphereRadius = 3.5f; pm.Direction = Vector3.Up; pm.Spread = 180f;
            pm.InitialVelocityMin = 3f; pm.InitialVelocityMax = 7f; pm.Gravity = new Vector3(0f, -3f, 0f); pm.ScaleMin = 1.2f; pm.ScaleMax = 2.4f;
            _deathStars.ProcessMaterial = pm;
            AddChild(_deathStars); _deathStars.GlobalPosition = at; _deathStars.Emitting = true;
        }
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the DEATH's effects on -- the mist and the stars at {at}, the blink at {DeathBlinkHz} Hz, the glow to {DeathGlowBoost} x, the crown {(DeathCrownFlare ? "flaring" : "as is")}");
    }
    /// <summary>A tick of the down clip: the blink, the glow's swell, the crown's flare (quicker and quicker, to the activation flash by the end), the emitters on the
    /// body, the rumble.</summary>
    private void DeathTick(float dt)
    {
        _deathT += dt;
        if (SwellTick(dt)) return;                                                                                                        // 339: his swell's clock (before he is moved: he bursts as he was last drawn)
        if (_swellOn) Scale = Vector3.One;                                                                                                // (the swell is laid on again in the pose's callback, about the place worked out here)
        float k = _deathLen > 0f ? Mathf.Clamp(_deathT / _deathLen, 0f, 1f) : 1f;
        if (DeathSink > 0f)                                                                                                               // the sink: the tumble ends low
        {
            Position = _deathHome + Vector3.Down * (DeathSink * Mathf.SmoothStep(0f, 1f, k));
            float fy = float.IsNaN(_floorAtSpot) ? _introFloorY : _floorAtSpot;
            if (BodyPoint.Y < fy + 2f) Position += Vector3.Up * (fy + 2f - BodyPoint.Y);
        }
        else if (_swellOn) Position = _deathHome;
        _swellP0 = GlobalPosition;
        if (!_deathOn) return;
        if (DeathBlinkHz > 0f && !_swellOn) { bool flash = ((int)(_deathT * DeathBlinkHz * 2f) & 1) == 0; if (flash != _flashOn) SetFlash(flash); }   // (339: through his swell the flash is held on)
        _glowBoost = 1f + (DeathGlowBoost - 1f) * k;
        if (DeathCrownFlare) { float hz = Mathf.Lerp(2f, 9f, k); SetCrownGlow(new Color(1f, 1f, 1f), 0.5f + 0.5f * (0.5f + 0.5f * MathF.Sin(_deathT * hz * MathF.Tau)) + k); }
        Vector3 at = BodyPoint + Vector3.Up * 1.5f;
        if (_deathMist != null && IsInstanceValid(_deathMist)) _deathMist.GlobalPosition = at;
        if (_deathStars != null && IsInstanceValid(_deathStars)) _deathStars.GlobalPosition = at;
        if (DeathRumble > 0f) { _deathRumbleT -= dt; if (_deathRumbleT <= 0f) { _deathRumbleT = 0.4f; SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, DeathRumble); } }
    }
    /// <summary>The down clip is over: he BURSTS where the tumble ended -- the flash, the shock ring on the floor under him, the poof, the stars, the kick, the
    /// afterglow -- the emitters close; the Shine's clock starts. His effects run on through the Shine's stop-the-world (ProcessMode Always till they are done).</summary>
    private void DeathBurst()
    {
        bool swollen = _swellOn;                                                                                                           // 339: he bursts at the top of his swell -- as he is drawn: bigger, and so are his burst's effects
        float big = swollen ? Mathf.Max(1f, LastBurstScale) : 1f;
        Vector3 at = BodyPoint + Vector3.Up * (1.5f * (swollen ? Mathf.Max(1f, SwellNow) : 1f)); _burstAt = at; Burst = true;
        _deathOn = false; _glowBoost = 1f; SetFlash(false); SetCrownGlow(_crownGlowColor, 0f);
        LeaveCrown();                                                                                                                      // 338: his crown is not gone with him -- let go where it sits, as his body goes
        if (swollen)
        {
            SwellSeconds = _swellT; _swellOn = false; Scale = Vector3.One; GlobalPosition = _swellP0;                                      // (his node as it was: what is added to it from here on is at its own size)
            if (_sound != null && !string.IsNullOrEmpty(LastBurstSe)) _sound.Play(LastBurstSe, LastBurstDb, Mathf.Clamp(LastBurstPitch, 0.3f, 2f));
        }
        if (_deathMist != null && IsInstanceValid(_deathMist)) { var m = _deathMist; m.Emitting = false; _deathFxNodes.Add(m); GetTree().CreateTimer(1.1).Timeout += () => { if (IsInstanceValid(m)) m.QueueFree(); }; _deathMist = null; }   // 223: freed once its 1.0-s wisps are out (183 waited 2.5)
        if (_deathStars != null && IsInstanceValid(_deathStars)) { var s = _deathStars; s.Emitting = false; _deathFxNodes.Add(s); GetTree().CreateTimer(1.0).Timeout += () => { if (IsInstanceValid(s)) s.QueueFree(); }; _deathStars = null; }   // (its 0.9-s stars)
        if (DeathFx)
        {
            float s = DeathFxScale * big;
            if (DeathFlashSize > 0f) FlashAt("DeathFlash", at, DeathFlashSize * big, DeathFlashSeconds, flat: false, 0.3f, 1.4f, sized: swollen);   // (339: his swell's burst flashes AT its size -- the old one is a 1 m dot: see FlashAt)
            if (DeathFlashSize > 0f && DeathAfterglowSeconds > 0f) FlashAt("DeathAfterglow", at, DeathFlashSize * 0.6f * big, DeathAfterglowSeconds, flat: false, 1f, 0.5f);   // lingers, shrinking as it fades
            float fy = FloorUnder(at); if (float.IsNaN(fy)) fy = float.IsNaN(_floorAtSpot) ? _introFloorY : _floorAtSpot;
            if (DiveShockRing) ShockRingAt(new Vector3(at.X, fy, at.Z), DiveFlashSize * s, DiveFlashSeconds * 1.6f);
            if (DeathPuffs > 0) _deathFxNodes.Add(DiveBurst("DeathPuffs", DeathPuffs, at, Vector3.Up, 180f, 4f * s, 8f * s, 3f * s, 6f * s, MistColor, 0.85f, 1.3, 3.5f, 0.8f));
            _deathFxNodes.Add(StarBurst("DeathStars", at, DeathStars, DeathFxScale));                                                     // (339: the stars as they were -- the bigger burst is its flash, its ring, its puffs and its kick)
            if (DeathShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, DeathShake * big);
        }
        if (DebugPrint && swollen) GD.Print($"[SMS kingboo] {Name}: he bursts at the TOP OF HIS SWELL -- x{SwellPeak:F2} his own size after {SwellSeconds:F2} s of it, his underside {SwellLowestClear:F2} m over the stone at the least; his burst's effects x{big:F2}");
        ProcessMode = ProcessModeEnum.Always;
        _shinePending = true; _shineT = 0f; _deathFxWaitT = 0f; _deathFxOutAt = -1f;
        BeginPeaceSky();                                                                                                                   // 217: the night comes
        if (!ShineAfterDeathFx) DeathCamBegin();                                                                                           // 221: the camera to the wide shot (223: at the Shine instead, once his effects are out)
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: BURSTS at {at} -- the flash {DeathFlashSize} m, {DeathPuffs} puffs, {DeathStars} stars, the floor at {FloorUnder(at):F2}; the Shine {(ShineAfterDeathFx ? $"{ShineDelaySeconds:F1} s after his effects are out" : $"in {ShineDelaySeconds:F1} s")}");
    }
    // ---- 339: HIS SWELL -- the down clip's own blow-up stretched and carried on; he bursts at the top of it --------------------------------------
    // (clip339.gd: the down clip's body joint shrinks from 1 to 0.47 over its spiral, to 2.85 s; blows up to about 1.2 by 3.15 s; drops to 0.3 by its end, 3.3 s)
    private const double SwellFromClip = 2.85, SwellToClip = 3.15;
    private const float SwellClipPeak = 1.2f, BodyUnder = 4.4f;                        // the clip's own size of him at SwellToClip; his body's underside under its joint at his own size (m: kbbody314.gd)
    private bool _swellOn; private float _swellK, _swellT, _downBaseSpeed = 1f; private Vector3 _swellP0;
    private bool SwellSet => LastSwell && !IsCopy;
    /// <summary>339, for the drives: whether he is swelling now; how big he is drawn (x his own size) now and at the most; the least his
    /// underside came over the stone through it; how long it lasted (set at his burst); how far into the last hit's tumble it was cut to his
    /// down (under 0: it was not); the down clip's speed now over its own.</summary>
    public bool SwellOn => _swellOn;
    public float SwellNow { get; private set; } = 1f;
    public float SwellPeak { get; private set; }
    public float SwellLowestClear { get; private set; } = 999f;
    public float SwellSeconds { get; private set; } = -1f;
    public float LastTumbleCutAt { get; private set; } = -1f;
    public float DownClipSpeed => _anim != null ? _anim.SpeedScale / Mathf.Max(0.01f, _downBaseSpeed) : 1f;
    /// <summary>The swell's clock, read off the down clip's own place: it begins at SwellFromClip (the clip slowed there, so that its own
    /// blow-up lasts LastSwellSeconds) and is over at SwellToClip -- his burst. True once he has burst.</summary>
    private bool SwellTick(float dt)
    {
        if (!SwellSet || _anim == null || State != Phase.Down || !_anim.IsPlaying() || _anim.CurrentAnimation != BckDown) return false;
        double pos = _anim.CurrentAnimationPosition;
        if (!_swellOn)
        {
            if (pos < SwellFromClip) return false;
            _swellOn = true; _swellT = 0f; _swellK = 0f;
            _anim.SpeedScale = _downBaseSpeed * (float)(SwellToClip - SwellFromClip) / Mathf.Max(0.05f, LastSwellSeconds);
            SetFlash(true);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: his SWELL begins {_deathT:F2} s into his down (the clip at {pos:F2} s, now x{DownClipSpeed:F2}): {LastSwellSeconds:F2} s to x{LastSwellSize:F2} his own size");
            return false;
        }
        _swellT += dt;
        _swellK = Mathf.Clamp((float)((pos - SwellFromClip) / (SwellToClip - SwellFromClip)), 0f, 1f);
        if (pos < SwellToClip && _swellT < Mathf.Max(0.05f, LastSwellSeconds) + 0.3f) return false;
        DownOver();
        return true;
    }
    /// <summary>The swell laid on the pose just applied (the pose's callback): his node scaled about his BODY -- the body stays where the clip
    /// and the sink have it, lifted so that its underside keeps clear of the stone -- and trembling, harder as it fills.</summary>
    private void SwellPlace()
    {
        float e = _swellK * _swellK * (3f - 2f * _swellK);
        float k = Mathf.Lerp(1f, Mathf.Max(1f, LastSwellSize) / SwellClipPeak, e);
        Scale = Vector3.One; GlobalPosition = _swellP0;
        Vector3 body = BodyPoint, arm = body - _swellP0;
        Vector3 cs = _skel != null && _bBody >= 0 ? _skel.GetBoneGlobalPose(_bBody).Basis.Scale : Vector3.One;
        float seen = k * (cs.X + cs.Y + cs.Z) / 3f, under = BodyUnder * k * Mathf.Max(cs.X, Mathf.Max(cs.Y, cs.Z));
        float fy = FloorUnder(body); if (float.IsNaN(fy)) fy = float.IsNaN(_floorAtSpot) ? _introFloorY : _floorAtSpot;
        float lift = float.IsNaN(fy) ? 0f : Mathf.Max(0f, fy + 0.4f + under - body.Y);
        Vector3 jit = new Vector3(MathF.Sin(_swellT * 61f), 0.6f * MathF.Sin(_swellT * 47f + 1.3f), MathF.Sin(_swellT * 53f + 2.1f)) * (Mathf.Max(0f, LastSwellShake) * (0.35f + 0.65f * _swellK));
        Scale = Vector3.One * k; GlobalPosition = _swellP0 + (1f - k) * arm + Vector3.Up * lift + jit;
        SwellNow = seen; if (seen > SwellPeak) SwellPeak = seen;
        if (!float.IsNaN(fy)) { float clear = body.Y + lift - under - fy; if (clear < SwellLowestClear) SwellLowestClear = clear; }
    }
    /// <summary>223: his death still showing -- a flash (the burst's, its afterglow), the shock ring, the burst's puff and star emitters, the down's mist and
    /// twinkle emitters (each freed once its particles are out).</summary>
    public bool DeathFxAlive => AnyFxAlive || _deathFxNodes.Exists(n => n != null && IsInstanceValid(n) && !n.IsQueuedForDeletion());
    /// <summary>223, for the drives: seconds after the burst at which his effects were out (-1 = not yet), the wait the Shine sat out for them.</summary>
    public float DeathFxOutAt => _deathFxOutAt;
    public float DeathFxWaitSeconds => _deathFxWaitT;
    private readonly List<Node> _deathFxNodes = new(); private float _deathFxWaitT, _deathFxOutAt = -1f;
    /// <summary>Gone: the Shine ShineDelaySeconds after the burst (223: after his effects are out, ShineAfterDeathFx -- the cut to the death camera with it);
    /// once it is there and his last flash is out, back to the world's clock.</summary>
    private void GoneTick(float dt)
    {
        DeathCamTick(dt);                                                                                                                  // 221
        if (_shinePending)
        {
            if (ShineAfterDeathFx && DeathFxAlive) { _deathFxWaitT += dt; return; }                                                       // 223: his death plays out first
            if (CrownBusy) { _crownWaitT += dt; if (_crownWaitT < 12f) return; }                                                          // 338: and his crown comes to rest first -- the Shine comes out of it (never held for ever)
            if (_deathFxOutAt < 0f) _deathFxOutAt = _deathFxWaitT;
            _shineT += dt;
            if (_shineT >= ShineDelaySeconds) SpawnShine();
            return;
        }
        _shineT += dt;
        if (!WinSceneOverSent && ShineSpawned && _deathCamPhase == 0 && !(Shine is ShineSprite demo && demo.SmsAppearDemoRunning))                      // 292: the Shine out and settled, the camera the player's
        {
            WinSceneOverSent = true;
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the win's scene is over -- the Shine out, the camera the player's (WinSceneOver)");
            EmitSignal(SignalName.WinSceneOver);
        }
        if (ShineSpawned && !AnyFxAlive && _shineT >= ShineDelaySeconds + 1.5f && !PeaceSkyRunning && _deathCamPhase == 0 && ProcessMode == ProcessModeEnum.Always) ProcessMode = ProcessModeEnum.Inherit;   // the Shine's stars done too (217: and the night's fade; 221: and the camera handed back)
    }
    // 221: the death camera (DeathCamWide) -- its phase (0 off, 1 the pan out, 2 the hold, 3 the glide back), its clock, its node and the camera it took the
    // picture from, the pose it eases from and to (a spot, a yaw and a pitch, a fov), the wide shot's spot and look point
    private int _deathCamPhase;
    private float _deathCamT;
    private Camera3D _deathCam, _deathCamWas;
    private Vector3 _dcFromPos, _dcToPos, _dcWidePos, _dcWideLook, _dcWideBase;
    private float _dcFromYaw, _dcFromPitch, _dcFromFov, _dcToYaw, _dcToPitch, _dcToFov, _dcPushedBack;
    /// <summary>221 / 222: the burst -- the camera CUTS to the wide shot (DeathCamWide; DeathCamPanSeconds over 0: a camera of his own takes the picture where the
    /// gameplay camera stands and eases out, smoothstep, the yaw and the pitch turning on their own with no roll): DeathCamDistance m from the arena's middle along
    /// the gameplay camera's own bearing from it, DeathCamHeight m over the floor, looking at DeathCamLookUp m over the middle, at DeathCamFov. The game's own for
    /// Petey (bosspakkun TNerveBPDie: makeShineAppearWithDemo(.., "ボスシャインカメラ", ..)) is a placed fixed camera it cuts to.</summary>
    private void DeathCamBegin()
    {
        if (!DeathCamWide || IsCopy || _deathCamPhase != 0) return;
        var tree = GetTree(); var from = DeathCamGameplay();
        if (tree == null || from == null) return;
        float fy = FloorUnder(_arenaCentre); if (float.IsNaN(fy)) fy = float.IsNaN(_introFloorY) ? _arenaCentre.Y : _introFloorY;
        var mid = new Vector3(_arenaCentre.X, fy, _arenaCentre.Z);
        Vector3 bearing = from.GlobalPosition - mid; bearing.Y = 0f;
        bearing = bearing.LengthSquared() > 1e-4f ? bearing.Normalized() : Vector3.Back;
        _dcWidePos = mid + bearing * DeathCamDistance + Vector3.Up * DeathCamHeight;
        _dcWideLook = mid + Vector3.Up * DeathCamLookUp;
        _dcWideBase = _dcWidePos;
        _deathCamWas = from;
        _deathCam = new Camera3D
        {
            Name = "SmsDeathWideCam", ProcessMode = ProcessModeEnum.Always, Projection = from.Projection, Near = from.Near, Far = Mathf.Max(from.Far, DeathCamDistance * 3f),
            KeepAspect = from.KeepAspect, CullMask = from.CullMask, Environment = from.Environment, Attributes = from.Attributes, HOffset = from.HOffset, VOffset = from.VOffset
        };
        (tree.CurrentScene ?? tree.Root).AddChild(_deathCam);
        DeathCamFit(fy);
        var t = from.GlobalTransform;
        _dcFromPos = t.Origin; (_dcFromYaw, _dcFromPitch) = DeathCamYawPitch(-t.Basis.Z); _dcFromFov = from.Fov;
        _dcToPos = _dcWidePos; (_dcToYaw, _dcToPitch) = DeathCamYawPitch(_dcWideLook - _dcWidePos); _dcToFov = DeathCamFov;
        _deathCamT = 0f; _deathCamPhase = 1;
        DeathCamPose(DeathCamPanSeconds > 0f ? 0f : 1f);
        _deathCam.MakeCurrent();
        SmsStandardHud.CameraDemoBegin(this);                                                                                                // 222: a camera demo for the console: the counters, the lives and the life meter go
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the DEATH CAMERA {(DeathCamPanSeconds > 0f ? $"pans out over {DeathCamPanSeconds:F2} s" : "CUTS")} -- from {from.Name} at {_dcFromPos} (fov {_dcFromFov:F0}) to {_dcWidePos} looking at {_dcWideLook} (fov {DeathCamFov:F0}; {(_dcPushedBack > 0f ? $"pulled back {_dcPushedBack:F0} m to keep the Shine's flight from {(ShineFromBurst ? ShineFrom : _burstAt)} in frame" : "the Shine's flight in frame")})");
    }
    /// <summary>221: the wide shot pulled back along its line of sight (2 m at a time, at most DeathCamDistance more) until the Shine's whole flight is in frame
    /// with a margin -- its star's centre through ShineSprite.SmsAppear's rise (SmsUpSpeed x SmsMoveUpTicks) and loop (TShine::movingCircle: the straight line to
    /// its spot plus a hump of SmsCircleRateY x the flat distance), the star's top, bottom and sides (1.5 m x ShineScale, a fifth more). His burst comes where the
    /// down clip leaves his body, 12 m and more from where he hovered: one far out at the edge can leave the default frame; most never move it.</summary>
    private void DeathCamFit(float fy)
    {
        _dcPushedBack = 0f;
        if (DeathCamNode == null) return;
        float k = Mathf.Max(0.05f, ShineScale), upm = SmsUnits.UnitsPerMetre;
        Vector3 placedRoot = ShinePlaced(fy, k), lift = Vector3.Up * (ShineCentreOverRoot * k);
        Vector3 fromRoot = ShineFromBurst ? ShineFrom : placedRoot;                                                             // (338: out of his crown, where one is left)
        Vector3 topRoot = fromRoot + Vector3.Up * (ShineSprite.SmsUpSpeed * ShineSprite.SmsMoveUpTicks / upm);
        float flat = new Vector2(placedRoot.X - topRoot.X, placedRoot.Z - topRoot.Z).Length() * upm;                          // in units, as movingCircle has it
        if (flat == 0f) flat = 1000f;
        float yDelta = (placedRoot.Y - topRoot.Y) * upm; if (yDelta > 0f) flat += yDelta;
        float hump = flat * ShineSprite.SmsCircleRateY / upm, half = 0.75f * k * 1.2f;
        var pts = new List<Vector3> { fromRoot + lift, topRoot + lift };
        for (int i = 1; i <= 12; i++) { float t = i / 12f; Vector3 r = topRoot.Lerp(placedRoot, t); r.Y += hump * MathF.Sin(MathF.PI * t); pts.Add(r + lift); }
        Vector3 view = _dcWideLook - _dcWidePos; Vector3 back = -view.Normalized(), right = view.Cross(Vector3.Up).Normalized();
        var (yaw, pitch) = DeathCamYawPitch(view); var basis = Basis.FromEuler(new Vector3(pitch, yaw, 0f));
        var was = _deathCam.GlobalTransform; float wasFov = _deathCam.Fov;
        _deathCam.Fov = DeathCamFov;
        float extra = 0f;
        for (; extra < DeathCamDistance; extra += 2f)
        {
            _deathCam.GlobalTransform = new Transform3D(basis, _dcWidePos + back * extra);
            bool all = true;
            foreach (var c in pts)
                if (!_deathCam.IsPositionInFrustum(c + Vector3.Up * half) || !_deathCam.IsPositionInFrustum(c + Vector3.Down * half) || !_deathCam.IsPositionInFrustum(c + right * half) || !_deathCam.IsPositionInFrustum(c - right * half)) { all = false; break; }
            if (all) break;
        }
        _dcPushedBack = Mathf.Min(extra, DeathCamDistance); _dcWidePos += back * _dcPushedBack;
        _deathCam.GlobalTransform = was; _deathCam.Fov = wasFov;
    }
    /// <summary>221 / 222: a frame of the death camera -- the pan out (none for a cut: the hold at once); the hold (the wide shot fixed while the Shine comes out
    /// where he burst and jumps to the middle; with no demo to wait for -- ShineDemo off, another Shine scene, the Shine gone -- straight on to the release); the
    /// glide back, if one is set, onto the gameplay camera's LIVE pose (the world runs again and it moves), then the picture handed back.</summary>
    private void DeathCamTick(float dt)
    {
        if (_deathCamPhase == 0) return;
        if (DeathCamNode == null) { DeathCamEnd(); return; }
        _deathCamT += dt;
        if (_deathCamPhase == 1)
        {
            float k = DeathCamPanSeconds > 0f ? _deathCamT / DeathCamPanSeconds : 1f;
            DeathCamPose(k);
            if (k >= 1f) { _deathCamPhase = 2; _deathCamT = 0f; }
        }
        else if (_deathCamPhase == 2 && ShineSpawned && !(Shine is ShineSprite s && s.SmsAppearDemoRunning)) DeathCamRelease();
        if (_deathCamPhase == 3)
        {
            var to = DeathCamReturnTo;
            if (to == null) { DeathCamEnd(); return; }
            var t = to.GlobalTransform;
            _dcToPos = t.Origin; (_dcToYaw, _dcToPitch) = DeathCamYawPitch(-t.Basis.Z); _dcToFov = to.Fov;
            float k = DeathCamBackSeconds > 0f ? _deathCamT / DeathCamBackSeconds : 1f;
            DeathCamPose(k);
            if (k >= 1f) { DeathCamEnd(); return; }
        }
        DeathCamKeepView();
    }
    /// <summary>221 / 222: the Shine's demo is over (its SpawnEntranceFinished; or no Shine at all): the camera CUTS back to the gameplay camera -- or, with
    /// DeathCamBackSeconds over 0, the wide shot glides back from where it is onto the gameplay camera's live pose over that long.</summary>
    private void DeathCamRelease()
    {
        if (_deathCamPhase != 1 && _deathCamPhase != 2) return;
        if (DeathCamNode == null || DeathCamReturnTo == null || DeathCamBackSeconds <= 0f) { DeathCamEnd(); return; }
        var t = _deathCam.GlobalTransform;
        _dcFromPos = t.Origin; (_dcFromYaw, _dcFromPitch) = DeathCamYawPitch(-t.Basis.Z); _dcFromFov = _deathCam.Fov;
        _deathCamPhase = 3; _deathCamT = 0f;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the death camera glides back to {_deathCamWas.Name} over {DeathCamBackSeconds:F2} s");
    }
    /// <summary>221: the death camera off -- the picture back to the gameplay camera (when the view is still the wide shot's, or the shake's of it), the wide
    /// camera freed.</summary>
    private void DeathCamEnd()
    {
        var cam = DeathCamNode; var was = DeathCamReturnTo;
        var cur = IsInsideTree() ? GetViewport()?.GetCamera3D() : null; var shake = SmsCameraShake.Current?.Camera;
        if (was != null && was.IsInsideTree() && (cur == null || cur == cam || (shake != null && cur == shake))) was.MakeCurrent();
        cam?.QueueFree();
        _deathCam = null; _deathCamPhase = 0; _deathCamT = 0f;
        SmsStandardHud.CameraDemoEnd(this);                                                                                                  // 222: and the console comes back (endCameraDemo, three frames on)
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the death camera is over -- the picture {(was != null ? $"back with {was.Name}" : "left as it is (no gameplay camera)")}");
    }
    /// <summary>221: the wide shot's pose k of the way (smoothstep) from the from-pose to the to-pose: the spot straight, the yaw the short way round, the pitch,
    /// the fov.</summary>
    private void DeathCamPose(float k)
    {
        if (DeathCamNode == null) return;
        float e = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(k, 0f, 1f));
        var basis = Basis.FromEuler(new Vector3(Mathf.Lerp(_dcFromPitch, _dcToPitch, e), Mathf.LerpAngle(_dcFromYaw, _dcToYaw, e), 0f));   // YXZ: the yaw, then the pitch
        _deathCam.GlobalTransform = new Transform3D(basis, _dcFromPos.Lerp(_dcToPos, e));
        _deathCam.Fov = Mathf.Lerp(_dcFromFov, _dcToFov, e);
    }
    /// <summary>221: a view direction's yaw (about +Y, 0 = looking down -Z) and pitch (up positive).</summary>
    private static (float Yaw, float Pitch) DeathCamYawPitch(Vector3 dir)
    {
        dir = dir.LengthSquared() > 1e-8f ? dir.Normalized() : Vector3.Forward;
        return (MathF.Atan2(-dir.X, -dir.Z), MathF.Asin(Mathf.Clamp(dir.Y, -1f, 1f)));
    }
    /// <summary>221: the camera the picture is taken from and handed back to -- the current one, unless that is the shake's render camera (SmsCameraShake renders
    /// whoever made itself current, shaken: his rumble through the down has it current), then the scene's gameplay camera (the Camera3D in the SunshineCamera rig).</summary>
    private Camera3D DeathCamGameplay()
    {
        var cur = GetViewport()?.GetCamera3D(); var shake = SmsCameraShake.Current?.Camera;
        if (cur != null && cur != shake) return cur;
        var scene = GetTree()?.CurrentScene;
        if (scene != null)
            foreach (var c in scene.FindChildren("*", "Camera3D", true, false).OfType<Camera3D>())
            {
                if (c == shake || !c.IsInsideTree()) continue;
                for (Node p = c.GetParent(); p != null; p = p.GetParent()) if (p is SunshineCamera) return c;
            }
        return cur;
    }
    /// <summary>221: the wide shot keeps the picture through its phases -- taken back when nothing has it, or the gameplay camera, or a shake camera that cannot run
    /// (the Shine's stop-the-world froze it mid-shake); a shake that runs renders the wide shot shaken and hands it back itself.</summary>
    private void DeathCamKeepView()
    {
        var cam = DeathCamNode; if (cam == null || !IsInsideTree()) return;
        var cur = GetViewport()?.GetCamera3D();
        if (cur == cam) return;
        var shake = SmsCameraShake.Current;
        if (cur == null || cur == _deathCamWas || (shake != null && cur == shake.Camera && !shake.CanProcess())) cam.MakeCurrent();
    }
    /// <summary>The SHINE (makeShineAppearWithDemo, "the boss shine"): the ShineScene beside him in the arena, placed at ShineSpawnPoint or ShineOverFloor m over the
    /// floor at the arena's middle with its back to Mario, appearing the game's way from where he burst (ShineFromBurst) with the demo (ShineDemo), its exit set
    /// (ShineExitLevel / ShineExitScene), its save flag this scene + his name.</summary>
    /// <summary>224: the Shine's node instanced and added beside him (its _Ready builds its effects and their materials; ShineScale after it, so the effects grow
    /// with it) -- 100 ms of main thread, so MakeShineAhead does it at the fight's start and SpawnShine only places it.</summary>
    private Node3D MakeShine()
    {
        var scene = ShineScene ?? (ResourceLoader.Exists("res://shine_sprite.tscn") ? GD.Load<PackedScene>("res://shine_sprite.tscn") : null);
        if (scene == null) { GD.PushWarning($"[SMS kingboo] {GetPath()}: no ShineScene and no res://shine_sprite.tscn -- no Shine at the fight's end"); return null; }
        var node = scene.Instantiate<Node3D>();
        Node parent = GetParent() ?? GetTree().CurrentScene;
        parent.AddChild(node);
        float k = Mathf.Max(0.05f, ShineScale);
        if (MathF.Abs(k - 1f) > 1e-3f) node.Scale = node.Scale * k;                                                                       // 217: bigger -- after its _Ready, so its effects (built at the scene's scale) grow with it
        return node;
    }
    private Node3D _shineReady;
    public bool ShineMadeAheadNow => _shineReady != null && IsInstanceValid(_shineReady);
    private void MakeShineAhead()
    {
        if (_shineReady != null || ShineSpawned || _shinePending) return;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var node = MakeShine(); if (node == null) return;
        if (node is ShineSprite s) s.SmsPark(); else node.Visible = false;
        _shineReady = node;
        foreach (string se in new[] { ShineSprite.AppearChimeSe, ShineSprite.HumSe, ShineSprite.GetChimeSe }) SmsActorSound.Stream(se);     // its sounds' streams loaded now too (the first Play loaded them)
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHINE made ahead ({node.Name}, parked hidden, no pickup; its three sounds loaded) in {sw.Elapsed.TotalMilliseconds:F1} ms");
    }
    // ---- 338: HIS CROWN, LEFT BEHIND (SmsCrownDrop) ---------------------------------------------------------------------------------------------
    private MeshInstance3D _crownMeshNode; private int _crownSurface = -1; private SmsCrownDrop _crownDrop; private float _crownWaitT;
    /// <summary>338, for the drives: how long the Shine waited for the crown to come to rest after his own effects were out.</summary>
    public float CrownWaitSeconds => _crownWaitT;
    /// <summary>338, for the drives: the crown he leaves (made ahead at the fight's start, out from his burst); whether it is out, and still
    /// on its way to rest; and where the Shine's ROOT begins -- so that its star's middle comes out of the crown's middle (no crown: where he
    /// burst, as before).</summary>
    public SmsCrownDrop CrownDrop => _crownDrop != null && IsInstanceValid(_crownDrop) && !_crownDrop.IsQueuedForDeletion() ? _crownDrop : null;
    public bool CrownOut => CrownDrop != null && _crownDrop.Out;
    public bool CrownBusy => CrownOut && !_crownDrop.Settled;
    public Vector3 ShineFrom => CrownOut ? _crownDrop.Middle - Vector3.Up * (ShineCentreOverRoot * Mathf.Max(0.05f, ShineScale)) : _burstAt;
    /// <summary>The crown cut from his model and parked under the arena, at the fight's start (its mesh, its material and its pipeline are
    /// made on the load's frame, not on the frame he bursts).</summary>
    private void MakeCrownAhead()
    {
        if (_crownDrop != null || IsCopy || !CrownLeft || Burst) return;
        if (_crownMat == null || _crownMeshNode == null || _crownSurface < 0 || _skel == null || _bCrown < 0) { GD.PushWarning($"[SMS kingboo] {GetPath()}: no crown surface on jnt_crown in his model -- no crown is left at his death"); return; }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var mat = (ShaderMaterial)_crownMat.Duplicate();
        mat.SetShaderParameter("opacity", 1f); mat.SetShaderParameter("crown_c0", _crownRest); mat.SetShaderParameter("crown_glow_k", 0f);
        // (the model's units to metres as he is drawn at his own size: the skeleton's scale in the world, his node's own taken out)
        float scale = _skel.GlobalTransform.Basis.Scale.X / Mathf.Max(1e-6f, GlobalTransform.Basis.Scale.X);
        var floor = SmsArenaFloor.Current;
        uint layer = floor != null && IsInstanceValid(floor) ? floor.CollisionLayer : 1u;
        _crownDrop = SmsCrownDrop.Make(GetParent() ?? GetTree().CurrentScene, _crownMeshNode, _crownSurface, "jnt_crown", scale, mat, layer);
        if (_crownDrop == null) { GD.PushWarning($"[SMS kingboo] {GetPath()}: the crown could not be cut from his model -- no crown is left at his death"); return; }
        if (!_arenaRead) ReadArena();
        _crownDrop.Park(_arenaCentre + Vector3.Down * 150f);
        SmsActorSound.Stream(CrownRingSe);                                                                                                // (its ring's stream loaded now too)
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the CROWN made ahead (cut from {_crownMeshNode.Name}'s surface {_crownSurface}: {_crownDrop.Height:F2} m tall, its base {_crownDrop.BaseRadius:F2} m and its tips {_crownDrop.Widest:F2} m from its axis; x{scale:F5}; solid on layer {layer}) in {sw.Elapsed.TotalMilliseconds:F1} ms");
    }
    /// <summary>His burst: the crown is let go where it sits on his head, to come down on the stone under it -- kept on the stone, CrownFromShine
    /// off the spot the Shine will hang over, and off Mario.</summary>
    private void LeaveCrown()
    {
        if (!CrownLeft || IsCopy || _skel == null || _bCrown < 0) return;
        if (CrownDrop == null) MakeCrownAhead();
        var crown = CrownDrop; if (crown == null || crown.Out) return;
        Transform3D joint = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_bCrown);
        Vector3 start = crown.PlaceFor(joint).Origin, c = _arenaCentre;
        var spot = new Vector2(start.X - c.X, start.Z - c.Z);
        // off the Shine's own spot (the arena's middle, or the placed point) ...
        float fyMid = FloorUnder(c); if (float.IsNaN(fyMid)) fyMid = float.IsNaN(_introFloorY) ? c.Y : _introFloorY;
        Vector3 shineAt = ShinePlaced(fyMid, Mathf.Max(0.05f, ShineScale));
        var fromShine = new Vector2(start.X - shineAt.X, start.Z - shineAt.Z);
        float keep = Mathf.Max(0f, CrownFromShine);
        if (fromShine.Length() < keep)
        {
            var m0 = M(); Vector2 way = fromShine.Length() > 0.05f ? fromShine.Normalized() : m0 != null ? -new Vector2(m0.GlobalPosition.X - shineAt.X, m0.GlobalPosition.Z - shineAt.Z).Normalized() : Vector2.Right;
            if (!way.IsFinite() || way.LengthSquared() < 0.5f) way = Vector2.Right;
            spot = new Vector2(shineAt.X - c.X, shineAt.Z - c.Z) + way * keep;
        }
        // ... on the stone ...
        float lim = Mathf.Max(2f, _stoneRadius - crown.Widest - 1f);
        if (spot.Length() > lim) spot = spot.Normalized() * lim;
        // ... and not on Mario
        var m = M();
        if (m != null)
        {
            var mm = new Vector2(m.GlobalPosition.X - c.X, m.GlobalPosition.Z - c.Z); float clear = crown.Widest + 1.2f;
            if ((spot - mm).Length() < clear)
            {
                Vector2 off = (spot - mm).Length() > 0.05f ? (spot - mm).Normalized() : (spot.Length() > 0.05f ? -spot.Normalized() : Vector2.Right);
                spot = mm + off * clear;
                if (spot.Length() > lim) spot = mm - off * clear;                                                                         // (he stands by the edge: the other side of him)
            }
        }
        var landAt = new Vector3(c.X + spot.X, 0f, c.Z + spot.Y);
        float fy = FloorUnder(landAt); if (float.IsNaN(fy)) fy = fyMid;
        crown.Gravity = CrownGravity; crown.Toss = CrownToss; crown.Bounce = CrownBounce; crown.Bounces = CrownBounces; crown.FirstTiltDeg = CrownTiltDeg; crown.RockSeconds = CrownRockSeconds;
        crown.RingSe = CrownRingSe; crown.RingDb = CrownRingDb; crown.RingPitch = CrownRingPitch; crown.LandShake = CrownLandShake; crown.Solid = CrownSolid; crown.Mario = m;
        crown.Leave(joint, landAt, fy);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: his CROWN is left -- let go at {start} ({start.Y - fy:F1} m over the floor), to come down at ({landAt.X:F1}, {landAt.Z:F1}): {new Vector2(landAt.X - start.X, landAt.Z - start.Z).Length():F1} m aside, {spot.Length():F1} m from the arena's middle (the stone {_stoneRadius:F1}), {new Vector2(landAt.X - shineAt.X, landAt.Z - shineAt.Z).Length():F1} m from the Shine's spot");
    }
    private void SpawnShine()
    {
        _shinePending = false;
        var sw = System.Diagnostics.Stopwatch.StartNew(); double tCam, tInst, tPlace, tAppear;                                          // 224: where the spawn's frame goes
        if (ShineAfterDeathFx) DeathCamBegin();                                                                                            // 223: the cut to the wide shot comes WITH the Shine, his death played out (makeShineAppearWithDemo sets the camera as the Shine appears)
        tCam = sw.Elapsed.TotalMilliseconds;
        bool ahead = _shineReady != null && IsInstanceValid(_shineReady) && !_shineReady.IsQueuedForDeletion();
        var node = ahead ? _shineReady : MakeShine(); _shineReady = null;                                                                 // 224: the one made at the fight's start, else made now
        if (node == null) { DeathCamRelease(); return; }
        tInst = sw.Elapsed.TotalMilliseconds;
        float fy = FloorUnder(_arenaCentre); if (float.IsNaN(fy)) fy = float.IsNaN(_introFloorY) ? _arenaCentre.Y : _introFloorY;
        float k = Mathf.Max(0.05f, ShineScale);
        Vector3 placed = ShinePlaced(fy, k);                                                                                               // 217: the star's centre where the normal one has it
        var m = M(); Vector3 away = m != null ? placed - m.GlobalPosition : Vector3.Forward; away.Y = 0f;
        if (away.LengthSquared() < 1e-4f) away = Vector3.Forward; away = away.Normalized();
        float yaw = Mathf.Atan2(-away.X, -away.Z);                                                                                        // SmsMath.DirFromYaw(yaw) = away: its back to Mario
        if (node is ShineSprite placing) placing.SmsPlaceAt(placed, yaw); else { node.GlobalPosition = placed; node.GlobalRotation = new Vector3(0f, yaw, 0f); }   // 224: the placed spot set outright (a Shine made ahead latched its parking spot on its first frame)
        _shine = node; ShineSpawned = true;
        tPlace = sw.Elapsed.TotalMilliseconds;
        if (node is ShineSprite s)
        {
            if (string.IsNullOrEmpty(s.ShineId)) s.ShineId = $"{GetTree().CurrentScene?.SceneFilePath ?? ""}:{Name}:rematch";              // 118c: the spawned Shine's save flag
            if (ShineExitLevel) { s.ExitLevel = true; if (!string.IsNullOrEmpty(ShineExitScene)) s.ExitScene = ShineExitScene; }
            int ticks = ShineDemoTicks > 0 ? ShineDemoTicks : s.SmsAppearDemoTicks;
            if (ShineCamOffset != Vector3.Zero) s.SmsAppearCamOffset = ShineCamOffset;
            s.SmsAppearLookUp *= k;                                                                                                       // 217: the demo camera on the bigger star's middle
            if (_deathCamPhase != 0) { s.SmsAppearCamera = false; s.SpawnEntranceFinished += DeathCamRelease; }                          // 221: the wide shot watches it; its demo's end sends the camera back
            if (ShineFromBurst) s.SmsAppearFrom(ShineFrom, ticks, ShineDemo); else s.SmsAppear(ticks, ShineDemo);                        // (338: out of his crown, where one is left)
            if (ShineCamFov > 0f && s.SmsAppearCam != null) s.SmsAppearCam.Fov = ShineCamFov;
        }
        tAppear = sw.Elapsed.TotalMilliseconds;
        bool fromCrown = ShineFromBurst && CrownOut;
        Vector3 start = !ShineFromBurst ? placed : fromCrown ? _crownDrop.Middle : _burstAt;                                               // the golden flash and stars where it materialises (338: in the crown)
        if (fromCrown) _crownDrop.GiveShine();                                                                                             // 338: the crown flares as the Shine leaves it, and dies down to a glint
        if (ShineFlashSize > 0f) FlashAt("ShineFlash", start, ShineFlashSize, 0.5f, flat: false, 0.4f, 1.3f, ShineFlashColor);
        StarBurst("ShineStars", start, ShineStars, 0.7f, ShineFlashColor);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHINE -- {node.Name} placed at {placed} (the floor {fy:F2}, Mario {(m != null ? Flat(placed, m.GlobalPosition).ToString("F1") : "?")} m off), appearing from {(!ShineFromBurst ? "its spot" : fromCrown ? $"his CROWN at {_crownDrop.Middle}" : _burstAt.ToString())}, the demo {ShineDemo}");
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHINE's spawn took {sw.Elapsed.TotalMilliseconds:F1} ms on the main thread ({(ahead ? "the Shine made ahead" : "the Shine made now")}) -- the death camera {tCam:F1}, {(ahead ? "taking the made one" : "its instantiate and add (its _Ready: the effects and their materials)")} {tInst - tCam:F1}, the placing {tPlace - tInst:F1}, the appear (its sounds, the stop-the-world, the HUD) {tAppear - tPlace:F1}, the flash and the stars {sw.Elapsed.TotalMilliseconds - tAppear:F1}");
        EmitSignal(SignalName.ShineAppearing, node);
    }
    /// <summary>A continuous emitter of the port's smoke ball (mix-blended) at a point: count alive, their life, a direction and spread, speeds, sizes, colour, alpha,
    /// damping, gravity; the rise's wisps. Freed by the caller.</summary>
    private GpuParticles3D Emitter(string name, int count, double life, Vector3 at, Vector3 dir, float spread, float v0, float v1, float s0, float s1, Color col, float alpha, float damp, float gravity, float radius)
    {
        var scale = new Curve { MinValue = 0f, MaxValue = Mathf.Max(1f, Mathf.Max(s0, s1) * 1.1f) }; scale.AddPoint(new Vector2(0f, s0)); scale.AddPoint(new Vector2(1f, s1));
        var fade = new Gradient { Offsets = new float[] { 0f, 0.2f, 0.7f, 1f }, Colors = new Color[] { new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, alpha), new Color(1f, 1f, 1f, alpha * 0.6f), new Color(1f, 1f, 1f, 0f) } };
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = radius, Direction = dir.Normalized(), Spread = spread, InitialVelocityMin = v0, InitialVelocityMax = v1,
            Gravity = new Vector3(0f, gravity, 0f), DampingMin = damp, DampingMax = damp * 1.6f, ScaleMin = 1f, ScaleMax = 1f, ScaleCurve = new CurveTexture { Curve = scale },
            AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -50f, AngularVelocityMax = 50f, Color = new Color(col.R, col.G, col.B, 1f), ColorRamp = new GradientTexture1D { Gradient = fade }
        };
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Mix, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, AlbedoTexture = FxTex("kemuball3_raw"), DisableReceiveShadows = true };
        var p = new GpuParticles3D { Name = name, TopLevel = true, Amount = count, Lifetime = life, OneShot = false, Emitting = false, LocalCoords = false, FixedFps = 60, Interpolate = true, DrawOrder = GpuParticles3D.DrawOrderEnum.ViewDepth, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = Vector2.One, Material = mat }, VisibilityAabb = new Aabb(new Vector3(-10f, -4f, -10f), new Vector3(20f, 14f, 20f)), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(p); p.GlobalPosition = at; p.Emitting = true;
        return p;
    }
    /// <summary>A one-shot burst of the port's smoke ball (mix-blended): count, from a point, a direction and spread, speeds, sizes, colour, alpha, life, damping, gravity.</summary>
    private GpuParticles3D DiveBurst(string name, int count, Vector3 at, Vector3 dir, float spread, float v0, float v1, float s0, float s1, Color col, float alpha, double life, float damp, float gravity, bool flat = false)
    {
        var scale = new Curve { MinValue = 0f, MaxValue = Mathf.Max(1f, Mathf.Max(s0, s1) * 1.1f) }; scale.AddPoint(new Vector2(0f, s0)); scale.AddPoint(new Vector2(1f, s1));
        var fade = new Gradient { Offsets = new float[] { 0f, 0.1f, 0.65f, 1f }, Colors = new Color[] { new Color(1f, 1f, 1f, alpha), new Color(1f, 1f, 1f, alpha), new Color(1f, 1f, 1f, alpha * 0.55f), new Color(1f, 1f, 1f, 0f) } };
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Sphere, EmissionSphereRadius = flat ? 0.8f : 0.5f,
            Direction = dir.Normalized(), Spread = spread, Flatness = flat ? 1f : 0f, InitialVelocityMin = v0, InitialVelocityMax = v1, Gravity = new Vector3(0f, gravity, 0f), DampingMin = damp, DampingMax = damp * 1.6f,
            ScaleMin = 1f, ScaleMax = 1f, ScaleCurve = new CurveTexture { Curve = scale }, AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -70f, AngularVelocityMax = 70f,
            Color = new Color(col.R, col.G, col.B, 1f), ColorRamp = new GradientTexture1D { Gradient = fade }
        };
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Mix, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, AlbedoTexture = FxTex("kemuball3_raw"), DisableReceiveShadows = true };
        var p = new GpuParticles3D { Name = name, TopLevel = true, Amount = count, Lifetime = life, OneShot = true, Explosiveness = 0.9f, Emitting = false, LocalCoords = false, FixedFps = 60, Interpolate = true, DrawOrder = GpuParticles3D.DrawOrderEnum.ViewDepth, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = Vector2.One, Material = mat }, VisibilityAabb = new Aabb(new Vector3(-14f, -4f, -14f), new Vector3(28f, 14f, 28f)), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(p); p.GlobalPosition = at;
        p.Finished += p.QueueFree; p.Emitting = true;
        return p;
    }
    private static Texture2D FxTex(string name) { string p = $"res://assets/Sms/Fx/tex/{name}.png"; return ResourceLoader.Exists(p) ? GD.Load<Texture2D>(p) : null; }

    /// <summary>174: the quiet spawn's appear clip ended before the rise did -- the wait begins once he is up.</summary>
    private void QuietReadyWhenUp()
    {
        if (State != Phase.Appear) return;
        if (_spawnRise) { GetTree().CreateTimer(0.05f).Timeout += QuietReadyWhenUp; return; }
        Position = _home;
        EnterWait(FirstAttackDelay);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: up at his spot -- waits, the fight may start (the first move in {FirstAttackDelay:F1} s)");
        UltimateTestSetup(); EmitSignal(SignalName.ReadyForFight);
    }

    /// <summary>162: his hover height over the floor from where he was put, the arena's middle and radius from its floor (SmsArenaFloor), for the spots.</summary>
    private void ReadArena()
    {
        float fy = FloorUnder(GlobalPosition);
        _hoverOverFloor = float.IsNaN(fy) ? 4f : Mathf.Max(0.5f, GlobalPosition.Y - fy);
        _arenaCentre = GlobalPosition; _arenaRadius = 12f; _stoneRadius = 12f;
        var floor = GetTree().CurrentScene?.FindChildren("*", "StaticBody3D", true, false).OfType<SmsArenaFloor>().FirstOrDefault();
        if (floor != null && floor.Radius > 1f) { _arenaCentre = floor.Centre; _arenaRadius = floor.Radius; _stoneRadius = floor.StoneRadius > 1f ? floor.StoneRadius : floor.Radius; }   // 229: the stone's own edge for the volley's wall
        _arenaRead = true;
    }
    /// <summary>The ground under a point (a ray from 100 m over it, 400 m down, Mario left out): its world y, or NaN.</summary>
    private float FloorUnder(Vector3 p)
    {
        var space = GetWorld3D()?.DirectSpaceState; if (space == null) return float.NaN;
        var q = PhysicsRayQueryParameters3D.Create(p + Vector3.Up * 100f, p + Vector3.Down * 300f);
        q.CollideWithAreas = false; q.CollideWithBodies = true;
        var m = M(); if (m != null) q.Exclude = new Godot.Collections.Array<Rid> { m.GetRid() };
        var hit = space.IntersectRay(q);
        return hit.Count > 0 ? hit["position"].AsVector3().Y : float.NaN;
    }
    private Mario M()
    {
        if (_mario == null || !IsInstanceValid(_mario)) _mario = GetTree().GetFirstNodeInGroup("player") as Mario;
        return _mario;
    }
    private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.X - b.X, a.Z - b.Z).Length();

    /// <summary>A clip from its top at the bck's own rate. 198 (Jaysonn: "a setting for King Boo's animations to blend together a little better?"): the new clip
    /// CROSS-FADES from the pose he is in over ClipBlendSeconds (AnimationPlayer's custom blend: the old pose fades out as the new clip plays from its first frame) --
    /// the game cuts between bcks hard; 0 = that cut. The first clip of all, and any clip starting while he is unseen, cuts (nothing to blend from).</summary>
    private void PlayClip(string name, bool cut = false)
    {
        if (name != BckAppear) _risePathOn = false;                                         // 296: the rise's path is the appear clip's
        if (_anim == null || !_anim.HasAnimation(name)) { if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: no clip {name}"); CallDeferred(nameof(OnClipEnd), new StringName(name)); return; }
        var clip = _anim.GetAnimation(name);
        var (frames, loop) = Clips.TryGetValue(name, out var c) ? c : name.StartsWith(OwnLibrary + "/") ? (Mathf.Max(1, Mathf.RoundToInt((float)clip.Length * 60f)), false) : (60, false);   // 299: a clip of the rematch's own plays as made (its seconds are its seconds)
        clip.LoopMode = loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
        float rate = clip.Length > 0f ? frames / (float)clip.Length : 60f;
        bool seen = _model != null && _model.Visible && _opacityShown > 0.02f;
        double blend = !cut && ClipBlendSeconds > 0f && _clipsPlayed > 0 && seen ? ClipBlendSeconds : -1.0;   // 296: cut = a rise's appear clip (he is under the floor, whatever the model's flag says)
        if (blend > 0.0) { _anim.Play(name, blend); ClipBlends++; }
        else { _anim.Play(name); _anim.Seek(0f, true); }
        _clipsPlayed++;
        _anim.SpeedScale = 60f / rate;
    }
    private int _clipsPlayed;
    /// <summary>198, for the drives: how many clip starts cross-faded, of how many starts.</summary>
    public int ClipBlends { get; private set; }
    public int ClipStarts => _clipsPlayed;
    /// <summary>The bck frame the clip named is at now (a big number when it is not the one playing).</summary>
    private float ClipFrameNow(string name)
    {
        if (_anim == null || !_anim.IsPlaying()) return 9999f;
        string cur = _anim.CurrentAnimation;
        if (string.IsNullOrEmpty(cur) || cur != name) return 9999f;
        var clip = _anim.GetAnimation(cur);
        int frames = Clips.TryGetValue(cur, out var c) ? c.frames : 60;
        return clip.Length > 0f ? (float)(_anim.CurrentAnimationPosition / clip.Length) * frames : 9999f;
    }

    /// <summary>The last hit's tumble is over (339: or cut short, LastHurtSeconds): his DOWN -- the down clip (339: its spiral LastDownSpeed x
    /// as fast), its sound, the fakes told when to pop (or dismissed with a laugh), his death's effects.</summary>
    private void BeginDown()
    {
        var swDown = System.Diagnostics.Stopwatch.StartNew(); double tClip, tSe, tCopies;                                   // 226: where the down's frame goes (it ran 58-68 ms)
        State = Phase.Down; PlayClip(BckDown);
        _downBaseSpeed = _anim != null ? (float)_anim.SpeedScale : 1f;
        if (_anim != null && !IsCopy && LastDownSpeed > 0.01f) _anim.SpeedScale = _downBaseSpeed * LastDownSpeed;            // 339: the spiral quicker
        tClip = swDown.Elapsed.TotalMilliseconds;
        if (_sound != null && !string.IsNullOrEmpty(DownSe)) _sound.Play(DownSe);
        tSe = swDown.Elapsed.TotalMilliseconds;
        int popNth = 0;
        foreach (var c in _copies.ToArray())
        {
            if (c == null || !IsInstanceValid(c) || c.State == Phase.Gone) continue;
            if (!CopiesPanic) { c.DismissCopy(); continue; }                                                                 // 177: his copies go with him -- a laugh, a fade
            // 338: in their panic since his last hit, they POP one after the other through his down (339: one told at the hit keeps its time)
            if (c.State != Phase.Panic) c.BeginPanic(1f);
            if (LastPopFirst < 0f || (c.PopsIn < 0f && !c.PopSwelling)) c.PopIn(Mathf.Max(0.05f, CopyPopFirst) + popNth * Mathf.Max(0.1f, CopyPopGap));
            popNth++;
        }
        tCopies = swDown.Elapsed.TotalMilliseconds;
        DeathBegin();                                                                                                        // 183: the mist, the stars, the blink, the glow and the crown through the tumble
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: DOWN ({_deathLen:F2} s of the down clip{(SwellSet ? " and his swell" : "")}, then the burst; the clip x{(_anim != null ? _anim.SpeedScale / Mathf.Max(0.01f, _downBaseSpeed) : 1f):F2}{(LastTumbleCutAt >= 0f ? $"; his tumble cut {LastTumbleCutAt:F2} s in" : "")})");
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the DOWN's entry took {swDown.Elapsed.TotalMilliseconds:F1} ms on the main thread -- the down clip {tClip:F1}, its sound {tSe - tClip:F1}, the copies dismissed {tCopies - tSe:F1}, DeathBegin (the music fade, the mist, the stars) {swDown.Elapsed.TotalMilliseconds - tCopies:F1}");
    }
    /// <summary>His down is over (the clip's end; 339: the top of his swell): he BURSTS and is gone; the Shine follows.</summary>
    private void DownOver()
    {
        DeathBurst();
        State = Phase.Gone;
        if (_model != null) _model.Visible = false;
        PlaceFx();
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: gone -- defeated; the Shine in {ShineDelaySeconds:F1} s");
        EmitSignal(SignalName.Defeated);
    }
    private void OnClipEnd(StringName name)
    {
        string n = name;
        if (n == BckAppear) _risePathOn = false;                                            // 296: the appear clip is over -- the rise's path with it (the node rests at the hover)
        if (State == Phase.Appear && n == BckAppear)
        {
            if (_spawnQuiet)                                                                       // 174: the intro had the laugh -- the wait (the rise finishes under it)
            {
                _spawnQuiet = false; if (_spawnRise && _introT < (_riseClipStarted ? _riseLen : SpawnRiseSeconds)) { PlayClip(BckWait); CallDeferred(nameof(QuietReadyWhenUp)); return; }
                _spawnRise = false; Position = _home;
                EnterWait(FirstAttackDelay);
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: up at his spot -- waits, the fight may start (the first move in {FirstAttackDelay:F1} s)");
                UltimateTestSetup(); EmitSignal(SignalName.ReadyForFight);
                return;
            }
            State = Phase.Laugh; _laughSounded = false;
            PlayClip(BckLaugh);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the laugh");
            EmitSignal(SignalName.Laughed);
        }
        else if (State == Phase.IntroLaugh && n == BckLaugh) { PlayClip(_introT + 1.5f <= IntroLaughLength ? BckLaugh : BckWait); }   // 174: the laugh loops while the intro laughs
        else if (State == Phase.Split && n == BckLaugh) PlayClip(BckWait);                                                                // 214 (Jaysonn: "he kinda pauses mid air"): a laugh over in the split's line -- back to the wait clip, never frozen in its last pose (run split214b: the real one held it 0.75 s, a copy 0.15 s, till the cut)
        else if (State == Phase.Mock && n == BckLaugh) PlayClip(BckWait);                                                                 // 191: a long mock outlasts the laugh clip
        else if (State == Phase.Ultimate && n == BckLaugh) PlayClip(BckWait);                                                             // 313: a laugh over in the ultimate -- the wait clip, never frozen in the laugh's last pose
        else if (State == Phase.Laugh && n == BckLaugh && !_revealing)
        {
            EnterWait(FirstAttackDelay);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: waits -- the fight may start (the first move in {FirstAttackDelay:F1} s)");
            UltimateTestSetup(); EmitSignal(SignalName.ReadyForFight);
        }
        else if (State == Phase.Hurt && (n == BckHit || n == HurtClip))
        {
            SetFlash(false); Rotation = new Vector3(0f, _yaw, 0f);
            if (Hp > 0 || IsCopy)
            {
                if (IsCopy && UltimateNow != null && UltimateNow.Running) { State = Phase.Ultimate; PlayClip(BckWait); UltimateNow.Rejoin(this); return; }   // 313: a fake hit in the ultimate (CopyMock off: it tumbled) goes back in
                bool splitNow = _copyPending;                                                                       // (319: a fake made in this very frame, with no cutscene, is not swept into a showcase special out of this tumble: that begins as his next move)
                if (_copyPending)                                                                                   // 177: the split
                {
                    _copyPending = false;
                    if (SplitCutscene && !IsCopy && BeginSplitCutscene()) return;                                       // 188: the split's cutscene -- the line of him, the laugh, the card; the fight resumes after
                    SpawnCopy();
                }
                if (UltimateReady && (Hp <= UltimateForceAtHp || (ShowcaseFight && !splitNow)) && BeginUltimate()) return;                            // 313: down to the hit points the ultimate is forced at and it has not been seen: it begins straight out of this tumble
                if (DuoReady && (Hp <= DuoForceAtHp || (ShowcaseFight && !splitNow)) && BeginUltimate(duo: true)) return;   // (319: in the showcase the hit's special begins straight out of its tumble, as the forced one does)                             // 317: the same for phase 2's duo
                if (SoloReady && SoloDue && BeginUltimate(solo: true)) return;                                         // 331: phase 1's Boo Snake, straight out of the tumble of the hit that leaves him SoloAtHp
                if (TeleportAfterHit)                                                                               // 178: the "reset" -- away to another spot, a full gap there
                {
                    _afterHit = true; _moveIsLick = false; _moveIsRing = false; State = Phase.Vanish; _fadeT = 0f; MovesMade++;
                    if (!string.IsNullOrEmpty(TeleportClip)) PlayClip(TeleportClip);
                    if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the hurt is over{(IsCopy ? "" : $", {Hp} hit point(s) left")} -- vanishes to another spot");
                }
                else { EnterWait(NextGap()); if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait, {Hp} hit point(s) left, the next move in {_gapT:F1} s"); }
            }
            else BeginDown();                                                                                                        // (339: its own method -- the last hit's tumble may be cut to it)
        }
        else if (State == Phase.Down && n == BckDown) DownOver();                                                                    // 183: he bursts where the tumble ended; the Shine follows
        else if (State == Phase.Panic) { if (n == PanicClipNow) PlayClip(PanicClipNow); }                                             // 338: a panic clip that does not loop by itself is begun again
        else if (_revealing && n == BckLaugh) { State = Phase.Vanish; _fadeT = 0f; if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe); }   // 177: the found-out copy's laugh is over: it fades (181: a poof at the end of the fade)
        else if (State == Phase.Lick && n == LickClip) _lickClipEnded = true;
        else if (State == Phase.Smash && n == SmashClip) { if (_smashLaunchedCount < SmashCount) PlayClip(SmashClip); else _smashClipEnded = true; }
        else if (State == Phase.Lightning && n == LightningClip) { if (!_lightningDone) PlayClip(LightningClip); }
        else if (State == Phase.Breath && n == BreathClip) { _breathClipHeld = false; PlayClip(BckWait); }
        else if (State == Phase.Fireballs && n == FireballClip) { _fireClipHeld = false; PlayClip(BckWait); }
        else if (State == Phase.Volley && n == VolleyClip) { _volleyClipHeld = false; PlayClip(BckWait); }   // 200
        else if (State == Phase.Circle && n == CircleClipNow) { if (!_circleLaunched) PlayClip(CircleClipNow); else PlayClip(BckWait); }   // 201: the laugh through the tell, the wait after
        else if (State == Phase.Ambush && n == BckAppear && _ambushStage == 3) PlayClip(BckWait);                                              // 201: up out of the floor
        else if (State == Phase.Wind && n == WindClip) { if (!_windLaunched) PlayClip(WindClip); else PlayClip(BckWait); }
        else if (n == _ownName && _ownName.Length > 0 && n != SwingClipName) PlayClip(BckWait);                                              // 300: an attack's own clip ran to its end before the attack's watch was over: the wait
        else if (State == Phase.SlotThrow && n == SwingClipName) PlayClip(BckWait);                                                          // 299: the swing's clip over before the watch is
    }

    private void EnterWait(float gap)
    {
        State = Phase.Wait; _hoverT = 0f; Position = _home; _gapT = gap; LastGap = gap;
        PlayClip(BckWait);
    }
    /// <summary>The gap before the next move: GapAtStart with every hit point, GapAtLastHit at his last one, give or take GapJitter (a copy: CopyGapScale times it).</summary>
    private float NextGap()
    {
        float k = HitPoints > 1 ? Mathf.Clamp((IsCopy && Original != null ? Original.HitsTaken : HitsTaken) / (float)(HitPoints - 1), 0f, 1f) : 1f;
        float g = Mathf.Lerp(GapAtStart, GapAtLastHit, k) + ((float)_rng.NextDouble() * 2f - 1f) * GapJitter;
        return Mathf.Max(0.3f, g) * (IsCopy ? Mathf.Max(0.2f, CopyGapScale) : 1f);
    }

    // ---- 177: the copies ----------------------------------------------------------------------------------------------------------------------
    /// <summary>A copy of him splits off: the flash on him, and a duplicate of this node (the scene's knobs with it) fading in at a far spot, laughing. The
    /// copy is this class with IsCopy: hits without damage (178), far spots, long gaps, the throws alone, the tell (ApplyTell).</summary>
    private void SpawnCopy()
    {
        if (IsCopy || GetParent() == null) return;
        var copy = Duplicate((int)(DuplicateFlags.Scripts | DuplicateFlags.Groups | DuplicateFlags.UseInstantiation)) as SmsKingBooRematch;
        if (copy == null) { GD.PushWarning($"[SMS kingboo] {Name}: the copy could not be made"); return; }
        CopiesMade++;
        copy.Name = $"{Name}Copy{CopiesMade}"; copy.IsCopy = true; copy.Original = this;
        GetParent().AddChild(copy);
        copy.GlobalTransform = GlobalTransform;
        copy.BeginAsCopy(_hoverOverFloor, _opacitySolid);
        _copies.Add(copy);
        SetFlash(true); _splitFlashT = 0.25f;
        if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: a COPY splits off ({copy.Name}; {CopiesAlive} out, {CopiesMade} made) after hit {HitsTaken}");
        EmitSignal(SignalName.CopyMade, copy);
    }
    private float _splitFlashT;
    /// <summary>177: a copy throws at CopySpeedScale of his speed (the lava balls' pops and roll, the breath's sweep and stream); the real one at 1.</summary>
    private float ThrowSpeedScale => IsCopy ? Mathf.Clamp(CopySpeedScale, 0.2f, 2f) : 1f;
    /// <summary>The copy's start (on the duplicate, after it is in the tree): his hover and solidity, then it teleports in at a far spot like one of his moves.</summary>
    private void BeginAsCopy(float hoverOverFloor, float opacity)
    {
        Hp = 1; HitsTaken = 0;
        ReadArena(); _hoverOverFloor = hoverOverFloor; _opacitySolid = opacity; _home = Position;
        if (_model != null) _model.Visible = true;
        if (_tongue != null) { _tongue.Stretch = TongueStretch; _tongue.OuterStretch = 1f; _tongue.On = TongueStretch > 1.001f; }
        ApplyTell();                                                                                        // 178: the crown's colour / the fangs
        SetCrownGlow(_crownGlowColor, 0f);
        ArriveAt(RandomSpot());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the copy arrives at {_dest} ({(M() != null ? Flat(_dest, M().GlobalPosition).ToString("F1") : "?")} m from Mario); the tell {CopyTell}");
    }
    // ---- 188: THE SPLIT'S CUTSCENE -- the hooks the cutscene node drives ----------------------------------------------------------------------------------
    /// <summary>188, for the drives: the cutscene running now (the real one's).</summary>
    public SmsSplitCutscene SplitNow => _split != null && IsInstanceValid(_split) ? _split : null;
    public int SplitsShown { get; private set; }
    private SmsSplitCutscene _split;
    /// <summary>The hurt that earns a copy is over: the cutscene node made and begun (it makes the copy itself). False = no cutscene (no Mario / no parent): 177's split.</summary>
    private bool BeginSplitCutscene()
    {
        var m = M(); if (m == null || GetParent() == null) return false;
        if (_split != null && IsInstanceValid(_split)) return false;
        var cs = new SmsSplitCutscene { Name = $"SplitCutscene{SplitsShown + 1}", DebugPrint = DebugPrint };
        (GetTree().CurrentScene ?? GetParent()).AddChild(cs);
        _split = cs; SplitsShown++;
        cs.Begin(this, m);
        if (FinalSky && SplitsShown == FinalSkyAtSplit) BeginFinalSky();                                                                       // 208b: the final phase's sky
        return true;
    }
    // ---- 208b: THE FINAL PHASE's SKY ------------------------------------------------------------------------------------------------------------------------------
    /// <summary>208b, for the drives: how far the sky has gone over to the final-boss sky (0 = the boss-arena sky, 1 = all the way), whether the fade has begun.</summary>
    public float FinalSkyBlend { get; private set; }
    public bool FinalSkyBegun { get; private set; }
    public bool FinalSkyMaterialFound => SkyMaterial() != null;
    private ShaderMaterial _skyMat; private bool _skyLooked; private float _finalSkyT = -1f;
    private ShaderMaterial SkyMaterial()
    {
        if (_skyLooked) return _skyMat;
        _skyLooked = true;
        var we = GetTree()?.CurrentScene?.FindChildren("*", "WorldEnvironment", true, false).OfType<WorldEnvironment>().FirstOrDefault();
        _skyMat = we?.Environment?.Sky?.SkyMaterial as ShaderMaterial;
        return _skyMat;
    }
    /// <summary>The sky's blend set on the shared material (it is a resource: the real one puts it back to 0 when he arrives and when he leaves).</summary>
    private void SetFinalSky(float k)
    {
        FinalSkyBlend = k;
        var mat = SkyMaterial(); if (mat != null) mat.SetShaderParameter("final_blend", k);
    }
    private void BeginFinalSky() { if (FinalSkyBegun) return; FinalSkyBegun = true; _finalSkyT = 0f; FinalSkyTick(0f); if (DebugPrint) GD.Print($"[SMS rematch] the FINAL PHASE's sky begins (split {SplitsShown}, over {FinalSkyBlendSeconds:F1} s; material {(SkyMaterial() != null ? "found" : "NOT FOUND")})"); }
    /// <summary>Ticked by the real one's _Process and, while the world is frozen for the cutscene, by the cutscene node.</summary>
    public void FinalSkyTick(float dt)
    {
        if (_finalSkyT < 0f) return;
        _finalSkyT += dt;
        float k = FinalSkyBlendSeconds <= 0.01f ? 1f : Mathf.Clamp(_finalSkyT / FinalSkyBlendSeconds, 0f, 1f);
        SetFinalSky(k * k * (3f - 2f * k));
        if (k >= 1f) _finalSkyT = -1f;
    }
    /// <summary>For the drives / a restart: the sky back to the boss-arena sky at once.</summary>
    public void ResetFinalSky() { _finalSkyT = -1f; FinalSkyBegun = false; SetFinalSky(0f); _peaceSkyT = -1f; PeaceSkyBegun = false; SetPeaceSky(0f); }   // 217: and the night's
    // ---- 217: the peaceful night after the defeat (PeaceSky)
    public float PeaceSkyBlend { get; private set; }
    public bool PeaceSkyBegun { get; private set; }
    public bool PeaceSkyRunning => _peaceSkyT >= 0f && _peaceSkyT < PeaceSkySeconds;
    private float _peaceSkyT = -1f;
    /// <summary>217: the Shine scene's star centre over its root at its own scale (SmsStarLocal (0, 200, 0) x 0.006 = 1.2 m) -- a bigger Shine is lowered by
    /// this x (ShineScale - 1) so its centre stays at the normal one's height.</summary>
    private const float ShineCentreOverRoot = 1.2f;
    /// <summary>The Shine's placed root: ShineSpawnPoint, else ShineOverFloor over the floor fy at the arena's middle, lowered ShineCentreOverRoot x (k - 1) for its
    /// size k (217: the star's centre where the normal one has it). 221: SpawnShine places it there; the death camera frames its flight to there.</summary>
    private Vector3 ShinePlaced(float fy, float k) => ShineSpawnPoint != null ? ShineSpawnPoint.GlobalPosition : new Vector3(_arenaCentre.X, fy + ShineOverFloor - ShineCentreOverRoot * (k - 1f), _arenaCentre.Z);
    private void SetPeaceSky(float k)
    {
        PeaceSkyBlend = k;
        var mat = SkyMaterial(); if (mat != null) mat.SetShaderParameter("peace_blend", k);
    }
    private void BeginPeaceSky()
    {
        if (!PeaceSky || PeaceSkyBegun || IsCopy) return;
        PeaceSkyBegun = true; _peaceSkyT = 0f; PeaceSkyTick(0f);
        if (DebugPrint) GD.Print($"[SMS rematch] the PEACEFUL night begins (over {PeaceSkySeconds:F1} s; the sky material {(SkyMaterial() != null ? "found" : "NOT FOUND")})");
    }
    public void PeaceSkyTick(float dt)
    {
        if (_peaceSkyT < 0f) return;
        _peaceSkyT += dt;
        float k = PeaceSkySeconds <= 0.01f ? 1f : Mathf.Clamp(_peaceSkyT / PeaceSkySeconds, 0f, 1f);
        SetPeaceSky(k * k * (3f - 2f * k));
    }
    /// <summary>Into the Split phase: every move called off, the flash off, upright; the node waits for the cutscene's calls.</summary>
    public void SplitBegin()
    {
        AbortLick(); AbortSmash(); AbortLightning(); AbortBreath(); AbortFireballs(); AbortWind(); AbortVolley(); AbortAmbush(); AbortCircle();
        SetFlash(false); _splitFlashT = 0f; Rotation = new Vector3(0f, _yaw, 0f);
        State = Phase.Split; _gapT = 0f;
        PlayClip(BckWait);
    }
    /// <summary>Gone in a poof where he is (181's teleport-out effects), unseen.</summary>
    public void SplitHide()
    {
        if (_opacityShown > 0.02f && _model != null && _model.Visible) TeleportOutFx();
        SetOpacity(0f);
        if (_model != null) _model.Visible = false;                                                         // the ghost shader draws BLACK at opacity 0 (run bo: a black silhouette with a crown)
    }
    /// <summary>Put at his place in the line, facing Mario, the arrival's flash and poof there (teleportFx; 194: off -- the cutscene's gather draws its own); shown by SplitFade.</summary>
    public void SplitShowAt(Vector3 dest, bool teleportFx = true)
    {
        Position = dest; _home = dest; _dest = dest; LastSpot = dest;
        FaceNow();
        PlayClip(BckWait);
        if (teleportFx) TeleportInFx();
        if (_sound != null && !string.IsNullOrEmpty(ArriveSe)) _sound.Play(ArriveSe);
    }
    /// <summary>194: the mist GATHERING into one of him coming into the line at `at` (the hover point): puffs from a shell SplitGatherRadius out drawn into his middle
    /// over SplitFadeSeconds, the ring of cold light racing out over the stone under him, the glow there. The cutscene fades the body in over the same time.</summary>
    public void SplitGather(Vector3 at)
    {
        float floorY = FloorUnder(at); if (float.IsNaN(floorY)) floorY = at.Y - _hoverOverFloor;
        Vector3 body = at + Vector3.Up * SplitBodyCentreLift, floor = new Vector3(at.X, floorY, at.Z);
        float seconds = Mathf.Max(0.2f, SplitFadeSeconds);
        if (SplitGatherPuffs > 0) GatherBurst("SplitGather", SplitGatherPuffs, body, SplitGatherRadius, seconds, SplitMistColor);
        if (SplitGatherStars > 0) GatherStars("SplitGatherStars", SplitGatherStars, body, SplitGatherRadius * 1.1f, seconds);
        if (SplitRing && SplitRingRadius > 1f) SmsSmashFx.Ring(this, floor, 1.5f, SplitRingRadius, Mathf.Max(0.2f, SplitRingSeconds), new Color(SplitMistColor.R, SplitMistColor.G, SplitMistColor.B, 0.9f));
        FlashAt("SplitGlow", floor, 14f, seconds + 0.3f, flat: true, 0.4f, 1f, SplitMistColor);
        SplitGathers++;
    }
    /// <summary>194: the POP as he turns solid -- the mist boiling back out of him (SplitMist) and a flash at his middle.</summary>
    public void SplitPop(Vector3 at)
    {
        SplitMist(at);
        FlashAt("SplitPop", at + Vector3.Up * SplitBodyCentreLift, 10f, 0.3f, flat: false, 0.6f, 1.5f, SplitMistColor);
        SplitPops++;
    }
    /// <summary>194 (Jaysonn: "the white puffs are going in at the top of King Boo, needs to be his centre"): his body's CENTRE over the node, read off the WAIT pose as he
    /// waits (the body joint over the node, plus the hit cylinder's middle over the joint: (HitAbove - HitBelow) / 2) -- the gather, the pop and the boil are centred there.
    /// Before it is read (never waited yet) the knob SplitBodyLiftGuess stands in; 188-194a put them a fixed 3 m over the node, the top of him.</summary>
    [Export(PropertyHint.Range, "-3,10,0.1")] public float SplitBodyLiftGuess = 0f;   // measured (drive dc): the joint sits 0.14 m UNDER the node in the wait, the body -2.6..+4.4 about it
    public float WaitBodyLift { get; private set; } = float.NaN;
    public float SplitBodyCentreLift => (float.IsNaN(WaitBodyLift) ? SplitBodyLiftGuess : WaitBodyLift) + (HitAbove - HitBelow) * 0.5f;
    /// <summary>194, for the drives: the gathers and the pops this node has drawn.</summary>
    public int SplitGathers { get; private set; }
    public int SplitPops { get; private set; }
    /// <summary>194: his twinkle stars drawn INWARD with the mist -- born on a shell `radius` out, streaming to `centre` over `seconds`: the sparkle of him gathering.</summary>
    private void GatherStars(string name, int count, Vector3 centre, float radius, float seconds)
    {
        if (count <= 0 || _chika == null || _chika.ProcessMaterial is not ParticleProcessMaterial chikaMat) return;
        var p = (GpuParticles3D)_chika.Duplicate();
        p.Name = name; p.TopLevel = true; p.Visible = true; p.Amount = count; p.Lifetime = seconds; p.OneShot = true; p.Explosiveness = 0.5f; p.Emitting = false; p.LocalCoords = false;
        var pm = (ParticleProcessMaterial)chikaMat.Duplicate();
        pm.EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.SphereSurface; pm.EmissionSphereRadius = Mathf.Max(1f, radius);
        pm.Direction = Vector3.Up; pm.Spread = 0f; pm.InitialVelocityMin = 0f; pm.InitialVelocityMax = 0f; pm.Gravity = Vector3.Zero;
        pm.RadialVelocityMin = -radius / seconds * 1.3f; pm.RadialVelocityMax = -radius / seconds * 0.8f;
        pm.ScaleMin = 1.4f; pm.ScaleMax = 2.6f;
        pm.Color = new Color(SplitMistColor.R, SplitMistColor.G, SplitMistColor.B, 1f);
        p.ProcessMaterial = pm; p.VisibilityAabb = new Aabb(new Vector3(-24f, -12f, -24f), new Vector3(48f, 30f, 48f));
        AddChild(p); p.GlobalPosition = centre; p.Finished += p.QueueFree; p.Emitting = true;
    }
    /// <summary>194: a one-shot of the smoke ball drawn INWARD -- `count` puffs born on a shell `radius` out from `centre`, flying to it over `seconds` (the radial
    /// velocity, negative), shrinking and fading as they arrive: the mist gathering into a body.</summary>
    private void GatherBurst(string name, int count, Vector3 centre, float radius, float seconds, Color col)
    {
        var scale = new Curve { MinValue = 0f, MaxValue = 6f }; scale.AddPoint(new Vector2(0f, 4.5f)); scale.AddPoint(new Vector2(1f, 1.4f));                  // big soft puffs overlapping (v194-2's 2.4 -> 0.7 read as a swarm of beads), shrinking as they close in
        var fade = new Gradient { Offsets = new float[] { 0f, 0.15f, 0.75f, 1f }, Colors = new Color[] { new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.55f), new Color(1f, 1f, 1f, 0.55f), new Color(1f, 1f, 1f, 0f) } };
        var pm = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.SphereSurface, EmissionSphereRadius = Mathf.Max(1f, radius),
            Direction = Vector3.Up, Spread = 0f, InitialVelocityMin = 0f, InitialVelocityMax = 0f, Gravity = Vector3.Zero,
            RadialVelocityMin = -radius / seconds * 1.15f, RadialVelocityMax = -radius / seconds * 0.7f,                                       // inward: the shell to the middle in about `seconds` -- the speeds spread, so it is a stream, not one clean shell (v194-1 read as rings of beads)
            ScaleMin = 0.6f, ScaleMax = 1.3f, ScaleCurve = new CurveTexture { Curve = scale }, AngleMin = -180f, AngleMax = 180f, AngularVelocityMin = -90f, AngularVelocityMax = 90f,
            Color = new Color(col.R, col.G, col.B, 1f), ColorRamp = new GradientTexture1D { Gradient = fade }
        };
        var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, BlendMode = BaseMaterial3D.BlendModeEnum.Mix, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles, AlbedoTexture = FxTex("kemuball3_raw"), DisableReceiveShadows = true };
        var p = new GpuParticles3D { Name = name, TopLevel = true, Amount = count, Lifetime = seconds, OneShot = true, Explosiveness = 0.6f, Emitting = false, LocalCoords = false, FixedFps = 60, Interpolate = true, DrawOrder = GpuParticles3D.DrawOrderEnum.ViewDepth, ProcessMaterial = pm, DrawPass1 = new QuadMesh { Size = Vector2.One, Material = mat }, VisibilityAabb = new Aabb(new Vector3(-24f, -12f, -24f), new Vector3(48f, 30f, 48f)), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(p); p.GlobalPosition = centre;
        p.Finished += p.QueueFree; p.Emitting = true;
    }
    /// <summary>His opacity through the arrival: 0..1 of his solid -- the crown with the body (SetCrownGlow leaves the crown solid), the model hidden at 0.</summary>
    public void SplitFade(float k)
    {
        k = Mathf.Clamp(k, 0f, 1f);
        SetOpacity(_opacitySolid * k);
        _crownMat?.SetShaderParameter("opacity", Mathf.Lerp(_opacitySolid, 1f, _crownGlowK) * k);
        if (_model != null) _model.Visible = k > 0.02f;
    }
    /// <summary>The laugh clip and the laugh, at a pitch (1 = his; a copy a shade off: the chorus).</summary>
    public void SplitLaugh(float pitch = 1f)
    {
        PlayClip(BckLaugh);
        if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb, Mathf.Clamp(pitch, 0.5f, 2f));
    }
    /// <summary>Turned on what he faces at once (Mario, or FaceAt).</summary>
    public void SplitFace() => FaceNow();
    /// <summary>285b (Jaysonn: in the clone cutscenes "they should be facing the camera, not where Mario is"): through the split he looks at <paramref name="at"/> -- the
    /// cutscene's camera -- and turns to it now; SplitEnd (or SplitFaceClear) puts his eyes back on Mario.</summary>
    public void SplitFaceAt(Vector3 at) { FaceAt = at; FaceNow(); }
    public void SplitFaceClear() => FaceAt = null;
    /// <summary>The ghost mist boiling up where one of him comes into the line (SplitMistColor -- 193: a cold white, violet before; SplitMistPuffs; the dive's smoke balls).</summary>
    public void SplitMist(Vector3 at)
    {
        if (SplitMistPuffs <= 0) return;
        DiveBurst("SplitMist", SplitMistPuffs, at + Vector3.Up * SplitBodyCentreLift, Vector3.Up, 170f, 5f, 11f, 4f, 9f, SplitMistColor, 0.85f, 1.4, 2f, -1f);   // bigger than his 9 m body: it boils OUT of him (194: from his centre)
        DiveBurst("SplitMistLow", SplitMistPuffs / 2, at - Vector3.Up * (_hoverOverFloor - 0.6f), Vector3.Up * 0.05f, 180f, 5f, 10f, 2.5f, 6f, SplitMistColor, 0.7f, 1.2, 3f, 0.2f, flat: true);
    }
    /// <summary>The floor under a point (NaN when none), for the cutscene's line.</summary>
    public float FloorYAt(Vector3 p) => FloorUnder(p);
    /// <summary>The cutscene is over: the wait at his place, the gap running (a copy's its own); the real one's reference dropped.</summary>
    public void SplitEnd()
    {
        SplitFade(1f); SetCrownGlow(_crownGlowColor, 0f); FaceAt = null;
        Position = _home;
        EnterWait(NextGap());
        if (!IsCopy) _split = null;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the split's cutscene is over -- waits at {_home}, the next move in {_gapT:F1} s");
    }
    // ---- 313: THE ULTIMATE -- begun here, run by its own node (SmsUltimate) through the hooks below, as the split's cutscene runs through its own ---------
    private SmsUltimate _ult; private bool _ultHittable, _ultTestDue; private float _ultSize = 1f;
    /// <summary>313, for the drives: the ultimate running now (on a fake: the one it is in), how many this fight has seen, the last one's kind, whether one may
    /// begin now, whether a swung Bomb Boo can hit him in it, and his size in it (1 = his own).</summary>
    public SmsUltimate UltimateNow => _ult != null && IsInstanceValid(_ult) ? _ult : null;
    public int UltimatesMade { get; private set; }
    public SpecialKinds LastUltimate { get; private set; }
    public bool UltimateReady => !IsCopy && UltimateOn && AttacksOn && Hp > 0 && Hp <= UltimateFromHp && (ShowcaseFight ? _showSpecialDue : UltimatesMade < UltimatesPerFight) && UltimateNow == null;   // (319: in the showcase one is owed for every hit, however many that makes)
    public bool UltimateHittable => State == Phase.Ultimate && _ultHittable;
    public float UltimateSize => _ultSize;
    /// <summary>317, for the drives: how many duos this fight has seen, whether the last one begun was a duo, and whether one may begin now -- phase 2:
    /// under DuoFromHp hit points and over the ultimate's own, a fake out to do it with.</summary>
    public int DuosMade { get; private set; }
    public bool LastUltimateDuo { get; private set; }
    public bool DuoReady => !IsCopy && DuoOn && AttacksOn && Hp > UltimateFromHp && Hp <= DuoFromHp && CopiesAlive >= 1 && (ShowcaseFight ? _showSpecialDue : DuosMade < DuosPerFight) && UltimateNow == null;
    private bool _duoTestDue;
    /// <summary>331, for the drives: how many solo specials (the Boo Snake) this fight has seen, whether the last special begun was one, and
    /// whether one may begin now -- PHASE 1 alone: no fake has ever split off this fight and none is about to (a King Boo left alone
    /// again later, his fakes popped, is not in phase 1).</summary>
    public int SolosMade { get; private set; }
    public bool LastUltimateSolo { get; private set; }
    public bool SoloReady => !IsCopy && SoloOn && AttacksOn && Hp > 0 && CopiesMade == 0 && !_copyPending && SolosMade < 1 && UltimateNow == null;
    private bool SoloDue => _soloTestDue || (SoloAtHp > 0 && Hp <= SoloAtHp);
    private bool _soloTestDue;
    /// <summary>320: every kind of special there is, the ultimate's and the duo's together (the knobs UltimateKind and DuoKind each offer their
    /// own). 317b: the kinds the ultimate has, and the duo's -- no giant (one fake flown into him would make little of him); 320: the bolts,
    /// which are the duo's alone. 331: the snake, which is phase 1's alone (he does it by himself).</summary>
    public enum SpecialKinds { None, BigOne, Giant, Bolts, Wall, Painting, Stomp, Snake }
    private static readonly SpecialKinds[] UltimateKindsAll = { SpecialKinds.BigOne, SpecialKinds.Painting, SpecialKinds.Giant };   // (322: the painting trap has the dash's place)
    private static readonly SpecialKinds[] DuoKindsAll = { SpecialKinds.Stomp, SpecialKinds.Wall, SpecialKinds.Bolts };   // (321: the wall of Boos has the dash's place; 324: the double stomp has the big one's)
    /// <summary>The ultimate begins -- or (317, `duo`) phase 2's duo: its node made (the kind picked: Random = one of those there are) and begun -- it
    /// takes him and every fake out of whatever they were doing. False = it could not begin (no Mario): the move goes on as any other.</summary>
    private bool BeginUltimate(bool duo = false, bool solo = false)
    {
        var m = M(); if (m == null || GetParent() == null || IsCopy) return false;
        if (solo) duo = false;                                                                                           // (331: phase 1's own -- he does it alone)
        // (317b: the duo has kinds of its own -- the giant is not one of them; a kind that is not this one's is picked afresh, as Random is)
        var mine = duo ? DuoKindsAll : UltimateKindsAll;
        SpecialKinds kind = duo
            ? DuoKind switch { DuoKinds.Stomp => SpecialKinds.Stomp, DuoKinds.Wall => SpecialKinds.Wall, DuoKinds.Bolts => SpecialKinds.Bolts, _ => SpecialKinds.None }
            : UltimateKind switch { UltimateKinds.BigOne => SpecialKinds.BigOne, UltimateKinds.Painting => SpecialKinds.Painting, UltimateKinds.Giant => SpecialKinds.Giant, _ => SpecialKinds.None };
        if (solo) kind = SpecialKinds.Snake;                                                                             // 331: phase 1 has the one kind
        else if (ShowcaseFight) kind = ShowcaseKind(duo ? DuosMade : UltimatesMade, duo);                               // 319: the showcase goes through the kinds in its own order, one a hit
        else if (Array.IndexOf(mine, kind) < 0) kind = mine[_rng.Next(mine.Length)];
        SmsUltimate u = kind switch { SpecialKinds.Giant => new SmsUltimateGiant(), SpecialKinds.Bolts => new SmsUltimateBolts(), SpecialKinds.Wall => new SmsUltimateWall(), SpecialKinds.Painting => new SmsUltimatePainting(), SpecialKinds.Stomp => new SmsUltimateStomp(), SpecialKinds.Snake => new SmsUltimateSnake(), _ => new SmsUltimateBigOne() };
        u.Name = solo ? $"Solo{SolosMade + 1}{kind}" : duo ? $"Duo{DuosMade + 1}{kind}" : $"Ultimate{UltimatesMade + 1}{kind}";
        u.IsDuo = duo;
        (GetTree().CurrentScene ?? GetParent()).AddChild(u);
        _ult = u; MovesMade++; LastMove = Move.Ultimate; LastUltimate = kind; LastUltimateDuo = duo; LastUltimateSolo = solo;
        if (solo) { SolosMade++; _soloTestDue = false; } else if (duo) { DuosMade++; _duoTestDue = false; } else { UltimatesMade++; _ultTestDue = false; }
        if (!solo) _showSpecialDue = false;                                                                               // 319: the hit's special is paid (331: the solo is no hit's due in the showcase: it comes by the fight's own rule)
        _showNow = Move.None;                                                                                             // (no attack of his own is under way)
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: {(solo ? "THE SOLO" : duo ? "THE DUO" : "THE ULTIMATE")} ({kind}; {Hp} hit point(s) left, {CopiesAlive} fake(s) out; {(solo ? $"{SolosMade} of 1" : duo ? $"{DuosMade} of {DuosPerFight}" : $"{UltimatesMade} of {UltimatesPerFight}")} this fight)");
        u.Begin(this, m);
        EmitSignal(SignalName.UltimateStarted, (int)kind);
        return true;
    }
    /// <summary>The real one is hit out of it: its node is told (it takes its own pieces away and puts the fakes back to their waits); his own state is the hit's.
    /// A fake hit in it is not the ultimate's end: it laughs the hit off and goes back in (EndMock).</summary>
    private void AbortUltimate()
    {
        if (IsCopy) return;
        var u = UltimateNow; if (u == null) return;
        _ult = null;
        u.Abort("King Boo is hit", bossTaken: true);
    }
    /// <summary>The ultimate's node is through with him (it ended, or was called off): the real one's reference dropped, the signal.</summary>
    public void UltimateOver(SmsUltimate u, bool aborted)
    {
        if (IsCopy) return;
        if (_ult == u) _ult = null;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the ultimate is over{(aborted ? " (called off)" : "")}");
        EmitSignal(SignalName.UltimateEnded, aborted);
    }
    /// <summary>UltimateTest, as the fight begins: his hit points down to the final phase's, both fakes made (177's split, no cutscene), the final sky begun, and
    /// the ultimate due as his first move.</summary>
    private void UltimateTestSetup()
    {
        // 331, SoloTest: the fight as it starts (all his hit points, nobody split off), the Boo Snake due as his first move
        if (SoloTest && !UltimateTest && !DuoTest && !IsCopy && SoloOn)
        {
            _soloTestDue = true;
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: SoloTest -- the fight starts in phase 1: {Hp} hit point(s), {CopiesAlive} fake(s) out, the Boo Snake his first move");
            return;
        }
        // 317, DuoTest: his hit points down to phase 2's, his first fake made (no cutscene), and the duo due as his first move
        if (DuoTest && !UltimateTest && !IsCopy && DuoOn)
        {
            int hp2 = Mathf.Clamp(DuoFromHp, 1, HitPoints);
            if (Hp > hp2) { Hp = hp2; HitsTaken = HitPoints - hp2; }
            _opacitySolid = Mathf.Clamp(GhostOpacity + OpacityPerHit * HitsTaken, 0.1f, 1f); SetOpacity(_opacitySolid);
            if (CopyEveryHits > 0 && CopiesAlive < 1 && MaxCopies >= 1) SpawnCopy();
            _duoTestDue = true; _showSpecialDue = ShowcaseFight;                                            // (319: with the showcase on as well, its first duo is the one owed)
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: DuoTest -- the fight starts in phase 2: {Hp} hit point(s), {CopiesAlive} fake(s) out, the duo his first move");
            return;
        }
        if (!UltimateTest || IsCopy || !UltimateOn) return;
        int hp = Mathf.Clamp(UltimateFromHp, 1, HitPoints);
        if (Hp > hp) { Hp = hp; HitsTaken = HitPoints - hp; }
        _opacitySolid = Mathf.Clamp(GhostOpacity + OpacityPerHit * HitsTaken, 0.1f, 1f); SetOpacity(_opacitySolid);
        if (CopyEveryHits > 0) for (int i = CopiesAlive; i < MaxCopies; i++) SpawnCopy();
        if (FinalSky) BeginFinalSky();
        _ultTestDue = true; _showSpecialDue = ShowcaseFight;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: UltimateTest -- the fight starts in the final phase: {Hp} hit point(s), {CopiesAlive} fake(s) out, the ultimate his first move");
    }
    /// <summary>Taken into the ultimate (he, or a fake): whatever he was doing is called off; he is shown solid where he hangs (mid-teleport: where he was going)
    /// and from here the ultimate's node places, shows and poses him.</summary>
    public void UltBegin(SmsUltimate owner)
    {
        AbortLick(); AbortSmash(); AbortLightning(); AbortBreath(); AbortFireballs(); AbortWind(); AbortVolley(); AbortAmbush(); AbortCircle(); AbortSlotThrow();
        if (IsCopy) _ult = owner;
        if (State == Phase.Arrive) _home = _dest;
        SetFlash(false); _splitFlashT = 0f; _gapT = 0f; _ultHittable = false; _afterHit = false; _moveIsLick = false; _moveIsRing = false;
        Position = _home; Rotation = new Vector3(0f, _yaw, 0f);
        SetOpacity(_opacitySolid); if (_model != null) _model.Visible = true;
        SetCrownGlow(_crownGlowColor, 0f);
        State = Phase.Ultimate;
        PlayClip(BckWait);
    }
    /// <summary>What the ultimate changed on him put back -- his size, his tongue's length, whether he can be hit, and (still in it) his opacity and his crown --
    /// whatever he is doing now (a hit may have taken him out of it).</summary>
    public void UltRelease()
    {
        UltSize(1f); _ultHittable = false;
        if (_tongue != null) { _tongue.Stretch = TongueStretch; _tongue.OuterStretch = 1f; _tongue.On = TongueStretch > 1.001f; }
        if (State == Phase.Ultimate) { SetOpacity(_opacitySolid); if (_model != null) _model.Visible = true; SetCrownGlow(_crownGlowColor, 0f); }
        if (IsCopy) _ult = null;
    }
    /// <summary>Out of the ultimate: back to his wait where he hangs, the gap running (under 0 = his usual gap). One a hit has taken out of it already is left to
    /// its hurt / its mock.</summary>
    public void UltEnd(float gap = -1f)
    {
        bool inIt = State == Phase.Ultimate;
        UltRelease();
        if (!inIt) return;
        _home = Position; _dest = _home; LastSpot = _home; Rotation = new Vector3(0f, _yaw, 0f);
        EnterWait(gap >= 0f ? gap : NextGap());
    }
    /// <summary>Put at a point (the node's: he hangs about it) turned to a yaw; turned to face a point; his opacity and his crown's (0..1 of his solid; hidden at 0).</summary>
    public void UltPlace(Vector3 at, float yaw) { GlobalPosition = at; _home = Position; _dest = _home; _yaw = yaw; Rotation = new Vector3(0f, yaw, 0f); }
    public void UltFace(Vector3 at) { Vector3 d = at - GlobalPosition; d.Y = 0f; if (d.LengthSquared() > 1e-4f) { _yaw = MathF.Atan2(d.X, d.Z); Rotation = new Vector3(0f, _yaw, 0f); } }
    public float UltYaw => _yaw;
    public void UltFade(float k) => SplitFade(k);
    /// <summary>His size (x his own), about the point he hangs at.</summary>
    public void UltSize(float k) { _ultSize = Mathf.Max(0.05f, k); Scale = Vector3.One * _ultSize; }
    /// <summary>324 (the stomp): squashed or drawn up about the point he hangs at -- wide: x his width and depth, tall: x his height (1, 1 = as he
    /// is). UltSize, and so the ultimate's end, puts him back.</summary>
    public void UltSquash(float wide, float tall) { Scale = new Vector3(_ultSize * Mathf.Max(0.05f, wide), _ultSize * Mathf.Max(0.05f, tall), _ultSize * Mathf.Max(0.05f, wide)); }
    /// <summary>One of his own clips by its markers (as his attacks play theirs; through: the stretch's end is passed through mid-motion, never held on --
    /// a marker in the middle of a lunge); any clip of his by name.</summary>
    public bool UltStretch(string clip, string from, string to, float seconds, bool through = false) => OwnStretch(clip, from, to, seconds, through);
    public void UltClip(string name) => PlayClip(name);
    public void UltHittable(bool on) => _ultHittable = on;
    /// <summary>315: his tongue's length -- all of it (x the clips': his own TongueStretch as a rule) and its outer part again (SmsTongueStretch's
    /// OuterStretch: the giant's tongue thrown across the arena). UltRelease puts both back.</summary>
    public void UltTongue(float stretch, float outer) { if (_tongue == null) return; _tongue.Stretch = Mathf.Max(0.1f, stretch); _tongue.OuterStretch = Mathf.Max(0.1f, outer); _tongue.On = true; }
    /// <summary>315: the white flash on him for a moment (the split's own).</summary>
    public void UltFlash(float seconds) { SetFlash(true); _splitFlashT = Mathf.Max(0.02f, seconds); }
    /// <summary>His crown's glow (k 0 = his crown's own colour back).</summary>
    public void UltGlow(Color color, float k) { if (k <= 0.001f) SetCrownGlow(_crownGlowColor, 0f); else SetCrownGlow(color, k); }
    public void UltLaugh(float pitch = 1f) => SplitLaugh(pitch);
    /// <summary>The teleport's own effects and sounds where he is: the poof out, the flash and poof in.</summary>
    public void UltPoofOut() { TeleportOutFx(); if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe); }
    public void UltPoofIn() { TeleportInFx(); if (_sound != null && !string.IsNullOrEmpty(ArriveSe)) _sound.Play(ArriveSe); }
    public void UltSound(string se, float db = 0f, float pitch = 1f) { if (_sound != null && !string.IsNullOrEmpty(se)) _sound.Play(se, db, pitch); }
    /// <summary>A copy made for the cutscene: as SpawnCopy, but held unseen in the Split phase for the cutscene to place and show.</summary>
    public SmsKingBooRematch SpawnCopyHeld()
    {
        if (IsCopy || GetParent() == null) return null;
        var copy = Duplicate((int)(DuplicateFlags.Scripts | DuplicateFlags.Groups | DuplicateFlags.UseInstantiation)) as SmsKingBooRematch;
        if (copy == null) { GD.PushWarning($"[SMS kingboo] {Name}: the copy could not be made"); return null; }
        CopiesMade++;
        copy.Name = $"{Name}Copy{CopiesMade}"; copy.IsCopy = true; copy.Original = this;
        GetParent().AddChild(copy);
        copy.GlobalTransform = GlobalTransform;
        copy.Hp = 1; copy.HitsTaken = 0;
        copy.ReadArena(); copy._hoverOverFloor = _hoverOverFloor; copy._opacitySolid = _opacitySolid; copy._home = copy.Position;
        if (copy._model != null) copy._model.Visible = false;                                               // unseen till the cutscene shows it (SplitFade)
        if (copy._tongue != null) { copy._tongue.Stretch = TongueStretch; copy._tongue.On = TongueStretch > 1.001f; }
        copy.ApplyTell();
        copy.SetCrownGlow(copy._crownGlowColor, 0f);
        copy.State = Phase.Split; copy.SetOpacity(0f); copy.PlayClip(BckWait);
        _copies.Add(copy);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: a COPY splits off for the cutscene ({copy.Name}; {CopiesAlive} out, {CopiesMade} made) after hit {HitsTaken}");
        EmitSignal(SignalName.CopyMade, copy);
        return copy;
    }
    /// <summary>A copy dismissed (the real one went down): its attack called off, a laugh, then it fades away and is gone. (177 ran this on a hit too; 178: a
    /// hit on a copy is the tumble and the teleport, like the real one's -- the tell is how the player knows.)</summary>
    public void DismissCopy()
    {
        if (!IsCopy || _revealing || State == Phase.Gone) return;
        if (State == Phase.Vanish || State == Phase.Arrive) { SetOpacity(_opacitySolid); }                 // mid-teleport: shown where it is for the laugh
        AbortLick(); AbortSmash(); AbortLightning(); AbortBreath(); AbortFireballs(); AbortWind(); AbortVolley(); AbortAmbush(); AbortCircle(); AbortSlotThrow();
        _revealing = true; State = Phase.Laugh; _laughSounded = true; Position = _home; Rotation = new Vector3(0f, _yaw, 0f); _gapT = 0f;   // 191: a mock's rock undone
        PlayClip(BckLaugh);
        if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb);
        SetFlash(true); _splitFlashT = 0.3f;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the copy is dismissed -- it laughs and fades");
    }
    /// <summary>A copy never does: the real one's entrances and the intro are his alone.</summary>
    private bool CopyMayNot(string what) { if (IsCopy) { if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: a copy does not {what}"); return true; } return false; }

    /// <summary>158: a Bomb Boo burst on him. A point off, the hurt (the hit clip, HurtTurns about himself, the flash), the Hit signal; the last takes him
    /// down. False when he cannot be hit now. 162: through a lick it breaks the lick off.</summary>
    public bool TakeHit(SmsBombBoo by)
    {
        if (!CanBeHit) return false;
        var stateAtHit = State; int lickStageAtHit = _lickStage;                                                 // (319: what the hit broke in on, for the showcase)
        bool midLick = State == Phase.Lick, midSmash = State == Phase.Smash, midLightning = State == Phase.Lightning, midBreath = State == Phase.Breath, midFire = State == Phase.Fireballs || State == Phase.Volley || State == Phase.Circle || State == Phase.Ambush, midWind = State == Phase.Wind;   // 200/201: a volley, a circle or an ambush cut off reads as a fire
        AbortLick(); AbortSmash(); AbortLightning(); AbortBreath(); AbortFireballs(); AbortWind(); AbortVolley(); AbortAmbush(); AbortCircle(); AbortSlotThrow(); AbortUltimate();
        if (IsCopy) CopyHitsTaken++;                                                                             // 178: a copy takes the hit LIKE the real one -- the tumble, then the teleport -- but no damage
        else { Hp = Math.Max(0, Hp - 1); HitsTaken++; if (ShowcaseFight) ShowcaseHit(stateAtHit, lickStageAtHit); }   // (319: the showcase's count of the hit)
        if (IsCopy && CopyMock) { BeginMock(by); return true; }                                                  // 191: the fake LAUGHS IT OFF -- no flinch
        State = Phase.Hurt; _hurtT = 0f; _hurtYaw0 = _yaw; Position = _home;
        string hurtClip = !string.IsNullOrEmpty(HurtClip) && _anim != null && _anim.HasAnimation(HurtClip) ? HurtClip : BckHit;   // 177: the casino's tumble, else the flinch
        PlayClip(hurtClip);
        if (_anim != null && hurtClip == HurtClip) _anim.SpeedScale *= Mathf.Max(0.1f, HurtClipSpeed);
        _hurtLen = _anim != null && _anim.HasAnimation(hurtClip) ? (float)(_anim.GetAnimation(hurtClip).Length / Mathf.Max(0.01f, _anim.SpeedScale)) : 0.7f;
        _copyPending = !IsCopy && CopyEveryHits > 0 && Hp > 0 && HitsTaken % CopyEveryHits == 0 && CopiesAlive < MaxCopies;   // 177: a copy splits off as he recovers
        SetFlash(true);
        _opacitySolid = Mathf.Clamp(GhostOpacity + OpacityPerHit * (IsCopy && Original != null ? Original.HitsTaken : HitsTaken), 0.1f, 1f);   // a copy as solid as the real one (no tell there)
        SetOpacity(_opacitySolid);
        if (_sound != null && !string.IsNullOrEmpty(HurtSe)) _sound.Play(HurtSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: HIT by {by?.Name ?? "?"}{(midLick ? " mid-lick" : midSmash ? " mid-smash (the tell called off)" : midLightning ? " mid-lightning (the walls gone)" : midBreath ? " mid-breath (the breath cut off)" : midFire ? " mid-volley (the fireballs fizzle)" : midWind ? " mid-wind (the tornados gone)" : "")} -> {(IsCopy ? $"a COPY: no damage (its hit {CopyHitsTaken})" : $"{Hp} left")} (the hit clip, {_hurtLen:F2} s)");
        if (IsCopy) Original?.EmitSignal(SignalName.CopyHit, this); else EmitSignal(SignalName.Hit, Hp);
        bool freezeFrame = !IsCopy && Hp == 0 && FinalBlow && FinalBlowCloseUp && FinalBlowHold > 0.001f;       // (339: with the freeze-frame the collector's pause is taken INSIDE it, where the picture is held on purpose: FinalBlowTick)
        if (!IsCopy && Hp == 0 && !freezeFrame) GcQuietBegin("the fatal hit");                                                       // 226: the collector's one pause now, under the blast and his flash, then none through his death, the Shine and the card
        if (!IsCopy && Hp == 0) { CutBossMusic("the last hit"); FinalBlowBegin(); PanicCopies(); }                                                 // 338: the last hit's weight (after the collector's pause: the hold is counted from here), and the fakes' panic
        return true;
    }
    // ---- 338: THE LAST HIT'S WEIGHT -- the picture holds, the flash, the kick, the thud -----------------------------------------------------------
    // (339: the FREEZE-FRAME -- the game stopped, the picture cut to a close shot of his face, the world dimmed, a white burst and a ring, his
    // shudder, all on the wall clock -- or, with no freeze-frame, he alone STUCK in the hit while everything else runs on)
    private const double FinalBlowClock = 0.01;                                                  // the game's clock through the freeze-frame, of what it was (never 0: a frame of no time at all is divided by)
    private bool _fbOn, _fbGcDue, _fbLandDue; private ulong _fbBeganUsec, _wallLast; private double _fbScaleWas = 1.0; private float _wallDt, _fbStickT, _fbStickClock, _fbStickSpeed = 1f;
    private Camera3D _fbCam, _fbCamWas; private Vector3 _fbAim, _fbCamAt; private int _fbCamFrames;
    /// <summary>338 / 339, for the drives: how many last hits have had their weight (one a fight); whether the freeze-frame is on now; the
    /// game clock's scale as it was found and the least it was set to; how long by the wall clock the freeze-frame lasted; its close camera
    /// while it is up, the frames on which the picture was its own (or the shake's of it), how far round from straight ahead of him it
    /// stands (degrees, signed by the side); whether he is stuck in the hit now (no freeze-frame) and for how long he was; whether the
    /// boss music was cut on the hit.</summary>
    public int FinalBlows { get; private set; }
    public bool FinalBlowHolding => _fbOn;
    public double FinalBlowScaleWas => _fbScaleWas;
    public double FinalBlowLeastScale { get; private set; } = 1.0;
    public float FinalBlowHeldSeconds { get; private set; } = -1f;
    public Camera3D FinalBlowCam => _fbCam != null && IsInstanceValid(_fbCam) && !_fbCam.IsQueuedForDeletion() ? _fbCam : null;
    public int FinalBlowCamFrames => _fbCamFrames;
    public float FinalBlowCamTurnedDeg { get; private set; }
    public bool FinalBlowSticking => _fbStickT > 0f;
    public float FinalBlowStuckSeconds { get; private set; }
    public bool MusicCutAtHit { get; private set; }
    /// <summary>339: the boss music stops DEAD on the last hit -- no fade: the silence is the hit's.</summary>
    private void CutBossMusic(string why)
    {
        if (!MusicCutOnLastHit || IsCopy || !BossMusicPlaying || BossMusicFaded) return;
        BossMusicFaded = true; MusicCutAtHit = true;
        BossMusic.Stop();
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the boss music is CUT ({why})");
    }
    private void FinalBlowBegin()
    {
        if (!FinalBlow || IsCopy) return;
        FinalBlows++;
        if (_sound != null && !string.IsNullOrEmpty(FinalBlowSe)) _sound.Play(FinalBlowSe, FinalBlowDb, Mathf.Clamp(FinalBlowPitch, 0.3f, 2f));
        if (FinalBlowCloseUp && FinalBlowHold > 0.001f && !_fbOn)
        {
            // THE FREEZE-FRAME: the game stops and the picture cuts to him; the hit's own flash and kick wait for the cut back (FinalBlowEnd)
            _fbOn = true; _fbLandDue = true; _fbGcDue = true; _fbBeganUsec = Time.GetTicksUsec(); _fbScaleWas = Engine.TimeScale; _fbCamFrames = 0;
            Engine.TimeScale = _fbScaleWas * FinalBlowClock; FinalBlowLeastScale = Engine.TimeScale;
            FinalBlowCamBegin();
            var white = new Color(1f, 1f, 1f);
            if (FinalBlowBurstSize > 0f) FlashAt("FinalBlowBurst", _fbAim, FinalBlowBurstSize, Mathf.Max(0.05f, FinalBlowBurstSeconds), flat: false, 0.6f, 1.1f, white, wall: true, sized: true);
            if (FinalBlowRingSize > 0f) FlashAt("FinalBlowRing", _fbAim, FinalBlowRingSize, Mathf.Max(0.05f, FinalBlowRingSeconds), flat: false, 0.12f, 1f, white, wall: true, look: RingLook, sized: true);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the LAST HIT -- the FREEZE-FRAME: the game stopped {FinalBlowHold:F2} s (its clock x{Engine.TimeScale:F4}; it was x{_fbScaleWas:F2}), the picture cut to {(FinalBlowCam != null ? $"a close camera at {_fbCamAt} looking at {_fbAim}, {FinalBlowCamTurnedDeg:F0} degrees round from straight ahead of him" : "NO close camera (no gameplay camera to take it from)")}, the world dimmed {FinalBlowDim:F2}, his shudder {FinalBlowShudder:F2} m");
            return;
        }
        FinalBlowLand();
        if (!FinalBlowCloseUp && FinalBlowStick > 0.001f && _anim != null)                                                              // no freeze: he alone sticks
        {
            _fbStickT = FinalBlowStick; _fbStickClock = 0f; FinalBlowStuckSeconds = 0f; _fbStickSpeed = _anim.SpeedScale; _anim.SpeedScale = 0f;
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the LAST HIT -- no freeze: he STICKS in it for {FinalBlowStick:F2} s (his clip held, shuddering {FinalBlowShudder:F2} m); the flash {FinalBlowFlashSize:F0} m, the camera kicked {FinalBlowShake:F1}");
        }
    }
    /// <summary>The hit's flash and kick in the game's own picture (at the hit; with the freeze-frame, as the picture cuts back).</summary>
    private void FinalBlowLand()
    {
        Vector3 at = BodyPoint + Vector3.Up * 1.5f;
        if (FinalBlowFlashSize > 0f) FlashAt("FinalBlowFlash", at, FinalBlowFlashSize, 0.5f, flat: false, 0.7f, 1.25f, sized: true);      // (339: drawn at its size -- 338's was a 1 m dot: see FlashAt)
        if (FinalBlowShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, FinalBlowShake);
    }
    private const string RingLook = "ring339";
    private static ImageTexture _ringTex;
    /// <summary>A soft white ring, made once (the game's own ring texture is a few dozen texels: across a close shot it is blocks -- pictures
    /// run p3): soft on its inside, a harder edge outside.</summary>
    private static Texture2D RingTex()
    {
        if (_ringTex != null && IsInstanceValid(_ringTex)) return _ringTex;
        const int n = 128; var img = Image.CreateEmpty(n, n, false, Image.Format.Rgba8);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, r = MathF.Sqrt(u * u + v * v);
                float d = (r - 0.84f) / (r < 0.84f ? 0.12f : 0.05f);
                img.SetPixel(x, y, new Color(1f, 1f, 1f, MathF.Exp(-d * d)));
            }
        _ringTex = ImageTexture.CreateFromImage(img);
        return _ringTex;
    }
    /// <summary>The veil's material: black, of an opacity, drawn before everything else that blends and over everything solid.</summary>
    private static StandardMaterial3D FinalBlowVeilMat(float alpha) => new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha, AlbedoColor = new Color(0f, 0f, 0f, alpha), NoDepthTest = true, RenderPriority = -100, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, DisableFog = true };
    /// <summary>The freeze-frame's own materials -- the veil's, and the sized camera-facing flash's with each of its textures (the burst, the
    /// ring) -- DRAWN at the fight's start, unseen (no light in them, a speck, never culled), so that their pipelines are made on the load's
    /// frames and not on the frame of the last hit. Made there, the first frame of the freeze-frame stood 0.4 s (pictures run p2).</summary>
    private void FinalBlowWarm()
    {
        if (IsCopy || !IsInsideTree() || !FinalBlow) return;
        Vector3 at = GlobalPosition; var none = new Color(0f, 0f, 0f);
        foreach (string look in new[] { "radgrad_raw", RingLook })                                                                        // (the ring's texture is made here too)
        {
            int n = _flashes.Count;
            FlashAt("FinalBlowWarm", at, 0.02f, 0.8f, flat: false, 1f, 1f, none, look: look, sized: true);
            if (_flashes.Count > n) _flashes[^1].Mi.ExtraCullMargin = 16000f;
        }
        var veil = new MeshInstance3D { Name = "FinalBlowWarmVeil", TopLevel = true, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, ExtraCullMargin = 16000f, Mesh = new QuadMesh { Size = new Vector2(0.02f, 0.02f), Material = FinalBlowVeilMat(0f) } };
        AddChild(veil); veil.GlobalPosition = at;
        GetTree().CreateTimer(0.8).Timeout += () => { if (IsInstanceValid(veil)) veil.QueueFree(); };
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the freeze-frame's materials are drawn ahead (the veil, the sized flash with its two textures), unseen");
    }
    /// <summary>A shudder: three sines that never line up, about 30 Hz -- times an amplitude.</summary>
    private static Vector3 Shudder(float t) => new Vector3(MathF.Sin(t * 173f), 0.7f * MathF.Sin(t * 211f + 1.3f), MathF.Sin(t * 191f + 2.1f));
    /// <summary>No freeze-frame: he alone STICKS in the hit -- his clip held where the hit caught him, shuddering about his spot, on the game's
    /// own clock -- while everything else runs on; then his tumble goes on from there.</summary>
    private void FinalBlowStickTick(float dt)
    {
        _fbStickT -= dt; _fbStickClock += dt; FinalBlowStuckSeconds += dt;
        float u = Mathf.Clamp(1f - _fbStickT / Mathf.Max(0.01f, FinalBlowStick), 0f, 1f);
        Position = _home + Shudder(_fbStickClock) * (Mathf.Max(0f, FinalBlowShudder) * (1f - 0.6f * u));
        if (_fbStickT > 0f) return;
        _fbStickT = 0f; Position = _home;
        if (_anim != null) _anim.SpeedScale = _fbStickSpeed;
    }
    /// <summary>The freeze-frame's close camera: before his FACE -- FinalBlowCamAngle round from straight ahead of him, toward the side the
    /// gameplay camera stands on (the cut keeps what it can of the picture's sense); other bearings about him are tried in turn where a
    /// fake's body is in its line of sight; FinalBlowCamRise over his middle, looking at it; the world behind him dimmed by a veil.</summary>
    private void FinalBlowCamBegin()
    {
        _fbAim = BodyPoint + Vector3.Up * 0.5f; _fbCamAt = _fbAim; FinalBlowCamTurnedDeg = 0f;
        var tree = IsInsideTree() ? GetTree() : null; var from = DeathCamGameplay();
        if (tree == null || from == null) return;
        Vector3 ahead = new Vector3(MathF.Sin(_yaw), 0f, MathF.Cos(_yaw));                                                                // (the model faces +Z at yaw 0)
        Vector3 toCam = from.GlobalPosition - _fbAim; toCam.Y = 0f;
        toCam = toCam.LengthSquared() > 1e-4f ? toCam.Normalized() : ahead;
        float side = ahead.Cross(toCam).Y >= 0f ? 1f : -1f, a = Mathf.Clamp(FinalBlowCamAngle, 0f, 90f);
        float dist = Mathf.Max(3f, FinalBlowCamDistance);
        float fy = FloorUnder(_fbAim); if (float.IsNaN(fy)) fy = float.IsNaN(_floorAtSpot) ? _introFloorY : _floorAtSpot;
        Vector3 rise = Vector3.Up * FinalBlowCamRise, at = _fbAim + ahead.Rotated(Vector3.Up, Mathf.DegToRad(a) * side) * dist + rise;
        FinalBlowCamTurnedDeg = a * side;
        foreach (float deg in new[] { a, a + 25f, Mathf.Max(0f, a - 20f), a + 50f, -a, -a - 25f, 110f, -110f, 180f })
        {
            Vector3 tryAt = _fbAim + ahead.Rotated(Vector3.Up, Mathf.DegToRad(deg) * side) * dist + rise;
            if (!FinalBlowSightClear(tryAt, _fbAim)) continue;
            at = tryAt; FinalBlowCamTurnedDeg = deg * side; break;
        }
        if (!float.IsNaN(fy) && at.Y < fy + 1.2f) at.Y = fy + 1.2f;                                                                       // (never under the stone)
        _fbCamAt = at; _fbCamWas = from;
        _fbCam = new Camera3D
        {
            Name = "SmsFinalBlowCam", ProcessMode = ProcessModeEnum.Always, Projection = from.Projection, Near = from.Near, Far = from.Far, KeepAspect = from.KeepAspect,
            CullMask = from.CullMask, Environment = from.Environment, Attributes = from.Attributes, HOffset = from.HOffset, VOffset = from.VOffset, Fov = Mathf.Clamp(FinalBlowCamFov, 10f, 120f)
        };
        (tree.CurrentScene ?? tree.Root).AddChild(_fbCam);
        // THE VEIL: a black sheet before the camera, drawn over all that is solid (the stone, the sky, Mario) and under all that is drawn
        // after it -- the three of him (their shader blends) and every effect: the world goes dark, he keeps his light. Wide enough for
        // any picture's shape, and for the shake's of this camera.
        float dim = Mathf.Clamp(FinalBlowDim, 0f, 1f);
        if (dim > 0.001f)
        {
            float d = 3f, h = 2f * d * MathF.Tan(Mathf.DegToRad(_fbCam.Fov) * 0.5f) * 2.5f;
            var mat = FinalBlowVeilMat(dim);
            _fbCam.AddChild(new MeshInstance3D { Name = "FinalBlowDim", CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = new QuadMesh { Size = new Vector2(h * 2.4f, h), Material = mat }, Position = new Vector3(0f, 0f, -d) });
        }
        FinalBlowCamPose(0f, 0f);
        _fbCam.MakeCurrent();
    }
    /// <summary>Whether no fake's body lies in the line of sight from a camera spot to him (a fake is 8.6 m across; one beside or behind him
    /// is in the picture, not in the way).</summary>
    private bool FinalBlowSightClear(Vector3 from, Vector3 to)
    {
        Vector3 seg = to - from; float len = seg.Length();
        if (len < 0.1f) return true;
        seg /= len;
        foreach (var c in _copies)
        {
            if (c == null || !IsInstanceValid(c) || c.State == Phase.Gone || c.State == Phase.Hidden) continue;
            Vector3 rel = c.BodyPoint - from; float along = rel.Dot(seg);
            if (along > -4f && along < len - 3f && (rel - seg * Mathf.Clamp(along, 0f, len)).Length() < 6.5f) return false;
        }
        return true;
    }
    /// <summary>The close camera through the freeze-frame, `u` of the way through it, `real` seconds in: pushed in quick and settling, and
    /// shuddering about its aim -- hard on the hit, out in a quarter of a second.</summary>
    private void FinalBlowCamPose(float u, float real)
    {
        var cam = FinalBlowCam; if (cam == null || !cam.IsInsideTree()) return;
        float push = Mathf.Clamp(FinalBlowCamPush, 0f, 0.6f) * (1f - (1f - u) * (1f - u));
        Vector3 at = _fbCamAt.Lerp(_fbAim, push);
        float k = Mathf.Max(0f, 1f - real / 0.25f); k *= k;
        Vector3 aim = _fbAim + new Vector3(MathF.Sin(real * 151f), MathF.Sin(real * 197f + 0.7f), MathF.Sin(real * 167f + 1.9f)) * (0.4f * k);
        Vector3 view = aim - at;
        if (view.LengthSquared() < 0.01f || Mathf.Abs(view.Normalized().Dot(Vector3.Up)) > 0.995f) return;
        cam.LookAtFromPosition(at, aim, Vector3.Up);
    }
    /// <summary>Every drawn frame of the freeze-frame, by the WALL clock (the game's own is stopped): he shudders about his spot, the close
    /// camera pushes in and shudders, the picture is kept the close camera's; the collector's one pause is taken here (226: it sat on the
    /// frame of the hit, in the game's moving picture). At FinalBlowHold it is over: the cut back, at once.</summary>
    private void FinalBlowTick()
    {
        if (!_fbOn) return;
        double real = (Time.GetTicksUsec() - _fbBeganUsec) / 1e6, hold = Math.Max(0.02, FinalBlowHold);
        if (real >= hold) { FinalBlowEnd(); return; }
        Engine.TimeScale = _fbScaleWas * FinalBlowClock;
        if (_fbGcDue && real > 0.03) { _fbGcDue = false; GcQuietBegin("the fatal hit (inside its freeze-frame)"); }
        float u = (float)(real / hold);
        if (State == Phase.Hurt) Position = _home + Shudder((float)real) * (Mathf.Max(0f, FinalBlowShudder) * (1f - 0.6f * u));
        FinalBlowCamPose(u, (float)real);
        var cam = FinalBlowCam;
        if (cam == null) return;
        var cur = GetViewport()?.GetCamera3D(); var shake = SmsCameraShake.Current?.Camera;
        if (cur == cam || (shake != null && cur == shake)) _fbCamFrames++;                                                                // (a shake that runs renders the close camera, shaken: SmsCameraShake copies whoever is current)
        else cam.MakeCurrent();                                                                                                           // (something else took the picture: it is the freeze-frame's while it lasts)
    }
    /// <summary>The freeze-frame is over (or he leaves the tree inside it): the game's clock back to exactly what it was, he back on his
    /// spot, the picture CUT back to the gameplay camera (when it is still the close camera's, or the shake's of it), the close camera freed
    /// -- and the hit's own flash and kick land in the game's picture.</summary>
    private void FinalBlowEnd(bool leaving = false)
    {
        if (!_fbOn) return;
        _fbOn = false; Engine.TimeScale = _fbScaleWas;
        FinalBlowHeldSeconds = (float)((Time.GetTicksUsec() - _fbBeganUsec) / 1e6);
        if (State == Phase.Hurt && !leaving) Position = _home;
        var cam = _fbCam; var was = _fbCamWas; _fbCam = null; _fbCamWas = null;
        if (cam != null && IsInstanceValid(cam))
        {
            var cur = IsInsideTree() ? GetViewport()?.GetCamera3D() : null; var shake = SmsCameraShake.Current?.Camera;
            if (was != null && IsInstanceValid(was) && was.IsInsideTree() && (cur == null || cur == cam || (shake != null && cur == shake))) was.MakeCurrent();
            cam.QueueFree();
        }
        bool gc = _fbGcDue, land = _fbLandDue; _fbGcDue = false; _fbLandDue = false;
        if (!leaving && gc) GcQuietBegin("the fatal hit");
        if (!leaving && land && State == Phase.Hurt) FinalBlowLand();
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the freeze-frame is over -- the game's clock back at x{Engine.TimeScale:F2}, {FinalBlowHeldSeconds:F2} s of the wall clock after the hit; the picture was the close camera's on {_fbCamFrames} frame(s){(was != null && IsInstanceValid(was) ? $", back with {was.Name}" : "")}");
    }
    // ---- 338: THE FAKES PANIC -- from his last hit till each pops, through his down ----------------------------------------------------------------
    private float _panicT, _popIn = -1f, _popT = -1f, _popFreeT = -1f; private bool _popped; private Vector3 _panicHome;
    /// <summary>338, for the drives. On the real one: how many fakes went into their panic at his last hit, how many have popped. On a fake:
    /// whether it has popped, the seconds till its pop begins (under 0: not told yet), its seconds of panic so far, whether it is swelling.</summary>
    public int CopiesPanicked { get; private set; }
    public int CopiesPopped { get; private set; }
    public bool Popped => _popped;
    public float PopsIn => _popIn;
    public float PanicSeconds => _panicT;
    public bool PopSwelling => _popT >= 0f && !_popped;
    private void PanicCopies()
    {
        if (!CopiesPanic || IsCopy) return;
        int k = 0;
        foreach (var c in _copies.ToArray())
        {
            if (c == null || !IsInstanceValid(c) || c.State == Phase.Gone) continue;
            // (each a shade off the other's pitch, as their laughs are in the split's chorus)
            if (!c.BeginPanic(1f + (k % 2 == 0 ? 1f : -1f) * SplitLaughSpread * (1 + k / 2))) continue;
            CopiesPanicked++;
            if (LastPopFirst >= 0f) c.PopIn(Mathf.Max(0.05f, LastPopFirst) + k * Mathf.Max(0.1f, LastPopGap));                             // 339: told at the hit when to pop, counted from it (its freeze-frame is no time of theirs; 339b: through his tumble and into his spiral)
            k++;
        }
    }
    /// <summary>A fake's panic begins (the real one has taken his last hit): whatever it was doing is called off; it is shown where it hangs,
    /// turned to him, in the panic's clip, and yelps. It cannot be hit, and nothing of the fight takes it up again: it pops (PopIn).</summary>
    public bool BeginPanic(float pitch)
    {
        if (!IsCopy || _popped || State == Phase.Gone || State == Phase.Panic) return false;
        AbortLick(); AbortSmash(); AbortLightning(); AbortBreath(); AbortFireballs(); AbortWind(); AbortVolley(); AbortAmbush(); AbortCircle(); AbortSlotThrow();
        _revealing = true;
        State = Phase.Panic; _panicT = 0f; _popIn = -1f; _popT = -1f; _gapT = 0f; _afterHit = false; _moveIsLick = false; _moveIsRing = false; _splitFlashT = 0f;
        Position = _home; _panicHome = _home; Scale = Vector3.One;
        SetOpacity(_opacitySolid); if (_model != null) _model.Visible = true; SetFlash(false);
        var real = Original;
        if (real != null && IsInstanceValid(real)) { Vector3 d = real.GlobalPosition - GlobalPosition; d.Y = 0f; if (d.LengthSquared() > 1e-4f) _yaw = MathF.Atan2(d.X, d.Z); }
        Rotation = new Vector3(0f, _yaw, 0f);
        PlayClip(PanicClipNow);
        if (_sound != null && !string.IsNullOrEmpty(CopyPanicSe)) _sound.Play(CopyPanicSe, CopyPanicDb, Mathf.Clamp(pitch, 0.5f, 2f));
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the fake PANICS (the real one's last hit) -- the clip {PanicClipNow}, its yelp at pitch {pitch:F2}");
        return true;
    }
    /// <summary>The panic's clip: the knob's where his model has it, else the flinch.</summary>
    private string PanicClipNow => !string.IsNullOrEmpty(CopyPanicClip) && _anim != null && _anim.HasAnimation(CopyPanicClip) ? CopyPanicClip : BckHit;
    /// <summary>Told when to pop (the real one's down has begun): `seconds` from now its swell begins.</summary>
    public void PopIn(float seconds) { if (State == Phase.Panic && _popT < 0f) _popIn = Mathf.Max(0.01f, seconds); }
    private void PanicTick(float dt)
    {
        _panicT += dt;
        // its eyes on the real one as he goes down; it trembles about its spot, harder as its own end nears
        var real = Original;
        if (real != null && IsInstanceValid(real))
        {
            Vector3 d = real.GlobalPosition - GlobalPosition; d.Y = 0f;
            if (d.LengthSquared() > 1e-4f) { _yaw = Mathf.LerpAngle(_yaw, MathF.Atan2(d.X, d.Z), Mathf.Clamp(6f * dt, 0f, 1f)); Rotation = new Vector3(0f, _yaw, 0f); }
        }
        float near = _popT >= 0f ? 1f : _popIn >= 0f ? Mathf.Clamp(1f - _popIn, 0f, 1f) : 0f;
        Position = _panicHome + new Vector3(MathF.Sin(_panicT * 61f), 0.6f * MathF.Sin(_panicT * 47f + 1.3f), MathF.Sin(_panicT * 53f + 2.1f)) * (Mathf.Max(0f, CopyPanicShake) * (1f + 1.5f * near));
        if (_popT < 0f)
        {
            if (_popIn >= 0f) { _popIn -= dt; if (_popIn <= 0f) { _popT = 0f; SetFlash(true); } }
            else if (_panicT > 14f) { _popT = 0f; SetFlash(true); }                                      // (never told -- the real one's down never came: it goes all the same)
            return;
        }
        // the swell: white, blown up like a balloon -- and it bursts
        _popT += dt;
        float k = Mathf.Clamp(_popT / Mathf.Max(0.02f, CopyPopSwell), 0f, 1f);
        Scale = Vector3.One * Mathf.Lerp(1f, Mathf.Max(1f, CopyPopSize), k * k);
        if (k >= 1f) Pop();
    }
    /// <summary>It POPS: gone in a flash, its puffs and its stars, the pop, the camera kicked. Its effects are its own children: the node is
    /// freed once they are out.</summary>
    private void Pop()
    {
        Vector3 at = BodyPoint + Vector3.Up * 1.5f;
        _popped = true; State = Phase.Gone; Scale = Vector3.One; Position = _panicHome; SetFlash(false);
        if (_model != null) _model.Visible = false;
        PlaceFx();
        if (CopyPopFlash > 0f) FlashAt("CopyPopFlash", at, CopyPopFlash, 0.35f, flat: false, 0.3f, 1.3f);
        DiveBurst("CopyPopPuffs", 16, at, Vector3.Up, 180f, 4f, 8f, 2.5f, 5f, MistColor, 0.85f, 1.0, 3.5f, 0.6f);
        StarBurst("CopyPopStars", at, 14, 0.9f);
        if (_sound != null && !string.IsNullOrEmpty(CopyPopSe)) _sound.Play(CopyPopSe, CopyPopDb, Mathf.Clamp(CopyPopPitch, 0.3f, 2f));
        if (CopyPopShake > 0f) SmsCameraShake.Current?.Start(SmsCameraShake.Kind.Damage, CopyPopShake);
        var real = Original;
        if (real != null && IsInstanceValid(real)) { real._copies.Remove(this); real.CopiesPopped++; }
        _popFreeT = 1.8f;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the fake POPS at {at} ({_panicT:F2} s into its panic)");
    }
    // ---- 226: THE COLLECTOR HELD OFF -- .NET's no-GC region through his death, the Shine and the card save -------------------------------------------------
    /// <summary>226: the .NET garbage collector's pauses -- 41-45 ms each, whenever its budget (about 8 MB; the port makes about 1 MB of garbage a second
    /// in play) fills -- fell into the frame of his down and the frame the card save opened on. From the fatal hit the collector is asked for a NO-GC
    /// REGION of GcQuietMegabytes: it collects once, then (the collector's own compacting collection, under the blast and his flash) holds off until the
    /// region ends -- when control is back after the card save (a second's grace), after GcQuietMaxSeconds, or when he leaves the tree -- or until the
    /// region's bytes run out (then the collector resumes on its own: the fallback for a player who dawdles before the Shine). Off = the collector as it is.</summary>
    [Export] public bool GcQuietThroughDeath = true;
    [Export(PropertyHint.Range, "16,240,8")] public int GcQuietMegabytes = 64;
    [Export(PropertyHint.Range, "10,600,5")] public float GcQuietMaxSeconds = 120f;
    private bool _gcQuiet, _gcSawGet; private float _gcQuietT, _gcBackT = -1f; private double _gcPause0, _gcPausedInside; private int _gcCount0, _gcCollectionsInside;
    public bool GcQuietOn => _gcQuiet;
    public float GcQuietSeconds => _gcQuietT;
    /// <summary>For the drives: the collector's pause time (ms) and collections inside the region (its own first collection excluded) -- live while it
    /// is on, frozen at its end.</summary>
    public double GcQuietPausedMs => _gcQuiet ? GC.GetTotalPauseDuration().TotalMilliseconds - _gcPause0 : _gcPausedInside;
    public int GcQuietCollections => _gcQuiet ? GC.CollectionCount(0) - _gcCount0 : _gcCollectionsInside;
    private void GcQuietBegin(string why)
    {
        if (!GcQuietThroughDeath || _gcQuiet || IsCopy) return;
        if (System.Runtime.GCSettings.LatencyMode == System.Runtime.GCLatencyMode.NoGCRegion) return;
        var sw = System.Diagnostics.Stopwatch.StartNew(); bool ok = false; string note = "";
        try { ok = GC.TryStartNoGCRegion((long)GcQuietMegabytes * 1048576L); }
        catch (Exception e) { note = e.GetType().Name + ": " + e.Message; }
        _gcQuiet = ok; _gcQuietT = 0f; _gcSawGet = false; _gcBackT = -1f;
        _gcPause0 = GC.GetTotalPauseDuration().TotalMilliseconds; _gcCount0 = GC.CollectionCount(0);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: {why}: the collector's NO-GC REGION {(ok ? "begun" : "REFUSED")} ({GcQuietMegabytes} MB{(note != "" ? "; " + note : "")}) in {sw.Elapsed.TotalMilliseconds:F1} ms (its own collection first); the heap {GC.GetTotalMemory(false) / 1048576.0:F1} MB");
    }
    private void GcQuietEnd(string why)
    {
        if (!_gcQuiet) return;
        _gcPausedInside = GC.GetTotalPauseDuration().TotalMilliseconds - _gcPause0; _gcCollectionsInside = GC.CollectionCount(0) - _gcCount0;
        _gcQuiet = false;
        bool still = System.Runtime.GCSettings.LatencyMode == System.Runtime.GCLatencyMode.NoGCRegion;
        if (still) { try { GC.EndNoGCRegion(); } catch (InvalidOperationException) { still = false; } }
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: {why}: the collector's no-GC region {(still ? "ended" : "had ENDED ON ITS OWN (its bytes ran out)")} after {_gcQuietT:F1} s -- {GcQuietCollections} collection(s) and {GcQuietPausedMs:F0} ms of pauses inside it; the heap {GC.GetTotalMemory(false) / 1048576.0:F1} MB");
    }
    private void GcQuietTick(float dt)
    {
        if (!_gcQuiet) return;
        _gcQuietT += dt;
        if (System.Runtime.GCSettings.LatencyMode != System.Runtime.GCLatencyMode.NoGCRegion) { GcQuietEnd("the budget passed"); return; }
        if (_gcQuietT > GcQuietMaxSeconds) { GcQuietEnd($"{GcQuietMaxSeconds:F0} s"); return; }
        var m = M(); if (m == null) return;
        if (m.SmsShineDemoRunning) { _gcSawGet = true; _gcBackT = -1f; return; }
        bool cardOpen = SmsCardSave.Current != null && SmsCardSave.Current.IsOpen;
        if (_gcSawGet && !cardOpen && m.stateOfMario != Mario.MarioState.shineGet) { if (_gcBackT < 0f) _gcBackT = 0f; _gcBackT += dt; if (_gcBackT >= 1f) GcQuietEnd("control back after the card save"); }
    }
    // ---- 191: THE MOCK -- a copy hit laughs it off ------------------------------------------------------------------------------------------------
    private float _mockT; private int _mockYawSign = 1;
    /// <summary>191, for the drives: the mocks this copy has given; the lowest its opacity dipped through the last.</summary>
    public int MocksGiven { get; private set; }
    public float MockOpacityMin { get; private set; } = 1f;
    /// <summary>The bomb burst on this copy: it laughs it off. The laugh clip and the cackle, the crown flaring its colour; the rock, the bob and the see-through run in MockTick.</summary>
    private void BeginMock(SmsBombBoo by)
    {
        State = Phase.Mock; _mockT = 0f; MocksGiven++; MockOpacityMin = _opacityShown; _mockYawSign = (_rng.NextDouble() < 0.5) ? -1 : 1;
        Position = _home; Rotation = new Vector3(0f, _yaw, 0f);
        SetFlash(false); _splitFlashT = 0f;
        PlayClip(BckLaugh);
        if (_sound != null && !string.IsNullOrEmpty(CopyMockSe)) _sound.Play(CopyMockSe, LaughDb);
        SetCrownGlow(CopyCrownColor, 1.5f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: HIT by {by?.Name ?? "?"} -- a COPY: it LAUGHS IT OFF (no flinch; its hit {CopyHitsTaken}), see-through to {CopyMockOpacity} of its solid for {CopyMockSeconds:F1} s, then {(CopyMockTeleports ? "off to another spot" : "the wait")}");
        if (Original != null) Original.EmitSignal(SignalName.CopyHit, this);
    }
    private void MockTick(float dt)
    {
        _mockT += dt;
        float k = Mathf.Clamp(_mockT / Mathf.Max(0.05f, CopyMockSeconds), 0f, 1f), ease = 1f - k;
        // see-through: the body PHASES -- flickering between solid and CopyMockOpacity at CopyMockFlickerHz, deepest at the middle, solid again by the end (a steady dim read
        // as a dark grey blob against the black sky: white at 0.3 over black IS grey; the flicker reads as a ghost)
        float dip = MathF.Sin(MathF.PI * k) * (CopyMockFlickerHz > 0f ? 0.5f + 0.5f * MathF.Sin(_mockT * MathF.Tau * CopyMockFlickerHz - MathF.PI * 0.5f) : 1f);
        float o = _opacitySolid - (_opacitySolid - Mathf.Min(_opacitySolid, CopyMockOpacity)) * dip;
        SetOpacity(o); if (o < MockOpacityMin) MockOpacityMin = o;
        float roll = Mathf.DegToRad(CopyMockRockDeg) * MathF.Sin(_mockT * MathF.Tau * 3f) * ease * _mockYawSign;      // the mocking rock, dying out
        Rotation = new Vector3(0f, _yaw, roll);
        Position = _home + Vector3.Up * (CopyMockBob * MathF.Abs(MathF.Sin(_mockT * MathF.Tau * 2f)) * ease);          // the bob
        SetCrownGlow(CopyCrownColor, 1.5f * ease);
        _crownMat?.SetShaderParameter("opacity", Mathf.Lerp(_opacitySolid, 1f, _crownGlowK) * (o / Mathf.Max(0.01f, _opacitySolid)));   // the crown phases with the body (SetCrownGlow leaves it solid)
        if (k >= 1f) EndMock();
    }
    private void EndMock()
    {
        SetOpacity(_opacitySolid); Rotation = new Vector3(0f, _yaw, 0f); Position = _home; SetCrownGlow(_crownGlowColor, 0f);   // SetCrownGlow puts the crown's opacity back
        if (UltimateNow != null && UltimateNow.Running) { State = Phase.Ultimate; PlayClip(BckWait); UltimateNow.Rejoin(this); if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the mock is over -- back into the ultimate"); return; }   // 313: hit in the ultimate, a fake laughs it off where it is and goes back in
        if (CopyMockTeleports)                                                                                          // 178's reset: off to another spot, a full gap there
        {
            _afterHit = true; _moveIsLick = false; _moveIsRing = false; State = Phase.Vanish; _fadeT = 0f; MovesMade++;
            if (!string.IsNullOrEmpty(TeleportClip)) PlayClip(TeleportClip);
            if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the mock is over -- vanishes to another spot");
        }
        else { EnterWait(NextGap()); if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the mock is over -- the wait, the next move in {_gapT:F1} s"); }
    }
    // ---- 192: the hits drawn ------------------------------------------------------------------------------------------------------------------------
    private MeshInstance3D _marioHitBox;
    /// <summary>192, for the drives: Mario's cylinder is drawn now.</summary>
    public bool MarioHitBoxShown => _marioHitBox != null && IsInstanceValid(_marioHitBox) && _marioHitBox.Visible;
    /// <summary>ShowHitBoxes: Mario's damage cylinder (the game's 42 u across, 130 u tall from his feet) drawn green where he stands; the walls and the breath draw their own.</summary>
    private void HitBoxTick()
    {
        if (!ShowHitBoxes) { if (_marioHitBox != null && IsInstanceValid(_marioHitBox)) _marioHitBox.Visible = false; return; }
        var m = M(); if (m == null) return;
        float r = SmsParams.Mario.DamageRadius / U, h = SmsParams.Mario.DamageHeight / U;
        if (_marioHitBox == null || !IsInstanceValid(_marioHitBox))
        {
            var mat = new StandardMaterial3D { Transparency = BaseMaterial3D.TransparencyEnum.Alpha, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, DisableReceiveShadows = true, AlbedoColor = new Color(0.2f, 1f, 0.3f, 0.3f), RenderPriority = 3 };
            _marioHitBox = new MeshInstance3D { Name = "MarioHitBox", TopLevel = true, Mesh = new CylinderMesh { TopRadius = r, BottomRadius = r, Height = h, RadialSegments = 24, Rings = 1 }, MaterialOverride = mat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(_marioHitBox);
        }
        _marioHitBox.Visible = true;
        _marioHitBox.GlobalTransform = new Transform3D(Basis.Identity, m.GlobalPosition + Vector3.Up * (h * 0.5f));
    }
    private void AbortLick() { _lickStage = -1; _lickClipEnded = false; }
    private void AbortSmash() { SetCrownGlow(_crownGlowColor, 0f); _smashClipEnded = false; }
    private void AbortLightning() { if (_lightning != null && IsInstanceValid(_lightning)) _lightning.Cancel(); _lightning = null; SetCrownGlow(_crownGlowColor, 0f); }
    private void AbortWind() { if (_wind != null && IsInstanceValid(_wind)) _wind.Cancel(); _wind = null; SetCrownGlow(_crownGlowColor, 0f); }
    private void AbortFireballs() { if (_fireballs != null && IsInstanceValid(_fireballs)) _fireballs.Cancel(); _fireballs = null; if (_fireClipHeld && _anim != null) { _anim.Play(); _fireClipHeld = false; } SetCrownGlow(_crownGlowColor, 0f); }
    private void AbortBreath() { if (_breath != null && IsInstanceValid(_breath)) _breath.Cancel(); _breath = null; if (_breathClipHeld && _anim != null) { _anim.Play(); _breathClipHeld = false; } SetCrownGlow(_crownGlowColor, 0f); }
    private void SetCrown(Vector3 c) { _crownNow = c; _crownMat?.SetShaderParameter("crown_c0", c); }
    /// <summary>165: the crown SHINES <paramref name="color"/> by <paramref name="k"/> (0 = its own yellow, dark; over 1 = the activation flash): the shader's
    /// shine term, the colour register toward the colour, the sparkles, the faint halo.</summary>
    private void SetCrownGlow(Color color, float k)
    {
        _crownGlowColor = color; _crownShineK = Mathf.Clamp(k, 0f, 2f); _crownGlowK = Mathf.Min(_crownShineK, 1f);
        var c = new Vector3(color.R, color.G, color.B);
        SetCrown(_crownRest.Lerp(c, _crownGlowK));
        _crownMat?.SetShaderParameter("crown_glow", c); _crownMat?.SetShaderParameter("crown_glow_k", _crownShineK * CrownShine);
        _crownMat?.SetShaderParameter("opacity", Mathf.Lerp(_opacitySolid, 1f, _crownGlowK));                 // solid while it shines
        bool on = _crownGlowK > 0.02f && State != Phase.Hidden && State != Phase.Gone;
        if (_crownGlow != null)
        {
            _crownGlow.Visible = on;
            if (_crownGlowMat != null) _crownGlowMat.AlbedoColor = new Color(color.R, color.G, color.B, Mathf.Clamp(_crownGlowK * CrownGlowStrength, 0f, 1f));
        }
        if (_crownSpark != null)
        {
            if (on && !_crownSpark.Emitting) { _crownSpark.GlobalPosition = CrownFxPoint; _crownSpark.Restart(); }
            _crownSpark.Visible = on; _crownSpark.Emitting = on;
            if (_crownSparkMat != null) _crownSparkMat.Color = new Color(color.R, color.G, color.B, 1f);
        }
    }
    /// <summary>jnt_crown's place in the world (the crown's light sits there), else a little over the body joint.</summary>
    public Vector3 CrownPoint => _skel != null && _bCrown >= 0 ? _skel.GlobalTransform * _skel.GetBoneGlobalPose(_bCrown).Origin : BodyPoint + Vector3.Up * 3f;
    private void SetFlash(bool on)
    {
        _flashOn = on;
        foreach (var m in _mats)
        {
            m.SetShaderParameter("tint", on ? new Vector3(HurtFlash.R, HurtFlash.G, HurtFlash.B) : new Vector3(1f, 1f, 1f));
            m.SetShaderParameter("mask_k", on ? 1f : 0f);
        }
    }
    private void SetOpacity(float o)
    {
        _opacityShown = o;
        foreach (var m in _mats) m.SetShaderParameter("opacity", m == _teethMat && TeethHidden ? 0f : o);   // 178: a copy's tell may be its missing fangs
    }
    /// <summary>178: the copy's tell -- its crown's rest colour (every glow lerps from it) and its fangs.</summary>
    private void ApplyTell()
    {
        if (!IsCopy) return;
        if (CopyTell == Tell.Crown || CopyTell == Tell.CrownAndTeeth)
        {
            _crownRest = new Vector3(CopyCrownColor.R, CopyCrownColor.G, CopyCrownColor.B); SetCrown(_crownRest);
            _crownMat?.SetShaderParameter("crown_recolor", 1f);   // the sheet's gold strip read as brightness alone, so the colour above sets the crown's hue (BossTelesaToon.gdshaderinc)
        }
        if (TeethHidden) _teethMat.SetShaderParameter("opacity", 0f);
    }

    // ------------------------------------------------------------------------------------------------------------------ 162: the moves
    /// <summary>A move: he vanishes (the hide clip under the fade), to arrive in front of Mario for the lick, or (by RepositionChance, or when told) at another spot.</summary>
    private void StartMove(bool? lick = null)
    {
        if (M() == null) { _gapT = 0.5f; return; }
        _moveIsRing = false;                                                                                              // (311: a new move: no ring's hop is under way)
        // 313: THE ULTIMATE -- in the final phase, once a fight: by chance each move, and for certain at the hit points it is forced at (or in its test fight)
        // (319: in the showcase a special is ready only when a hit is owed one -- then it is his move for certain; the chance is not rolled)
        if (!lick.HasValue && UltimateReady && (_ultTestDue || ShowcaseFight || Hp <= UltimateForceAtHp || _rng.NextDouble() < UltimateChance) && BeginUltimate()) return;
        // 317: THE DUO -- in phase 2, once a fight, by the same rule: by chance each move, and for certain at the hit points it is forced at (or in its test fight)
        if (!lick.HasValue && DuoReady && (_duoTestDue || ShowcaseFight || Hp <= DuoForceAtHp || _rng.NextDouble() < DuoChance) && BeginUltimate(duo: true)) return;
        // 331: THE SOLO -- phase 1's Boo Snake, once a fight: owed from the hit that leaves him SoloAtHp (it begins out of that hit's tumble; here if it could not), or in its test fight
        if (!lick.HasValue && SoloReady && SoloDue && BeginUltimate(solo: true)) return;
        Move pick = lick.HasValue ? (lick.Value ? Move.Lick : Move.Hop) : PickMove();
        if (!lick.HasValue && SlotFirstDue) pick = Move.SlotThrow;                                                        // 285: his first move, every fight
        if (pick == Move.Volley && VolleyRing && !IsCopy && !MiddleFree())                                                // 311: the ring is made over the middle -- a copy busy there: another move this time
        {
            for (int i = 0; i < 8 && pick == Move.Volley; i++) pick = PickMove();
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the arena's middle is taken by a copy at work -- no ring now: {pick}{(pick == Move.Volley ? " all the same (nothing else to pick): the volley where he stands" : "")}");
        }
        LastMove = pick;
        if (ShowcaseFight && !IsCopy) ShowcaseTook(pick);                                                                 // 319: this one is off the showcase's list
        if (pick == Move.SlotThrow) { BeginSlotThrow(); return; }
        if (pick == Move.Smash) { BeginSmash(); return; }
        if (pick == Move.Lightning) { BeginLightning(); return; }
        if (pick == Move.Breath) { BeginBreath(); return; }
        if (pick == Move.Fireballs) { BeginFireballs(); return; }
        if (pick == Move.Volley) { BeginVolley(); return; }
        if (pick == Move.Ambush) { BeginAmbush(); return; }
        if (pick == Move.Circle) { BeginCircle(); return; }
        if (pick == Move.Wind) { BeginWind(); return; }
        _moveIsLick = pick == Move.Lick;
        AbortLick();
        State = Phase.Vanish; _fadeT = 0f; MovesMade++;
        if (!string.IsNullOrEmpty(TeleportClip)) PlayClip(TeleportClip);
        if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: vanishes from {GlobalPosition} ({(_moveIsLick ? "for the LICK" : "to another spot")})");
    }
    // ---- 319: THE SHOWCASE -- every attack once, for a video (ShowcaseFight) -------------------------------------------------------------------------------
    /// <summary>The attacks the showcase has still to show this time round, in order (empty: the list is read afresh at the next pick); the attack of
    /// his own under way, taken off it; and whether a special -- the duo's in phase 2, the ultimate's in the final phase -- is owed for a hit.</summary>
    private readonly List<Move> _showBag = new(); private Move _showNow = Move.None; private bool _showSpecialDue;
    /// <summary>319, for the drives: the showcase's list as it stands, and whether a special is owed.</summary>
    public string ShowcaseLeft => string.Join(",", _showBag);
    public bool ShowcaseSpecialDue => _showSpecialDue;
    private static readonly char[] ShowcaseSeparators = { ',', ';', ' ' };
    /// <summary>Whether the showcase may do this attack at all: it is one of his own and it is switched on.</summary>
    private bool ShowcaseIsOn(Move mv) => mv switch
    {
        Move.Lick => true,
        Move.Smash => SmashOn && SmashScene != null,
        Move.Lightning => LightningOn,
        Move.Breath => BreathOn,
        Move.Fireballs => FireballsOn,
        Move.Wind => WindOn,
        Move.Volley => VolleyOn,
        Move.Ambush => AmbushOn,
        Move.Circle => CircleOn,
        Move.SlotThrow => SlotThrowOn,
        _ => false
    };
    /// <summary>... and whether he can do it NOW: the ring needs the arena's middle free of a fake at work, and there is one Boo circle and one slot
    /// machine at a time. One that cannot be done now keeps its place in the list; the next that can is done.</summary>
    private bool ShowcaseCanNow(Move mv) => ShowcaseIsOn(mv) && mv switch
    {
        Move.Volley => !VolleyRing || MiddleFree(),
        Move.Circle => Circle == null,
        Move.SlotThrow => SlotThrow == null,
        _ => true
    };
    /// <summary>The list read afresh from ShowcaseOrder: every name that is an attack of his and switched on, in the order written.</summary>
    private void ShowcaseRefill()
    {
        _showBag.Clear();
        foreach (var word in (ShowcaseOrder ?? "").Split(ShowcaseSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Enum.TryParse(word, true, out Move mv) || !Enum.IsDefined(typeof(Move), mv) || mv == Move.None || mv == Move.Hop || mv == Move.Ultimate)
            { GD.PushWarning($"[SMS kingboo] {Name}: ShowcaseOrder names '{word}', which is not an attack of his -- passed over (Lick, Smash, Lightning, Breath, Fireballs, Wind, Volley, Ambush, Circle, SlotThrow)"); continue; }
            if (ShowcaseIsOn(mv)) _showBag.Add(mv);
        }
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHOWCASE's list is read afresh: {(_showBag.Count > 0 ? ShowcaseLeft : "nothing in it that is switched on -- his attacks by their weights")}");
    }
    /// <summary>The showcase's next attack: the first on the list that he can do now (the list read afresh when it has run out). None = nothing on it
    /// can be done now. The attack stays on the list till StartMove has settled on it (ShowcaseTook).</summary>
    private Move ShowcaseNext()
    {
        if (_showBag.Count == 0) ShowcaseRefill();
        foreach (var mv in _showBag) if (ShowcaseCanNow(mv)) return mv;
        return Move.None;
    }
    /// <summary>His move is settled: an attack is under way and comes off the list (a teleport is no attack).</summary>
    private void ShowcaseTook(Move pick)
    {
        _showNow = pick == Move.Hop || pick == Move.None ? Move.None : pick;
        if (_showNow == Move.None) return;
        int i = _showBag.IndexOf(pick);
        if (i >= 0) _showBag.RemoveAt(i);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHOWCASE: {pick}{(i >= 0 ? "" : " (not from its list)")} -- still to show this time round: {(_showBag.Count > 0 ? ShowcaseLeft : "nothing, the list is through")}");
    }
    /// <summary>The real one is hit. An attack of his own that the hit CUT SHORT goes back to the head of the list, to be seen whole (a lick whose
    /// whip is already past is seen; an ambush can only be hit once he is up out of the floor, so it is seen too). And from phase 2 on the hit is
    /// owed a special: the duo's or the ultimate's, as his hit points say.</summary>
    private void ShowcaseHit(Phase was, int lickStage)
    {
        bool cut = _showNow != Move.None && was switch
        {
            Phase.Lick => _showNow == Move.Lick && lickStage < 2,
            Phase.Smash => _showNow == Move.Smash,
            Phase.Lightning => _showNow == Move.Lightning,
            Phase.Breath => _showNow == Move.Breath,
            Phase.Fireballs => _showNow == Move.Fireballs,
            Phase.Wind => _showNow == Move.Wind,
            Phase.Volley => _showNow == Move.Volley,
            Phase.Circle => _showNow == Move.Circle,
            Phase.SlotThrow => _showNow == Move.SlotThrow,
            _ => false
        };
        if (cut) _showBag.Insert(0, _showNow);
        _showSpecialDue = Hp > 0 && Hp <= Math.Max(DuoFromHp, UltimateFromHp);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SHOWCASE: hit with {Hp} hit point(s) left{(cut ? $" -- the {_showNow} was cut short: it comes again next" : "")}{(_showSpecialDue ? " -- a special is owed for it" : "")}");
        _showNow = Move.None;
    }
    /// <summary>The kind of the showcase's next special: ShowcaseSpecials' names in turn, round again after the last -- those of them that are this
    /// one's (each phase has kinds of its own, so phase 2 goes Stomp, Wall, Bolts and the final phase BigOne, Painting, Giant); every kind it
    /// has when the list names none of them.</summary>
    private SpecialKinds ShowcaseKind(int made, bool duo)
    {
        var mine = duo ? DuoKindsAll : UltimateKindsAll;
        var kinds = new List<SpecialKinds>();
        foreach (var word in (ShowcaseSpecials ?? "").Split(ShowcaseSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Enum.TryParse(word, true, out SpecialKinds k) || !Enum.IsDefined(typeof(SpecialKinds), k) || k == SpecialKinds.None)
            { GD.PushWarning($"[SMS kingboo] {Name}: ShowcaseSpecials names '{word}', which is not a kind -- passed over (Stomp, Wall, Bolts, BigOne, Painting, Giant)"); continue; }
            if (Array.IndexOf(mine, k) >= 0) kinds.Add(k);
        }
        if (kinds.Count == 0) kinds.AddRange(mine);
        return kinds[Math.Max(0, made) % kinds.Count];
    }
    /// <summary>The doc's near-random pick: a hop by RepositionChance, else an attack by its weight among those that are on.</summary>
    private Move PickMove()
    {
        if (IsCopy)                                                                                        // 177: a copy only THROWS -- the lava balls, the breath -- or moves off
        {
            float cf = CopyFireballs && FireballsOn ? Mathf.Max(0f, FireballWeight) : 0f, cb = CopyBreath && BreathOn ? Mathf.Max(0f, BreathWeight) : 0f, cv = CopyVolley && VolleyOn ? Mathf.Max(0f, VolleyWeight) : 0f;   // 200: the volley, when a copy may
            if (cf + cb + cv <= 0f || _rng.NextDouble() < Mathf.Max(RepositionChance, CopyRepositionChance)) return Move.Hop;   // 196: a copy mostly TELEPORTS about (0.3 before)
            float rc = (float)_rng.NextDouble() * (cf + cb + cv);
            return rc < cf ? Move.Fireballs : rc < cf + cb ? Move.Breath : Move.Volley;
        }
        if (_rng.NextDouble() < RepositionChance) return Move.Hop;
        if (ShowcaseFight) { var shown = ShowcaseNext(); if (shown != Move.None) return shown; }                    // 319: the showcase's next attack (none of its list can be done now: the pick by weight below)
        float wl = Mathf.Max(0f, LickWeight), ws = SmashOn && SmashScene != null ? Mathf.Max(0f, SmashWeight) : 0f, wg = LightningOn ? Mathf.Max(0f, LightningWeight) : 0f, wb = BreathOn ? Mathf.Max(0f, BreathWeight) : 0f, wf = FireballsOn ? Mathf.Max(0f, FireballWeight) : 0f, ww = WindOn ? Mathf.Max(0f, WindWeight) : 0f, wv = VolleyOn ? Mathf.Max(0f, VolleyWeight) : 0f;
        float wa = AmbushOn ? Mathf.Max(0f, AmbushWeight) : 0f, wc = CircleOn && Circle == null ? Mathf.Max(0f, CircleWeight) : 0f;   // 201: one circle at a time
        float wt = SlotThrowOn && SlotThrow == null ? Mathf.Max(0f, SlotThrowWeight) : 0f;                                             // 285: one machine at a time (0 by default: the throw is his opener alone)
        float sum = wl + ws + wg + wb + wf + ww + wv + wa + wc + wt;
        if (sum <= 0f) return Move.Lick;
        float r = (float)_rng.NextDouble() * sum;
        if (r < wl) return Move.Lick;
        if (r < wl + ws) return Move.Smash;
        if (r < wl + ws + wg) return Move.Lightning;
        if (r < wl + ws + wg + wb) return Move.Breath;
        if (r < wl + ws + wg + wb + wf) return Move.Fireballs;
        if (r < wl + ws + wg + wb + wf + ww) return Move.Wind;
        if (r < wl + ws + wg + wb + wf + ww + wv) return Move.Volley;
        if (r < wl + ws + wg + wb + wf + ww + wv + wa) return Move.Ambush;
        if (r < wl + ws + wg + wb + wf + ww + wv + wa + wc) return Move.Circle;
        return Move.SlotThrow;
    }
    /// <summary>164: the smash, where he stands: the laugh clip and its voice, the crown pulsing white through the tell, then the Boolossus over Mario.</summary>
    private void BeginSmash()
    {
        State = Phase.Smash; _smashT = 0f; _smashLaunched = false; _smashClipEnded = false; _smashLaunchedCount = 0; _smashNextAt = SmashTellSeconds; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; SmashesMade++; Position = _home;
        var m0 = M();
        _smashBaseAngle = SmashFromKingBoo && m0 != null ? MathF.Atan2(GlobalPosition.X - m0.GlobalPosition.X, GlobalPosition.Z - m0.GlobalPosition.Z) : (float)(_rng.NextDouble() * Math.Tau);
        _smashOwn = OwnStretch(SmashOwnClip, "", "up", SmashTellSeconds);                                                                   // 301: the tell: he rears up, calling them
        if (!_smashOwn) PlayClip(SmashClip);
        if (_sound != null && !string.IsNullOrEmpty(SmashSe)) _sound.Play(SmashSe);
        SetCrownGlow(SmashCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: SMASH {SmashesMade} -- the crown glows {SmashCrownColor} ({SmashCount} Boolossi from {SmashTellSeconds:F2} s, {SmashStagger:F2} s apart)");
        EmitSignal(SignalName.SmashStarted);
    }
    private void SmashTick(float dt)
    {
        _smashT += dt;
        FaceTick(dt);
        // the crown: the activation FLASH (and one at each launch), else the shine pulsing -- quicker and quicker through the tell, then at its quickest
        _crownFlashT -= dt;
        if (_smashT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(SmashCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_smashT / Mathf.Max(0.1f, SmashTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(SmashCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (_smashLaunchedCount < SmashCount)
        {
            if (_smashT >= _smashNextAt)
            {
                var m = M();
                if (m == null || SmashScene == null) { EndSmash(); return; }
                int i = _smashLaunchedCount;
                float ang = _smashBaseAngle + Mathf.DegToRad(SmashSpreadDeg) * i;
                _lastApproach = new Vector3(MathF.Sin(ang), 0f, MathF.Cos(ang));
                var b = SmashScene.Instantiate<SmsBoolossus>(); b.Name = $"Boolossus{SmashesMade}_{i + 1}"; b.DebugPrint = DebugPrint;
                (GetTree().CurrentScene ?? GetParent()).AddChild(b);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                b.Landed += hit => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; if (hit) SmashHits++; if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: a Boolossus has landed -- {(hit ? "ON Mario" : "a miss")}"); EmitSignal(SignalName.Smashed, hit); };
                b.Begin(m, fy, _lastApproach);
                _boolossus = b; _smashLaunched = true; _smashLaunchedCount++; _smashNextAt += SmashStagger;
                _crownFlashT = CrownFlashSeconds * 0.7f;
                if (_smashOwn)                                                                                                               // 301: he CASTS it down at Mario -- and up again for the next, or down into his wait after the last
                {
                    if (_smashLaunchedCount >= SmashCount) OwnStretch(SmashOwnClip, "last", "", SmashWatchSeconds);
                    else OwnStretch(SmashOwnClip, "up", "back", SmashStagger);
                    SmashCasts++;
                }
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: Boolossus {_smashLaunchedCount} of {SmashCount} dives in from {_lastApproach} at Mario {m.GlobalPosition}");
            }
        }
        else if (_smashT >= _smashNextAt - SmashStagger + SmashWatchSeconds || _smashClipEnded) EndSmash();
    }
    private bool _smashOwn;
    /// <summary>301, for the drives: how many times his own clip has cast a Boolossus down.</summary>
    public int SmashCasts { get; private set; }
    /// <summary>166: the lightning -- the crown red through the tell, then the three squeezes about Mario, watched to their end.</summary>
    private void BeginLightning()
    {
        State = Phase.Lightning; _lightningT = 0f; _lightningWatchT = 0f; _lightningLaunched = false; _lightningDone = false; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; LightningsMade++; Position = _home;
        _lightningBeat = -1;
        _lightningOwn = OwnStretch(LightningOwnClip, "", "wide", LightningTellSeconds);                                                  // 300: the tell (the clap swells wide; 309's chomp gapes; 310's jolt goes stiff)
        if (!_lightningOwn) PlayClip(LightningClip);
        if (_sound != null && !string.IsNullOrEmpty(LightningSe)) _sound.Play(LightningSe);
        SetCrownGlow(LightningCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: LIGHTNING {LightningsMade} -- the crown glows {LightningCrownColor} (the walls in {LightningTellSeconds:F2} s)");
        EmitSignal(SignalName.LightningStarted);
    }
    private void LightningTick(float dt)
    {
        _lightningT += dt;
        FaceTick(dt);
        _crownFlashT -= dt;
        if (_lightningT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(LightningCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_lightningT / Mathf.Max(0.1f, LightningTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(LightningCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_lightningLaunched)
        {
            if (_lightningT >= LightningTellSeconds)
            {
                var m = M();
                if (m == null) { EndLightning(); return; }
                var l = new SmsGhostLightning { Name = $"GhostLightning{LightningsMade}", DebugPrint = DebugPrint, WallLength = WallLength, WallHeight = WallHeight, WallGap = WallGap, WallSpeed = WallSpeed, SqueezeCount = SqueezeCount, WarnSeconds = WarnSeconds, SqueezePause = SqueezePause, SqueezeTurnDeg = SqueezeTurnDeg, OneShockPerAttack = OneShockPerAttack, WallHitTopK = WallHitTopK, ShowHitBox = ShowHitBoxes };   // 192
                (GetTree().CurrentScene ?? GetParent()).AddChild(l);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                l.Squeezed += hit => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; if (hit) LightningHits++; _crownFlashT = CrownFlashSeconds * 0.7f; EmitSignal(SignalName.LightningSqueezed, hit); };
                l.Finished += () => _lightningDone = true;
                l.Begin(m, fy);
                _lightning = l; _lightningLaunched = true; _crownFlashT = CrownFlashSeconds;
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the lightning is out about Mario at {m.GlobalPosition}");
            }
        }
        else if (_lightningDone) { _lightningWatchT += dt; if (_lightningWatchT >= LightningWatchSeconds) EndLightning(); }   // the walls are done: a breath, then the wait
        if (_lightningOwn && _lightningLaunched && _lightning != null && IsInstanceValid(_lightning))                           // 300: his body on the walls' beats
        {
            int beat = (int)_lightning.State * 100 + _lightning.Squeeze;
            if (beat != _lightningBeat)
            {
                _lightningBeat = beat;
                switch (_lightning.State)
                {
                    case SmsGhostLightning.Phase.Warn: OwnStretch(LightningOwnClip, "wide", "set", WarnSeconds); break;                                              // they stand: he draws back
                    case SmsGhostLightning.Phase.Close: OwnStretch(LightningOwnClip, "set", "clap", WallGap / Mathf.Max(0.1f, 2f * WallSpeed)); break;             // they close: he shuts as they meet (the clap; 309: the bite; 310: the strike snaps him tall)
                    case SmsGhostLightning.Phase.Meet:
                        if (_lightning.Squeeze < SqueezeCount) OwnStretch(LightningOwnClip, "clap", "open", 0.15f + SqueezePause);                                   // the flash and the pause: open again
                        else OwnStretch(LightningOwnClip, "clap_out", "", 0.15f + LightningWatchSeconds);                                                              // the last one: down into his wait's pose by the time the wait takes over
                        LightningClaps++;
                        break;
                }
            }
        }
    }
    private float _lightningWatchT; private bool _lightningOwn; private int _lightningBeat = -1;
    /// <summary>300, for the drives: how many times his own clip has clapped shut with the walls.</summary>
    public int LightningClaps { get; private set; }
    private void EndLightning()
    {
        SetCrownGlow(_crownGlowColor, 0f); _lightning = null; _lightningWatchT = 0f;
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the lightning ({LightningHits} shock{(LightningHits == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    /// <summary>167: the breath -- the crown frosty blue through the tell as the spit clip rears his head, the body turning from Mario toward the side the sweep
    /// starts from, then the thrust (the clip held at it) and the cold out of the mouth sweeping across (SmsGhostBreath) with the body turning with it;
    /// BreathWatchSeconds after the sweep, the wait. The cold rolls on on its own.</summary>
    private void BeginBreath()
    {
        State = Phase.Breath; _breathT = 0f; _breathWatchT = 0f; _breathLaunched = false; _breathSwept = false; _breathClipHeld = false; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; BreathsMade++; Position = _home;
        FaceNow(); _breathYawCentre = _yaw;
        _breathSide = SmsGhostBreath.SideFor(SweepWay, _breathYawCentre, _rng);
        _breathSpent = false;
        _breathOwn = OwnStretch(BreathOwnClip, "", "blow", BreathTellSeconds);                                                              // 306: the tell: he draws it in, swelling, and lunges -- landing as the cold leaves
        if (!_breathOwn)
        {
            PlayClip(BreathClip);
            if (_anim != null && BreathTellSeconds > 0.05f) _anim.SpeedScale *= Mathf.Clamp(BreathHoldFrame / 60f / BreathTellSeconds, 0.2f, 4f);   // the thrust lands at the tell's end
        }
        SetCrownGlow(BreathCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: BREATH {BreathsMade} -- the crown glows {BreathCrownColor} (the cold in {BreathTellSeconds:F2} s, sweeping from Mario's {(_breathSide > 0 ? "left" : "right")})");
        EmitSignal(SignalName.BreathStarted);
    }
    private void BreathTick(float dt)
    {
        _breathT += dt;
        _crownFlashT -= dt;
        if (_breathT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(BreathCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_breathT / Mathf.Max(0.1f, BreathTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(BreathCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_breathLaunched)
        {
            // the wind-up: facing Mario through the first part of the tell, then turning toward the side the sweep starts from (the tell shows the way)
            float k = Mathf.Clamp(_breathT / Mathf.Max(0.1f, BreathTellSeconds), 0f, 1f);
            if (k < 0.4f) { FaceTick(dt); _breathYawCentre = _yaw; }
            else { float s = Mathf.SmoothStep(0f, 1f, (k - 0.4f) / 0.6f); _yaw = Mathf.LerpAngle(_breathYawCentre, _breathYawCentre - _breathSide * Mathf.DegToRad(SweepDeg) * 0.5f, s); Rotation = new Vector3(0f, _yaw, 0f); }
            if (_breathT >= BreathTellSeconds)
            {
                var m = M();
                if (m == null) { EndBreath(); return; }
                float fyAim = FloorUnder(m.GlobalPosition); if (float.IsNaN(fyAim)) fyAim = m.GlobalPosition.Y;
                BreathDownDegUsed = BreathAimFloorAt > 0f ? Mathf.RadToDeg(MathF.Atan2(Mathf.Max(0.1f, MouthPoint.Y - fyAim), BreathAimFloorAt)) : BreathDownDeg;   // 173: the floor met BreathAimFloorAt out
                var b = new SmsGhostBreath { Name = $"GhostBreath{BreathsMade}", DebugPrint = DebugPrint, SweepDeg = SweepDeg, SweepSeconds = SweepSeconds / ThrowSpeedScale, SweepWay = SweepWay, DownDeg = BreathDownDegUsed, BreathSpeed = BreathSpeed * ThrowSpeedScale, PuffSeconds = PuffSeconds, PuffSizeStart = PuffSizeStart, PuffSizeEnd = PuffSizeEnd, HitHeight = BreathHitHeight, FreezeSeconds = FreezeSeconds, OneFreezePerAttack = OneFreezePerAttack, ShowHitBox = ShowHitBoxes, FloorDrag = BreathFloorDrag, MouthWidth = BreathMouthWidth, MouthHeight = BreathMouthHeight, HitLanes = BreathHitLanes };   // 192 / 199
                (GetTree().CurrentScene ?? GetParent()).AddChild(b);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                b.Swept += hit => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; if (hit) BreathHits++; _breathSwept = true; _crownFlashT = CrownFlashSeconds * 0.7f; EmitSignal(SignalName.Breathed, hit); };
                b.Finished += () => { if (_breath == b) _breath = null; };
                b.Begin(m, fy, () => MouthPoint, _breathYawCentre, _breathSide);
                if (_breathOwn) { OwnStretch(BreathOwnClip, "blow", "spent", b.SweepSeconds); BreathBlows++; }                              // 306: he blows himself empty through the sweep
                float frame = ClipFrameNow(BreathClip);
                if (_anim != null && _anim.IsPlaying() && _anim.CurrentAnimation == BreathClip) { _anim.Pause(); _breathClipHeld = true; }   // the thrust held through the sweep
                _breath = b; _breathLaunched = true; _crownFlashT = CrownFlashSeconds;
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the cold is out of the mouth at {MouthPoint} (the clip held at frame {frame:F0})");
            }
        }
        else
        {
            var b = Breath;
            if (b != null && b.State == SmsGhostBreath.Phase.Blow) { _yaw = b.YawNow; Rotation = new Vector3(0f, _yaw, 0f); }   // the body turns with the sweep
            else if (_breathOwn && !_breathSpent) { _breathSpent = true; OwnStretch(BreathOwnClip, "spent", "", BreathWatchSeconds); }   // 306: the sweep over: spent, he sags and comes up into his wait
            else if (_breathClipHeld && _anim != null) { _anim.Play(); _breathClipHeld = false; }                                   // the sweep over: the clip runs on
            if (_breathSwept) { _breathWatchT += dt; if (_breathWatchT >= BreathWatchSeconds) EndBreath(); }
            else if (b == null) EndBreath();
        }
    }
    private bool _breathOwn, _breathSpent;
    /// <summary>306, for the drives: how many breaths his own clip has blown.</summary>
    public int BreathBlows { get; private set; }
    private void EndBreath()
    {
        SetCrownGlow(_crownGlowColor, 0f); _breathWatchT = 0f;
        if (_breathClipHeld && _anim != null) { _anim.Play(); _breathClipHeld = false; }
        _breath = null;   // the cold rolls on on its own
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the breath ({BreathHits} freeze{(BreathHits == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    /// <summary>168: the fireballs -- the crown red-orange through the tell as the spit clip rears, facing Mario, then the thrust (the clip held) and the volley
    /// out of the mouth (SmsFireballs, on its own); FireballWatchSeconds after the last ball leaves, the wait.</summary>
    private void BeginFireballs()
    {
        State = Phase.Fireballs; _fireT = 0f; _fireWatchT = 0f; _fireLaunched = false; _fireShot = false; _fireClipHeld = false; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; FireballVolleys++; Position = _home;
        _firePopsSeen = 0;
        _fireOwn = OwnStretch(FireballOwnClip, "", "ready", FireballTellSeconds);                                                           // 303: the tell: he crouches and swells tall, loaded
        if (!_fireOwn)
        {
            PlayClip(FireballClip);
            if (_anim != null && FireballTellSeconds > 0.05f) _anim.SpeedScale *= Mathf.Clamp(FireballHoldFrame / 60f / FireballTellSeconds, 0.2f, 4f);   // the thrust lands at the tell's end
        }
        SetCrownGlow(FireballCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: FIREBALLS {FireballVolleys} -- the crown glows {FireballCrownColor} ({FireballCount} lava balls in {FireballPops} pops from {FireballTellSeconds:F2} s, {FireballPopSeconds:F2} s apart, out of the crown)");
        EmitSignal(SignalName.FireballsStarted);
    }
    private void FireballsTick(float dt)
    {
        _fireT += dt;
        FaceTick(dt);
        _crownFlashT -= dt;
        if (_fireT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(FireballCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_fireT / Mathf.Max(0.1f, FireballTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(FireballCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_fireLaunched)
        {
            if (_fireT >= FireballTellSeconds)
            {
                var m = M();
                if (m == null) { EndFireballs(); return; }
                var f = new SmsFireballs { Name = $"Fireballs{FireballVolleys}", DebugPrint = DebugPrint, Pops = FireballPops, PerPop = FireballPerPop, PopSeconds = FireballPopSeconds / ThrowSpeedScale, LobHeight = FireballLobHeight, Scatter = FireballScatter, AimedWithin = FireballAimedWithin, RollSpeed = FireballRollSpeed * ThrowSpeedScale, Size = FireballSize, LifeSeconds = FireballSeconds, HitHeight = FireballHitHeight, DiesOnHit = FireballDiesOnHit, LandSeDb = FireballLandSeDb };
                (GetTree().CurrentScene ?? GetParent()).AddChild(f);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                Vector3 d = m.GlobalPosition - GlobalPosition; float yawTo = d.LengthSquared() > 1e-4f ? MathF.Atan2(d.X, d.Z) : _yaw;
                // 222: the fireballs live under the scene, not under him -- a copy dismissed (or him gone) while they fly is freed first, and their signals then
                // found a disposed object (ObjectDisposedException from SmsFireballs, as the volley's Boos had it): nothing to report once he is gone
                f.Shot += n => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; _fireShot = true; _crownFlashT = CrownFlashSeconds * 0.7f; EmitSignal(SignalName.FireballsShot); };
                f.Burned += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; FireballBurns++; EmitSignal(SignalName.FireballBurned); };
                f.Finished += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; int burns = f.Burns; if (_fireballs == f) _fireballs = null; EmitSignal(SignalName.FireballsDone, burns); };
                f.Begin(m, fy, () => CrownFxPoint, yawTo, _arenaCentre, _arenaRadius);                                                        // 172: out of the crown
                if (_fireOwn) FireballKick(f);                                                                                              // 303: the first pop leaves as the volley begins
                float frame = ClipFrameNow(FireballClip);
                if (_anim != null && _anim.IsPlaying() && _anim.CurrentAnimation == FireballClip) { _anim.Pause(); _fireClipHeld = true; }   // the thrust held through the volley
                _fireballs = f; _fireLaunched = true; _crownFlashT = CrownFlashSeconds;
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the lava balls pop out of the crown at {CrownFxPoint} (the clip held at frame {frame:F0})");
            }
        }
        else
        {
            var f = Fireballs;
            if (_fireOwn && f != null && f.PopsMade > _firePopsSeen) FireballKick(f);                                                     // 303: another pop has left the crown
            if (f != null && f.State == SmsFireballs.Phase.Volley) { }                                                                    // the clip held through the volley
            else if (_fireClipHeld && _anim != null) { _anim.Play(); _fireClipHeld = false; }                                   // the volley over: the clip runs on
            if (_fireShot) { _fireWatchT += dt; if (_fireWatchT >= FireballWatchSeconds) EndFireballs(); }
            else if (f == null) EndFireballs();
        }
    }
    private bool _fireOwn; private int _firePopsSeen;
    /// <summary>303, for the drives: how many pops have kicked his own clip.</summary>
    public int FireballKicks { get; private set; }
    /// <summary>303: a pop leaves the crown and KICKS him down -- and he swells for the next ("ready" .. "again", in the pops' own spacing), or comes down
    /// into his wait after the last ("last" .. the end, through his watch). The first is called as the volley begins (its first pop leaves at once), so
    /// his clip and the pops count the same seconds from the same frame -- a long frame as the balls are built does not put them out of step.</summary>
    private void FireballKick(SmsFireballs f)
    {
        _firePopsSeen++;
        if (_firePopsSeen >= f.Pops) OwnStretch(FireballOwnClip, "last", "", FireballWatchSeconds);
        else OwnStretch(FireballOwnClip, "ready", "again", f.PopSeconds);
        FireballKicks++;
    }
    private void EndFireballs()
    {
        SetCrownGlow(_crownGlowColor, 0f); _fireWatchT = 0f;
        if (_fireClipHeld && _anim != null) { _anim.Play(); _fireClipHeld = false; }
        _fireballs = null;   // the balls roll on on their own
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the fireballs ({FireballBurns} burn{(FireballBurns == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    /// <summary>200: the Bomb Boo VOLLEY, where he stands: the crown yellow through the tell as the spit clip rears, then the thrust (the clip held at it) and
    /// VolleyCount lit Bomb Boos SPAT out of the mouth (SmsBooVolley, on its own: the lob, the marks, the blasts, the dud); VolleyWatchSeconds after the last
    /// leaves, the wait (the Boos come down on their own). The Boos are the supply's scene under the supply's parent, so they are cleared with the field.</summary>
    /// <remarks>311: with VolleyRing it is the RING, made from over the arena's middle -- he teleports there first (BeginRingHop: the move is counted as
    /// he vanishes) and this is called again as he arrives (<paramref name="arrived"/>); already on the middle, it begins at once. With a copy busy
    /// on the middle (MiddleFree) it is the old volley, where he stands.</remarks>
    private void BeginVolley(bool arrived = false)
    {
        bool ring = VolleyRing && !IsCopy && (arrived || MiddleFree());
        if (ring && !arrived && Flat(GlobalPosition, _arenaCentre) > 1.5f) { BeginRingHop(); return; }
        State = Phase.Volley; _volleyT = 0f; _volleyWatchT = 0f; _volleyLaunched = false; _volleySpat = false; _volleyClipHeld = false; _pulsePhase = 0f; _crownFlashT = 0f; VolleysMade++; Position = _home;
        if (!arrived) MovesMade++;
        _volleySpitsSeen = 0; _ringNow = ring; _ringTurning = false;
        _volleyOwn = OwnStretch(VolleyOwnClip, "", "spit", VolleyTellSeconds);                                                              // 304: the tell: he rears back, blown up full, and thrusts -- landing as the first Boo leaves
        if (!_volleyOwn)
        {
            PlayClip(VolleyClip);
            if (_anim != null && VolleyTellSeconds > 0.05f) _anim.SpeedScale *= Mathf.Clamp(VolleyHoldFrame / 60f / VolleyTellSeconds, 0.2f, 4f);   // the thrust lands at the tell's end
        }
        SetCrownGlow(VolleyCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: BOMB BOO VOLLEY {VolleysMade} -- the crown glows {VolleyCrownColor} ({VolleyCount} Bomb Boos from {VolleyTellSeconds:F2} s, {VolleySpacing:F2} s apart, out of the mouth{(VolleyDud ? ", the last a dud" : "")})");
        EmitSignal(SignalName.VolleyStarted);
    }
    private void VolleyTick(float dt)
    {
        _volleyT += dt;
        if (_ringTurning) RingTurnTick(dt); else FaceTick(dt);                                                                              // 311: through the ring's spit he turns, a Boo out each share of it
        _crownFlashT -= dt;
        if (_volleyT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(VolleyCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_volleyT / Mathf.Max(0.1f, VolleyTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(VolleyCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_volleyLaunched)
        {
            if (_volleyT >= VolleyTellSeconds)
            {
                var m = M();
                if (m == null) { EndVolley(); return; }
                SmsBombBooSpawner supply = null;
                foreach (Node n in GetTree().CurrentScene?.FindChildren("*", "", true, false) ?? new Godot.Collections.Array<Node>()) if (n is SmsBombBooSpawner s) { supply = s; break; }
                PackedScene scene = supply?.BombBooScene ?? (ResourceLoader.Exists("res://assets/Sms/Rematch/BombBoo.tscn") ? GD.Load<PackedScene>("res://assets/Sms/Rematch/BombBoo.tscn") : null);
                Node parent = supply?.GetParent() ?? GetTree().CurrentScene ?? GetParent();
                bool ring = _ringNow;
                var v = new SmsBooVolley { Name = $"BooVolley{VolleysMade}", DebugPrint = DebugPrint, Count = ring ? RingN : VolleyCount, Spacing = (ring ? RingSpacing : VolleySpacing) / ThrowSpeedScale, LobHeight = ring ? RingLobHeight : VolleyLobHeight, Scatter = VolleyScatter, AimedWithin = VolleyAimedWithin, BlastRadius = ring ? RingBlastRadius : VolleyBlastRadius, BlastHeight = ring ? RingBlastHeight : VolleyBlastHeight, Dud = !ring && VolleyDud, DudSeconds = VolleyDudSeconds, DudMinFromMario = VolleyDudMinFromMario };
                if (ring)                                                                                                                   // 311: the ring -- about him, at Mario's distance, its first Boo at Mario; he turns from facing him
                {
                    Vector3 c = GlobalPosition, d = m.GlobalPosition - c; d.Y = 0f; float dist = d.Length();
                    float yaw0 = dist > 0.5f ? MathF.Atan2(d.X, d.Z) : _yaw;
                    float r = RingAtMario ? Mathf.Clamp(dist, Mathf.Max(1f, RingMinRadius), Mathf.Max(Mathf.Max(1f, RingMinRadius), RingMaxRadius)) : Mathf.Max(1f, RingRadius);
                    v.Ring = true; v.RingCentre = c; v.RingRadius = r; v.RingYaw = yaw0;
                    v.BlastFxScale = Mathf.Max(1f, RingBlastRadius / 3.5f);                                                                 // (the Boo's explosion is sized for the volley's 3.5 m)
                    v.BlastShakeScale = 0.7f;                                                                                               // (a ring's blasts come one on another: each one's shake a little less)
                    // (his facing trails a running Mario by some degrees: he is NOT snapped onto Mario's bearing here -- the turn starts from where he
                    // faces and takes the difference up as it goes, to end facing where the first Boo went)
                    _ringYaw0 = _yaw; _ringExtra = Mathf.Wrap(yaw0 - _yaw, -MathF.PI, MathF.PI); _ringSpinT = 0f; _ringTurning = true;
                    RingsMade++; RingRadiusUsed = r; RingYawUsed = yaw0;
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the RING -- {RingN} Bomb Boos {r:F1} m about him at {c} (Mario {dist:F1} m off{(RingAtMario ? "" : ", the ring's own radius")}), the first at {Mathf.RadToDeg(yaw0):F0} degrees, turning left {RingTurnSeconds:F2} s; each blast {RingBlastRadius:F1} m wide, {RingBlastHeight:F1} m high");
                }
                (GetTree().CurrentScene ?? GetParent()).AddChild(v);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                v.Spat += n => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; _volleySpat = true; _crownFlashT = CrownFlashSeconds * 0.7f; VolleyDudBoo = v.DudBoo; EmitSignal(SignalName.VolleySpat, n); };
                v.Blasted += hit => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; if (hit) VolleyHits++; EmitSignal(SignalName.VolleyBlasted, hit); };
                v.Finished += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; int hits = v.Hits; if (_volley == v) _volley = null; EmitSignal(SignalName.VolleyDone, hits); };
                v.Begin(m, fy, () => MouthPoint, _arenaCentre, _stoneRadius, scene, parent, DebugPrint);                                    // 229: the wall is the stone's edge (25.1 m), not the model's span (26.4)
                if (_volleyOwn) VolleySpit(v);                                                                                              // 304: the first Boo leaves as the volley begins
                float frame = ClipFrameNow(VolleyClip);
                if (_anim != null && _anim.IsPlaying() && _anim.CurrentAnimation == VolleyClip) { _anim.Pause(); _volleyClipHeld = true; }   // the thrust held through the spit
                _volley = v; _volleyLaunched = true; _crownFlashT = CrownFlashSeconds;
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the Bomb Boos come out of the mouth at {MouthPoint} (the clip held at frame {frame:F0}; the supply {(supply != null ? "found" : "NOT found -- the scene loaded")})");
            }
        }
        else
        {
            var v = Volley;
            if (_volleyOwn && v != null && v.SpatCount > _volleySpitsSeen) VolleySpit(v);                                              // 304: another Boo has left his mouth
            if (v != null && v.State == SmsBooVolley.Phase.Spitting) { }                                                               // the clip held through the spit
            else if (_volleyClipHeld && _anim != null) { _anim.Play(); _volleyClipHeld = false; }                                  // the spit over: the clip runs on
            if (_volleySpat) { _volleyWatchT += dt; if (_volleyWatchT >= VolleyWatchSeconds && !_ringTurning) EndVolley(); }   // (311: nor before the ring's turn has come to rest -- a slow ring's last share outlasts the watch)
            else if (v == null) EndVolley();
        }
    }
    private bool _volleyOwn; private int _volleySpitsSeen;
    private bool _moveIsRing, _ringNow, _ringTurning; private float _ringYaw0, _ringExtra, _ringSpinT;                                            // 311
    /// <summary>304, for the drives: how many Bomb Boos his own clip has spat.</summary>
    public int VolleySpits { get; private set; }
    /// <summary>311, for the drives: the rings made; the last one's radius (metres from him) and the way its first Boo went (radians, as his yaw);
    /// whether he is in the ring's turn now.</summary>
    public int RingsMade { get; private set; }
    public float RingRadiusUsed { get; private set; }
    public float RingYawUsed { get; private set; }
    public bool RingTurning => _ringTurning;
    /// <summary>311: the spot over the arena's MIDDLE (the ring's): his own height over the floor found there (his home, should no floor be found).</summary>
    private Vector3 MiddleSpot()
    {
        Vector3 p = _arenaCentre; float fy = FloorUnder(p);
        if (float.IsNaN(fy)) return _home;
        _floorAtSpot = fy; p.Y = fy + _hoverOverFloor; return p;
    }
    /// <summary>311: the ring's teleport -- he vanishes where he stands (as for any hop) to arrive over the arena's middle, where the ring begins
    /// (BeginVolley, arrived). The middle is his from now for the others' spot picking, and a copy waiting on it is sent off to another spot.</summary>
    private void BeginRingHop()
    {
        _moveIsLick = false; _moveIsRing = true; AbortLick();
        _dest = MiddleSpot();
        State = Phase.Vanish; _fadeT = 0f; MovesMade++;                                                    // (first: from here SpotNow is the middle, so a copy sent off below picks a spot clear of it)
        foreach (var c in Copies)
            if (c != null && c != this && IsInstanceValid(c) && c.State == Phase.Wait && Flat(c.GlobalPosition, _dest) < SpotMinFromBoos) c.StartMove(false);
        if (!string.IsNullOrEmpty(TeleportClip)) PlayClip(TeleportClip);
        if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: vanishes from {GlobalPosition} for the Bomb Boo RING, to the arena's middle {_dest}");
    }
    /// <summary>311: whether the arena's middle is his to take for the ring -- no copy of him BUSY within SpotMinFromBoos of it (in an attack of its
    /// own, arriving there, or tumbling from a hit). One only waiting there does not count (BeginRingHop sends it to another spot), nor one vanishing
    /// (it picks its next spot clear of him).</summary>
    private bool MiddleFree()
    {
        foreach (var c in Copies)
        {
            if (c == null || c == this || !IsInstanceValid(c)) continue;
            if (c.State == Phase.Gone || c.State == Phase.Hidden || c.State == Phase.Wait || c.State == Phase.Vanish) continue;
            if (Flat(c.SpotNow, _arenaCentre) < SpotMinFromBoos) return false;
        }
        return true;
    }
    /// <summary>311: the ring's Boos (RingCount, kept to 2 .. 16) and how long its turn takes: a Boo's spacing a share, and one more for the last
    /// share's slowing.</summary>
    private int RingN => Mathf.Clamp(RingCount, 2, 16);
    private float RingPer => Mathf.Max(0.05f, RingSpacing / ThrowSpeedScale);
    private float RingTurnSeconds => (RingN + 1) * RingPer;
    /// <summary>311: the ring's turn -- from facing Mario as the first Boo leaves, round to his LEFT a turn's share a Boo, so each leaves his mouth
    /// toward its own place on the ring; one whole turn, and he faces where the first Boo went. He EASES into it and out of it (a turn begun and
    /// ended at full rate is a snap): from rest up to the turn's rate through the first share -- there as the second Boo leaves -- that rate held a
    /// share a Boo to the last, then slowing evenly to rest through the last share, which takes two spacings for it. Facing Mario as it begins, his
    /// heading is exact as each Boo leaves; trailing a Mario who runs round him (his facing follows at TurnSpeed), he is not snapped onto him: the
    /// degrees he is short (_ringExtra) are taken up evenly through the turn, so the first Boos leave a little off his mouth's line, the last on it.</summary>
    private void RingTurnTick(float dt)
    {
        _ringSpinT += dt;
        int n = RingN; float per = RingPer, share = MathF.Tau / n, t = _ringSpinT, last = (n - 1) * per, turn;
        if (t < per) { float s = t / per; turn = share * s * s * (2f - s); }                               // the first share: 2 s^2 - s^3 -- from rest, the turn's rate at its end
        else if (t < last) turn = share * (t / per);                                                       // a share a Boo
        else { float s = Mathf.Min(1f, (t - last) / (2f * per)); turn = (n - 1) * share + share * s * (2f - s); }   // the last share: 2 s - s^2 -- the turn's rate at its start, rest at its end
        _yaw = _ringYaw0 + turn + _ringExtra * (turn / MathF.Tau); Rotation = new Vector3(0f, _yaw, 0f);   // (and what he was short of Mario's bearing as it began, taken up evenly through the turn)
        if (t >= last + 2f * per) { _ringTurning = false; _yaw = _ringYaw0 + _ringExtra; }
    }
    /// <summary>304: a Bomb Boo has left his mouth on the thrust that landed with it: he goes back, fills, and thrusts for the next -- landing as it
    /// leaves ("spit" .. "again", in the Boos' own spacing) -- or comes down into his wait after the last ("last" .. the end, through his watch). The
    /// first is called as the volley begins (its first Boo leaves at once), as the fireballs' first kick is, so his clip and the volley count the same
    /// seconds from the same frame.</summary>
    private void VolleySpit(SmsBooVolley v)
    {
        _volleySpitsSeen++;
        if (_volleySpitsSeen >= v.Count) OwnStretch(VolleyOwnClip, "last", "", VolleyWatchSeconds);
        else if (!_ringNow) OwnStretch(VolleyOwnClip, "spit", "again", v.Spacing);                                                          // (311: through the ring he HOLDS the thrust -- "spit"'s pose -- as he turns, the Boos out of it one by one)
        VolleySpits++;
    }
    private void EndVolley()
    {
        _ringTurning = false; _ringNow = false;
        SetCrownGlow(_crownGlowColor, 0f); _volleyWatchT = 0f;
        if (_volleyClipHeld && _anim != null) { _anim.Play(); _volleyClipHeld = false; }
        _volley = null;   // the Boos come down on their own
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the volley ({VolleyHits} hit{(VolleyHits == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    private void AbortVolley() { _ringTurning = false; _ringNow = false; if (_volley != null && IsInstanceValid(_volley)) _volley.Cancel(); _volley = null; if (_volleyClipHeld && _anim != null) { _anim.Play(); _volleyClipHeld = false; } SetCrownGlow(_crownGlowColor, 0f); }
    /// <summary>201: the AMBUSH from below -- he sinks where he stands, his glow pool hunts Mario across the stone, stops and flares, and he erupts there with a shock ring.
    /// The rise's own effects (181/182: the glow and wisps, the appear clip's leap, the floor burst, the kick, the stars) carry it; the pool is the rise's glow, moved.</summary>
    private void BeginAmbush()
    {
        State = Phase.Ambush; _ambushStage = 0; _ambushT = 0f; _ambushHuntT = 0f; _ambushRingT = -1f; _ambushHitDone = false; AmbushRingHit = false; AmbushRingRadiusNow = 0f; MovesMade++; AmbushesMade++; Position = _home;
        float fy = FloorUnder(BodyPoint); if (float.IsNaN(fy)) fy = float.IsNaN(_floorAtSpot) ? GlobalPosition.Y - _hoverOverFloor : _floorAtSpot;
        _ambushPool = new Vector3(BodyPoint.X, fy, BodyPoint.Z);
        if (!string.IsNullOrEmpty(TeleportClip)) PlayClip(TeleportClip);
        if (_sound != null && !string.IsNullOrEmpty(VanishSe)) _sound.Play(VanishSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: AMBUSH {AmbushesMade} -- he sinks at {_ambushPool} ({AmbushSinkSeconds} s), the pool hunts Mario {AmbushHuntSeconds} s at {AmbushHuntSpeed} m/s (x{AmbushHuntQuicken} by the end), the tell {AmbushTellSeconds} s, the ring {AmbushRingRadius} m");
        EmitSignal(SignalName.AmbushStarted);
    }
    private void AmbushTick(float dt)
    {
        _ambushT += dt;
        var m = M(); if (m == null) { EndAmbush(); return; }
        float marioR = SmsParams.Mario.DamageRadius / 74.44f;
        switch (_ambushStage)
        {
            case 0:   // the sink: the hide clip, the fade (a hop's vanish), his poof; then the pool
            {
                float k = AmbushSinkSeconds > 0f ? Mathf.Clamp(_ambushT / AmbushSinkSeconds, 0f, 1f) : 1f;
                SetOpacity(_opacitySolid * (1f - k));
                if (k >= 1f)
                {
                    TeleportOutFx();
                    RiseFxBegin(_ambushPool); _riseGlowSizeNow = AmbushPoolSize;
                    Position = new Vector3(_ambushPool.X, _ambushPool.Y - IntroSinkDepth, _ambushPool.Z);
                    _ambushStage = 1; _ambushT = 0f; _ambushHuntT = 0f;
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: under the floor -- the pool at {_ambushPool} hunts");
                }
                break;
            }
            case 1:   // the hunt: the pool slides toward Mario's feet, quicker as it goes, inside the arena; he rides under it
            {
                _ambushHuntT += dt; float hk = AmbushHuntK;
                Vector3 d = m.GlobalPosition - _ambushPool; d.Y = 0f; float dist = d.Length();
                float speed = AmbushHuntSpeed * Mathf.Lerp(1f, Mathf.Max(1f, AmbushHuntQuicken), hk), step = MathF.Min(dist, speed * dt);
                if (dist > 1e-3f) _ambushPool += d / dist * step;
                Vector3 cd = _ambushPool - _arenaCentre; cd.Y = 0f; float cl = cd.Length(), lim = Mathf.Max(3f, _arenaRadius - 2f);
                if (cl > lim) _ambushPool = new Vector3(_arenaCentre.X + cd.X / cl * lim, _ambushPool.Y, _arenaCentre.Z + cd.Z / cl * lim);
                float fy = FloorUnder(_ambushPool + Vector3.Up); if (!float.IsNaN(fy)) _ambushPool.Y = fy;
                _riseSpot = _ambushPool; _riseFloorY = _ambushPool.Y;
                if (_riseGlow != null && IsInstanceValid(_riseGlow)) _riseGlow.GlobalPosition = _ambushPool + Vector3.Up * 0.05f;
                if (_riseWisps != null && IsInstanceValid(_riseWisps)) _riseWisps.GlobalPosition = _ambushPool + Vector3.Up * 0.3f;
                Position = new Vector3(_ambushPool.X, _ambushPool.Y - IntroSinkDepth, _ambushPool.Z);
                if (hk >= 1f)
                {
                    _ambushStage = 2; _ambushT = 0f;
                    if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb - 4f, 0.8f);                           // a low chuckle under the stone
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the pool STOPS at {_ambushPool} ({Flat(_ambushPool, m.GlobalPosition):F2} m from Mario) -- the tell");
                    EmitSignal(SignalName.AmbushTell);
                }
                break;
            }
            case 2:   // the tell: the pool flares
            {
                _riseGlowFlare = 1f + 0.7f * Mathf.Clamp(_ambushT / Mathf.Max(0.05f, AmbushTellSeconds), 0f, 1f);
                if (_ambushT >= AmbushTellSeconds)
                {
                    _ambushStage = 3; _ambushT = 0f; _riseGlowFlare = 1f;
                    _introTop = _ambushPool + Vector3.Up * _hoverOverFloor; _home = _introTop; _dest = _introTop; LastSpot = _introTop; _floorAtSpot = _ambushPool.Y;
                    RiseLeapTopY = float.NegativeInfinity; SetOpacity(_opacitySolid); FaceNow();
                    _riseClipPending = true; StartAppearClip();                                                                                   // 182: the clip's own leap carries him up through the floor
                    if (!_riseClipStarted) Position = new Vector3(_ambushPool.X, _ambushPool.Y - IntroSinkDepth, _ambushPool.Z);
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: ERUPTS at {_ambushPool} (the rise {RiseLength:F2} s)");
                }
                break;
            }
            case 3:   // the erupt: the leap, the break (the floor burst, the stars), the shock ring racing out
            {
                if (_riseClipStarted) RiseNodeTick();
                else { float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_ambushT / Mathf.Max(0.1f, IntroRiseSeconds), 0f, 1f)); Position = new Vector3(_introTop.X, Mathf.Lerp(_ambushPool.Y - IntroSinkDepth, _introTop.Y, k), _introTop.Z); }
                FaceTick(dt);
                RiseFxTick(dt);
                if (_riseBroke && _ambushRingT < 0f)
                {
                    _ambushRingT = 0f; AmbushBreaks++;
                    Vector3 at = new Vector3(_riseSpot.X, _riseFloorY, _riseSpot.Z);
                    if (AmbushRingRadius > 0.5f) SmsSmashFx.Ring(GetTree().CurrentScene ?? GetParent(), at, 1f, AmbushRingRadius, Mathf.Max(0.1f, AmbushRingSeconds), AmbushRingColor);
                }
                if (_ambushRingT >= 0f)
                {
                    _ambushRingT += dt;
                    float r = AmbushRingRadius * Mathf.Clamp(_ambushRingT / Mathf.Max(0.05f, AmbushRingSeconds), 0f, 1f); AmbushRingRadiusNow = r;   // read on past the hit (the drives, the shots)
                    if (!_ambushHitDone)
                    {
                        Vector3 feet = m.GlobalPosition;
                        if (feet.Y - _riseFloorY < AmbushRingHeight && Flat(feet, _riseSpot) <= r + marioR && m.stateOfMario != Mario.MarioState.hurt && m.stateOfMario != Mario.MarioState.dead)
                        {
                            int hp = m.SmsHP; m.TakeDamage(new Vector3(_riseSpot.X, _riseFloorY + 1f, _riseSpot.Z), Mario.SmsDamageProfile.EnemyCommon);
                            if (m.SmsHP < hp || m.stateOfMario == Mario.MarioState.hurt) { _ambushHitDone = true; AmbushRingHit = true; AmbushHits++; if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the ring GETS Mario at {Flat(feet, _riseSpot):F2} m (r {r:F2}); hp {m.SmsHP}"); EmitSignal(SignalName.AmbushErupted, true); }
                        }
                        if (!_ambushHitDone && _ambushRingT >= AmbushRingSeconds) { _ambushHitDone = true; EmitSignal(SignalName.AmbushErupted, false); }
                    }
                }
                if (_ambushT >= RiseLength) EndAmbush();
                break;
            }
        }
    }
    private void EndAmbush()
    {
        RiseFxEnd(); _riseGlowSizeNow = RiseGlowSize; _riseGlowFlare = 1f;
        if (_ambushStage >= 2) Position = _introTop;
        SetOpacity(_opacitySolid);
        if (_ambushRingT >= 0f && !_ambushHitDone) { _ambushHitDone = true; EmitSignal(SignalName.AmbushErupted, false); }
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: up at {GlobalPosition} after the ambush ({AmbushHits} hit{(AmbushHits == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
        EmitSignal(SignalName.AmbushDone, AmbushHits);
    }
    private void AbortAmbush()
    {
        if (State != Phase.Ambush) return;
        RiseFxEnd(); _riseGlowSizeNow = RiseGlowSize; _riseGlowFlare = 1f; _riseClipPending = false;
        Position = _ambushStage >= 2 ? _introTop : _home; SetOpacity(_opacitySolid);
        if (_model != null) _model.Visible = true;
    }
    /// <summary>201: the BOO CIRCLE -- his laugh through the tell (the crown violet), then the ring of hotel Boos about Mario (SmsBooCircle, on its own); CircleWatchSeconds after it is up, the wait.</summary>
    private void BeginCircle()
    {
        State = Phase.Circle; _circleT = 0f; _circleWatchT = 0f; _circleLaunched = false; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; CirclesMade++; Position = _home;
        _circleOwn = OwnStretch(CircleOwnClip, "", "ring", CircleTellSeconds, through: true);                                               // 305: the tell: he stirs the ring up, gathers, and bursts open as it appears (he goes on a touch past "ring": no hold on it)
        if (!_circleOwn) PlayClip(CircleClipNow);
        if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb);
        SetCrownGlow(CircleCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: BOO CIRCLE {CirclesMade} -- the crown glows {CircleCrownColor} ({CircleCount} places, {CircleGap} empty, {CircleRadius} m about Mario in {CircleTellSeconds:F2} s; a turn every {CircleRevSeconds} s, closing to {CircleMinRadius} m by {CircleSeconds} s)");
        EmitSignal(SignalName.CircleStarted);
    }
    private void CircleTick(float dt)
    {
        _circleT += dt;
        FaceTick(dt);
        _crownFlashT -= dt;
        if (_circleT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(CircleCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_circleT / Mathf.Max(0.1f, CircleTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(CircleCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_circleLaunched)
        {
            if (_circleT >= CircleTellSeconds)
            {
                var m = M();
                if (m == null) { EndCircle(); return; }
                var c = new SmsBooCircle { Name = $"BooCircle{CirclesMade}", DebugPrint = DebugPrint, Count = CircleCount, Gap = CircleGap, Radius = CircleRadius, MinRadius = CircleMinRadius, Height = CircleHeight, RevSeconds = CircleRevSeconds / ThrowSpeedScale, HoldSeconds = CircleHoldSeconds, Seconds = CircleSeconds, DriftSpeed = CircleDriftSpeed };
                (GetTree().CurrentScene ?? GetParent()).AddChild(c);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                c.Hit += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; CircleHits++; EmitSignal(SignalName.CircleHit); };
                c.Finished += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; int hits = c.Hits; if (_circle == c) _circle = null; EmitSignal(SignalName.CircleDone, hits); };
                c.Begin(m, fy, _arenaCentre, _arenaRadius);
                _circle = c; _circleLaunched = true; _crownFlashT = CrownFlashSeconds;
                if (_circleOwn) { OwnStretch(CircleOwnClip, "ring", "", CircleWatchSeconds); CircleStirs++; }                               // 305: open as the ring appears -- and down into his wait through his watch
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the Boo circle is up about {m.GlobalPosition} ({c.BoosOut} Boos)");
                EmitSignal(SignalName.CircleMade, c.BoosOut);
            }
        }
        else { _circleWatchT += dt; if (_circleWatchT >= CircleWatchSeconds) EndCircle(); }
    }
    private bool _circleOwn;
    /// <summary>305, for the drives: how many rings his own clip has stirred up.</summary>
    public int CircleStirs { get; private set; }
    private void EndCircle()
    {
        SetCrownGlow(_crownGlowColor, 0f); _circleWatchT = 0f;   // the ring runs on its own (kept in _circle: a hit on him fades it; one at a time)
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the circle ({CircleHits} hit{(CircleHits == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    private void AbortCircle() { if (_circle != null && IsInstanceValid(_circle)) _circle.Cancel(); _circle = null; if (State == Phase.Circle) SetCrownGlow(_crownGlowColor, 0f); }
    /// <summary>169: the wind -- the crown pink through the tell with the laugh, then the tornados rising away from Mario (SmsGhostWind, on their own);
    /// WindWatchSeconds after they are up, the wait.</summary>
    private void BeginWind()
    {
        State = Phase.Wind; _windT = 0f; _windWatchT = 0f; _windLaunched = false; _windDone = false; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; WindsMade++; Position = _home;
        _windOwn = OwnStretch(WindOwnClip, "", "whirl", WindTellSeconds, through: true);                                                   // 302: the tell: he coils and whips round like a top
        if (!_windOwn) PlayClip(WindClip);
        if (_sound != null && !string.IsNullOrEmpty(WindSe)) _sound.Play(WindSe);
        SetCrownGlow(WindCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: WIND {WindsMade} -- the crown glows {WindCrownColor} ({TornadoCount} tornado(s) in {WindTellSeconds:F2} s)");
        EmitSignal(SignalName.WindStarted);
    }
    private void WindTick(float dt)
    {
        _windT += dt;
        FaceTick(dt);
        _crownFlashT -= dt;
        if (_windT < CrownFlashSeconds || _crownFlashT > 0f) SetCrownGlow(WindCrownColor, 1.8f);
        else
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_windT / Mathf.Max(0.1f, WindTellSeconds), 0f, 1f));
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(WindCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        if (!_windLaunched)
        {
            if (_windT >= WindTellSeconds)
            {
                var m = M();
                if (m == null) { EndWind(); return; }
                var w = new SmsGhostWind { Name = $"GhostWind{WindsMade}", DebugPrint = DebugPrint, Count = TornadoCount, SpawnRadius = TornadoSpawnRadius, SpawnMinFromMario = TornadoMinFromMario, LifeSeconds = TornadoSeconds, Speed = TornadoSpeed, TurnDegPerSec = TornadoTurnDegPerSec, Height = TornadoHeight, Radius = TornadoRadius, FlingSpeed = FlingSpeed, FlingUpK = FlingUpK, FlingGraceSeconds = FlingGraceSeconds, Pattern = TornadoPattern, InnerRadius = TornadoInnerRadius, SpiralCycles = TornadoSpiralCycles };   // 195: the pattern
                (GetTree().CurrentScene ?? GetParent()).AddChild(w);
                float fy = FloorUnder(m.GlobalPosition); if (float.IsNaN(fy)) fy = m.GlobalPosition.Y;
                w.Spawned += n => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; _crownFlashT = CrownFlashSeconds; EmitSignal(SignalName.WindSpawned, n); };
                w.Flung += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; WindFlings++; _crownFlashT = CrownFlashSeconds * 0.7f; EmitSignal(SignalName.Flung); };
                w.Finished += () => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; int fl = w.Flings; if (_wind == w) _wind = null; _windDone = true; EmitSignal(SignalName.WindDone, fl); };
                w.Begin(m, fy, _arenaCentre, _arenaRadius);
                _wind = w; _windLaunched = true;
                if (_windOwn) { OwnStretch(WindOwnClip, "whirl", "", WindWatchSeconds); WindWhirls++; }                                         // 302: at full spin as they break the floor -- and down to a stop as they rise
                if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the tornados rise about the arena {_arenaCentre} ({_arenaRadius:F1})");
            }
        }
        else { _windWatchT += dt; if (_windWatchT >= WindWatchSeconds || _windDone) EndWind(); }
    }
    private bool _windOwn;
    /// <summary>302, for the drives: how many times his own clip has whirled the tornados up.</summary>
    public int WindWhirls { get; private set; }
    private void EndWind()
    {
        SetCrownGlow(_crownGlowColor, 0f); _windWatchT = 0f;
        _wind = null;   // the tornados hunt on on their own
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the wind ({WindFlings} fling{(WindFlings == 1 ? "" : "s")} so far), the next move in {_gapT:F1} s");
    }
    private void EndSmash()
    {
        SetCrownGlow(_crownGlowColor, 0f); _smashClipEnded = false;
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the smash, the next move in {_gapT:F1} s");
    }

    // ------------------------------------------------------------------------------------------------------------------ 285: the slot machine throw
    /// <summary>The machine made (SmsSlotThrow, a child of the scene, the knobs above as its template) and held at his hold point; <paramref name="rise"/> = conjured
    /// mid-fight, up out of the floor in front of him (the spawn's machine follows his own rise instead).</summary>
    private void SummonSlot(bool rise)
    {
        if (SlotThrow != null) return;
        float fy = FloorUnder(Position); if (float.IsNaN(fy)) fy = !float.IsNaN(_floorAtSpot) ? _floorAtSpot : (!float.IsNaN(_introFloorY) ? _introFloorY : Position.Y - _hoverOverFloor);
        var t = new SmsSlotThrow
        {
            Name = $"SlotThrow{SlotThrows + 1}", DebugPrint = DebugPrint, SlotScene = SlotScene, HitRadius = SlotHitRadius, HitHeight = SlotHitHeight, RiseSeconds = SlotRiseSeconds,
            Shards = SlotShards, Coins = SlotCoins, ReelsRoll = SlotReelsRoll, ReelSpeed = SlotReelSpeed, ReelRollSeconds = SlotReelRollSeconds, ReelSpreadDeg = SlotReelSpreadDeg,
            MarkColor = SlotMarkColor, RingColor = SlotRingColor, SmokeColor = SlotSmokeColor, CrashSe = SlotCrashSe, ArenaCentre = _arenaCentre, StoneRadius = _stoneRadius, LitFinish = SlotLitFinish,
            LandShake = SlotLandShake, ThudSe = SlotThudSe, ThudDb = SlotThudDb, DebrisCount = SlotDebris, ShardKick = SlotShardKick, FlySe = SlotFlySe, FlyDb = SlotFlyDb,
            Lights = SlotLightsOn, LightsBulbBrightness = SlotLightsBulbBrightness, LightsGlowEnergy = SlotLightsGlowEnergy, LightsChaseHz = SlotLightsChaseHz,
        };
        _slotThrow = t;
        float halfH = 4.5f;                                                                                                   // the frame's half height (measured once it is built; the hold is re-read each frame after)
        _slotHoldY = fy + SlotHoldClearance + halfH;                                                                          // 285b: the hold's height is the FLOOR's, not his (his bob no longer carries it under)
        _slotHoldDrop = (_spawnRise ? _introTop.Y : Position.Y) - _slotHoldY;
        t.Summon(GetTree().CurrentScene ?? GetParent(), SlotHoldPoint(), SlotHoldYaw(), rise);
        if (!IsInstanceValid(t) || t.State == SmsSlotThrow.Phase.Done) { _slotThrow = null; return; }
        _slotHoldY = fy + SlotHoldClearance + t.MachineSize.Y * 0.5f;
        _slotHoldDrop = (_spawnRise ? _introTop.Y : Position.Y) - _slotHoldY;
        _slotRiseDepth = SlotHoldClearance + t.MachineSize.Y + 1f;                                                            // 296: its top a metre under the floor
        t.Landed += hit => { if (!IsInstanceValid(this) || IsQueuedForDeletion()) return; if (hit) SlotThrowHits++; if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the slot machine has landed -- {(hit ? "ON Mario" : "a miss")}"); EmitSignal(SignalName.SlotLanded, hit); };
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the SLOT MACHINE {(rise ? "is conjured up out of the floor" : "comes up with him")} -- held {SlotHoldDistance:F0} m before him, its bottom {SlotHoldClearance:F1} m over the floor (y {fy:F2})");
    }
    /// <summary>Where the machine's centre hangs this frame: SlotHoldDistance toward Mario from him; its height the floor's (SlotHoldClearance under its bottom) --
    /// through his spawn rise it is _slotHoldDrop under his node instead, so it comes up out of the floor with him and arrives at that height as he does.
    /// 296: on the rise's smooth path his node no longer rises with him (it is placed against the clip's lift: it starts 10 m up and comes down), so the
    /// machine rides the path's own climb -- under the floor through the tell (its top a metre under the stone), up out of it as he comes up, easing into its
    /// height as he tops his leap (285's node follow had it snap into place with his pop in mid-air).</summary>
    private Vector3 SlotHoldPoint()
    {
        var m = M();
        Vector3 d = m != null ? m.GlobalPosition - GlobalPosition : -GlobalBasis.Z; d.Y = 0f;
        d = d.LengthSquared() > 1e-4f ? d.Normalized() : Vector3.Back;
        Vector3 p = GlobalPosition + d * SlotHoldDistance;
        p.Y = !_spawnRise ? _slotHoldY : RiseSmooth ? _slotHoldY - (1f - RiseClimbShare()) * _slotRiseDepth : GlobalPosition.Y - _slotHoldDrop;
        return p;
    }
    private float _slotRiseDepth = 11f;
    /// <summary>296: how far up the rise's climb he is -- 0 under the floor (the tell), 1 at the top of his leap and after: the path's own share.</summary>
    private float RiseClimbShare()
    {
        if (!_riseClipStarted || _anim == null) return 0f;                                  // the tell
        if (!_risePathOn) return 1f;                                                        // the appear clip over
        float c = (float)_anim.CurrentAnimationPosition;
        return c >= RiseKeyT[RiseKeyTop] ? 1f : Pchip(RiseKeyT.AsSpan(0, RiseKeyTop + 1), RiseKeyV.AsSpan(0, RiseKeyTop + 1), c);
    }
    private float SlotHoldYaw()
    {
        var m = M();
        Vector3 d = m != null ? m.GlobalPosition - GlobalPosition : -GlobalBasis.Z; d.Y = 0f;
        return d.LengthSquared() > 1e-4f ? MathF.Atan2(d.X, d.Z) : 0f;                                                        // the machine's front (+Z) toward Mario
    }
    /// <summary>Each frame he holds it: the hold point follows him (his rise, his bob) and turns with Mario.</summary>
    private void SlotHoldTick()
    {
        var t = SlotThrow;
        if (t == null || !t.IsHeld || t.State == SmsSlotThrow.Phase.Windup) return;
        t.SetHold(SlotHoldPoint(), SlotHoldYaw());
    }
    /// <summary>The move: the machine (conjured if he holds none), a beat or its spin, the wind-up over his head with his clip, the throw at Mario, a short watch.</summary>
    private void BeginSlotThrow()
    {
        State = Phase.SlotThrow; _slotT = 0f; _slotStage = 0; _pulsePhase = 0f; _crownFlashT = 0f; MovesMade++; SlotThrows++; Position = _home;
        bool had = SlotThrow != null;
        if (!had) SummonSlot(rise: true);
        if (SlotThrow == null) { if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: no slot machine to throw -- the move is skipped"); EndSlotThrow(); return; }
        _slotSpinDue = had ? SlotHeldBeat : SlotRiseSeconds + SlotSpinSeconds;
        SetCrownGlow(SlotCrownColor, 0f);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: move {MovesMade}: the SLOT MACHINE THROW {SlotThrows} -- {(had ? $"a beat of {SlotHeldBeat:F1} s" : $"the machine rises and spins for {_slotSpinDue:F1} s")}, the wind-up {SlotWindupSeconds:F1} s, then the throw");
    }
    private void SlotThrowTick(float dt)
    {
        _slotT += dt;
        FaceTick(dt);
        var t = SlotThrow;
        if (t == null) { EndSlotThrow(); return; }
        // the crown: gold, pulsing quicker toward the throw (the smash's tell), the flash at the release
        _crownFlashT -= dt;
        if (_crownFlashT > 0f) SetCrownGlow(SlotCrownColor, 1.8f);
        else if (_slotStage < 2)
        {
            float hz = CrownPulseHz * Mathf.Lerp(1f, Mathf.Max(1f, CrownPulseQuicken), Mathf.Clamp(_slotT / Mathf.Max(0.1f, _slotSpinDue + (_swingOn ? _swingRelBy / Mathf.Clamp(SlotSwingSpeed, 0.2f, 4f) : SlotWindupSeconds)), 0f, 1f));   // 299: through the swing to its release
            _pulsePhase += dt * hz * MathF.Tau;
            SetCrownGlow(SlotCrownColor, Mathf.Lerp(0.5f, 1f, 0.5f + 0.5f * MathF.Sin(_pulsePhase - MathF.PI / 2f)));
        }
        else SetCrownGlow(SlotCrownColor, Mathf.Max(0f, 1f - (_slotT - _slotThrownAt) / Mathf.Max(0.1f, SlotWatchSeconds)));
        if (_slotStage == 0 && _slotT >= _slotSpinDue && t.State == SmsSlotThrow.Phase.Held && (!t.ReelsSpinning || _slotT >= _slotSpinDue + SlotJackpotWaitMax))   // the jackpot lands first (the reels' own stop: 3-5 s from the spin), or the cap
        {
            _slotStage = 1; _slotWindupAt = _slotT;
            if (_sound != null && !string.IsNullOrEmpty(SlotThrowSe)) _sound.Play(SlotThrowSe);
            if (SwingReady) BeginSwing(t);                                                                                                   // 299: he takes it in his hand and swings it round himself
            else
            {
                if (!string.IsNullOrEmpty(SlotThrowClip)) PlayClip(SlotThrowClip);
                t.BeginWindup(GlobalPosition + Vector3.Up * (SlotOverheadLift + t.MachineSize.Y * 0.5f), SlotWindupSeconds);
            }
        }
        else if (_slotStage == 1 && (_swingOn ? SwingLost : _slotT >= _slotWindupAt + SlotWindupSeconds)) SlotRelease(t, 0f, 0f);             // 285's wind-up is over (the swing lets go itself, off the pose: SwingCarryTick -- here only if its clip is no longer the one playing)
        else if (_slotStage == 2 && _slotT >= _slotThrownAt + _slotWatch) EndSlotThrow();
        else if (_slotStage < 2 && t.IsThrown) { _slotStage = 2; _slotThrownAt = _slotT; _slotWatch = SlotWatchSeconds; _swingOn = false; }       // dropped (a hit): straight to the watch
    }
    /// <summary>Where the throw goes: where Mario will be SlotLeadSeconds into his run, kept on the stone; <paramref name="fy"/> the floor there.</summary>
    private Vector3 SlotTarget(out float fy)
    {
        var m = M();
        Vector3 target = m != null ? m.GlobalPosition + new Vector3(m.Velocity.X, 0f, m.Velocity.Z) * SlotLeadSeconds : GlobalPosition + GlobalBasis.Z * 12f;
        Vector3 c = _arenaCentre; Vector3 off = target - c; off.Y = 0f;
        float lim = Mathf.Max(2f, _stoneRadius - SlotHitRadius * 0.5f);
        if (off.Length() > lim) target = new Vector3(c.X, target.Y, c.Z) + off.Normalized() * lim;                                         // kept on the stone
        fy = FloorUnder(target); if (float.IsNaN(fy)) fy = m != null ? m.GlobalPosition.Y : (!float.IsNaN(_floorAtSpot) ? _floorAtSpot : target.Y);
        return target;
    }
    /// <summary>The release: the machine thrown at SlotTarget from where it is. 299: <paramref name="turnDegPerSec"/> = the turn about the vertical it
    /// had in his hand (SlotSwingSpinCarry of it is kept through the flight), <paramref name="fromSpeed"/> its speed along the floor there; 0, 0 =
    /// 285's launch.</summary>
    private void SlotRelease(SmsSlotThrow t, float turnDegPerSec, float fromSpeed)
    {
        _slotStage = 2; _slotThrownAt = _slotT; _slotWatch = SlotWatchSeconds;
        var m = M();
        Vector3 target = SlotTarget(out float fy);
        Vector3 run = target - t.GlobalPosition; run.Y = 0f;                                                                             // 285d: the flight's time from its SPEED along the floor, between the floor and the cap
        float flight = SlotThrowSpeed > 0.01f ? Mathf.Clamp(run.Length() / SlotThrowSpeed, Mathf.Min(SlotFlightMinSeconds, SlotFlightSeconds), SlotFlightSeconds) : SlotFlightSeconds;
        float spin = SlotSwingSpinCarry * turnDegPerSec / 360f * flight;
        if (_swingOn)                                                                                                                    // 299: he watches it go through the rest of the swing's clip (the arm's whip, the lunge, back round to face Mario)
        {
            // ...ALL of it: the clip ends at rest in the wait's own pose, so the wait blends in from a still, matching pose. (Cut a blend short of its end,
            // he was still 35 degrees round and swinging back: the blend to the wait's heading kicked his turn -- his tongue's tip from 25 to 41 m/s in a frame.)
            float speed = Mathf.Clamp(SlotSwingSpeed, 0.2f, 4f);
            if (_anim != null && _anim.CurrentAnimation == SwingClipName) _slotWatch = Mathf.Max(SlotWatchSeconds, (float)(_anim.CurrentAnimationLength - _anim.CurrentAnimationPosition) / speed);
            _swingOn = false; SwingReleaseSpeed = fromSpeed; SwingReleaseTurn = turnDegPerSec;
        }
        t.Throw(new Vector3(target.X, fy, target.Z), fy, flight, SlotArcHeight, SlotTumbleTurns, true, spin, fromSpeed);
        _crownFlashT = CrownFlashSeconds;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: THROWS the slot machine at {target} (Mario at {(m != null ? m.GlobalPosition.ToString() : "?")}) -- {run.Length():F1} m in {flight:F2} s ({(flight > 0f ? run.Length() / flight : 0f):F0} m/s){(fromSpeed > 0f ? $"; 299: off his hand at {fromSpeed:F1} m/s turning {turnDegPerSec:F0} deg/s, {SwingReleaseAt:F2} s into the swing, its heading {SwingReleaseOff:F1} deg off him; he watches {_slotWatch:F2} s" : "")}");
        EmitSignal(SignalName.SlotThrown);
    }

    // ------------------------------------------------------------------------------------------------------------------ 299: the swing
    private const string OwnLibrary = "rematch";
    private const string SwingClipPath = "res://assets/Sms/Rematch/Anims/btelesa_slot_swing.tres";
    private string SwingClipName => OwnLibrary + "/" + SlotSwingClip;
    private bool _swingOn, _swingHasAng, _swingHasOff, _swingHasSide; private float _swingAng, _swingRate, _swingOff, _swingSide, _swingTake, _swingCaught, _swingRelFrom, _swingRelBy, _slotWatch = 0.4f, _frameDt = 1f / 60f; private int _bSwingHand = -1;
    /// <summary>299, for the drives: the swings begun; whether one is on (the machine in his hand); how far onto the hand the machine is (0 where it
    /// hung .. 1 on it); the hand's turn about him (degrees a second, + = to his left); the swing's clip time now (-1 = not playing); the passes it has
    /// made in front of him and behind him; and of the last release: the clip's time, the machine's heading off Mario (degrees), its speed (m/s) and
    /// turn (degrees a second) in his hand. OwnClips = the clips taken from the scene's Clips player.</summary>
    public int SwingsMade { get; private set; }
    public bool SwingOn => _swingOn;
    public float SwingOnHand { get; private set; }
    public float SwingTurnRate => _swingRate;
    public float SwingClipTime => _anim != null && _anim.IsPlaying() && _anim.CurrentAnimation == SwingClipName ? (float)_anim.CurrentAnimationPosition : -1f;
    public int SwingPasses { get; private set; }
    public float SwingReleaseAt { get; private set; } = -1f;
    public float SwingReleaseOff { get; private set; }
    public float SwingReleaseSpeed { get; private set; }
    public float SwingReleaseTurn { get; private set; }
    public int OwnClips { get; private set; }
    private bool SwingReady => SlotSwingOn && !IsCopy && _anim != null && _skel != null && _bSwingHand >= 0 && _anim.HasAnimation(SwingClipName);
    private bool SwingLost => _anim == null || !_anim.IsPlaying() || _anim.CurrentAnimation != SwingClipName;

    /// <summary>299: the rematch's own clips into the model's player, as the library "rematch": from the scene's Clips player (an AnimationPlayer beside
    /// the model, there so the clips show in the editor's Animation panel and can be scrubbed and edited on him -- it never plays in the game), else the
    /// swing's file itself.</summary>
    private void TakeOwnClips()
    {
        if (_anim == null || _anim.HasAnimationLibrary(OwnLibrary)) return;
        AnimationLibrary lib = null;
        var clips = GetNodeOrNull<AnimationPlayer>("Clips");
        if (clips != null) { clips.Active = false; if (clips.HasAnimationLibrary("")) lib = clips.GetAnimationLibrary(""); }
        if ((lib == null || !lib.HasAnimation(SlotSwingClip)) && ResourceLoader.Exists(SwingClipPath) && GD.Load<Animation>(SwingClipPath) is Animation a)
        {
            lib ??= new AnimationLibrary();
            if (!lib.HasAnimation(SlotSwingClip)) lib.AddAnimation(SlotSwingClip, a);
        }
        if (lib == null) { if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: no clips of the rematch's own (no Clips player, no {SwingClipPath}) -- the slot machine is thrown as 285 threw it"); return; }
        _anim.AddAnimationLibrary(OwnLibrary, lib);
        OwnClips = lib.GetAnimationList().Count;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: {OwnClips} clip(s) of the rematch's own in his player ({string.Join(", ", lib.GetAnimationList())})");
    }
    private static float ClipMarker(Animation a, string name, float otherwise) => a != null && a.HasMarker(name) ? (float)a.GetMarkerTime(name) : otherwise;

    // ---- 300: one of his own clips played BY ITS MARKERS. An attack's beats last what its knobs say (the walls' closing, a Boo's fall), so an attack's
    // clip is not played straight through: each beat plays the STRETCH of it between two markers, in that beat's time, and holds the stretch's last frame
    // if the beat runs longer. Two markers on the same pose are a loop's two ends: a jump between them is not seen.
    private string OwnClipName(string clip) => OwnLibrary + "/" + clip;
    private string _ownName = ""; private float _ownEnd = -1f, _ownTarget = -1f; private bool _ownThrough;
    /// <summary>Plays the clip's stretch from one marker to another in `seconds` (0 = at the clip's own speed), blending in from whatever he was doing if
    /// the clip is not the one on him; "" = the clip's start / its end. False (and nothing done) when he has no such clip -- the caller plays the old one.
    /// A stretch asked for while he is still short of its start (the last one not through) is not jumped to: he plays on through and makes up the time.
    /// 302, `through`: the stretch's end is passed THROUGH, mid-motion (a spin's marker) -- he is not held on it, and the stretch that follows on from it
    /// starts wherever he has got to (a frame's worth past it at most): no stall, no step back. The marker only keeps that beat of the attack on time.</summary>
    private bool OwnStretch(string clip, string from, string to, float seconds, bool through = false)
    {
        if (string.IsNullOrEmpty(clip) || _anim == null) return false;
        string name = OwnClipName(clip);
        if (!_anim.HasAnimation(name)) return false;
        var a = _anim.GetAnimation(name);
        float len = (float)a.Length;
        float t0 = string.IsNullOrEmpty(from) ? 0f : ClipMarker(a, from, 0f), t1 = string.IsNullOrEmpty(to) ? len : ClipMarker(a, to, len);
        bool on = _anim.AssignedAnimation == name;
        float pos = on ? (float)_anim.CurrentAnimationPosition : -1f;
        if (!on) { PlayClip(name); pos = 0f; }                                                 // (the player's blend from the clip he was in)
        else if (!_anim.IsPlaying()) _anim.Play();                                             // held at the last stretch's end: on
        bool follows = on && _ownName == name && Mathf.Abs(_ownTarget - t0) < 0.002f;           // (this stretch starts where the last one was going ...)
        bool behind = follows && pos < t0 - 0.002f;                                             // (... and he is not there yet)
        bool over = follows && _ownThrough && pos > t0 && pos < t1 - 0.002f;                    // (302: ... or he has run on through it, as he was meant to)
        if (!behind && !over && Mathf.Abs(pos - t0) > 0.002f) { _anim.Seek(t0, true); pos = t0; }
        _anim.SpeedScale = seconds > 0.01f ? Mathf.Clamp(Mathf.Max(0.001f, t1 - pos) / seconds, 0.05f, 8f) : 1f;
        _ownName = name; _ownTarget = t1; _ownThrough = through;
        _ownEnd = !through && t1 < len - 0.002f ? t1 : -1f;                                     // (to the clip's own end: it finishes as any clip does -- OnClipEnd)
        OwnStretches++;
        return true;
    }
    private void OwnStretchTick()
    {
        if (_ownEnd < 0f || _anim == null) return;
        if (_anim.AssignedAnimation != _ownName) { _ownEnd = -1f; return; }
        // (this frame's step would carry him past the stretch's end -- into whatever the clip holds after that marker: he is put ON it instead)
        if (_anim.IsPlaying() && _anim.CurrentAnimationPosition + _frameDt * _anim.SpeedScale >= _ownEnd) { _anim.Seek(_ownEnd, true); _anim.Pause(); OwnHolds++; }
    }
    /// <summary>300, for the drives: the stretches of his own clips played, and how many of them ran to their last frame and were held there.</summary>
    public int OwnStretches { get; private set; }
    public int OwnHolds { get; private set; }
    /// <summary>300, for the drives: the clip on him and its second (a clip of his own reads "rematch/name").</summary>
    public string ClipNow => _anim != null ? (string)_anim.AssignedAnimation : "";
    public float ClipSecondNow => _anim != null && !string.IsNullOrEmpty(_anim.AssignedAnimation) ? (float)_anim.CurrentAnimationPosition : -1f;

    /// <summary>The swing begins: his clip, the machine in his hand (carried from here: SwingCarryTick, each pose).</summary>
    private void BeginSwing(SmsSlotThrow t)
    {
        PlayClip(SwingClipName);
        _anim.SpeedScale *= Mathf.Clamp(SlotSwingSpeed, 0.2f, 4f);
        var a = _anim.GetAnimation(SwingClipName);
        _swingTake = ClipMarker(a, "take", 0.03f); _swingCaught = Mathf.Max(_swingTake + 0.02f, ClipMarker(a, "caught", 0.52f));
        _swingRelFrom = ClipMarker(a, "release", (float)a.Length * 0.68f); _swingRelBy = Mathf.Max(_swingRelFrom, ClipMarker(a, "release_by", _swingRelFrom + 0.19f));
        _swingOn = true; _swingHasAng = false; _swingHasOff = false; _swingHasSide = false; _swingRate = 0f; SwingOnHand = 0f; SwingPasses = 0; SwingReleaseAt = -1f;
        t.MaxCarryRatio = SlotSwingSpeedCarry;
        t.BeginCarry();
        SwingsMade++;
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: SWINGS the slot machine -- {SwingClipName} ({a.Length:F2} s at x{SlotSwingSpeed:F2}): it comes to his hand {_swingTake:F2}..{_swingCaught:F2} s, he lets go {_swingRelFrom:F2}..{_swingRelBy:F2} s when its heading is on Mario");
    }

    /// <summary>THE CARRY: where the machine sits on a hand at <paramref name="hand"/> -- its back to the hand, out along the level line from his middle
    /// (<paramref name="axis"/>) through the hand, SlotSwingGap past its reels (<paramref name="reel"/>: they stand that far out of its back),
    /// SlotSwingLift over the hand; its bottom swung OUT by <paramref name="tiltDeg"/> (its front tipped up).</summary>
    private Transform3D SlotCarryTransform(Vector3 axis, Vector3 hand, float reel, float tiltDeg)
    {
        Vector3 o = new(hand.X - axis.X, 0f, hand.Z - axis.Z);
        o = o.LengthSquared() > 1e-6f ? o.Normalized() : Vector3.Left;
        float tau = Mathf.DegToRad(tiltDeg);
        Vector3 z = (o * MathF.Cos(tau) + Vector3.Up * MathF.Sin(tau)).Normalized();
        Vector3 y = (Vector3.Up * MathF.Cos(tau) - o * MathF.Sin(tau)).Normalized();
        return new Transform3D(new Basis(y.Cross(z).Normalized(), y, z), hand + z * (SlotSwingGap + reel) + Vector3.Up * SlotSwingLift);
    }
    /// <summary>From where it hung to the hand ROUND him: the angle about <paramref name="axis"/> and the distance from it blended apart (it comes round
    /// his side, never through him), the height and the turn with them.</summary>
    private static Transform3D SlotPolarBlend(Vector3 axis, Transform3D a, Transform3D b, float w)
    {
        Vector3 pa = a.Origin - axis, pb = b.Origin - axis;
        float th = Mathf.LerpAngle(MathF.Atan2(pa.X, pa.Z), MathF.Atan2(pb.X, pb.Z), w);
        float r = Mathf.Lerp(new Vector2(pa.X, pa.Z).Length(), new Vector2(pb.X, pb.Z).Length(), w);
        Quaternion q = a.Basis.GetRotationQuaternion().Slerp(b.Basis.GetRotationQuaternion(), w);
        return new Transform3D(new Basis(q), axis + new Vector3(MathF.Sin(th) * r, Mathf.Lerp(pa.Y, pb.Y, w), MathF.Cos(th) * r));
    }

    /// <summary>Each pose of the swing (the player's mixer_applied: the hand is where this frame's pose has it): the machine onto the hand -- from where
    /// it hung, between the clip's "take" and "caught" -- the passes' rush of air, and the RELEASE: from "release" on, the frame the machine's own
    /// heading comes onto where the throw goes (it crosses it, or is within 3 degrees), or "release_by".</summary>
    private void SwingCarryTick()
    {
        var t = SlotThrow;
        if (t == null || !t.IsHeld || State != Phase.SlotThrow || _slotStage != 1 || _anim == null || _skel == null) { _swingOn = false; return; }
        if (_anim.CurrentAnimation != SwingClipName) return;                                                                                 // (SlotThrowTick lets it go: SwingLost)
        float c = (float)_anim.CurrentAnimationPosition, dt = _frameDt;
        Vector3 axis = GlobalPosition;
        Vector3 hand = _skel.GlobalTransform * _skel.GetBoneGlobalPose(_bSwingHand).Origin;
        float ang = MathF.Atan2(hand.X - axis.X, hand.Z - axis.Z);
        if (_swingHasAng && dt > 1e-5f) _swingRate = Mathf.Lerp(_swingRate, Mathf.RadToDeg(Mathf.AngleDifference(_swingAng, ang)) / dt, 1f - MathF.Exp(-30f * dt));
        _swingAng = ang; _swingHasAng = true;
        Transform3D carried = SlotCarryTransform(axis, hand, t.ReelRadius, SlotSwingTiltDeg * Mathf.Clamp(MathF.Abs(_swingRate) / 300f, 0f, 1f));
        float w = Mathf.SmoothStep(0f, 1f, Mathf.Clamp((c - _swingTake) / (_swingCaught - _swingTake), 0f, 1f));
        SwingOnHand = w;
        t.Carry(w >= 1f ? carried : SlotPolarBlend(axis, t.CarryFrom, carried, w), dt);
        if (w >= 1f && MathF.Abs(_swingRate) > 120f)                                                                                         // a pass in front of him or behind him
        {
            Vector3 mp = t.GlobalPosition - axis;
            float rel = Mathf.AngleDifference(_yaw, MathF.Atan2(mp.X, mp.Z)), side = MathF.Sin(rel);
            if (_swingHasSide && (side > 0f) != (_swingSide > 0f)) { SwingPasses++; t.Swish(SlotSwingSwishSe, SlotSwingSwishDb, MathF.Cos(rel) > 0f ? 0.8f : 0.95f); }
            _swingSide = side; _swingHasSide = true;
        }
        if (c < _swingRelFrom) return;
        Vector3 target = SlotTarget(out _);
        Vector3 v = t.CarryVelocity; v.Y = 0f;
        Vector3 to = target - t.GlobalPosition; to.Y = 0f;
        float off = v.LengthSquared() > 1f && to.LengthSquared() > 0.01f ? Mathf.RadToDeg(v.Normalized().SignedAngleTo(to.Normalized(), Vector3.Up)) : 0f;
        bool crossed = _swingHasOff && (off > 0f) != (_swingOff > 0f) && MathF.Abs(off) < 60f && MathF.Abs(_swingOff) < 60f;
        _swingOff = off; _swingHasOff = true;
        if (c >= _swingRelBy || crossed || (MathF.Abs(off) < 3f && v.LengthSquared() > 1f)) { SwingReleaseAt = c; SwingReleaseOff = off; SlotRelease(t, _swingRate, t.CarrySpeed); }
    }
    private void EndSlotThrow()
    {
        SetCrownGlow(_crownGlowColor, 0f); _slotStage = -1; _swingOn = false;
        EnterWait(NextGap());
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: back to the wait after the slot machine throw, the next move in {_gapT:F1} s");
    }
    /// <summary>A hit while he holds it: the machine falls where it is (and breaks there); the crown back.</summary>
    private void AbortSlotThrow()
    {
        var t = SlotThrow;
        if (t != null && t.IsHeld) t.Drop();
        _swingOn = false;                                                                                                                    // 299: out of his hand
        if (State == Phase.SlotThrow) { SetCrownGlow(_crownGlowColor, 0f); _slotStage = -1; }
    }
    /// <summary>Another spot of the arena: within SpotRadius of its middle (three quarters of the floor's radius), SpotMinFromMario to SpotMaxFromMario from Mario, over floor.
    /// 196 (Jaysonn: "the fake Boos tend to blob up"): and SpotMinFromBoos from every OTHER King Boo (the real one and the copies -- where each is, or where it is going
    /// mid-teleport); 24 draws, the first that clears everything taken, else the one farthest from the others among those that clear Mario and the floor.</summary>
    private Vector3 RandomSpot()
    {
        var m = M();
        float radius = SpotRadius > 0f ? SpotRadius : _arenaRadius * 0.75f;
        var others = new List<Vector3>();
        var real = IsCopy ? Original : this;
        if (real != null && IsInstanceValid(real))
        {
            if (real != this && real.State != Phase.Gone && real.State != Phase.Hidden) others.Add(real.SpotNow);
            foreach (var c in real.Copies) if (c != null && c != this && IsInstanceValid(c) && c.State != Phase.Gone && c.State != Phase.Hidden && c.State != Phase.Laugh) others.Add(c.SpotNow);
        }
        Vector3 best = Vector3.Zero; float bestFy = float.NaN, bestRoom = -1f;
        for (int i = 0; i < 24; i++)
        {
            float a = (float)(_rng.NextDouble() * Math.Tau), r = radius * Mathf.Sqrt((float)_rng.NextDouble());
            var p = new Vector3(_arenaCentre.X + Mathf.Cos(a) * r, _arenaCentre.Y, _arenaCentre.Z + Mathf.Sin(a) * r);
            float minFrom = IsCopy ? Mathf.Max(SpotMinFromMario, CopyMinFromMario) : SpotMinFromMario, maxFrom = IsCopy ? 0f : SpotMaxFromMario;   // 177: a copy keeps away
            if (m != null && (Flat(p, m.GlobalPosition) < minFrom || (maxFrom > 0f && Flat(p, m.GlobalPosition) > maxFrom))) continue;
            float fy = FloorUnder(p); if (float.IsNaN(fy)) continue;
            float room = float.MaxValue; foreach (var o in others) room = Mathf.Min(room, Flat(p, o));
            if (room >= SpotMinFromBoos) { _floorAtSpot = fy; p.Y = fy + _hoverOverFloor; LastSpotRoom = room; return p; }
            if (room > bestRoom) { bestRoom = room; best = p; bestFy = fy; }
        }
        if (bestRoom >= 0f) { _floorAtSpot = bestFy; best.Y = bestFy + _hoverOverFloor; LastSpotRoom = bestRoom; return best; }     // nothing cleared the others: the roomiest that cleared Mario
        _floorAtSpot = FloorUnder(_home); LastSpotRoom = -1f; return _home;
    }
    /// <summary>196: where this one of him stands for the others' spot picking -- his destination mid-teleport (Vanish / Arrive), else where he is.</summary>
    public Vector3 SpotNow => State == Phase.Vanish || State == Phase.Arrive ? _dest : GlobalPosition;
    /// <summary>196, for the drives: how far the last spot picked was from the nearest other King Boo (a big number: none; -1: no spot cleared Mario and the home was kept).</summary>
    public float LastSpotRoom { get; private set; } = float.MaxValue;
    /// <summary>196, for the drives: a spot drawn as a hop would draw it (nothing moves).</summary>
    public Vector3 DriveDrawSpot() => RandomSpot();
    /// <summary>The lick's spot: LickDistance in front of Mario along his face (behind him, or beside him, when there is no floor there), LickHeight over the floor.</summary>
    private Vector3 LickSpot()
    {
        var m = M(); Vector3 mp = m.GlobalPosition;
        Vector3 f = m.SmsFacingDir(); f.Y = 0f; f = f.LengthSquared() > 1e-6f ? f.Normalized() : Vector3.Forward;
        float h = LickHeight > 0f ? LickHeight : _hoverOverFloor;
        foreach (Vector3 dir in new[] { f, -f, f.Cross(Vector3.Up), Vector3.Up.Cross(f) })
        {
            Vector3 p = mp + dir * LickDistance;
            float fy = FloorUnder(p); if (float.IsNaN(fy)) continue;
            _floorAtSpot = fy; p.Y = fy + h; return p;
        }
        float under = FloorUnder(mp); _floorAtSpot = float.IsNaN(under) ? mp.Y : under;
        return mp + f * LickDistance + Vector3.Up * (_floorAtSpot - mp.Y + h);
    }
    private void ArriveAt(Vector3 dest)
    {
        _dest = dest; _home = dest; LastSpot = dest; TeleportsMade++;
        Position = dest + Vector3.Up * TeleportInDrop;
        FaceNow();
        State = Phase.Arrive; _fadeT = 0f;
        PlayClip(BckWait);
        SetOpacity(0f);
        if (_sound != null && !string.IsNullOrEmpty(ArriveSe)) _sound.Play(ArriveSe);
        TeleportInFx();                                                                                     // 181: a flash, a poof and stars where he comes in
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: arrives at {dest} (floor {_floorAtSpot:F2}; Mario {(M() != null ? Flat(dest, M().GlobalPosition).ToString("F1") : "?")} m off)");
        EmitSignal(SignalName.Teleported);
    }
    private void BeginLick()
    {
        State = Phase.Lick; _lickStage = 0; _lickT = 0f; _stageT = 0f; _lickHit = false; _lickClipEnded = false; LicksMade++;
        PlayClip(LickClip);
        if (_anim != null) _anim.SpeedScale *= Mathf.Max(0.1f, LickClipSpeed);
        if (_sound != null && !string.IsNullOrEmpty(LickWindSe)) _sound.Play(LickWindSe);
        if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: LICK {LicksMade}: the wind-up ({LickClip} x{LickClipSpeed}; the whip live over frames {LickHitFromFrame}-{LickHitToFrame}: from {LickHitFromFrame / 60f / Mathf.Max(0.1f, LickClipSpeed):F2} s)");
        EmitSignal(SignalName.LickStarted);
    }
    private void LickTick(float dt)
    {
        _lickT += dt; _stageT += dt;
        var m = M();
        float frame = ClipFrameNow(LickClip);
        switch (_lickStage)
        {
            case 0:                                                   // the wind-up: he rears up, the tongue overhead; still turning to him
                FaceTick(dt);
                if (frame >= LickHitFromFrame)
                {
                    _lickStage = 1; _stageT = 0f;
                    if (_sound != null && !string.IsNullOrEmpty(LickSe)) _sound.Play(LickSe);
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the whip is LIVE (frame {frame:F0}, {_lickT:F2} s in; Mario {(m != null ? (m.IsOnFloor() ? "on the floor" : $"in the air, {m.GlobalPosition.Y - _floorAtSpot:F2} m over the floor") : "?")})");
                }
                break;
            case 1:                                                   // the whip across the front: the hit window
                LickHitCheck(m);
                if (_lickClipEnded || frame > LickHitToFrame)
                {
                    _lickStage = 2; _stageT = 0f;
                    if (!_lickHit) LickMisses++;
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the whip has passed -- {(_lickHit ? "it GOT him" : "a miss")}");
                    EmitSignal(SignalName.Licked, _lickHit);
                }
                break;
            case 2:                                                   // the clip's tail, cut at LickEndFrame
                if (_lickClipEnded || frame >= LickEndFrame) { _lickStage = 3; _stageT = 0f; PlayClip(BckWait); }
                break;
            case 3:                                                   // a breath in the wait, then off to another spot
                if (_stageT >= AfterLickSeconds) StartMove(false);
                break;
        }
        // the body kept out of the floor through the clip's plunge
        if (!float.IsNaN(_floorAtSpot) && BodyMinOverFloor > 0f)
        {
            float bodyLocal = BodyPoint.Y - GlobalPosition.Y;
            float lift = Mathf.Max(0f, _floorAtSpot + BodyMinOverFloor - (_home.Y + bodyLocal));
            Position = _home + Vector3.Up * lift;
        }
    }
    /// <summary>The whip on Mario, once per lick: any tongue joint, or the point between two, inside his damage cylinder (42 u across, 130 u tall from his
    /// feet) grown by LickThickness -- the plain hit: Mario.TakeDamage with the common enemy profile, the knockdown, from the tongue point that got him.</summary>
    private void LickHitCheck(Mario m)
    {
        if (_lickHit || m == null || _tongue == null || !_tongue.PointsValid) return;
        Vector3 feet = m.GlobalPosition;
        float r = SmsParams.Mario.DamageRadius / U + LickThickness, bottom = feet.Y - LickThickness, top = feet.Y + SmsParams.Mario.DamageHeight / U + LickThickness;
        var pts = _tongue.Points;
        for (int i = 0; i < pts.Length; i++)
        {
            if (In(pts[i])) { Land(pts[i]); return; }
            if (i + 1 < pts.Length) { Vector3 mid = (pts[i] + pts[i + 1]) * 0.5f; if (In(mid)) { Land(mid); return; } }
        }
        bool In(Vector3 p) => p.Y >= bottom && p.Y <= top && Flat(p, feet) <= r;
        void Land(Vector3 p)
        {
            _lickHit = true; LickHits++;
            m.TakeDamage(p, Mario.SmsDamageProfile.EnemyCommon);
            if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the whip GETS Mario at {p} (Mario at {feet}; {p.Y - feet.Y:F2} m over his feet; hp {m.SmsHP})");
        }
    }
    /// <summary>What he looks at: FaceAt while set (285b: the split cutscene's camera), else Mario.</summary>
    private Vector3? FaceTarget()
    {
        if (FaceAt.HasValue) return FaceAt.Value;
        var m = M(); return m != null ? m.GlobalPosition : null;
    }
    private void FaceNow()
    {
        Vector3? t = FaceTarget(); if (!t.HasValue) return;
        Vector3 d = t.Value - GlobalPosition; d.Y = 0f;
        if (d.LengthSquared() > 1e-4f) { _yaw = MathF.Atan2(d.X, d.Z); Rotation = new Vector3(0f, _yaw, 0f); }
    }
    private void FaceTick(float dt)
    {
        if (!FaceMario) return;
        Vector3? t = FaceTarget(); if (!t.HasValue) return;
        Vector3 d = t.Value - GlobalPosition; d.Y = 0f;
        if (d.LengthSquared() > 1e-4f)
        {
            float want = MathF.Atan2(d.X, d.Z);     // +Z forward: the model faces +Z at yaw 0 (the casino places him at rotation 180 to face its camera)
            _yaw = Mathf.LerpAngle(_yaw, want, Mathf.Clamp(TurnSpeed * dt, 0f, 1f));
            Rotation = new Vector3(0f, _yaw, 0f);
        }
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint()) return;
        _frameDt = (float)delta;                                                                                                             // 299: the frame's time, for the pose's callback (the swing's carry)
        ulong wallNow = Time.GetTicksUsec(); _wallDt = _wallLast == 0UL ? 0f : Mathf.Min(0.1f, (wallNow - _wallLast) / 1e6f); _wallLast = wallNow;    // 339: the wall clock's frame (the freeze-frame runs on it: the game's own is stopped)
        OwnStretchTick();                                                                                                                    // 300: a stretch of one of his own clips held at its last frame
        if (!IsCopy) { HitBoxTick(); FinalSkyTick((float)delta); PeaceSkyTick((float)delta); GcQuietTick((float)delta); }                                      // 226: the collector held off through his death and the Shine                                                                                          // 192: Mario's cylinder drawn (ShowHitBoxes); 208b: the final sky's fade
        if (!IsCopy) FinalBlowTick();                                                                                                                            // 338: the last hit's hold, by the wall clock
        if (AnyFxAlive) FxTick((float)delta);                                                                                                                   // 180 / 181: the flashes, the ring and the rise glow run on, hidden or not
        if (_popFreeT > 0f) { _popFreeT -= (float)delta; if (_popFreeT <= 0f) { if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the popped fake's effects are out -- freed"); QueueFree(); return; } }   // 338: a popped fake, its effects out
        if (State == Phase.Gone) GoneTick((float)delta);                                                                                                       // 183: the Shine after the burst
        if (State == Phase.Hidden) return;
        float dt = (float)delta;
        if (State == Phase.IntroRise || State == Phase.IntroLaugh || State == Phase.IntroSink) { IntroTick(dt); if (Blink) BlinkTick(dt); PlaceFx(); return; }   // 174
        if (State == Phase.Appear && _spawnRise)                                                                                                       // 174: up out of the floor at the spawn
        {
            _introT += dt;
            RiseClipWhenDue();
            if (_riseClipStarted) RiseNodeTick();                                                                                       // 182: the clip's own leap is the rise
            else if (!_riseClipPending)
            {
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp(_introT / Mathf.Max(0.1f, SpawnRiseSeconds), 0f, 1f));                  // 174's lerp: no appear clip
                Position = new Vector3(_introTop.X, Mathf.Lerp(_introFloorY - IntroSinkDepth, _introTop.Y, k), _introTop.Z);
            }
            RiseFxTick(dt);
            if (_introT >= (_riseClipStarted ? _riseLen : SpawnRiseSeconds)) { _spawnRise = false; Position = _home; RiseFxEnd(); }
        }
        // the long laugh with the laugh clip (the casino boss plays it two bck frames in: a thirtieth of a second, dropped here)
        if (State == Phase.Laugh && !_laughSounded)
        {
            _laughSounded = true; LaughPlayed = true;
            if (_sound != null && !string.IsNullOrEmpty(LaughSe)) _sound.Play(LaughSe, LaughDb);
            else if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: no sound node for the laugh");
        }
        if (_splitFlashT > 0f) { _splitFlashT -= dt; if (_splitFlashT <= 0f && State != Phase.Hurt) SetFlash(false); }   // 177: the split's / the reveal's flash
        if (State == Phase.Hurt && _fbStickT > 0f) FinalBlowStickTick(dt);                                             // 339: stuck in the last hit (no freeze-frame): his clip held, he shudders; the tumble's own clock waits
        else if (State == Phase.Hurt)
        {
            _hurtT += dt;
            float k = _hurtLen > 0f ? Mathf.Clamp(_hurtT / _hurtLen, 0f, 1f) : 1f;
            if (HurtTurns != 0f) Rotation = new Vector3(0f, _hurtYaw0 + HurtTurns * MathF.Tau * Mathf.SmoothStep(0f, 1f, k), 0f);   // the flinch's turn about himself (the tumble clip has its own)
            bool flash = ((int)(_hurtT * 15f) & 1) == 0 && k < 0.8f;
            if (flash != _flashOn) SetFlash(flash);
            // 339: the LAST hit's tumble is cut to his down (its clip goes on to stand him back up and bob, as after every other hit)
            if (!IsCopy && Hp == 0 && !_fbOn && LastHurtSeconds > 0.01f && _hurtT >= LastHurtSeconds && _hurtT < _hurtLen - 0.05f) { LastTumbleCutAt = _hurtT; SetFlash(false); Rotation = new Vector3(0f, _yaw, 0f); BeginDown(); }
        }
        if (State == Phase.Wait)
        {
            _hoverT += dt;
            if (HoverBob > 0f && HoverBobSeconds > 0f) Position = _home + Vector3.Up * (MathF.Sin(_hoverT / HoverBobSeconds * MathF.Tau) * HoverBob);
            if (_hoverT > 0.3f && _skel != null && _bBody >= 0) { float lift = BodyPoint.Y - GlobalPosition.Y; WaitBodyLift = float.IsNaN(WaitBodyLift) ? lift : Mathf.Lerp(WaitBodyLift, lift, 0.05f); }   // 194: the wait pose's body height over the node, for the split's effects (past the clip blend)
            FaceTick(dt);
            if (AttacksOn && _gapT > 0f) { _gapT -= dt; if (_gapT <= 0f) StartMove(); }
        }
        else if (State == Phase.Split) { if (_opacityShown > 0.02f) FaceTick(dt); }                                                   // 188: the cutscene places him; he keeps his eyes on Mario
        else if (State == Phase.Vanish)
        {
            _fadeT += dt;
            float outSec = _revealing ? CopyFadeSeconds : TeleportOutSeconds;                               // 177: a found-out copy fades slower
            float k = outSec > 0f ? Mathf.Clamp(_fadeT / outSec, 0f, 1f) : 1f;
            SetOpacity(_opacitySolid * (1f - k));
            if (k >= 1f)
            {
                TeleportOutFx();                                                                           // 181: the poof and the stars where he is the moment he is gone (the hide clip has hopped him up by then)
                if (_revealing)                                                                            // 177: the found-out copy is gone
                {
                    State = Phase.Gone; if (_model != null) _model.Visible = false; PlaceFx();
                    Original?._copies.Remove(this);
                    if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: the copy is gone");
                    QueueFree(); return;
                }
                ArriveAt(_moveIsRing ? MiddleSpot() : _moveIsLick ? LickSpot() : RandomSpot());                 // 311: the ring's hop is to the arena's middle
            }
        }
        else if (State == Phase.Arrive)
        {
            _fadeT += dt;
            float k = TeleportInSeconds > 0f ? Mathf.Clamp(_fadeT / TeleportInSeconds, 0f, 1f) : 1f;
            SetOpacity(_opacitySolid * k);
            Position = _dest + Vector3.Up * (TeleportInDrop * (1f - k) * (1f - k));
            FaceTick(dt);
            if (k >= 1f)
            {
                Position = _dest;
                if (_moveIsLick) BeginLick();
                else if (_moveIsRing) { _moveIsRing = false; BeginVolley(true); }                              // 311: over the middle: the ring begins
                else { EnterWait(NextGap() * (_afterHit ? 1f : 0.5f)); _afterHit = false; if (DebugPrint) GD.Print($"[SMS kingboo] {Name}: waits at the new spot, the next move in {_gapT:F1} s"); }   // 178: the full gap after a hit's teleport
            }
        }
        else if (State == Phase.Lick) LickTick(dt);
        else if (State == Phase.Smash) SmashTick(dt);
        else if (State == Phase.Lightning) LightningTick(dt);
        else if (State == Phase.Breath) BreathTick(dt);
        else if (State == Phase.Fireballs) FireballsTick(dt);
        else if (State == Phase.Volley) VolleyTick(dt);                                                                               // 200
        else if (State == Phase.Ambush) AmbushTick(dt);                                                                               // 201
        else if (State == Phase.Circle) CircleTick(dt);                                                                               // 201
        else if (State == Phase.Wind) WindTick(dt);
        else if (State == Phase.SlotThrow) SlotThrowTick(dt);                                                                         // 285
        else if (State == Phase.Down) DeathTick(dt);                                                                                  // 183
        else if (State == Phase.Mock) MockTick(dt);                                                                                   // 191
        else if (State == Phase.Panic) PanicTick(dt);                                                                                 // 338
        SlotHoldTick();                                                                                                               // 285: the machine he holds follows him (his rise, his bob, his turn to Mario)
        if (Blink) BlinkTick(dt);
        PlaceFx();
    }

    private void BlinkTick(float dt)
    {
        _blinkT += dt * 30f;                                     // the btp clock: 30 frames a second
        int f = (int)_blinkT % 150; int eye = 0;
        for (int i = 0; i < BlinkEnds.Length; i++) if (f < BlinkEnds[i]) { eye = BlinkEyes[i]; break; }
        ApplyEye(eye);
    }
    private void ApplyEye(int eye)
    {
        if (eye == _eyeNow || _bodyMat == null) return;
        Texture2D t = eye switch { 1 => EyeHalf, 2 => EyeClose, _ => EyeOpen } ?? EyeOpen;
        if (t == null) return;
        _eyeNow = eye;
        _bodyMat.SetShaderParameter("base_tex", t);
    }
    private void PlaceFx()
    {
        bool show = State != Phase.Hidden && State != Phase.Gone && _model != null && _model.Visible && _opacityShown > 0.02f;
        Vector3 at = BodyPoint;
        if (_chika != null) { bool on = show && Twinkle; _chika.Visible = on; _chika.Emitting = on; if (on) { _chika.GlobalPosition = at; _chika.Scale = Vector3.One * _ultSize; } }   // 315: his twinkles and his glow are nodes of their own, at his size
        if (_crownGlow != null && _crownGlow.Visible) { if (!show) _crownGlow.Visible = false; else _crownGlow.GlobalPosition = CrownFxPoint; }
        if (_crownSpark != null && _crownSpark.Visible) { if (!show) { _crownSpark.Visible = false; _crownSpark.Emitting = false; } else _crownSpark.GlobalPosition = CrownFxPoint; }
        if (_glow != null)
        {
            _glow.Visible = show && Glow > 0f;
            if (_glow.Visible)
            {
                _glow.GlobalPosition = at; _glow.Scale = Vector3.One * _ultSize;
                if (_glow is MeshInstance3D gm && gm.GetActiveMaterial(0) is ShaderMaterial gsm) gsm.SetShaderParameter("strength", Glow * _opacityShown * _glowBoost);   // 180: x the dive's swell
            }
        }
    }
}
