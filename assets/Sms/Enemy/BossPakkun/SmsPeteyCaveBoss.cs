using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 348 to 364: PETEY PIRANHA IN HIS CAVE -- the REMADE fight's loop (NOT the game's), on the game's Petey (<see cref="SmsBossPakkun"/>: his model, his
/// clips, his three hit points). Jaysonn: "i think i wanna make it also somehwhat like the fight from Mario and Luigi Partners in time" -- there Petey
/// "starts the battle hovering, but after being hit by multiple attacks, he falls into the sand, being buried up to his head", and "after a certain
/// number of turns, he jumps out of the sand and resumes hovering". Here, in real time:
///   1. HIDDEN under the sand until Mario has landed in the cave (SmsPeteyCaveIntro), then the sand stirs and he comes UP OUT OF IT (CaveRise) on the
///      game's take-off clip, and the level's music starts.
///   2. He FLIES (the game's fly clip) to a spot near Mario and HOVERS there (the game's hovering clip, its weak point WEAK_POINT_FLY: the game's
///      episode-5 Petey, which one drop of water knocks out of the air). Here FLUDD has to keep at him: FlyHitsToFall drops, the count running down
///      when the water stops. After HoverSeconds he flies on to another spot.
///   3. Knocked out of the air he DROPS (the game's fall clips, head first), goes into the sand, and comes up STUCK AND DAZED: only the top of his head
///      shows (DeepDepth), rolling slowly round. That is the opening, and A GROUND POUND ON HIS HEAD is the hit (349. Jaysonn, of 348's water in the
///      buried mouth and the pop-out onto his back: "does not feel right or feels satifsiying"; of the three ways offered: "Go with pounding his head").
///   4. Not pounded in DazedSeconds he WAKES: he comes up to his chin (AwakeDepth) shaking the sand off, and from then his head follows Mario. In reach
///      in front of him he SNAPS -- the bite hurts and throws Mario -- and at anything over his head, a pound from above too, he snaps UP. Every
///      RoarEverySeconds he ROARS, his mouth as wide as it goes: under a second of FLUDD's water in it (ChokeDrops) and he CHOKES, goes limp, sinks
///      and is dazed again -- a new opening. Awake for AwakeSeconds in all, he DIGS OUT and flies again.
///   5. THE POUND: the cap is flattened under Mario and springs back, Mario is bounced off it, Petey yells -- one hit point. He pulls his head under,
///      the sand stirs, and he comes up out of it flying (2 again). The last pound: he heaves himself up out of the sand, goes over onto his back, and
///      THE GAME'S OWN ENDING follows (15): he melts into his goop and the Shine comes out (the game's boss Shine, with its camera).
/// The first time he is stuck, FLUDD says so (Jaysonn: "i dont think the same trick is going to work here" new box "i think we should go for the
/// head!"): two boxes on the HUD's balloon, one after the other; again when HintAgainAfterMisses burials have gone by without a pound.
///   6. FROM THE AIR HE ATTACKS (350. Jaysonn, of the attack list: "yeah go ahead and build it all"). Hovering, after AttackAfterSeconds (the
///      round's own: see 12), he does one of two, turn about (the balls first):
///      THE GOOP BALLS -- the game's own spit clip (fly_pollut), a ball of goop out of his mouth each time (SmsPeteyGoopBall): three in a row, five
///      with one hit point left, each thrown at where Mario stands as it leaves him, and where it will come down is a dark patch on the sand that
///      grows as it comes. It bursts, hurts Mario within BallHurtRadius and leaves a PUDDLE on the level's goop layer (the node Pollution of
///      PeteyCave.tscn): Mario slips in it and it costs him health to stand in, by the game's own rule, and FLUDD washes it away. Anything that is
///      not the flat sand -- the ledge, a stone, a trunk -- stops a ball: it bursts there and leaves nothing.
///      THE BODY SLAM -- he climbs to SlamHeight and comes over Mario, his shadow on the sand under him (its edge is where he will hurt); he hangs
///      (SlamHangSeconds: the moment to run), drops flat (the game's fall clips), and Mario under him is hurt and thrown clear. A WAVE OF SAND runs
///      out over the floor from where he lies (SmsCaveSandFx.Ring): on the sand it hurts; jump it, or be on the ledge or a stone. He gets up and
///      takes off again.
///      FLUDD knocks him down as before while he hovers and while he spits (not while he is up for the slam). Each round after the first -- a round
///      is a hit point taken off him -- everything of his from the air is RoundSpeedUp faster.
///   7. HE DIVES INTO THE SAND AND THROWS ROCKS (351. Jaysonn: "yeah do the next ones! you can imeplement them all 351,352,353,354,";
///      Partners in Time's Petey "dives into the sand and ejects rocks"). From round DiveFromRound the dive is one of his attacks from the air --
///      the dive, the balls, the slam, turn about, begun again with each round, so a round opens with the dive. HOW HE DIVES TELLS HOW THE ROCKS
///      COME (358: the blocks, and the two dives; 363: the row high in the arena, the flips, the rocks spat everywhere -- 17 has
///      what Jaysonn asked and what it was before). HE CALLS UP WOODEN BLOCKS, a row of DiveBlocks side by side (the game's own
///      wooden cube), HIGH IN THE ARENA: its top DiveBlockHeight over the sand, DiveBlockAway from Mario where the player is
///      looking, lying across his view, so that he is seen from the side as he turns over. He flies up to its first block, hops
///      along it -- each block bursts under his push as he leaves it -- and LEAPS off the last one, turn about, the flips first:
///      THE FRONT FLIPS -- curled up, he goes head over heels DiveFlips times and a half, all the way down to the sand: ROCKS
///      EVERYWHERE will come.
///      THE SAILOR DIVE -- stiff as a pole, his leaves pinned to his sides, he goes up and tips over once: ONE rock will come, big and
///      fast, ROLLING along the sand at where Mario will be: JUMP it (it is 2 x AimedRockRadius tall), or be on the ledge, where it breaks.
///      Either way he goes into the sand head first. Under the sand a heap of it runs with him toward Mario and stops
///      TunnelStopShort from him (AimedStopShort after a sailor dive; he backs off if he is nearer). After the flips HE COMES UP
///      THERE TO HIS CHIN, his head thrown back, AND SPITS HIS ROCKS OUT (SmsPeteyRock), each LOBBED onto a dark patch on the
///      ground: the first where Mario is, DiveRocks - 1 on a ring round that spot, and DiveRocksWide more all over the cave
///      (DiveRocksLast and DiveRocksWideLast in round 3) -- step out from under a patch, into the clear between them. After the
///      sailor dive the one rock comes up out of the sand over him once it has heaved for AimedRockHeaveSeconds, the cue to jump
///      by. The rocks thrown, he is OUT OF BREATH: stuck and dazed for DiveBreathSeconds -- the pound's opening, without FLUDD.
///   8. HE SPITS SEEDS (351; Partners in Time's Petey spits seeds that sprout). Awake in the sand, from round SeedsFromRound, once each time he
///      wakes (SeedsAfterSeconds in, before his first roar) he tips his head back and spits SeedsPerSpit seeds (SmsPeteySeed: the fixed piranha's
///      own seed, large) onto the sand round Mario, SeedNearest to SeedFarthest from him and a piranha's width apart, each landing marked by a
///      small dark patch. A seed leaves a patch of goop and in it one of the game's FIXED PIRANHAS is planted (SmsStayPakkun, StayPakkun.tscn),
///      which by its own rules comes up out of goop when Mario is near, spits its three seeds at him, and at FLUDD's water or a stomp ducks under
///      and cleans its spot -- then it is cleared away. At most MaxPiranhas at once; they go with him at his end. A seed that meets anything
///      but the flat sand bursts and plants nothing.
///   9. THE PIT (352; Partners in Time's Petey goes "underground and swallowing the sand, trying to drag the Mario Bros. into his mouth. The
///      brothers have to jump up and down to not get consumed"). Awake in the sand, from round PitFromRound, once each time he wakes, when his
///      first roar would come, he throws his head back and lays his open mouth on the sand (the clip gape; he sinks to PitDepth) and the sand
///      round him RUNS IN to it: a whirl spreads from his mouth out to PitRadius in PitOpenSeconds -- the tell, the pull reaching as far as the
///      whirl has -- and pulls for PitSeconds (PitPullRim metres a second at its rim, PitPullCore at the mouth). It carries Mario only while
///      his feet are on the sand: run out of it, jump (in the air nothing pulls), or be on a stone or the ledge. Carried to PitMouthRadius
///      from the middle of the mouth he is GULPED (the clip gulp): the jaws shut on him, he is chewed three times and spat out, one hit point
///      the poorer. FLUDD's water in that open mouth chokes him by the roar's own rule (ChokeDrops): limp, sunk and dazed -- the pound's
///      opening. A pit that takes nobody dies away and he is awake as before.
///  10. THE LEAF SPIN (352; Paper Jam's Petey spins with his leaves out to grab one of the brothers, chomps and swallows him, and a spin
///      that is avoided leaves him dizzy on his back, his stomach open). From round SpinFromRound it is the first of his attacks from the air --
///      the spin, the cages (11), the dive, the balls, the slam. He comes down onto the sand winding himself up, his leaves wrapped round him (the game's own
///      tornado clip, held; SpinWindSeconds: the tell), then SPINS over the sand at Mario (the clip spin; SpinSpeed), a dark patch under him
///      showing how far his leaves reach (SpinGrabRadius). His way bends toward Mario only slowly (SpinTurnDegPerSecond): step aside and he
///      swings wide. His leaves on Mario: he is swept up and gulped, as in the pit. Anything upright in his way -- the ledge's face, a trunk,
///      a stone (SpinBodyRadius) -- and he is knocked ONTO HIS BACK (the game's own down clip), his NAVEL open for SpinDownSeconds: a ground
///      pound on it is a hit, by the game's own tumble, pound and hand-over, and the last one is his end where he lies (15). So: lead him into the
///      ledge, or be on it. Nothing met in SpinSeconds, he runs down and takes off again.
///  11. THE CAGES (353; Brawl's Petey holds a cage in each hand and "attacks by swinging the cages"). From round CagesFromRound it is the
///      second of his attacks from the air -- the spin, the cages, the dive, the balls, the slam. He comes down onto the sand, drives both
///      leaves into it and HAULS UP TWO CAGES woven of the cave's thorny vine (SmsPeteyCage), one of the island's people shut in each
///      (CagePrisoner: a Pianta) -- the tell. Then, with each cage in turn, a LOW SWEEP: he twists away and casts it out behind him (the
///      wind-up, 0.7 s) while its sweep is marked on the sand -- a slice of a ring round him, ruled where only the VINE will pass and dark
///      in the outer band where the CAGE itself runs -- and it goes round him along the sand (0.6 s). The vine trips a Mario whose feet
///      are under CageVineClear: JUMP it. The cage takes one under CageClear: a jump at its highest, or be out of the band. Anything
///      upright in the cage's way -- the ledge's face, a trunk, a stone -- stops the sweep there, and the mark ends there too: be on the
///      ledge. Then THE SMASH with his first cage: he swings it up over him and brings it down on a round dark patch that is on Mario
///      until CageSmashLockSeconds before it lands: keep moving. The cage sticks FAST IN THE SAND (solid, its top a jump high) and he
///      hauls at it for CageStuckSeconds -- the opening: A GROUND POUND ON ITS TOP BURSTS IT. Its prisoner is out, jumps for joy and
///      leaps to the cave's ledge, where he dances; the cage gives way under Petey's hauling and he goes over ON HIS BACK, his navel open
///      for CageDownSeconds (the spin's crash, then the game's tumble), and his other cage falls from his leaf and stands in the sand.
///      Not pounded, he lets go: the sand takes his cages back and he takes off. A burst cage is gone for good: with one left he hauls
///      up one (one sweep, the smash); with none the attack leaves his list. When he bursts, every cage he has had up bursts with him
///      and whoever was in it is free. FLUDD says what to do the first time a cage sticks (HintCage).
///  12. THE ROUNDS (354: the fight tuned round by round). A round is HitsPerRound hits taken off him (13), and each has its own way of bringing him
///      down, set by how long he hovers before he attacks (AttackAfterSeconds, AttackAfterSeconds2, AttackAfterSeconds3) against the 2.4 s
///      of water FLUDD needs. ROUND 1 (4.5 s; the balls, the slam): FLUDD's -- a player who runs up to him as he stops and holds R has him
///      down in 3.4 s, before he has attacked at all; a slower one through his spit. ROUND 2 (2.0 s; the dive, the balls, the slam): too short for the hose alone,
///      so it opens with the DIVE -- run from its rocks and he comes up out of breath, the pound's opening; FLUDD still works on his goop
///      balls' turn. ROUND 3 (1.6 s; the spin, the cages, the dive, the balls, the slam): it opens with the LEAF SPIN -- be on the ledge or
///      lead him into it and he lies on his back -- and his cages follow. Before 354 the one wait (3.0 s) was only shortened by
///      RoundSpeedUp, to 2.7 and 2.4 s: whether the hose or his attack came first in rounds 2 and 3 hung on a few drops.
///      FLUDD SAYS EACH ROUND'S WAY IN (355. Jaysonn: "yeah do fludd"): the first time he comes up out of breath after a dive, "He's worn
///      out! Go for the head!" (HintWornOut); as he begins to come down for his first spin, "He can't stop when he spins! Get up on the
///      ledge!" (HintSpin). Each is one box. The spin's is said again when HintAgainAfterMisses spins have ended without his meeting
///      anything; the dive's is said once, and never on top of the two boxes about his head, which come again by their own rule.
///  13. SIX HITS, AND BIGGER, FASTER GOOP BALLS (356. Jaysonn, after playing 349 to 354: "we should make it more like 6 hits since 3 is
///      way to easy rember we want this fight to be flashy and hard like king boo" and "the balls he spits should be alot bigger and
///      faster"). A round is HitsPerRound hits (2): six in all, two a round, so each round's attacks and its way of bringing him down
///      are met twice. Where this file says "a hit point" of a round, or "with one hit point left", read the round (the last: round
///      3). The goop balls are twice the size (BallRadius 1.7 m, hurting within 3.2 m, a puddle 7 m wide) and land 0.75 s after
///      they leave him from 10 m (it was 1.2 s).
///  14. THE SPIN LOOKS LIKE A SPIN (357. Jaysonn, from the same playtest: "the spin attack should look more like hes spinning". It
///      was his model turned round 1.8 times a second, upright, and a little sand at his feet: in any one frame, Petey standing).
///      Only its look is changed; what it does (10) is as it was. THE TELL: as he comes down he COILS back against the way he will
///      turn (SpinCoilDeg) while the wind begins to gather round him. THE SPIN: he lets go and whips round, at his full turning in
///      a third of a second, 3 times a second (SpinTurnsPerSecond); he LEANS the way he goes (SpinLeanDeg) and ROCKS round and round
///      as a top does (SpinWobbleDeg); and THE WHIRL is round him (SmsCaveSandFx.SpinWhirl, Cave/CaveSpinWhirl.gdshader): the SMEAR
///      his two leaves leave behind them, combs of green streaks on the surface the leaves sweep; his BLUR, broad streaks of his own
///      colours round his body and his head, going round with him; and the WIND, thin pale streaks running round him faster than he
///      turns. The dark patch under him turns as well: it is a SWIRL of dark arms on the sand (SmsCaveSandFx.Swirl), its rim still
///      where his leaves catch Mario. All of it follows his turning: it thins as he runs down and is gone the moment the spin ends.
///  15. THE GAME'S OWN ENDING (360. Jaysonn, from the same playtest: "the death looked rough and needs a re haul or we can have it
///      just like the normal one since its done"). He swelled where he was stuck and burst. Now the last hit ends as the game's
///      Petey does: PreDie (the hit on his back, the music dips, the small fry go) and Die (the END model, bosspaku_end, melts into
///      his goop over 9 s, and the Shine comes out with its camera) -- both the base's, untouched. The last hit on his NAVEL is the
///      game's own hand-over already. The last pound on his HEAD, stuck in the sand, first brings him out of it: he heaves himself
///      up (LastOutSeconds) going over onto his back, by the game's own down clip from where the spin's crash takes it up
///      (NerveCaveLastOut), and PreDie follows. What is the cave's goes with it: his piranhas, his cages (their prisoners free)
///      and FLUDD's boxes as PreDie begins; his solid body, his head's ball, the heap of sand and his shadow when he is gone
///      (IsGone, for the drives).
///  16. HIS HANGING HEAD (362. Jaysonn, of 359's swinging head, which was Petey's own on a stretched neck and is gone: "that
///      swinging head is not what i meant ... i mean somthing like this where the head is hanging on a a block. you will need to
///      make the model for the little thing stuck to it" -- his picture is Partners in Time's: a block high up, a small
///      piranha's head hanging from it by a pink cord and swinging at the brothers, who knock it back with their hammers; "in
///      ours its just a obsticle t dodge"). One of his attacks from the air, from round HangFromRound (2): the second thing he
///      does in a round, after the round's way in (the dive; from round 3 the spin). Hovering, he SPITS A WOODEN BLOCK UP (the
///      game's own spit clip; the block leaves his mouth where a goop ball would): it stops HIGH over the sand, over Mario
///      (HangBlockHeight), and stays in the air. Under it hangs a small piranha's head by its own long pink tongue, stuck to
///      the block (SmsPeteyHangHead, which builds the model). It drops out and SWINGS, a pendulum low over the sand, HangSwings
///      times (HangSwingsLast in the last round), a pass in HangSwingSeconds; the block drifts after Mario (HangFollowSpeed),
///      and the line the head swings along -- kept across the way from Petey to the block -- is marked on the sand by a long
///      dark patch. The head hurts Mario and throws him: JUMP IT as it goes by, or be off its line (or on the ledge: the block
///      stays over the sand). FLUDD says "Jump that head when it swings at you!" the first time (HintHang). Petey hovers and
///      watches while it swings, and THEN FLUDD can knock him down -- not while he is curled up to spit, and the water that was
///      on him before counts for nothing: FlyHitsToFall drops from the moment the head swings, so the hose has to be kept on
///      him while the head goes by. It is what is in the way: an obstacle. When it has swung its swings, or he is knocked
///      down, its tongue pulls it up into the block and both burst.
///  17. THE DIVE AS HIS PICTURE HAS IT (363. Jaysonn, with a picture of Partners in Time's Petey in the air over a row of three
///      blocks high over the brothers: "the other picture is what i mean but doing front flips to then spit rocks everywhere"
///      and "when doing these attacks we can have him spawn the blocks high in the aerna like in the picture also"). 358's
///      blocks were a stair beside him, a few metres up; its flip was one and a half turns, made on the way up; its rocks came
///      up out of the sand over him unseen, five of them, round Mario. Now (7): THE ROW is three blocks side by side, its top
///      13 m over the sand, 26 m from Mario the way the player is looking -- or the nearest way round from that which the cave
///      has room for and where he himself does not stand before it (he hovers in front of Mario, and a row straight behind his
///      head came up unseen: PlaceRow) -- and he FLIES UP to it. THE GAME'S CAMERA SHOWS IT: from his calling the blocks until
///      he is in the sand it looks up and draws back (SunshineCamera.SmsLookUpAt: the top of his leap and Mario's feet both in
///      the picture; the picture only, the stick means what it did), so that Mario stands small at the bottom and the row hangs
///      high over him, as in the picture. THE FLIPS are two whole turns and the half that takes him in head first, ONE turning
///      from the last block to the sand, off the end of the row that brings him toward the middle of the picture. THE ROCKS HE
///      SPITS: he comes up to his chin (the clip spew: his head thrown back, his mouth wide) and they leave his MOUTH, 13 in a
///      second (18 in round 3) -- one on Mario, the ring round him, and 8 more (11) to even bearings all over the cave, 9.5 to
///      24 m from him, on the ledge's top where they reach it; no two marks nearer than 5 m, so there is sand to stand on
///      between them. Then he sinks back to where he lies dazed, out of breath.
///  18. THE SPIN'S ARMS (364. Jaysonn: "for the spin attack lets turn his arms and make them strigheter so that it look smore like
///      hes trying to grab you"). Only its look again: what the spin does (10) is as it was. His two leaves were as they are at
///      rest -- an arch that droops to its tip -- lowered a little and bent BACK from the way they go, as a pinwheel's arms
///      trail: limp. Now, in the clip spin, each is an ARM HELD OUT TO GRAB: STRAIGHTENED (its joints turned back by four
///      fifths of their bend); HELD OUT, 20 degrees below level, from 3.6 m up at its foot to 2.0 m up at its tip, 4.8 m out
///      -- and his lean the way he goes (14: 7 to 17 degrees) brings the one coming at Mario down across Mario's body, 0.5
///      to 1.4 m up at its tip; REACHING AHEAD of his turning (28 degrees: it comes at Mario tip first); and TURNED about its
///      own length (65 degrees), the flat of the blade toward what it is coming at as an open hand is, its tip cupped that
///      way. They clutch as he goes. The whirl's smear (14) lies on the surface the new leaves sweep (SmsCaveSandFx:
///      LeafSweep, LeafLead). The numbers are the generator's (tools/cave/gen_petey_buried_clips.gd: SPIN_LEAF_DOWN,
///      SPIN_LEAF_REACH, SPIN_LEAF_TURN, SPIN_LEAF_STRAIGHT, by its new pose keys: leaf_straight, and the third number of
///      leaf_l and leaf_r).
///
/// HOW. His clips in the sand are his own: twenty-five new clips on his skeleton (PeteyCaveClips.res, written by tools/cave/gen_petey_buried_clips.gd -- the
/// game has none, its Petey never digs; the eleventh is 351's spit, the next three 352's gape, gulp and spin, the next eight 353's: cagehold,
/// cagehaul, and cageswing, cagesmash and cagetug for his right leaf and for his left; the next three 358's: hop, tuck and sailor; the last 363's spew), added to his AnimationPlayer as the library "cave" and to the bck table after the game's 30, and cross-faded
/// (SetBckBlend). A clip only poses him; his depth while it plays is moved here (he comes up as he wakes, sinks as he goes limp). The base's two
/// hand-over points are named here (IdleNerve = the take-off; DieNerve is the game's own Die, 360). Flying and under the floor he is off the base's binder (no
/// gravity; under the floor his body meets nothing). While he hovers a tall hit body (FlyHit, on the hose's own layer) takes the drops; stuck, his
/// head is a ball Mario cannot run through and can stand on (BuriedHeadBlock: the cap while he is dazed, his whole head while he is awake), which
/// takes the hose's drops as well, and the sand is heaped round his neck (SandMound). The sand he throws up is SmsCaveSandFx. The level's
/// SmsPeteyCaveIntro leaves the music to him (its MusicWaitsForBoss).
/// The pit's whirl is a flat disc that only darkens the floor (Cave/CaveSandWhirl.gdshader, SmsCaveSandFx.Whirl), grains running in from its
/// rim; while he gapes there is no heap round his neck and his head stops the hose only, not Mario. In his mouth Mario is held as the room's
/// swallow holds him (HoldMario: out of sight, his controls and the camera held, nothing else can hurt him). For the spin his body meets
/// nothing (the spin looks for the ledge itself, SpinMeets), and his own piranhas never stop his body.
/// The cages are the level's nodes, not his (a burst one outlives him while its prisoner leaps), built in code of the cave's vine material
/// (SmsPeteyCage: the cage, the vine to his leaf, and the prisoner, carried beside it switched off until he is free -- then put down on the
/// ledge as the islander he is, SmsNpc.SmsPutDown). He puts each where it is every physics frame (the tips of his leaves are the joints
/// jnt_Rhand8 and jnt_Lhand8). The sweep's mark is Cave/CaveSweepMark.gdshader (SmsCaveSandFx.SweepMark); where the sweep will stop is found
/// before it begins, with a ray every three degrees. A cage that hangs from his leaf keeps Mario out of itself (he is moved aside; it does
/// not hurt) -- but not the one he is smashing down; one that stands in the sand is solid to Mario and never to him.
/// Place him ON THE SAND where he is to come up (he is hidden in play until then), facing where Mario will be.
/// Knobs: the groups "The cave fight (348)", "Stuck in the sand (349)", "FLUDD's two boxes (349)", "His attacks from the air (350)" (AirAttacks
/// off = 349's loop alone; OnlyAttack = one of them, to look at it; 354: AttackAfterSeconds, AttackAfterSeconds2 and AttackAfterSeconds3,
/// each round's hover before he attacks), "His dive and its rocks (351)" (DiveFromRound; DiveKinds = one of the two
/// dives, to look at it; 358: DiveBlocks, DiveBlockStep, DiveBlockRise, DiveHopSeconds, DiveLeapHeight, DiveLeapMetres,
/// DiveLeapSeconds, DiveRocks, RockSpreadRadius, RockLobHeight, AimedRockRadius, RockRollSpeed, AimedRockLead; 363: DiveBlockHeight,
/// DiveBlockAway, DiveFlyUpSpeed, DiveCameraShows, DiveCameraBack, DiveFlips, DiveRocksWide, DiveRocksWideLast, RockWideFrom,
/// RockWideTo, RockSecondsPerMetre), "His seeds (351)" (SeedsFromRound), "His pit in the sand (352)" (PitFromRound), "His leaf spin (352)"
/// (SpinFromRound; OnlyAttack = SpinOnly to look at it in any round; 355: FLUDD's line HintSpin, and HintWornOut in the dive's group;
/// 357, its look: SpinTurnsPerSecond, SpinCoilDeg, SpinLeanDeg, SpinWobbleDeg) and "His cages (353)" (CagesFromRound, Cages, CagePrisoner; OnlyAttack =
/// CagesOnly to look at them in any round) and "His hanging head (362)" (HangFromRound; OnlyAttack = HangOnly to look at it in any
/// round; HangSwings, HangSwingSeconds, HangBlockHeight, HangFollowSpeed; FLUDD's line HintHang). Readouts for the drives: NerveNameNow (the
/// base), Rises, Hovers, Falls, Burials, Wakes, Snaps, SnapUps, Bites, Roars, Chokes, HeadPounds, Sinks, DigOuts, ClearThrows, IsGone, FlyHitsNow /
/// FlyHitsTotal, HeadDrops / ChokeDropsNow, HeightNow, BuriedNow, DazedLeftSeconds, AwakeForSeconds, MoundNow, HeadBlocks, CapSpotNow / BiteSpotNow /
/// SnapSpotNow / HeadSpotNow, HeadHintsSaid / HintBoxNow (and the base's HintsShown / LastHint; of 355 BreathHintsSaid, SpinHintsSaid), MusicStarted; and of 350 RoundNow, Spits,
/// BallsLaunched / BallsLanded / BallsBlocked / BallsOnMario / BallsLost / BallsHurt, Puddles, LastBallSpot / LastBallEnding / LastBallTarget,
/// MouthSpotNow, GoopDegree / GoopAt, Slams, SlamPhaseNow, SlamHits, ShadowOn / ShadowSpotNow, RingRadiusNow / RingSpotNow, RingHits, RingsCleared;
/// and of 351 Dives, DivePhaseNow, DiveFlipNow, TunnellingNow (358: BlocksCalled / BlocksNow / BlocksBurst, DiveHops, DivePitchNow, BlockTop; 363: DiveWayNow, DiveRowNow, DiveShownNow, DiveTopNow, RocksWide, SpreadSpotNow), RocksThrown / RocksLanded / RocksBroken / RocksOnMario / RocksSpent / RocksHurt,
/// LastRockSpot / LastRockEnding / LastRockTarget, SeedSpits, SeedsThrown / SeedsLanded / SeedsLost, LastSeedSpot, PiranhasNow / PiranhasPlanted /
/// PiranhasCleared, PiranhaAt; and of 352 Pits, PitsRunOut, PitPhaseNow, PitRadiusNow, PitSpotNow, PitPullingNow, PitPulledMetres, Gulps,
/// MarioHeldNow, Spins, SpinPhaseNow, SpinWayNow, SpinCatches, SpinCrashes, LastCrashSpot, SpinsRunOut (and the base's HipDrops,
/// NavelPosMetres, WeakPointNow for the pound on his navel; of 357, the spin's look: SpinRateNow, SpinTurnsNow, SpinCoilNow,
/// SpinLeanNow, SpinWhirlNow, SpinSmearNow, SpinWhirlShown); and of 353 CageAttacks, CagePhaseNow, CageNow, CagesLeft, CageSweeps,
/// CageVineHits / CageHits, CageSweepsCut, CageSmashes / CageSmashHits, CagesStuck / CagesBurst / CagesTakenBack, PrisonersFreed /
/// PrisonersSettled, CageHintsSaid, CageStateOf / CageSpotOf / CageTopOf / CageSolidOf / CagePrisonerOf / FreedPrisoner, SweepMarkOn,
/// SweepSpotNow / SweepYawNow / SweepFromNow / SweepStopNow / SweepAtNow, SmashSpotNow / SmashLockedNow, MarioSpotNow; and of 362
/// Hangs, HangPhaseNow, HangBlockNow / HangFootNow / HangHeadNow, HangAngleNow, HangWayNow, HangLaneHalfNow, HangCordNow,
/// HangMarkOn, HangPassesNow / HangPasses, HangHits, HangsEnded, HangHintsSaid, HangNode.
/// </summary>
public partial class SmsPeteyCaveBoss : SmsBossPakkun
{
    [ExportGroup("The cave fight (348)")]
    /// <summary>The level's arrival (SmsPeteyCaveIntro): he stays under the sand until it says Mario has landed. Empty or missing = he comes up at once.</summary>
    [Export] public NodePath IntroPath = "../CaveIntro";
    /// <summary>He starts the level's music as he comes up (the intro's held music, or the base's StageMusic).</summary>
    [Export] public bool StartsMusic = true;
    /// <summary>Seconds after Mario has landed before he comes up: the sand stirs twice in that time. The same wait, with the same two stirs, after
    /// a pound has sent him under.</summary>
    [Export(PropertyHint.Range, "0,10,0.1")] public float RiseDelaySeconds = 1.6f;
    /// <summary>How deep under the sand he waits and goes (metres): deeper than he is tall.</summary>
    [Export(PropertyHint.Range, "8,20,0.1")] public float RiseDepth = 11.5f;
    /// <summary>Metres a second he comes up out of the sand at.</summary>
    [Export(PropertyHint.Range, "2,40,0.5")] public float RiseSpeed = 14f;
    /// <summary>His feet over the sand while he HOVERS (metres): low, so FLUDD's plain stream reaches him from the ground (it leaves the nozzle a
    /// metre up and never climbs much; with the stick pulled back it goes up, the game's own aim).</summary>
    [Export(PropertyHint.Range, "0.5,8,0.1")] public float HoverHeight = 1.6f;
    /// <summary>His feet over the sand at the middle of a flight from spot to spot.</summary>
    [Export(PropertyHint.Range, "1,14,0.1")] public float FlyHeight = 6f;
    /// <summary>Metres a second he flies at (the game's mSLFlySpeed, 5 u a tick, is 8.1).</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float FlySpeedMetres = 8f;
    /// <summary>How far from Mario the spot he flies to and hovers at is.</summary>
    [Export(PropertyHint.Range, "3,25,0.5")] public float HoverDistance = 10f;
    /// <summary>Seconds he hovers at a spot before he flies on (the game's mSLHoverTimer: 1200 ticks).</summary>
    [Export(PropertyHint.Range, "1,60,0.5")] public float HoverSeconds = 10f;
    /// <summary>The middle of the room he flies in and its radius (metres): inside the ledge, so he never meets the stone on it.</summary>
    [Export] public Vector3 ArenaCentre = Vector3.Zero;
    [Export(PropertyHint.Range, "5,34,0.5")] public float FlyRadius = 24f;
    /// <summary>The drops of FLUDD's water on him, hovering, that knock him out of the air (the game: 1). The hose puts about 90 drops a second on
    /// what it is held on, so 220 is two and a half seconds of water kept on him. The count runs down (30 a second) once FlyHitHoldSeconds have
    /// passed without a drop.</summary>
    [Export(PropertyHint.Range, "1,1000,1")] public int FlyHitsToFall = 220;
    [Export(PropertyHint.Range, "0.1,5,0.1")] public float FlyHitHoldSeconds = 1.2f;
    /// <summary>356 (Jaysonn: "we should make it more like 6 hits since 3 is way to easy rember we want this fight to be flashy and hard like
    /// king boo"): how many hits each of his three rounds takes. 2 = SIX HITS in all -- the first two are round 1, the next two round 2,
    /// the last two round 3, so each round's attacks and its way of bringing him down have to be met twice. 1 = the game's three. Read as
    /// the fight begins: changing it later, before his first hit, sets his hit points again (a level may; the drives do).</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int HitsPerRound
    {
        get => _hitsPerRound;
        set { _hitsPerRound = Math.Clamp(value, 1, 4); if (_hitsSet && HeadPounds == 0 && HipDrops == 0) _hp = 3 * _hitsPerRound; }
    }
    private int _hitsPerRound = 2; private bool _hitsSet;
    /// <summary>The sand he throws up (SmsCaveSandFx) and the heap round his neck while he is stuck.</summary>
    [Export] public bool SandFx = true;
    [Export] public bool SandMound = true;
    /// <summary>His voices from the game's own bank, by name (empty = none): coming up, knocked out of the air, going into the sand, bursting.</summary>
    [Export] public string RiseSe = "MSD_SE_BS_BSPAKU_GETUP1", FallSe = "MSD_SE_BS_BSPAKU_FALL", PlungeSe = "MSD_SE_BS_BSPAKU_FALL_END";

    [ExportGroup("Stuck in the sand (349)")]
    /// <summary>How deep his feet are while he is DAZED (metres): only the top of his head shows -- 2.2 m of it, 6.5 m across; a jump gets Mario over it.</summary>
    [Export(PropertyHint.Range, "7,11,0.1")] public float DeepDepth = 9.0f;
    /// <summary>How deep his feet are while he is AWAKE (metres): his chin on the sand, his head out of it (5.3 m tall, 7 m wide).</summary>
    [Export(PropertyHint.Range, "4,9,0.1")] public float AwakeDepth = 6.4f;
    /// <summary>Seconds he lies dazed after the crash; the first crash of the fight (FLUDD is still saying what to do); after choking on the water.</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float DazedSeconds = 6f;
    [Export(PropertyHint.Range, "1,30,0.5")] public float FirstDazedSeconds = 8f;
    [Export(PropertyHint.Range, "1,30,0.5")] public float ChokedSeconds = 5f;
    /// <summary>Seconds awake in one burial (dazed time is not counted) before he digs himself out and flies again.</summary>
    [Export(PropertyHint.Range, "3,120,1")] public float AwakeSeconds = 14f;
    /// <summary>Awake, the degrees a tick his head turns after Mario (120 ticks a second: 0.8 is 96 degrees a second).</summary>
    [Export(PropertyHint.Range, "0.1,4,0.05")] public float AwakeTurnDegPerTick = 0.8f;
    /// <summary>He roars this long after waking, and then every RoarEverySeconds (from roar to roar).</summary>
    [Export(PropertyHint.Range, "0.5,20,0.5")] public float RoarFirstSeconds = 2.5f;
    [Export(PropertyHint.Range, "3,30,0.5")] public float RoarEverySeconds = 5f;
    /// <summary>The drops of FLUDD's water in his roaring mouth that make him choke: the hose puts about 90 a second on what it is held on, so 45 is
    /// half a second of water. They count with Mario within RoarMouthAngle degrees of where he faces (the game's own rule for its mouth: Mario in
    /// front of him).</summary>
    [Export(PropertyHint.Range, "1,400,1")] public int ChokeDrops = 45;
    [Export(PropertyHint.Range, "10,180,1")] public float RoarMouthAngle = 60f;
    /// <summary>The bite forward: how far in front of him his jaws shut (metres), how far round that spot the bite reaches, and how near to it Mario
    /// has to be to set it off (less than the reach: at its edge he does not).</summary>
    [Export(PropertyHint.Range, "3,8,0.1")] public float BiteAhead = 5.0f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float BiteRadius = 3.2f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float SnapTriggerRadius = 2.7f;
    /// <summary>Seconds after waking, and after a bite, before the next bite forward.</summary>
    [Export(PropertyHint.Range, "0,10,0.1")] public float SnapCooldownSeconds = 1.4f;
    /// <summary>The bite overhead: Mario this high over the sand (metres), within SnapUpRadius of the middle of his head.</summary>
    [Export(PropertyHint.Range, "2,6,0.1")] public float SnapUpFromHeight = 3.0f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float SnapUpRadius = 3.6f;
    /// <summary>The bite throws Mario as the game's own bite does (SMS_ThrowMario), at this speed (the game's units a tick; its own is 100. At 50 he
    /// landed 11 m from the bite, at 35 six). And Mario standing where Petey comes up out of the sand is thrown clear of him, unhurt, at ClearThrowSpeed.</summary>
    [Export(PropertyHint.Range, "10,120,1")] public float BiteThrowSpeed = 40f;
    [Export(PropertyHint.Range, "10,120,1")] public float ClearThrowSpeed = 35f;
    /// <summary>His voices in the sand, from the game's own bank (empty = none): dazed, waking, the bite, the roar, choking, a pound, the last pound,
    /// digging out.</summary>
    [Export] public string DazedSe = "MSD_SE_BS_BSPAKU_DRUNK", WakeSe = "MSD_SE_BS_BSPAKU_GETUP2", SnapSe = "MSD_SE_BS_BSPAKU_SWING", RoarSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE",
        ChokeSe = "MSD_SE_BS_BSPAKU_GARGLE", PoundSe = "MSD_SE_BS_BSPAKU_DAMAGE", LastPoundSe = "MSD_SE_BS_BSPAKU_DOWN", DigOutSe = "MSD_SE_BS_BSPAKU_RETURN";

    [ExportGroup("His attacks from the air (350)")]
    /// <summary>Hovering, he attacks: goop balls and the body slam, turn about. Off = he only hovers (HoverSeconds) and flies on, as in 348.</summary>
    [Export] public bool AirAttacks = true;
    public enum AirAttack { Both, GoopBallsOnly, SlamOnly, DiveOnly, SpinOnly, CagesOnly, HangOnly }
    /// <summary>Which of them: all that the round has, turn about (the fight; "Both" is 350's name for it), or one only (to try it).</summary>
    [Export] public AirAttack OnlyAttack = AirAttack.Both;
    /// <summary>Seconds he hovers at a spot before he attacks, in round 1, in round 2 and in round 3 (354: each round has its own, and
    /// RoundSpeedUp does not shorten them again). FLUDD needs FlyHitsToFall drops on him: 2.5 s of the hose from 5 m. ROUND 1 (4.5):
    /// FLUDD has him to itself -- he stops HoverDistance (10 m) from Mario, and a player who runs up to him at once and holds R has him
    /// down 3.4 s after he stopped (driven: 0.4 s to see it, 0.6 s to run, 2.4 s of water), a second before he would attack.
    /// ROUNDS 2 AND 3 (2.0, 1.6): less than the hose needs, so the round OPENS WITH ITS OWN ATTACK (the dive; the leaf spin) and he is
    /// brought down through his attacks -- out of breath after the dive, on his back after the spin or a burst cage -- or by FLUDD on
    /// his goop balls' turn, when he hovers on through the spit.</summary>
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds = 4.5f;
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds2 = 2.0f;
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds3 = 1.6f;
    /// <summary>GOOP BALLS: how many he spits in a row with 3 and with 2 hit points left, and with 1.</summary>
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBalls = 3;
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBallsLast = 5;
    /// <summary>A ball's flight, the time the player has to move: seconds for a throw of no length, and seconds more for each metre it has
    /// to go (10 m: 0.55 + 0.2 = 0.75 s). 356 (Jaysonn: "the balls he spits should be alot bigger and faster"): they were 0.9 and 0.03,
    /// 1.2 s for 10 m.</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float BallSeconds = 0.55f;
    [Export(PropertyHint.Range, "0,0.2,0.005")] public float BallSecondsPerMetre = 0.02f;
    /// <summary>The ball's radius (metres); how far round where it lands it hurts; the width of the puddle it leaves, in the game's units (74 to
    /// the metre: 520 is 7 m). 356: twice the size it was (0.85 m, 2.0 m, 380).</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float BallRadius = 1.7f;
    [Export(PropertyHint.Range, "0.5,6,0.1")] public float BallHurtRadius = 3.2f;
    [Export(PropertyHint.Range, "64,800,8")] public float BallPuddleUnits = 520f;
    /// <summary>THE BODY SLAM: how high he climbs (his feet over the sand, metres); how fast he, and his shadow on the sand, follow Mario
    /// (metres a second: Mario sprints at 12.9); for how long once he is up there; and how long he hangs still before he drops.</summary>
    [Export(PropertyHint.Range, "6,20,0.5")] public float SlamHeight = 12f;
    [Export(PropertyHint.Range, "2,16,0.5")] public float SlamChaseSpeed = 9f;
    [Export(PropertyHint.Range, "0.3,6,0.1")] public float SlamAimSeconds = 1.4f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float SlamHangSeconds = 0.5f;
    /// <summary>Where he lands: how far round it his body hits Mario. The wave of sand that runs out from there: from this radius to that, at
    /// this many metres a second; how near its crest it hurts, and how high over the sand Mario's feet have to be to clear it (a jump does;
    /// so do the ledge and any stone).</summary>
    [Export(PropertyHint.Range, "2,8,0.1")] public float SlamRadius = 4.0f;
    [Export(PropertyHint.Range, "1,10,0.5")] public float RingFromRadius = 3f;
    [Export(PropertyHint.Range, "10,60,1")] public float RingToRadius = 34f;
    [Export(PropertyHint.Range, "4,40,0.5")] public float RingSpeed = 14f;
    [Export(PropertyHint.Range, "0.3,3,0.1")] public float RingBand = 1.0f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float RingClearHeight = 0.5f;
    /// <summary>Each round after the first (two hit points left, then one) his attacks are this much faster -- the spit, the balls, his chase,
    /// the wave -- and his waits within them (aiming, hanging) that much shorter. 0.12: 12 % in round 2, 24 % in round 3. (How long he
    /// hovers BEFORE an attack is each round's own knob since 354: AttackAfterSeconds, ...2, ...3.)</summary>
    [Export(PropertyHint.Range, "0,0.5,0.01")] public float RoundSpeedUp = 0.12f;
    /// <summary>A ball's burst, from the game's own bank (empty = none).</summary>
    [Export] public string BallSe = "MSD_SE_BS_BSPAKU_POLLUT_GND";

    [ExportGroup("His dive and its rocks (351)")]
    /// <summary>THE DIVE joins his attacks from the air from this round on (1 = from the start; 4 = never). A round is a hit point off him.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int DiveFromRound = 2;
    public enum DiveKind { Both, FlipOnly, SailorOnly }
    /// <summary>358 (Jaysonn: "depedning if he does a front flips going into the ground its a spread rock attack. if he sailor dives (stright
    /// dive) then it should be one rock targeted at mario"). How he dives off his blocks says how the rocks come. FRONT FLIPS -- curled
    /// up, head over heels DiveFlips times and a half (363) -- and he spits ROCKS EVERYWHERE, each onto a marked spot. A SAILOR DIVE --
    /// stiff as a pole, tipped over once -- and ONE rock comes, big and fast, along the sand at Mario. Both = turn about, the flips first.</summary>
    [Export] public DiveKind DiveKinds = DiveKind.Both;
    /// <summary>358, THE BLOCKS (Jaysonn: "him spawning blocks for him to jump off of like in parthners in time"): how many wooden blocks
    /// he calls up; a block's size (metres); how far each is beyond the one before, and above it; seconds between two appearing;
    /// seconds a hop from block to block takes (its flight, and a moment on the block), and how high it arcs. 363: they are A ROW,
    /// side by side (DiveBlockStep = the block's size, DiveBlockRise 0; a rise makes them a stair again, as 358 had them).</summary>
    [Export(PropertyHint.Range, "1,5,1")] public int DiveBlocks = 3;
    [Export(PropertyHint.Range, "1.5,5,0.1")] public float DiveBlockSize = 3.2f;
    [Export(PropertyHint.Range, "0,6,0.1")] public float DiveBlockStep = 3.2f;
    [Export(PropertyHint.Range, "0,4,0.1")] public float DiveBlockRise = 0f;
    [Export(PropertyHint.Range, "0.05,1,0.01")] public float DiveBlockEverySeconds = 0.16f;
    [Export(PropertyHint.Range, "0.15,1.5,0.01")] public float DiveHopSeconds = 0.42f;
    [Export(PropertyHint.Range, "0,4,0.1")] public float DiveHopArc = 1.2f;
    /// <summary>363, HIGH IN THE ARENA (Jaysonn, with a picture of Partners in Time's row of three blocks high over the brothers: "we
    /// can have him spawn the blocks high in the aerna like in the picture"): how high over the sand the row's top is (metres: the
    /// wall is 28.8 m tall before the roof closes in); how far from Mario it is called up, the way the player is looking (as far
    /// as the cave has room that way; with none, or with him hovering in the way, the nearest way round that has room and is
    /// clear of him); metres a second he flies up to its first block from his hover. THE GAME'S CAMERA SHOWS HIM UP THERE, from his calling the blocks until he is in the sand (off: it is left
    /// alone, and he is over the top of the picture): it looks up until the top of his leap is in the picture, and draws back --
    /// DiveCameraBack metres at most, and never through the cave's wall or into him -- until Mario is in it as well, small, at
    /// the bottom, as in Jaysonn's picture. It is the picture only that changes: the stick means what it did
    /// (SunshineCamera.SmsLookUpAt).</summary>
    [Export(PropertyHint.Range, "4,24,0.5")] public float DiveBlockHeight = 13f;
    [Export(PropertyHint.Range, "10,40,1")] public float DiveBlockAway = 26f;
    [Export(PropertyHint.Range, "6,40,1")] public float DiveFlyUpSpeed = 18f;
    [Export] public bool DiveCameraShows = true;
    [Export(PropertyHint.Range, "0,20,0.5")] public float DiveCameraBack = 12f;
    /// <summary>THE LEAP off the last block: how high over it he goes and how far along (metres); seconds he goes up (the sailor dive
    /// tips over in that time; the flip turns from the block to the sand); seconds the sailor dive hangs head down before it drops.
    /// 363 (Jaysonn: "doing front flips"): how many WHOLE front flips he turns on his way from the block to the sand, before the
    /// half turn that takes him in head first (2: two and a half times head over heels).</summary>
    [Export(PropertyHint.Range, "1,10,0.5")] public float DiveLeapHeight = 3.5f;
    [Export(PropertyHint.Range, "0,14,0.5")] public float DiveLeapMetres = 6f;
    [Export(PropertyHint.Range, "0.4,3,0.05")] public float DiveLeapSeconds = 0.95f;
    [Export(PropertyHint.Range, "0,2,0.05")] public float DiveHangSeconds = 0.25f;
    [Export(PropertyHint.Range, "1,5,1")] public int DiveFlips = 2;
    /// <summary>Under the sand he goes for Mario, a heap of sand running over him: metres a second; how far from Mario he stops after a
    /// flip (the rocks come out there, and there he comes up) and after a sailor dive (farther: the one rock needs room to be seen
    /// coming); the least and the most seconds he is on his way.</summary>
    [Export(PropertyHint.Range, "2,20,0.5")] public float TunnelSpeed = 8f;
    [Export(PropertyHint.Range, "3,16,0.5")] public float TunnelStopShort = 8f;
    [Export(PropertyHint.Range, "3,20,0.5")] public float AimedStopShort = 11f;
    [Export(PropertyHint.Range, "0.2,4,0.1")] public float TunnelLeastSeconds = 1.0f;
    [Export(PropertyHint.Range, "1,10,0.1")] public float TunnelMostSeconds = 4.0f;
    /// <summary>THE ROCKS HE SPITS, after a flip. ROUND MARIO: how many in rounds 1 and 2 and in round 3; how far from the spot Mario
    /// is on the others come down (a ring round it: the first comes down on him); seconds between two leaving his mouth; a rock's
    /// flight (the time to get out from among the marks), how far round its landing it hurts, and its radius.</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int DiveRocks = 5;
    [Export(PropertyHint.Range, "1,12,1")] public int DiveRocksLast = 7;
    [Export(PropertyHint.Range, "2,10,0.1")] public float RockSpreadRadius = 5f;
    [Export(PropertyHint.Range, "0,0.5,0.01")] public float RockSpreadEverySeconds = 0.09f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float RockLobSeconds = 1.25f;
    /// <summary>363, EVERYWHERE (Jaysonn: "doing front flips to then spit rocks everywhere"): how many MORE rocks he spits out over
    /// the rest of the cave, in rounds 1 and 2 and in round 3 -- each to its own bearing from Mario, evenly round, between
    /// RockWideFrom and RockWideTo metres from him (never nearer: between the ring and them there is room to stand) -- and how much
    /// longer a rock flies for each metre it goes beyond the ring (seconds).</summary>
    [Export(PropertyHint.Range, "0,24,1")] public int DiveRocksWide = 8;
    [Export(PropertyHint.Range, "0,24,1")] public int DiveRocksWideLast = 11;
    [Export(PropertyHint.Range, "7,20,0.5")] public float RockWideFrom = 9.5f;
    [Export(PropertyHint.Range, "10,40,0.5")] public float RockWideTo = 24f;
    [Export(PropertyHint.Range, "0,0.1,0.005")] public float RockSecondsPerMetre = 0.025f;
    /// <summary>358: how high over the straight line to its mark a lobbed rock goes (metres). High, it comes down steeply on its mark;
    /// on a flat arc a rock bound for a mark beyond Mario went through him on its way there (driven: on the ledge, between the marks).</summary>
    [Export(PropertyHint.Range, "2,16,0.5")] public float RockLobHeight = 9f;
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float RockHurtRadius = 1.8f;
    [Export(PropertyHint.Range, "0.3,1.6,0.05")] public float RockRadius = 0.8f;
    /// <summary>THE ONE, after a sailor dive: its radius (it is twice that tall: a held jump clears 3.4 m), its speed (metres a second:
    /// Mario sprints at 12.9), how much of the way it is aimed ahead of a Mario who is moving (1 = where he will be when it gets
    /// there), and seconds the sand heaves over him before it comes out (the cue to jump by).</summary>
    [Export(PropertyHint.Range, "0.5,2,0.05")] public float AimedRockRadius = 1.2f;
    [Export(PropertyHint.Range, "3,25,0.5")] public float RockRollSpeed = 14f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float AimedRockLead = 0.9f;
    [Export(PropertyHint.Range, "0.1,2,0.05")] public float AimedRockHeaveSeconds = 0.5f;
    /// <summary>The rocks thrown, he comes up where he is OUT OF BREATH: stuck and dazed, as after a knock-down, for this long -- the opening.</summary>
    [Export(PropertyHint.Range, "1,20,0.5")] public float DiveBreathSeconds = 6f;
    /// <summary>355: what FLUDD says the first time he comes up out of breath after a dive, on the HUD's balloon; empty = nothing.
    /// Round 2 opens with the dive and its hover is too short for the hose (354): this is the round's way in, said at the moment it is
    /// there. Said once, and never on top of FLUDD's two boxes about his head (which come again by their own rule if he is left).</summary>
    [Export(PropertyHint.MultilineText)] public string HintWornOut = "He's worn out!\nGo for the\nhead!";
    /// <summary>The sounds of it, from the game's own bank (empty = none): his voice as he calls up his blocks, each rock he throws up, and a
    /// rock breaking (his own landing's thud, played higher and softer). 358: a block appearing (his leaves' swish, played high) and a
    /// block bursting under his push (the same thud, higher still).</summary>
    [Export] public string DiveSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", RockSe = "MSD_SE_BS_BSPAKU_SWING", RockBreakSe = "MSD_SE_BS_BSPAKU_FALL_END";
    [Export] public string BlockSe = "MSD_SE_BS_BSPAKU_SWING", BlockBreakSe = "MSD_SE_BS_BSPAKU_FALL_END";

    [ExportGroup("His seeds (351)")]
    /// <summary>THE SEEDS: awake in the sand he spits them from this round on (1 = from the start; 4 = never), once each time he wakes.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int SeedsFromRound = 2;
    /// <summary>Seconds awake before he spits them; how many (the clip has three spits); how far from Mario each comes down (least, most), its
    /// flight, and the width of the goop it leaves (the game's units, 74 to the metre: the piranha cleans 160 of it when it is hit).</summary>
    [Export(PropertyHint.Range, "0.2,10,0.1")] public float SeedsAfterSeconds = 1.2f;
    [Export(PropertyHint.Range, "1,3,1")] public int SeedsPerSpit = 3;
    [Export(PropertyHint.Range, "2,12,0.5")] public float SeedNearest = 5f;
    [Export(PropertyHint.Range, "3,16,0.5")] public float SeedFarthest = 8f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float SeedSeconds = 1.3f;
    [Export(PropertyHint.Range, "96,480,8")] public float SeedPuddleUnits = 240f;
    /// <summary>The most piranhas of his in the cave at once: with that many up he spits none.</summary>
    [Export(PropertyHint.Range, "1,8,1")] public int MaxPiranhas = 3;
    /// <summary>What a seed plants: the game's fixed piranha (it comes up out of goop when Mario is near, spits three seeds, and ducks under at
    /// water or a stomp, cleaning its spot).</summary>
    [Export] public PackedScene PiranhaScene;
    /// <summary>The sounds of it, from the game's own bank (empty = none): each spit (the game's own for his goop ball), and a seed going into
    /// the sand (the fixed piranha's own seed sinking).</summary>
    [Export] public string SeedSe = "MSD_SE_BS_BSPAKU_SHOOT", SeedLandSe = "MSD_SE_EN_PAKKUN_SEED_SINK";

    [ExportGroup("His pit in the sand (352)")]
    /// <summary>THE PIT: awake in the sand he opens it from this round on (1 = from the start; 4 = never), once each time he wakes, when
    /// his first roar would come.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int PitFromRound = 3;
    /// <summary>How far from his mouth the sand runs in (metres: the whirl's rim is where the pull begins); seconds it takes to spread that
    /// far (the tell: the pull grows with it); seconds it then pulls; seconds it takes to die away.</summary>
    [Export(PropertyHint.Range, "5,20,0.5")] public float PitRadius = 11f;
    [Export(PropertyHint.Range, "0.3,4,0.1")] public float PitOpenSeconds = 1.2f;
    [Export(PropertyHint.Range, "1,15,0.5")] public float PitSeconds = 5f;
    [Export(PropertyHint.Range, "0.2,3,0.1")] public float PitCloseSeconds = 0.7f;
    /// <summary>How fast the sand carries Mario toward the mouth (metres a second) at the rim and at the mouth -- only while his feet are on
    /// the sand: not in the air, not on stone or the ledge. (He runs at 12.9.)</summary>
    [Export(PropertyHint.Range, "0.5,12,0.1")] public float PitPullRim = 3f;
    [Export(PropertyHint.Range, "1,14,0.1")] public float PitPullCore = 9f;
    /// <summary>How near the middle of his mouth Mario is taken (metres), and how deep in the sand Petey sits while he gapes (at 7.2 his
    /// lower jaw is under the sand and his upper jaw stands 5 m over it).</summary>
    [Export(PropertyHint.Range, "1,5,0.1")] public float PitMouthRadius = 2.2f;
    [Export(PropertyHint.Range, "6.4,9,0.1")] public float PitDepth = 7.2f;
    /// <summary>THE GULP (the pit's and the spin's): how hard he spits Mario out again (the game's units a tick, as the bite's throw).</summary>
    [Export(PropertyHint.Range, "10,80,1")] public float GulpThrowSpeed = 40f;
    /// <summary>The sounds of it, from the game's own bank (empty = none): the pit opening (his roar's voice, deeper), his jaws shutting on
    /// Mario (his bite's), his chewing (the game's own swallow), his spitting him out (the game's own for his goop).</summary>
    [Export] public string PitSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE", GulpSe = "MSD_SE_BS_BSPAKU_SWING", ChewSe = "MSD_SE_BS_BSPAKU_SWALLOW", GulpSpitSe = "MSD_SE_BS_BSPAKU_VO_HAKU";

    [ExportGroup("His leaf spin (352)")]
    /// <summary>THE SPIN joins his attacks from the air from this round on (1 = from the start; 4 = never): the round opens with it.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int SpinFromRound = 3;
    /// <summary>Seconds he winds himself up, his leaves wrapped round him, as he comes down onto the sand (the tell); the most seconds he
    /// spins if nothing stops him.</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float SpinWindSeconds = 0.9f;
    [Export(PropertyHint.Range, "2,20,0.5")] public float SpinSeconds = 8f;
    /// <summary>How fast he goes over the sand (metres a second: Mario runs at 12.9, and each round after the first Petey is RoundSpeedUp
    /// faster); how fast his way bends toward Mario (degrees a second: the less, the wider he swings past a Mario who steps aside); how
    /// many times a second he turns round (357: 3; it was 1.8, which read as a model being turned).</summary>
    [Export(PropertyHint.Range, "4,20,0.5")] public float SpinSpeed = 11.5f;
    [Export(PropertyHint.Range, "10,180,5")] public float SpinTurnDegPerSecond = 50f;
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float SpinTurnsPerSecond = 3f;
    /// <summary>357 (Jaysonn: "the spin attack should look more like hes spinning"), the LOOK of it. In the tell he COILS himself back
    /// this many degrees against the way he will turn, and lets go; spinning he LEANS this many degrees the way he goes and ROCKS this
    /// many more, round and round, as a top does (0 = none of that one). The whirl round him -- the smear his leaves leave, the blur
    /// of his own colours and the wind's streaks -- is SmsCaveSandFx.SpinWhirl; the swirl on the sand under him SmsCaveSandFx.Swirl.</summary>
    [Export(PropertyHint.Range, "0,180,5")] public float SpinCoilDeg = 80f;
    [Export(PropertyHint.Range, "0,30,1")] public float SpinLeanDeg = 12f;
    [Export(PropertyHint.Range, "0,15,0.5")] public float SpinWobbleDeg = 5f;
    /// <summary>How far from his middle his leaves catch Mario (metres: the dark patch under him has this edge) and how high off the sand
    /// they still catch him (the ledge is over it); how far from his middle he meets the ledge's face, a trunk or a stone -- his leaves'
    /// tips: it knocks him onto his back.</summary>
    [Export(PropertyHint.Range, "1.5,6,0.1")] public float SpinGrabRadius = 3.8f;
    [Export(PropertyHint.Range, "0.5,4,0.1")] public float SpinGrabHeight = 1.6f;
    [Export(PropertyHint.Range, "1,5,0.1")] public float SpinBodyRadius = 3.4f;
    /// <summary>Knocked onto his back his NAVEL is open for this long (the game's own tumble, its pound and its hand-over): a ground pound
    /// on it is a hit.</summary>
    [Export(PropertyHint.Range, "2,20,0.5")] public float SpinDownSeconds = 7f;
    /// <summary>The sounds of it, from the game's own bank (empty = none): his voice as he winds up, each turn of his leaves, and his
    /// meeting the stone.</summary>
    [Export] public string SpinSe = "MSD_SE_BS_BSPAKU_FLY_NVOICE", SpinTurnSe = "MSD_SE_BS_BSPAKU_SWING", CrashSe = "MSD_SE_BS_BSPAKU_FALL_END";
    /// <summary>355: what FLUDD says as he begins to come down for his first spin (and again after HintAgainAfterMisses spins have ended
    /// without his meeting anything: they caught Mario or ran down), on the HUD's balloon; empty = nothing. Round 3 opens with the spin
    /// (354): this is the round's way in.</summary>
    [Export(PropertyHint.MultilineText)] public string HintSpin = "He can't stop\nwhen he spins!\nGet up on the\nledge!";

    [ExportGroup("His cages (353)")]
    /// <summary>THE CAGES join his attacks from the air from this round on (1 = from the start; 4 = never), after the spin: the second
    /// thing he does in the round. He has Cages of them (when all are broken the attack is gone), with CagePrisoner shut in each (a
    /// scene: one of the island's people; empty = a Pianta, assets/Sms/Npc/Pianta.tscn) -- or nobody, with CagesEmpty.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int CagesFromRound = 3;
    [Export(PropertyHint.Range, "1,2,1")] public int Cages = 2;
    [Export] public PackedScene CagePrisoner;
    [Export] public bool CagesEmpty = false;
    /// <summary>THE SWEEP. How far from his middle the cage runs along the sand (metres: the dark band's middle); how high off the sand
    /// Mario's feet have to be for the vine to go under him as it comes round (metres: a jump is 3.4), and for the cage itself.</summary>
    [Export(PropertyHint.Range, "7,16,0.5")] public float CageReach = 11f;
    [Export(PropertyHint.Range, "0.5,3,0.1")] public float CageVineClear = 1.7f;
    [Export(PropertyHint.Range, "2,6,0.1")] public float CageClear = 3.3f;
    /// <summary>Seconds he stands with them between one thing and the next, turning to Mario (each round after the first he is
    /// RoundSpeedUp faster in all of it -- his clips too: the wind-up of a sweep is 0.7 s, the sweep 0.6 s, the lift of the smash 0.9 s).</summary>
    [Export(PropertyHint.Range, "0.1,3,0.05")] public float CageHoldSeconds = 0.4f;
    /// <summary>THE SMASH. How far round its mark the cage hurts as it comes down (metres: the dark patch's edge), and how long before it
    /// comes down the patch stops following Mario (seconds: the time to get off it).</summary>
    [Export(PropertyHint.Range, "1.5,5,0.1")] public float CageSmashRadius = 2.6f;
    [Export(PropertyHint.Range, "0.2,1.5,0.05")] public float CageSmashLockSeconds = 0.75f;
    /// <summary>Seconds the cage is fast in the sand and he hauls at it -- the time to GROUND POUND IT OPEN; and, burst under him, how
    /// long he then lies on his back with his navel open (the game's own tumble).</summary>
    [Export(PropertyHint.Range, "1.5,12,0.5")] public float CageStuckSeconds = 4f;
    [Export(PropertyHint.Range, "2,20,0.5")] public float CageDownSeconds = 7f;
    /// <summary>What FLUDD says the first time a cage is fast in the sand (and again after HintAgainAfterMisses of them have gone
    /// unbroken), on the HUD's balloon; empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintCage = "That cage is\nstuck in the\nsand. Pound\nit open!";
    /// <summary>The sounds of it, from the game's own bank (empty = none): his heave as he hauls them up, each sweep, the cage coming
    /// down, the cage driven into the sand, and a cage bursting.</summary>
    [Export] public string CageHaulSe = "MSD_SE_BS_BSPAKU_GETUP1", CageSwingSe = "MSD_SE_BS_BSPAKU_SWING", CageSmashSe = "MSD_SE_BS_BSPAKU_FALL_END", CageStickSe = "MSD_SE_OBJ_KUGI_IMPACT", CageBreakSe = "MSD_SE_EN_PAKKUN_RIP";

    [ExportGroup("His hanging head (362)")]
    /// <summary>THE HANGING HEAD (Jaysonn, with a picture from Partners in Time: "i mean somthing like this where the head is hanging
    /// on a a block ... in ours its just a obsticle t dodge") joins his attacks from the air from this round on (1 = from the start;
    /// 4 = never): the second thing he does in a round, after the round's way in (the dive; from round 3 the spin).</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int HangFromRound = 2;
    /// <summary>THE BLOCK he spits up: its size (metres); how high over the sand its underside hangs -- HIGH in the arena, higher
    /// than the top of his own head as he hovers (12.6 m); and the seconds it takes up from his mouth.</summary>
    [Export(PropertyHint.Range, "1,4,0.1")] public float HangBlockSize = 2.2f;
    [Export(PropertyHint.Range, "8,20,0.5")] public float HangBlockHeight = 13f;
    [Export(PropertyHint.Range, "0.3,2,0.05")] public float HangBlockSeconds = 0.7f;
    /// <summary>THE HEAD that hangs from it by its tongue: its radius (metres); how near its middle Mario's body has to be to be
    /// hurt; how far over the sand its underside is at the lowest point of its swing (with twice its radius, how high its top is
    /// there: 2.05 m -- a jump clears it).</summary>
    [Export(PropertyHint.Range, "0.5,2,0.05")] public float HangHeadRadius = 0.9f;
    [Export(PropertyHint.Range, "0.6,3,0.05")] public float HangHurtRadius = 1.05f;
    [Export(PropertyHint.Range, "0.05,1.5,0.05")] public float HangSkim = 0.25f;
    /// <summary>THE SWING: how many times it goes by (and how many in the last round); the seconds one pass takes, end to end (each
    /// round after the first it is RoundSpeedUp faster); how far to each side of straight down its tongue goes (degrees).</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int HangSwings = 4;
    [Export(PropertyHint.Range, "1,12,1")] public int HangSwingsLast = 6;
    [Export(PropertyHint.Range, "1,4,0.05")] public float HangSwingSeconds = 1.9f;
    [Export(PropertyHint.Range, "20,80,1")] public float HangSwingDeg = 58f;
    /// <summary>The block drifts after Mario: metres a second (he runs at 12.9); how far from the cave's middle it goes at most (its
    /// head's swing stays over the sand, short of the ledge: on the ledge Mario is out of its reach). How fast the line of the swing
    /// turns to stay across the way from Petey to the block (degrees a second). How hard a hit throws Mario (the game's units a
    /// tick, as the bite's throw).</summary>
    [Export(PropertyHint.Range, "0,12,0.5")] public float HangFollowSpeed = 4.5f;
    [Export(PropertyHint.Range, "5,30,0.5")] public float HangRoom = 25f;
    [Export(PropertyHint.Range, "0,180,5")] public float HangTurnDegPerSecond = 45f;
    [Export(PropertyHint.Range, "4,60,1")] public float HangThrowSpeed = 30f;
    /// <summary>What FLUDD says as he spits the block up for the first time, on the HUD's balloon; empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintHang = "Jump that head\nwhen it swings\nat you!";
    /// <summary>The sounds of it, from the game's own bank (empty = none): his spit (the game's own for his goop ball), each pass of
    /// the head (his leaves' swish, played high) and the block bursting (his landing's thud, played high).</summary>
    [Export] public string HangSpitSe = "MSD_SE_BS_BSPAKU_SHOOT", HangSwingSe = "MSD_SE_BS_BSPAKU_SWING", HangBurstSe = "MSD_SE_BS_BSPAKU_FALL_END";

    [ExportGroup("FLUDD's two boxes (349)")]
    /// <summary>What FLUDD says the first time Petey is stuck in the sand, on the HUD's balloon (the base's ShowHints switches all hints off). Jaysonn's
    /// words, with a capital, an apostrophe and a full stop, broken into the balloon's narrow lines as the game's own are.</summary>
    [Export(PropertyHint.MultilineText)] public string HintSameTrick = "I don't think\nthe same trick\nis going to\nwork here.";
    /// <summary>The box after it.</summary>
    [Export(PropertyHint.MultilineText)] public string HintGoForHead = "I think we\nshould go for\nthe head!";
    /// <summary>Seconds each box stays up (the balloon's own hold is a second: too short for two boxes that follow one another).</summary>
    [Export(PropertyHint.Range, "1,10,0.1")] public float HintBoxSeconds = 2.6f;
    /// <summary>FLUDD says it again when this many burials have gone by without a pound (0 = only the once).</summary>
    [Export(PropertyHint.Range, "0,10,1")] public int HintAgainAfterMisses = 2;

    public const string CaveBuildMarker = "SMS364_PETEY_CAVE_THE_SPINS_ARMS_STRAIGHT_AND_REACHING_TO_GRAB";
    /// <summary>The fall out of the air: metres a second squared, and the kick up as the water knocks him (metres a second); the speeds he comes up to
    /// the surface and goes under at; how far under his dazed depth a pound sends him (the yell's open mouth is 4 m over the sand).</summary>
    private const float DropGravity = 34f, DropKick = 8f, TakeOffSpeed = 8f, SurfaceSpeed = 9f, SinkSpeed = 9f, SinkExtra = 5f, LastOutSeconds = 0.35f;
    /// <summary>The spit (the game's fly_pollut clip, 173 frames): the frame the ball leaves him (the game's own: tick 168 of its nerve), and for
    /// the balls after the first the frame he goes back from (his mouth shutting) and to (he begins to curl up again): 66 frames, 1.1 s a ball.
    /// The slam: metres a second he climbs at, metres a second squared he drops at, and how much faster than the game's his two clips on the
    /// sand run (flat on it, getting up).</summary>
    private const float SpitFrame = 84f, SpitAgainFrom = 112f, SpitAgainTo = 46f, SlamClimbSpeed = 10f, SlamGravity = 55f, SlamFlatRate = 1.5f, SlamGetUpRate = 1.3f;
    private const int UnderTicks = 72;
    /// <summary>The moments inside the buried clips that the fight reads, in seconds: kept in step by hand with the MARKS of
    /// tools/cave/gen_petey_buried_clips.gd, which writes the clips.</summary>
    public static class CaveClipMarks
    {
        public const float SnapShut = 0.40f, SnapUpShut = 0.31f, RoarOpenFrom = 0.40f, RoarOpenTo = 1.75f, WakeUpFrom = 0.15f, WakeUpTo = 0.60f, ChokeSinkFrom = 0.95f;
        /// <summary>351, the spit: the first seed leaves his mouth here, each of the next this long after the one before; the clip has this many.</summary>
        public const float SpitFirst = 0.50f, SpitEvery = 0.42f;
        public const int SpitCount = 3;
        /// <summary>352, the gulp: his jaws are shut over Mario from here (he is hidden), and here he spits him out.</summary>
        public const float GulpShut = 0.10f, GulpSpit = 1.45f;
        /// <summary>353, the cages. The haul: the cages come up out of the sand from here to the clip's end. A sweep: the wind-up, then
        /// the sweep itself, which takes the cage round him from SweepFrom to SweepTo (degrees from his front, + = to his left: his RIGHT
        /// cage's; his left cage's are the mirror of them), evenly, eased at both ends. The smash: the lift, then the fall.</summary>
        public const float HaulUp = 0.74f, HaulEnd = 1.12f, Wind = 0.70f, Sweep = 0.60f, SweepFrom = -115f, SweepTo = 50f, Lift = 0.90f, Fall = 0.32f;
    }
    // His head in the sand, MEASURED on his skinned mesh in the clips' own poses (tools/projectshine/petey_remake/buried349.gd with B349_MEASURE=1),
    // metres from where he stands, "ahead" along his facing. DAZED at 9.0 m: the top of his head is 2.1 to 2.4 m over the sand and 6.5 m across, its
    // middle a metre ahead of him -- a ball of 3.45 m whose middle is 1.25 m under the sand. AWAKE at 6.4 m: his head is 5.2 to 5.4 m tall and 7.1 m
    // wide -- a ball of 3.2 m, 2.3 m up. The bite overhead shuts over the middle of his head, his lips 6.1 to 6.9 m up: it catches Mario up to
    // SnapUpReach over the sand (a metre and a half over the lips), and he snaps at him up to SnapUpSees.
    private const float CapAhead = 1.0f, CapTop = 2.3f, CapBallRadius = 3.45f, CapBallY = -1.25f, CapReach = 3.1f;
    private const float HeadAhead = 0.35f, HeadBallRadius = 3.2f, HeadBallY = 2.3f, SnapUpReach = 8.5f, SnapUpSees = 10f;

    // ------------------------------------------------------------------------------------------------------------------ the buried clips
    private const string ClipLibrary = "res://assets/Sms/Enemy/BossPakkun/PeteyCaveClips.res", ClipLibraryName = "cave";
    private static readonly string[] CaveClips = { "idle", "dazed", "wake", "snap", "snapup", "roar", "choke", "squash", "digout", "spit", "gape", "gulp", "spin",
        "cagehold", "cagehaul", "cageswing_r", "cageswing_l", "cagesmash_r", "cagesmash_l", "cagetug_r", "cagetug_l", "hop", "tuck", "sailor", "spew" };
    /// <summary>The buried clips in his bck table: after the game's 30 (BckCave = 30 = the game's count), in CaveClips' order. (353: of a
    /// cage's clips the one for his RIGHT cage is named; the one for his left is the next.)</summary>
    public const int BckCave = 30, BckCaveIdle = BckCave, BckCaveDazed = BckCave + 1, BckCaveWake = BckCave + 2, BckCaveSnap = BckCave + 3, BckCaveSnapUp = BckCave + 4,
        BckCaveRoar = BckCave + 5, BckCaveChoke = BckCave + 6, BckCaveSquash = BckCave + 7, BckCaveDigOut = BckCave + 8, BckCaveSpit = BckCave + 9,
        BckCaveGape = BckCave + 10, BckCaveGulp = BckCave + 11, BckCaveSpin = BckCave + 12,
        BckCaveCageHold = BckCave + 13, BckCaveCageHaul = BckCave + 14, BckCaveCageSwing = BckCave + 15, BckCaveCageSmash = BckCave + 17, BckCaveCageTug = BckCave + 19,
        BckCaveHop = BckCave + 21, BckCaveTuck = BckCave + 22, BckCaveSailor = BckCave + 23,   // (358: on a block of his; the front flip; the sailor dive)
        BckCaveSpew = BckCave + 24;                                                            // (363: he spits his rocks out)
    // (360: the clip "swell", his swelling before he burst, went with the burst: the fight ends as the game's own does)
    private string[] _names; private int[] _frames; private bool[] _loops;
    protected override string[] BckNames => _names ?? base.BckNames;
    protected override int[] BckFrames => _frames ?? base.BckFrames;
    protected override bool[] BckLoops => _loops ?? base.BckLoops;

    // ------------------------------------------------------------------------------------------------------------------ the nerves
    protected const int NerveCaveHidden = NerveSpecies + 20, NerveCaveRise = NerveSpecies + 21, NerveCaveTakeOff = NerveSpecies + 22, NerveCaveFly = NerveSpecies + 23,
        NerveCaveHover = NerveSpecies + 24, NerveCaveDrop = NerveSpecies + 25, NerveCaveDazed = NerveSpecies + 26, NerveCaveWake = NerveSpecies + 27,
        NerveCaveAwake = NerveSpecies + 28, NerveCaveSnap = NerveSpecies + 29, NerveCaveSnapUp = NerveSpecies + 30, NerveCaveRoar = NerveSpecies + 31,
        NerveCaveChoke = NerveSpecies + 32, NerveCaveSquash = NerveSpecies + 33, NerveCaveSink = NerveSpecies + 34, NerveCaveDigOut = NerveSpecies + 35,
        NerveCaveLastOut = NerveSpecies + 36, NerveCaveSpit = NerveSpecies + 37, NerveCaveSlam = NerveSpecies + 38, NerveCaveDive = NerveSpecies + 39,
        NerveCaveSeeds = NerveSpecies + 40, NerveCavePit = NerveSpecies + 41, NerveCaveGulp = NerveSpecies + 42, NerveCaveSpin = NerveSpecies + 43,
        NerveCaveCrash = NerveSpecies + 44, NerveCaveCages = NerveSpecies + 45, NerveCaveHang = NerveSpecies + 46;
    private static readonly string[] CaveNames = { "CaveHidden", "CaveRise", "CaveTakeOff", "CaveFly", "CaveHover", "CaveDrop", "CaveDazed", "CaveWake", "CaveAwake", "CaveSnap",
        "CaveSnapUp", "CaveRoar", "CaveChoke", "CaveSquash", "CaveSink", "CaveDigOut", "CaveLastOut", "CaveSpit", "CaveSlam", "CaveDive", "CaveSeeds",
        "CavePit", "CaveGulp", "CaveSpin", "CaveCrash", "CaveCages", "CaveHang" };
    protected override string NerveName(int n) => n >= NerveCaveHidden && n < NerveCaveHidden + CaveNames.Length ? CaveNames[n - NerveCaveHidden] : base.NerveName(n);
    protected override int DefaultNerve => NerveCaveHidden;
    protected override int IdleNerve => NerveCaveTakeOff;
    /// <summary>The hit's red flash (the base's damage fog): the pound on his head too, and his heaving himself out after the last.</summary>
    protected override bool DamageFlashNow => base.DamageFlashNow || _cur == NerveCaveSquash || _cur == NerveCaveLastOut;

    // ------------------------------------------------------------------------------------------------------------------ the readouts
    public int Rises { get; private set; }
    public int Hovers { get; private set; }
    public int Falls { get; private set; }
    public int Burials { get; private set; }
    public int Wakes { get; private set; }
    public int Snaps { get; private set; }
    public int SnapUps { get; private set; }
    /// <summary>The bites that caught Mario.</summary>
    public int Bites { get; private set; }
    public int Roars { get; private set; }
    public int Chokes { get; private set; }
    public int HeadPounds { get; private set; }
    public int Sinks { get; private set; }
    public int DigOuts { get; private set; }
    /// <summary>The times Mario was thrown clear of him, unhurt, as he came up out of the sand.</summary>
    public int ClearThrows { get; private set; }
    public bool IsGone { get; private set; }
    public int FlyHitsNow => _flyHits;
    public int FlyHitsTotal { get; private set; }
    /// <summary>The drops that met his head while he was stuck, and those of the roar under way that went into his mouth.</summary>
    public int HeadDrops { get; private set; }
    public int ChokeDropsNow => _chokeDrops;
    /// <summary>His feet over the cave's floor, metres (under 0 = under the sand).</summary>
    public float HeightNow => GlobalPosition.Y - _floorY;
    public bool BuriedNow => _buried;
    /// <summary>What is left of the opening (0 = he is not dazed).</summary>
    public float DazedLeftSeconds => _cur == NerveCaveDazed ? MathF.Max(0f, (_dazedTicks - _time) / (float)SmsUnits.TicksPerSecond) : 0f;
    public float AwakeForSeconds => _awakeTicks / (float)SmsUnits.TicksPerSecond;
    public float MoundNow => _moundNow;
    /// <summary>The body of his buried head (a seed leaves his mouth inside it and is not stopped by it).</summary>
    public Rid HeadBlockRid => _headBlock != null ? _headBlock.GetRid() : new Rid();
    /// <summary>The ball at his buried head is solid to Mario now.</summary>
    public bool HeadBlocks => _headBlock != null && (_headBlock.CollisionLayer & 1u) != 0;
    /// <summary>On the sand: the middle of the cap (the pound's spot), where the bite forward shuts, the middle of his head awake.</summary>
    public Vector3 CapSpotNow => CapSpot;
    public Vector3 BiteSpotNow => BiteSpot;
    public Vector3 HeadSpotNow => HeadSpot;
    /// <summary>Where the bite forward under way (or the last one) lands: fixed as it begins.</summary>
    public Vector3 SnapSpotNow => _snapAt;
    /// <summary>350. The round: 1, 2 or 3. 356: a round is HitsPerRound hits (two: round 1 with six or five hit points left, 2 with four or
    /// three, 3 with two or one).</summary>
    public int RoundNow => 4 - Math.Clamp((_hp + _hitsPerRound - 1) / _hitsPerRound, 1, 3);
    /// <summary>356, for the drives: the hits the whole fight takes.</summary>
    public int HitsInAll => 3 * _hitsPerRound;
    /// <summary>350, the goop balls: his volleys; the balls spat; how each ended -- on the sand, blocked by stone, on Mario in the air, lost; those
    /// that hurt Mario; the puddles left; where the last one ended, how, and where it was aimed; where a ball leaves him now.</summary>
    public int Spits { get; private set; }
    public int BallsLaunched { get; private set; }
    public int BallsLanded { get; private set; }
    public int BallsBlocked { get; private set; }
    public int BallsOnMario { get; private set; }
    public int BallsLost { get; private set; }
    public int BallsHurt { get; private set; }
    public int Puddles { get; private set; }
    public Vector3 LastBallSpot { get; private set; }
    public string LastBallEnding { get; private set; } = "";
    public Vector3 LastBallTarget { get; private set; }
    public Vector3 MouthSpotNow => MouthSpot();
    /// <summary>350, the goop on the cave's floor: how much there is (the layers' painted texels), and whether there is some at a point.</summary>
    public int GoopDegree => SmsPollutionMap.PollutionDegree();
    public bool GoopAt(Vector3 p) => SmsPollutionMap.IsPolluted(p);
    /// <summary>350, the body slam: his slams; where it is at (0 climbing, 1 over Mario, 2 hanging, 3 dropping, 4 on the sand; -1 = none); those
    /// that landed on Mario; his shadow on the sand; the wave -- its radius now (0 = none), its middle, the times it hit Mario and the times
    /// it passed under him.</summary>
    public int Slams { get; private set; }
    public int SlamPhaseNow => _cur == NerveCaveSlam ? _slamPhase : -1;
    public int SlamHits { get; private set; }
    public bool ShadowOn => _shadow != null && IsInstanceValid(_shadow);
    public Vector3 ShadowSpotNow => ShadowOn ? _shadow.GlobalPosition : Vector3.Zero;
    public float RingRadiusNow => _ringOn ? RingFromRadius + _ringSpeed * (_tickCount - _ringTick0) / SmsUnits.TicksPerSecond : 0f;
    public Vector3 RingSpotNow => _ringAt;
    public int RingHits { get; private set; }
    public int RingsCleared { get; private set; }
    /// <summary>351, the dive: his dives; where it is at (358: 0 calling up his blocks, 1 hopping up them, 2 the leap, turning over, 3
    /// hanging head down and going in, 4 under the sand on his way, 5 throwing the rocks up; -1 = none); whether the one under way (or
    /// the last) was the FRONT FLIP (the spread) and not the sailor dive (the one rock); whether he is under the sand on his way.
    /// 358: the blocks he has called up in all, those standing now, those burst under his push; the hops he has made; how far he is
    /// turned head over heels now (degrees); where the top of block <c>i</c> of this dive is.
    /// The rocks: those thrown; how each ended -- on the ground, broken against something upright, on Mario, rolled out; those that hurt
    /// Mario; where the last ended, how, and where it was sent.</summary>
    public int Dives { get; private set; }
    public int DivePhaseNow => _cur == NerveCaveDive ? _divePhase : -1;
    public bool DiveFlipNow => _diveFlip;
    public bool TunnellingNow => _tunnel;
    public int BlocksCalled { get; private set; }
    public int BlocksNow { get { int n = 0; foreach (Node3D b in _blocks) if (b != null && IsInstanceValid(b)) n++; return n; } }
    public int BlocksBurst { get; private set; }
    public int DiveHops { get; private set; }
    public float DivePitchNow => _divePitch;
    public Vector3 BlockTop(int i) => _rowFoot + _diveDir * (DiveBlockStep * i) + Vector3.Up * (DiveBlockRise * i);
    /// <summary>363, for the drives: the way he goes along his row; the middle of its top; whether the game's camera is asked to show
    /// him up there now, and the top it is asked to keep in the picture (over the row's middle, as high as his head goes in the
    /// leap); how many of the rocks thrown were those he spits everywhere; and where the first rock of the dive under way (or the
    /// last) was sent -- the middle mark, where Mario was.</summary>
    public Vector3 DiveWayNow => _diveDir;
    public Vector3 DiveRowNow => RowMiddle;
    public bool DiveShownNow => DiveCameraShows && DiveUpThere;
    public Vector3 DiveTopNow => RowMiddle + Vector3.Up * (StandsTall + 0.5f * DiveLeapHeight);
    /// <summary>He is diving and still up in the air of it: from his calling up his blocks until he is all but in the sand.</summary>
    private bool DiveUpThere => _cur == NerveCaveDive && (_divePhase < 3 || (_divePhase == 3 && HeightNow > 4f));
    public int RocksWide { get; private set; }
    public Vector3 SpreadSpotNow => _spreadAt;
    public int RocksThrown { get; private set; }
    public int RocksLanded { get; private set; }
    public int RocksBroken { get; private set; }
    public int RocksOnMario { get; private set; }
    public int RocksSpent { get; private set; }
    public int RocksHurt { get; private set; }
    public Vector3 LastRockSpot { get; private set; }
    public string LastRockEnding { get; private set; } = "";
    public Vector3 LastRockTarget { get; private set; }
    /// <summary>351, the seeds: the times he spat them; the seeds thrown, those that went into the sand and those that burst on something
    /// else; his piranhas in the cave now, those planted in all and those cleared away (hit, their spot clean); where the last seed landed;
    /// the i-th piranha's node (null = none), for a drive.</summary>
    public int SeedSpits { get; private set; }
    public int SeedsThrown { get; private set; }
    public int SeedsLanded { get; private set; }
    public int SeedsLost { get; private set; }
    public int PiranhasNow => _piranhas.Count;
    public int PiranhasPlanted { get; private set; }
    public int PiranhasCleared { get; private set; }
    public Vector3 LastSeedSpot { get; private set; }
    public Node3D PiranhaAt(int i) => i >= 0 && i < _piranhas.Count ? _piranhas[i] : null;
    /// <summary>352, the pit: the times he opened it, and the times it ran its time out with nobody taken; where it is at (0 opening, 1
    /// pulling, 2 dying away; -1 = none); how far out its rim is now (0 = none) and its middle on the sand; whether the sand is carrying
    /// Mario now, and how far it has carried him in all. The gulp: the times he took Mario in his mouth; whether he has hold of him now.</summary>
    public int Pits { get; private set; }
    public int PitsRunOut { get; private set; }
    public int PitPhaseNow => _cur == NerveCavePit ? _pitPhase : -1;
    public float PitRadiusNow => _pitGrow > 0f ? PitRadius * (0.15f + 0.85f * _pitGrow) : 0f;
    public Vector3 PitSpotNow => PitSpot;
    public bool PitPullingNow { get; private set; }
    public float PitPulledMetres { get; private set; }
    public int Gulps { get; private set; }
    public bool MarioHeldNow => _holding;
    /// <summary>352, the spin: his spins; where it is at (0 winding up, 1 spinning, 2 running down, 3 Mario swept up to his mouth; -1 =
    /// none); the way he is going; the times his leaves caught Mario, the times he met something upright (and where), and the times he
    /// ran down untouched. (A pound on his navel is the base's HipDrops.)</summary>
    public int Spins { get; private set; }
    public int SpinPhaseNow => _cur == NerveCaveSpin ? _spinPhase : -1;
    public Vector3 SpinWayNow => _spinDir;
    public int SpinCatches { get; private set; }
    public int SpinCrashes { get; private set; }
    public Vector3 LastCrashSpot { get; private set; }
    public int SpinsRunOut { get; private set; }
    /// <summary>357, the look of the spin, for the drives: his turns a second now and the turns he has made in this spin; how far he is
    /// coiled back and how far he leans (degrees); how much there is of the wind's streaks, and of his leaves' smear and his blur
    /// (0..1); and whether the whirl is drawn.</summary>
    public float SpinRateNow => _cur == NerveCaveSpin ? _spinRate / 360f : 0f;
    public float SpinTurnsNow => _spinTurns;
    public float SpinCoilNow => _spinCoil;
    public float SpinLeanNow => _spinLean.Length();
    public float SpinWhirlNow => _whirlWind;
    public float SpinSmearNow => _whirlSmear;
    public bool SpinWhirlShown => _spinWhirl != null && IsInstanceValid(_spinWhirl) && _spinWhirl.Visible;
    /// <summary>353, the cages: the times he has hauled them up; where the attack is at (0 coming down, 1 hauling them up, 2 standing with
    /// them, 3 winding up a sweep, 4 sweeping, 5 gathering himself, 6 lifting one for the smash, 7 the cage coming down, 8 the cage fast in
    /// the sand, 9 letting them go; -1 = none); which cage he is using (0 his right, 1 his left; -1 = none); how many he still has (not
    /// burst). His sweeps; those the vine caught Mario in, those the cage caught him in, those something upright cut short. His smashes
    /// and those that came down on Mario. The cages that stuck, those burst open, those the sand took back; the prisoners out of their
    /// cages and those down on the ledge; the times FLUDD spoke of a stuck cage.</summary>
    public int CageAttacks { get; private set; }
    public int CagePhaseNow => _cur == NerveCaveCages ? _cagePhase : -1;
    public int CageNow => _cur == NerveCaveCages ? _cageNow : -1;
    public int CagesLeft
    {
        get
        {
            if (!_cagesMade) return Math.Clamp(Cages, 1, 2);
            int n = 0;
            foreach (SmsPeteyCage c in _cages) if (c != null && IsInstanceValid(c) && c.Now != SmsPeteyCage.State.Broken) n++;
            return n;
        }
    }
    public int CageSweeps { get; private set; }
    public int CageVineHits { get; private set; }
    public int CageHits { get; private set; }
    public int CageSweepsCut { get; private set; }
    public int CageSmashes { get; private set; }
    public int CageSmashHits { get; private set; }
    public int CagesStuck { get; private set; }
    public int CagesBurst { get; private set; }
    public int CagesTakenBack { get; private set; }
    public int PrisonersFreed { get; private set; }
    public int PrisonersSettled { get; private set; }
    public int CageHintsSaid { get; private set; }
    /// <summary>The i-th cage (0 his right, 1 his left): what it is at ("" = none: never made, or burst and gone), its middle, how high
    /// its top is over the sand, whether Mario can stand on it, and the prisoner shut in it (null = none, or out). The i-th freed
    /// prisoner's node (null = none). The sweep's mark on the sand: there or not, its middle, the way he faced, and the slice it marks
    /// (degrees from that, + = to his left) -- from where the cage starts to where it will stop -- and where the cage is in it now.
    /// Where the smash is aimed, and whether its mark has stopped following Mario. Where Mario is (for a cage).</summary>
    public string CageStateOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Now.ToString() : "";
    public Vector3 CageSpotOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Centre : Vector3.Zero;
    public float CageTopOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Top.Y - _floorY : 0f;
    public bool CageSolidOf(int i) => CageAt(i) is SmsPeteyCage c && c.Solid;
    public Node3D CagePrisonerOf(int i) => CageAt(i) is SmsPeteyCage c && !c.PrisonerFreed && c.Prisoner != null && IsInstanceValid(c.Prisoner) ? c.Prisoner : null;
    public Node3D FreedPrisoner(int i) => i >= 0 && i < _freed.Count && IsInstanceValid(_freed[i]) ? _freed[i] : null;
    public bool SweepMarkOn => _sweepMark != null && IsInstanceValid(_sweepMark) && _sweepMark.Visible;
    public Vector3 SweepSpotNow => _sweepSpot;
    public float SweepYawNow => _sweepYaw;
    public float SweepFromNow => _sweepFrom;
    public float SweepStopNow => _sweepStop;
    public float SweepAtNow => _sweepWas;
    public Vector3 SmashSpotNow => _smashAt;
    public bool SmashLockedNow => _smashLocked;
    public Vector3 MarioSpotNow => _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : GlobalPosition;
    private SmsPeteyCage CageAt(int i) => i >= 0 && i < _cages.Length && _cages[i] != null && IsInstanceValid(_cages[i]) ? _cages[i] : null;
    /// <summary>The times FLUDD said his two boxes, and the box that is up now ("" = none).</summary>
    public int HeadHintsSaid { get; private set; }
    /// <summary>355, for the drives: how many times FLUDD has said the dive's line (HintWornOut) and the spin's (HintSpin).</summary>
    public int BreathHintsSaid { get; private set; }
    public int SpinHintsSaid { get; private set; }
    /// <summary>362, for the drives: his hanging head. How many times he has spat its block up; where it is at (0 he is spitting, 1
    /// the block on its way up, 2 the head coming out under it, 3 swinging, 4 pulled back up into the block; -1 none); the block's
    /// middle, the spot on the sand under it, and the head's middle; how far its tongue is from straight down (degrees, + and - to
    /// the two sides); the line it swings along (a direction on the sand); how far along that line, each way from the spot under
    /// the block, a Mario who stands on the sand is caught (the dark patch's half length); its tongue's length; whether the patch
    /// is on the sand; the passes this one has made, and all of them; the times one has hurt Mario; how many have ended (burst);
    /// the times FLUDD has said its line; and the thing itself (null = none).</summary>
    public int Hangs { get; private set; }
    public int HangPhaseNow => HangUp ? (int)_hang.Now + 1 : _cur == NerveCaveHang && !_hangSpat ? 0 : -1;
    public Vector3 HangBlockNow => HangUp ? _hang.BlockSpot : Vector3.Zero;
    public Vector3 HangFootNow => HangUp ? _hang.Foot : Vector3.Zero;
    public Vector3 HangHeadNow => HangUp ? _hang.HeadSpot : Vector3.Zero;
    public float HangAngleNow => HangUp ? _hang.AngleDeg : 0f;
    public Vector3 HangWayNow => HangUp ? _hang.Way : Vector3.Zero;
    public float HangLaneHalfNow => HangUp ? _hang.LaneHalf : 0f;
    public float HangCordNow => HangUp ? _hang.CordMetres : 0f;
    public bool HangMarkOn => HangUp && _hang.MarkOn;
    public int HangPassesNow => HangUp ? _hang.Passes : 0;
    public int HangPasses { get; private set; }
    public int HangHits { get; private set; }
    public int HangsEnded { get; private set; }
    public int HangHintsSaid { get; private set; }
    public Node3D HangNode => HangUp ? _hang : null;
    private bool HangUp => _hang != null && IsInstanceValid(_hang) && _hang.Now != SmsPeteyHangHead.Phase.Gone;
    public string HintBoxNow => _boxUp ? _boxText : "";
    public bool MusicStarted => _musicStarted;
    public Vector3 FlyGoalNow => _flyGoal;

    private enum BlockKind { None, Cap, Head, Gape }
    private SmsPeteyCaveIntro _intro;
    private AnimatableBody3D _bodyNode, _headNode; private uint _bodyLayer;
    private SmsPeteyCaveFlyHit _flyHit; private MeshInstance3D _mound; private StaticBody3D _headBlock; private SphereShape3D _headBall;
    private BlockKind _block, _blockOn;
    private float _floorY, _riseFrom, _dropV, _moundNow, _dazedFor, _lastOutFrom;
    private int _hiddenTicks, _flyHits, _flyHitTimer, _dropPhase, _dropT, _dazedTicks, _awakeTicks, _roarFrom, _snapFrom, _chokeDrops, _missedBurials;
    private bool _buried, _splashed, _musicStarted, _bit, _headPoundCounted, _roarFirst;
    private int _missedSpins;                               // 355: the spins that have ended without his meeting anything since FLUDD's line for them was last said
    private Vector3 _flyGoal, _flyFrom, _snapAt;
    private readonly Queue<string> _boxes = new(); private bool _boxUp; private string _boxText = ""; private float _boxLeft;
    // 350: the attacks from the air
    private Skeleton3D _caveSkel; private int _jawUpBone = -1, _jawLowBone = -1;
    private int _airAttacks, _ballsLeft, _slamPhase, _slamT, _ringTick0;
    private bool _spat, _goopLooked, _solidPending, _ringOn, _ringDone;
    private Texture2D _goopSkin; private Color _goopDark = SmsCaveSandFx.Goop, _goopPale = SmsCaveSandFx.GoopPale;
    private MeshInstance3D _shadow; private Vector3 _ringAt; private float _ringSpeed;
    // 351: the dive, its rocks, the seeds
    private const string DefaultPiranha = "res://assets/Sms/Enemy/StayPakkun/StayPakkun.tscn";
    /// <summary>Seconds a piranha of his lies under a clean spot before it is cleared away.</summary>
    private const float PiranhaClearSeconds = 2.0f;
    /// <summary>358, the blocks and the leap. The game's own wooden block (the secret levels' cube: 200 of the game's units to a side,
    /// its middle its origin). How far over his feet the point is that the leap turns him about (his middle); how high his feet
    /// are, head down, when his head meets the sand; how much of the leap the sailor dive goes up stiff before he tips; seconds a
    /// block takes to swell to its size; a block's wood, dark and pale, as it is seen, for its splinters. 363: how far from the
    /// cave's middle the middle of his row may be, the least room the cave must have the way the player looks for the row to
    /// go there, and how far from the cave's middle he may come down off it (metres: the sand ends at 36); metres a second he
    /// sinks back, out of breath, after he has spat his rocks; how high over the sand
    /// ground still counts as ground for a rock he spits everywhere (the ledge's top is 1.92 m up; a stone's top is not ground);
    /// and, for the camera that shows him up there, how tall he stands (his feet to the top of his petals) and how wide a post
    /// he is to an eye that is drawing back (his belly, his leaves at his sides).</summary>
    private const string BlockModel = "res://models/Sms/Map/woodblockcube/woodblockcube.glb";
    private const float BlockModelUnits = 200f, DivePivot = 5f, DiveHeadUnder = 0.8f, SailorStiff = 0.4f, BlockSwellSeconds = 0.12f,
        DiveRowRoom = 30f, DiveRowNearest = 20f, DiveLandMost = 33f, SpewSinkSpeed = 5f, LedgeAtMost = 2.2f, StandsTall = 11f, DiveCameraPost = 4.5f;
    private static readonly Color WoodDark = new(0.36f, 0.22f, 0.1f), WoodPale = new(0.74f, 0.54f, 0.3f);
    private int _rosterRound, _divePhase, _diveT, _diveCount, _rocksLeft, _rockT, _rocksOfDive, _seedsLeft, _seedsOfSpit;
    private int _blockUp, _hop;                                 // 358: the blocks called up in this dive so far; the block he is hopping onto
    private bool _diveFlip, _tunnel, _dropJoin, _seededThisWake;
    private float _dazedNext, _divePitch, _leapFromH, _spreadTurn;
    private float _hopFlight, _hopArc, _flipSeconds, _flipAge;  // 363: seconds his flight to the next block takes, and how high it arcs; his flips' time to the sand, and how far in it he is
    private Vector3 _diveDir = new(0f, 0f, 1f), _rowFoot, _hopFrom, _hopTo, _spreadAt;
    private readonly List<Node3D> _blocks = new();
    private static PackedScene _blockScene;
    private readonly List<SmsStayPakkun> _piranhas = new(); private readonly List<float> _piranhaIdle = new();
    // 352: the pit, the gulp, the spin
    /// <summary>MEASURED on the gape clip at 7.2 m (buried349.gd, B349_MEASURE=1): his head is thrown back, and the inside of his open mouth
    /// runs from 0.8 m ahead of where he stands to 4.4 m behind it -- its middle on the sand is PitBack BEHIND him. The ball the hose meets
    /// while he gapes: its middle that much farther back and that high, and its radius.
    /// The spin: metres a second he comes down onto the sand; the bck frame of the game's tornado clip the wind-up is held at (his leaves
    /// wrapped round him: its first second); seconds a caught Mario takes from the sand up to his mouth. The crash: the bck frame of the
    /// game's down clip it begins at (he is reeling already) and the frame he hits the sand on his back (the game's own tick 336); metres
    /// a second he is thrown back off what he met.</summary>
    private const float PitBack = 1.6f, GapeBallBack = 0.6f, GapeBallY = 1.2f, GapeBallRadius = 3.0f;
    private const float SpinLandSpeed = 4f, SpinWindToFrame = 30f, SpinScoopSeconds = 0.32f, CrashFromFrame = 120f, CrashDownFrame = 168f, CrashBackSpeed = 7f;
    /// <summary>357, the look of the spin: seconds he takes to reach his full turning once he lets go (it was 0.5) and to come out of
    /// his coil; how much of the wind's streaks has gathered by the end of the tell; how many times a second his rocking goes round;
    /// degrees a second his lean leaves him once the spin is over.</summary>
    private const float SpinUpSeconds = 0.35f, SpinUncoilSeconds = 0.14f, SpinGatherMost = 0.45f, SpinWobbleTurns = 0.85f, SpinLeanOffDegPerSecond = 120f;
    private int _pitPhase, _pitT, _gulpState, _spinPhase, _spinT, _spinHalfTurns;
    private bool _pitThisWake, _holding, _crashed;
    private float _pitGrow, _chokeFrom, _gulpFrom, _spinRate, _spinTurned;
    private float _spinTurns, _spinCoil, _spinGather, _spinWobble, _whirlWind, _whirlSmear;   // 357
    private Vector3 _spinDir = new(0f, 0f, 1f), _scoopFrom, _crashAt, _spinLean;
    private Node3D _whirl, _spinDust, _spinWhirl;
    private Vector3 PitSpot => FloorSpot - Fwd * PitBack;
    // 353: the cages
    private const string DefaultPrisoner = "res://assets/Sms/Npc/Pianta.tscn";
    /// <summary>A cage in his leaf: metres of vine between the leaf's tip and its knot as it hangs; how high off the sand it runs in a
    /// sweep; half the width of the dark band it runs in (it lies along the vine: half its height, and a little); how near his middle
    /// the vine begins to trip (under that Mario is against his legs); metres a second he comes down to the sand; how high over him a
    /// cage goes for the smash; how far from the cave's middle a freed prisoner lands on the ledge; seconds he takes to let them go;
    /// how far out of a hanging cage Mario is kept; how hard a sweep throws him (the game's units a tick, as the bite's throw); the most
    /// a smash's mark is from the cave's middle (the cage comes down on the sand, clear of the ledge).</summary>
    private const float CageHangVine = 0.6f, CageSkim = 0.2f, CageBandHalf = SmsPeteyCage.Height * 0.5f + 0.3f, CageInner = 2.2f, CageLandSpeed = 4f, CageOverhead = 13.5f,
        CagePerchRadius = 39.5f, CageLetGoSeconds = 0.8f, CageKeepOff = 0.45f, CageThrowSpeed = 36f, CageSmashMostOut = 33f;
    private readonly SmsPeteyCage[] _cages = new SmsPeteyCage[2];
    private readonly Vector3[] _cageAt = new Vector3[2], _cageFrom = new Vector3[2], _cageUpFrom = new Vector3[2];
    private readonly bool[] _cageUp = new bool[2];
    private readonly GpuParticles3D[] _cageTrail = new GpuParticles3D[2];
    private readonly Node3D[] _cageRider = new Node3D[2];
    private PackedScene _prisonerDefault;
    private readonly List<Vector3> _perches = new();
    private readonly List<Node3D> _freed = new();
    private readonly List<int> _cageSteps = new();
    private bool _cagesMade, _cageDown, _crashChips = true, _sweepHit, _sweepCut, _cagePoundCounted, _smashLocked;
    private int _cagePhase, _cageT, _cageStep, _cageNow = -1, _missedCages, _tipBoneR = -1, _tipBoneL = -1;
    private float _crashDownSeconds = 7f, _sweepFrom, _sweepTo, _sweepStop, _sweepWas, _sweepYaw, _markStrength, _tugWas;
    private Vector3 _smashAt, _sweepSpot, _cutAt;
    private MeshInstance3D _sweepMark, _smashBlot;
    // 362: his hanging head -- the block with the head under it (the level's child: it runs itself), and whether he has spat it yet
    private SmsPeteyHangHead _hang;
    private bool _hangSpat, _hangOpen;

    protected override void Init()
    {
        AddCaveClips();                                         // before the base's own Init and the clip check: the bck table is the game's 30 and these ten
        base.Init();
        RelaunchTicks = -1;                                     // beaten, he is gone for good (a relaunch would start the fight over)
        SpitsWater = false;                                     // (352: the game's navel pound makes him spit out the water he swallowed; in the cave he swallows none)
        _floorY = GlobalPosition.Y;
        _intro = IntroPath != null && !IntroPath.IsEmpty ? GetNodeOrNull<SmsPeteyCaveIntro>(IntroPath) : null;
        _bodyNode = GetNodeOrNull<AnimatableBody3D>("BodyCol"); _headNode = GetNodeOrNull<AnimatableBody3D>("HeadPart");
        _bodyLayer = _bodyNode != null ? _bodyNode.CollisionLayer : 0u;
        if (_model != null) foreach (Node n in _model.FindChildren("*", "Skeleton3D", true, false)) { _caveSkel = n as Skeleton3D; break; }
        if (_caveSkel != null) { _jawUpBone = _caveSkel.FindBone("jnt_uwaago2"); _jawLowBone = _caveSkel.FindBone("jnt_sitaago2"); }
        // 353: the tips of his two leaves, which his cages hang from; and who is shut in them, loaded now (the cages are made in play)
        if (_caveSkel != null) { _tipBoneR = _caveSkel.FindBone("jnt_Rhand8"); _tipBoneL = _caveSkel.FindBone("jnt_Lhand8"); }
        if (CagePrisoner == null && ResourceLoader.Exists(DefaultPrisoner)) _prisonerDefault = GD.Load<PackedScene>(DefaultPrisoner);
        // the body the hose's drops meet while he hovers: his legs to his chest (the game: the body's own 80 x 300 u hit actor and the head's)
        _flyHit = new SmsPeteyCaveFlyHit { Name = "FlyHit", Boss = this, SyncToPhysics = false, CollisionLayer = 0, CollisionMask = 0, TopLevel = true };
        _flyHit.AddChild(new CollisionShape3D { Name = "Shape", Shape = new CylinderShape3D { Radius = 2.4f, Height = 8.8f } });
        AddChild(_flyHit);
        // the sand heaped round his neck while he is stuck
        _mound = new MeshInstance3D { Name = "SandMound", TopLevel = true, Visible = false, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Mesh = new SphereMesh { Radius = 1f, Height = 1f, IsHemisphere = true, RadialSegments = 40, Rings = 10 } };
        // (the cave's sand in one plain colour: the floor's own shader reads the floor mesh's vertex colours and its relief, and on this
        // heap it came out a grey lens)
        _mound.MaterialOverride = new StandardMaterial3D { AlbedoColor = SmsCaveSandFx.Sand, Roughness = 1f, MetallicSpecular = 0.05f, EmissionEnabled = true, Emission = SmsCaveSandFx.Sand * 0.18f };
        AddChild(_mound);
        // his head in the sand, to Mario and to the hose: a ball he cannot run through and can stand on -- the cap while Petey is dazed, the whole
        // head while he is awake (HeadBlockTick). FLUDD's drops meet it (it is on the hose's own layer too) and it hands them to HeadSprayed
        _headBall = new SphereShape3D { Radius = HeadBallRadius };
        _headBlock = new SmsPeteyCaveHeadBlock { Name = "BuriedHeadBlock", Boss = this, TopLevel = true, CollisionLayer = 0, CollisionMask = 0 };
        _headBlock.AddChild(new CollisionShape3D { Name = "Shape", Shape = _headBall });
        AddChild(_headBlock);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {CaveBuildMarker}; the floor at y {_floorY:F2}; the intro {(_intro != null ? _intro.Name.ToString() : "none")}; the bck table {BckNames.Length} clips");
    }

    /// <summary>His clips in the sand: the library joins his player as "cave", and its ten clips the bck table after the game's (their frame counts
    /// from their own lengths, 60 to the second; their loops as the file has them).</summary>
    private void AddCaveClips()
    {
        string[] names = base.BckNames; int[] frames = base.BckFrames; bool[] loops = base.BckLoops;
        int n = names.Length;
        if (n != BckCave) GD.PushError($"[SMS petey cave] {GetPath()}: the game's bck table has {n} clips, not {BckCave} -- the BckCave* indices are off");
        var lib = ResourceLoader.Exists(ClipLibrary) ? GD.Load<AnimationLibrary>(ClipLibrary) : null;
        if (lib == null) GD.PushError($"[SMS petey cave] {GetPath()}: {ClipLibrary} is missing (tools/cave/gen_petey_buried_clips.gd writes it) -- he has no clips in the sand");
        else if (_anim != null && !_anim.HasAnimationLibrary(ClipLibraryName)) _anim.AddAnimationLibrary(ClipLibraryName, lib);
        _names = new string[n + CaveClips.Length]; _frames = new int[n + CaveClips.Length]; _loops = new bool[n + CaveClips.Length];
        Array.Copy(names, _names, n); Array.Copy(frames, _frames, n); Array.Copy(loops, _loops, n);
        for (int i = 0; i < CaveClips.Length; i++)
        {
            var clip = lib != null && lib.HasAnimation(CaveClips[i]) ? lib.GetAnimation(CaveClips[i]) : null;
            if (lib != null && clip == null) GD.PushError($"[SMS petey cave] {GetPath()}: {ClipLibrary} has no clip '{CaveClips[i]}'");
            _names[n + i] = ClipLibraryName + "/" + CaveClips[i];
            _frames[n + i] = clip != null ? Mathf.Max(1, Mathf.RoundToInt(clip.Length * 60f)) : 60;
            _loops[n + i] = clip != null && clip.LoopMode != Animation.LoopModeEnum.None;
        }
    }
    /// <summary>The current clip's length in seconds (a buried clip runs at its own rate: 60 bck frames to the second).</summary>
    private float ClipSeconds => BckEndFrame / 60f;

    protected override void Reset()
    {
        base.Reset();
        _hp = 3 * _hitsPerRound; _hitsSet = true;               // 356: six hits (the base's reset has just given him the game's three)
        HideUnder();                                            // never a frame of him standing where he was placed
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (!Engine.IsEditorHint()) HintTick((float)delta);
    }

    public override void _ExitTree()
    {
        CloseHintBoxes();                                       // a box of his that is up holds until he closes it
        DropShadow();                                           // (his shadow on the sand is the level's child, not his)
        ReleaseMario();                                         // (352: a Mario he has in his mouth is never left hidden and held)
        if (_whirl != null && IsInstanceValid(_whirl)) _whirl.QueueFree();
        BlocksOff();                                            // (358: his blocks are the level's children too)
        if (_hang != null && IsInstanceValid(_hang)) _hang.QueueFree();   // (362: and his hanging head, with its block)
        // 353: his cages are the level's children: one that is whole goes with him (a burst one stays until its prisoner is down)
        CageMarksOff();
        foreach (SmsPeteyCage c in _cages) if (c != null && IsInstanceValid(c) && c.Now != SmsPeteyCage.State.Broken) c.QueueFree();
        base._ExitTree();
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (Engine.IsEditorHint() || _dead) return;
        if (_flyHit != null)
        {
            // from just over the sand to his chest: the hose's plain stream runs low (it lands 5 to 10 m off), and water that goes in under
            // his hanging roots is water on him
            _flyHit.GlobalPosition = new Vector3(GlobalPosition.X, _floorY + 0.2f + 4.4f, GlobalPosition.Z);
            _flyHit.CollisionLayer = Weak == WeakPoint.Fly ? SmsHiddenCoin.HideLayer : 0u;
        }
        MoundTick((float)delta);
        HeadBlockTick();
        PiranhaTick((float)delta);
        PitTick((float)delta);
        CageTick();
    }

    /// <summary>The hover's count runs down when the water has stopped.</summary>
    protected override void MoveObjectPre()
    {
        base.MoveObjectPre();
        if (_flyHitTimer > 0) _flyHitTimer--;
        else if (_flyHits > 0 && (_tickCount & 3) == 0) _flyHits--;
        RingTick();
        // 357: nothing of the spin's look outlives the spin, however it ended: the whirl goes at once, his lean in a moment
        if (_cur != NerveCaveSpin)
        {
            _whirlWind = 0f; _whirlSmear = 0f; _spinCoil = 0f;
            if (_spinLean != Vector3.Zero) _spinLean = _spinLean.MoveToward(Vector3.Zero, SpinLeanOffDegPerSecond / SmsUnits.TicksPerSecond);
        }
        // 358: and nothing of the dive's -- he is upright, and no block of his is left standing
        if (_cur != NerveCaveDive)
        {
            _divePitch = 0f;
            if (_blocks.Count > 0) BlocksOff();
        }
        // 362: and his hanging head does not outlive its turn -- knocked out of the air, he has it pulled back up into its block
        if (_cur != NerveCaveHang && HangUp) HangOff();
        // flat on the sand after a slam his body is solid to Mario -- once Mario is clear of it (never switched on round him)
        if (_solidPending && _mario != null && Flat(_mario.GlobalPosition - FloorSpot).Length() > SlamRadius + 0.8f) { SolidBody(true); _solidPending = false; }
    }

    // ------------------------------------------------------------------------------------------------------------------ the water on him
    /// <summary>A drop on him while he hovers (his body, his head or the FlyHit body): counted; FlyHitsToFall of them knock him out of the air
    /// (the game's gotFlyingDamage: the spine reset to the fall, MSD_SE_BS_BSPAKU_FALL).</summary>
    public bool FlySprayed(Vector3 hitPosMetres)
    {
        if (_dead || Weak != WeakPoint.Fly) return false;
        _flyHits++; FlyHitsTotal++;
        _flyHitTimer = (int)(FlyHitHoldSeconds * SmsUnits.TicksPerSecond);
        if (WaterHitMarks && FlyHitsTotal % 3 == 0) SmsWaterHitMarks.Emit(this, hitPosMetres);
        if (_flyHits >= FlyHitsToFall)
        {
            Weak = WeakPoint.None; _flyHits = 0; Falls++;
            _stack.Clear(); SetNext(NerveCaveDrop);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: KNOCKED OUT OF THE AIR at {GlobalPosition} ({FlyHitsTotal} drops on him so far)");
        }
        return true;
    }
    /// <summary>A drop on his head in the sand (the head ball hands it on): spent, whatever he is doing. While he ROARS with his mouth wide and Mario
    /// is in front of him it has gone down his throat: ChokeDrops of them in one roar and he chokes.</summary>
    private bool BuriedSprayed(Vector3 hitPosMetres)
    {
        if (_dead) return false;
        HeadDrops++;
        // (352: his PIT's open mouth takes the water as his roar's does -- the same count, the same rule)
        if ((_cur != NerveCaveRoar && _cur != NerveCavePit) || Weak != WeakPoint.Mouth || _mario == null) return true;
        Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
        if (MathF.Abs(AngleDiff(YawOf(toMario), _yaw)) > RoarMouthAngle) return true;
        _chokeDrops++;
        if (WaterHitMarks && _chokeDrops % 3 == 0) SmsWaterHitMarks.Emit(this, hitPosMetres);
        if (_chokeDrops >= ChokeDrops)
        {
            Weak = WeakPoint.None; Chokes++;
            _stack.Clear(); SetNext(NerveCaveChoke);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: CHOKES on the water ({_chokeDrops} drops in his {(_prev == NerveCavePit ? "gaping" : "roaring")} mouth)");
        }
        return true;
    }
    public override bool HeadSprayed(Vector3 hitPosMetres) => Weak == WeakPoint.Fly ? FlySprayed(hitPosMetres) : _buried ? BuriedSprayed(hitPosMetres) : base.HeadSprayed(hitPosMetres);
    public override bool SmsSprayedByWater(Vector3 hitPos) => Weak == WeakPoint.Fly && FlySprayed(hitPos);

    // ------------------------------------------------------------------------------------------------------------------ the pound on his head
    /// <summary>The base's check is the navel's (the game's), for when it is open. The cave's: Mario's ground pound LANDED on the cap while Petey is
    /// dazed -- on the head ball, or on the sand inside it when the ball was not solid yet -- once per pound. (Landed, not falling: his pound's own
    /// dust, shake and sound come first, and it is from the landing that he is bounced.)</summary>
    protected override void HitCheckMario()
    {
        base.HitCheckMario();
        if (_mario == null || _dead) return;
        if (_mario.stateOfMario != Mario.MarioState.groundPoundLanding) { _headPoundCounted = false; _cagePoundCounted = false; return; }
        CagePoundCheck();                                       // (353: a cage that stands in the sand, pounded on its top, bursts)
        if (_headPoundCounted || _cur != NerveCaveDazed) return;
        Vector3 m = _mario.GlobalPosition, cap = CapSpot;
        float h = m.Y - _floorY;
        if (h < -0.5f || h > CapTop + 0.8f || new Vector2(m.X - cap.X, m.Z - cap.Z).Length() > CapReach) return;
        _headPoundCounted = true;
        _hp = Math.Max(0, _hp - 1); HeadPounds++; _missedBurials = 0;
        _mario.StompBounce();                                   // off the cap, as off anything he stomps (trampleExec's bounce)
        _stack.Clear(); SetNext(NerveCaveSquash);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: A POUND ON HIS HEAD -- hp {_hp}");
    }

    // ------------------------------------------------------------------------------------------------------------------ the spine
    protected override bool ExecuteNerve(int n)
    {
        switch (n)
        {
            case NerveCaveHidden:                                // under the sand until Mario has landed (and after a pound); the sand stirs; then up
            {
                if (_time == 0) { HideUnder(); _hiddenTicks = 0; }
                bool introBusy = _intro != null && IsInstanceValid(_intro) && _intro.State != SmsPeteyCaveIntro.Phase.Landed && _intro.State != SmsPeteyCaveIntro.Phase.Off;
                if (introBusy || _mario == null) { _hiddenTicks = 0; return false; }
                _hiddenTicks++;
                int wait = (int)(RiseDelaySeconds * SmsUnits.TicksPerSecond);
                if (wait > 60 && (_hiddenTicks == wait / 3 || _hiddenTicks == 2 * wait / 3))
                {
                    if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.5f, 26, false);
                    Shake(ShakeTumble); RumblePad(0);
                }
                if (_hiddenTicks < wait) return false;
                _riseFrom = -RiseDepth;
                PushAfterCurrent(NerveCaveRise);
                return true;
            }

            case NerveCaveRise: return RiseTick(false);          // up out of the sand (the entrance; after a pound; a dig-out)
            case NerveCaveTakeOff: return RiseTick(true);        // off the sand he stands on (the base's hand-over): the game's TakeOff

            case NerveCaveFly:                                   // to a spot near Mario (the game's Fly, without its graph)
            {
                if (_time == 0) { ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; PickFlyGoal(); }
                Vector3 to = _flyGoal - GlobalPosition; to.Y = 0f;
                float dist = to.Length();
                float step = FlySpeedMetres / SmsUnits.TicksPerSecond;
                float total = MathF.Max(0.01f, new Vector2(_flyGoal.X - _flyFrom.X, _flyGoal.Z - _flyFrom.Z).Length());
                float done = Mathf.Clamp(1f - dist / total, 0f, 1f);
                float wantH = HoverHeight + (FlyHeight - HoverHeight) * MathF.Sin(MathF.PI * done);
                float climb = Mathf.Clamp(wantH - HeightNow, -0.05f, 0.05f);          // 6 m a second at the most
                if (dist > 0.05f) Turn(YawOf(to), 1.5f);
                if (dist <= step || _time > 20 * SmsUnits.TicksPerSecond)
                {
                    _lin = new Vector3(dist <= step ? to.X : 0f, climb, dist <= step ? to.Z : 0f) * U;
                    PushAfterCurrent(NerveCaveHover);
                    return true;
                }
                _lin = new Vector3(to.X / dist * step, climb, to.Z / dist * step) * U;
                return false;
            }

            case NerveCaveHover:                                 // the game's Hover: WEAK_POINT_FLY, the hover timer -- and from here he attacks (350)
            {
                if (_time == 0) { ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.Fly; Hovers++; }
                TurnToMario(1f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (AirAttacks && _mario != null)
                {
                    if (_time < (int)(AttackAfterNow * SmsUnits.TicksPerSecond)) return false;
                    PushAfterCurrent(NextAirAttack());
                    return true;
                }
                if (_time >= (int)(HoverSeconds * SmsUnits.TicksPerSecond)) { Weak = WeakPoint.None; PushAfterCurrent(NerveCaveFly); return true; }
                return false;
            }

            case NerveCaveSpit:                                  // GOOP BALLS: the game's fly_pollut clip, its spit done several times over. FLUDD can still knock him down
            {
                if (_time == 0)
                {
                    SetBck(BckFlyPollut);
                    if (_anim != null) _anim.SpeedScale *= Haste;
                    OffBinder(); Weak = WeakPoint.Fly; Spits++;
                    _ballsLeft = RoundNow >= 3 ? GoopBallsLast : GoopBalls; _spat = false;
                }
                TurnToMario(1.2f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                float f = BckFrame();
                if (!_spat && f >= SpitFrame) { _spat = true; _ballsLeft--; LaunchBall(); }
                else if (_spat && _ballsLeft > 0 && f >= SpitAgainFrom) { SeekBck(SpitAgainTo); _spat = false; }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveFly);
                return true;
            }

            case NerveCaveSlam:                                  // THE BODY SLAM: up, his shadow over Mario, he hangs, drops flat on the sand, and a wave of it runs out
            {
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Slams++;
                    _slamPhase = 0; _slamT = 0; _dropV = 0f;
                    DropShadow();
                    _shadow = SmsCaveSandFx.Blot(FxParent, 0.3f);
                }
                float tps = SmsUnits.TicksPerSecond;
                switch (_slamPhase)
                {
                    case 0:                                                           // climbing, and after Mario already
                    case 1:                                                           // up there: over Mario for SlamAimSeconds
                    {
                        Vector3 to = InRoom(_mario != null ? _mario.GlobalPosition : GlobalPosition) - FloorSpot; to.Y = 0f;
                        float d = to.Length(), chase = SlamChaseSpeed * Haste / tps;
                        Vector3 step = d > chase ? to / d * chase : to;
                        if (d > 0.5f) Turn(YawOf(to), 2f); else TurnToMario(2f);
                        _lin = new Vector3(step.X, Mathf.Clamp(SlamHeight - HeightNow, -0.02f, SlamClimbSpeed / tps), step.Z) * U;
                        if (_slamPhase == 0) { if (HeightNow >= SlamHeight - 0.05f) { _slamPhase = 1; _slamT = 0; } }
                        else if (++_slamT >= (int)(SlamAimSeconds / Haste * tps)) { _slamPhase = 2; _slamT = 0; SetBck(BckFallStart); }
                        break;
                    }
                    case 2:                                                           // he hangs where he is, curling up: the tell (his shadow stops)
                        if (++_slamT >= (int)(SlamHangSeconds / Haste * tps)) { _slamPhase = 3; _dropV = 0f; }
                        break;
                    case 3:                                                           // the drop
                    {
                        if (IsBck(BckFallStart) && BckEnded()) SetBck(BckFallLoop);
                        _dropV -= SlamGravity / tps;
                        float h = HeightNow + _dropV / tps;
                        if (h > 0f) { SetHeight(h); break; }
                        SetHeight(0f);
                        _slamPhase = 4; _slamT = 0;
                        SlamLanded();
                        break;
                    }
                    default:                                                          // flat on the sand (the game's fall_end), then up (its getup) and off
                        if (IsBck(BckFallEnd) && BckEnded()) { SetBck(BckGetUp); if (_anim != null) _anim.SpeedScale *= SlamGetUpRate; Shake(ShakeGetUp); RumblePad(0); }
                        else if (IsBck(BckGetUp) && BckEnded()) { PushAfterCurrent(NerveCaveTakeOff); return true; }
                        break;
                }
                ShadowTick();
                return false;
            }

            case NerveCaveDive:                                  // 351, THE DIVE: into the sand, under it at Mario, the rocks thrown up, and up again out of breath
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Dives++;
                    _diveFlip = DiveKinds == DiveKind.FlipOnly || (DiveKinds == DiveKind.Both && _diveCount % 2 == 0);
                    _diveCount++;
                    _divePhase = 0; _diveT = 0; _dropV = 0f; _splashed = false; _tunnel = false; _rocksOfDive = 0;
                    _divePitch = 0f; _blockUp = 0; _hop = 0; _flipAge = 0f;
                    BlocksOff();                                                      // (none of an earlier dive's is left standing)
                    PlaceRow();                                                       // (363: his row of blocks, high in the arena, where the player is looking)
                    PlaySe(DiveSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: DIVES ({(_diveFlip ? "FRONT FLIPS: he will spit rocks everywhere" : "a SAILOR DIVE: one rock, aimed")}) from {GlobalPosition}; his row of blocks {DiveBlockHeight:F1} m up, {Flat(RowMiddle - MarioSpotNow).Length():F1} m from Mario, along {_diveDir} (round {RoundNow})");
                }
                // 363: his row, and he on it, are over the top of the game's picture: its camera looks up at the top of his leap and
                // draws back to keep Mario in the picture too, from the moment he calls his blocks until he is all but in the sand
                // (he himself is the post it does not back into, should he hover behind it)
                if (DiveShownNow && _mario != null && IsInstanceValid(_mario))
                    _mario.SmsCamera?.SmsLookUpAt(DiveTopNow, DiveCameraBack, GlobalPosition, DiveCameraPost, StandsTall);
                switch (_divePhase)
                {
                    case 0:                                                           // 358, THE BLOCKS: he calls them up one after another -- 363: a row, high in the arena
                    {
                        Turn(YawOf(Flat(RowMiddle - GlobalPosition)), 4f);
                        int every = Math.Max(1, (int)(DiveBlockEverySeconds / Haste * tps));
                        if (_blockUp < DiveBlocks && _diveT % every == 0) BlockUp(_blockUp++);
                        if (++_diveT < every * DiveBlocks + (int)(0.2f * tps)) break;
                        _divePhase = 1; _diveT = 0; _hop = 0;
                        HopTo(0);
                        break;
                    }
                    case 1:                                                           // UP TO THE ROW AND ALONG IT: onto each block in turn, the one he leaves bursting under his push
                    {
                        // a hop is its flight and then a moment on the block, sunk into his stem. 363: the first is his FLIGHT UP to the
                        // row from where he hovered -- longer, on his wings, eased at both ends
                        bool up = _hop == 0;
                        int flightT = Math.Max(1, (int)(_hopFlight / Haste * tps)), hopT = flightT + Math.Max(2, (int)(0.38f * DiveHopSeconds / Haste * tps));
                        Turn(YawOf(up && _diveT < flightT ? Flat(_hopTo - _hopFrom) : _diveDir), 6f);
                        _diveT++;
                        if (_diveT <= flightT)
                        {
                            float k = (float)_diveT / flightT, was = (float)(_diveT - 1) / flightT;
                            float e = up ? k * k * (3f - 2f * k) : k, eWas = up ? was * was * (3f - 2f * was) : was;
                            _lin = Flat(_hopTo - _hopFrom) * (e - eWas) * U;
                            SetHeight(Mathf.Lerp(_hopFrom.Y, _hopTo.Y, e) + _hopArc * 4f * k * (1f - k) - _floorY);   // (an arc over the straight way)
                            if (_diveT < flightT) break;
                            // down on it: the block shudders under him
                            SetBck(BckCaveHop); Hasten(); DiveHops++;
                            Shake(ShakeTumble); RumblePad(0); PlaySe(RockBreakSe, -9f, 1.9f);
                            break;
                        }
                        if (_diveT < hopT) break;
                        // off it: the block he leaves bursts under his push -- on to the next, or, from the top one, the leap
                        if (_hop + 1 < Math.Min(DiveBlocks, _blocks.Count)) { BlockBurst(_hop); HopTo(_hop + 1); _diveT = 0; break; }
                        _divePhase = 2; _diveT = -(int)(0.5f * hopT); _leapFromH = HeightNow;   // (on the top block he gathers himself half a hop longer)
                        break;
                    }
                    case 2:                                                           // THE LEAP, and the tell: front flips curled up, or tipped over once stiff as a pole
                    {
                        if (_diveT < 0) { _diveT++; break; }
                        if (_diveT == 0)
                        {
                            BlockBurst(_hop);
                            SetBckBlend(_diveFlip ? BckCaveTuck : BckCaveSailor, 0.1f);
                            PlaySe(SpinSe, -2f, _diveFlip ? 1.25f : 0.85f);
                            // 363: the flips are ONE turning from the block to the sand: how long he is in the air -- up, and down again
                            // under his own weight until his head meets the sand
                            _flipAge = 0f;
                            _flipSeconds = DiveLeapSeconds / Haste + MathF.Sqrt(2f * MathF.Max(0.5f, _leapFromH + DiveLeapHeight - DiveHeadUnder) / SlamGravity);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: LEAPS off his last block ({(_diveFlip ? $"{DiveFlips} front flips and a half, {_flipSeconds:F2} s to the sand" : "the sailor dive")}) from {GlobalPosition}");
                        }
                        float leapTicks = MathF.Max(1f, DiveLeapSeconds / Haste * tps);
                        float k = Mathf.Clamp(++_diveT / leapTicks, 0f, 1f);
                        SetHeight(_leapFromH + DiveLeapHeight * (1f - (1f - k) * (1f - k)));      // up fast, slowing to the top
                        _lin = _diveDir * (DiveLeapMetres / leapTicks) * U;
                        // the flips turn from the moment he leaves the block; the sailor dive goes up stiff and only then tips over
                        if (_diveFlip) FlipTurn();
                        else
                        {
                            float t = Mathf.Clamp((k - SailorStiff) / (1f - SailorStiff), 0f, 1f);
                            _divePitch = 180f * t * t * (3f - 2f * t);
                        }
                        if (k < 1f) break;
                        _divePhase = 3; _diveT = 0; _dropV = 0f;
                        break;
                    }
                    case 3:                                                           // DOWN: the sailor dive hangs head down a moment and drops; the flips go on turning, into the sand
                    {
                        if (_diveFlip) FlipTurn();
                        else if (++_diveT <= (int)(DiveHangSeconds / Haste * tps)) break;
                        _dropV -= SlamGravity / tps;
                        float h = HeightNow + _dropV / tps;
                        if (h < 0.6f) CollisionMask = 0;                              // through the floor
                        if (!_splashed && h < DiveHeadUnder)
                        {
                            _splashed = true;
                            SandBurst(_diveFlip ? 1.9f : 1.3f, _diveFlip ? 150 : 90); Shake(ShakeLand); RumblePad(2); PlaySe(PlungeSe);
                        }
                        if (h <= -RiseDepth) { h = -RiseDepth; _divePhase = 4; _diveT = 0; _tunnel = true; _divePitch = 0f; SetBck(BckFallLoop); }
                        SetHeight(h);
                        break;
                    }
                    case 4:                                                           // under the sand, at Mario: the heap of sand over him runs across the floor
                    {
                        _diveT++;
                        // his goal: TunnelStopShort from Mario (after a sailor dive AimedStopShort), on the side he is on -- after him if he
                        // runs, and BACK from him if he is nearer than that (a rock that comes up at Mario's feet is no rock to dodge)
                        Vector3 m = _mario != null ? _mario.GlobalPosition : GlobalPosition;
                        Vector3 side = Flat(FloorSpot - m);
                        side = side.LengthSquared() > 0.04f ? side.Normalized() : -Fwd;
                        Vector3 to = InRoom(m + side * (_diveFlip ? TunnelStopShort : AimedStopShort)) - FloorSpot; to.Y = 0f;
                        float step = TunnelSpeed * Haste / tps;
                        bool there = to.Length() <= MathF.Max(step, 0.25f);
                        if (!there) { _lin = to.Normalized() * MathF.Min(step, to.Length()) * U; Turn(YawOf(to), 3f); }
                        if (_diveT % 30 == 0) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.45f, 22, false); RumblePad(0); }
                        bool least = _diveT >= (int)(TunnelLeastSeconds / Haste * tps);
                        if ((there && least) || _diveT >= (int)(TunnelMostSeconds * tps))
                        {
                            _divePhase = 5; _diveT = 0;
                            if (_diveFlip)
                            {
                                // 363: after his flips HE COMES UP TO HIS CHIN, his head thrown back, and spits his rocks out everywhere
                                // (the cut from the game's fall to his own clip is made under the sand)
                                _rocksLeft = RoundNow >= 3 ? DiveRocksLast + DiveRocksWideLast : DiveRocks + DiveRocksWide;
                                _rockT = (int)(0.12f * tps);
                                _tunnel = false;
                                SetBck(BckCaveSpew); SetBuried(true); _block = BlockKind.Head;
                                SandBurst(1.4f, 110); Shake(ShakeGetUp); RumblePad(2); PlaySe(DiveSe, -2f, 1.15f);
                            }
                            else
                            {
                                // the one, after the sailor dive: the sand heaves over him first -- the cue to jump by
                                _rocksLeft = 1;
                                _rockT = (int)(AimedRockHeaveSeconds * tps);
                                SandBurst(0.9f, 60); RumblePad(1); PlaySe(DiveSe, -4f, 1.3f);
                            }
                        }
                        break;
                    }
                    case 5:                                                           // THE ROCKS: spat out of his mouth, everywhere (the flips); or the one, up out of the sand over him
                    {
                        TurnToMario(4f);
                        if (_diveFlip)
                        {
                            // up out of the sand to his chin, and then his rocks, one after another
                            float up = MathF.Min(HeightNow + SurfaceSpeed / tps, -AwakeDepth);
                            SetHeight(up);
                            if (up < -AwakeDepth) break;
                            if (_rocksLeft > 0)
                            {
                                if (_rockT-- > 0) break;
                                _rockT = Math.Max(1, (int)(RockSpreadEverySeconds / Haste * tps));
                                _rocksLeft--;
                                ThrowRock();
                                break;
                            }
                            if (++_diveT < (int)(0.35f * tps)) break;
                            // OUT OF BREATH: he sags, and sinks back until only the top of his head shows
                            _divePhase = 6; _diveT = 0; _block = BlockKind.None;
                            SetBckBlend(BckCaveDazed, 0.25f);
                            break;
                        }
                        if (_rocksLeft > 0)
                        {
                            if (_rockT % 14 == 7 && SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.5f, 26, false);   // (the heave)
                            if (_rockT-- > 0) break;
                            _rocksLeft--;
                            ThrowRock();
                            break;
                        }
                        if (++_diveT < (int)(0.7f * tps)) break;
                        // OUT OF BREATH: he comes up where he is, stuck and dazed (the knock-down's own coming up)
                        _tunnel = false; _dropJoin = true; _dazedNext = DiveBreathSeconds;
                        PushAfterCurrent(NerveCaveDrop);
                        return true;
                    }
                    default:                                                          // 363, after the flips' rocks: he sinks to where he lies dazed, and that burial begins
                    {
                        float down = MathF.Max(HeightNow - SpewSinkSpeed / tps, -DeepDepth);
                        SetHeight(down);
                        if (down > -DeepDepth) break;
                        _dazedNext = DiveBreathSeconds;
                        BeginBurial();
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveSeeds:                                 // 351, THE SEEDS: awake in the sand he tips his head back and spits them out over it
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSpit, 0.12f); Weak = WeakPoint.None; SeedSpits++; _seededThisWake = true; _seedTurn = Rand() * Mathf.Tau;
                    _seedsLeft = Math.Min(Math.Min(SeedsPerSpit, CaveClipMarks.SpitCount), Math.Max(0, MaxPiranhas - _piranhas.Count));
                    _seedsOfSpit = 0;
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS SEEDS ({_seedsLeft}; his piranhas in the cave {_piranhas.Count} of {MaxPiranhas})");
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick * 0.5f);
                float t = _time / (float)SmsUnits.TicksPerSecond;
                if (_seedsLeft > 0 && t >= CaveClipMarks.SpitFirst + CaveClipMarks.SpitEvery * _seedsOfSpit) { _seedsLeft--; SpitSeed(_seedsOfSpit++); }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCavePit:                                   // 352, THE PIT: his mouth laid open on the sand, the sand running in to it -- and Mario with it
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBckBlend(BckCaveGape, 0.3f); Weak = WeakPoint.None; Pits++; _pitThisWake = true;
                    _pitPhase = 0; _pitT = 0; _chokeDrops = 0; _block = BlockKind.Gape;
                    _roarFrom = _awakeTicks; _roarFirst = false;                      // (it is this wake's first roar: the next comes RoarEverySeconds after it began)
                    if (_whirl == null || !IsInstanceValid(_whirl)) _whirl = SmsCaveSandFx.Whirl(FxParent);
                    PlaySe(PitSe, 0f, 0.8f);
                    Shake(ShakeTumble); RumblePad(1);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: OPENS HIS PIT at {PitSpot} (the sand will run in from {PitRadius:F1} m; round {RoundNow})");
                }
                _awakeTicks++; _pitT++;
                TurnToMario(AwakeTurnDegPerTick * 0.6f);
                // he sinks as it opens until his lower jaw is under the sand, and comes up again as it dies away (PitTick runs _pitGrow)
                SetHeight(-Mathf.Lerp(AwakeDepth, PitDepth, _pitGrow * _pitGrow * (3f - 2f * _pitGrow)));
                switch (_pitPhase)
                {
                    case 0:                                                           // it opens: the whirl spreads from his mouth, and the pull with it
                        Weak = _pitGrow > 0.35f ? WeakPoint.Mouth : WeakPoint.None;
                        if (_pitGrow >= 1f) { _pitPhase = 1; _pitT = 0; }
                        break;
                    case 1:                                                           // it pulls
                        Weak = WeakPoint.Mouth;
                        if (_pitT % (int)(1.1f * tps) == 0) { Shake(ShakeTumble); RumblePad(0); }
                        if (_pitT >= (int)(PitSeconds * tps))
                        {
                            _pitPhase = 2; _pitT = 0; Weak = WeakPoint.None; PitsRunOut++;
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS PIT RUNS OUT (nobody taken in {PitSeconds:F1} s)");
                        }
                        break;
                    default:                                                          // it dies away, and he is up to his chin again
                        if (_pitGrow > 0f) return false;
                        PushAfterCurrent(NerveCaveAwake);
                        return true;
                }
                // Mario at his mouth: taken
                if (_pitGrow > 0.5f && MarioAtMouth()) { PushAfterCurrent(NerveCaveGulp); return true; }
                return false;
            }

            case NerveCaveGulp:                                  // 352, THE GULP: his jaws shut over Mario, he chews, and he spits him out (the pit's end, and the spin's)
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBckBlend(BckCaveGulp, 0.06f); Weak = WeakPoint.None; Gulps++;
                    _gulpFrom = HeightNow; _gulpState = 0; _block = BlockKind.None;
                    HoldMario();                                                      // his from here: Mario's controls held, and nothing else can hurt him
                    PlaySe(GulpSe); Shake(ShakeLand); RumblePad(1);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: GULPS Mario at {(_mario != null ? _mario.GlobalPosition : Vector3.Zero)} ({(_buried ? "out of his pit" : "at the end of his spin")})");
                }
                float t = _time / (float)tps;
                if (_buried)
                {
                    // out of the pit he comes up to his chin again as his head comes level
                    _awakeTicks++;
                    float k = Mathf.Clamp((t - 0.05f) / 0.5f, 0f, 1f);
                    SetHeight(Mathf.Lerp(_gulpFrom, -AwakeDepth, k * k * (3f - 2f * k)));
                }
                else SetHeight(0f);
                Vector3 inMouth = MouthSpot() - Fwd * 1.6f;                           // (MouthSpot is a metre ahead of his lips: this is behind his teeth)
                if (_gulpState == 0)
                {
                    // in, as the jaws shut
                    if (_mario != null && _holding) _mario.SmsCarryTo(_mario.GlobalPosition.Lerp(inMouth, 0.25f));
                    if (t >= CaveClipMarks.GulpShut) { _gulpState = 1; if (_mario != null && _holding) _mario.Visible = false; }
                }
                else if (_gulpState == 1)
                {
                    if (_mario != null && _holding) _mario.SmsCarryTo(inMouth);
                    // (the clip's three chews)
                    if (_time == (int)(0.55f * tps) || _time == (int)(0.85f * tps) || _time == (int)(1.15f * tps)) { PlaySe(ChewSe); Shake(ShakeTumble); RumblePad(0); }
                    if (t >= CaveClipMarks.GulpSpit) { _gulpState = 2; SpitMarioOut(); }
                }
                if (!BckEnded()) return false;
                ReleaseMario();                                                       // (the spit let him go already: never left held)
                if (_buried) { _snapFrom = _tickCount; PushAfterCurrent(NerveCaveAwake); }
                else PushAfterCurrent(NerveCaveTakeOff);
                return true;
            }

            case NerveCaveSpin:                                  // 352, THE LEAF SPIN: down onto the sand winding himself up, then across it at Mario like a top
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBck(BckTornado); OffBinder(); Weak = WeakPoint.None; Spins++;
                    // 355: FLUDD says how to meet it as he begins to come down for his first spin, and again when spins have gone by unused
                    if (ShowHints && !string.IsNullOrEmpty(HintSpin) && (SpinHintsSaid == 0 || (HintAgainAfterMisses > 0 && _missedSpins >= HintAgainAfterMisses)))
                    {
                        SpinHintsSaid++; _missedSpins = 0;
                        _boxes.Enqueue(HintSpin);
                    }
                    CollisionMask = 0;                                                // (down on the sand he is where the nerve puts him; what he meets there is looked for: SpinMeets)
                    _spinPhase = 0; _spinT = 0; _spinRate = 0f; _spinTurned = 0f; _spinDir = Fwd;
                    _spinTurns = 0f; _spinCoil = 0f; _spinGather = 0f; _spinLean = Vector3.Zero;
                    DropShadow();
                    _shadow = SmsCaveSandFx.Swirl(FxParent);                          // (357: the patch under him turns too)
                    if (_spinDust == null || !IsInstanceValid(_spinDust)) _spinDust = SmsCaveSandFx.SpinDust(this, SpinGrabRadius * 0.85f);
                    if (_spinWhirl == null || !IsInstanceValid(_spinWhirl)) _spinWhirl = SmsCaveSandFx.SpinWhirl(this);
                    PlaySe(SpinSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WINDS UP HIS SPIN at {GlobalPosition} (round {RoundNow})");
                }
                float fullRate = 360f * SpinTurnsPerSecond;                           // degrees a second
                switch (_spinPhase)
                {
                    case 0:                                                           // THE TELL: he comes down onto the sand winding himself up, his leaves wrapped round him
                    {
                        float wind = SpinWindSeconds / Haste * tps;
                        TurnToMario(2.5f);
                        SetHeight(Mathf.MoveToward(HeightNow, 0f, SpinLandSpeed / tps));
                        if (BckFrame() >= SpinWindToFrame) SetBckPaused(true);        // (the game's tornado clip, held where his leaves are wrapped round him)
                        float wound = Mathf.Clamp(_spinT / wind, 0f, 1f);
                        SpinShadow(0.45f + 0.4f * wound);
                        // 357: he coils back against the way he will turn (eased both ways), and the wind begins to gather round him
                        _spinCoil = SpinCoilDeg * wound * wound * (3f - 2f * wound);
                        _spinGather = SpinGatherMost * wound;
                        SpinLook(_spinGather, 0f);
                        if (++_spinT < (int)wind || HeightNow > 0.001f) break;
                        _spinPhase = 1; _spinT = 0;
                        SetBckBlend(BckCaveSpin, 0.18f);
                        Vector3 to = _mario != null ? Flat(_mario.GlobalPosition - GlobalPosition) : Fwd;
                        _spinDir = to.LengthSquared() > 0.25f ? to.Normalized() : Fwd;
                        SolidBody(false);
                        SmsCaveSandFx.SpinDustOn(_spinDust, true);
                        Shake(ShakeGetUp); RumblePad(1);
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPINS OFF from {FloorSpot} toward {_spinDir}");
                        break;
                    }
                    case 1:                                                           // he spins: over the sand at Mario, his way bending toward him only so fast
                    {
                        _spinT++;
                        _spinRate = Mathf.MoveToward(_spinRate, fullRate, fullRate / (SpinUpSeconds * tps));
                        _spinCoil = Mathf.MoveToward(_spinCoil, 0f, SpinCoilDeg / (SpinUncoilSeconds * tps));   // 357: he lets go, and whips round
                        SpinTurn();
                        SpinLook(Mathf.Max(_spinGather, _spinRate / fullRate), _spinRate / fullRate);
                        if (_mario != null)
                        {
                            Vector3 to = Flat(_mario.GlobalPosition - GlobalPosition);
                            if (to.LengthSquared() > 0.25f)
                            {
                                float have = YawOf(_spinDir), most = SpinTurnDegPerSecond / tps;
                                float y = Mathf.DegToRad(have + Mathf.Clamp(AngleDiff(YawOf(to), have), -most, most));
                                _spinDir = new Vector3(MathF.Sin(y), 0f, MathF.Cos(y));
                            }
                        }
                        float going = SpinSpeed * Haste * Mathf.Clamp(_spinT / (0.6f * tps), 0.25f, 1f);
                        _lin = _spinDir * (going / tps) * U;
                        SetHeight(0f);
                        SpinShadow(0.88f);
                        if (SpinCatchesMario())
                        {
                            // a leaf has him: swept up off the sand to the mouth as the spin runs down
                            _spinPhase = 3; _spinT = 0; SpinCatches++; _missedSpins++; _scoopFrom = _mario.GlobalPosition;
                            HoldMario();
                            SmsCaveSandFx.SpinDustOn(_spinDust, false);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS LEAVES CATCH Mario at {_scoopFrom} ({Flat(_scoopFrom - FloorSpot).Length():F1} m from his middle)");
                            break;
                        }
                        if (SpinMeets(out _crashAt)) { SpinCrash(); return true; }
                        if (_spinT >= (int)(SpinSeconds * tps))
                        {
                            _spinPhase = 2; _spinT = 0; SpinsRunOut++; _missedSpins++;
                            SmsCaveSandFx.SpinDustOn(_spinDust, false);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SPIN RUNS DOWN (nothing met in {SpinSeconds:F1} s)");
                        }
                        break;
                    }
                    case 2:                                                           // nothing stopped him: he runs down, and takes off
                    {
                        _spinRate = Mathf.MoveToward(_spinRate, 0f, fullRate / (1.1f * tps));
                        SpinTurn();
                        SpinLook(_spinRate / fullRate, _spinRate / fullRate);
                        _lin = _spinDir * (SpinSpeed * Haste * (_spinRate / fullRate) / tps) * U;
                        SetHeight(0f);
                        SpinShadow(0.88f * _spinRate / fullRate);
                        if (SpinMeets(out _crashAt)) { SpinCrash(); return true; }
                        if (_spinRate > 0f) break;
                        SpinEnd();
                        PushAfterCurrent(NerveCaveTakeOff);
                        return true;
                    }
                    default:                                                          // Mario on a leaf: up to the mouth
                    {
                        _spinT++;
                        _spinRate = Mathf.MoveToward(_spinRate, 0f, fullRate / (SpinScoopSeconds * tps));
                        SpinTurn();
                        SpinLook(_spinRate / fullRate, _spinRate / fullRate);
                        SetHeight(0f);
                        float k = Mathf.Clamp(_spinT / (SpinScoopSeconds * tps), 0f, 1f);
                        if (_mario != null && _holding) _mario.SmsCarryTo(_scoopFrom.Lerp(MouthSpot() - Fwd * 1.6f, k * k * (3f - 2f * k)));
                        SpinShadow(0.88f * (1f - k));
                        if (k < 1f) break;
                        SpinEnd();
                        PushAfterCurrent(NerveCaveGulp);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveCrash:                                 // 352: his spin met something upright -- thrown back off it he reels, and goes over onto his back
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    SetBck(BckDown); SeekBck(CrashFromFrame); OffBinder(); CollisionMask = 0; Weak = WeakPoint.None;
                    _crashed = false;
                    _yaw = YawOf(_spinDir);                                           // he faces what he met: he goes over AWAY from it, onto the open sand
                    TumbleTime = (int)(_crashDownSeconds * tps);                      // (the game's own knob: how long his navel is open)
                    PlaySe(CrashSe); Shake(ShakeLand); RumblePad(2);
                    // chips off what he struck (353: not when it is a cage that gave way under his hauling -- that has burst already)
                    if (SandFx && _crashChips) SmsCaveSandFx.Burst(FxParent, _crashAt, 0.9f, 60, SmsPeteyRock.StoneDark, SmsPeteyRock.StonePale, false, 2.2f);
                }
                // thrown back off it a few metres, dying away
                _lin = -_spinDir * (CrashBackSpeed * MathF.Max(0f, 1f - _time / (0.7f * tps)) / tps) * U;
                SetHeight(0f);
                if (!_crashed && BckFrame() >= CrashDownFrame)
                {
                    _crashed = true;                                                  // flat on his back
                    SandBurst(1.9f, 150); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
                    _solidPending = true;
                }
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveTumble);                                        // the game's own: on his back, his navel open -- its pound, its get-up, its hand-over
                return true;
            }

            case NerveCaveCages:                                 // 353, THE CAGES: down onto the sand, his cages hauled up out of it, swept low over it and smashed down on it
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.None; CageAttacks++;
                    CollisionMask = 0;                                                // (he stands where the nerve puts him; nothing of the map moves him)
                    EnsureCages();
                    _cagePhase = 0; _cageT = 0; _cageStep = 0; _cageNow = -1; _tugWas = 0f;
                    CageMarksOff();
                    // what he does with them: a sweep with each he has, then the smash with the first (a step under 0 is the smash, with cage ~step)
                    _cageSteps.Clear();
                    for (int i = 0; i < _cages.Length; i++) { _cageUp[i] = false; if (CageInPlay(i)) _cageSteps.Add(i); }
                    if (_cageSteps.Count > 0) _cageSteps.Add(~_cageSteps[0]);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: COMES DOWN FOR HIS CAGES at {GlobalPosition} ({CagesLeft} left; round {RoundNow})");
                }
                float ct = BckFrame() / 60f;                                          // seconds into his clip (it runs faster with the rounds, and the attack with it)
                switch (_cagePhase)
                {
                    case 0:                                                           // down onto the sand, facing Mario
                    {
                        TurnToMario(2.5f);
                        SetHeight(Mathf.MoveToward(HeightNow, 0f, CageLandSpeed / tps));
                        if (HeightNow > 0.001f) break;
                        if (_cageSteps.Count == 0) { PushAfterCurrent(NerveCaveTakeOff); return true; }   // (no cage left to haul up)
                        _cagePhase = 1; _cageT = 0;
                        SetBckBlend(BckCaveCageHaul, 0.15f); Hasten();
                        SolidBody(true);
                        PlaySe(CageHaulSe);
                        break;
                    }
                    case 1:                                                           // THE TELL: both leaves into the sand, and the cages hauled up out of it
                    {
                        if (_cageT == 0 && ct >= 0.3f)
                        {
                            _cageT = 1;                                               // his leaves are in: the sand stirs where each cage will come up
                            for (int i = 0; i < _cages.Length; i++) if (CageInPlay(i) && SandFx) SmsCaveSandFx.Sandy(FxParent, OnFloor(LeafTip(i)), 0.5f, 26, false);
                            Shake(ShakeTumble); RumblePad(0);
                        }
                        if (ct >= CaveClipMarks.HaulUp)
                            for (int i = 0; i < _cages.Length; i++)
                            {
                                if (!CageInPlay(i)) continue;
                                if (!_cageUp[i])
                                {
                                    _cageUp[i] = true;
                                    Vector3 tip = LeafTip(i);
                                    _cageAt[i] = new Vector3(tip.X, _floorY - SmsPeteyCage.Height * 0.5f - 0.5f, tip.Z);
                                    if (SandFx) SmsCaveSandFx.Sandy(FxParent, OnFloor(tip), 1.2f, 90, false);
                                    Shake(ShakeGetUp); RumblePad(1);
                                }
                                CageHang(i, 0.07f);
                            }
                        if (!BckEnded()) break;
                        CageStand();
                        break;
                    }
                    case 2:                                                           // he stands with them, turning to Mario, then does the next thing
                    {
                        TurnToMario(2f);
                        HangCages(-1);
                        if (++_cageT < (int)(CageHoldSeconds / Haste * tps)) break;
                        if (_cageStep >= _cageSteps.Count) { CageLetGo(); break; }
                        int step = _cageSteps[_cageStep++];
                        if (step >= 0) BeginSweep(step); else BeginSmash(~step);
                        break;
                    }
                    case 3:                                                           // THE TELL: he twists away and casts the cage out behind him; its sweep is marked on the sand
                    {
                        int i = _cageNow;
                        float u = Mathf.Clamp(ct / CaveClipMarks.Wind, 0f, 1f), e = u * u * (3f - 2f * u);
                        _markStrength = e; SweepMarkShow();
                        _cageAt[i] = _cageFrom[i].Lerp(SweepPoint(_sweepFrom), e) + Vector3.Up * (2.2f * MathF.Sin(MathF.PI * e));
                        CageAt(i)?.Carry(_cageAt[i], _cageUpFrom[i].Slerp(SweepUp(_sweepFrom), e));
                        CageAt(i)?.VineFrom(LeafTip(i), 0.3f * (1f - e));
                        HangCages(i);
                        if (ct < CaveClipMarks.Wind) break;
                        _cagePhase = 4; _sweepWas = _sweepFrom;
                        PlaySe(CageSwingSe); Shake(ShakeGetUp); RumblePad(1);
                        if (SandFx) SmsCaveSandFx.Sandy(FxParent, OnFloor(_cageAt[i]), 0.7f, 40, false);
                        CageTrail(i, true);
                        break;
                    }
                    case 4:                                                           // THE SWEEP: the cage runs round him along the sand, the vine low between it and him
                    {
                        int i = _cageNow;
                        float k = Mathf.Clamp((ct - CaveClipMarks.Wind) / CaveClipMarks.Sweep, 0f, 1f), e = k * k * (3f - 2f * k);
                        float want = _sweepFrom + (_sweepTo - _sweepFrom) * e;
                        float b = _sweepTo > _sweepFrom ? MathF.Min(want, _sweepStop) : MathF.Max(want, _sweepStop);
                        if (!_sweepCut && MathF.Abs(b - want) > 0.01f)
                        {
                            // something upright is in its way (the ledge's face, a trunk, a stone): it goes no farther
                            _sweepCut = true; CageSweepsCut++;
                            CageTrail(i, false);
                            PlaySe(CrashSe, -3f, 1.15f); Shake(ShakeLand); RumblePad(1);
                            if (SandFx) SmsCaveSandFx.Burst(FxParent, _cutAt, 0.7f, 44, SmsPeteyRock.StoneDark, SmsPeteyRock.StonePale, false, 2.2f);
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS CAGE MEETS STONE at {_cutAt}: the sweep stops {MathF.Abs(_sweepStop - _sweepFrom):F0} of {MathF.Abs(_sweepTo - _sweepFrom):F0} degrees round");
                        }
                        _cageAt[i] = SweepPoint(b);
                        if (_cageRider[i] != null && IsInstanceValid(_cageRider[i])) _cageRider[i].GlobalPosition = _cageAt[i];
                        CageAt(i)?.Carry(_cageAt[i], SweepUp(b));
                        CageAt(i)?.VineFrom(LeafTip(i), 0f);
                        HangCages(i);
                        SweepMarkShow();
                        SweepHitsMario(_sweepWas, b);
                        _sweepWas = b;
                        if (k < 1f) break;
                        _cagePhase = 5;
                        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
                        CageTrail(i, false);
                        break;
                    }
                    case 5:                                                           // he gathers himself: the cage is reeled in high over the sand to hang from his leaf again
                    {
                        int i = _cageNow;
                        float t0 = CaveClipMarks.Wind + CaveClipMarks.Sweep;
                        float v = Mathf.Clamp((ct - t0) / MathF.Max(0.1f, ClipSeconds - 0.25f - t0), 0f, 1f), e = v * v * (3f - 2f * v);
                        _markStrength = MathF.Max(0f, 1f - 4f * v); SweepMarkShow();
                        Vector3 tip = LeafTip(i);
                        _cageAt[i] = _cageFrom[i].Lerp(tip + Vector3.Down * (CageHangVine + SmsPeteyCage.Height * 0.5f), e) + Vector3.Up * (3.5f * MathF.Sin(MathF.PI * e));
                        CageAt(i)?.Carry(_cageAt[i], _cageUpFrom[i].Slerp(Vector3.Up, e));
                        CageAt(i)?.VineFrom(tip, 0.4f * MathF.Sin(MathF.PI * e));
                        HangCages(i);
                        if (!BckEnded()) break;
                        CageMarksOff();
                        CageStand();
                        break;
                    }
                    case 6:                                                           // THE TELL: he rears back and swings the cage up over him; where it will come down is marked
                    {
                        int i = _cageNow;
                        float all = CaveClipMarks.Lift + CaveClipMarks.Fall;
                        float u = Mathf.Clamp(ct / CaveClipMarks.Lift, 0f, 1f), e = u * u * (3f - 2f * u);
                        if (!_smashLocked)
                        {
                            // its mark follows Mario, and he turns with it, until CageSmashLockSeconds before it lands
                            _smashAt = SmashTarget();
                            Vector3 to = Flat(_smashAt - FloorSpot);
                            if (to.LengthSquared() > 0.25f) Turn(YawOf(to), 2f);
                            if (ct >= all - CageSmashLockSeconds * Haste) _smashLocked = true;
                        }
                        SmashBlotShow(ct / all);
                        Vector3 side = BearingFrom(_yaw, -90f * CageSide(i)), tip = LeafTip(i);
                        _cageAt[i] = _cageFrom[i].Lerp(FloorSpot + Vector3.Up * CageOverhead - Fwd * 1.5f + side * 2.8f, e) + side * (3f * MathF.Sin(MathF.PI * e));
                        Vector3 toTip = tip - _cageAt[i];
                        CageAt(i)?.Carry(_cageAt[i], _cageUpFrom[i].Slerp(toTip.LengthSquared() > 0.01f ? toTip.Normalized() : Vector3.Up, MathF.Min(1f, 2f * e)));
                        CageAt(i)?.VineFrom(tip, 0f);
                        HangCages(i);
                        if (ct < CaveClipMarks.Lift) break;
                        _cagePhase = 7; _smashLocked = true;
                        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
                        PlaySe(CageSwingSe, 0f, 0.8f);
                        break;
                    }
                    case 7:                                                           // THE SMASH: the cage comes down on its mark
                    {
                        int i = _cageNow;
                        float all = CaveClipMarks.Lift + CaveClipMarks.Fall;
                        float v = Mathf.Clamp((ct - CaveClipMarks.Lift) / CaveClipMarks.Fall, 0f, 1f);
                        SmashBlotShow((CaveClipMarks.Lift + CaveClipMarks.Fall * v) / all);
                        Vector3 rest = _smashAt + Vector3.Up * (SmsPeteyCage.Height * 0.5f - SmsPeteyCage.RestSink);
                        Vector3 p = _cageFrom[i].Lerp(rest, v);
                        p.Y = Mathf.Lerp(_cageFrom[i].Y, rest.Y, v * v);
                        _cageAt[i] = p;
                        CageAt(i)?.Carry(p, _cageUpFrom[i].Slerp(Vector3.Up, v * v));
                        CageAt(i)?.VineFrom(LeafTip(i), 0f);
                        HangCages(i);
                        if (v < 1f) break;
                        CageLanded(i);
                        break;
                    }
                    case 8:                                                           // THE OPENING: the cage is fast in the sand and he hauls at it -- a ground pound on it bursts it (CagePounded)
                    {
                        int i = _cageNow;
                        if (IsBck(BckCaveCageSmash + i) && BckEnded()) { SetBckBlend(BckCaveCageTug + i, 0.1f); _tugWas = 0f; }
                        else if (IsBck(BckCaveCageTug + i))
                        {
                            // each heave of his rocks it in the sand
                            if (_tugWas < 0.4f && ct >= 0.4f)
                            {
                                CageAt(i)?.Tug(0.045f);
                                if (SandFx && CageAt(i) is SmsPeteyCage c) SmsCaveSandFx.Sandy(FxParent, OnFloor(c.Foot), 0.45f, 22, false);
                                Shake(ShakeTumble); RumblePad(0);
                            }
                            _tugWas = ct;
                        }
                        CageAt(i)?.VineFrom(LeafTip(i), 0f);
                        HangCages(i);
                        if (++_cageT < (int)(CageStuckSeconds * tps)) break;
                        _missedCages++;
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE STUCK CAGE WAS NOT BURST in {CageStuckSeconds:F1} s: the sand takes his cages back");
                        CageLetGo();
                        break;
                    }
                    default:                                                          // he lets them go: the sand takes them, and he takes off
                    {
                        if (++_cageT < (int)(CageLetGoSeconds * tps)) break;
                        PushAfterCurrent(NerveCaveTakeOff);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveHang:                                  // 362, THE HANGING HEAD: he spits a block up high over Mario; a small piranha's head hangs from it by its tongue and swings
            {
                if (_time == 0)
                {
                    SetBck(BckFlyPollut); Hasten();
                    OffBinder(); Weak = WeakPoint.None; Hangs++;                      // (curled up to spit, the water does nothing to him)
                    _hangSpat = false; _hangOpen = false;
                    HangOff();                                                        // (none of an earlier one is left)
                    if (ShowHints && !string.IsNullOrEmpty(HintHang) && HangHintsSaid == 0) { HangHintsSaid++; _boxes.Enqueue(HintHang); }
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS HANGING HEAD: he curls up to spit its block (round {RoundNow})");
                }
                TurnToMario(1.2f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (!_hangSpat)
                {
                    if (BckFrame() < SpitFrame) return false;
                    _hangSpat = true;
                    SpitBlock();
                    return false;
                }
                if (IsBck(BckFlyPollut) && BckEnded()) ChangeBck(BckHovering);
                // while it SWINGS he hovers and watches, and FLUDD can knock him down -- from nothing: the water that was on him before
                // he spat counts for nothing, so the hose has to be kept on him while the head goes by (it is what is in the way)
                if (!_hangOpen && HangUp && _hang.Now == SmsPeteyHangHead.Phase.Swinging) { _hangOpen = true; _flyHits = 0; Weak = WeakPoint.Fly; }
                if (HangUp) return false;
                PushAfterCurrent(NerveCaveFly);
                return true;
            }

            case NerveCaveDrop:                                  // knocked out of the air: head first into the sand, then the top of his head comes up out of it
            {
                if (_time == 0)
                {
                    if (_dropJoin)                                                    // 351: after a dive he is under the sand already -- only the coming up
                    {
                        _dropJoin = false; OffBinder(); Weak = WeakPoint.None;
                        _dropPhase = 1; _dropT = UnderTicks - 1; _splashed = true; SetHeight(-RiseDepth);
                    }
                    else
                    {
                        SetBck(BckFallStart); OffBinder(); Weak = WeakPoint.None;
                        _dropV = DropKick; _dropPhase = 0; _dropT = 0; _splashed = false;
                        PlaySe(FallSe);
                    }
                }
                if (_dropPhase == 0)
                {
                    _dropV -= DropGravity / SmsUnits.TicksPerSecond;
                    float h = HeightNow + _dropV / SmsUnits.TicksPerSecond;
                    if (h < 0.6f) CollisionMask = 0;                                  // through the floor
                    if (!_splashed && h < -0.4f)                                      // his head (the lowest of him in the fall) is in the sand
                    {
                        _splashed = true;
                        SandBurst(1.7f, 130); Shake(ShakeLand); Shake(ShakeGetUp); RumblePad(2); PlaySe(PlungeSe);
                    }
                    if (h <= -RiseDepth) { h = -RiseDepth; _dropPhase = 1; _dropT = 0; }
                    SetHeight(h);
                    if (IsBck(BckFallStart) && BckEnded()) SetBck(BckFallLoop);
                    return false;
                }
                if (_dropPhase == 1)                                                  // under: a beat
                {
                    if (++_dropT < UnderTicks) return false;
                    SetBck(BckCaveDazed); SetHeight(-RiseDepth);                      // (the cut from the game's fall to his own clips is made under the sand)
                    _dropPhase = 2;
                    SandBurst(0.9f, 60);
                    SetBuried(true);                                                  // the heap begins to rise with him
                    return false;
                }
                float up = MathF.Min(HeightNow + SurfaceSpeed / SmsUnits.TicksPerSecond, -DeepDepth);
                SetHeight(up);
                if (up < -DeepDepth) return false;
                BeginBurial();
                return true;
            }

            case NerveCaveDazed:                                 // stuck and out cold, only the top of his head showing: the opening for the pound (HitCheckMario)
            {
                if (_time == 0)
                {
                    OffBinder(); CollisionMask = 0; SetHeight(-DeepDepth); SetBuried(true); Weak = WeakPoint.None;
                    if (!IsBck(BckCaveDazed)) SetBckBlend(BckCaveDazed, 0.2f);
                    _block = BlockKind.Cap;
                    _dazedTicks = (int)(_dazedFor * SmsUnits.TicksPerSecond);
                }
                if (_time % (3 * SmsUnits.TicksPerSecond) == 0) PlaySe(DazedSe);
                int left = _dazedTicks - _time;
                if (left == SmsUnits.TicksPerSecond && _anim != null) _anim.SpeedScale = 2.2f;   // the last second: he stirs
                if (left > 0) return false;
                PushAfterCurrent(NerveCaveWake);
                return true;
            }

            case NerveCaveWake:                                  // he comes to: up out of the sand to his chin, shaking it off
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveWake, 0.1f); Weak = WeakPoint.None; _block = BlockKind.None; Wakes++; _seededThisWake = false; _pitThisWake = false;
                    ThrowMarioClear(CapSpot, CapReach + 0.7f);                        // Mario on the cap goes flying, unhurt
                    PlaySe(WakeSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WAKES (not pounded in {_dazedFor:F1} s)");
                }
                float t = _time / (float)SmsUnits.TicksPerSecond;
                float k = 1f - Mathf.Clamp((t - CaveClipMarks.WakeUpFrom) / (CaveClipMarks.WakeUpTo - CaveClipMarks.WakeUpFrom), 0f, 1f);
                SetHeight(-Mathf.Lerp(DeepDepth, AwakeDepth, 1f - k * k * k));        // eased at its end only, as the clip's own shake is
                if (_time == (int)(CaveClipMarks.WakeUpFrom * SmsUnits.TicksPerSecond)) { SandBurst(1.3f, 100); Shake(ShakeGetUp); RumblePad(2); }
                TurnToMario(2f);
                if (!BckEnded()) return false;
                _snapFrom = _tickCount; _roarFrom = _awakeTicks; _roarFirst = true;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveAwake:                                 // awake and stuck to his chin: his head follows Mario; what he does there starts from here
            {
                if (_time == 0)
                {
                    OffBinder(); CollisionMask = 0; SetHeight(-AwakeDepth); SetBuried(true); Weak = WeakPoint.None;
                    SetBckBlend(BckCaveIdle, 0.18f);
                    _block = BlockKind.Head;
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick);
                if (_mario == null) return false;
                Vector3 m = _mario.GlobalPosition;
                float h = m.Y - _floorY;
                // (he does not snap at a Mario who is down: a bite would not catch him, and one thrown onto his head would be snapped at over and over)
                bool up = _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
                if (up && h >= SnapUpFromHeight && h < SnapUpSees && Flat(m - HeadSpot).Length() <= SnapUpRadius) { PushAfterCurrent(NerveCaveSnapUp); return true; }
                bool snapReady = _tickCount - _snapFrom >= (int)(SnapCooldownSeconds * SmsUnits.TicksPerSecond);
                if (up && snapReady && h < 3f && Flat(m - BiteSpot).Length() <= SnapTriggerRadius) { PushAfterCurrent(NerveCaveSnap); return true; }
                if (_awakeTicks >= (int)(AwakeSeconds * SmsUnits.TicksPerSecond)) { PushAfterCurrent(NerveCaveDigOut); return true; }
                // 351: his seeds, once each time he wakes (before his first roar), while there is room in the cave for another piranha
                if (!_seededThisWake && RoundNow >= SeedsFromRound && _piranhas.Count < MaxPiranhas && _awakeTicks >= (int)(SeedsAfterSeconds * SmsUnits.TicksPerSecond))
                { PushAfterCurrent(NerveCaveSeeds); return true; }
                if (_awakeTicks - _roarFrom >= (int)((_roarFirst ? RoarFirstSeconds : RoarEverySeconds) * SmsUnits.TicksPerSecond))
                {
                    // 352: once each time he wakes, where a roar would come, he opens his PIT instead (its open mouth chokes on water as the roar's does)
                    PushAfterCurrent(!_pitThisWake && RoundNow >= PitFromRound ? NerveCavePit : NerveCaveRoar);
                    return true;
                }
                return false;
            }

            case NerveCaveSnap:                                  // the bite forward: he rears back, throws his head onto the sand in front of him, and his jaws shut there
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSnap, 0.08f); Weak = WeakPoint.None; _bit = false; Snaps++;
                    _snapAt = BiteSpot;                                               // (he does not turn through the bite: where he aimed as it began is where it lands)
                    PlaySe(SnapSe);
                }
                _awakeTicks++;
                int shut = (int)(CaveClipMarks.SnapShut * SmsUnits.TicksPerSecond);
                if (_time == shut) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, _snapAt, 1.0f, 70); Shake(ShakeLand); RumblePad(1); }
                if (_time >= shut && _time <= shut + 14) Bite(_snapAt, BiteRadius, -1f, 3.2f);
                if (!BckEnded()) return false;
                _snapFrom = _tickCount;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveSnapUp:                                // the bite overhead: his head tipped back, his jaws shut over him -- at a pound from above, at anything up there
            {
                if (_time == 0) { SetBckBlend(BckCaveSnapUp, 0.06f); Weak = WeakPoint.None; _bit = false; SnapUps++; PlaySe(SnapSe); }
                _awakeTicks++;
                int shut = (int)(CaveClipMarks.SnapUpShut * SmsUnits.TicksPerSecond);
                if (_time == shut) { Shake(ShakeLand); RumblePad(1); }
                if (_time >= shut - 6 && _time <= shut + 14) Bite(HeadSpot, SnapUpRadius, SnapUpFromHeight - 0.8f, SnapUpReach);
                if (!BckEnded()) return false;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveRoar:                                  // the bellow: his mouth as wide as it goes -- FLUDD's water in it and he chokes (BuriedSprayed)
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveRoar, 0.15f); Roars++; _chokeDrops = 0;
                    _roarFrom = _awakeTicks; _roarFirst = false;
                    PlaySe(RoarSe);
                }
                _awakeTicks++;
                TurnToMario(AwakeTurnDegPerTick * 0.3f);                              // he all but holds still: the player lines the water up
                float t = _time / (float)SmsUnits.TicksPerSecond;
                Weak = t >= CaveClipMarks.RoarOpenFrom && t <= CaveClipMarks.RoarOpenTo ? WeakPoint.Mouth : WeakPoint.None;
                if (_time == (int)(CaveClipMarks.RoarOpenFrom * SmsUnits.TicksPerSecond)) { Shake(ShakeTumble); RumblePad(1); }
                if (!BckEnded()) return false;
                Weak = WeakPoint.None;
                PushAfterCurrent(NerveCaveAwake);
                return true;
            }

            case NerveCaveChoke:                                 // water down his throat: three coughs, then he goes limp and sinks -- dazed again
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveChoke, 0.1f); Weak = WeakPoint.None; PlaySe(ChokeSe);
                    _chokeFrom = -HeightNow;                                          // (352: out of his pit he sits deeper than awake)
                    if (_block == BlockKind.Gape) _block = BlockKind.Head;
                }
                float t = _time / (float)SmsUnits.TicksPerSecond;
                float k = Mathf.Clamp((t - CaveClipMarks.ChokeSinkFrom) / MathF.Max(0.05f, ClipSeconds - CaveClipMarks.ChokeSinkFrom), 0f, 1f);
                // (the first cough brings him up to his chin from wherever he was)
                float from = Mathf.Lerp(_chokeFrom, AwakeDepth, Mathf.Clamp(t / 0.3f, 0f, 1f));
                SetHeight(-Mathf.Lerp(from, DeepDepth, k * k * (3f - 2f * k)));
                if (t >= CaveClipMarks.ChokeSinkFrom) _block = BlockKind.None;        // (the ball is the cap's again once he lies dazed)
                if (_time == 22 || _time == 59 || _time == 95) { Shake(ShakeTumble); RumblePad(0); }   // the three coughs
                if (!BckEnded()) return false;
                _dazedFor = ChokedSeconds;
                PushAfterCurrent(NerveCaveDazed);
                return true;
            }

            case NerveCaveSquash:                                // the pound on his head: flattened, sprung back, a yell
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveSquash, 0.04f); Weak = WeakPoint.None; _block = BlockKind.None;
                    if (SandFx) SmsCaveSandFx.Sandy(FxParent, CapSpot, 1.2f, 90);
                    Shake(ShakeGetUp); RumblePad(2);
                    PlaySe(_hp > 0 ? PoundSe : LastPoundSe);
                    if (_hp == 0) { KillSmallEnemies(); ClearPiranhas(); MusicDrop(); }   // the game's PreDie: the room's small fry go (his own piranhas too), the music dips
                }
                if (!BckEnded()) return false;
                PushAfterCurrent(_hp > 0 ? NerveCaveSink : NerveCaveLastOut);
                return true;
            }

            case NerveCaveSink:                                  // hit, he pulls his head under; CaveHidden stirs the sand and brings him up again
            {
                if (_time == 0) { SetBuried(false); Weak = WeakPoint.None; _block = BlockKind.None; SandBurst(0.9f, 60); Sinks++; }
                float h = MathF.Max(HeightNow - SinkSpeed / SmsUnits.TicksPerSecond, -(DeepDepth + SinkExtra));
                SetHeight(h);
                if (h > -(DeepDepth + SinkExtra)) return false;
                PushAfterCurrent(NerveCaveHidden);
                return true;
            }

            case NerveCaveDigOut:                                // awake too long: he twists himself loose and comes up flying
            {
                if (_time == 0)
                {
                    SetBckBlend(BckCaveDigOut, 0.15f); Weak = WeakPoint.None; DigOuts++; _missedBurials++;
                    PlaySe(DigOutSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: DIGS OUT (awake {AwakeForSeconds:F1} s, not pounded)");
                }
                TurnToMario(AwakeTurnDegPerTick);
                if (_time == 24 || _time == 72) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, 0.6f, 30, false); Shake(ShakeTumble); RumblePad(0); }
                if (!BckEnded()) return false;
                _riseFrom = -AwakeDepth;
                PushAfterCurrent(NerveCaveRise);
                return true;
            }

            case NerveCaveLastOut:                               // 360, the last pound, on his head: he heaves himself up out of the sand and goes over onto his back -- and the game's own ending follows
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    Weak = WeakPoint.None; _block = BlockKind.None; OffBinder(); CollisionMask = 0;
                    SetBuried(false);
                    SetBck(BckDown); SeekBck(CrashFromFrame);                         // (the game's own going over onto his back, from where the spin's crash takes it up)
                    _lastOutFrom = HeightNow; _crashed = false;
                    ThrowMarioClear(CapSpot, CapReach + 0.7f);                        // (Mario on the cap goes flying, unhurt)
                    SandBurst(1.8f, 140); Shake(ShakeGetUp); RumblePad(2); PlaySe(RiseSe);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE LAST POUND: he heaves himself up out of the sand from {_lastOutFrom:F1} m at {FloorSpot}");
                }
                // up out of the sand in a third of a second, eased at its end; then he is down flat on his back (the clip's own frame)
                float k = Mathf.Clamp(_time / (LastOutSeconds * tps), 0f, 1f);
                SetHeight(Mathf.Lerp(_lastOutFrom, 0f, 1f - (1f - k) * (1f - k)));
                if (!_crashed && k >= 1f && BckFrame() >= CrashDownFrame)
                {
                    _crashed = true;
                    SandBurst(1.9f, 150); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
                }
                if (k < 1f || !BckEnded()) return false;
                PushAfterCurrent(NervePreDie);                                        // the game's own: the hit on his back, then Die on the end model
                return true;
            }

            // 360 (Jaysonn: "the death looked rough and needs a re haul or we can have it just like the normal one since its done"): THE
            // GAME'S OWN ENDING, in the cave. PreDie and Die are the base's (the hit on his back; then the end model melts into his
            // goop and the Shine comes out with its camera). What is the cave's goes with them: his piranhas, his cages and FLUDD's
            // boxes as it begins, and what of him is solid when he is gone.
            case NervePreDie:
                if (_time == 0)
                {
                    ClearPiranhas();                                                  // (the game's PreDie clears the room's small fry, not these)
                    FreeCages();                                                      // (353: his cages burst, and whoever was in them is free)
                    CloseHintBoxes(); HangOff(); _block = BlockKind.None; SetBuried(false);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS END BEGINS at {FloorSpot} (the game's own: PreDie, then Die on the end model)");
                }
                break;
            case NerveDieBP:
            {
                bool over = base.ExecuteNerve(n);
                if (_dead && !IsGone)
                {
                    IsGone = true;
                    SolidBody(false); SprayHead(false);
                    if (_headBlock != null) _headBlock.CollisionLayer = 0;
                    if (_mound != null) _mound.Visible = false;
                    DropShadow();
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: IS GONE; the Shine comes out at {FloorSpot}");
                }
                return over;
            }
        }
        return base.ExecuteNerve(n);
    }

    /// <summary>Up to the hover's height on the game's take-off clip (fly_start, then fly). Out of the sand (the entrance and after a pound from
    /// RiseDepth, a dig-out from AwakeDepth) he comes up at once, at RiseSpeed, in a burst of sand, and Mario standing there is thrown clear; off
    /// the sand he stands on he lifts when the take-off clip has run, as the game's TakeOff does.</summary>
    private bool RiseTick(bool fromGround)
    {
        if (_time == 0)
        {
            OffBinder(); Weak = WeakPoint.None; _block = BlockKind.None; _solidPending = false; _tunnel = false;
            if (!fromGround)
            {
                CollisionMask = 0; SetHeight(_riseFrom);
                if (!_buried && (_model == null || !_model.Visible))                  // from under the sand, unseen: he comes up facing Mario
                {
                    Vector3 toMario = MarioPos() - Pos(); toMario.Y = 0f;
                    if (toMario.LengthSquared() > 1f) _yaw = YawOf(toMario);
                }
                ShowModel();
                ThrowMarioClear(FloorSpot, 3.8f);
                SandBurst(1.8f, 150); Shake(ShakeGetUp); RumblePad(2); PlaySe(RiseSe);
                if (StartsMusic && !_musicStarted) StartMusic();
            }
            SetBuried(false);
            SetBck(BckFlyStart);
            Rises++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {(fromGround ? "TAKES OFF" : $"COMES UP out of the sand from {_riseFrom:F1} m")} at {GlobalPosition}");
        }
        if (IsBck(BckFlyStart) && BckEnded()) { SetBck(BckFly); SolidBody(false); }
        if (!fromGround || IsBck(BckFly))
        {
            float h = MathF.Min(HeightNow + (fromGround ? TakeOffSpeed : RiseSpeed) / SmsUnits.TicksPerSecond, HoverHeight);
            SetHeight(h);
            if (CollisionMask == 0 && h > 0.3f) CollisionMask = 1;
        }
        if (HeightNow >= HoverHeight - 0.001f && IsBck(BckFly)) { PushAfterCurrent(NerveCaveFly); return true; }
        return false;
    }

    /// <summary>The spot he flies to: HoverDistance from Mario, inside his room, and of eight tries the one that takes him farthest from where he is.</summary>
    private void PickFlyGoal()
    {
        Vector3 m = _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : ArenaCentre;
        Vector3 best = GlobalPosition; float bestScore = float.MinValue;
        for (int i = 0; i < 8; i++)
        {
            float a = Rand() * Mathf.Tau;
            var p = new Vector3(m.X + MathF.Cos(a) * HoverDistance, _floorY, m.Z + MathF.Sin(a) * HoverDistance);
            var fromMid = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
            if (fromMid.Length() > FlyRadius) { fromMid = fromMid.Normalized() * FlyRadius; p = new Vector3(ArenaCentre.X + fromMid.X, _floorY, ArenaCentre.Z + fromMid.Y); }
            float moved = new Vector2(p.X - GlobalPosition.X, p.Z - GlobalPosition.Z).Length();
            float toMario = new Vector2(p.X - m.X, p.Z - m.Z).Length();
            float score = MathF.Min(moved, 14f) + 2f * MathF.Min(toMario, HoverDistance) + Rand();
            if (score > bestScore) { bestScore = score; best = p; }
        }
        _flyGoal = best; _flyFrom = GlobalPosition;
    }

    // ------------------------------------------------------------------------------------------------------------------ the bite, the throw clear
    /// <summary>The bite: Mario within <paramref name="radius"/> of the spot (on the sand's plane) and between the two heights over the sand is hurt
    /// and thrown, up and away from Petey -- the game's own bite (TBPHeadHit::throwActor: ATTACK, then SMS_ThrowMario). Once a bite.</summary>
    private void Bite(Vector3 spot, float radius, float fromHeight, float toHeight)
    {
        if (_bit || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        float h = m.Y - _floorY;
        if (h < fromHeight || h > toHeight || Flat(m - spot).Length() > radius) return;
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        _bit = true; Bites++;
        Vector3 away = Flat(m - FloorSpot);
        away = away.LengthSquared() > 0.04f ? away.Normalized() : Fwd;
        _mario.TakeDamage(spot, DamageProfile);
        _mario.SmsThrowMario(away * 1.5f + Vector3.Up, BiteThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE BITE catches Mario at {m} ({NerveName(_cur)})");
    }
    /// <summary>Mario standing where Petey comes up out of the sand (within <paramref name="radius"/> of the spot) is thrown clear of him, up and
    /// away, unhurt -- he is never left inside Petey.</summary>
    private void ThrowMarioClear(Vector3 spot, float radius)
    {
        if (_mario == null || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition;
        Vector3 d = Flat(m - spot);
        if (d.Length() > radius || m.Y - _floorY > 6.5f) return;
        Vector3 away = d.LengthSquared() > 0.04f ? d.Normalized() : Fwd;
        _mario.SmsThrowMario(away + Vector3.Up * 0.9f, ClearThrowSpeed, this);
        ClearThrows++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: Mario is thrown clear from {m} ({NerveName(_cur)})");
    }

    // ------------------------------------------------------------------------------------------------------------------ 350: the goop balls
    /// <summary>How much faster this round is than the first (see RoundSpeedUp).</summary>
    private float Haste => 1f + RoundSpeedUp * (RoundNow - 1);
    /// <summary>354: how long he hovers before he attacks in the round he is in (AttackAfterSeconds, ...2, ...3), seconds.</summary>
    public float AttackAfterNow => RoundNow >= 3 ? AttackAfterSeconds3 : RoundNow == 2 ? AttackAfterSeconds2 : AttackAfterSeconds;
    /// <summary>The middle of his mouth (between his two jaws' front joints) and a metre ahead of it: where a ball leaves him.</summary>
    private Vector3 MouthSpot()
    {
        if (_caveSkel == null || _jawUpBone < 0 || _jawLowBone < 0) return GlobalPosition + Vector3.Up * 8f + Fwd * 2f;
        Transform3D g = _caveSkel.GlobalTransform;
        return 0.5f * ((g * _caveSkel.GetBoneGlobalPose(_jawUpBone)).Origin + (g * _caveSkel.GetBoneGlobalPose(_jawLowBone)).Origin) + Fwd;
    }
    /// <summary>His goop's skin and colours, from the goop layer of the level he is in (looked up once): the ball wears the texture the puddle
    /// is painted with, and its splash is that texture's own colour, darker and paler. No layer, or a texture whose pixels cannot be read:
    /// the melt's brown.</summary>
    private void FindGoop()
    {
        if (_goopLooked) return;
        _goopLooked = true;
        _goopSkin = SmsPollutionMap.LayerAt(FloorSpot)?.GoopTexture;
        if (_goopSkin == null) return;
        try
        {
            Image img = _goopSkin.GetImage();
            if (img == null || img.IsEmpty()) return;
            if (img.IsCompressed() && img.Decompress() != Error.Ok) return;
            img.Resize(4, 4, Image.Interpolation.Bilinear);
            float r = 0f, g = 0f, b = 0f, n = 0f;
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 4; x++) { Color c = img.GetPixel(x, y); r += c.R * c.A; g += c.G * c.A; b += c.B * c.A; n += c.A; }
            if (n < 0.01f) return;
            var mean = new Color(r / n, g / n, b / n);
            _goopDark = mean.Darkened(0.35f); _goopPale = mean.Lightened(0.1f);
        }
        catch (Exception ex) { GD.PushWarning($"[SMS petey cave] {Name}: the goop's texture could not be read for its colour ({ex.GetType().Name}); the splash keeps the melt's brown"); }
    }
    /// <summary>A ball leaves his mouth for where Mario stands now: on the sand's plane, or on what he stands on (the ledge, a stone); in the
    /// air, the sand under him.</summary>
    private void LaunchBall()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        FindGoop();
        Vector3 from = MouthSpot(), m = _mario.GlobalPosition;
        var target = new Vector3(m.X, _mario.IsOnFloor() ? MathF.Max(m.Y, _floorY) : _floorY, m.Z);
        float seconds = (BallSeconds + BallSecondsPerMetre * Flat(target - from).Length()) / Haste;
        var ball = new SmsPeteyGoopBall { Name = "GoopBall", Boss = this, Mario = _mario, FloorY = _floorY, Radius = BallRadius, HurtRadius = BallHurtRadius,
            PuddleUnits = BallPuddleUnits, Dark = _goopDark, Pale = _goopPale, Skin = _goopSkin };
        FxParent.AddChild(ball);
        ball.Fire(from, target, seconds);
        BallsLaunched++; LastBallTarget = target;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS ball {BallsLaunched} from {from} at {target} ({seconds:F2} s; round {RoundNow})");
    }
    /// <summary>A ball of his has ended (the ball calls this): on the sand, against stone, on Mario, or lost.</summary>
    public void BallEnded(Vector3 at, SmsPeteyGoopBall.Ending how, bool hurt, bool puddle)
    {
        LastBallSpot = at; LastBallEnding = how.ToString();
        switch (how)
        {
            case SmsPeteyGoopBall.Ending.Sand: BallsLanded++; break;
            case SmsPeteyGoopBall.Ending.Stone: BallsBlocked++; break;
            case SmsPeteyGoopBall.Ending.Mario: BallsOnMario++; break;
            default: BallsLost++; break;
        }
        if (hurt) BallsHurt++;
        if (puddle) Puddles++;
        if (how != SmsPeteyGoopBall.Ending.Lost) PlaySe(BallSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a ball ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}{(puddle ? ", a puddle" : "")}");
    }

    // ------------------------------------------------------------------------------------------------------------------ 350: the body slam
    /// <summary>A point brought inside the room he flies in (FlyRadius of ArenaCentre), on the sand's plane.</summary>
    private Vector3 InRoom(Vector3 p)
    {
        var d = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
        if (d.Length() > FlyRadius) d = d.Normalized() * FlyRadius;
        return new Vector3(ArenaCentre.X + d.X, _floorY, ArenaCentre.Z + d.Y);
    }
    /// <summary>He lands flat on the sand: the burst, Mario under him hurt and thrown clear, and the wave sets off.</summary>
    private void SlamLanded()
    {
        SetBck(BckFallEnd);
        if (_anim != null) _anim.SpeedScale *= SlamFlatRate;
        DropShadow();
        SandBurst(2.1f, 170); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
        _solidPending = true;
        Vector3 m = _mario != null ? _mario.GlobalPosition : Vector3.Zero;
        float off = Flat(m - FloorSpot).Length();
        bool up = _mario != null && _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
        bool under = up && off <= SlamRadius && m.Y - _floorY < 3.5f;
        if (under)
        {
            Vector3 away = off > 0.2f ? Flat(m - FloorSpot).Normalized() : Fwd;
            _mario.TakeDamage(FloorSpot, DamageProfile);
            _mario.SmsThrowMario(away * 1.2f + Vector3.Up, BiteThrowSpeed, this);
            SlamHits++;
        }
        // the wave: it starts beyond his body; Mario inside that (under him, or on him) is not its business
        _ringAt = FloorSpot; _ringTick0 = _tickCount; _ringSpeed = RingSpeed * Haste; _ringOn = true; _ringDone = _mario == null || off < RingFromRadius - RingBand;
        if (SandFx) SmsCaveSandFx.Ring(FxParent, FloorSpot, RingFromRadius, RingToRadius, _ringSpeed);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SLAMS down at {FloorSpot}, Mario {off:F1} m off{(under ? " -- under him: HIT" : "")}; the wave runs out at {_ringSpeed:F1} m/s");
    }
    /// <summary>The wave, a tick: where its crest is; Mario within RingBand of it with his feet under RingClearHeight is hurt (once a wave) and
    /// knocked away from its middle; when it has passed him untouched it is counted as cleared -- he was over it (a jump, the ledge, a stone).</summary>
    private void RingTick()
    {
        if (!_ringOn) return;
        float r = RingRadiusNow;
        if (r >= RingToRadius) { _ringOn = false; return; }
        if (_ringDone || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        float d = Flat(m - _ringAt).Length();
        bool down = _mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead;
        if (MathF.Abs(d - r) <= RingBand)
        {
            if (down || m.Y - _floorY >= RingClearHeight) return;
            _ringDone = true; RingHits++;
            _mario.TakeDamage(_ringAt, DamageProfile);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE WAVE catches Mario {d:F1} m out, his feet {m.Y - _floorY:F2} m over the sand");
        }
        else if (r > d + RingBand)
        {
            _ringDone = true;
            if (!down) RingsCleared++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: the wave passes Mario {d:F1} m out ({(down ? "he is down" : $"his feet {m.Y - _floorY:F2} m over the sand")})");
        }
    }
    /// <summary>His shadow on the sand while he is up for the slam: under him, wider the lower he is, darker and beating while he hangs.</summary>
    private void ShadowTick()
    {
        if (!ShadowOn) return;
        float k = Mathf.Clamp(HeightNow / MathF.Max(1f, SlamHeight), 0f, 1f);
        _shadow.GlobalPosition = new Vector3(GlobalPosition.X, _floorY + SmsCaveSandFx.BlotLift, GlobalPosition.Z);
        // (its edge is where he will hurt, SlamRadius, as he lands; a tenth smaller at the top of his climb)
        _shadow.Scale = Vector3.One * (2f * SlamRadius / SmsCaveSandFx.BlotEdge * (1f - 0.1f * k));
        SmsCaveSandFx.BlotAlpha(_shadow, _slamPhase == 2 ? 0.88f + 0.07f * MathF.Sin(_slamT * 0.45f) : _slamPhase >= 3 ? 0.97f : 0.8f);
    }
    private void DropShadow() { if (ShadowOn) _shadow.QueueFree(); _shadow = null; }

    // ------------------------------------------------------------------------------------------------------------------ 351: the dive's rocks
    /// <summary>What he does next from the hover: the one asked for (OnlyAttack), or the round's attacks turn about -- the balls and the slam;
    /// before them the dive from DiveFromRound; before that the cages from CagesFromRound, while he has one (353); before those the spin from
    /// SpinFromRound (352). 362: his hanging head, from HangFromRound, straight after the round's way in -- the spin, or before the
    /// spin's round the dive (round 2: dive, head, balls, slam; round 3: spin, head, cages, dive, balls, slam). A new round begins at
    /// the head of its list.</summary>
    private int NextAirAttack()
    {
        switch (OnlyAttack)
        {
            case AirAttack.GoopBallsOnly: return NerveCaveSpit;
            case AirAttack.SlamOnly: return NerveCaveSlam;
            case AirAttack.DiveOnly: return NerveCaveDive;
            case AirAttack.SpinOnly: return NerveCaveSpin;
            case AirAttack.CagesOnly: if (CagesLeft > 0) return NerveCaveCages; break;   // (with none left: the round's others)
            case AirAttack.HangOnly: return NerveCaveHang;
        }
        if (_rosterRound != RoundNow) { _rosterRound = RoundNow; _airAttacks = 0; }
        if (RoundNow >= CagesFromRound) EnsureCages();          // (made a hover before he first hauls them up)
        // 362: the round's way in comes first (the spin, or before round 3 the dive); his hanging head is the second thing he does
        int i = _airAttacks++, n = 0;
        Span<int> list = stackalloc int[6];
        bool hang = RoundNow >= HangFromRound;
        if (RoundNow >= SpinFromRound) { list[n++] = NerveCaveSpin; if (hang) { list[n++] = NerveCaveHang; hang = false; } }
        if (RoundNow >= CagesFromRound && CagesLeft > 0) list[n++] = NerveCaveCages;
        if (RoundNow >= DiveFromRound) { list[n++] = NerveCaveDive; if (hang) { list[n++] = NerveCaveHang; hang = false; } }
        list[n++] = NerveCaveSpit; list[n++] = NerveCaveSlam;
        if (hang) list[n++] = NerveCaveHang;                    // (a round with neither the spin nor the dive: after the balls and the slam)
        return list[i % n];
    }
    /// <summary>A point brought inside the cave's wall (the ledge included), at its own height.</summary>
    private Vector3 InCave(Vector3 p)
    {
        var d = new Vector2(p.X - ArenaCentre.X, p.Z - ArenaCentre.Z);
        if (d.Length() > CaveMostOut) d = d.Normalized() * CaveMostOut;
        return new Vector3(ArenaCentre.X + d.X, p.Y, ArenaCentre.Z + d.Y);
    }
    private const float CaveMostOut = 40.5f;
    /// <summary>The point on InCave's limit that is <paramref name="d"/> metres from <paramref name="c"/> on the sand's plane -- of the
    /// two there are, the one nearer <paramref name="near"/> (at its height); with none, <paramref name="near"/> brought inside.</summary>
    private Vector3 OnWallAt(Vector3 c, float d, Vector3 near)
    {
        Vector2 o = new(ArenaCentre.X, ArenaCentre.Z), cc = new Vector2(c.X, c.Z) - o, n = new(near.X, near.Z);
        float far = cc.Length();
        if (far < 0.01f) return InCave(near);
        float along = (CaveMostOut * CaveMostOut - d * d + far * far) / (2f * far), h2 = CaveMostOut * CaveMostOut - along * along;
        if (h2 < 0f) return InCave(near);
        Vector2 u = cc / far, v = new(-u.Y, u.X), p1 = o + u * along + v * MathF.Sqrt(h2), p2 = o + u * along - v * MathF.Sqrt(h2);
        Vector2 p = p1.DistanceTo(n) <= p2.DistanceTo(n) ? p1 : p2;
        return new Vector3(p.X, near.Y, p.Y);
    }
    /// <summary>A rock of his (358, 363). After his FRONT FLIPS he SPITS them out of his mouth, each lobbed onto a marked spot: the first
    /// where Mario is; the next few evenly round a ring RockSpreadRadius from that spot (the ring turned another way each dive); and
    /// the rest EVERYWHERE -- each to its own bearing from that spot, evenly round, RockWideFrom to RockWideTo from it. After a
    /// SAILOR DIVE it is THE ONE: bigger, up out of the sand over him and sent rolling fast along it at where Mario will be when it
    /// gets there.</summary>
    private void ThrowRock()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        Vector3 m = _mario.GlobalPosition, from = _diveFlip ? MouthSpot() : FloorSpot;
        var rock = new SmsPeteyRock { Name = "PeteyRock", Boss = this, Mario = _mario, FloorY = _floorY, Radius = _diveFlip ? RockRadius : AimedRockRadius, HurtRadius = RockHurtRadius, RoomCentre = ArenaCentre };
        FxParent.AddChild(rock);
        bool wide = false;
        if (_diveFlip)
        {
            bool last = RoundNow >= 3;
            int ring = Math.Max(0, (last ? DiveRocksLast : DiveRocks) - 1), wides = last ? DiveRocksWideLast : DiveRocksWide;
            Vector3 target;
            if (_rocksOfDive == 0)
            {
                _spreadAt = InCave(new Vector3(m.X, _mario.IsOnFloor() ? MathF.Max(m.Y, _floorY) : _floorY, m.Z));
                _spreadTurn = Rand() * Mathf.Tau;
                target = _spreadAt;
            }
            else if (_rocksOfDive <= ring)
            {
                float a = _spreadTurn + Mathf.Tau * (_rocksOfDive - 1) / ring;
                Vector3 want = new(_spreadAt.X + MathF.Cos(a) * RockSpreadRadius, _floorY, _spreadAt.Z + MathF.Sin(a) * RockSpreadRadius);
                target = InCave(want);
                // (a mark the wall would push in toward the middle one is slid round the wall instead, so that it stays RockSpreadRadius
                // from it: between the middle mark and the ring's there is always room to stand. Driven: on the ledge one was 3.8 m off)
                if (Flat(target - _spreadAt).Length() < RockSpreadRadius - 0.1f) target = OnWallAt(_spreadAt, RockSpreadRadius, want);
                target.Y = GroundUnder(target, _spreadAt.Y);
            }
            else
            {
                // 363, EVERYWHERE: each to its own bearing, evenly round (half a step off the ring's), its distance out by the golden
                // ratio's steps, so that neighbours never come down the same way off. One the wall would stop is sent the other way;
                // one the wall still brings in is slid round it, no nearer the middle mark than RockWideFrom
                wide = true;
                int i = _rocksOfDive - ring - 1;
                float a = _spreadTurn + Mathf.Tau * (i + 0.5f) / Math.Max(1, wides);
                float far = Mathf.Lerp(RockWideFrom, MathF.Max(RockWideFrom, RockWideTo), i * 0.618034f % 1f);
                Vector3 dir = new(MathF.Cos(a), 0f, MathF.Sin(a)), mid = new(_spreadAt.X, _floorY, _spreadAt.Z);
                Vector3 want = mid + dir * far;
                if (Flat(want - ArenaCentre).Length() > CaveMostOut) want = mid - dir * far;
                target = InCave(want);
                if (Flat(target - mid).Length() < RockWideFrom - 0.1f) target = OnWallAt(mid, RockWideFrom, want);
                target.Y = GroundUnder(target, MathF.Max(_spreadAt.Y, _floorY + LedgeAtMost));
            }
            float seconds = (RockLobSeconds + RockSecondsPerMetre * MathF.Max(0f, Flat(target - _spreadAt).Length() - RockSpreadRadius)) / Haste;
            rock.Lob(from, target, seconds, RockLobHeight);
            LastRockTarget = target;
        }
        else
        {
            float speed = RockRollSpeed * Haste;
            Vector3 lead = Flat(_mario.Velocity) * (Flat(m - from).Length() / speed * AimedRockLead);
            Vector3 aim = new Vector3(m.X + lead.X, _floorY, m.Z + lead.Z);
            Vector3 dir = Flat(aim - from);
            dir = dir.LengthSquared() > 0.04f ? dir.Normalized() : Fwd;
            rock.Roll(from, dir, speed);
            LastRockTarget = aim;
        }
        RocksThrown++; _rocksOfDive++;
        if (wide) RocksWide++;
        if (SandFx) SmsCaveSandFx.Sandy(FxParent, from, _diveFlip ? 0.5f : 1.3f, _diveFlip ? 16 : 90, false);
        Shake(ShakeTumble); RumblePad(1);
        if (_diveFlip) PlaySe(RockSe, -3f, 1.05f + 0.06f * (_rocksOfDive % 4)); else PlaySe(RockSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {(_diveFlip ? "SPITS OUT" : "THROWS UP")} rock {RocksThrown} ({(!_diveFlip ? "the one, rolling" : wide ? "one of those he spits everywhere" : _rocksOfDive == 1 ? "the one on Mario" : "one of the ring round him")}) from {from} at {LastRockTarget} (round {RoundNow})");
    }
    /// <summary>363: his front flips, a tick on -- DiveFlips whole turns and a half from his last block to the sand, a little faster as he
    /// falls (he is turning fastest as his head meets the sand); a swish at each half turn.</summary>
    private void FlipTurn()
    {
        _flipAge += 1f / SmsUnits.TicksPerSecond;
        float k = Mathf.Clamp(_flipAge / MathF.Max(0.1f, _flipSeconds), 0f, 1f), was = _divePitch;
        _divePitch = 360f * (DiveFlips + 0.5f) * k * (0.7f + 0.3f * k);
        if ((int)(was / 180f) != (int)(_divePitch / 180f)) PlaySe(SpinTurnSe, -6f, 1.4f);
    }
    /// <summary>363: WHERE HIS ROW OF BLOCKS GOES -- high in the arena (DiveBlockHeight over the sand), DiveBlockAway from Mario the way the
    /// player is LOOKING (the game's camera; failing one, the way from Mario to him), so that it comes up in the picture; no farther
    /// than the cave has room that way (the row's middle stays DiveRowRoom from the cave's middle). With less than DiveRowNearest of
    /// room that way -- he looks toward the wall -- or with HIMSELF in the way (he hovers before Mario: a row straight behind his
    /// head would come up unseen), it goes the nearest way round that has the room and is clear of him. The row lies ACROSS the
    /// line from Mario to it: he goes along it and off its end seen from the side as he turns over (the tell) -- off the end that
    /// brings him toward the middle of the picture, if he comes down on the sand that way; else, or with nothing to choose, off
    /// the end nearer the cave's middle.</summary>
    private void PlaceRow()
    {
        Vector3 m = _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : GlobalPosition;
        Vector3 middle = new(ArenaCentre.X, _floorY, ArenaCentre.Z), from = new(m.X, _floorY, m.Z);
        Vector3 look = Flat(GlobalPosition - m), eye = from;
        bool watched = false;
        Camera3D cam = GetViewport()?.GetCamera3D();
        if (cam != null && IsInstanceValid(cam))
        {
            Vector3 f = Flat(-cam.GlobalTransform.Basis.Z);
            if (f.LengthSquared() > 0.04f) { look = f; eye = cam.GlobalPosition; watched = true; }
        }
        look = look.LengthSquared() > 0.04f ? look.Normalized() : Fwd;
        float half = 0.5f * DiveBlockStep * (DiveBlocks - 1), run = half + DiveLeapMetres;
        // the way the player looks -- or the nearest way round from it (15 degrees at a time, the side of the cave's middle first)
        // that has the room and where he does not stand before it. Toward the cave's middle there always is room.
        int first = look.Cross(Flat(middle - from)).Y >= 0f ? 1 : -1;
        Vector3 way = look; float far = -1f; int best = -1;
        for (int step = 0; step <= 12 && best < 3; step++)
            for (int side = 1; side >= -1 && best < 3; side -= 2)
            {
                if (step == 0 && side < 0) continue;
                Vector3 tryWay = step == 0 ? look : look.Rotated(Vector3.Up, Mathf.DegToRad(15f * step * side * first));
                float room = MathF.Min(DiveBlockAway, RoomAlong(from, tryWay, DiveRowRoom));
                bool open = !watched || !HidesRow(eye, look, from + tryWay * room, half + 0.5f * DiveBlockSize);
                int good = (room >= DiveRowNearest ? 2 : 0) + (open ? 1 : 0);
                if (good > best || (good == best && room > far)) { best = good; far = room; way = tryWay; }
            }
        Vector3 centre = from + way * far, across = new(way.Z, 0f, -way.X);
        Vector3 endA = centre + across * run, endB = centre - across * run;
        float outA = Flat(endA - middle).Length(), outB = Flat(endB - middle).Length();
        float offA = MathF.Abs(look.Cross(Flat(endA - from)).Y), offB = MathF.Abs(look.Cross(Flat(endB - from)).Y);
        bool a = (outA > DiveLandMost) != (outB > DiveLandMost) ? outA <= DiveLandMost     // (only one of them comes down on the sand)
            : MathF.Abs(offA - offB) > 1f ? offA < offB                                   // (the one toward the middle of the picture)
            : outA <= outB;                                                               // (the one nearer the cave's middle)
        _diveDir = a ? across : -across;
        _rowFoot = centre - _diveDir * half;
        _rowFoot.Y = _floorY + DiveBlockHeight;
    }
    /// <summary>363: seen from <paramref name="eye"/>, the picture looking along <paramref name="look"/>, does he stand BEFORE a row whose
    /// middle is at <paramref name="centre"/> and that is <paramref name="halfWide"/> to either side of it -- nearer than it, and
    /// his width (DiveCameraPost: his head and its petals) over any of the row's as the eye sees the two?</summary>
    private bool HidesRow(Vector3 eye, Vector3 look, Vector3 centre, float halfWide)
    {
        Vector3 right = new(-look.Z, 0f, look.X), me = Flat(GlobalPosition - eye), it = Flat(centre - eye);
        float mine = me.Dot(look), its = it.Dot(look);
        if (mine < 1f || mine >= its) return false;                                       // (beside or behind the eye, or beyond the row)
        float k = mine / its;                                                             // (the row's width, as wide as it is at his depth)
        return MathF.Abs(it.Dot(right) * k - me.Dot(right)) < DiveCameraPost + halfWide * k + 0.5f;
    }
    /// <summary>How far one can go from <paramref name="from"/> along <paramref name="dir"/> (both on the sand's plane) and still be within
    /// <paramref name="radius"/> of the cave's middle: to where that line leaves the circle (0 = it never is inside it).</summary>
    private float RoomAlong(Vector3 from, Vector3 dir, float radius)
    {
        Vector3 o = Flat(from - ArenaCentre);
        float b = o.Dot(dir), disc = b * b - (o.LengthSquared() - radius * radius);
        return disc < 0f ? 0f : MathF.Max(0f, -b + MathF.Sqrt(disc));
    }
    /// <summary>The middle of his row's top.</summary>
    private Vector3 RowMiddle => _rowFoot + _diveDir * (0.5f * DiveBlockStep * (DiveBlocks - 1)) + Vector3.Up * (0.5f * DiveBlockRise * (DiveBlocks - 1));
    /// <summary>He is stuck and out cold, the top of his head showing: A BURIAL BEGINS -- counted, its length set (the first of the fight
    /// is the long one whatever buried him: FLUDD's two boxes take 5 s of it), FLUDD's lines said, and the dazed nerve next. (The
    /// knock-down's end and the sailor dive's, by NerveCaveDrop; 363: the flips' too, once he has spat his rocks and sunk back.)</summary>
    private void BeginBurial()
    {
        Burials++; _awakeTicks = 0;
        _dazedFor = Burials == 1 ? FirstDazedSeconds : _dazedNext > 0f ? _dazedNext : DazedSeconds;
        bool outOfBreath = _dazedNext > 0f;                     // (355: he is here after a dive, not knocked down)
        _dazedNext = 0f;
        Shake(ShakeTumble); RumblePad(0);
        if (ShowHints && (HeadHintsSaid == 0 || (HintAgainAfterMisses > 0 && _missedBurials >= HintAgainAfterMisses))) { SayHeadHint(); _missedBurials = 0; }
        // 355: out of breath after a dive, FLUDD says that this is the opening. Once: left unused, every such opening is a burial
        // gone by without a pound, and the two boxes above come again by their own rule and end with the same advice (it is
        // never said on top of them).
        else if (ShowHints && outOfBreath && BreathHintsSaid == 0 && !string.IsNullOrEmpty(HintWornOut))
        {
            BreathHintsSaid++;
            _boxes.Enqueue(HintWornOut);
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STUCK AND DAZED at {GlobalPosition} for {_dazedFor:F1} s (burial {Burials})");
        PushAfterCurrent(NerveCaveDazed);
    }
    /// <summary>How high the ground is at a spot: the sand, or the ledge's top where the spot is on it (no higher than <paramref name="most"/>,
    /// the ground Mario is on: a stone's top is not ground).</summary>
    private float GroundUnder(Vector3 at, float most)
    {
        if (most <= _floorY + 0.3f) return _floorY;
        var ray = PhysicsRayQueryParameters3D.Create(new Vector3(at.X, most + 0.6f, at.Z), new Vector3(at.X, _floorY - 0.5f, at.Z), 1);
        var hit = GetWorld3D().DirectSpaceState.IntersectRay(ray);
        return hit.Count > 0 && ((Vector3)hit["normal"]).Y > 0.7f ? MathF.Max(((Vector3)hit["position"]).Y, _floorY) : _floorY;
    }

    // ------------------------------------------------------------------------------------------------------------------ 358: his blocks
    /// <summary>A wooden block comes up before him, the <paramref name="i"/>th step of his stair (the game's own wooden cube, DiveBlockSize to
    /// a side): it swells to its size with a few splinters and his leaves' swish. The level's child, not his: he puts it nowhere again.</summary>
    private void BlockUp(int i)
    {
        _blockScene ??= ResourceLoader.Exists(BlockModel) ? GD.Load<PackedScene>(BlockModel) : null;
        Vector3 top = BlockTop(i);
        Node3D block = _blockScene?.Instantiate<Node3D>();
        if (block == null)
        {
            // (no model: a plain box of the wood's colour, so that he still has something under him)
            block = new MeshInstance3D { Mesh = new BoxMesh { Size = Vector3.One * BlockModelUnits }, MaterialOverride = new StandardMaterial3D { AlbedoColor = WoodPale, Roughness = 1f } };
        }
        block.Name = "PeteyBlock";
        FxParent.AddChild(block);
        float full = DiveBlockSize / BlockModelUnits;
        block.GlobalTransform = new Transform3D(new Basis(Vector3.Up, Mathf.DegToRad(YawOf(_diveDir))).Scaled(Vector3.One * (0.3f * full)), top - Vector3.Up * (0.5f * DiveBlockSize));
        block.CreateTween().TweenProperty(block, "scale", Vector3.One * full, BlockSwellSeconds).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        while (_blocks.Count <= i) _blocks.Add(null);
        _blocks[i] = block;
        BlocksCalled++;
        SmsCaveSandFx.Burst(FxParent, top - Vector3.Up * (0.5f * DiveBlockSize), 0.5f, 14, WoodDark, WoodPale, false, 1.4f);
        PlaySe(BlockSe, -5f, 1.5f + 0.12f * i);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: CALLS UP block {i + 1} of {DiveBlocks}, its top at {top}");
    }
    /// <summary>Block <paramref name="i"/> bursts under his push: it is gone, in splinters of its own wood.</summary>
    private void BlockBurst(int i)
    {
        if (i < 0 || i >= _blocks.Count || _blocks[i] == null || !IsInstanceValid(_blocks[i])) return;
        Vector3 at = _blocks[i].GlobalPosition;
        _blocks[i].QueueFree(); _blocks[i] = null;
        BlocksBurst++;
        SmsCaveSandFx.Burst(FxParent, at, 0.55f + 0.3f * DiveBlockSize, 60, WoodDark, WoodPale, false, 2.2f);
        Shake(ShakeTumble); RumblePad(1); PlaySe(BlockBreakSe, -5f, 2.1f);
    }
    /// <summary>Every block of his that is still standing is gone, without a sound (a dive that was cut short; the level left).</summary>
    private void BlocksOff()
    {
        foreach (Node3D b in _blocks) if (b != null && IsInstanceValid(b)) b.QueueFree();
        _blocks.Clear();
    }
    /// <summary>He sets off for block <paramref name="i"/>'s top from where he is. 363: to the first it is his FLIGHT UP to the row from
    /// where he hovered (at DiveFlyUpSpeed, on his wings); to the others a hop.</summary>
    private void HopTo(int i)
    {
        _hop = i; _hopFrom = GlobalPosition; _hopTo = BlockTop(i);
        float far = (_hopTo - _hopFrom).Length();
        _hopFlight = i == 0 ? Mathf.Clamp(far / MathF.Max(1f, DiveFlyUpSpeed), 0.45f, 2.5f) : 0.62f * DiveHopSeconds;
        _hopArc = i == 0 ? MathF.Min(2.5f, 0.1f * far) : DiveHopArc;
        if (i == 0) ChangeBck(BckFly);
    }
    /// <summary>A rock of his has ended (the rock calls this): on the ground, broken against something upright, on Mario, or rolled out.</summary>
    public void RockEnded(Vector3 at, SmsPeteyRock.Kind kind, SmsPeteyRock.Ending how, bool hurt)
    {
        LastRockSpot = at; LastRockEnding = how.ToString();
        switch (how)
        {
            case SmsPeteyRock.Ending.Ground: RocksLanded++; break;
            case SmsPeteyRock.Ending.Stone: RocksBroken++; break;
            case SmsPeteyRock.Ending.Mario: RocksOnMario++; break;
            default: RocksSpent++; break;
        }
        if (hurt) RocksHurt++;
        if (how != SmsPeteyRock.Ending.Spent || kind == SmsPeteyRock.Kind.Roll) PlaySe(RockBreakSe, -7f, 1.5f);
        if (how == SmsPeteyRock.Ending.Ground) { Shake(ShakeTumble); RumblePad(0); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a rock ({kind}) ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}");
    }

    // ------------------------------------------------------------------------------------------------------------------ 351: the seeds, his piranhas
    /// <summary>A seed leaves his mouth for a spot on the sand near Mario: SeedNearest to SeedFarthest from him, each of a spit a third of the
    /// way round from the one before, inside the room he flies in and not on Petey himself.</summary>
    private void SpitSeed(int nth)
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        FindGoop();
        Vector3 m = _mario.GlobalPosition, from = MouthSpot();
        if (nth == 0) _seedSpots.Clear();
        Vector3 target = FloorSpot;
        for (int tries = 0; tries < 24; tries++)
        {
            float a = Mathf.Tau * (nth / 3f + 0.083f * tries) + _seedTurn, r = Mathf.Lerp(SeedNearest, SeedFarthest, Rand());
            Vector3 raw = new Vector3(m.X + MathF.Cos(a) * r, _floorY, m.Z + MathF.Sin(a) * r);
            target = InRoom(raw);
            // (not pushed in by the room's edge -- a piranha farther than its sight from Mario never rises -- clear of Petey and of Mario,
            // and a piranha's width from every other spot: a seed that lands on a piranha already planted bursts on its body)
            if (Flat(target - raw).Length() > 0.3f) continue;
            if (Flat(target - FloorSpot).Length() <= 6.5f || Flat(target - m).Length() <= SeedNearest * 0.6f) continue;
            bool apart = true;
            foreach (Vector3 s in _seedSpots) if (Flat(target - s).Length() < 4.5f) apart = false;
            foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p) && Flat(target - p.GlobalPosition).Length() < 4.5f) apart = false;
            if (apart) break;
        }
        _seedSpots.Add(target);
        var seed = new SmsPeteySeed { Name = "PeteySeed", Boss = this, Mario = _mario, FloorY = _floorY, PuddleUnits = SeedPuddleUnits, Dark = _goopDark, Pale = _goopPale };
        FxParent.AddChild(seed);
        seed.Fire(from, target, SeedSeconds);
        SeedsThrown++;
        PlaySe(SeedSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS seed {SeedsThrown} from {from} at {target}");
    }
    private float _seedTurn;
    private readonly System.Collections.Generic.List<Vector3> _seedSpots = new();
    /// <summary>A seed of his has ended (the seed calls this): in the sand -- one of the game's fixed piranhas is planted there, under the goop
    /// the seed left -- or burst on something else.</summary>
    public void SeedEnded(Vector3 at, bool onSand)
    {
        LastSeedSpot = at;
        if (!onSand) { SeedsLost++; if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a seed bursts at {at} (not the sand: nothing is planted)"); return; }
        SeedsLanded++;
        PlaySe(SeedLandSe);
        if (_piranhas.Count >= MaxPiranhas || _dead) return;
        PackedScene scene = PiranhaScene ?? (ResourceLoader.Exists(DefaultPiranha) ? GD.Load<PackedScene>(DefaultPiranha) : null);
        if (scene == null || scene.Instantiate() is not SmsStayPakkun piranha)
        {
            GD.PushWarning($"[SMS petey cave] {Name}: no piranha to plant (PiranhaScene is empty and {DefaultPiranha} is missing or is not a SmsStayPakkun)");
            return;
        }
        piranha.Name = $"PeteyPiranha{PiranhasPlanted + 1}";
        piranha.StartHidden = true;
        FxParent.AddChild(piranha);
        piranha.GlobalPosition = new Vector3(at.X, _floorY, at.Z);
        piranha.PlantHidden();                                        // (under the sand until it rises out of its goop: not seen standing and sinking first)
        // (352: his own piranhas do not stop him. His body met one under him as he came down for his spin and stood on its head, 2 m up,
        // for good -- and a slam, a dive or a fall out of the air onto one would have hung there the same way)
        AddCollisionExceptionWith(piranha); piranha.AddCollisionExceptionWith(this);
        _piranhas.Add(piranha); _piranhaIdle.Add(0f);
        PiranhasPlanted++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a seed goes into the sand at {at}: piranha {PiranhasPlanted} is planted ({_piranhas.Count} in the cave)");
    }
    /// <summary>His piranhas, each physics frame: one that has ducked under and whose spot is clean will never come up again (the game's rule:
    /// it comes up out of goop) -- after PiranhaClearSeconds of that it is cleared away.</summary>
    private void PiranhaTick(float dt)
    {
        for (int i = _piranhas.Count - 1; i >= 0; i--)
        {
            SmsStayPakkun p = _piranhas[i];
            if (p == null || !IsInstanceValid(p)) { _piranhas.RemoveAt(i); _piranhaIdle.RemoveAt(i); continue; }
            bool gone = p.Hidden && !p.DamageHiding && !SmsPollutionMap.IsPolluted(p.GlobalPosition + Vector3.Up * 0.05f);
            _piranhaIdle[i] = gone ? _piranhaIdle[i] + dt : 0f;
            if (_piranhaIdle[i] < PiranhaClearSeconds) continue;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {p.Name} is cleared away (hit, and its spot is clean)");
            p.QueueFree();
            _piranhas.RemoveAt(i); _piranhaIdle.RemoveAt(i);
            PiranhasCleared++;
        }
    }
    /// <summary>His piranhas go with him: a puff of goop where each stands, and they are gone.</summary>
    private void ClearPiranhas()
    {
        foreach (SmsStayPakkun p in _piranhas)
        {
            if (p == null || !IsInstanceValid(p)) continue;
            if (SandFx && !p.Hidden) SmsCaveSandFx.Burst(FxParent, p.GlobalPosition + Vector3.Up * 0.8f, 0.8f, 40, _goopDark, _goopPale, false, 2.2f);
            p.QueueFree();
        }
        _piranhas.Clear(); _piranhaIdle.Clear();
    }

    // ------------------------------------------------------------------------------------------------------------------ 352: the pit, the gulp
    /// <summary>The pit, each physics frame: the whirl of sand spreads while the pit is open and dies away when it is not (whatever ended it),
    /// and while it is open the sand carries Mario toward the mouth -- only while his feet are on the sand (not in the air, not on stone or
    /// the ledge), as far out as the whirl has spread, faster the nearer the mouth. (Mario is moved as a body is: stone stops him.)</summary>
    private void PitTick(float dt)
    {
        bool open = _cur == NerveCavePit && _pitPhase < 2 && !_dead;
        _pitGrow = Mathf.MoveToward(_pitGrow, open ? 1f : 0f, dt / MathF.Max(0.1f, open ? PitOpenSeconds : PitCloseSeconds));
        if (_whirl != null && IsInstanceValid(_whirl))
        {
            if (_pitGrow <= 0f && !open) { _whirl.QueueFree(); _whirl = null; }
            else SmsCaveSandFx.WhirlSet(_whirl, PitSpot, PitRadiusNow, _pitGrow);
        }
        PitPullingNow = false;
        if (!open || _holding || _mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition, to = Flat(PitSpot - m);
        float d = to.Length();
        if (d >= PitRadiusNow || d < 0.05f || !_mario.IsOnFloor() || m.Y - _floorY > 0.4f) return;
        float speed = Mathf.Lerp(PitPullRim, PitPullCore, 1f - d / MathF.Max(1f, PitRadius)) * _pitGrow;
        float step = MathF.Min(speed * dt, d);
        _mario.MoveAndCollide(to / d * step);
        PitPullingNow = true; PitPulledMetres += step;
    }
    /// <summary>Mario is at the middle of the pit's mouth, on the sand: he is taken.</summary>
    private bool MarioAtMouth()
    {
        if (_mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return false;
        Vector3 m = _mario.GlobalPosition;
        return m.Y - _floorY < 1.5f && Flat(m - PitSpot).Length() <= PitMouthRadius;
    }
    /// <summary>He has Mario: Mario's controls are held and nothing else can hurt him (as the room's swallow holds him, SmsPeteySwallow); the
    /// nerve carries him each tick (SmsCarryTo) and hides him once the jaws are shut. ReleaseMario gives all of it back.</summary>
    private void HoldMario()
    {
        if (_holding || _mario == null || !IsInstanceValid(_mario)) return;
        _holding = true;
        _mario.CameraLocked = true; _mario.SmsDemoUntouchable = true;
    }
    private void ReleaseMario()
    {
        if (!_holding) return;
        _holding = false;
        if (_mario == null || !IsInstanceValid(_mario)) return;
        _mario.Visible = true; _mario.CameraLocked = false; _mario.SmsDemoUntouchable = false;
    }
    /// <summary>The gulp's end: Mario is let go at his lips, hurt (the bite's own damage), and thrown out ahead of him.</summary>
    private void SpitMarioOut()
    {
        Vector3 lips = MouthSpot();
        bool had = _holding;
        ReleaseMario();
        PlaySe(GulpSpitSe); Shake(ShakeGetUp); RumblePad(1);
        if (!had || _mario == null || !IsInstanceValid(_mario)) return;
        _mario.SmsCarryTo(lips);
        _mario.TakeDamage(lips, DamageProfile);
        _mario.SmsThrowMario(Fwd * 1.3f + Vector3.Up * 0.8f, GulpThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS Mario OUT from {lips} (HP {_mario.SmsHP})");
    }

    // ------------------------------------------------------------------------------------------------------------------ 352: the leaf spin
    /// <summary>He turns round: his facing goes round at the spin's rate (the clip does not turn him), and each turn has its sound.</summary>
    private void SpinTurn()
    {
        float by = _spinRate / SmsUnits.TicksPerSecond;
        _yaw = Wrap360(_yaw + by);
        _spinTurned += by; _spinTurns += by / 360f;
        if (_spinTurned < 360f) return;
        _spinTurned -= 360f;
        PlaySe(SpinTurnSe, -8f, 1.25f);
    }
    /// <summary>357: the look of his spin for this tick. <paramref name="wind"/> 0..1: how much of the wind's streaks is round him;
    /// <paramref name="turning"/> 0..1, his turning as a share of his full spin: that much of his leaves' smear and of his blur, and
    /// that much of his lean -- the way he goes, and his rocking going round on top of it. (ApplyLook leans his model and puts the
    /// whirl round it.)</summary>
    private void SpinLook(float wind, float turning)
    {
        _whirlWind = Mathf.Clamp(wind, 0f, 1f); _whirlSmear = Mathf.Clamp(turning, 0f, 1f);
        _spinWobble = Mathf.Wrap(_spinWobble + Mathf.Tau * SpinWobbleTurns / SmsUnits.TicksPerSecond, 0f, Mathf.Tau);
        _spinLean = (_spinDir * SpinLeanDeg + new Vector3(MathF.Sin(_spinWobble), 0f, MathF.Cos(_spinWobble)) * SpinWobbleDeg) * _whirlSmear;
    }
    /// <summary>357: his model as he spins -- turned back against his turn while he is coiled, leaning and rocking while he spins -- and
    /// the whirl put round it, its front his front and its upright axis his. (The base stands his model upright on the sand, facing
    /// his heading.)</summary>
    protected override void ApplyLook()
    {
        base.ApplyLook();
        if (_model == null || !IsInsideTree()) return;
        float lean = _spinLean.Length();
        if (_spinCoil != 0f || lean > 0.01f)
        {
            Transform3D stood = _model.GlobalTransform;
            Basis b = stood.Basis;
            if (_spinCoil != 0f) b = new Basis(Vector3.Up, Mathf.DegToRad(-_spinCoil)) * b;
            if (lean > 0.01f) b = new Basis(Vector3.Up.Cross(_spinLean / lean).Normalized(), Mathf.DegToRad(lean)) * b;
            _model.GlobalTransform = new Transform3D(b, stood.Origin);
        }
        if (_divePitch != 0f)
        {
            // 358: head over heels, forward, about his middle (the leap off his blocks; he goes into the sand head first)
            Transform3D stood = _model.GlobalTransform;
            Vector3 pivot = stood.Origin + Vector3.Up * DivePivot;
            Basis over = new Basis(stood.Basis.X.Normalized(), Mathf.DegToRad(_divePitch));
            _model.GlobalTransform = new Transform3D(over * stood.Basis, pivot + over * (stood.Origin - pivot));
        }
        if (_spinWhirl != null && IsInstanceValid(_spinWhirl) && (_spinWhirl.Visible || _whirlWind > 0f || _whirlSmear > 0f))
            SmsCaveSandFx.SpinWhirlSet(_spinWhirl, new Transform3D(_model.GlobalTransform.Basis.Orthonormalized(), _model.GlobalTransform.Origin), _whirlWind, _whirlSmear);
    }
    /// <summary>The dark patch on the sand under him as he spins: its rim is where his leaves catch Mario. 357: it is a swirl -- dark arms
    /// going round the way he turns (SmsCaveSandFx.Swirl) -- where it was a plain round patch.</summary>
    private void SpinShadow(float alpha) => SmsCaveSandFx.SwirlSet(_shadow, FloorSpot, SpinGrabRadius, alpha);
    /// <summary>His leaves reach Mario: within SpinGrabRadius of his middle and no higher off the sand than SpinGrabHeight (the ledge is
    /// over them; a jump at the right moment goes over their tips).</summary>
    private bool SpinCatchesMario()
    {
        if (_holding || _mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return false;
        Vector3 m = _mario.GlobalPosition;
        return m.Y - _floorY < SpinGrabHeight && Flat(m - FloorSpot).Length() <= SpinGrabRadius;
    }
    /// <summary>Something upright is in his spin's way -- the ledge's face, a trunk, a stone, anything of the map -- within SpinBodyRadius of
    /// his middle: five rays a metre over the sand, fanned across the way he goes. Mario, his own bodies and his piranhas are not it.</summary>
    private bool SpinMeets(out Vector3 at)
    {
        at = Vector3.Zero;
        var skip = new Godot.Collections.Array<Rid> { GetRid() };
        if (_mario != null && IsInstanceValid(_mario)) skip.Add(_mario.GetRid());
        if (_headBlock != null) skip.Add(_headBlock.GetRid());
        if (_bodyNode != null) skip.Add(_bodyNode.GetRid());
        if (_headNode != null) skip.Add(_headNode.GetRid());
        if (_flyHit != null) skip.Add(_flyHit.GetRid());
        foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p)) skip.Add(p.GetRid());
        var space = GetWorld3D().DirectSpaceState;
        Vector3 from = FloorSpot + Vector3.Up;
        float way = YawOf(_spinDir);
        for (int i = -2; i <= 2; i++)
        {
            float y = Mathf.DegToRad(way + 28f * i);
            var ray = PhysicsRayQueryParameters3D.Create(from, from + new Vector3(MathF.Sin(y), 0f, MathF.Cos(y)) * SpinBodyRadius, 1);
            ray.Exclude = skip;
            var hit = space.IntersectRay(ray);
            if (hit.Count == 0 || MathF.Abs(((Vector3)hit["normal"]).Y) >= 0.7f) continue;
            at = (Vector3)hit["position"];
            return true;
        }
        return false;
    }
    /// <summary>His spin has met something upright: it is over, and the crash takes him (NerveCaveCrash, then the game's tumble).</summary>
    private void SpinCrash()
    {
        SpinEnd();
        SpinCrashes++; LastCrashSpot = _crashAt; _missedSpins = 0;
        _crashDownSeconds = SpinDownSeconds; _crashChips = true;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SPIN MEETS STONE at {_crashAt} ({Flat(_crashAt - ArenaCentre).Length():F1} m from the cave's middle): he goes over onto his back");
        PushAfterCurrent(NerveCaveCrash);
    }
    private void SpinEnd()
    {
        SmsCaveSandFx.SpinDustOn(_spinDust, false);
        DropShadow();
        _whirlWind = 0f; _whirlSmear = 0f; _spinCoil = 0f;      // 357: the whirl is gone with the spin (his lean leaves him over the next ticks: MoveObjectPre)
    }

    // ------------------------------------------------------------------------------------------------------------------ 353: the cages
    /// <summary>His cages are made (once, the first time they are wanted): under the sand, each with its prisoner beside it. They are
    /// the level's, not his: one that is burst outlives him while its prisoner leaps to the ledge.</summary>
    private void EnsureCages()
    {
        if (_cagesMade || !IsInsideTree()) return;
        _cagesMade = true;
        PackedScene prisoner = CagesEmpty ? null : CagePrisoner ?? _prisonerDefault ?? (ResourceLoader.Exists(DefaultPrisoner) ? GD.Load<PackedScene>(DefaultPrisoner) : null);
        if (!CagesEmpty && prisoner == null) GD.PushWarning($"[SMS petey cave] {Name}: nobody to shut in his cages (CagePrisoner is empty and {DefaultPrisoner} is missing): they are empty");
        int n = Math.Clamp(Cages, 1, _cages.Length);
        for (int i = 0; i < n; i++)
        {
            var cage = new SmsPeteyCage { Name = i == 0 ? "PeteyCageRight" : "PeteyCageLeft", Boss = this, PrisonerScene = prisoner, FloorY = _floorY, ArenaCentre = ArenaCentre,
                PerchRadius = CagePerchRadius, Perches = _perches, DebugPrint = DebugPrint };
            FxParent.AddChild(cage);
            // (a cage that stands in the sand is solid to Mario, never to him)
            if (cage.SolidBody != null) { AddCollisionExceptionWith(cage.SolidBody); cage.SolidBody.AddCollisionExceptionWith(this); }
            _cages[i] = cage;
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: his {n} cage(s) made, {(prisoner != null ? "a prisoner in each" : "empty")}");
    }
    /// <summary>His i-th cage is still whole (0 his right, 1 his left).</summary>
    private bool CageInPlay(int i) => CageAt(i) is SmsPeteyCage c && c.Now != SmsPeteyCage.State.Broken;
    /// <summary>A cage's clips are written for his right one (1) and mirrored for his left (-1).</summary>
    private static float CageSide(int i) => i == 0 ? 1f : -1f;
    /// <summary>The way that lies <paramref name="deg"/> round from the way <paramref name="yaw"/> faces, on the sand's plane (+ = to his left).</summary>
    private static Vector3 BearingFrom(float yaw, float deg) { float y = Mathf.DegToRad(yaw + deg); return new Vector3(MathF.Sin(y), 0f, MathF.Cos(y)); }
    private Vector3 OnFloor(Vector3 p) => new(p.X, _floorY, p.Z);
    /// <summary>The tip of the leaf his i-th cage hangs from, in the world, as his clip has it now.</summary>
    private Vector3 LeafTip(int i)
    {
        int bone = i == 0 ? _tipBoneR : _tipBoneL;
        if (_caveSkel != null && bone >= 0) return _caveSkel.GlobalTransform * _caveSkel.GetBoneGlobalPose(bone).Origin;
        return GlobalPosition + Vector3.Up * 5.7f + BearingFrom(_yaw, -90f * CageSide(i)) * 4.6f;
    }
    /// <summary>The clip just set runs faster with the rounds, as all of his attacks from the air do.</summary>
    private void Hasten() { if (_anim != null) _anim.SpeedScale *= Haste; }
    /// <summary>A cage hangs from its leaf: its middle under the leaf's tip, coming after it a little late (it swings), its knot to the tip.</summary>
    private void CageHang(int i, float follow = 0.1f)
    {
        if (CageAt(i) is not SmsPeteyCage cage) return;
        Vector3 tip = LeafTip(i);
        _cageAt[i] = _cageAt[i].Lerp(tip + Vector3.Down * (CageHangVine + SmsPeteyCage.Height * 0.5f), follow);
        Vector3 up = tip - _cageAt[i];
        cage.Carry(_cageAt[i], up.LengthSquared() > 0.01f ? up : Vector3.Up);
        cage.VineFrom(tip, 0.05f);
    }
    /// <summary>Every cage he has up hangs from its leaf, but the one he is doing something with (<paramref name="but"/>; -1 = none).</summary>
    private void HangCages(int but)
    {
        for (int i = 0; i < _cages.Length; i++) if (i != but && _cageUp[i] && CageAt(i) is SmsPeteyCage c && c.Now == SmsPeteyCage.State.Held) CageHang(i);
    }
    private void CageStand()
    {
        _cagePhase = 2; _cageT = 0; _cageNow = -1;
        SetBckBlend(BckCaveCageHold, 0.12f); Hasten();
    }
    /// <summary>Where a cage is in its sweep, <paramref name="deg"/> round from the way he faced as it began: CageReach from where he
    /// stands, just over the sand; and how it lies there -- along its vine, its knot to him.</summary>
    private Vector3 SweepPoint(float deg) => _sweepSpot + BearingFrom(_sweepYaw, deg) * CageReach + Vector3.Up * (SmsPeteyCage.Radius + CageSkim);
    private Vector3 SweepUp(float deg) => (-BearingFrom(_sweepYaw, deg) + Vector3.Up * 0.12f).Normalized();
    /// <summary>A sweep begins with his i-th cage: where he stands and the way he faces are fixed from here (the mark on the sand does
    /// not move), and how far round the cage can go before something upright stops it is found now, so that the mark ends there.</summary>
    private void BeginSweep(int i)
    {
        float s = CageSide(i);
        _cageNow = i; _cagePhase = 3; _sweepHit = false; _sweepCut = false;
        _sweepYaw = _yaw; _sweepSpot = FloorSpot;
        _sweepFrom = s * CaveClipMarks.SweepFrom; _sweepTo = s * CaveClipMarks.SweepTo;
        _sweepStop = SweepStopsAt(out _cutAt);
        _sweepWas = _sweepFrom;
        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
        SetBckBlend(BckCaveCageSwing + i, 0.12f); Hasten();
        if (_sweepMark == null || !IsInstanceValid(_sweepMark)) _sweepMark = SmsCaveSandFx.SweepMark(FxParent);
        _markStrength = 0f;
        CageSweeps++;
        PlaySe(SpinSe, -2f, 0.9f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WINDS UP A SWEEP with his {(i == 0 ? "right" : "left")} cage, from {_sweepFrom:F0} to {_sweepStop:F0} degrees round (of {_sweepTo:F0})");
    }
    /// <summary>What of the map his bodies, Mario, his piranhas and his cages are not: the things a ray of his must not stop at.</summary>
    private Godot.Collections.Array<Rid> NotTheMap()
    {
        var skip = new Godot.Collections.Array<Rid> { GetRid() };
        if (_mario != null && IsInstanceValid(_mario)) skip.Add(_mario.GetRid());
        if (_headBlock != null) skip.Add(_headBlock.GetRid());
        if (_bodyNode != null) skip.Add(_bodyNode.GetRid());
        if (_headNode != null) skip.Add(_headNode.GetRid());
        if (_flyHit != null) skip.Add(_flyHit.GetRid());
        foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p)) skip.Add(p.GetRid());
        foreach (SmsPeteyCage c in _cages) if (c != null && IsInstanceValid(c) && c.SolidBody != null) skip.Add(c.SolidBody.GetRid());
        return skip;
    }
    /// <summary>How far round the sweep's cage can go: to its end, or to where something upright -- the ledge's face, a trunk, a stone --
    /// stands within its reach (a ray every three degrees, a little over a metre up, from near his feet out to the band's rim), less
    /// the cage's own width. <paramref name="at"/>: where that is.</summary>
    private float SweepStopsAt(out Vector3 at)
    {
        at = Vector3.Zero;
        var skip = NotTheMap();
        var space = GetWorld3D().DirectSpaceState;
        float way = MathF.Sign(_sweepTo - _sweepFrom), half = Mathf.RadToDeg(MathF.Asin(SmsPeteyCage.Radius / CageReach));
        Vector3 eye = _sweepSpot + Vector3.Up * 1.2f;
        for (float b = _sweepFrom; way > 0f ? b <= _sweepTo : b >= _sweepTo; b += 3f * way)
        {
            Vector3 d = BearingFrom(_sweepYaw, b);
            var ray = PhysicsRayQueryParameters3D.Create(eye + d * CageInner, eye + d * (CageReach + CageBandHalf), 1);
            ray.Exclude = skip;
            var hit = space.IntersectRay(ray);
            if (hit.Count == 0 || MathF.Abs(((Vector3)hit["normal"]).Y) >= 0.7f) continue;
            at = (Vector3)hit["position"];
            float stop = b - way * half;
            return way > 0f ? MathF.Max(stop, _sweepFrom) : MathF.Min(stop, _sweepFrom);
        }
        return _sweepTo;
    }
    /// <summary>The sweep's mark on the sand: the slice the cage will run through, to where it will stop.</summary>
    private void SweepMarkShow()
    {
        SmsCaveSandFx.SweepMarkSet(_sweepMark, _sweepSpot, _sweepYaw, CageReach + CageBandHalf, CageInner, CageReach - CageBandHalf, _sweepFrom, _sweepStop, _markStrength);
    }
    /// <summary>The sweep goes by Mario: between <paramref name="was"/> and <paramref name="now"/> (degrees round) it has passed where he
    /// stands. Nearer than the band it is the VINE, low over the sand: it trips him unless his feet are CageVineClear over it. In the
    /// band it is the CAGE: only CageClear clears that. Hurt, he is thrown the way it was going. Once a sweep.</summary>
    private void SweepHitsMario(float was, float now)
    {
        if (_sweepHit || _mario == null || !IsInstanceValid(_mario)) return;
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition, to = Flat(m - _sweepSpot);
        float far = to.Length();
        if (far < CageInner || far > CageReach + CageBandHalf) return;
        bool cage = far >= CageReach - CageBandHalf;
        float wide = Mathf.RadToDeg((cage ? SmsPeteyCage.Radius + 0.4f : 0.6f) / far), at = AngleDiff(YawOf(to), _sweepYaw);
        if (at < MathF.Min(was, now) - wide || at > MathF.Max(was, now) + wide) return;
        if (m.Y - _floorY >= (cage ? CageClear : CageVineClear)) return;              // it goes under him
        Vector3 along = BearingFrom(_sweepYaw, now + 90f * MathF.Sign(_sweepTo - _sweepFrom));
        int hp = _mario.SmsHP;
        _mario.TakeDamage(m - along, DamageProfile);
        if (_mario.SmsHP >= hp) return;                                               // (he cannot be hurt just now -- a hit a moment ago: it goes by him)
        _sweepHit = true;
        if (cage) CageHits++; else CageVineHits++;
        _mario.SmsThrowMario(along + Vector3.Up * 0.7f, CageThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE {(cage ? "CAGE" : "VINE")} CATCHES Mario {far:F1} m from him, his feet {m.Y - _floorY:F2} m over the sand (HP {_mario.SmsHP})");
    }
    /// <summary>The furrow a cage ploughs as it runs along the sand, on or off.</summary>
    private void CageTrail(int i, bool on)
    {
        if (on && SandFx && (_cageTrail[i] == null || !IsInstanceValid(_cageTrail[i])))
        {
            // (it rides a point of its own, upright at the cage's middle: the cage itself lies on its side as it runs)
            _cageRider[i] = new Node3D { Name = $"CageFurrow{i}", TopLevel = true };
            AddChild(_cageRider[i]);
            _cageRider[i].GlobalPosition = _cageAt[i];
            _cageTrail[i] = SmsCaveSandFx.Trail(_cageRider[i], SmsPeteyCage.Radius + CageSkim);
        }
        if (_cageTrail[i] != null && IsInstanceValid(_cageTrail[i])) _cageTrail[i].Emitting = on;
    }
    /// <summary>The smash begins with his i-th cage.</summary>
    private void BeginSmash(int i)
    {
        _cageNow = i; _cagePhase = 6; _smashLocked = false;
        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
        _smashAt = SmashTarget();
        SetBckBlend(BckCaveCageSmash + i, 0.12f); Hasten();
        if (_smashBlot == null || !IsInstanceValid(_smashBlot)) _smashBlot = SmsCaveSandFx.Blot(FxParent, 0.3f);
        CageSmashes++;
        PlaySe(SpinSe, 0f, 0.8f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: LIFTS his {(i == 0 ? "right" : "left")} cage for the smash");
    }
    /// <summary>Where the smash is aimed: where Mario stands -- no nearer him than 6 m, no farther than the vine reaches, and on the
    /// sand clear of the ledge.</summary>
    private Vector3 SmashTarget()
    {
        Vector3 m = _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : FloorSpot + Fwd * 8f;
        Vector3 to = Flat(m - FloorSpot);
        Vector3 p = FloorSpot + (to.LengthSquared() > 0.01f ? to.Normalized() : Fwd) * Mathf.Clamp(to.Length(), 6f, CageReach + 1f);
        Vector3 out0 = Flat(p - ArenaCentre);
        if (out0.Length() > CageSmashMostOut) p = ArenaCentre + out0.Normalized() * CageSmashMostOut;
        return new Vector3(p.X, _floorY, p.Z);
    }
    /// <summary>The dark patch where the cage will come down: it grows and darkens as the cage comes (as a lobbed rock's does); its
    /// edge is where it hurts.</summary>
    private void SmashBlotShow(float k)
    {
        if (_smashBlot == null || !IsInstanceValid(_smashBlot)) return;
        k = Mathf.Clamp(k, 0f, 1f);
        _smashBlot.GlobalPosition = _smashAt + Vector3.Up * SmsCaveSandFx.BlotLift;
        _smashBlot.Scale = Vector3.One * (2f * CageSmashRadius / SmsCaveSandFx.BlotEdge * (0.55f + 0.45f * k));
        SmsCaveSandFx.BlotAlpha(_smashBlot, 0.72f + 0.23f * k);
    }
    /// <summary>The cage has come down: Mario under it is hurt and thrown clear, the sand flies, and it is FAST in the sand -- solid, and
    /// his to haul at (the opening). FLUDD says so the first time.</summary>
    private void CageLanded(int i)
    {
        _cagePhase = 8; _cageT = 0;
        if (_smashBlot != null && IsInstanceValid(_smashBlot)) { _smashBlot.QueueFree(); _smashBlot = null; }
        Vector3 spot = _smashAt, toHim = Flat(FloorSpot - spot);
        if (_mario != null && IsInstanceValid(_mario) && _mario.stateOfMario != Mario.MarioState.dead)
        {
            Vector3 m = _mario.GlobalPosition, off = Flat(m - spot);
            float far = off.Length();
            Vector3 away = far > 0.05f ? off / far : -toHim.Normalized();
            bool under = far <= CageSmashRadius && m.Y - _floorY < 2.6f;
            if (under && _mario.stateOfMario != Mario.MarioState.hurt)
            {
                int hp = _mario.SmsHP;
                _mario.TakeDamage(spot, DamageProfile);
                if (_mario.SmsHP < hp) { CageSmashHits++; _mario.SmsThrowMario(away + Vector3.Up * 0.8f, CageThrowSpeed, this); }
            }
            // (never left standing inside what is about to be solid)
            if (far < SmsPeteyCage.Radius + 0.6f && m.Y - _floorY < SmsPeteyCage.Height) _mario.MoveAndCollide(away * (SmsPeteyCage.Radius + 0.7f - far));
        }
        CageAt(i)?.Stick(spot, toHim);
        CagesStuck++;
        if (SandFx) SmsCaveSandFx.Sandy(FxParent, spot, 1.7f, 130);
        PlaySe(CageSmashSe); PlaySe(CageStickSe, 2f, 0.8f); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
        if (!string.IsNullOrEmpty(HintCage) && (CageHintsSaid == 0 || (HintAgainAfterMisses > 0 && _missedCages >= HintAgainAfterMisses)))
        {
            CageHintsSaid++; _missedCages = 0;
            _boxes.Enqueue(HintCage);
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS CAGE IS FAST IN THE SAND at {spot} ({toHim.Length():F1} m from him), its top {CageTopOf(i):F1} m up");
    }
    /// <summary>He lets his cages go: the sand takes every one that is out of it, and the marks go.</summary>
    private void CageLetGo()
    {
        _cagePhase = 9; _cageT = 0; _cageNow = -1;
        CageMarksOff();
        TakeCagesBack();
        SetBckBlend(BckCaveCageHold, 0.2f);
    }
    private void TakeCagesBack()
    {
        for (int i = 0; i < _cages.Length; i++)
        {
            CageTrail(i, false);
            if (CageAt(i) is not SmsPeteyCage c) continue;
            if (c.Now == SmsPeteyCage.State.Held || c.Now == SmsPeteyCage.State.Stuck || c.Now == SmsPeteyCage.State.Lying || c.Now == SmsPeteyCage.State.Falling) { c.SinkAway(); CagesTakenBack++; }
            _cageUp[i] = false;
        }
    }
    private void CageMarksOff()
    {
        _markStrength = 0f;
        if (_sweepMark != null && IsInstanceValid(_sweepMark)) { _sweepMark.QueueFree(); }
        _sweepMark = null;
        if (_smashBlot != null && IsInstanceValid(_smashBlot)) { _smashBlot.QueueFree(); }
        _smashBlot = null;
    }
    /// <summary>The cages, each physics frame. When he is no longer at them -- not in the attack, nor going over or lying on his back
    /// after one was burst under his hauling -- the sand takes back whatever of them is out of it. A cage that hangs from his leaf
    /// keeps Mario out of itself (he is moved aside as a body is; it does not hurt); the one he is smashing down does not.</summary>
    private void CageTick()
    {
        if (!_cagesMade) return;
        bool mine = _cur >= NerveCaveHidden && _cur < NerveCaveHidden + CaveNames.Length;
        bool ending = _cur == NervePreDie || _cur == NerveDieBP;     // (360: his end has burst them; they are not his to take back or haul at)
        bool atThem = !ending && (_cur == NerveCaveCages || _cur == NerveCaveCrash || (_cageDown && !mine));
        if (!atThem)
        {
            _cageDown = false;
            if (!ending) { TakeCagesBack(); CageMarksOff(); }
            return;
        }
        if (_mario == null || !IsInstanceValid(_mario) || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition;
        // (not the one he is smashing down: that one is meant to come down ON Mario -- in its last three frames this rule shoved a
        // Mario who stood on its mark 0.75 m aside, found by 353's drive)
        int smashing = _cur == NerveCaveCages && (_cagePhase == 6 || _cagePhase == 7) ? _cageNow : -1;
        for (int i = 0; i < _cages.Length; i++)
        {
            SmsPeteyCage c = _cages[i];
            if (i == smashing || c == null || !IsInstanceValid(c) || c.Now != SmsPeteyCage.State.Held || c.UpAxis.Y < 0.8f) continue;
            Vector3 mid = c.Centre, off = Flat(m - mid);
            float far = off.Length(), reach = SmsPeteyCage.Radius + CageKeepOff;
            if (far >= reach || m.Y > mid.Y + SmsPeteyCage.Height * 0.5f || m.Y + 2.1f < mid.Y - SmsPeteyCage.Height * 0.5f) continue;
            _mario.MoveAndCollide((far > 0.05f ? off / far : Fwd) * MathF.Min(reach - far, 0.25f));
        }
    }
    /// <summary>Mario's ground pound has landed on the top of a cage that stands in the sand: it BURSTS and whoever was in it is out.
    /// If it is the one he is hauling at, it gives way under him: he goes over backward onto his back (NerveCaveCrash, then the game's
    /// tumble with his navel open), and the other cage falls from his leaf.</summary>
    private void CagePoundCheck()
    {
        if (!_cagesMade || _cagePoundCounted || _mario == null) return;
        Vector3 m = _mario.GlobalPosition;
        for (int i = 0; i < _cages.Length; i++)
        {
            if (CageAt(i) is not SmsPeteyCage c || !c.Solid) continue;
            Vector3 top = c.Top;
            if (m.Y - top.Y < -1.3f || m.Y - top.Y > 1.0f || new Vector2(m.X - top.X, m.Z - top.Z).Length() > SmsPeteyCage.Radius + 0.6f) continue;
            _cagePoundCounted = true;
            bool hauling = _cur == NerveCaveCages && _cagePhase == 8 && i == _cageNow;
            Vector3 spot = OnFloor(c.Foot);
            _mario.StompBounce();                               // off its top, as off anything he stomps
            BurstCage(i, true);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: A POUND ON HIS CAGE at {spot}: it bursts{(hauling ? " under his hauling -- he goes over onto his back" : "")}");
            if (!hauling) return;
            for (int j = 0; j < _cages.Length; j++) if (j != i && CageAt(j) is SmsPeteyCage other && other.Now == SmsPeteyCage.State.Held) other.Drop();
            CageMarksOff();
            Vector3 toCage = Flat(spot - FloorSpot);
            _spinDir = toCage.LengthSquared() > 0.01f ? toCage.Normalized() : Fwd;     // he was pulling AWAY from it: that is the way he goes over
            _crashAt = spot; _crashChips = false; _crashDownSeconds = CageDownSeconds; _cageDown = true;
            _stack.Clear(); SetNext(NerveCaveCrash);
            return;
        }
    }
    /// <summary>A cage bursts open (Mario's pound, or Petey's end): its prisoner, if it has one, is out and on his way to the ledge.</summary>
    private void BurstCage(int i, bool cheer)
    {
        if (CageAt(i) is not SmsPeteyCage c || c.Now == SmsPeteyCage.State.Broken) return;
        CageTrail(i, false);
        Node3D prisoner = c.Prisoner;
        c.Burst(cheer);
        CagesBurst++; _cageUp[i] = false;
        if (prisoner != null && IsInstanceValid(prisoner)) { PrisonersFreed++; _freed.Add(prisoner); }
        PlaySe(CageBreakSe); Shake(ShakeGetUp); RumblePad(1);
    }
    /// <summary>A freed prisoner has come down on the ledge (his cage says so).</summary>
    public void PrisonerDown(SmsPeteyCage cage) => PrisonersSettled++;
    /// <summary>His end: every cage he has had up out of the sand bursts where it is (one the sand had taken comes up to), and its
    /// prisoner is free; one he never hauled up is simply gone.</summary>
    private void FreeCages()
    {
        CageMarksOff();
        for (int i = 0; i < _cages.Length; i++)
        {
            if (CageAt(i) is not SmsPeteyCage c || c.Now == SmsPeteyCage.State.Broken) continue;
            if (c.EverHauled) BurstCage(i, false); else { c.QueueFree(); _cages[i] = null; }
        }
    }

    // ------------------------------------------------------------------------------------------------------------------ FLUDD's two boxes
    /// <summary>FLUDD's two lines, queued: the first box, and when it has closed the second (HintTick).</summary>
    private void SayHeadHint()
    {
        HeadHintsSaid++;
        if (!string.IsNullOrEmpty(HintSameTrick)) _boxes.Enqueue(HintSameTrick);
        if (!string.IsNullOrEmpty(HintGoForHead)) _boxes.Enqueue(HintGoForHead);
    }
    /// <summary>One box at a time on the HUD's balloon: a box is held HintBoxSeconds (it does not close by itself: the balloon's own hold is the game's
    /// second), closed, and the next goes up when the balloon is free. With no balloon in the scene the lines are printed.</summary>
    private void HintTick(float dt)
    {
        if (!_boxUp && _boxes.Count == 0) return;
        var balloon = HintBalloon();
        if (_boxUp)
        {
            _boxLeft -= dt;
            bool mine = balloon != null && balloon.IsShowing && balloon.CurrentText == _boxText;
            if (mine && _boxLeft > 0f) return;
            if (mine) balloon.Hide();
            _boxUp = false;
            return;
        }
        string text = _boxes.Peek();
        if (balloon == null)
        {
            _boxes.Dequeue(); HintsShown++; LastHint = text;
            GD.Print($"[SMS petey cave] balloon (no SmsHintBalloon in the scene): {text}");
            return;
        }
        if (balloon.IsShowing || !balloon.Show(text, 1, false)) return;               // the box before is still closing, or another's is up: this one waits
        _boxes.Dequeue();
        _boxUp = true; _boxText = text; _boxLeft = HintBoxSeconds; HintsShown++; LastHint = text;
    }
    private void CloseHintBoxes()
    {
        _boxes.Clear();
        if (!_boxUp) return;
        _boxUp = false;
        var balloon = HintBalloon();
        if (balloon != null && balloon.IsShowing && balloon.CurrentText == _boxText) balloon.Hide();
    }

    // ------------------------------------------------------------------------------------------------------------------ 362: his hanging head
    /// <summary>The block leaves his mouth for its place high over Mario, the small piranha's head tucked under it (SmsPeteyHangHead:
    /// the level's child, it runs itself and tells him of each pass, each hit and its end). The line it will swing along lies across
    /// the way from him to Mario, so that Mario sees it from the side and it goes by between the two of them.</summary>
    private void SpitBlock()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        Vector3 from = MouthSpot(), m = _mario.GlobalPosition, toMario = Flat(m - GlobalPosition);
        float yaw = Wrap360((toMario.LengthSquared() > 0.25f ? YawOf(toMario) : _yaw) + 90f);
        _hang = new SmsPeteyHangHead { Name = "PeteyHangHead", Boss = this, Mario = _mario, FloorY = _floorY, RoomCentre = ArenaCentre, BlockSize = HangBlockSize,
            PivotHeight = HangBlockHeight, HeadRadius = HangHeadRadius, HurtRadius = HangHurtRadius, Skim = HangSkim, SwingDeg = HangSwingDeg,
            SwingSeconds = HangSwingSeconds / Haste, FlySeconds = HangBlockSeconds / Haste, FollowSpeed = HangFollowSpeed * Haste, TurnDegPerSecond = HangTurnDegPerSecond,
            Room = HangRoom, ThrowSpeed = HangThrowSpeed, Swings = RoundNow >= 3 ? HangSwingsLast : HangSwings };
        FxParent.AddChild(_hang);
        _hang.Spit(from, new Vector3(m.X, _floorY, m.Z), yaw);
        PlaySe(HangSpitSe);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS HIS BLOCK UP from {from}, for {HangBlockHeight:F1} m over the sand over {_hang.Foot}; its head will swing {_hang.Swings} time(s) along {_hang.Way}, a pass in {_hang.SwingSeconds:F2} s (round {RoundNow})");
    }
    /// <summary>His hanging head is called back, if there is one: its tongue pulls it up into its block and both burst (it tells him
    /// when it is gone).</summary>
    private void HangOff()
    {
        if (_hang != null && IsInstanceValid(_hang)) _hang.Recall();
    }
    /// <summary>His hanging head has gone by the lowest point of its swing (it calls this).</summary>
    public void HangPassed(SmsPeteyHangHead head)
    {
        HangPasses++;
        PlaySe(HangSwingSe, -4f, 1.5f); RumblePad(0);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: his hanging head goes by, pass {head.Passes} of {head.Swings}, over {head.Foot}");
    }
    /// <summary>It has hurt Mario and thrown him (it calls this).</summary>
    public void HangHit(SmsPeteyHangHead head, Vector3 at)
    {
        HangHits++;
        Shake(ShakeLand); RumblePad(1);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS HANGING HEAD CATCHES Mario at {at}, {Flat(at - head.Foot).Length():F1} m from the spot under its block (HP {(_mario != null ? _mario.SmsHP : 0)})");
    }
    /// <summary>It is gone: pulled back up into its block, and both burst (it calls this).</summary>
    public void HangEnded(SmsPeteyHangHead head)
    {
        HangsEnded++;
        PlaySe(HangBurstSe, -5f, 2.1f); Shake(ShakeTumble); RumblePad(0);
        if (head == _hang) _hang = null;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: his hanging head is back in its block and both burst, after {head.Passes} pass(es); it hurt Mario {head.Hits} time(s)");
    }

    // ------------------------------------------------------------------------------------------------------------------ helpers
    private Node FxParent => GetTree().CurrentScene ?? GetParent();
    private Vector3 FloorSpot => new(GlobalPosition.X, _floorY, GlobalPosition.Z);
    /// <summary>The way he faces, on the sand's plane.</summary>
    private Vector3 Fwd => new(MathF.Sin(Mathf.DegToRad(_yaw)), 0f, MathF.Cos(Mathf.DegToRad(_yaw)));
    private Vector3 CapSpot => FloorSpot + Fwd * CapAhead;
    private Vector3 HeadSpot => FloorSpot + Fwd * HeadAhead;
    private Vector3 BiteSpot => FloorSpot + Fwd * BiteAhead;
    private static Vector3 Flat(Vector3 v) => new(v.X, 0f, v.Z);
    private void SetHeight(float overFloor) { Vector3 p = GlobalPosition; p.Y = _floorY + overFloor; GlobalPosition = p; }
    private void Turn(float goalYaw, float degPerTick) => _yaw = Wrap360(_yaw + Mathf.Clamp(AngleDiff(goalYaw, _yaw), -degPerTick, degPerTick));
    private void TurnToMario(float degPerTick)
    {
        Vector3 to = MarioPos() - Pos(); to.Y = 0f;
        if (to.LengthSquared() > 1f) Turn(YawOf(to), degPerTick);
    }
    /// <summary>Off the base's binder: no gravity, and the base's physics step neither snaps him to the floor nor lands him (FlyBind) -- he is
    /// where the nerve puts him. (Without FlyBind a take-off from the ground was snapped back onto it every frame: he never left.)</summary>
    private void OffBinder() { _offBinder = true; _noBind = true; _airborne = true; _vel = Vector3.Zero; }
    private bool _offBinder;
    protected override bool FlyBind => _offBinder;
    private void Shake(SmsCameraShakeMode mode) { if (mode != null) SmsCameraShake.Current?.StartMode(mode, 1f); }
    private void PlaySe(string se) { if (!string.IsNullOrEmpty(se)) SoundNode?.Play(se); }
    /// <summary>The same, louder or softer by <paramref name="db"/> and at <paramref name="pitch"/> times its own pitch.</summary>
    private void PlaySe(string se, float db, float pitch) { if (!string.IsNullOrEmpty(se)) SoundNode?.Play(se, db, pitch); }
    private float _moundSize = 1f;
    private void SandBurst(float size, int clumps) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, FloorSpot, size, clumps); }
    /// <summary>His walkable body (the game's col_body) to Mario: out of play in the air and under the sand.</summary>
    private void SolidBody(bool on) { if (_bodyNode != null) _bodyNode.CollisionLayer = on ? _bodyLayer : 0u; }
    /// <summary>The game's head hit body (HeadPart, at col_head) to the hose: his while he is out of the sand; stuck, the drops are the head ball's.</summary>
    private void SprayHead(bool on) { if (_headNode != null) _headNode.CollisionLayer = on ? SmsHiddenCoin.HideLayer : 0u; }
    private void SetBuried(bool on) { _buried = on; SprayHead(!on && _model != null && _model.Visible); }
    private void ShowModel() { if (_model != null) _model.Visible = true; SprayHead(!_buried); }
    private void HideUnder()
    {
        if (_model != null) _model.Visible = false;
        SolidBody(false); SprayHead(false);
        CollisionMask = 0; OffBinder(); Weak = WeakPoint.None; _buried = false; _block = BlockKind.None; _solidPending = false; _tunnel = false;
        DropShadow();
        SetHeight(-RiseDepth);
    }
    private void StartMusic()
    {
        _musicStarted = true;
        if (_intro != null && IsInstanceValid(_intro) && _intro.ReleaseMusic()) return;
        if (StageMusic != null && IsInstanceValid(StageMusic) && !StageMusic.Playing) StageMusic.Play();
    }

    /// <summary>The heap of sand round his neck: it rises as his head comes up and sinks away when he leaves.</summary>
    private void MoundTick(float dt)
    {
        if (_mound == null) return;
        // (352: no heap while his pit is open -- the sand runs IN there)
        float want = SandMound && (_buried || _tunnel) && !(_cur == NerveCavePit && _pitPhase < 2) ? 1f : 0f;
        _moundNow = Mathf.MoveToward(_moundNow, want, dt * (want > _moundNow ? 2.2f : 3.5f));
        // (351: under the sand on his way after a dive the heap over him is a smaller one, and it runs across the floor with him)
        _moundSize = Mathf.MoveToward(_moundSize, _tunnel && !_buried ? 0.62f : 1f, dt * 1.6f);
        _mound.Visible = _moundNow > 0.01f;
        if (!_mound.Visible) return;
        float r = 4.4f * _moundSize * (0.55f + 0.45f * _moundNow);
        float h = 0.8f * (0.6f + 0.4f * _moundSize) * _moundNow;
        _mound.GlobalTransform = new Transform3D(Basis.FromScale(new Vector3(r, h, r)), new Vector3(GlobalPosition.X, _floorY - 0.03f, GlobalPosition.Z));
    }

    /// <summary>The ball at his head in the sand: the cap's while he is dazed, his whole head's while he is awake, none while he moves between the
    /// two, is hit, or leaves. The hose meets it at once (the roar's water); it is made SOLID to Mario once he is clear of it -- never switched on
    /// round him.</summary>
    private void HeadBlockTick()
    {
        if (_headBlock == null) return;
        if (!_buried || _block == BlockKind.None) { _headBlock.CollisionLayer = 0; _blockOn = BlockKind.None; return; }
        bool cap = _block == BlockKind.Cap, gape = _block == BlockKind.Gape;
        float r = cap ? CapBallRadius : gape ? GapeBallRadius : HeadBallRadius;
        Vector3 centre = gape ? PitSpot - Fwd * GapeBallBack + Vector3.Up * GapeBallY : (cap ? CapSpot : HeadSpot) + Vector3.Up * (cap ? CapBallY : HeadBallY);
        if (_blockOn != _block) { _blockOn = _block; _headBall.Radius = r; _headBlock.CollisionLayer = SmsHiddenCoin.HideLayer; }
        _headBlock.GlobalPosition = centre;
        if (gape) return;                                       // (352: gaping, the ball is the hose's only -- Mario is drawn INTO that mouth, not stopped at it)
        if ((_headBlock.CollisionLayer & 1u) != 0 || _mario == null) return;
        if ((_mario.GlobalPosition + Vector3.Up * 0.9f - centre).Length() > r + 0.75f) _headBlock.CollisionLayer = 1u | SmsHiddenCoin.HideLayer;
    }
}

/// <summary>SMS 348 / 349: the cave's Petey's head in the sand as Mario and the hose meet it -- a ball on the map's layer he cannot run through and can
/// stand on, and on the hose's own layer: it hands each of FLUDD's drops to the head (<see cref="SmsBossPakkun.HeadSprayed"/>). Built, sized and
/// moved by <see cref="SmsPeteyCaveBoss"/>.</summary>
public partial class SmsPeteyCaveHeadBlock : StaticBody3D, ISmsSprayTarget
{
    public SmsPeteyCaveBoss Boss;
    public int Hits { get; private set; }
    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Boss != null && IsInstanceValid(Boss) && Boss.HeadSprayed(hitPos);
    }
}

/// <summary>SMS 348: the body FLUDD's drops meet while the cave's Petey hovers -- his legs to his chest, on the hose's own layer (the hidden coins'
/// HideLayer, as his head's hit body is), so Mario passes through it. Built and moved by <see cref="SmsPeteyCaveBoss"/>; a drop on it is his FlySprayed.</summary>
public partial class SmsPeteyCaveFlyHit : AnimatableBody3D, ISmsSprayTarget
{
    public SmsPeteyCaveBoss Boss;
    public int Hits { get; private set; }
    public bool SmsSprayedByWater(Vector3 hitPos)
    {
        Hits++;
        return Boss != null && IsInstanceValid(Boss) && Boss.FlySprayed(hitPos);
    }
}
