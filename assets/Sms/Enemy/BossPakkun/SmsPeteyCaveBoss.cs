using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 348 to 386: PETEY PIRANHA IN HIS CAVE -- the REMADE fight's loop (NOT the game's), on the game's Petey (<see cref="SmsBossPakkun"/>: his model, his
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
///      COME (358: the blocks, and the two dives; 363: the row high in the arena, the flips, the rocks everywhere; 366: quick --
///      17 and 20 have what Jaysonn asked and what it was before). HE CALLS UP WOODEN BLOCKS, a row of DiveBlocks side by side
///      (the game's own wooden cube), HIGH IN THE ARENA: its top DiveBlockHeight over the sand, DiveBlockAway from Mario where
///      the player is looking, lying across his view. He is already flying up onto its middle as it comes, is on it for
///      DiveRowSeconds, and LEAPS OFF IT AT MARIO -- the whole row bursts under his push -- turn about, the flips first:
///      THE FRONT FLIPS -- curled up, he goes head over heels DiveFlips times and a half, all the way down to the sand: ROCKS
///      EVERYWHERE will come.
///      THE SAILOR DIVE -- stiff as a pole, his leaves pinned to his sides, he goes up and tips over once: ONE rock will come, HUGE
///      (371: 25; 378: bigger again, and no lane: 31) and fast, ROLLING along the sand at where Mario will be: GET OUT OF ITS WAY
///      (it is 2 x AimedRockRadius tall, too tall to jump), or be on the ledge, back from its edge, where it bounces (30).
///      Either way he goes into the sand head first, DiveLandShort short of where Mario stood as he leapt (AimedLandShort after
///      a sailor dive), on a dark patch that lies there from his leap on; a Mario within DiveLandRadius of it is hurt and
///      thrown clear. AS HIS HEAD MEETS THE SAND THE ROCKS COME OUT OF IT (SmsPeteyRock). After the flips all of them at once,
///      each LOBBED onto a dark patch on the ground: the first where Mario is, DiveRocks - 1 on a ring round that spot, and
///      DiveRocksWide more all over the cave (DiveRocksLast and DiveRocksWideLast in round 3) -- step out from under a patch,
///      into the clear between them. After the sailor dive the one, rolling. And there he comes up OUT OF BREATH: stuck and
///      dazed for DiveBreathSeconds -- the pound's opening, without FLUDD.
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
///  11. THE CAGES (353; Brawl's Petey holds a cage in each hand. 365: HE THROWS THEM -- see 19; 353's smash is gone, and its low
///      sweep came back with 381: see 34). From round CagesFromRound it is one of his attacks from the air (12). He comes down onto the sand, drives both
///      leaves into it and HAULS UP TWO CAGES woven of the cave's thorny vine (SmsPeteyCage), one of the island's people shut in
///      each (CagePrisoner: a Pianta) -- the tell. First (381) he GOES AFTER MARIO SWINGING THEM, CageSwings times (34).
///      Then he THROWS them, his right one and then his left: he rears back and swings
///      the cage up over him while a round dark patch on the sand shows where it will come down -- on Mario for the first; for
///      the next AHEAD OF HIS RUN, where he will be when it lands if he runs on as he is running -- and the patch follows
///      until the cage leaves his leaf. A patch held ahead of him is often out of the picture (he runs toward the camera, and
///      it lies some ten metres on): a dark LANE runs on the sand from his feet to it, and FLUDD says "He throws them where you
///      run! Keep turning!" the first time (HintThrow). It flies CageFlySeconds, its vine paying out after it, and comes down on its patch (it
///      hurts CageLandRadius round it): be off it. And it KEEPS TUMBLING, end over end along the sand, at where Mario is as it
///      lands (CageTumbleSpeed, slowing to a stop in CageTumbleMetres, bending after him no faster than
///      CageTumbleTurnDegPerSecond): it takes one whose feet are under CageClear. KEEP RUNNING, and TURN when the second patch
///      runs out ahead of you. Anything upright in its way -- the ledge's face, a trunk, a stone, his other cage, he himself --
///      stops it there: on the ledge nothing of it reaches. Where it stops it rights itself and is FAST IN THE SAND (solid, its
///      top a jump high), still on its vine; when all are, he hauls at them, turn about, for CageStuckSeconds -- the opening:
///      A GROUND POUND ON THE TOP OF ONE BURSTS IT (from the moment it is fast: he need not be hauling yet).
///      Its prisoner is out, jumps for joy and leaps to the cave's ledge, where he dances; the vine gives under Petey and he
///      goes over ON HIS BACK, his navel open for CageDownSeconds (the spin's crash, then the game's tumble); a cage still in
///      his leaf, or in the air, falls where it is and stands in the sand. Not pounded, he lets go: the sand takes his cages
///      back and he takes off. A burst cage is gone for good: with one left he hauls up one and throws it at Mario; with none
///      the attack leaves his list. When he bursts, every cage he has had up bursts with him and whoever was in it is free.
///      FLUDD says what to do the first time a cage sticks (HintCage).
///  12. THE ROUNDS (354: the fight tuned round by round). A round is HitsPerRound hits taken off him (13), and each has its own way of bringing him
///      down, set by how long he hovers before he attacks (AttackAfterSeconds, AttackAfterSeconds2, AttackAfterSeconds3) against the 2.4 s
///      of water FLUDD needs. (382: the three waits are 4.0, 1.7 and 1.3 s; the numbers below are 354's.) ROUND 1 (4.5 s; the balls, the slam): FLUDD's -- a player who runs up to him as he stops and holds R has him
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
///      they leave him from 10 m (it was 1.2 s). (367 made them bigger and faster again: 21.)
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
///      and the line the head swings along -- 362: kept across the way from Petey to the block; 370: each pass has its own,
///      see 24 -- is marked on the sand by a long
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
///      from the row to the sand. THE ROCKS EVERYWHERE: 13 of them (18 in round 3) -- one on Mario, the ring round him, and 8
///      more (11) to even bearings all over the cave, 9.5 to 24 m from him, on the ledge's top where they reach it; no two
///      marks nearer than 5 m, so there is sand to stand on between them. (363 had him go along the row and off its end, on
///      under the sand to Mario, and up to his chin to spit them out of his mouth: 20 has what became of that.)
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
///  19. THE CAGES THROWN (365. Jaysonn's playtest: "the cages need a rework since its so easy to dodge we could have it be like he
///      throws them at mario? idk lets work shop it"; of the three ways offered him -- A he throws them, B two flails, C he drags
///      them -- "Build cages A: he throws them"). 353 had a low sweep with each cage, marked on the sand long before it came,
///      and then a smash within the vine's reach: both were walked away from. Now (11) each cage is THROWN, to anywhere on the
///      sand, onto a patch that is fixed only as the cage leaves his leaf; it tumbles on after Mario from where it lands; and
///      the second is thrown ahead of his run. Standing still is hit by the first; stepping off the patch and stopping is run
///      down by its tumbling; running straight on is hit by the second. The ledge is still out of their reach, and the opening
///      is as it was: pound a cage that is fast in the sand.
///  20. THE DIVE, QUICK (366. Jaysonn, having played 363's: "when petery dives he shoulding be walking up the blocks like stairs it
///      should just be the 3 blocks then his jumps off and when he hits the groud the rocks come out not later. should be
///      quick also"). 363's dive took nine and a half seconds from his calling the blocks to his last rock: he flew up to the
///      row's first block, hopped along all three, leapt off its end, went on under the sand for Mario, came up to his chin
///      and spat his rocks out one after another. Now (7) it is two and a half seconds to the rocks: the row comes up all but
///      at once while he is already flying up onto its MIDDLE (30 m a second); he is on it 0.4 s, turning to
///      Mario; he LEAPS OFF IT AT MARIO, the whole row bursting under him, up 0.6 s and down, turning over all the way; and AS
///      HIS HEAD MEETS THE SAND THE ROCKS COME OUT OF IT, there and then -- all thirteen at once after the flips, the one
///      after the sailor dive. He comes down 8 m short of where Mario stood as he leapt (12 m for the sailor dive: its rock
///      needs room), on a dark patch that shows the place from the leap on and whose edge is where his coming down hurts.
///      The game's camera follows him down and is level again as he hits. Gone with it: his going along the blocks, his way
///      under the sand to Mario, the sand's heaving before the one rock, and the clip spew.
///  21. THE GOOP BALLS BIGGER AGAIN, AND A LITTLE FASTER (367. Jaysonn, from the same playtest: "i feel like the goo balls need to
///      be bigger also and alittle faster"). BallRadius 2.4 m (it was 1.7), hurting within 4.4 m of where one lands (3.2), a
///      puddle 9.7 m wide (7); and a tenth of a second off every throw: 0.65 s from 10 m (0.75). The dodge is what it was:
///      each is sent at where Mario stands as it leaves his mouth, on a marked patch -- be off it.
///  22. GOOBLES AND PIRANHA PLANTS, AS IN THE NORMAL FIGHT (368. Jaysonn, from the same playtest: "and should spawn gooble and
///      prihrna plants like in the normal fight. fludd is mainly used in this fight to keep a hold on keeping the battle clean
///      and manageable"). THE GOOBLES are the level's: PeteyCave.tscn has the node GoopEnemies, an SmsPollutionSpawner as his
///      room has one, with the room's own rule -- every 2.5 s a point 2.7 to 13.4 m from Mario is picked, and if goop lies
///      there a Gooble pops up out of it. It stalks Mario and leaps at him; one that has leapt, or has lived out its 17 s,
///      bursts into a puddle 6.4 m wide, so goop left alone breeds more goop. Water melts one and leaves nothing; a stomp on
///      one with FLUDD's tank under half leaves a water bottle (the game's own). THE PIRANHA PLANTS: a goop ball that comes
///      down on the sand and misses Mario plants one of the game's fixed piranhas in its puddle (BallPiranhas; his seeds plant
///      them too: 8), at most MaxPiranhas in the cave. It comes up out of its goop when Mario is near and spits its three
///      seeds at him; water or a stomp ducks it under, it cleans its own spot, and it is cleared away. FLUDD says the game's
///      own line at the first puddle of the fight (the base's HintSludge). His body and the Goobles' pass through one another,
///      and his balls, rocks, seeds and cages do not stop at them (SmallFryTick); with his last hit point gone the spawners
///      are switched off and their Goobles go with him (StopSmallFry). So the goop is what FLUDD is for here, besides the
///      knock-down: hosed away, the fight is his attacks alone; left, the cave fills with Goobles and piranhas.
///  23. THE DIVE AND ITS ROCKS AT A NATURAL PACE (369. Jaysonn, the first time he saw 366's as it was built -- until then his
///      own scene had held the old numbers: "his dive rock attack can slow down it looks unnautral"). 366 had made it 2.4 s
///      from the call to the rocks by making every part of it as fast as it would go: up 13 m in 0.6 s, and down 16 m in
///      0.77 s by his body slam's weight, three times what took him up. Now each part moves as a heavy thing does, and it is
///      3.7 s: the blocks come one after another (DiveBlockEverySeconds 0.14); he flies up at 16 m a second
///      (DiveFlyUpSpeed); he is on the row 0.6 s (DiveRowSeconds); he goes up off it 0.6 s as before and COMES DOWN BY THE SAME
///      WEIGHT THAT SLOWED HIM GOING UP (DiveFallGravity 20): one throw of him, a second and a quarter down. The rocks the
///      same: 7 m high and 1.6 s in the air round Mario (RockLobHeight, RockLobSeconds; they were 9 m and 1.25 s, twice the
///      weight), and one that is longer in the air goes higher by that same weight. What it does and where is as 366 made it:
///      one landing on the row's middle, the leap at Mario, the rocks out as his head meets the sand.
///  24. HIS HANGING HEAD SWINGS IN ALL DIRECTIONS (370. Jaysonn, from the same message: "the swinging attack with the head should
///      be able to swing in all directions"). 362's head went to and fro on one line, kept across the way from Petey to its
///      block. Now only its first pass is that. AT THE END OF EACH PASS, at the top of its swing, THE LINE OF THE NEXT IS
///      CHOSEN: through the spot under the block and where Mario stands just then -- it comes at him from whatever side he
///      is on -- or, with Mario under the block and nothing to aim at, a step round from the line before (HangStepDeg 60),
///      so that it still comes from a new side each time. The head GOES ROUND at the top of its swing to the nearer end of
///      that line (a quarter turn at the most; 380: at the rate a whirled ball goes round, see 33) and comes down along it. The dark patch swings to
///      the new line the moment it is chosen: the warning is the going round and half a pass, a second and more. Once
///      chosen a line does not turn: BE OFF IT, or JUMP the head as it goes by, or be on the ledge -- as before. It never
///      goes through Petey: a line that would bring it within 4.2 m of him is turned aside by the least it takes, so close
///      before him -- where the hose reaches him -- is where it cannot come straight at Mario; and where he hovers in the
///      head's shorter way round to a line, it goes THE OTHER WAY ROUND, the long way, to that line's other end
///      (SmsPeteyHangHead: Aim, ClearOfBoss, PastBoss).
///  25. MORE ROCKS AFTER THE FLIPS, AND THE ONE ROCK HUGE (371. Jaysonn: "lets add more rocks for the fron tflip dive and lets
///      make the one rock huge for the streight dive"). AFTER THE FRONT FLIPS 22 rocks come out of the sand where 13 did, and
///      29 for 18 in round 3: the one on Mario and a ring of six round him (of seven in round 3; DiveRocks 7, DiveRocksLast
///      8), and fifteen more all over the cave (twenty-one; DiveRocksWide 15, DiveRocksWideLast 21). The dodge is what it
///      was: step out from under the one on you into the clear band between it and the ring. AFTER THE SAILOR DIVE THE ONE IS
///      HUGE: 3 m in radius (AimedRockRadius; it was 1.2), six metres through, four times Mario's height. It heaves up out
///      of the sand in a second (the small one took a quarter), already on its way, and then rolls as fast as
///      before. It takes him whose feet are under 5.1 m: NO JUMP CLEARS IT, which was the small one's dodge. (371 MARKED ITS
///      WAY with a dark lane on the sand, as wide as the rock catches; 378 took the lane away again: 31.) BE OUT OF ITS WAY --
///      or on the ledge, which it meets
///      (back from the edge: it leans a little over it). FLUDD says "That rock is too big to jump! Get out of its way!" as he
///      leaves the row for the first such dive (HintBigRock). It rolls on until it breaks against the ledge or a stone (a
///      small one crumbled after 44 m; 376: the first such thing it BOUNCES off -- see 30),
///      with his own landing's thud and shake, into more pieces (SmsPeteyRock:
///      FeelHeight: a rock taller than the ledge meets the ledge's edge). And with so many
///      more marks after the flips, one the wall has turned back is moved along its bearing until it is clear of the others:
///      between any two marks there is room to stand (WideSpot, NearestMark, MarkRoom).
///  26. EVERY ATTACK ITS OWN OPENING (372. Jaysonn, having played 371: "im feeling like the fight is kinda boring what else
///      should we do?" -- and, of five things put to him, "go and do all of these i like them all"; this is the first). The
///      six-hit fight, driven, took 146 s, and 95 of them were waiting: only the dive, the spin and a burst cage left him
///      open, and his slam, his hanging head and his goop balls were only to be got through. Now each of the three leaves an
///      opening to the player who makes it:
///      THE SLAM THAT MISSES -- he has thrown himself flat for nothing and lies ON HIS BACK, his navel open, for
///      SlamDownSeconds (4; the game's own tumble, as after a spin that met something): run in and pound it. A slam that
///      lands on Mario leaves nothing: he gets up at once, as he did. FLUDD: "He missed! Pound his belly!" (HintSlamDown).
///      HIS HANGING HEAD LED INTO HIM -- a pass aimed at Mario that has Petey on its line, on Mario's side of the block and
///      within its reach, is no longer turned aside for him (24): the head comes down at Mario, goes on, and STRIKES PETEY
///      out of the air. He goes over on his back the way it was going, his navel open for HangDownSeconds (5); head and
///      block burst. So: run toward him while the head is up -- it takes its next line after a Mario who is on the move --
///      stand, and jump it as it comes. A line that steps round, or has him behind the block from Mario, is turned aside
///      as before: he is not knocked down by luck (HangStrikesHim; FLUDD's second box of the hang, "Lead that head into
///      him!", HintHangAtHim -- see 28 for when it is said; SmsPeteyHangHead: BossOnLine, StrikeBoss).
///      A GOOP BALL SPRAYED BACK -- a ball that comes down on a Mario whose spray nozzle is running, turned its way, is
///      thrown back by the water: it flies back into his mouth and HE CHOKES ON IT -- out of the air and into the sand,
///      stuck and dazed, as when the hose alone has him (BallBackDrops, BallBackSeconds; SmsPeteyGoopBall). So on his goop
///      balls' turn: stand, face him and hold R, where before the first ball knocked a hosing Mario down. From round 2, as
///      he winds up for his first volley, FLUDD says "Spray his goop ball back at him!" (HintBallBack).
///  27. THE LEDGE IS NO PLACE TO WAIT (373; the second of the five). From the ledge four of his six attacks cannot be
///      reached, and the drive of the whole fight stood on it 40 s at a time, untouched. Now he counts how long Mario has
///      been up there while he is up and about (LedgeTick; the count runs down twice as fast while Mario is off it), and at
///      LedgeVineSeconds (5) THE CAVE'S OWN THORNY VINES come for him (SmsPeteyLedgeVines): eight of them up out of the
///      ledge IN A RING ROUND WHERE HE STANDS, a dark patch under them as wide as they will catch (LedgeVineReach, 3.5 m).
///      Over LedgeVineTellSeconds (1.2) they grow 4.4 m and CURL IN OVER HIM like a hand closing -- those before him stand
///      up into the player's picture within the first third of it (a first build crept them flat across the ledge from the
///      wall behind him: through the game's camera, which is behind him, nothing of it was to be seen) -- and then they
///      LASH, their tips down on the spot: a Mario still on the ledge within the patch, his feet under 1.5 m over it, is
///      hurt and thrown down onto the sand, steeply, by the first way in that is clear. They go back down; if he is up
///      there still they come again LedgeVineAgainSeconds (2) after they have gone. GET DOWN -- a hop: the ledge's curb is
///      a wall to a running Mario -- or get out of the ring along the ledge; a jump at the lash clears them too. They do
///      NOT come while he spins, crashes, lies on his back, or is dropped, dazed, squashed, sinking, hidden or at his end
///      (VinesMindNow): the ledge stays the spin's answer and the huge rock's, a place to jump to. FLUDD, the first time:
///      "Thorns on the ledge! Don't stay up there!" (HintLedgeVines). LedgeVineSeconds 0 = they never come (the drives
///      that stand Mario on the ledge to look at something else set it, and say so).
///  28. HIS ATTACKS OVERLAP (374; the third of the five: "The hanging head keeps swinging while he spits or throws cages,
///      and he goes from one attack straight into the next"). Each of his attacks from the air had the stage to itself: he
///      watched his hanging head to its end, and between any two attacks he flew to a new spot and hovered. From round
///      HangStaysFromRound (2) HIS HANGING HEAD STAYS UP: he watches it go by HangWatchSwings (1) time -- the player has
///      seen it and its line by itself -- and goes straight on to the round's next attack, his goop balls in round 2, his
///      cages in round 3 (the dive when he has none left), while it swings on over Mario for the passes it has left. It
///      stays up through his goop balls, his cages, a take-off, a flight and a hover (HangMayStay), and is called back as
///      he begins a slam, a dive or a spin, and whenever he is knocked down. And from round ChainFromRound (2) HE CHAINS: an
///      attack that leaves him up and unopened -- the head, the goop balls, the cages when he lets them go -- is followed
///      straight by the next: no flight to a new spot, and of the hover's wait no more than ChainHoverSeconds (0.5; only
///      after the cages, from which he has to take off). His slam, his dive and his spin end a chain: each leaves its own
///      opening (26), and after it he flies and hovers as he did. So round 2 goes: the dive | the head, the goop balls, the
///      slam; and round 3: the spin | the head, the cages, the dive | the goop balls, the slam. Nothing of any attack is
///      changed, and each keeps its own tell and its own dodge: the head's lane is on the sand while the balls come down or
///      a cage's patch follows Mario -- KEEP MOVING, AND JUMP THE HEAD AS IT COMES. One thing of the goop balls is changed
///      for it: a ball in the air meets Mario only OVER ITS OWN PATCH (SmsPeteyGoopBall.OverPatch; BallsWentBy). Driven,
///      the head swinging while he spat: in his jump over the head Mario was under a ball's way, 7 m from its patch, and
///      it met him 3 m up -- a hit no patch had told of. With one attack picked to look at
///      (OnlyAttack) that attack is as it was. FLUDD's second box of the head ("Lead that head into him!") is said
///      straight after the first only where he watches the head to its end; where he goes on it is said as his NEXT hang
///      begins: the goop balls' own box is due before two could be read.
///  29. THE POUND FELT, HIS PETALS, THE ROUND'S ROAR (375; the fourth of the five: "At hits 2 and 4 he bursts out roaring and
///      the cave shakes. Each pound gets a short freeze-frame and a camera kick, and he loses a petal per hit so his health
///      shows"). A pound took a hit point and the fight went straight on: nothing told of it but his yell.
///      THE FREEZE: each pound that counts, on his head or on his navel (the base's, seen as its count going up), STOPS THE
///      GAME for PoundFreezeSeconds (0.16) of the wall clock, the last for PoundFreezeLastSeconds (0.4) -- a true freeze,
///      King Boo's way, the game's clock at a hundredth and then back at exactly what it was; not a slowing, which reads as
///      lag. Through it a white burst and a ring go out from the spot and he shudders about his place, all on the wall
///      clock; as the game runs again the camera is kicked (SmsPeteyPoundFx, his child; PoundFelt).
///      HIS PETALS are his health: the twelve round his head (the joints jnt_petal0 to 11) come off with his hit points --
///      with six hits two a hit, in opposite pairs, so that those he has left are the hits he has left twice over -- and
///      each falls from where it grew, tumbling, in his petals' own material (PetalsSet, PetalsTick: a lost petal's joint
///      is held next to nothing on top of the clip, as the base swells his belly). One a hit would have left six on a dead
///      Petey. The game's end model has its petals painted on: its dissolve shader cuts them away (petal_cut).
///      THE ROUND'S ROAR: the hit that ends a round with hit points left (hits 2 and 4) makes a roar due. The next time he is
///      up in the air -- out of the sand after a pound on his head, which he then BURSTS out of RoarRiseSpeedUp times as
///      fast in a bigger burst; or off the sand after a pound on his navel -- he ROARS (the nerve CaveRage: his bellow's
///      clip -- 379: one of its own for the air, see 32 --, arms wide, a little higher than his hover) for RoarSeconds, and THE CAVE SHAKES RoarShakes times: the camera,
///      the pad, sand thrown up over the floor. The game's camera looks up at him for it and draws back, as for his dive's
///      row (RoarCameraShows; RoarShown): as played, only his legs were in the picture. He does nothing else and the water
///      does nothing to him; then he flies and the new round begins.
///  30. THE HUGE ROCK WORKS FOR YOU (376; the fifth of the five: "Lead it into him for a knock-down, and it flattens Goobles,
///      piranha plants and stuck cages in its lane"). The sailor dive's one rock rolled from where he went in, over where
///      Mario stood, and broke against the ledge: something to get out of the way of, and no more. Now IT BOUNCES, once
///      (RockBounces): off the first upright thing it meets -- the ledge's face, which is all there is at its height, all
///      round the floor -- it goes on the way a ball comes off a wall, as fast as it came, and breaks against the next (or
///      crumbles when it has rolled its 80 m in all). (376 marked both legs of its way on the sand, the lane to the ledge
///      and the lane back from it; 378 took both away: 31.) COMING BACK ONTO HIS HEAD, where he is
///      stuck and out of breath, IT IS A HIT (RockBackHits): a hit point off him with no pound, felt as a pound is (29), and
///      he is squashed and sinks as under one. One hit an opening: a Petey already pounded is not there for it, and one it
///      has hit is not there to be pounded. (He was down already, so "a knock-down" could add nothing: it is the hit
///      itself.) The cave is round, so its ledge sends a rock straight back only where the rock meets it square on: when
///      the line from the rock through Mario goes out from the cave's middle, or in through it. So LEAD IT: as he dives, be
///      toward the ledge where it is nearest him, his patch between you and the cave's middle; step out of its way; the
///      rock rolls out over where you stood, comes back off the ledge behind you and over him, a second and a third after
///      it came up. (The shorter its way to the ledge, the more room the aim has: its stone has to come within 4.9 m of
///      the middle of his cap.) A Petey who is awake in the sand is not hurt by it: it breaks on his head. AND IT FLATTENS
///      the goop's Goobles that are out and his own piranha plants that are up, on either leg, as wide as it catches Mario
///      (RockFlattens): each gone at once in a puff of goop, and NO GOOP LEFT -- a Gooble as the game clears a room of them
///      (its own kill bursts one into a patch of goop), a plant with its spot cleaned by the game's own stamp. His
///      cages are never in its way: the sand has taken them back before he dives (CageTick). FLUDD, the first time one
///      comes back off the ledge: "Back to the ledge! His rock will roll back over him!" (HintRockBack). (SmsPeteyRock:
///      Bounces, BounceOff, TurnedOver, where it bounced and the way it went on -- BackFrom, BackWay --, Ending.Boss; here
///      RockBounced, RockRollsOver, RockMeetsHim, RockHeadReach.)
///  31. THE HUGE ROCK BIGGER, AND NO PATH ON THE SAND (378. Jaysonn, playtest 7: "the rock should be bigger for the stright dive
///      and i dont think we need the path"). The sailor dive's one rock is 4.5 m in radius (AimedRockRadius; it was 3): NINE
///      METRES THROUGH, six times Mario's height, half as big again and more than three times the stone. It catches 4.9 m to
///      each side of its middle and anything whose feet are under 7.7 m. Being bigger it is longer coming up out of the sand,
///      by the rule it had: 1.8 s (the 3 m one took a second), already rolling, at a third of its speed at first. And he
///      comes down 14 m short of Mario for it (AimedLandShort; it was 12): its catching edge runs 4.9 m ahead of its middle,
///      and from 12 m that edge was level with a Mario who stood on its line after 0.88 s -- the 3 m rock's took 0.93 s, and
///      had 1.5 m less to be stepped clear of; from 14 m it is 1.2 s. AND NOTHING IS MARKED ON THE SAND
///      FOR IT: 371's dark lane from the rock to the ledge and 376's lane for its way back are gone, with all that measured
///      them (SmsPeteyRock's WayAhead, its lane and its way back foretold; SmsCaveSandFx.Band). What it does is as it was (25,
///      30): it rolls straight at where Mario will be, bounces once off the ledge the way a ball comes off a wall, is a hit
///      on his dazed head, flattens the small fry. Its warning is the rock itself, and on the sand only ITS SHADOW: a round
///      dark patch under it, as wide as it catches -- under the rock and nowhere else.
///  32. HIS BODY IS NO LONGER SEEN IN HIS MOUTH (379. Jaysonn, playtest 7: "some animations like when he yells you can see his
///      body in his mouth"). His neck goes up into the underside of his lower jaw, and that jaw's hinge is at the back of his
///      head: opened, it swings down and back off the top of his neck, and his neck and chest stand up inside his open
///      mouth. In the sand that is hidden; on his feet and in the air it showed -- worst in the round's roar (29), which
///      played his roar of the sand, its lower jaw 52 degrees open, up in the air. Now HIS LOWER JAW STAYS ON HIS NECK in
///      every clip he plays with his body in view (his cages, his spin, his hop, the chewing and spitting of his gulp): it
///      opens 8 degrees at the most, his UPPER jaw takes the rest of the gape, and his head nods forward by half of that
///      so that his mouth points where it pointed. And the round's roar has A CLIP OF ITS OWN, rage: he rears back and
///      fills himself, then throws himself forward over Mario, his upper jaw flung right up, his leaves flung out and up
///      like arms, swaying and shaking. All of it is the generator's (tools/cave/gen_petey_buried_clips.gd: _feet,
///      JAW_FREE, _rage); here only the clip's name and the nerve that plays it.
///  33. HIS HANGING HEAD SWINGS AS A WEIGHT ON A CORD SWINGS (380. Jaysonn, playtest 7: "the hanging head attack needs to feel
///      more like phycisa swinging"). What it does is as it was (16, 24, 26, 28): its lines, its passes, where it catches
///      Mario, how it is led into him. How it moved was a drawing of a swing: its angle a cosine of the clock, its tongue a
///      straight pink rod, its head fixed in line with the rod, its going round at the top a slide at a set speed, its block
///      nailed to the air. Now its angle is moved by its own weight, a pendulum's, reckoned from HangSwingSeconds and
///      HangSwingDeg so that a pass takes what it took; it goes round at the top of its swing at the one rate a ball whirled
///      on that cord hangs level at, and sags while it is slower; it is THROWN out of the block and its tongue SNAPS taut;
///      its tongue is a CORD of twelve pieces that lags, bows and whips; its head hangs from the cord's end, turns late,
///      swings on past and twists; and its block dips and tilts to the pull. All of it is SmsPeteyHangHead's; here the
///      knob HangTurnDegPerSecond is gone (its rate is the swing's own).
///  34. HE GOES AFTER MARIO SWINGING HIS CAGES (381. Jaysonn, playtest 7: "the cage attack is cool but we should make it longer
///      to pay better turibute to the brawl ref. maybe just about while swinging?" -- read as: he moves about the sand
///      swinging them, as Brawl's Petey does, before he throws them). 365 went from the haul straight to the two throws. Now,
///      between them, CageSwings times (4), his right cage and his left turn about: he HOPS over the sand (cagehop: he sinks,
///      springs, is carried over in an arc with his cages swinging out behind him, and lands in a burst of sand) to where the
///      cage's ring goes through the place Mario stands on -- CageReach (11 m) from him, toward him or back from him, no
///      farther than CageHopMetres (14 m) a hop, and never farther out from the cave's middle than leaves the whole of his
///      cage's band on the open sand (22.5 m: the ledge's face is 36.1 m out. It does not cut his swing short, and a Mario
///      with his back to the ledge is in the band still) -- and as he lands he WINDS UP (cageswing: he twists away and casts the cage
///      out behind him) while the sand is marked with the slice the cage will run through: paler and ruled where its VINE
///      runs low, dark in the band where the CAGE runs (Cave/CaveSweepMark.gdshader). Then the SWEEP: the cage runs round
///      him along the sand, 165 degrees, through his front, ploughing a furrow. The vine trips a Mario whose feet are under
///      CageVineClear (a jump clears it); the cage takes one under CageClear (a jump at its highest). So: be out of the
///      band -- back from him, or round past where the mark ends -- or in close and in the air as the vine comes by.
///      Anything upright in the cage's way (the ledge's face, a trunk, a stone) stops the sweep there, and the mark ends
///      there; a Mario who stands on the ledge or on a stone is over it. FLUDD says "He swings his cages! Jump the vine or
///      get clear!" the first time (HintSwing). 353's sweep stood still, was marked long before it came, and was walked
///      away from (19): this one comes after him each time, a second after its mark. Then the throws, as they were.
///  35. A BIT FASTER, AND HIS STOMPS (382. Jaysonn, playtest 7: "should have more grounded attacks and should be just a bit
///      faster i would say to keep the intensity up?"). FASTER: his WAITS are shorter, not his attacks (their tells are as
///      long as they were): he hovers 4.0, 1.7 and 1.3 s before he attacks in rounds 1, 2 and 3 (4.5, 2.0, 1.6), and flies
///      from spot to spot at 10 m a second (8). GROUNDED: HE STOMPS, from round StompsFromRound (2), after the round's dive
///      and before his goop balls (round 2: dive, head, stomps, balls, slam; round 3: spin, head, cages, dive, stomps,
///      balls, slam). He comes down onto the sand and LEAPS AT MARIO, Stomps times (3): he sinks into his stem -- the tell
///      -- springs, and is StompAirSeconds (0.8) in the air, up to StompHeight over the sand, to where Mario stood as he
///      sprang; his SHADOW lies there from that moment, its edge where his body will hurt. Where he lands a WAVE OF SAND
///      runs out StompWaveMetres (16 m: the slam's wave, shorter), and a puddle of his goop is shaken out of him onto the
///      sand (StompPuddleUnits). So: out from under his shadow, and over the wave -- three times running. The ledge is
///      over the wave, as it is over the slam's. FLUDD says "He's stomping! Run from his shadow, then jump the wave!" the
///      first time (HintStomp). His hanging head is called back for it, as for his slam. Two things of 381's swings
///      mended with it: he is not solid in the air of a hop either; and with nowhere to go he HOPS WHERE HE STANDS, so
///      that every swing begins with a hop -- the first half of its tell (with his hanging head up, a swing with no hop
///      began its wind-up while Mario was in the air over the head).
///  36. HIS STORM (383. Jaysonn, playtest 7: "and we should have attacks like king boo to feel more epic?"). King Boo's are
///      staged specials of three stages, every landing marked on the floor beforehand, in which he cannot be hurt. Petey's,
///      in his own goop: STRAIGHT AFTER THE ROAR THAT OPENS A ROUND (StormFromRound; it was rounds 2 and 3, and since 386
///      it is round 2 alone: round 3's opening is the stone heads', 38) he flies to the cave's
///      middle and hangs StormHeight over it, and the water does nothing to him. 1, THE SPIRAL: he turns like a top -- the
///      look of his leaf spin -- and flings goop off himself in three arms that curl: seven rings of three balls, out from
///      6 m to 33 m, each ball over its own dark patch for StormFallSeconds (1.1) before it lands, and one arm laid through
///      the place Mario stands on. 2, THE PACKS: three times he spits three balls at once, a clover of three patches round
///      the place Mario will be when they land if he runs on (on him, if he stands); one of each three may raise a piranha (368). 3, THE
///      BIG ONE: he rears back (his roar's clip, slowed) while a great dark patch, 8 m to its edge, comes after Mario over
///      the sand at 7 m a second; the ball, as big as his head, leaves his mouth and the patch lies still; where it lands
///      it leaves a puddle 16 m wide and the slam's wave of sand runs out 24 m. THEN HE IS SPENT: he sinks to his hover's
///      height and hangs there, heaving, for StormSpentSeconds (6.5), and comes down for StormSpentDrops of the hose's
///      drops (110: 1.2 s of water, half of any other hover's) -- time to run to him over the goop and hose him (driven in
///      the fight, with 2.4 s of water to find, the run over his goop and among its Goobles did not leave it in either of
///      two storms; a pack's balls are StormPackFallSeconds (1.0) in the air from any distance for the like reason: spat
///      straight down at his volleys' pace they were on a Mario under him in half a second):
///      FLUDD's chance to bring him down, which rounds 2 and 3 do not otherwise give (12). His time spent up, he flies to a
///      spot by Mario and hovers before the round's first attack, as he did after the roar before he had a storm. So: off the dark marks, and keep moving; out
///      from under the great one, and over its wave; then the hose. Thirty-one balls and as many puddles: it is also where
///      the cave gets its goop ("we need more goop"). FLUDD says "A goop storm! Watch the dark marks and keep moving!" as
///      the first begins, and "He's worn out! Spray him down now!" the first time he hangs spent. All of it is the goop
///      ball of his volleys (SmsPeteyGoopBall), which can now be told not to raise a piranha. THE CAMERA (StormCameraShows;
///      StormShown) looks up at him, as for his roar, on his way to the middle and from his rearing back for the big one
///      until it is down (seen: at the camera's own angle his head was over the top of the picture, and the big one was
///      first seen as it came down); through the spiral and the packs it is left looking down at the marks.
///  37. HIS SWINGS SLOWER, AND THE BONK (385. Jaysonn, playtest 8). "the cage attack might be allit rushed looking. it just
///      feels unusally fast compared to other attacks": read as 381's swings, which are what is new in it -- the hop's and
///      the swing's clips are played at CageSwingPace (0.6) of their speed, and the nerve's beats with them: in round 3 the
///      hop is 0.48 s in the air (0.29), the wind-up 0.81 s (0.48), the sweep 0.74 s (0.44). The throws are as they were.
///      "the spin attack when he hits the wall needs a somtype of bonk effect. do somthing sms themed for this": as his spin
///      meets stone the game stops 0.12 s (the pound's own true freeze, counted apart from the pounds') with a white burst
///      where he struck, his shudder and the camera's kick; the game's own wall-hit puff goes off against the stone (its
///      smoke only, not the goop splat that a Stu leaves with it) and its bonk stars go up from over his head, both three
///      times their size, with a smaller handful off the stone for a Mario who stands on the ledge there; and on his back
///      he sees stars, a few more from over his head every 0.55 s, until he is pounded or gets up (SpinBonk and the knobs
///      after it; BonkAt, BonkTick).
///  38. HE WAKES THE STONE HEADS (386. Jaysonn, of the attacks put to him after playtest 8: "8 for sure would be really
///      cool" and "honeslty just do them all"). It is THE LAST ROUND'S OPENING (StoneHeadsFromRound 3), as his storm is
///      round 2's: the roar that opens the round wakes the cave's three stone Piranha heads (SmsPeteyStoneHead; their
///      upper jaws are the arena's own nodes, built apart by tools/cave/gen_petey_cave.gd), he flies up over the cave's
///      middle, out of the water's reach, and hangs there, and they
///      spit goop balls at Mario -- one every three seconds among the three, each over its own dark patch, and each head
///      shutting its mouth first, a bubble of goop swelling at its lips, before it snaps open. FLUDD'S WATER
///      ON A HEAD WASHES THE GOOP OUT OF IT AND SHUTS IT; all three shut and he chokes on his roar and drops into the sand,
///      stuck and dazed: the pound's opening. Not all shut in StoneHeadsSeconds, they sleep again and he flies on to the
///      round's attacks. The nerve CaveStoneHeads; StoneHeadsDue, StoneHeadsWake.
///
/// HOW. His clips in the sand are his own: twenty-six new clips on his skeleton (PeteyCaveClips.res, written by tools/cave/gen_petey_buried_clips.gd -- the
/// game has none, its Petey never digs; the eleventh is 351's spit, the next three 352's gape, gulp and spin, the next six 353's and 365's: cagehold,
/// cagehaul, and cagethrow and cagetug for his right leaf and for his left; then 358's three: hop, tuck and sailor; then 379's rage; the last three 381's:
/// cageswing for his right leaf and for his left, and cagehop), added to his AnimationPlayer as the library "cave" and to the bck table after the game's 30, and cross-faded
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
/// jnt_Rhand8 and jnt_Lhand8) -- in his leaf, and (365) out of it too: a thrown cage is still his to move (ThrownCagesTick: it flies
/// along an arc, tumbles end over end on the sand with its middle as high as a cage lying that way stands, rights itself and is
/// stuck), and what is in its way is looked for a tick ahead with a ray. A cage that hangs from his leaf keeps Mario out of itself
/// (he is moved aside; it does not hurt) -- but not one he is throwing or has thrown; one that stands in the sand is solid to Mario
/// and never to him.
/// Place him ON THE SAND where he is to come up (he is hidden in play until then), facing where Mario will be.
/// Knobs: the groups "The cave fight (348)", "Stuck in the sand (349)", "FLUDD's two boxes (349)", "His attacks from the air (350)" (AirAttacks
/// off = 349's loop alone; OnlyAttack = one of them, to look at it; 354: AttackAfterSeconds, AttackAfterSeconds2 and AttackAfterSeconds3,
/// each round's hover before he attacks), "His dive and its rocks (351)" (DiveFromRound; DiveKinds = one of the two
/// dives, to look at it; 358: DiveBlocks, DiveBlockStep, DiveBlockRise, DiveLeapHeight,
/// DiveLeapSeconds, DiveRocks, RockSpreadRadius, RockLobHeight, AimedRockRadius, RockRollSpeed, AimedRockLead; 363: DiveBlockHeight,
/// DiveBlockAway, DiveFlyUpSpeed, DiveCameraShows, DiveCameraBack, DiveFlips, DiveRocksWide, DiveRocksWideLast, RockWideFrom,
/// RockWideTo, RockSecondsPerMetre; 366: DiveRowSeconds, DiveLandShort, AimedLandShort, DiveLandRadius; 369: DiveFallGravity;
/// 371: more of DiveRocks / DiveRocksLast / DiveRocksWide / DiveRocksWideLast, AimedRockRadius 3 (378: 4.5), FLUDD's line HintBigRock), "His seeds (351)" (SeedsFromRound;
/// 368: BallPiranhas, BallPiranhaApart, BallPiranhaClear -- the Goobles' own knobs are on the level's node GoopEnemies), "His pit in the sand (352)" (PitFromRound), "His leaf spin (352)"
/// (SpinFromRound; OnlyAttack = SpinOnly to look at it in any round; 355: FLUDD's line HintSpin, and HintWornOut in the dive's group;
/// 357, its look: SpinTurnsPerSecond, SpinCoilDeg, SpinLeanDeg, SpinWobbleDeg; 385, its bonk: SpinBonk, SpinBonkFreezeSeconds,
/// SpinBonkBurstSize, SpinBonkScale, SpinBonkStars, SpinDizzySeconds, SpinBonkStarsScene, SpinBonkPuffScene; readouts SpinBonks,
/// SpinBonkFreezes, SpinBonkKicks, SpinBonkStarBursts, SpinBonkPuffs, SpinDizzyNow, SpinDizzyBursts, SpinDizzySpotNow) and
/// "His cages (353)" (CagesFromRound, Cages, CagePrisoner; OnlyAttack =
/// CagesOnly to look at them in any round; 365, the throw: CageFlySeconds, CageLandRadius, CageTumbleSpeed, CageTumbleMetres,
/// CageTumbleTurnDegPerSecond, CageClear; FLUDD's line HintThrow; 381, the swings: CageSwings, CageReach, CageHopMetres,
/// CageVineClear; 385, their pace: CageSwingPace; FLUDD's line HintSwing) and "His stomps (382)" (StompsFromRound, Stomps, StompAirSeconds, StompHeight,
/// StompMetres, StompWaveMetres, StompPuddleUnits; FLUDD's line HintStomp; OnlyAttack = StompsOnly to look at them in any
/// round; readouts StompAttacks, StompPhaseNow, StompsLeftNow, StompSpotNow, StompLandings, StompHits, StompPuddles,
/// StompHintsSaid) and "His storm (383)" (StormFromRound, StormHeight, StormFlySpeed, StormCameraShows; the spiral: StormArms, StormSteps,
/// StormStepSeconds, StormTwistDeg, StormFromMetres, StormToMetres, StormFallSeconds, StormSpinDegPerSecond; the packs:
/// StormPacks, StormPackSeconds, StormPackSpread, StormPackFallSeconds; their balls: StormBallRadius, StormHurtRadius, StormPuddleUnits; the big
/// one: StormBigOne, StormBigWindSeconds, StormBigSeconds, StormBigRadius, StormBigHurtRadius, StormBigFollowSpeed,
/// StormBigPuddleUnits, StormBigWaveMetres; StormSpentSeconds, StormSpentDrops; FLUDD's lines HintStorm, HintStormSpent; OnlyAttack =
/// StormOnly to look at it from any hover; readouts Storms, StormPhaseNow, StormBallsThrown, StormBallHits,
/// StormMarksNow(), StormBigMarkOn, StormBigSpotNow, StormBigLandings, StormBigHits, StormSpentNow, StormHintsSaid,
/// StormSpentHintsSaid, StormDueNow) and "The stone heads (386)" (StoneHeadsFromRound, StoneHeadsHeight, StoneHeadsSeconds,
/// StoneSpitSeconds, StoneBallSeconds, StoneBallRadius, StoneHurtRadius, StonePuddleUnits, StoneShutDrops,
/// StoneHeadsShutDropsHim; FLUDD's line HintStoneHeads; their sounds StoneWakeSe, StoneSpitSe, StoneShutSe; OnlyAttack =
/// StoneHeadsOnly to look at it from any hover; readouts StoneHeadsCount, StoneHeadPieces, StoneHeadsPhaseNow,
/// StoneHeadsAwakeNow, StoneHeadsLeftSeconds, StoneBalls, StoneHeadsShutEver, StoneHeadsAllShut, StoneHeadsTimedOut,
/// StoneHintsSaid, StoneHeadsDueNow, StoneHeadOf) and "His hanging head (362)" (HangFromRound; OnlyAttack = HangOnly to look at it in any
/// round; HangSwings, HangSwingSeconds, HangBlockHeight, HangFollowSpeed; 370: HangStepDeg; FLUDD's line HintHang), "The openings
/// his attacks leave (372)" (SlamDownSeconds, HangStrikesHim, HangDownSeconds, BallBackDrops, BallBackSeconds; FLUDD's lines HintSlamDown,
/// HintHangAtHim, HintBallBack) and "The ledge's vines (373)" (LedgeVineSeconds -- 0 = never --, LedgeVineAgainSeconds,
/// LedgeVineTellSeconds, LedgeVineReach; FLUDD's line HintLedgeVines; their sounds VineCreepSe, VineLashSe) and "His attacks overlap (374)"
/// (HangStaysFromRound, HangWatchSwings, ChainFromRound, ChainHoverSeconds; 4 in either round knob = never) and "The pound felt, his
/// petals, the round's roar (375)" (PoundFreezeSeconds, PoundFreezeLastSeconds, PoundBurstSize, PoundRingSize, PoundShudder, PoundKick;
/// PetalsShowHealth; RoundRoar, RoarCameraShows, RoarSeconds, RoarRiseSpeedUp, RoarShakes, RageSe) and "The huge rock works for you
/// (376)" (RockBounces, RockBackHits, RockFlattens; FLUDD's line HintRockBack). Readouts for the drives: NerveNameNow (the
/// base), Rises, Hovers, Falls, Burials, Wakes, Snaps, SnapUps, Bites, Roars, Chokes, HeadPounds, Sinks, DigOuts, ClearThrows, IsGone, FlyHitsNow /
/// FlyHitsTotal, HeadDrops / ChokeDropsNow, HeightNow, BuriedNow, DazedLeftSeconds, AwakeForSeconds, MoundNow, HeadBlocks, CapSpotNow / BiteSpotNow /
/// SnapSpotNow / HeadSpotNow, HeadHintsSaid / HintBoxNow (and the base's HintsShown / LastHint; of 355 BreathHintsSaid, SpinHintsSaid), MusicStarted; and of 350 RoundNow, Spits,
/// BallsLaunched / BallsLanded / BallsBlocked / BallsOnMario / BallsLost / BallsHurt, Puddles, LastBallSpot / LastBallEnding / LastBallTarget,
/// MouthSpotNow, GoopDegree / GoopAt, Slams, SlamPhaseNow, SlamHits, ShadowOn / ShadowSpotNow, RingRadiusNow / RingSpotNow, RingHits, RingsCleared;
/// and of 351 Dives, DivePhaseNow, DiveFlipNow (358: BlocksCalled / BlocksNow / BlocksBurst, DivePitchNow, BlockTop; 363: DiveWayNow, DiveRowNow, DiveShownNow, DiveTopNow, RocksWide, SpreadSpotNow;
/// 366: DiveLandings, DiveLandSpotNow, DiveTipNow, DiveLandOffNow, DiveLandHits, RocksFromNow, RocksOfDiveNow / RockTargetOf; 371: BigRockNow, BigRockHintsSaid, and on a rolling rock
/// itself CatchHalf, CameUpAt, Way, Rolled, ClearHeight, IsUp, and of 378 ShadowOn), RocksThrown / RocksLanded / RocksBroken / RocksOnMario / RocksSpent / RocksHurt,
/// LastRockSpot / LastRockEnding / LastRockTarget, SeedSpits, SeedsThrown / SeedsLanded / SeedsLost, LastSeedSpot, PiranhasNow / PiranhasPlanted /
/// PiranhasCleared, PiranhaAt (368: BallPiranhasPlanted, LastPiranhaSpot, SludgeHintsSaid, GoopSpawners, GooblesInPool / GooblesNow /
/// GooblesSpawned, GoobleAt, SmallFryStopped); and of 352 Pits, PitsRunOut, PitPhaseNow, PitRadiusNow, PitSpotNow, PitPullingNow, PitPulledMetres, Gulps,
/// MarioHeldNow, Spins, SpinPhaseNow, SpinWayNow, SpinCatches, SpinCrashes, LastCrashSpot, SpinsRunOut (and the base's HipDrops,
/// NavelPosMetres, WeakPointNow for the pound on his navel; of 357, the spin's look: SpinRateNow, SpinTurnsNow, SpinCoilNow,
/// SpinLeanNow, SpinWhirlNow, SpinSmearNow, SpinWhirlShown); and of 353 and 365 CageAttacks, CagePhaseNow, CageNow, CagesLeft,
/// CageThrows, CageLandHits / CageRollHits, CageRollsStopped, CagesStuck / CagesBurst / CagesTakenBack, PrisonersFreed /
/// PrisonersSettled, CageHintsSaid, CageStateOf / CageModeOf / CageSpotOf / CageTopOf / CageSolidOf / CageRolledOf / CageLandHitOf /
/// CageRollHitOf / CageStoppedOf / CagePrisonerOf / FreedPrisoner, ThrowMarkOn, ThrowSpotNow / ThrowLeadNow, ThrowLaneOn /
/// ThrowLaneFromNow, ThrowHintsSaid, MarioSpotNow (of 381 CageSweeps, CageHops, CageHits / CageVineHits, CageSweepsCut,
/// SwingHintsSaid, SwingsLeftNow, SweepMarkOn, SweepSpotNow / SweepYawNow / SweepFromNow / SweepStopNow / SweepAtNow,
/// SweepBandFromNow / SweepBandToNow / SweepInnerNow, SweepComesInNow, HopSpotNow); and of 362
/// Hangs, HangPhaseNow, HangBlockNow / HangFootNow / HangHeadNow, HangAngleNow, HangWayNow (370: HangLineNow, HangAimsNow, HangRoundsNow,
/// HangRoundingNow, HangRoundDegNow, HangAimedNow, HangAimOffNow, HangTurnedForBossNow, HangGaveWayNow, HangLongWaysNow),
/// HangLaneHalfNow, HangCordNow,
/// HangMarkOn, HangPassesNow / HangPasses, HangHits, HangsEnded, HangHintsSaid, HangNode; and of 372 SlamDowns, HangStrikes,
/// HangAtBossNow, HangMayStrike, BallsBack, BallsBackAtMario, BallChokes, BallDropsNow, SlamDownHintsSaid, BallBackHintsSaid; and
/// of 373 LedgeSecondsNow, MarioOnLedgeNow, VinesMindNow, VinesPhaseNow, VinesSpotNow, VinesGrownNow, VineCreeps, VineLashes,
/// VineHits, VineHintsSaid, VinesNode (on the vines themselves: Now, Spot, Grown, Creeps, Lashes, Hits, MarkOn, RingRadius); and
/// of 374 HangStays, Chains, HangOverNow, HangsLeftUp, HangPassesOver, Chained, ChainNow, HangAtHimHintsSaid, BallsWentBy; and
/// of 375 PoundFreezes, PoundFrozenNow, PoundHeldSeconds, PoundLeastClock, PoundBurstNow, PoundRingNow, PoundShudderNow,
/// PoundKicks, PetalsLeftNow, PetalsDropped, PetalsFalling, PetalJointScale, Rages, RageNow, RageDueNow, RageShakes, PoundFxNode; and
/// of 376 RocksBounced, LastRockBounceSpot, RocksOnHim, RocksBrokenOnHim, GooblesFlattened, PiranhasFlattened, RockBackHintsSaid,
/// RockHeadReach (and on a rolling rock itself Bounces, Bounced, BackFrom, BackWay, BackRolled).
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
    /// <summary>Metres a second he flies at (the game's mSLFlySpeed, 5 u a tick, is 8.1; 382: 10, to keep the fight moving).</summary>
    [Export(PropertyHint.Range, "1,30,0.5")] public float FlySpeedMetres = 10f;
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
        set { _hitsPerRound = Math.Clamp(value, 1, 4); if (_hitsSet && HeadPounds == 0 && HipDrops == 0 && RocksOnHim == 0) _hp = 3 * _hitsPerRound; }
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
    public enum AirAttack { Both, GoopBallsOnly, SlamOnly, DiveOnly, SpinOnly, CagesOnly, HangOnly, StompsOnly, StormOnly, StoneHeadsOnly }
    /// <summary>Which of them: all that the round has, turn about (the fight; "Both" is 350's name for it), or one only (to try it).</summary>
    [Export] public AirAttack OnlyAttack = AirAttack.Both;
    /// <summary>Seconds he hovers at a spot before he attacks, in round 1, in round 2 and in round 3 (354: each round has its own, and
    /// RoundSpeedUp does not shorten them again). FLUDD needs FlyHitsToFall drops on him: 2.5 s of the hose from 5 m. ROUND 1 (4.5):
    /// FLUDD has him to itself -- he stops HoverDistance (10 m) from Mario, and a player who runs up to him at once and holds R has him
    /// down 3.4 s after he stopped (driven: 0.4 s to see it, 0.6 s to run, 2.4 s of water), a second before he would attack.
    /// ROUNDS 2 AND 3 (2.0, 1.6): less than the hose needs, so the round OPENS WITH ITS OWN ATTACK (the dive; the leaf spin) and he is
    /// brought down through his attacks -- out of breath after the dive, on his back after the spin or a burst cage -- or by FLUDD on
    /// his goop balls' turn, when he hovers on through the spit.
    /// 382 (Jaysonn, playtest 7: "should be just a bit faster i would say to keep the intensity up?"): the WAITS are shorter, not
    /// his attacks -- their tells are as long as they were. 4.5, 2.0 and 1.6 became 4.0, 1.7 and 1.3 (round 1's still leaves
    /// the hose its 3.4 s, by half a second), and he flies from spot to spot at 10 m a second for 8 (FlySpeedMetres).</summary>
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds = 4.0f;
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds2 = 1.7f;
    [Export(PropertyHint.Range, "0.5,20,0.1")] public float AttackAfterSeconds3 = 1.3f;
    /// <summary>GOOP BALLS: how many he spits in a row with 3 and with 2 hit points left, and with 1.</summary>
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBalls = 3;
    [Export(PropertyHint.Range, "1,9,1")] public int GoopBallsLast = 5;
    /// <summary>A ball's flight, the time the player has to move: seconds for a throw of no length, and seconds more for each metre it has
    /// to go (10 m: 0.45 + 0.2 = 0.65 s). 356 (Jaysonn: "the balls he spits should be alot bigger and faster"): they were 0.9 and 0.03,
    /// 1.2 s for 10 m, and became 0.55 and 0.02, 0.75 s. 367 (Jaysonn: "i feel like the goo balls need to be bigger also and alittle
    /// faster"): a tenth of a second off every throw.</summary>
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float BallSeconds = 0.45f;
    [Export(PropertyHint.Range, "0,0.2,0.005")] public float BallSecondsPerMetre = 0.02f;
    /// <summary>The ball's radius (metres); how far round where it lands it hurts; the width of the puddle it leaves, in the game's units (74 to
    /// the metre: 720 is 9.7 m). 356: twice the size it was (0.85 m, 2.0 m, 380 became 1.7 m, 3.2 m, 520). 367: bigger again, by
    /// four tenths each way.</summary>
    [Export(PropertyHint.Range, "0.3,4,0.05")] public float BallRadius = 2.4f;
    [Export(PropertyHint.Range, "0.5,8,0.1")] public float BallHurtRadius = 4.4f;
    [Export(PropertyHint.Range, "64,1200,8")] public float BallPuddleUnits = 720f;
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
    /// up, head over heels DiveFlips times and a half (363) -- and ROCKS go EVERYWHERE, each onto a marked spot. A SAILOR DIVE --
    /// stiff as a pole, tipped over once -- and ONE rock comes, big and fast, along the sand at Mario. Both = turn about, the flips
    /// first. 366: either way the rocks come out of the sand as his head meets it.</summary>
    [Export] public DiveKind DiveKinds = DiveKind.Both;
    /// <summary>358, THE BLOCKS (Jaysonn: "him spawning blocks for him to jump off of like in parthners in time"): how many wooden blocks
    /// he calls up; a block's size (metres); how far each is beyond the one before, and above it; seconds between two appearing.
    /// 363: they are A ROW, side by side (DiveBlockStep = the block's size, DiveBlockRise 0; a rise makes them a stair, as 358 had
    /// them). 366 (Jaysonn: "he shoulding be walking up the blocks like stairs it should just be the 3 blocks then his jumps off"):
    /// he does NOT go along them -- he comes down on the row's middle once, and they all burst under his push as he leaps.
    /// 369 (Jaysonn, having seen 366's as it was built: "his dive rock attack can slow down it looks unnautral"): the blocks
    /// come one after another again, 0.14 s apart (366 had 0.06: all but at once).</summary>
    [Export(PropertyHint.Range, "1,5,1")] public int DiveBlocks = 3;
    [Export(PropertyHint.Range, "1.5,5,0.1")] public float DiveBlockSize = 3.2f;
    [Export(PropertyHint.Range, "0,6,0.1")] public float DiveBlockStep = 3.2f;
    [Export(PropertyHint.Range, "0,4,0.1")] public float DiveBlockRise = 0f;
    [Export(PropertyHint.Range, "0.02,1,0.01")] public float DiveBlockEverySeconds = 0.14f;
    /// <summary>363, HIGH IN THE ARENA (Jaysonn, with a picture of Partners in Time's row of three blocks high over the brothers: "we
    /// can have him spawn the blocks high in the aerna like in the picture"): how high over the sand the row's top is (metres: the
    /// wall is 28.8 m tall before the roof closes in); how far from Mario it is called up, the way the player is looking (as far
    /// as the cave has room that way; with none, or with him hovering in the way, the nearest way round that has room and is
    /// clear of him); metres a second he flies up onto it from his hover, while it is still coming up (363: 18. 366: 30 --
    /// "should be quick also". 369: 16 -- "can slow down it looks unnautral": at 30 he was up 13 m in six tenths of a second,
    /// faster at the middle of it than anything else in the cave); and seconds he is on it, sunk into his stem and turned to
    /// Mario, before he leaps (366: 0.4; 369: 0.6, time for him to be seen to land and gather himself). THE GAME'S
    /// CAMERA SHOWS HIM UP THERE, from his calling the blocks until his head meets the sand (off: it is left alone, and he is over
    /// the top of the picture): it looks up until the top of his leap is in the picture, and draws back -- DiveCameraBack metres
    /// at most, and never through the cave's wall or into him -- until Mario is in it as well, small, at the bottom, as in
    /// Jaysonn's picture; 366: off the row it FOLLOWS HIM DOWN, and is level again as he hits the sand. It is the picture only
    /// that changes: the stick means what it did (SunshineCamera.SmsLookUpAt).</summary>
    [Export(PropertyHint.Range, "4,24,0.5")] public float DiveBlockHeight = 13f;
    [Export(PropertyHint.Range, "10,40,1")] public float DiveBlockAway = 26f;
    [Export(PropertyHint.Range, "6,60,1")] public float DiveFlyUpSpeed = 16f;
    [Export(PropertyHint.Range, "0.05,1.5,0.05")] public float DiveRowSeconds = 0.6f;
    [Export] public bool DiveCameraShows = true;
    [Export(PropertyHint.Range, "0,20,0.5")] public float DiveCameraBack = 12f;
    /// <summary>THE LEAP off the row, AT MARIO (366): how high over it he goes (metres); seconds he goes up (the sailor dive tips over
    /// in that time; the flip turns from the row to the sand; 366: 0.6, it was 0.95); seconds the sailor dive hangs head down
    /// before it drops. 363 (Jaysonn: "doing front flips"): how many WHOLE front flips he turns on his way from the row to the
    /// sand, before the half turn that takes him in head first (2: two and a half times head over heels).
    /// 369, HOW HARD HE COMES DOWN (metres a second squared): his own weight, 20 -- the same as slows him on his way up off the
    /// row (3.5 m in 0.6 s), so that up and down are ONE THROW of him. 366 let him fall by his body slam's 55: he went up like
    /// a thing thrown and came down like a thing shot, 16 m in three quarters of a second ("it looks unnautral"). At 20 he is
    /// a second and a quarter coming down.</summary>
    [Export(PropertyHint.Range, "1,10,0.5")] public float DiveLeapHeight = 3.5f;
    [Export(PropertyHint.Range, "0.3,3,0.05")] public float DiveLeapSeconds = 0.6f;
    [Export(PropertyHint.Range, "0,2,0.05")] public float DiveHangSeconds = 0.25f;
    [Export(PropertyHint.Range, "1,5,1")] public int DiveFlips = 2;
    [Export(PropertyHint.Range, "8,60,1")] public float DiveFallGravity = 20f;
    /// <summary>366, WHERE HE COMES DOWN (Jaysonn: "then his jumps off and when he hits the groud the rocks come out not later"): he
    /// leaps off the row at Mario and goes into the sand head first this far short of where Mario stood as he leapt (metres) --
    /// after the flips, and after a sailor dive (farther: the one rock needs room to be seen coming). A dark patch lies there
    /// from the moment he leaps; its edge is how far round his head's meeting the sand a Mario under him is hurt and thrown
    /// clear (DiveLandRadius). THERE AND THEN THE ROCKS COME OUT of the sand, and there he comes up out of breath.
    /// 378: 14 m short after a sailor dive (it was 12): the bigger rock's catching edge is 4.9 m ahead of its middle, and from
    /// 12 m it was level with a Mario who stood on its line 0.88 s after it first showed -- driven, a player's 0.3 s to see it
    /// left him 0.6 m clear. From 14 m it is 1.2 s.</summary>
    [Export(PropertyHint.Range, "3,20,0.5")] public float DiveLandShort = 8f;
    [Export(PropertyHint.Range, "3,24,0.5")] public float AimedLandShort = 14f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float DiveLandRadius = 3f;
    /// <summary>THE ROCKS, after a flip -- 366: all of them burst out of the sand at once, where and when he goes in. ROUND MARIO: how
    /// many in rounds 1 and 2 and in round 3; how far from the spot Mario is on the others come down (a ring round it: the first
    /// comes down on him); a rock's flight (the time to get out from among the marks), how far round its landing it hurts, and
    /// its radius. 369: the flight is 1.6 s (it was 1.25) and the arc 7 m high (it was 9): a rock thrown, not one shot -- see
    /// RockLobHeight. 371 (Jaysonn: "lets add more rocks for the fron tflip dive"): 7 and 8 round Mario (they were 5 and 7): the
    /// one on him and a ring of six, of seven in round 3. No more on the ring at RockSpreadRadius 5: an eighth would leave
    /// 0.2 m between two marks' hurting edges, and between any two marks there is to be room to stand (0.6 m and more). The
    /// rest of the more go everywhere (DiveRocksWide).</summary>
    [Export(PropertyHint.Range, "1,12,1")] public int DiveRocks = 7;
    [Export(PropertyHint.Range, "1,12,1")] public int DiveRocksLast = 8;
    [Export(PropertyHint.Range, "2,10,0.1")] public float RockSpreadRadius = 5f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float RockLobSeconds = 1.6f;
    /// <summary>363, EVERYWHERE (Jaysonn: "doing front flips to then spit rocks everywhere"): how many MORE rocks come out over
    /// the rest of the cave, in rounds 1 and 2 and in round 3 -- each to its own bearing from Mario, evenly round, between
    /// RockWideFrom and RockWideTo metres from him (never nearer: between the ring and them there is room to stand) -- and how much
    /// longer a rock flies for each metre it goes beyond the ring (seconds). 371: 15 and 21 (they were 8 and 11), so that 22
    /// rocks come out after the flips where 13 did, and 29 for 18 in round 3.</summary>
    [Export(PropertyHint.Range, "0,24,1")] public int DiveRocksWide = 15;
    [Export(PropertyHint.Range, "0,24,1")] public int DiveRocksWideLast = 21;
    [Export(PropertyHint.Range, "7,20,0.5")] public float RockWideFrom = 9.5f;
    [Export(PropertyHint.Range, "10,40,0.5")] public float RockWideTo = 24f;
    [Export(PropertyHint.Range, "0,0.1,0.005")] public float RockSecondsPerMetre = 0.025f;
    /// <summary>358: how high over the straight line to its mark a lobbed rock goes (metres). High, it comes down steeply on its mark;
    /// on a flat arc a rock bound for a mark beyond Mario went through him on its way there (driven: on the ledge, between the marks).
    /// 369: this is the height of the ones ROUND MARIO (in the air RockLobSeconds), and with that time it gives the rocks their
    /// weight: 7 m in 1.6 s is 22 m a second squared, a thing thrown (9 m in 1.25 s was 46: "it looks unnautral"). A rock that
    /// is longer in the air, bound for the far side of the cave, goes HIGHER by that same weight, as a longer throw does -- half
    /// as high again at the most.</summary>
    [Export(PropertyHint.Range, "2,16,0.5")] public float RockLobHeight = 7f;
    [Export(PropertyHint.Range, "0.5,5,0.1")] public float RockHurtRadius = 1.8f;
    [Export(PropertyHint.Range, "0.3,1.6,0.05")] public float RockRadius = 0.8f;
    /// <summary>THE ONE, after a sailor dive -- 366: it comes out of the sand where and when he goes in: its radius (it is twice
    /// that tall), its speed (metres a second: Mario sprints at 12.9), and how much of the way it is aimed ahead of a Mario who
    /// is moving (1 = where he will be when it gets there).
    /// 371 (Jaysonn: "lets make the one rock huge for the streight dive"): IT IS HUGE, 3 m in radius (it was 1.2): six metres
    /// through, four times Mario's height. It takes him whose feet are under 1.7 times its radius, 5.1 m, and a held jump
    /// clears 3.4: it is NOT TO BE JUMPED (at 2 m and under it still is). It heaves up out of the sand already rolling -- a
    /// second of it, where the small one took a quarter: GET OUT OF ITS WAY, or be on the ledge, back from its edge
    /// (SmsPeteyRock). FLUDD says so as he leaves the row for the first such dive (HintBigRock; not said of a rock small
    /// enough to jump).
    /// 378 (Jaysonn, playtest 7: "the rock should be bigger for the stright dive and i dont think we need the path"): 4.5 m in
    /// radius, NINE METRES THROUGH; it catches 4.9 m to each side and is 1.8 s coming up. And its way is no longer marked
    /// on the sand (371's lane, 376's lane back): only its shadow is under it (header item 31).</summary>
    [Export(PropertyHint.Range, "0.5,8,0.05")] public float AimedRockRadius = 4.5f;
    [Export(PropertyHint.Range, "3,25,0.5")] public float RockRollSpeed = 14f;
    [Export(PropertyHint.Range, "0,1,0.05")] public float AimedRockLead = 0.9f;
    /// <summary>The rocks out, he comes up where he went in OUT OF BREATH: stuck and dazed, as after a knock-down, for this long -- the opening.</summary>
    [Export(PropertyHint.Range, "1,20,0.5")] public float DiveBreathSeconds = 6f;
    /// <summary>355: what FLUDD says the first time he comes up out of breath after a dive, on the HUD's balloon; empty = nothing.
    /// Round 2 opens with the dive and its hover is too short for the hose (354): this is the round's way in, said at the moment it is
    /// there. Said once, and never on top of FLUDD's two boxes about his head (which come again by their own rule if he is left).</summary>
    [Export(PropertyHint.MultilineText)] public string HintWornOut = "He's worn out!\nGo for the\nhead!";
    /// <summary>371: what FLUDD says as he leaves his row for his first SAILOR DIVE, when the one rock is too big to jump (its
    /// catching height, 1.7 times AimedRockRadius, over the 3.4 m a held jump clears); empty = nothing. One box, said once.</summary>
    [Export(PropertyHint.MultilineText)] public string HintBigRock = "That rock is\ntoo big to\njump! Get out\nof its way!";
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
    /// <summary>368, PIRANHA PLANTS OUT OF HIS GOOP, AS IN THE NORMAL FIGHT (Jaysonn: "should spawn gooble and prihrna plants like in
    /// the normal fight"): a goop ball that comes down on the sand and misses Mario plants a piranha in its puddle, as a seed
    /// does (off = only his seeds plant them). Not with MaxPiranhas in the cave already; not nearer another of them than
    /// BallPiranhaApart (metres), nor nearer Mario than BallPiranhaClear (it comes up solid). The Goobles are not his: they are
    /// the level's node GoopEnemies (an SmsPollutionSpawner, as his room has), with their own knobs there.</summary>
    [Export] public bool BallPiranhas = true;
    [Export(PropertyHint.Range, "2,12,0.5")] public float BallPiranhaApart = 4.5f;
    [Export(PropertyHint.Range, "1,8,0.5")] public float BallPiranhaClear = 3f;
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
    /// <summary>385 (Jaysonn, playtest 8: "the spin attack when he hits the wall needs a somtype of bonk effect. do somthing sms
    /// themed for this"), THE BONK, made of what the game itself does when something hits a wall. As his spin meets stone: the
    /// game STOPS for SpinBonkFreezeSeconds (a true freeze, the pound's own; 0 = none) with a white burst SpinBonkBurstSize
    /// metres across where he struck, he shudders and the camera is kicked (the pound's PoundShudder and PoundKick); the
    /// game's wall-hit puff goes off there, its ring of smoke against the face he struck (SpinBonkPuffScene; empty =
    /// assets/Sms/Fx/EnemyWallHit.tscn -- its puffs only: the splat that comes with them is a goop enemy's, left out) and
    /// its bonk STARS go up from over his head (SpinBonkStarsScene; empty = assets/Sms/Fx/BonkStars.tscn -- Mario's own,
    /// SpinBonkStars of them), both SpinBonkScale times their size: he is a great deal bigger than what they were drawn for.
    /// A handful more, half as many and half that size, go off the stone itself: a Mario who stands on the ledge where he
    /// strikes has Petey's body filling his picture, and sees these.
    /// And while he lies on his back, his navel open, he SEES STARS: a few more of them go up from over his head every
    /// SpinDizzySeconds (0 = none), until he is pounded or gets up. SpinBonk off = none of it, the crash as 352 had it.</summary>
    [Export] public bool SpinBonk = true;
    [Export(PropertyHint.Range, "0,0.4,0.01")] public float SpinBonkFreezeSeconds = 0.12f;
    [Export(PropertyHint.Range, "0,20,0.5")] public float SpinBonkBurstSize = 7f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float SpinBonkScale = 3f;
    [Export(PropertyHint.Range, "1,40,1")] public int SpinBonkStars = 14;
    [Export(PropertyHint.Range, "0,3,0.05")] public float SpinDizzySeconds = 0.55f;
    [Export] public PackedScene SpinBonkStarsScene;
    [Export] public PackedScene SpinBonkPuffScene;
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
    /// <summary>Seconds he stands with them between one throw and the next, turning to Mario (each round after the first he is
    /// RoundSpeedUp faster in all of it -- his clips too: the wind-up of a throw is 0.9 s -- and so are a cage's flight and its tumbling).</summary>
    [Export(PropertyHint.Range, "0.1,3,0.05")] public float CageHoldSeconds = 0.4f;
    /// <summary>381, HE GOES AFTER MARIO SWINGING THEM, before he throws them: how many swings (0 = none: he throws at once, as
    /// 365 had it), his right cage and his left turn about. Before each he HOPS over the sand to where the cage's ring goes
    /// through the place Mario stands on -- CageReach from him (metres: the cage runs round him that far out, its vine low
    /// over the sand between it and him) -- no farther in one hop than CageHopMetres (0 = he never hops: he swings where he
    /// stands, as 353 had it). The VINE trips a Mario whose feet are under CageVineClear (metres: a jump clears it); the CAGE
    /// takes one under CageClear (below: a jump at its highest), so be out of its band -- or in close, and in the air.</summary>
    [Export(PropertyHint.Range, "0,8,1")] public int CageSwings = 4;
    [Export(PropertyHint.Range, "7,16,0.5")] public float CageReach = 11f;
    [Export(PropertyHint.Range, "0,24,0.5")] public float CageHopMetres = 14f;
    [Export(PropertyHint.Range, "0.5,3,0.1")] public float CageVineClear = 1.7f;
    /// <summary>385 (Jaysonn, playtest 8: "the cage attack might be allit rushed looking. it just feels unusally fast compared
    /// to other attacks"), THE PACE OF HIS SWINGS: the share of their own speed at which the hop's and the swing's clips are
    /// played, and everything keyed to them with it -- the sink into his stem, the hop's time in the air, the wind-up (the
    /// tell), the sweep, the beat after it. 1 = as 381 had it: in round 3, where his cages are, a hop 0.29 s in the air, a
    /// wind-up of 0.48 s and a cage that went 165 degrees round him, 32 m of sand, in 0.44 s. 0.6: 0.48 s, 0.81 s and
    /// 0.74 s. The throws that follow are 365's, as they were.</summary>
    [Export(PropertyHint.Range, "0.3,1.5,0.05")] public float CageSwingPace = 0.6f;
    /// <summary>THE THROW (365). Seconds a cage flies from his leaf to its patch on the sand -- the time to get off it: the patch is
    /// fixed as the cage leaves him -- and how far round the patch's middle it hurts as it comes down (metres: the patch's edge).</summary>
    [Export(PropertyHint.Range, "0.4,2,0.05")] public float CageFlySeconds = 0.8f;
    [Export(PropertyHint.Range, "1.5,5,0.1")] public float CageLandRadius = 2.6f;
    /// <summary>THE TUMBLING (365). Landed, it tumbles on at where Mario is: metres a second as it begins, the metres in which it slows
    /// to a stop, and how fast its way bends after him (degrees a second: 0 = straight on). And how high off the sand Mario's feet
    /// have to be for it to go under him (metres: a jump is 3.4; a cage on its side is 3.2 through).</summary>
    [Export(PropertyHint.Range, "4,30,0.5")] public float CageTumbleSpeed = 15f;
    [Export(PropertyHint.Range, "2,25,0.5")] public float CageTumbleMetres = 10f;
    [Export(PropertyHint.Range, "0,180,5")] public float CageTumbleTurnDegPerSecond = 50f;
    [Export(PropertyHint.Range, "2,6,0.1")] public float CageClear = 3.3f;
    /// <summary>Seconds the cage is fast in the sand and he hauls at it -- the time to GROUND POUND IT OPEN; and, burst under him, how
    /// long he then lies on his back with his navel open (the game's own tumble).</summary>
    [Export(PropertyHint.Range, "1.5,12,0.5")] public float CageStuckSeconds = 4f;
    [Export(PropertyHint.Range, "2,20,0.5")] public float CageDownSeconds = 7f;
    /// <summary>What FLUDD says the first time a cage is fast in the sand (and again after HintAgainAfterMisses of them have gone
    /// unbroken), on the HUD's balloon; empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintCage = "That cage is\nstuck in the\nsand. Pound\nit open!";
    /// <summary>365: what FLUDD says the first time he lifts a cage to throw it (once a fight); empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintThrow = "He throws them\nwhere you run!\nKeep turning!";
    /// <summary>381: what FLUDD says the first time he winds up a swing (once a fight); empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintSwing = "He swings his\ncages! Jump\nthe vine or\nget clear!";
    /// <summary>The sounds of it, from the game's own bank (empty = none): his heave as he hauls them up, each throw, the cage coming
    /// down, the cage fast in the sand, and a cage bursting.</summary>
    [Export] public string CageHaulSe = "MSD_SE_BS_BSPAKU_GETUP1", CageSwingSe = "MSD_SE_BS_BSPAKU_SWING", CageLandSe = "MSD_SE_BS_BSPAKU_FALL_END", CageStickSe = "MSD_SE_OBJ_KUGI_IMPACT", CageBreakSe = "MSD_SE_EN_PAKKUN_RIP";

    [ExportGroup("His stomps (382)")]
    /// <summary>HE STOMPS: one of his attacks from the air from this round on (1 = from the start; 4 = never), after the round's
    /// dive and before his goop balls. He comes down onto the sand and LEAPS AT MARIO, Stomps times: he sinks into his stem (the
    /// tell), springs, and is in the air StompAirSeconds, up to StompHeight over the sand, no farther than StompMetres -- to
    /// where Mario stood as he sprang. His SHADOW lies there from that moment (its edge is where his body hurts: SlamRadius),
    /// and from where he lands a WAVE OF SAND runs out StompWaveMetres (the slam's wave: RingSpeed, RingBand,
    /// RingClearHeight -- a jump clears it) and a puddle of his goop is left, StompPuddleUnits wide in the game's units (74
    /// to the metre; 0 = none). Each round after the first he is RoundSpeedUp faster in all of it.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int StompsFromRound = 2;
    [Export(PropertyHint.Range, "1,6,1")] public int Stomps = 3;
    [Export(PropertyHint.Range, "0.4,2,0.05")] public float StompAirSeconds = 0.8f;
    [Export(PropertyHint.Range, "2,12,0.5")] public float StompHeight = 7f;
    [Export(PropertyHint.Range, "4,40,1")] public float StompMetres = 26f;
    [Export(PropertyHint.Range, "6,40,1")] public float StompWaveMetres = 16f;
    [Export(PropertyHint.Range, "0,1200,8")] public float StompPuddleUnits = 400f;
    /// <summary>What FLUDD says as he comes down for his first stomps (once a fight); empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintStomp = "He's stomping!\nRun from his\nshadow, then\njump the wave!";

    [ExportGroup("His storm (383)")]
    /// <summary>HIS STORM, a round's special: straight after the roar that opens round StormFromRound and each round after it
    /// (2 = from round 2; 4 = never), in the fight itself (OnlyAttack = Both; StormOnly does it from every hover, to look at
    /// it). 386: a round has one opening, and a round the stone heads open (StoneHeadsFromRound: round 3) has no storm --
    /// as the scene stands his storm opens round 2. The water does nothing to him while it lasts. He flies to the cave's middle (StormFlySpeed, metres a second) and
    /// hangs StormHeight over its sand (his feet, metres); then three stages, each marked on the sand before it lands.</summary>
    [Export(PropertyHint.Range, "2,4,1")] public int StormFromRound = 2;
    [Export(PropertyHint.Range, "2,12,0.5")] public float StormHeight = 3f;
    [Export(PropertyHint.Range, "4,30,0.5")] public float StormFlySpeed = 16f;
    /// <summary>The game's camera shows him at the two moments of his storm that are his to be seen in, as it does for his roar
    /// (RoarCameraShows; StormShown): on his way to the cave's middle, and from his rearing back for the big one until it is
    /// down -- it looks up until the top of him is in the picture and draws back, Mario kept in it (seen: as played, at the
    /// camera's own angle, his head was over the top of the picture as he reared back, and the big one was first seen as it
    /// came down). Through the spiral and the packs the camera is left as it is: there the marks on the sand are what the
    /// player has to see, and it looks down at them. Only the picture changes. Off = the camera is left as it is throughout.</summary>
    [Export] public bool StormCameraShows = true;
    /// <summary>1, THE SPIRAL. He turns like a top (StormSpinDegPerSecond) and flings goop off himself in StormArms arms:
    /// StormSteps times, StormStepSeconds apart, a ball for each arm -- the first ring of them StormFromMetres from the
    /// cave's middle, the last StormToMetres, each ring StormTwistDeg round from the one before (so the arms curl), and one
    /// arm laid through the place Mario stands on as it begins. Each is in the air StormFallSeconds, over its own dark patch.</summary>
    [Export(PropertyHint.Range, "1,5,1")] public int StormArms = 3;
    [Export(PropertyHint.Range, "2,10,1")] public int StormSteps = 7;
    [Export(PropertyHint.Range, "0.2,1.5,0.05")] public float StormStepSeconds = 0.45f;
    [Export(PropertyHint.Range, "0,60,1")] public float StormTwistDeg = 25f;
    [Export(PropertyHint.Range, "2,12,0.5")] public float StormFromMetres = 6f;
    [Export(PropertyHint.Range, "12,34,0.5")] public float StormToMetres = 33f;
    [Export(PropertyHint.Range, "0.6,2.5,0.05")] public float StormFallSeconds = 1.1f;
    [Export(PropertyHint.Range, "90,900,10")] public float StormSpinDegPerSecond = 420f;
    /// <summary>2, THE PACKS. StormPacks times, StormPackSeconds apart, he spits three balls at once: a clover of three patches,
    /// their middles StormPackSpread (metres: less than StormHurtRadius, or the clover has a hole in its middle) from the
    /// place Mario will be when they land if he runs on as he is running -- where he stands, if he stands.</summary>
    [Export(PropertyHint.Range, "0,6,1")] public int StormPacks = 3;
    [Export(PropertyHint.Range, "0.6,3,0.05")] public float StormPackSeconds = 1.1f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float StormPackSpread = 2.2f;
    /// <summary>How long a pack's balls are in the air, from however near he spits them (seconds): the time to get clear of the
    /// clover, 5.2 m from its middle to its edge.</summary>
    [Export(PropertyHint.Range, "0.5,2,0.05")] public float StormPackFallSeconds = 1.0f;
    /// <summary>A ball of the spiral and of the packs: its radius, how far round its landing it hurts (its patch's edge), and
    /// the width of the puddle it leaves, in the game's units (74 to the metre; 0 = none).</summary>
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float StormBallRadius = 1.5f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float StormHurtRadius = 3f;
    [Export(PropertyHint.Range, "0,1200,8")] public float StormPuddleUnits = 400f;
    /// <summary>3, THE BIG ONE (off = the storm ends with its packs). He rears back for StormBigWindSeconds while a great dark
    /// patch -- StormBigHurtRadius to its edge -- comes after Mario over the sand at StormBigFollowSpeed (metres a second:
    /// Mario sprints at 12.9); as the ball leaves his mouth the patch lies still. The ball is StormBigRadius across its
    /// middle and StormBigSeconds in the air. Where it lands it leaves a puddle StormBigPuddleUnits wide, and the slam's wave
    /// of sand runs out from there to StormBigWaveMetres (0 = no wave).</summary>
    [Export] public bool StormBigOne = true;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float StormBigWindSeconds = 1.2f;
    [Export(PropertyHint.Range, "0.8,3,0.05")] public float StormBigSeconds = 1.5f;
    [Export(PropertyHint.Range, "2,8,0.1")] public float StormBigRadius = 4.5f;
    [Export(PropertyHint.Range, "4,14,0.5")] public float StormBigHurtRadius = 8f;
    [Export(PropertyHint.Range, "0,14,0.5")] public float StormBigFollowSpeed = 7f;
    [Export(PropertyHint.Range, "0,1600,8")] public float StormBigPuddleUnits = 1200f;
    [Export(PropertyHint.Range, "0,40,1")] public float StormBigWaveMetres = 24f;
    /// <summary>AFTER IT HE IS SPENT: he sinks to his hover's height and hangs there, heaving, for this long before he goes on
    /// with the round (seconds; 0 = he goes on at once) -- longer than the hose needs: it is FLUDD's chance to bring him down.</summary>
    [Export(PropertyHint.Range, "0,10,0.5")] public float StormSpentSeconds = 6.5f;
    /// <summary>Spent, he comes down for this many of the hose's drops (0 = FlyHitsToFall, as in any hover): he is worn out.
    /// 110 is 1.2 s of water. (In the fight, over the goop his storm had left and among its Goobles, the run to him and
    /// FlyHitsToFall's 2.4 s of water did not fit into StormSpentSeconds in either of two storms.)</summary>
    [Export(PropertyHint.Range, "0,1000,1")] public int StormSpentDrops = 110;
    /// <summary>What FLUDD says as his first storm begins, and the first time he hangs spent after one (once a fight each);
    /// empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintStorm = "A goop storm!\nWatch the dark\nmarks and\nkeep moving!";
    [Export(PropertyHint.MultilineText)] public string HintStormSpent = "He's worn out!\nSpray him\ndown now!";

    [ExportGroup("The stone heads (386)")]
    /// <summary>386 (Jaysonn, of the attacks put to him after playtest 8: "8 for sure would be really cool"), HE WAKES THE
    /// STONE HEADS, a round's opening: THE ROAR THAT OPENS ROUND StoneHeadsFromRound (3, the last) and each round after it
    /// wakes them (4 = never). A round has one opening: where the heads wake his storm does not come, so round 2 opens with
    /// his storm and round 3 with the heads. (A first build had it among his attacks from the hover, third in round 2 and
    /// fifth in round 3: the whole fight, played through, never came to it -- each hit was made out of an attack before
    /// it.) While his mouth is wide in that roar the cave's three stone Piranha heads, on its ledge, wake one after another
    /// (SmsPeteyStoneHead) -- dust off them, goop in their mouths, gnashing -- and he flies up over the cave's middle,
    /// StoneHeadsHeight over its sand, out of the water's reach, and hangs there. (With OnlyAttack = StoneHeadsOnly, to
    /// look at it from any hover, he flies there first and roars for them there.)
    /// Each SPITS A BALL OF GOOP at where Mario stands, StoneSpitSeconds after its last (it shuts
    /// its mouth and a bubble of goop swells at its lips for 0.8 s first; the bubble leaves it as the ball, which
    /// is the goop ball of his volleys, StoneBallRadius in radius, StoneBallSeconds in
    /// the air from any distance over its own dark patch, hurting StoneHurtRadius round where it lands and leaving a puddle
    /// StonePuddleUnits wide; it raises no piranha and cannot be sprayed back). FLUDD'S WATER ON A HEAD WASHES THE GOOP OUT
    /// OF IT AND SHUTS IT: StoneShutDrops drops anywhere on it (a second of water kept on it; the goop in its mouth shrinks as
    /// they land -- a first build took 30, a third of a second: a touch of the stream in passing shut it, and nothing of the
    /// washing was seen), and water on it breaks off a spit (its bubble bursts). From the sand the stream has to come up over
    /// the ledge's curb (R held, a short pull back on the stick); from the ledge beside a head the plain stream is on it. ALL
    /// THREE SHUT and he chokes on his roar and drops into the sand, stuck and dazed (StoneHeadsShutDropsHim; off = he only
    /// flies on): the pound's opening -- and the heads stay shut while he lies there, and are the stone they were carved as
    /// once he is out of the sand. Not all shut StoneHeadsSeconds after he has come to hang over the middle, they go back to
    /// sleep and he flies on to the round's attacks.</summary>
    [Export(PropertyHint.Range, "2,4,1")] public int StoneHeadsFromRound = 3;
    [Export(PropertyHint.Range, "6,24,0.5")] public float StoneHeadsHeight = 13f;
    [Export(PropertyHint.Range, "8,90,1")] public float StoneHeadsSeconds = 40f;
    [Export(PropertyHint.Range, "2,20,0.5")] public float StoneSpitSeconds = 8f;
    [Export(PropertyHint.Range, "0.8,3,0.1")] public float StoneBallSeconds = 1.8f;
    [Export(PropertyHint.Range, "0.5,3,0.05")] public float StoneBallRadius = 1.5f;
    [Export(PropertyHint.Range, "1,6,0.1")] public float StoneHurtRadius = 3f;
    [Export(PropertyHint.Range, "0,1024,10")] public float StonePuddleUnits = 320f;
    [Export(PropertyHint.Range, "1,400,1")] public int StoneShutDrops = 90;
    [Export] public bool StoneHeadsShutDropsHim = true;
    /// <summary>What FLUDD says as the heads first wake (once a fight; empty = nothing), and their sounds from the game's own
    /// bank: a head's waking, its spit, its shutting on the water.</summary>
    [Export(PropertyHint.MultilineText)] public string HintStoneHeads = "Stone heads!\nWash the goop\nout of them!";
    [Export] public string StoneWakeSe = "MSD_SE_BS_BSPAKU_GETUP2", StoneSpitSe = "MSD_SE_BS_BSPAKU_SHOOT", StoneShutSe = "MSD_SE_BS_BSPAKU_GARGLE";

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
    /// head's swing stays over the sand, short of the ledge: on the ledge Mario is out of its reach). How hard a hit throws Mario
    /// (the game's units a tick, as the bite's throw).
    /// 370, IT SWINGS IN ALL DIRECTIONS (Jaysonn: "the swinging attack with the head should be able to swing in all directions"):
    /// at the end of each pass the line of the next is chosen -- through the spot under the block and where Mario stands then,
    /// never through Petey -- and the head goes round to it at the top of its swing (a quarter turn at the most; the other way
    /// round, up to half a turn, where Petey hovers in the shorter way).
    /// HangStepDeg is how far round from the line before the next lies when Mario is under the block and there is nothing to aim
    /// at (degrees: 60 takes it through three lines and back to the first; 0 = over a Mario who stands under it, it keeps
    /// the one line).
    /// 380 (Jaysonn, playtest 7: "the hanging head attack needs to feel more like phycisa swinging"): IT SWINGS AS A WEIGHT ON A
    /// CORD SWINGS (header item 33; SmsPeteyHangHead). HangSwingSeconds and HangSwingDeg are still how long a pass takes and
    /// how far it goes: the weight it swings by is reckoned from them. How fast it goes round at the top of its swing is no
    /// longer a knob (370's HangTurnDegPerSecond, 120, is gone): it is the rate a ball whirled on that cord goes round at,
    /// 139 degrees a second as these stand, and faster with a quicker swing.</summary>
    [Export(PropertyHint.Range, "0,12,0.5")] public float HangFollowSpeed = 4.5f;
    [Export(PropertyHint.Range, "5,30,0.5")] public float HangRoom = 25f;
    [Export(PropertyHint.Range, "0,90,5")] public float HangStepDeg = 60f;
    [Export(PropertyHint.Range, "4,60,1")] public float HangThrowSpeed = 30f;
    /// <summary>What FLUDD says as he spits the block up for the first time, on the HUD's balloon; empty = nothing.</summary>
    [Export(PropertyHint.MultilineText)] public string HintHang = "Jump that head\nwhen it swings\nat you!";
    /// <summary>The sounds of it, from the game's own bank (empty = none): his spit (the game's own for his goop ball), each pass of
    /// the head (his leaves' swish, played high) and the block bursting (his landing's thud, played high).</summary>
    [Export] public string HangSpitSe = "MSD_SE_BS_BSPAKU_SHOOT", HangSwingSe = "MSD_SE_BS_BSPAKU_SWING", HangBurstSe = "MSD_SE_BS_BSPAKU_FALL_END";

    [ExportGroup("The openings his attacks leave (372)")]
    /// <summary>372, EVERY ATTACK ITS OWN OPENING (Jaysonn: "im feeling like the fight is kinda boring what else should we do?" -- and
    /// of the answer, "go and do all of these i like them all"). Three of his attacks from the air left none: the slam, his
    /// hanging head and his goop balls were only to be got through, until a dive, a spin or a cage came round again.
    /// THE SLAM THAT MISSES: he has thrown himself flat on the sand for nothing, and lies there ON HIS BACK with his navel
    /// open for this many seconds (the game's own tumble: the pound on his navel, as after a spin that met something) before
    /// he gets up. 0 = he gets up at once, as he did. A slam that lands on Mario leaves nothing.</summary>
    [Export(PropertyHint.Range, "0,12,0.5")] public float SlamDownSeconds = 4f;
    /// <summary>HIS HANGING HEAD LED INTO HIM: a pass aimed at Mario that has Petey on its line -- on Mario's side of the block, within
    /// the head's reach -- is no longer turned aside for him: the head comes down at Mario, goes on, and STRIKES PETEY out of
    /// the air. He goes over on his back, his navel open for HangDownSeconds, and head and block burst. Off: it never goes
    /// through him, as 370 had it.</summary>
    [Export] public bool HangStrikesHim = true;
    [Export(PropertyHint.Range, "2,20,0.5")] public float HangDownSeconds = 5f;
    /// <summary>A GOOP BALL SPRAYED BACK: a ball that comes down on a Mario whose spray nozzle is running, turned its way, is thrown
    /// back by the water -- it flies back into his mouth in BallBackSeconds and he CHOKES on it: out of the air, into the
    /// sand, stuck and dazed as when the hose alone brings him down. So on his goop balls' turn: stand, face him, and keep R
    /// held. (This many of FLUDD's drops on a ball in the air turn it round as well; the plain stream runs too low to put
    /// them there -- one aimed up can.) 0 = the water does nothing to a ball.</summary>
    [Export(PropertyHint.Range, "0,40,1")] public int BallBackDrops = 3;
    [Export(PropertyHint.Range, "0.1,1.5,0.05")] public float BallBackSeconds = 0.3f;
    /// <summary>What FLUDD says of each, once, on the HUD's balloon (empty = nothing): the first time he lies on his back after a slam
    /// that missed; of his hanging head, after its first box (HintHang) -- straight after it where he watches the head to
    /// its end, and (374) as his NEXT hang begins where he goes on with it still up: the next attack's own box is due
    /// before two could be read; and as he winds up for his first volley of goop balls from round 2 on (in round 1 the hose
    /// alone has him down).</summary>
    [Export(PropertyHint.MultilineText)] public string HintSlamDown = "He missed!\nPound his\nbelly!";
    [Export(PropertyHint.MultilineText)] public string HintHangAtHim = "Lead that head\ninto him!";
    [Export(PropertyHint.MultilineText)] public string HintBallBack = "Spray his goop\nball back at\nhim!";

    [ExportGroup("The ledge's vines (373)")]
    /// <summary>373, THE LEDGE IS NO PLACE TO WAIT (Jaysonn: "go and do all of these i like them all" -- the second of the five).
    /// From the ledge four of his six attacks cannot be reached, and the drive of the whole fight stood on it 40 s at a time.
    /// Now a Mario who stays up there has the cave's own thorny vines come for him (SmsPeteyLedgeVines): after this many
    /// seconds on the ledge -- counted while Petey is up and about, run down twice as fast while Mario is off it; 0 = never
    /// -- they come up out of the ledge in a ring round where he stands and over LedgeVineTellSeconds curl in over him, a
    /// dark patch under them (LedgeVineReach round the spot), and LASH: a Mario still on the ledge within the patch is hurt
    /// and thrown down onto the sand. If he is up there still, they come again LedgeVineAgainSeconds after they have gone.
    /// They do not come while Petey SPINS (the ledge is the spin's answer), lies on his back or is stuck and dazed (the
    /// pound's moment), nor after his end. So the ledge is a place to jump to -- for the spin; for the huge rock, which
    /// breaks against it -- not to sit.</summary>
    [Export(PropertyHint.Range, "0,30,0.5")] public float LedgeVineSeconds = 5f;
    [Export(PropertyHint.Range, "0.5,10,0.5")] public float LedgeVineAgainSeconds = 2f;
    [Export(PropertyHint.Range, "0.4,4,0.1")] public float LedgeVineTellSeconds = 1.2f;
    [Export(PropertyHint.Range, "1.5,8,0.5")] public float LedgeVineReach = 3.5f;
    /// <summary>What FLUDD says the first time they come up, on the HUD's balloon; empty = nothing. Their sounds, from the game's
    /// own bank (empty = none): their coming up (his leaves' swish, played low) and the lash (the same, played high).</summary>
    [Export(PropertyHint.MultilineText)] public string HintLedgeVines = "Thorns on the\nledge! Don't\nstay up there!";
    [Export] public string VineCreepSe = "MSD_SE_BS_BSPAKU_SWING", VineLashSe = "MSD_SE_BS_BSPAKU_SWING";

    [ExportGroup("His attacks overlap (374)")]
    /// <summary>374, HIS ATTACKS OVERLAP (Jaysonn: "go and do all of these i like them all" -- the third of the five: "The hanging
    /// head keeps swinging while he spits or throws cages, and he goes from one attack straight into the next").
    /// HIS HANGING HEAD STAYS UP: from this round on (4 = never: he watches it to its end, as he did) he watches it go by
    /// HangWatchSwings times and then goes straight on to his next attack, and it swings on over Mario for the passes it has
    /// left -- through his goop balls, his cages, a take-off, a flight, a hover. It is called back as he begins a slam, a
    /// dive or a spin, and whenever he is knocked out of the air. Only in the fight itself: with OnlyAttack set to one
    /// attack, that attack is as it was.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int HangStaysFromRound = 2;
    [Export(PropertyHint.Range, "0,6,1")] public int HangWatchSwings = 1;
    /// <summary>HE CHAINS: from this round on (4 = never) an attack that leaves him up and unopened -- his hanging head, his goop
    /// balls, his cages when he lets them go -- is followed straight by the next of the round's: no flight to a new spot,
    /// and of the hover's wait no more than ChainHoverSeconds. His slam, his dive and his spin end a chain: each leaves its
    /// own opening, and after it he flies and hovers as he did.</summary>
    [Export(PropertyHint.Range, "1,4,1")] public int ChainFromRound = 2;
    [Export(PropertyHint.Range, "0,3,0.1")] public float ChainHoverSeconds = 0.5f;

    [ExportGroup("The pound felt, his petals, the round's roar (375)")]
    /// <summary>375, THE POUND FELT (Jaysonn: "go and do all of these i like them all" -- the fourth of the five: "At hits 2 and 4
    /// he bursts out roaring and the cave shakes. Each pound gets a short freeze-frame and a camera kick, and he loses a petal
    /// per hit so his health shows"). Each pound that counts -- on his head or on his navel -- STOPS THE GAME for this many
    /// seconds of the wall clock (0 = no freeze), the last pound for PoundFreezeLastSeconds: a true freeze, King Boo's way,
    /// not a slowing (SmsPeteyPoundFx). Through it a white burst PoundBurstSize metres across and a ring that runs out to
    /// PoundRingSize go out from the spot, and he shudders PoundShudder metres about his place; as the game runs again the
    /// camera is kicked PoundKick (the camera's own damage shake, times this; 0 = no kick).</summary>
    [Export(PropertyHint.Range, "0,0.6,0.01")] public float PoundFreezeSeconds = 0.16f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float PoundFreezeLastSeconds = 0.4f;
    [Export(PropertyHint.Range, "0,30,0.5")] public float PoundBurstSize = 11f;
    [Export(PropertyHint.Range, "0,40,0.5")] public float PoundRingSize = 18f;
    [Export(PropertyHint.Range, "0,1,0.01")] public float PoundShudder = 0.25f;
    [Export(PropertyHint.Range, "0,3,0.1")] public float PoundKick = 1.2f;
    /// <summary>HIS PETALS SHOW HIS HEALTH: the twelve round his head come off with his hit points -- with six hits two a hit, so
    /// the petals he has left are the hits he has left, twice over; a dead Petey has none. Each falls from where it grew.
    /// Off = he keeps all twelve.</summary>
    [Export] public bool PetalsShowHealth = true;
    /// <summary>THE ROUND'S ROAR: the hit that ends a round, while he has hit points left (hits 2 and 4 of six), makes him angry.
    /// The next time he is up in the air -- out of the sand after a pound on his head, which he now BURSTS out of
    /// RoarRiseSpeedUp times as fast in a bigger burst of sand; or off the sand after a pound on his navel -- he ROARS for
    /// RoarSeconds, arms wide, and THE CAVE SHAKES RoarShakes times: the camera, the pad, and sand thrown up all over the
    /// floor. He does nothing else while he roars and the water does nothing to him; then he flies, and the new round's
    /// attacks begin. Off = no roar.</summary>
    [Export] public bool RoundRoar = true;
    /// <summary>The game's camera SHOWS HIM while he comes up for a roar and roars: it looks up at the top of him and draws back,
    /// as for his dive's row of blocks (363; no farther back than DiveCameraBack). Off = the camera is left as it is, and a
    /// Petey who roars near Mario is over the top of the picture.</summary>
    [Export] public bool RoarCameraShows = true;
    [Export(PropertyHint.Range, "0.8,4,0.1")] public float RoarSeconds = 2f;
    [Export(PropertyHint.Range, "1,3,0.1")] public float RoarRiseSpeedUp = 1.6f;
    [Export(PropertyHint.Range, "1,12,1")] public int RoarShakes = 6;
    /// <summary>The roar's sound, from the game's own bank (empty = none): his own welling-up voice, played low.</summary>
    [Export] public string RageSe = "MSD_SE_BS_BSPAKU_VO_KOMIAGE";

    [ExportGroup("The huge rock works for you (376)")]
    /// <summary>376, THE HUGE ROCK WORKS FOR YOU (Jaysonn: "go and do all of these i like them all" -- the fifth of the five: "Lead
    /// it into him for a knock-down, and it flattens Goobles, piranha plants and stuck cages in its lane"). The sailor dive's
    /// one rock BOUNCES, once: off the first upright thing it meets -- the ledge's face, all round the floor -- it goes on the
    /// way a ball comes off a wall and breaks against the next (or crumbles, when it has rolled its 80 m in all). (378: its
    /// way is not marked on the sand.) Off = it breaks against the first, as it did.</summary>
    [Export] public bool RockBounces = true;
    /// <summary>COMING BACK ONTO HIS HEAD, where he is stuck in the sand and out of breath, IT IS A HIT: a hit point off him in
    /// place of the pound, felt as a pound is (375), and he is squashed and sinks as under one. The cave is round: its ledge
    /// sends a rock straight back only where the rock meets it square on -- so be at the ledge where it is nearest him as
    /// he dives, and step out of its way. Off = it only breaks on his head, as it does on a Petey who is awake.</summary>
    [Export] public bool RockBackHits = true;
    /// <summary>IT FLATTENS the goop's Goobles and his own piranha plants that it rolls over, on either leg of its way: as wide as
    /// it catches Mario. (A plant that is under the sand is not rolled over.) Off = it rolls through them, as it did.</summary>
    [Export] public bool RockFlattens = true;
    /// <summary>What FLUDD says the first time a rock of his comes back off the ledge (empty = nothing): how it is led back onto
    /// him. One box, said once.</summary>
    [Export(PropertyHint.MultilineText)] public string HintRockBack = "Back to the\nledge! His\nrock will roll\nback over him!";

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

    public const string CaveBuildMarker = "SMS386_PETEY_CAVE_HE_WAKES_THE_STONE_HEADS";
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
        /// <summary>353, the cages. The haul: the cages come up out of the sand from here to the clip's end. 365, the throw: the lift
        /// (the cage is swung up over him), then the fling (the cage leaves his leaf as this begins).</summary>
        public const float HaulUp = 0.74f, HaulEnd = 1.12f, ThrowLift = 0.90f, ThrowFling = 0.32f;
        /// <summary>381, the swing: the wind-up (he twists away, the cage cast out behind him), then the sweep, which takes the
        /// cage round him from SweepFrom to SweepTo (degrees from his front, + = to his left: his RIGHT cage's; his left
        /// one's are the mirror), and how long after it he gathers himself before he goes on. The hop: he leaves the sand
        /// here, and is down on it again here.</summary>
        public const float Wind = 0.60f, Sweep = 0.55f, SweepFrom = -115f, SweepTo = 50f, SwingGather = 0.16f, HopUp = 0.14f, HopDown = 0.50f;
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
        "cagehold", "cagehaul", "cagethrow_r", "cagethrow_l", "cagetug_r", "cagetug_l", "hop", "tuck", "sailor", "rage", "cageswing_r", "cageswing_l", "cagehop" };
    /// <summary>The buried clips in his bck table: after the game's 30 (BckCave = 30 = the game's count), in CaveClips' order. (353: of a
    /// cage's clips the one for his RIGHT cage is named; the one for his left is the next.)</summary>
    public const int BckCave = 30, BckCaveIdle = BckCave, BckCaveDazed = BckCave + 1, BckCaveWake = BckCave + 2, BckCaveSnap = BckCave + 3, BckCaveSnapUp = BckCave + 4,
        BckCaveRoar = BckCave + 5, BckCaveChoke = BckCave + 6, BckCaveSquash = BckCave + 7, BckCaveDigOut = BckCave + 8, BckCaveSpit = BckCave + 9,
        BckCaveGape = BckCave + 10, BckCaveGulp = BckCave + 11, BckCaveSpin = BckCave + 12,
        BckCaveCageHold = BckCave + 13, BckCaveCageHaul = BckCave + 14, BckCaveCageThrow = BckCave + 15, BckCaveCageTug = BckCave + 17,
        BckCaveHop = BckCave + 19, BckCaveTuck = BckCave + 20, BckCaveSailor = BckCave + 21,   // (358: on his blocks; the front flip; the sailor dive)
        BckCaveRage = BckCave + 22,                                                            // (379: his roar in the air, his body in view)
        BckCaveCageSwing = BckCave + 23, BckCaveCageHop = BckCave + 25;                        // (381: a cage swung low round him; his hop after Mario with them)
    // (366: the clip spew, 363's spitting of his rocks with his head out of the sand, went with it: the rocks come out as he goes in)
    // (365: the clips cageswing_r and cageswing_l, 353's low sweep, went with the sweep; cagesmash is cagethrow. 381: they are back)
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
        NerveCaveCrash = NerveSpecies + 44, NerveCaveCages = NerveSpecies + 45, NerveCaveHang = NerveSpecies + 46, NerveCaveRage = NerveSpecies + 47,
        NerveCaveStomp = NerveSpecies + 48, NerveCaveStorm = NerveSpecies + 49, NerveCaveStoneHeads = NerveSpecies + 50;
    private static readonly string[] CaveNames = { "CaveHidden", "CaveRise", "CaveTakeOff", "CaveFly", "CaveHover", "CaveDrop", "CaveDazed", "CaveWake", "CaveAwake", "CaveSnap",
        "CaveSnapUp", "CaveRoar", "CaveChoke", "CaveSquash", "CaveSink", "CaveDigOut", "CaveLastOut", "CaveSpit", "CaveSlam", "CaveDive", "CaveSeeds",
        "CavePit", "CaveGulp", "CaveSpin", "CaveCrash", "CaveCages", "CaveHang", "CaveRage", "CaveStomp", "CaveStorm", "CaveStoneHeads" };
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
    /// <summary>382, his stomps: the times he has come down for them; where the attack is at (0 coming down onto the sand, 1 sunk
    /// into his stem, 2 in the air, 3 down again; -1 = none) and the leaps still to come; where he will land (his shadow is
    /// there while he is in the air); his landings, those that came down on Mario, and the puddles of goop they left; the
    /// times FLUDD spoke of it. (The wave of each landing is the slam's: RingRadiusNow, RingSpotNow, RingHits, RingsCleared.)</summary>
    public int StompAttacks { get; private set; }
    public int StompPhaseNow => _cur == NerveCaveStomp ? _stompPhase : -1;
    public int StompsLeftNow => _cur == NerveCaveStomp ? Math.Max(0, Stomps - _stompN) : 0;
    public Vector3 StompSpotNow => _hopTo;
    public int StompLandings { get; private set; }
    public int StompHits { get; private set; }
    public int StompPuddles { get; private set; }
    public int StompHintsSaid { get; private set; }
    /// <summary>383, his storm: the storms he has begun; where the one he is in is at (0 flying to the cave's middle, 1 the
    /// spiral, 2 the packs, 3 rearing back for the big one, 4 the big one in the air, 5 sinking, spent; -1 = none); the balls
    /// of spirals and packs he has thrown and those that hurt Mario; where each of them that is in the air will come down
    /// (its patch's middle: what a player reads off the sand); the big one's patch -- there or not, and where; the big ones
    /// that have come down and those that hurt Mario; whether he hangs spent now; the times FLUDD spoke of the storm and of
    /// his being spent; whether a storm is due after the roar he is in or coming up for.</summary>
    public int Storms { get; private set; }
    public int StormPhaseNow => _cur == NerveCaveStorm ? _stormPhase : -1;
    public int StormBallsThrown { get; private set; }
    public int StormBallHits { get; private set; }
    public Godot.Collections.Array<Vector3> StormMarksNow()
    {
        var marks = new Godot.Collections.Array<Vector3>();
        foreach (SmsPeteyGoopBall b in _stormBalls) if (b != null && IsInstanceValid(b) && !b.Ended && !b.GoingBack) marks.Add(b.Target);
        return marks;
    }
    public bool StormBigMarkOn => (_stormBigBlot != null && IsInstanceValid(_stormBigBlot) && _stormBigBlot.Visible) || (_stormBig != null && IsInstanceValid(_stormBig) && !_stormBig.Ended);
    public Vector3 StormBigSpotNow => _stormBigAt;
    public int StormBigLandings { get; private set; }
    public int StormBigHits { get; private set; }
    public bool StormSpentNow => _spent && _cur == NerveCaveHover;
    public int StormHintsSaid { get; private set; }
    public int StormSpentHintsSaid { get; private set; }
    public bool StormDueNow => StormDue;
    public bool StoneHeadsDueNow => StoneHeadsDue;
    /// <summary>351, the dive: his dives; where it is at (366: 0 his blocks coming up and he flying up onto them, 1 on the row, 2 the
    /// leap, turning over, 3 down and into the sand; -1 = none); whether the one under way (or the last) was the FRONT FLIP (the
    /// spread) and not the sailor dive (the one rock).
    /// 358: the blocks he has called up in all, those standing now, those burst under his push; 366: the times he has come down on a
    /// row; how far he is turned head over heels now (degrees); where the top of block <c>i</c> of this dive is.
    /// The rocks: those thrown; how each ended -- on the ground, broken against something upright, on Mario, rolled out; those that hurt
    /// Mario; where the last ended, how, and where it was sent.</summary>
    public int Dives { get; private set; }
    public int DivePhaseNow => _cur == NerveCaveDive ? _divePhase : -1;
    public bool DiveFlipNow => _diveFlip;
    public int BlocksCalled { get; private set; }
    public int BlocksNow { get { int n = 0; foreach (Node3D b in _blocks) if (b != null && IsInstanceValid(b)) n++; return n; } }
    public int BlocksBurst { get; private set; }
    public int DiveLandings { get; private set; }
    public float DivePitchNow => _divePitch;
    public Vector3 BlockTop(int i) => _rowFoot + _diveDir * (DiveBlockStep * i) + Vector3.Up * (DiveBlockRise * i);
    /// <summary>363, for the drives: the way his row lies; the middle of its top; whether the game's camera is asked to show him up
    /// there now, and the top it is asked to keep in the picture (over the row's middle, as high as his head goes in the leap --
    /// 366: and off the row HE HIMSELF, followed down: less and less over him the lower he is, so that the picture is level
    /// again as his head meets the sand); how many of the rocks thrown were those that go everywhere; and where the first rock
    /// of the dive under way (or the last) was sent -- the middle mark, where Mario was.
    /// 366: where he comes down (the patch on the sand, from his leap on); how far the sailor dive tips over (degrees: until he
    /// points down the line he comes in on; 180 = straight down); how far from where his head met the sand Mario was then
    /// (-1 from his leap until it does); the dives that came down on Mario; and where the rocks of the dive under way (or the
    /// last) came out of the sand.</summary>
    public Vector3 DiveWayNow => _diveDir;
    public Vector3 DiveRowNow => RowMiddle;
    public bool DiveShownNow => DiveCameraShows && DiveUpThere;
    public Vector3 DiveTopNow
    {
        get
        {
            Vector3 top = RowMiddle + Vector3.Up * (StandsTall + 0.5f * DiveLeapHeight);
            if (_cur != NerveCaveDive || _divePhase < 2) return top;
            float over = Mathf.Lerp(DiveSeenOver, StandsTall + 0.5f * DiveLeapHeight, Mathf.Clamp(HeightNow / MathF.Max(1f, DiveBlockHeight), 0f, 1f));
            return new Vector3(GlobalPosition.X, MathF.Min(top.Y, GlobalPosition.Y + over), GlobalPosition.Z);
        }
    }
    public Vector3 DiveLandSpotNow => _landAt;
    public float DiveTipNow => _sailorPitch;
    public float DiveLandOffNow { get; private set; } = -1f;
    public int DiveLandHits { get; private set; }
    public Vector3 RocksFromNow { get; private set; }
    /// <summary>366, for the drives: the rocks of the dive under way (or the last) all come out in one tick -- how many there were,
    /// and where the <c>i</c>th of them was sent (the first: the middle mark).</summary>
    public int RocksOfDiveNow => _rockTargets.Count;
    public Vector3 RockTargetOf(int i) => i >= 0 && i < _rockTargets.Count ? _rockTargets[i] : Vector3.Zero;
    private readonly List<Vector3> _rockTargets = new();
    /// <summary>He is diving and still up in the air of it: from his calling up his blocks until his head meets the sand.</summary>
    private bool DiveUpThere => _cur == NerveCaveDive && !_splashed;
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
    /// <summary>376, the rock that works for you: the rocks that have bounced, and where the last one's middle was as it did (on
    /// the sand); those that came back onto his head where he lay dazed -- each a hit -- and those that only broke on his
    /// head (he was awake, or RockBackHits is off); the Goobles and the piranhas a rock has flattened; the times FLUDD has
    /// said HintRockBack; and how near his head a rock of radius <c>r</c> has to roll to meet it (the cap's ball against the
    /// rock's, on the sand's plane; 0 = his head is not out of the sand).</summary>
    public int RocksBounced { get; private set; }
    public Vector3 LastRockBounceSpot { get; private set; }
    public int RocksOnHim { get; private set; }
    public int RocksBrokenOnHim { get; private set; }
    public int GooblesFlattened { get; private set; }
    public int PiranhasFlattened { get; private set; }
    public int RockBackHintsSaid { get; private set; }
    public float RockHeadReach(float r)
    {
        if (!_buried || (_blockOn != BlockKind.Cap && _blockOn != BlockKind.Head) || _headBlock == null || _headBall == null) return 0f;
        float rise = _floorY + r - _headBlock.GlobalPosition.Y, sum = r + _headBall.Radius;
        return MathF.Sqrt(MathF.Max(0f, sum * sum - rise * rise));
    }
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
    /// <summary>368, the goop's small fry: the piranhas his goop balls have planted (of PiranhasPlanted) and where the last one of
    /// either kind was planted; the times FLUDD has said the game's line about the sludge; the level's goop spawners he has
    /// found, the Goobles in their pools, those alive now and those that have popped up in all; the i-th Gooble's node (null =
    /// none), for a drive; whether he has switched the spawners off (his end).</summary>
    public int BallPiranhasPlanted { get; private set; }
    public Vector3 LastPiranhaSpot { get; private set; }
    public int SludgeHintsSaid { get; private set; }
    public int GoopSpawners => _spawners.Count;
    public int GooblesInPool => _fry.Count;
    public int GooblesNow { get { int n = 0; foreach (SmsSmallEnemy e in _fry) if (e != null && IsInstanceValid(e) && !e.IsDead) n++; return n; } }
    public int GooblesSpawned { get { int n = 0; foreach (SmsPollutionSpawner s in _spawners) if (s != null && IsInstanceValid(s)) n += s.Spawned; return n; } }
    public Node3D GoobleAt(int i) => i >= 0 && i < _fry.Count ? _fry[i] : null;
    public bool SmallFryStopped { get; private set; }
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
    /// <summary>353 and 365, the cages: the times he has hauled them up; where the attack is at (0 coming down, 1 hauling them up, 2
    /// standing with them, 3 lifting one to throw it, 4 the throw's follow-through, 5 waiting for them to come to rest, 6 hauling at
    /// those fast in the sand, 7 letting them go; 381: 8 hopping after Mario, 9 winding up a swing, 10 the sweep, 11 gathering
    /// himself after it; -1 = none); which cage he is using (0 his right, 1 his left; -1 = none); how many
    /// he still has (not burst). His throws; those that came down on Mario, those that tumbled into him, and those something
    /// upright stopped. The cages that stuck, those burst open, those the sand took back; the prisoners out of their cages and
    /// those down on the ledge; the times FLUDD spoke of a stuck cage.</summary>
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
    public int CageThrows { get; private set; }
    public int CageLandHits { get; private set; }
    public int CageRollHits { get; private set; }
    public int CageRollsStopped { get; private set; }
    public int CagesStuck { get; private set; }
    public int CagesBurst { get; private set; }
    public int CagesTakenBack { get; private set; }
    public int PrisonersFreed { get; private set; }
    public int PrisonersSettled { get; private set; }
    public int CageHintsSaid { get; private set; }
    /// <summary>The i-th cage (0 his right, 1 his left): what it is at ("" = none: never made, or burst and gone) and, of one he has
    /// up, where it is with him (Hung in his leaf, Lifted to be thrown, Flying, Tumbling, Planting itself, Fast in the sand); its
    /// middle, how high its top is over the sand, whether Mario can stand on it, how many metres it has tumbled since it last
    /// landed, and the prisoner shut in it (null = none, or out). The i-th freed prisoner's node (null = none). The patch a
    /// throw is marked by: there or not, where it is, and how far ahead of Mario it is held (metres; 0 for the first throw).
    /// Where Mario is (for a cage).</summary>
    public string CageModeOf(int i) => i >= 0 && i < _cageMode.Length && CageAt(i) != null ? _cageMode[i].ToString() : "";
    public float CageRolledOf(int i) => i >= 0 && i < _rolled.Length ? _rolled[i] : 0f;
    /// <summary>Of the i-th cage's last throw: it came down on Mario; its tumbling ran him down; something upright stopped it.</summary>
    public bool CageLandHitOf(int i) => i >= 0 && i < _landedOn.Length && _landedOn[i];
    public bool CageRollHitOf(int i) => i >= 0 && i < _ranDown.Length && _ranDown[i];
    public bool CageStoppedOf(int i) => i >= 0 && i < _rollStopped.Length && _rollStopped[i];
    public string CageStateOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Now.ToString() : "";
    public Vector3 CageSpotOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Centre : Vector3.Zero;
    public float CageTopOf(int i) => CageAt(i) is SmsPeteyCage c ? c.Top.Y - _floorY : 0f;
    public bool CageSolidOf(int i) => CageAt(i) is SmsPeteyCage c && c.Solid;
    public Node3D CagePrisonerOf(int i) => CageAt(i) is SmsPeteyCage c && !c.PrisonerFreed && c.Prisoner != null && IsInstanceValid(c.Prisoner) ? c.Prisoner : null;
    public Node3D FreedPrisoner(int i) => i >= 0 && i < _freed.Count && IsInstanceValid(_freed[i]) ? _freed[i] : null;
    public bool ThrowMarkOn => _throwBlot != null && IsInstanceValid(_throwBlot) && _throwBlot.Visible;
    public Vector3 ThrowSpotNow => _throwAt;
    public float ThrowLeadNow => _throwLeadM;
    /// <summary>The lane that runs from Mario to a patch held ahead of him: there or not, and where it begins. The times FLUDD spoke
    /// of the throw.</summary>
    public bool ThrowLaneOn => _throwLane != null && IsInstanceValid(_throwLane) && _throwLane.Visible;
    public Vector3 ThrowLaneFromNow => _laneFrom;
    public int ThrowHintsSaid { get; private set; }
    /// <summary>381, his swings: the sweeps he has begun and the hops he has made after Mario; the times the CAGE took Mario, and
    /// the times its VINE tripped him; the sweeps something upright cut short; the times FLUDD spoke of the swing; the swings
    /// still to come in the attack he is at. The sweep's mark: there or not; where its middle is (where he stood as it
    /// began) and the way he faced; where the slice begins and where it ends (degrees from that way, + = to his left), and
    /// where the cage is in it now; the band the cage runs in (metres from its middle, from and to) and how near him the vine
    /// begins. How long until the cage -- and its vine -- is at Mario's bearing round him, at the pace his clip runs at
    /// (seconds; -1 = no swing is on, it has gone by him, or it will not come to him: he is outside the slice). Where his
    /// last hop took him.</summary>
    public int CageSweeps { get; private set; }
    public int CageHops { get; private set; }
    public int CageHits { get; private set; }
    public int CageVineHits { get; private set; }
    public int CageSweepsCut { get; private set; }
    public int SwingHintsSaid { get; private set; }
    public int SwingsLeftNow => _cur == NerveCaveCages ? _swingsLeft : 0;
    public bool SweepMarkOn => _sweepMark != null && IsInstanceValid(_sweepMark) && _sweepMark.Visible;
    public Vector3 SweepSpotNow => _sweepSpot;
    public float SweepYawNow => _sweepYaw;
    public float SweepFromNow => _sweepFrom;
    public float SweepStopNow => _sweepStop;
    public float SweepAtNow => _sweepWas;
    public float SweepBandFromNow => CageReach - CageBandHalf;
    public float SweepBandToNow => CageReach + CageBandHalf;
    public float SweepInnerNow => CageInner;
    public Vector3 HopSpotNow => _hopTo;
    public float SweepComesInNow
    {
        get
        {
            if (_cur != NerveCaveCages || (_cagePhase != 9 && _cagePhase != 10) || _mario == null || !IsInstanceValid(_mario)) return -1f;
            Vector3 to = Flat(_mario.GlobalPosition - _sweepSpot);
            if (to.LengthSquared() < 0.01f || MathF.Abs(_sweepTo - _sweepFrom) < 0.01f) return -1f;
            float at = AngleDiff(YawOf(to), _sweepYaw);
            if (at < MathF.Min(_sweepFrom, _sweepStop) || at > MathF.Max(_sweepFrom, _sweepStop)) return -1f;
            // (the sweep goes by the ease e = k k (3 - 2k) of its time k: the k at which it is at his bearing)
            float share = Mathf.Clamp((at - _sweepFrom) / (_sweepTo - _sweepFrom), 0f, 1f);
            float k = 0.5f - MathF.Sin(MathF.Asin(1f - 2f * share) / 3f);
            float due = CaveClipMarks.Wind + CaveClipMarks.Sweep * k, ct = BckFrame() / 60f;
            return due < ct ? -1f : (due - ct) / (Haste * SwingPace);          // (385: the clip's time, at the pace it is played)
        }
    }
    public Vector3 MarioSpotNow => _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : GlobalPosition;
    private SmsPeteyCage CageAt(int i) => i >= 0 && i < _cages.Length && _cages[i] != null && IsInstanceValid(_cages[i]) ? _cages[i] : null;
    /// <summary>The times FLUDD said his two boxes, and the box that is up now ("" = none).</summary>
    public int HeadHintsSaid { get; private set; }
    /// <summary>355, for the drives: how many times FLUDD has said the dive's line (HintWornOut) and the spin's (HintSpin).</summary>
    public int BreathHintsSaid { get; private set; }
    /// <summary>371: the times FLUDD has said that the one rock is too big to jump (HintBigRock); whether it is, as the knobs stand
    /// (its catching height over what a held jump clears).</summary>
    public int BigRockHintsSaid { get; private set; }
    public bool BigRockNow => SmsPeteyRock.ClearShare * AimedRockRadius > HeldJumpClears;
    private const float HeldJumpClears = 3.4f;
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
    /// <summary>370: the line of the pass it is on or is going round to (HangWayNow is where the head itself hangs, between two
    /// lines while it goes round); the lines chosen so far and how many the head had to go round to; whether it is going round
    /// now, and how far the last choice sent it (degrees, signed); whether the last line was aimed at Mario (not a step round),
    /// how far from him it passed as it was chosen (-1 = none yet), and whether it was turned aside for Petey; how far in all
    /// a chosen line gave way to him as the block drifted, and the times the head went the long way round to keep clear of him.</summary>
    public Vector3 HangLineNow => HangUp ? _hang.Line : Vector3.Zero;
    public int HangAimsNow => HangUp ? _hang.Aims : 0;
    public int HangRoundsNow => HangUp ? _hang.Rounds : 0;
    public bool HangRoundingNow => HangUp && _hang.Rounding;
    public float HangRoundDegNow => HangUp ? _hang.LastRoundDeg : 0f;
    public bool HangAimedNow => HangUp && _hang.AimedAtMario;
    public float HangAimOffNow => HangUp ? _hang.AimOff : -1f;
    public bool HangTurnedForBossNow => HangUp && _hang.TurnedForBoss;
    public float HangGaveWayNow => HangUp ? _hang.GaveWay : 0f;
    public int HangLongWaysNow => HangUp ? _hang.LongWays : 0;
    public float HangLaneHalfNow => HangUp ? _hang.LaneHalf : 0f;
    public float HangCordNow => HangUp ? _hang.CordMetres : 0f;
    public bool HangMarkOn => HangUp && _hang.MarkOn;
    public int HangPassesNow => HangUp ? _hang.Passes : 0;
    public int HangPasses { get; private set; }
    public int HangHits { get; private set; }
    public int HangsEnded { get; private set; }
    public int HangHintsSaid { get; private set; }
    /// <summary>372, the openings: the slams that missed Mario and left him on his back; the times his hanging head struck him out of
    /// the air, and whether the pass it is on now was chosen through him; the goop balls FLUDD turned back (and those of
    /// them that came down on Mario as he sprayed their way), those he choked on, and the drops on the last ball thrown;
    /// and the times FLUDD has said each of the three lines.</summary>
    public int SlamDowns { get; private set; }
    public int HangStrikes { get; private set; }
    public bool HangAtBossNow => HangUp && _hang.LineAtBoss;
    public int BallsBack { get; private set; }
    public int BallsBackAtMario { get; private set; }
    public int BallChokes { get; private set; }
    public int BallDropsNow => _lastBall != null && IsInstanceValid(_lastBall) ? _lastBall.Drops : _lastBallDrops;
    public int SlamDownHintsSaid { get; private set; }
    public int BallBackHintsSaid { get; private set; }
    /// <summary>373, the ledge's vines: how long Mario has been on the ledge by the count (seconds); whether he is on it now (over
    /// LedgeLow over the sand, beyond its face); whether Petey minds him there now (the fight on, and he neither spinning,
    /// on his back, stuck and dazed, under the sand nor at his end); the vines' phase (0 not there, 1 coming up, 2 the lash,
    /// 3 going), their spot, how far grown they are (0 to 1); the times they have come up, lashed and hurt Mario; the
    /// times FLUDD has said the line; the thing itself.</summary>
    public float LedgeSecondsNow => _ledgeT;
    public bool MarioOnLedgeNow => MarioOnLedge;
    public bool VinesMindNow => LedgeVineSeconds > 0f && AirAttacks && !_dead && _hp > 0 && Rises > 0
        && _cur != NerveCaveHidden && _cur != NerveCaveSpin && _cur != NerveCaveCrash && _cur != NerveTumbleIn && _cur != NerveTumble && _cur != NerveTumbleOut
        && _cur != NerveGetUp && _cur != NerveStompReact && _cur != NerveJumpReact && _cur != NerveCaveDrop && _cur != NerveCaveDazed && _cur != NerveCaveSquash
        && _cur != NerveCaveSink && _cur != NerveCaveLastOut && _cur != NervePreDie && _cur != NerveDieBP;
    public int VinesPhaseNow => VinesUp ? (int)_vines.Now : 0;
    public Vector3 VinesSpotNow => VinesUp ? _vines.Spot : Vector3.Zero;
    public float VinesGrownNow => VinesUp ? _vines.Grown : 0f;
    public int VineCreeps { get; private set; }
    public int VineLashes { get; private set; }
    public int VineHits { get; private set; }
    public int VineHintsSaid { get; private set; }
    public Node3D VinesNode => VinesUp ? _vines : null;
    private bool VinesUp => _vines != null && IsInstanceValid(_vines);
    private bool MarioOnLedge
    {
        get
        {
            if (_mario == null || !IsInstanceValid(_mario)) return false;
            Vector3 m = _mario.GlobalPosition;
            return m.Y - _floorY > LedgeLow && Flat(m - ArenaCentre).Length() > LedgeFromRadius;
        }
    }
    /// <summary>The ledge, for its vines: how far from the cave's middle its face is, and how high over the sand Mario's feet have
    /// to be, beyond that, to be on it (its top is 1.92 m up).</summary>
    private const float LedgeFromRadius = 35.6f, LedgeLow = 1.2f;
    private SmsPeteyLedgeVines _vines; private float _ledgeT;
    /// <summary>Whether his hanging head may strike him now: the knob, and he in the air and not at another attack of his own.</summary>
    public bool HangMayStrike { get { int at = NerveAt; return HangStrikesHim && !_dead && (at == NerveCaveHang || at == NerveCaveHover || at == NerveCaveSpit || at == NerveCaveFly); } }
    public Node3D HangNode => HangUp ? _hang : null;
    private bool HangUp => _hang != null && IsInstanceValid(_hang) && _hang.Now != SmsPeteyHangHead.Phase.Gone;
    /// <summary>374, his attacks overlap: whether this round his hanging head stays up while he goes on, and whether he chains (both
    /// only in the fight itself, not with one attack picked to look at); whether the head is up NOW while he is at something
    /// else; the times he has gone on with it still up; its passes made while he was at something else; the times he has
    /// gone into an attack straight from the one before; whether the hover to come is a chain's; and the times FLUDD has
    /// said the head's second box.</summary>
    public bool HangStays => OnlyAttack == AirAttack.Both && RoundNow >= HangStaysFromRound;
    public bool Chains => OnlyAttack == AirAttack.Both && RoundNow >= ChainFromRound;
    public bool HangOverNow => HangUp && NerveAt != NerveCaveHang;
    public int HangsLeftUp { get; private set; }
    public int HangPassesOver { get; private set; }
    public int Chained { get; private set; }
    public bool ChainNow => _chain;
    public int HangAtHimHintsSaid { get; private set; }
    /// <summary>374: the goop balls that went by a Mario within their reach in the air, but not over their patch.</summary>
    public int BallsWentBy { get; private set; }
    /// <summary>375, the pound felt: the freezes there have been; whether the game is stopped for one now; how long the last was
    /// held (the wall clock) and the game's clock at its least in it; the burst's and the ring's width now and how far out of
    /// his place he is (the shudder); the camera's kicks. His petals: how many he has left; how many have fallen, and how many
    /// are in the air or on the sand now; the scale of petal i's joint (1 = there, next to nothing = gone). The roar: the
    /// times he has roared; whether he does now; whether one is due the next time he is up; the times the cave shook in the
    /// last. And the thing that does the freeze.</summary>
    public int PoundFreezes => PoundFxUp ? _poundFx.Freezes : 0;
    public bool PoundFrozenNow => PoundFxUp && _poundFx.Holding;
    public float PoundHeldSeconds => PoundFxUp ? _poundFx.HeldSeconds : -1f;
    public float PoundLeastClock => PoundFxUp ? (float)_poundFx.LeastClock : 1f;
    public float PoundBurstNow => PoundFxUp ? _poundFx.BurstNow : 0f;
    public float PoundRingNow => PoundFxUp ? _poundFx.RingNow : 0f;
    public float PoundShudderNow => PoundFxUp ? _poundFx.ShudderNow : 0f;
    public int PoundKicks => PoundFxUp ? _poundFx.Kicks : 0;
    public int PetalsLeftNow => _petalsShown;
    public int PetalsDropped => PoundFxUp ? _poundFx.PetalsDropped : 0;
    public int PetalsFalling => PoundFxUp ? _poundFx.PetalsFalling : 0;
    public float PetalJointScale(int i) => i >= 0 && i < PetalCount && _caveSkel != null && _petalBones[i] >= 0 ? _caveSkel.GetBonePoseScale(_petalBones[i]).X : -1f;
    public int Rages { get; private set; }
    public bool RageNow => NerveAt == NerveCaveRage;
    public bool RageDueNow => _rageDue;
    public int RageShakes { get; private set; }
    public Node3D PoundFxNode => PoundFxUp ? _poundFx : null;
    private bool PoundFxUp => _poundFx != null && IsInstanceValid(_poundFx);
    // 375: his twelve petals' joints, and which have come off -- in opposite pairs, a quarter turn on each time, so that he never
    // looks lopsided; the joint of his head (a petal falls the way it stood out from it); his petals' own material, for the
    // ones that fall; a roar is due; the shakes of the one that runs
    public const int PetalCount = 12;
    private static readonly int[] PetalOrder = { 0, 6, 3, 9, 1, 7, 4, 10, 2, 8, 5, 11 };
    private const string PetalsMaterialPath = "res://assets/Sms/Enemy/BossPakkun/PeteyPetals.tres";
    private readonly int[] _petalBones = new int[PetalCount];
    private readonly bool[] _petalGone = new bool[PetalCount];
    private int _petalsShown = PetalCount, _petalHeadBone = -1, _rageShook;
    private SmsPeteyPoundFx _poundFx;
    private Material _petalsMat;
    private bool _rageDue;
    /// <summary>The nerve he is at -- between two (the tick after one has ended, before the next is taken up) the one that has just
    /// ended. (Driven: called back by "he is at nothing of his head's", the head was gone the tick he went on with it up.)</summary>
    private int NerveAt => _cur == NerveNone ? _prev : _cur;
    /// <summary>The nerves his hanging head stays up through: its own; and where it stays (HangStays) his goop balls, his cages, a
    /// take-off, a flight and a hover.</summary>
    private bool HangMayStay
    {
        get
        {
            int at = NerveAt;
            return at == NerveCaveHang || (HangStays && (at == NerveCaveSpit || at == NerveCaveCages || at == NerveCaveTakeOff || at == NerveCaveFly || at == NerveCaveHover));
        }
    }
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
    // 372: the slam's body landed on Mario; the last goop ball thrown (for its count of FLUDD's drops, and that count kept when it is gone)
    private bool _slamHit; private SmsPeteyGoopBall _lastBall; private int _lastBallDrops;
    private bool _spat, _goopLooked, _solidPending, _ringOn, _ringDone;
    private Texture2D _goopSkin; private Color _goopDark = SmsCaveSandFx.Goop, _goopPale = SmsCaveSandFx.GoopPale;
    private MeshInstance3D _shadow; private Vector3 _ringAt; private float _ringSpeed, _ringTo = 34f;
    // 382, his stomps: where the attack is at, its count within a step, and the leaps he has made; how long he is down between two
    private int _stompPhase, _stompT, _stompN;
    private const float StompRestSeconds = 0.35f;
    // 383, his storm: where it is at, its count within a stage, the spiral's rings and the packs done; the way the spiral's
    // first arm points as it begins and the way it curls (1 or -1); its balls that are still in the air; the big one, its
    // patch while he rears back, where that lies, and whether it has come down; and whether he hangs spent after it
    private int _stormPhase, _stormT, _stormStep, _stormPack;
    private float _stormYaw0, _stormCurl = 1f, _stormWind = 1f;
    private readonly List<SmsPeteyGoopBall> _stormBalls = new();
    private SmsPeteyGoopBall _stormBig;
    private MeshInstance3D _stormBigBlot;
    private Vector3 _stormBigAt;
    private bool _stormBigDown, _spent;
    /// <summary>383: how fast he sinks when his storm is over (metres a second), how long he hangs on after a stage's last ball
    /// before the next stage, and where a ball of the spiral leaves him (metres over his feet, and out from his middle).</summary>
    private const float StormSinkSpeed = 6f, StormBeatSeconds = 0.5f, StormFlingUp = 5f, StormFlingOut = 2.5f, StormBigMostOut = 34f;
    /// <summary>383: a storm follows the roar he is in, or is coming up for (see StormFromRound). 386: not where that roar
    /// wakes the stone heads (StoneHeadsDue): the round's opening is theirs.</summary>
    private bool StormDue => AirAttacks && StormFromRound <= 3 && RoundNow >= StormFromRound && (OnlyAttack == AirAttack.Both || OnlyAttack == AirAttack.StormOnly) && !StoneHeadsDue;
    /// <summary>386: the roar he is in, or is coming up for, wakes the stone heads (see StoneHeadsFromRound) -- in the fight
    /// itself, and in a cave that has them.</summary>
    private bool StoneHeadsDue => AirAttacks && OnlyAttack == AirAttack.Both && StoneHeadsFromRound <= 3 && RoundNow >= StoneHeadsFromRound && EnsureStoneHeads();
    // 351: the dive, its rocks, the seeds
    private const string DefaultPiranha = "res://assets/Sms/Enemy/StayPakkun/StayPakkun.tscn";
    /// <summary>Seconds a piranha of his lies under a clean spot before it is cleared away.</summary>
    private const float PiranhaClearSeconds = 2.0f;
    /// <summary>358, the blocks and the leap. The game's own wooden block (the secret levels' cube: 200 of the game's units to a side,
    /// its middle its origin). How far over his feet the point is that the leap turns him about (his middle); how high his feet
    /// are, head down, when his head meets the sand; how much of the leap the sailor dive goes up stiff before he tips; seconds a
    /// block takes to swell to its size; a block's wood, dark and pale, as it is seen, for its splinters. 363: how far from the
    /// cave's middle the middle of his row may be, and the least room the cave must have the way the player looks for the row
    /// to go there (metres: the sand ends at 36); how high over the sand
    /// ground still counts as ground for a rock that goes everywhere (the ledge's top is 1.92 m up; a stone's top is not ground);
    /// and, for the camera that shows him up there, how tall he stands (his feet to the top of his petals), how wide a post
    /// he is to an eye that is drawing back (his belly, his leaves at his sides), and (366) how far over his feet the picture's
    /// top is kept as he reaches the sand (less than the game's own picture shows there: it is level again by then); and how
    /// much of his way over the sand from the row to his patch he makes while he goes UP (the rest as he comes down, on a
    /// straight line).</summary>
    private const string BlockModel = "res://models/Sms/Map/woodblockcube/woodblockcube.glb";
    private const float BlockModelUnits = 200f, DivePivot = 5f, DiveHeadUnder = 0.8f, SailorStiff = 0.4f, BlockSwellSeconds = 0.12f,
        DiveRowRoom = 30f, DiveRowNearest = 20f, LedgeAtMost = 2.2f, StandsTall = 11f, DiveCameraPost = 4.5f, DiveSeenOver = 3f, DiveRiseShare = 0.12f;
    private static readonly Color WoodDark = new(0.36f, 0.22f, 0.1f), WoodPale = new(0.74f, 0.54f, 0.3f);
    private int _rosterRound, _divePhase, _diveT, _diveCount, _rocksOfDive, _seedsLeft, _seedsOfSpit;
    private int _blockUp;                                       // 358: the blocks called up in this dive so far
    private bool _diveFlip, _dropJoin, _seededThisWake;
    private float _dazedNext, _divePitch, _leapFromH, _spreadTurn;
    private float _upSeconds, _upArc, _sailorPitch, _flipSeconds, _flipAge;   // 366: seconds his flight up onto the row takes, and how high it arcs; how far the sailor dive tips over (degrees: down his line); 363: his flips' time to the sand, and how far in it he is
    private Vector3 _diveDir = new(0f, 0f, 1f), _rowFoot, _upFrom, _upTo, _leapFrom, _landAt, _spreadAt;
    private readonly List<Node3D> _blocks = new();
    private static PackedScene _blockScene;
    private readonly List<SmsStayPakkun> _piranhas = new(); private readonly List<float> _piranhaIdle = new();
    private readonly List<Rid> _flatRids = new(); private ulong _flatFrame;
    // 368: the level's goop spawners and the Goobles of their pools (found once the pools are filled), their bodies' ids for his rays;
    // and the room a piranha's body needs where a goop ball would plant it
    private readonly List<SmsPollutionSpawner> _spawners = new(); private readonly List<SmsSmallEnemy> _fry = new();
    private readonly List<Rid> _fryRids = new(); private bool _fryFound; private int _fryLooked;
    private CylinderShape3D _piranhaRoom;
    // 352: the pit, the gulp, the spin
    /// <summary>MEASURED on the gape clip at 7.2 m (buried349.gd, B349_MEASURE=1): his head is thrown back, and the inside of his open mouth
    /// runs from 0.8 m ahead of where he stands to 4.4 m behind it -- its middle on the sand is PitBack BEHIND him. The ball the hose meets
    /// while he gapes: its middle that much farther back and that high, and its radius.
    /// The spin: metres a second he comes down onto the sand; the bck frame of the game's tornado clip the wind-up is held at (his leaves
    /// wrapped round him: its first second); seconds a caught Mario takes from the sand up to his mouth. The crash: the bck frame of the
    /// game's down clip it begins at (he is reeling already) and the frame he hits the sand on his back (the game's own tick 336); metres
    /// a second he is thrown back off what he met.</summary>
    private const float PitBack = 1.6f, GapeBallBack = 0.6f, GapeBallY = 1.2f, GapeBallRadius = 3.0f;
    private const float SpinLandSpeed = 4f, SpinWindToFrame = 30f, SpinScoopSeconds = 0.32f, CrashFromFrame = 120f, CrashDownFrame = 168f, CrashBackSpeed = 7f, CrashFallSpeed = 16f;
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
    // 353, 365: the cages
    private const string DefaultPrisoner = "res://assets/Sms/Npc/Pianta.tscn";
    /// <summary>A cage in his leaf: metres of vine between the leaf's tip and its knot as it hangs; metres a second he comes down to
    /// the sand; how high over him a cage goes to be thrown; how far from the cave's middle a freed prisoner lands on the ledge;
    /// seconds he takes to let them go; how far out of a hanging cage Mario is kept; how hard a cage throws him (the game's units a
    /// tick, as the bite's throw). 365, a thrown cage: the most its patch is from the cave's middle (it comes down on the sand,
    /// clear of the ledge) and the least from him; how far apart two cages' middles are kept; how many turns it makes in the air;
    /// the radius it rolls at as it tumbles (between its own and half its height); under how many metres a second it stops and
    /// rights itself, and in how many seconds; how fast the patch moves after its aim (metres a second); how near his middle a
    /// tumbling cage stops; the seconds he hauls at one fast cage before he turns to his other; half the width of the lane that
    /// runs from Mario to a patch held ahead of him.</summary>
    private const float CageHangVine = 0.6f, CageLandSpeed = 4f, CageOverhead = 13.5f, CagePerchRadius = 39.5f, CageLetGoSeconds = 0.8f, CageKeepOff = 0.45f, CageThrowSpeed = 36f,
        CageLandMostOut = 33f, CageLandNearest = 6f, CageApart = 2f * SmsPeteyCage.Radius + 0.4f, CageFlyTurns = 1.25f, CageRollRadius = 1.85f, CageRollStop = 1.5f,
        CagePlantSeconds = 0.28f, CagePatchSpeed = 45f, CageStopsAtHim = SmsPeteyCage.Radius + 2.4f, CageHaulEachSeconds = 2f, CageLaneHalf = 1.1f;
    /// <summary>365: where a cage he has up is with him.</summary>
    private enum CageMode { Hung, Lifted, Flying, Tumbling, Planting, Fast }
    private readonly SmsPeteyCage[] _cages = new SmsPeteyCage[2];
    private readonly Vector3[] _cageAt = new Vector3[2], _cageFrom = new Vector3[2], _cageUpFrom = new Vector3[2];
    private readonly bool[] _cageUp = new bool[2];
    // (365, a cage out of his leaf: its flight from, to and how far through; the way it tumbles, how fast it began, how far it has gone
    // and how far round it has turned end over end; whether its tumbling has had Mario; where it stands as it plants itself)
    private readonly CageMode[] _cageMode = new CageMode[2];
    private readonly Vector3[] _throwFrom = new Vector3[2], _throwTo = new Vector3[2], _rollWay = new Vector3[2], _plantAt = new Vector3[2];
    private readonly float[] _throwT = new float[2], _rollFrom = new float[2], _rolled = new float[2], _rollAngle = new float[2], _plantT = new float[2];
    private readonly bool[] _rollHit = new bool[2], _landedOn = new bool[2], _ranDown = new bool[2], _rollStopped = new bool[2];
    private PackedScene _prisonerDefault;
    private readonly List<Vector3> _perches = new();
    private readonly List<Node3D> _freed = new();
    private readonly List<int> _cageSteps = new();
    private bool _cagesMade, _cageDown, _crashChips = true, _cagePoundCounted, _throwLead;
    private int _cagePhase, _cageT, _cageStep, _cageNow = -1, _missedCages, _tipBoneR = -1, _tipBoneL = -1, _haulT;
    private float _crashDownSeconds = 7f, _tugWas, _throwLeadM;
    private Vector3 _throwAt, _laneFrom;
    private MeshInstance3D _throwBlot, _throwLane;
    // 381, his swings: how many are still to come and how many he has made in this attack; the hop he is in (from, to, how high);
    // the sweep (where he stood and the way he faced as it began; the slice from, to and where it stops; where the cage was a
    // frame ago; how strong its mark is; whether it has had Mario, whether something cut it short and where); the furrow a
    // swinging cage ploughs, and the point it rides
    private int _swingsLeft, _swingN;
    private Vector3 _hopFrom, _hopTo, _sweepSpot, _cutAt;
    private float _hopHigh, _sweepYaw, _sweepFrom, _sweepTo, _sweepStop, _sweepWas, _markStrength;
    private bool _sweepHit, _sweepCut;
    private MeshInstance3D _sweepMark;
    private SphereShape3D _hopRoom;
    private readonly GpuParticles3D[] _cageTrail = new GpuParticles3D[2];
    private readonly Node3D[] _cageRider = new Node3D[2];
    /// <summary>381, the swing: how far over the sand the cage skims; half the width of the band it runs in (its own half height
    /// and a little: it lies on its side along its vine); how near him the vine begins to trip; how far out from the cave's
    /// middle the sand is open (the ledge's face is 36.1 m out all the way round, at a cage's height and at the sand's:
    /// measured, a ray every five degrees); under how many metres he does not hop. And how far out from the cave's middle he
    /// hops at the most: where the whole of his cage's band is still on the open sand.</summary>
    private const float CageSkim = 0.2f, CageBandHalf = SmsPeteyCage.Height * 0.5f + 0.3f, CageInner = 2.2f, CageOpenSand = 36f, CageHopLeast = 1.5f;
    private float CageHopMostOut => MathF.Max(2f, CageOpenSand - CageReach - CageBandHalf - 0.1f);
    // 362: his hanging head -- the block with the head under it (the level's child: it runs itself), and whether he has spat it yet
    private SmsPeteyHangHead _hang;
    private bool _hangSpat, _hangOpen;
    // 374: he has let his cages go in a round in which he chains -- from the take-off he goes into a short hover, and on
    private bool _chain;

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
        // 375: the joints of his twelve petals and of his head; his petals' material, for the ones that fall; and the thing a
        // pound is felt with (his child: it stops the game's clock and puts it back)
        for (int i = 0; i < PetalCount; i++) _petalBones[i] = _caveSkel != null ? _caveSkel.FindBone($"jnt_petal{i}") : -1;
        _petalHeadBone = _caveSkel != null ? _caveSkel.FindBone("jnt_head") : -1;
        if (ResourceLoader.Exists(PetalsMaterialPath)) _petalsMat = GD.Load<Material>(PetalsMaterialPath);
        _poundFx = new SmsPeteyPoundFx { Name = "PoundFx", Boss = this, Model = _model, FloorY = _floorY };
        AddChild(_poundFx);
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
        if (Engine.IsEditorHint()) return;
        HintTick((float)delta);
        PetalsTick();                                           // (375: the petals that have come off stay off, on top of the clip's pose)
    }

    public override void _ExitTree()
    {
        CloseHintBoxes();                                       // a box of his that is up holds until he closes it
        DropShadow();                                           // (his shadow on the sand is the level's child, not his)
        ReleaseMario();                                         // (352: a Mario he has in his mouth is never left hidden and held)
        if (_whirl != null && IsInstanceValid(_whirl)) _whirl.QueueFree();
        BlocksOff();                                            // (358: his blocks are the level's children too)
        if (_hang != null && IsInstanceValid(_hang)) _hang.QueueFree();   // (362: and his hanging head, with its block)
        if (_vines != null && IsInstanceValid(_vines)) _vines.QueueFree();   // (373: and the ledge's vines)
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
        SmallFryTick();
        PitTick((float)delta);
        CageTick();
        LedgeTick((float)delta);
    }

    /// <summary>373: the count of Mario's time on the ledge, and the vines sent for him when it is full. It runs while he is on
    /// the ledge and Petey minds him there (VinesMindNow), and runs down twice as fast when either is not so; while the
    /// vines are out it stands. Full, with him still up there: they come up round where he stands, and the count is set back
    /// so that they come again LedgeVineAgainSeconds after they have gone.</summary>
    private void LedgeTick(float dt)
    {
        if (LedgeVineSeconds <= 0f) { _ledgeT = 0f; return; }
        if (VinesUp && _vines.Now != SmsPeteyLedgeVines.Phase.Idle)
        {
            if (!VinesMindNow) _vines.CallOff();                 // (he spins, or is down, or it is his end: no lash to come)
            return;
        }
        bool on = MarioOnLedge, minds = VinesMindNow;
        _ledgeT = on && minds ? _ledgeT + dt : MathF.Max(0f, _ledgeT - 2f * dt);
        if (_ledgeT < LedgeVineSeconds || !on || !minds) return;
        if (!VinesUp)
        {
            _vines = new SmsPeteyLedgeVines { Name = "PeteyLedgeVines", Boss = this, Mario = _mario, FloorY = _floorY, ArenaCentre = ArenaCentre };
            FxParent.AddChild(_vines);
        }
        _vines.TellSeconds = LedgeVineTellSeconds; _vines.Reach = LedgeVineReach; _vines.ThrowSpeed = BiteThrowSpeed;
        if (_vines.Creep(_mario.GlobalPosition)) _ledgeT = MathF.Max(0f, LedgeVineSeconds - LedgeVineAgainSeconds);
    }
    /// <summary>The ledge's vines have begun to come up round Mario (they call this): their rustle; FLUDD's line, the first time.</summary>
    public void VinesCame(SmsPeteyLedgeVines vines)
    {
        VineCreeps++;
        PlaySe(VineCreepSe, -2f, 0.55f);
        if (ShowHints && VineHintsSaid == 0 && !string.IsNullOrEmpty(HintLedgeVines)) { VineHintsSaid++; _boxes.Enqueue(HintLedgeVines); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE LEDGE'S VINES come up round Mario at {vines.Spot} ({_ledgeT:F1} s on the ledge by the count; he is in {NerveNameNow})");
    }
    /// <summary>They have lashed (they call this).</summary>
    public void VinesLashed(SmsPeteyLedgeVines vines, bool hit)
    {
        VineLashes++;
        if (hit) VineHits++;
        PlaySe(VineLashSe, 1f, 1.8f); Shake(ShakeTumble); RumblePad(hit ? 1 : 0);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE VINES LASH at {vines.Spot}{(hit ? $": Mario is hurt and thrown off the ledge (HP {(_mario != null ? _mario.SmsHP : 0)})" : ": Mario is not there")}");
    }

    /// <summary>The hover's count runs down when the water has stopped.</summary>
    protected override void MoveObjectPre()
    {
        base.MoveObjectPre();
        if (_flyHitTimer > 0) _flyHitTimer--;
        else if (_flyHits > 0 && (_tickCount & 3) == 0) _flyHits--;
        RingTick();
        // 357: nothing of the spin's look outlives the spin, however it ended: the whirl goes at once, his lean in a moment
        // (383: nor the spiral of his storm, which wears the same look)
        if (_cur != NerveCaveSpin && !(_cur == NerveCaveStorm && _stormPhase == 1))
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
        // 362: and his hanging head does not outlive its turn -- knocked out of the air, he has it pulled back up into its block.
        // 374: from round HangStaysFromRound its turn goes on through his next attack from the air (HangMayStay): it is called
        // back as he begins a slam, a dive or a spin, and whenever he is knocked down
        if (HangUp && !HangMayStay) HangOff();
        // 374: a chain is only from his cages' end through the take-off to the hover after it
        if (_chain) { int at = NerveAt; if (at != NerveCaveCages && at != NerveCaveTakeOff && at != NerveCaveHover) _chain = false; }
        // 383: he is spent only in the hover that follows his storm; the big one's patch does not outlive his rearing back for
        // it; and the storm's balls that have ended are forgotten
        StormTick();
        BonkTick();                                              // (385: he sees stars while he reels from his spin's crash and lies on his back)
        StoneHeadsTick();                                             // (386: the stone heads are awake only while he is up there over them)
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
        // (383: spent after his storm he comes down for fewer drops -- StormSpentDrops)
        int need = _spent && StormSpentDrops > 0 ? Math.Min(StormSpentDrops, FlyHitsToFall) : FlyHitsToFall;
        if (_flyHits >= need)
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
        // (375: the base's pound, on his navel, is felt as the cave's own is: it is seen here as its count going up)
        int hipDrops = HipDrops, round = RoundNow;
        Vector3 navel = NavelPosMetres;
        base.HitCheckMario();
        if (HipDrops > hipDrops) PoundFelt(navel, round, "navel");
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
        PoundFelt(new Vector3(cap.X, _floorY + CapTop, cap.Z), round, "head");
    }

    // ------------------------------------------------------------------------------------------------------------------ 375: the pound felt
    /// <summary>A pound has counted, at <paramref name="at"/> (his head's cap, or his navel), in what was round
    /// <paramref name="roundWas"/>: the game STOPS for a moment (SmsPeteyPoundFx: a true freeze, with its burst, its ring and his
    /// shudder, and the camera's kick after it); his petals come off with the hit point; and when the hit has ended a round
    /// and he has hit points left, a roar is due the next time he is up in the air.</summary>
    private void PoundFelt(Vector3 at, int roundWas, string where)
    {
        bool last = _hp <= 0;
        float hold = last ? PoundFreezeLastSeconds : PoundFreezeSeconds;
        if (PoundFxUp) _poundFx.Begin(at, hold, PoundBurstSize, PoundRingSize, PoundShudder, PoundKick);
        int before = _petalsShown;
        PetalsSet(true);
        _rageDue = RoundRoar && !last && RoundNow != roundWas;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE POUND FELT (375, on his {where}): the game stops {hold:F2} s; his petals {before} -> {_petalsShown} (hp {_hp} of {3 * _hitsPerRound}){(_rageDue ? $"; round {roundWas} is over: he will ROAR when he is up" : "")}");
    }

    /// <summary>His petals as his hit points have them: PetalCount with all of them, none with none. Those he has too many of come
    /// off, in PetalOrder -- and fall (<paramref name="drop"/>) from where they grew.</summary>
    private void PetalsSet(bool drop)
    {
        int full = Math.Max(1, 3 * _hitsPerRound);
        int want = PetalsShowHealth ? Mathf.Clamp((int)MathF.Round(PetalCount * _hp / (float)full), 0, PetalCount) : PetalCount;
        while (_petalsShown > want)
        {
            int i = PetalOrder[PetalCount - _petalsShown];
            _petalsShown--; _petalGone[i] = true;
            if (!drop || !PoundFxUp || _caveSkel == null || _petalBones[i] < 0) continue;
            Vector3 root = _caveSkel.GlobalTransform * _caveSkel.GetBoneGlobalPose(_petalBones[i]).Origin;
            Vector3 head = _petalHeadBone >= 0 ? _caveSkel.GlobalTransform * _caveSkel.GetBoneGlobalPose(_petalHeadBone).Origin : GlobalPosition + Vector3.Up * 6f;
            _poundFx.Drop(root, root - head, _petalsMat);
        }
        // (a petal never grows back in a fight; a drive that sets his hit points again before his first hit has none gone)
        if (_petalsShown < want && HeadPounds == 0 && HipDrops == 0 && RocksOnHim == 0) { _petalsShown = want; Array.Clear(_petalGone, 0, PetalCount); }
        // his end: the game's own end model has its petals painted on -- the petal's third of their texture is cut away there
        if (_hp <= 0 && PetalsShowHealth) EndPetalsCut();
    }
    /// <summary>The petals that have come off, every drawn frame: their joints next to nothing, on top of the clip's pose (as the
    /// base swells his belly's joints).</summary>
    private void PetalsTick()
    {
        if (_caveSkel == null || _petalsShown >= PetalCount) return;
        for (int i = 0; i < PetalCount; i++)
            if (_petalGone[i] && _petalBones[i] >= 0) _caveSkel.SetBonePoseScale(_petalBones[i], Vector3.One * 0.001f);
    }
    /// <summary>How much higher than his hover he hangs while he roars (metres). 379: and how far over the top of his head his
    /// upper jaw stands, flung up, in the clip he roars by in the air (rage): the camera is asked to look up that much
    /// higher -- seen: as played, the upper lip of his open mouth was over the top of the picture.</summary>
    private const float RageLift = 1.4f, RageGape = 2.6f;
    /// <summary>His roar is over the top of the game's picture -- up in the air his head is twelve metres over the sand, and the
    /// camera looks down at Mario (seen: as played only his legs were in the picture, at its upper edge). So, as for his dive's
    /// row of blocks (363), the camera is asked to look up at the top of him and to draw back, every tick that he comes up for
    /// a roar and roars (SunshineCamera.SmsLookUpAt: only the picture changes, and it lets go of itself).</summary>
    private void RoarShown()
    {
        if (!RoarCameraShows || _mario == null || !IsInstanceValid(_mario)) return;
        Vector3 top = new(GlobalPosition.X, _floorY + HoverHeight + RageLift + StandsTall + RageGape + 0.5f, GlobalPosition.Z);
        _mario.SmsCamera?.SmsLookUpAt(top, DiveCameraBack, GlobalPosition, DiveCameraPost, StandsTall);
    }
    /// <summary>383: the same for his storm (StormCameraShows), every tick that it is wanted: the top named is his own where he
    /// is now, and as far over his head as his upper jaw goes when he rears back for the big one (the roar's clip). His storm's
    /// height is his roar's, so on his way from the roar to the cave's middle the picture stays as the roar left it.</summary>
    private void StormShown()
    {
        if (!StormCameraShows || _mario == null || !IsInstanceValid(_mario)) return;
        Vector3 top = new(GlobalPosition.X, GlobalPosition.Y + StandsTall + RageGape + 0.5f, GlobalPosition.Z);
        _mario.SmsCamera?.SmsLookUpAt(top, DiveCameraBack, GlobalPosition, DiveCameraPost, StandsTall);
    }
    /// <summary>One shake of the cave under his roar: the camera (his landing's shake, and on the odd ones his tumble's as well),
    /// the pad, and sand thrown up at three spots of the floor -- one by Mario, two anywhere -- as if shaken loose.</summary>
    private void RageShake(int n)
    {
        RageShakes++;
        Shake(ShakeLand);
        if ((n & 1) == 1) Shake(ShakeTumbleIn);
        RumblePad(n == 1 ? 2 : 1);
        if (!SandFx) return;
        Vector3 m = _mario != null && IsInstanceValid(_mario) ? _mario.GlobalPosition : ArenaCentre;
        for (int k = 0; k < 3; k++)
        {
            float a = Rand() * Mathf.Tau, r = k == 0 ? 3.5f + 3f * Rand() : 6f + 22f * Rand();
            Vector3 c = k == 0 ? m : ArenaCentre;
            SmsCaveSandFx.Sandy(FxParent, InRoom(new Vector3(c.X + MathF.Cos(a) * r, _floorY, c.Z + MathF.Sin(a) * r)), 0.55f + 0.35f * Rand(), 34, false);
        }
    }
    /// <summary>The end model (the game's own, shown as he dies) wears its petals and its leaves as one painted surface: its
    /// dissolve shader cuts the petal's third of that texture away (petal_cut), so that a Petey who has lost them all does not
    /// have them back as he melts.</summary>
    private void EndPetalsCut()
    {
        var end = GetNodeOrNull<Node3D>("EndModel");
        if (end == null) return;
        foreach (Node n in end.FindChildren("*", "MeshInstance3D", true, false))
        {
            var mi = (MeshInstance3D)n;
            for (int k = 0; k < mi.GetSurfaceOverrideMaterialCount(); k++)
                if (mi.GetSurfaceOverrideMaterial(k) is ShaderMaterial sm && sm.ResourceName != null && sm.ResourceName.StartsWith("_nuki")
                    && sm.Shader != null && sm.Shader.ResourcePath.EndsWith("PeteyEndDissolve.gdshader"))
                    sm.SetShaderParameter("petal_cut", 1f);
        }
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
                if (_time == 0)
                {
                    ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.Fly; Hovers++;
                    if (_spent && _anim != null) _anim.SpeedScale *= 0.6f;           // (383: spent after his storm, his wings labour)
                }
                TurnToMario(1f);
                // (383: spent, he rides up and down on his breath)
                float hoverAt = HoverHeight + (_spent ? 0.3f * MathF.Sin(Mathf.Tau * 1.3f * _time / SmsUnits.TicksPerSecond) : 0f);
                _lin = new Vector3(0f, Mathf.Clamp(hoverAt - HeightNow, -0.03f, 0.03f), 0f) * U;
                if (AirAttacks && _mario != null)
                {
                    // (374: in a chain -- he has just let his cages go and taken off -- of the hover's wait no more than ChainHoverSeconds.
                    // 383: spent after his storm, no less than StormSpentSeconds: the hose has its time)
                    float wait = _chain ? MathF.Min(ChainHoverSeconds, AttackAfterNow) : _spent ? MathF.Max(StormSpentSeconds, AttackAfterNow) : AttackAfterNow;
                    if (_time < (int)(wait * SmsUnits.TicksPerSecond)) return false;
                    if (_spent)
                    {
                        // (383: spent, he does not attack from where his storm left him. He flies to a spot by Mario and hovers
                        // there first, as he did after a round's roar before he had a storm: the round's first attack keeps its
                        // lead-in. Driven in the fight without it: round 3's spin began in the cave's middle the moment his time
                        // spent was up, Mario 5 m from him with the hose out and the ledge 30 m off, and the spin ran out before
                        // he was up on it -- that round's first hit took 106 s where it had taken 18)
                        _spent = false;
                        PushAfterCurrent(NerveCaveFly);
                        return true;
                    }
                    int next = NextAirAttack();
                    if (_chain)
                    {
                        _chain = false; Chained++;
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STRAIGHT ON from his cages into {NerveName(next)} (374; round {RoundNow}; he hovered {_time / (float)SmsUnits.TicksPerSecond:F2} s)");
                    }
                    PushAfterCurrent(next);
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
                    // 372: from round 2 on the hose alone no longer has him down before he spits: FLUDD says what the water is for now
                    if (ShowHints && RoundNow >= 2 && BallBackDrops > 0 && BallBackHintsSaid == 0 && !string.IsNullOrEmpty(HintBallBack)) { BallBackHintsSaid++; _boxes.Enqueue(HintBallBack); }
                }
                TurnToMario(1.2f);
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -0.03f, 0.03f), 0f) * U;
                float f = BckFrame();
                if (!_spat && f >= SpitFrame) { _spat = true; _ballsLeft--; LaunchBall(); }
                else if (_spat && _ballsLeft > 0 && f >= SpitAgainFrom) { SeekBck(SpitAgainTo); _spat = false; }
                if (!BckEnded()) return false;
                // 374, HE CHAINS: from round ChainFromRound his volley is followed straight by the round's next attack -- no flight to
                // a new spot, no hover's wait
                if (Chains)
                {
                    Chained++;
                    int next = NextAirAttack();
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STRAIGHT ON from his goop balls into {NerveName(next)} (374; round {RoundNow})");
                    PushAfterCurrent(next);
                    return true;
                }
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
                        if (IsBck(BckFallEnd) && BckEnded())
                        {
                            // 372: A SLAM THAT MISSED -- he has thrown himself flat for nothing, and lies there on his back, his navel
                            // open (the game's own tumble: its pound, its get-up, its hand-over) for SlamDownSeconds
                            if (!_slamHit && SlamDownSeconds > 0f)
                            {
                                SlamDowns++;
                                TumbleTime = (int)(SlamDownSeconds * tps);
                                if (ShowHints && SlamDownHintsSaid == 0 && !string.IsNullOrEmpty(HintSlamDown)) { SlamDownHintsSaid++; _boxes.Enqueue(HintSlamDown); }
                                if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SLAM MISSED: he lies on his back at {FloorSpot}, his navel open for {SlamDownSeconds:F1} s");
                                PushAfterCurrent(NerveTumble);
                                return true;
                            }
                            SetBck(BckGetUp); if (_anim != null) _anim.SpeedScale *= SlamGetUpRate; Shake(ShakeGetUp); RumblePad(0);
                        }
                        else if (IsBck(BckGetUp) && BckEnded()) { PushAfterCurrent(NerveCaveTakeOff); return true; }
                        break;
                }
                ShadowTick();
                return false;
            }

            case NerveCaveDive:                                  // 351, 366, THE DIVE: up onto his row of blocks, off it at Mario head first into the sand -- the rocks come out as he hits it -- and up again out of breath
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Dives++;
                    _diveFlip = DiveKinds == DiveKind.FlipOnly || (DiveKinds == DiveKind.Both && _diveCount % 2 == 0);
                    _diveCount++;
                    _divePhase = 0; _diveT = 0; _dropV = 0f; _splashed = false; _rocksOfDive = 0; _rockTargets.Clear();
                    _divePitch = 0f; _blockUp = 0; _flipAge = 0f;
                    BlocksOff();                                                      // (none of an earlier dive's is left standing)
                    PlaceRow();                                                       // (363: his row of blocks, high in the arena, where the player is looking)
                    DropShadow();
                    // 366: he is on his way up onto the row's middle at once, while its blocks are still coming up
                    _upFrom = GlobalPosition; _upTo = RowMiddle;
                    float upFar = (_upTo - _upFrom).Length();
                    _upSeconds = Mathf.Clamp(upFar / MathF.Max(1f, DiveFlyUpSpeed), 0.35f, 2.5f);
                    _upArc = MathF.Min(2.5f, 0.1f * upFar);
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
                    case 0:                                                           // 358, 363, THE BLOCKS: a row, high in the arena -- 366: all but at once, and he is already FLYING UP onto its middle
                    {
                        int every = Math.Max(1, (int)(DiveBlockEverySeconds / Haste * tps));
                        if (_blockUp < DiveBlocks && _diveT % every == 0) BlockUp(_blockUp++);
                        // his flight up from where he hovered: on his wings, eased at both ends, an arc over the straight way
                        int flightT = Math.Max(1, (int)(_upSeconds / Haste * tps));
                        Turn(YawOf(Flat(_upTo - _upFrom)), 6f);
                        _diveT++;
                        float k = MathF.Min(1f, (float)_diveT / flightT), was = MathF.Min(1f, (float)(_diveT - 1) / flightT);
                        float e = k * k * (3f - 2f * k), eWas = was * was * (3f - 2f * was);
                        _lin = Flat(_upTo - _upFrom) * (e - eWas) * U;
                        SetHeight(Mathf.Lerp(_upFrom.Y, _upTo.Y, e) + _upArc * 4f * k * (1f - k) - _floorY);
                        if (_diveT < flightT) break;
                        // down on the row, once: it shudders under him (366: he does not go along it)
                        while (_blockUp < DiveBlocks) BlockUp(_blockUp++);
                        SetBck(BckCaveHop); Hasten(); DiveLandings++;
                        Shake(ShakeTumble); RumblePad(0); PlaySe(RockBreakSe, -9f, 1.9f);
                        _divePhase = 1; _diveT = 0;
                        break;
                    }
                    case 1:                                                           // ON THE ROW: sunk into his stem, turned to Mario -- a moment, and he leaps
                    {
                        TurnToMario(6f);
                        if (++_diveT < (int)(DiveRowSeconds / Haste * tps)) break;
                        LeapOff();
                        _divePhase = 2; _diveT = 0;
                        break;
                    }
                    case 2:                                                           // THE LEAP, at Mario, and the tell: front flips curled up, or tipped over once stiff as a pole
                    {
                        float riseTicks = MathF.Max(1f, DiveLeapSeconds / Haste * tps);
                        float k = Mathf.Clamp(++_diveT / riseTicks, 0f, 1f);
                        float up = 1f - (1f - k) * (1f - k);                                      // up fast, slowing to the top -- and a little toward Mario, the same way
                        SetHeight(_leapFromH + DiveLeapHeight * up);
                        LeapAlong(DiveRiseShare * up);
                        // the flips turn from the moment he leaves the row; the sailor dive goes up stiff and only then tips over, until he
                        // points down the line he will come in on
                        if (_diveFlip) FlipTurn();
                        else
                        {
                            float t = Mathf.Clamp((k - SailorStiff) / (1f - SailorStiff), 0f, 1f);
                            _divePitch = _sailorPitch * t * t * (3f - 2f * t);
                        }
                        LandingPatch();
                        if (k < 1f) break;
                        _divePhase = 3; _diveT = 0; _dropV = 0f;
                        break;
                    }
                    default:                                                          // DOWN: the sailor dive hangs head down a moment and drops; the flips go on turning -- INTO THE SAND, and the rocks come out
                    {
                        if (_diveFlip) FlipTurn();
                        else if (++_diveT <= (int)(DiveHangSeconds / Haste * tps)) { LandingPatch(); break; }
                        _dropV -= DiveFallGravity * Haste * Haste / tps;              // 369: by his own weight (a later round's haste shortens the fall as it does the leap)
                        float h = HeightNow + _dropV / tps;
                        if (h < 0.6f) CollisionMask = 0;                              // through the floor
                        if (!_splashed)
                        {
                            // (from the top of his leap he comes down to his patch on a STRAIGHT LINE, faster and faster: as much of the way
                            // along as of the way down. While he is high he is still far off -- the game's camera has him and Mario in
                            // one picture -- and he comes AT Mario as he comes down)
                            float top = _leapFromH + DiveLeapHeight;
                            LeapAlong(DiveRiseShare + (1f - DiveRiseShare) * Mathf.Clamp((top - h) / MathF.Max(0.5f, top - DiveHeadUnder), 0f, 1f));
                            LandingPatch();
                            if (h < DiveHeadUnder) { _splashed = true; DiveLanded(); }    // 366: HIS HEAD MEETS THE SAND -- and the rocks come out, there and then
                        }
                        if (h > -RiseDepth) { SetHeight(h); break; }
                        // under it: OUT OF BREATH -- he comes up where he went in, stuck and dazed (the knock-down's own coming up)
                        SetHeight(-RiseDepth);
                        _dropJoin = true; _dazedNext = DiveBreathSeconds;
                        PushAfterCurrent(NerveCaveDrop);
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
                    if (_bonkDue) { _bonkDue = false; BonkAt(_crashAt); }              // (385: his spin's crash is a bonk)
                }
                // thrown back off it a few metres, dying away
                _lin = -_spinDir * (CrashBackSpeed * MathF.Max(0f, 1f - _time / (0.7f * tps)) / tps) * U;
                SetHeight(MathF.Max(0f, HeightNow - CrashFallSpeed / tps));           // (372: struck out of his hover he is 1.6 m up: down onto the sand in a tenth of a second)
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

            case NerveCaveCages:                                 // 353, 365, THE CAGES: down onto the sand, his cages hauled up out of it and THROWN at Mario; then he hauls at them where they stick
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.None; CageAttacks++;
                    CollisionMask = 0;                                                // (he stands where the nerve puts him; nothing of the map moves him)
                    EnsureCages();
                    _cagePhase = 0; _cageT = 0; _cageStep = 0; _cageNow = -1; _tugWas = 0f;
                    CageMarksOff();
                    // what he does with them (365): he throws each he has, his right one first
                    _cageSteps.Clear();
                    for (int i = 0; i < _cages.Length; i++) { _cageUp[i] = false; _cageMode[i] = CageMode.Hung; if (CageInPlay(i)) _cageSteps.Add(i); }
                    // (381: and before he throws them he goes after Mario swinging them, CageSwings times)
                    _swingsLeft = _cageSteps.Count > 0 ? Math.Max(0, CageSwings) : 0; _swingN = 0;
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: COMES DOWN FOR HIS CAGES at {GlobalPosition} ({CagesLeft} left; round {RoundNow}; {_swingsLeft} swing(s) before he throws)");
                }
                float ct = BckFrame() / 60f;                                          // seconds into his clip (it runs faster with the rounds, and the attack with it)
                ThrownCagesTick();                                                    // (365: those out of his leaf fly, tumble and stick by themselves)
                switch (_cagePhase)
                {
                    case 0:                                                           // down onto the sand, facing Mario
                    {
                        TurnToMario(2.5f);
                        SetHeight(Mathf.MoveToward(HeightNow, 0f, CageLandSpeed / tps));
                        if (HeightNow > 0.001f) break;
                        if (_cageSteps.Count == 0) { _chain = Chains; PushAfterCurrent(NerveCaveTakeOff); return true; }   // (no cage left to haul up)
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
                        SweepMarkFade();
                        if (++_cageT < (int)(CageHoldSeconds / Haste * tps)) break;
                        if (_swingsLeft > 0) { BeginHop(); break; }                    // (381: first he goes after Mario swinging them)
                        if (_cageStep >= _cageSteps.Count) { _cagePhase = 5; _cageT = 0; break; }   // (all thrown: he waits for them to come to rest)
                        bool inAir = false;                                           // (one patch at a time: the next is lifted when the last is down)
                        for (int j = 0; j < _cages.Length; j++) if (_cageMode[j] == CageMode.Flying) inAir = true;
                        if (inAir) break;
                        BeginThrow(_cageSteps[_cageStep++]);
                        break;
                    }
                    case 3:                                                           // THE TELL: he rears back and swings the cage up over him; where it will come down is marked
                    {
                        int i = _cageNow;
                        float u = Mathf.Clamp(ct / CaveClipMarks.ThrowLift, 0f, 1f), e = u * u * (3f - 2f * u);
                        // its patch follows its aim -- Mario, or the sand ahead of his run -- and he turns with it, until the cage leaves his leaf
                        _throwAt = _throwAt.MoveToward(ThrowTarget(i), CagePatchSpeed / tps);
                        Vector3 to = Flat(_throwAt - FloorSpot);
                        if (to.LengthSquared() > 0.25f) Turn(YawOf(to), 2f);
                        ThrowBlotShow(0.6f * u); ThrowLaneShow(0.6f * u, true);
                        Vector3 side = BearingFrom(_yaw, -90f * CageSide(i)), tip = LeafTip(i);
                        _cageAt[i] = _cageFrom[i].Lerp(FloorSpot + Vector3.Up * CageOverhead - Fwd * 1.5f + side * 2.8f, e) + side * (3f * MathF.Sin(MathF.PI * e));
                        Vector3 toTip = tip - _cageAt[i];
                        CageAt(i)?.Carry(_cageAt[i], _cageUpFrom[i].Slerp(toTip.LengthSquared() > 0.01f ? toTip.Normalized() : Vector3.Up, MathF.Min(1f, 2f * e)));
                        CageAt(i)?.VineFrom(tip, 0f);
                        HangCages(i);
                        if (ct < CaveClipMarks.ThrowLift) break;
                        ReleaseCage(i);
                        _cagePhase = 4;
                        break;
                    }
                    case 4:                                                           // THE THROW: his leaf comes over and down and the cage is on its way (ThrownCagesTick); he stands up again
                    {
                        HangCages(-1);
                        if (ct < CaveClipMarks.ThrowLift + CaveClipMarks.ThrowFling + 0.12f) break;
                        CageStand(0.25f);
                        break;
                    }
                    case 5:                                                           // he waits, his eyes on Mario, until none of his cages is in the air or tumbling
                    {
                        TurnToMario(2f);
                        HangCages(-1);
                        bool loose = false;
                        for (int j = 0; j < _cages.Length; j++) if (CageAt(j) != null && _cageMode[j] != CageMode.Hung && _cageMode[j] != CageMode.Fast) loose = true;
                        if (loose) break;
                        if (!BeginHaul(-1)) CageLetGo();                              // (none is fast in the sand -- all burst already: he lets go)
                        break;
                    }
                    case 6:                                                           // THE OPENING: his cages are fast in the sand and he hauls at them, turn about -- a ground pound on one bursts it (CagePoundCheck)
                    {
                        int i = _cageNow;
                        if (CageAt(i) is not SmsPeteyCage held || held.Now != SmsPeteyCage.State.Stuck) { if (!BeginHaul(i)) CageLetGo(); break; }
                        Vector3 toCage = Flat(held.Foot - FloorSpot);
                        if (toCage.LengthSquared() > 0.25f) Turn(YawOf(toCage), 3.5f);
                        // each heave of his rocks it in the sand
                        if (_tugWas < 0.4f && ct >= 0.4f)
                        {
                            held.Tug(0.045f);
                            if (SandFx) SmsCaveSandFx.Sandy(FxParent, OnFloor(held.Foot), 0.45f, 22, false);
                            Shake(ShakeTumble); RumblePad(0);
                        }
                        _tugWas = ct;
                        HangCages(-1);
                        if (++_cageT >= (int)(CageStuckSeconds * tps))
                        {
                            _missedCages++;
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: NO STUCK CAGE WAS BURST in {CageStuckSeconds:F1} s: the sand takes his cages back");
                            CageLetGo();
                            break;
                        }
                        if (++_haulT >= (int)(CageHaulEachSeconds * tps)) BeginHaul(i);   // (turn about: his other one, if it is fast too)
                        break;
                    }
                    case 8:                                                           // 381, THE HOP: he springs over the sand to where his cage's ring goes through Mario
                    {
                        HangCages(-1, 0.18f);                                         // (they swing out behind him as he goes)
                        SweepMarkFade();
                        TurnToMario(6f);
                        if (ct < CaveClipMarks.HopUp) break;                          // (he sinks into his stem first)
                        float k = Mathf.Clamp((ct - CaveClipMarks.HopUp) / (CaveClipMarks.HopDown - CaveClipMarks.HopUp), 0f, 1f);
                        Vector3 p = _hopFrom.Lerp(_hopTo, k);
                        GlobalPosition = new Vector3(p.X, _floorY + _hopHigh * 4f * k * (1f - k), p.Z);
                        if (k < 1f) break;
                        SandBurst(1.2f, 80); Shake(ShakeLand); RumblePad(1); PlaySe(CageLandSe, -4f, 1.15f);
                        _solidPending = true;
                        BeginSweep(SwingCage());                                      // (and as he lands he is already winding up)
                        break;
                    }
                    case 9:                                                           // 381 (353), THE TELL: he twists away and casts the cage out behind him; its sweep is marked on the sand
                    {
                        int i = _cageNow;
                        float u = Mathf.Clamp(ct / CaveClipMarks.Wind, 0f, 1f), e = u * u * (3f - 2f * u);
                        _markStrength = 0.45f + 0.55f * e; SweepMarkShow();            // (there from the first frame: it is the tell)
                        _cageAt[i] = _cageFrom[i].Lerp(SweepPoint(_sweepFrom), e) + Vector3.Up * (2.2f * MathF.Sin(MathF.PI * e));
                        CageAt(i)?.Carry(_cageAt[i], _cageUpFrom[i].Slerp(SweepUp(_sweepFrom), e));
                        CageAt(i)?.VineFrom(LeafTip(i), 0.3f * (1f - e));
                        HangCages(i);
                        if (ct < CaveClipMarks.Wind) break;
                        _cagePhase = 10; _sweepWas = _sweepFrom;
                        PlaySe(CageSwingSe); Shake(ShakeGetUp); RumblePad(1);
                        if (SandFx) SmsCaveSandFx.Sandy(FxParent, OnFloor(_cageAt[i]), 0.7f, 40, false);
                        CageTrail(i, true);
                        break;
                    }
                    case 10:                                                          // 381 (353), THE SWEEP: the cage runs round him along the sand, its vine low between it and him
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
                        _cagePhase = 11; _cageNow = -1;                               // (the cage is let hang again: it comes back under its leaf, swinging)
                        CageTrail(i, false);
                        break;
                    }
                    case 11:                                                          // 381: he gathers himself, and goes on -- after Mario again, or to throw them
                    {
                        HangCages(-1, 0.16f);
                        SweepMarkFade();
                        if (ct < CaveClipMarks.Wind + CaveClipMarks.Sweep + CaveClipMarks.SwingGather) break;
                        _swingsLeft--; _swingN++;
                        if (_swingsLeft > 0) BeginHop(); else CageStand(0.2f);
                        break;
                    }
                    default:                                                          // he lets them go: the sand takes them, and he takes off
                    {
                        if (++_cageT < (int)(CageLetGoSeconds * tps)) break;
                        _chain = Chains;                                              // (374: and from the take-off straight into his next attack)
                        PushAfterCurrent(NerveCaveTakeOff);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveStoneHeads:                                 // 386, THE STONE HEADS ARE AWAKE: he hangs up over the cave's middle while the three heads on the ledge spit goop, and water on them shuts them
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; StoneHeadPieces++;   // (he is out of the water's reach up there)
                    CollisionMask = 0;
                    // (the roar that opened the round has woken them, and they spit already -- or, with OnlyAttack =
                    // StoneHeadsOnly, none is awake: he goes to the middle and roars for them there)
                    _stoneByRoar = StoneHeadsAwakeNow > 0;
                    _stonePhase = 0; _stoneT = 0;
                    if (!_stoneByRoar) _stoneWoken = 0;
                    HangOff(); DropShadow();                                         // (his hanging head does not swing through it)
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {(_stoneByRoar ? "THE STONE HEADS ARE AWAKE, woken by the round's roar" : "HE GOES TO WAKE THE STONE HEADS")} (386; round {RoundNow}): from {GlobalPosition} to the cave's middle, {StoneHeadsHeight:F1} m up; {_stoneHeads.Count} head(s), {StoneHeadsAwakeNow} awake");
                }
                float hold = Mathf.Clamp(StoneHeadsHeight - HeightNow, -0.09f, 0.09f);    // (up to his height over the middle, and held there)
                switch (_stonePhase)
                {
                    case 0:                                                           // to the cave's middle, and up
                    {
                        Vector3 to = Flat(OnFloor(ArenaCentre) - FloorSpot);
                        float dist = to.Length(), step = StormFlySpeed * Haste / tps;
                        // (on his way to roar for them the camera looks up at him, as for the round's roar. Woken by the
                        // round's roar they spit already: the picture is the player's, for the heads and their patches)
                        if (!_stoneByRoar) RoarShown();
                        if (dist > 0.3f) Turn(YawOf(to), 3f); else TurnToMario(3f);
                        if (dist > step) { _lin = new Vector3(to.X / dist * step, hold, to.Z / dist * step) * U; break; }
                        _lin = new Vector3(to.X, hold, to.Z) * U;
                        if (MathF.Abs(StoneHeadsHeight - HeightNow) > 0.3f) break;
                        _stoneT = 0;
                        if (_stoneByRoar) { ChangeBck(BckHovering); _stonePhase = 2; break; }
                        _stonePhase = 1;
                        SetBckBlend(BckCaveRage, 0.12f);
                        PlaySe(RageSe, 3f, 0.8f); Shake(ShakeGetUp); RumblePad(2);
                        break;
                    }
                    case 1:                                                           // HIS ROAR: one head after another wakes
                    {
                        TurnToMario(1.2f); RoarShown();
                        _lin = new Vector3(0f, hold, 0f) * U;
                        float t = ++_stoneT / tps;
                        StoneHeadsWake(t);
                        if (t < RoarSeconds) break;
                        StoneHeadsWake(float.MaxValue);
                        ChangeBck(BckHovering);
                        _stonePhase = 2; _stoneT = 0;
                        break;
                    }
                    default:                                                          // he hangs there while they spit: until all are shut, or their time is up
                    {
                        TurnToMario(1.2f);
                        _lin = new Vector3(0f, hold, 0f) * U;
                        _stoneT++;
                        if (StoneHeadsAwakeNow == 0)
                        {
                            StoneHeadsAllShut++;                                      // (they stay shut while he lies in the sand for it: StoneHeadsTick)
                            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: ALL THE STONE HEADS ARE SHUT ({_stoneT / tps:F1} s after he came to hang over the middle): {(StoneHeadsShutDropsHim ? "he chokes and drops into the sand" : "he flies on")}");
                            if (StoneHeadsShutDropsHim)
                            {
                                PlaySe(ChokeSe); Shake(ShakeGetUp); RumblePad(2);
                                Falls++; _stack.Clear(); PushAfterCurrent(NerveCaveDrop);   // (as the water knocks him out of the air)
                                return true;
                            }
                            PushAfterCurrent(NerveCaveFly);
                            return true;
                        }
                        if (_stoneT < (int)(StoneHeadsSeconds * tps)) break;
                        StoneHeadsTimedOut++;
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE STONE HEADS' TIME IS UP ({StoneHeadsSeconds:F0} s; {StoneHeadsAwakeNow} still awake): they sleep, and he flies on");
                        StoneHeadsSleep();
                        PushAfterCurrent(NerveCaveFly);
                        return true;
                    }
                }
                return false;
            }

            case NerveCaveStomp:                                 // 382, THE STOMPS: down onto the sand, and leap after leap at Mario -- his shadow where he will land, a wave of sand and a puddle of goop from where he does
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckHovering); OffBinder(); Weak = WeakPoint.None; StompAttacks++;
                    CollisionMask = 0;                                                // (he is where the nerve puts him; nothing of the map moves him)
                    _stompPhase = 0; _stompT = 0; _stompN = 0;
                    DropShadow();
                    if (ShowHints && !string.IsNullOrEmpty(HintStomp) && StompHintsSaid == 0) { StompHintsSaid++; _boxes.Enqueue(HintStomp); }
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: COMES DOWN TO STOMP at {GlobalPosition} ({Stomps} leap(s); round {RoundNow})");
                }
                float ct = BckFrame() / 60f;                                          // seconds into the leap's clip (it runs at the leap's own pace)
                switch (_stompPhase)
                {
                    case 0:                                                           // down onto the sand, facing Mario
                        TurnToMario(2.5f);
                        SetHeight(Mathf.MoveToward(HeightNow, 0f, CageLandSpeed / tps));
                        if (HeightNow > 0.001f) break;
                        BeginStomp();
                        break;
                    case 1:                                                           // THE TELL: he sinks into his stem, his eyes on Mario
                        TurnToMario(4f);
                        if (ct < CaveClipMarks.HopUp) break;
                        StompAim();                                                   // (he springs: where he will land is fixed, and his shadow lies there)
                        _stompPhase = 2;
                        break;
                    case 2:                                                           // in the air: an arc over the sand to his shadow
                    {
                        float k = Mathf.Clamp((ct - CaveClipMarks.HopUp) / (CaveClipMarks.HopDown - CaveClipMarks.HopUp), 0f, 1f);
                        Vector3 p = _hopFrom.Lerp(_hopTo, k), way = Flat(_hopTo - _hopFrom);
                        GlobalPosition = new Vector3(p.X, _floorY + _hopHigh * 4f * k * (1f - k), p.Z);
                        if (way.LengthSquared() > 0.25f) Turn(YawOf(way), 6f);
                        StompShadow(k);
                        if (k < 1f) break;
                        SetHeight(0f);
                        StompLanded();
                        _stompPhase = 3; _stompT = 0;
                        break;
                    }
                    default:                                                          // down: he gathers himself and leaps again -- or takes off
                        TurnToMario(3f);
                        if (++_stompT < (int)(StompRestSeconds / Haste * tps)) break;
                        if (++_stompN < Stomps) { BeginStomp(); break; }
                        PushAfterCurrent(NerveCaveTakeOff);
                        return true;
                }
                return false;
            }

            case NerveCaveStorm:                                 // 383, HIS STORM: to the cave's middle, and three stages of goop, each marked on the sand -- the spiral, the packs, the big one -- then he hangs spent
            {
                float tps = SmsUnits.TicksPerSecond;
                if (_time == 0)
                {
                    ChangeBck(BckFly); OffBinder(); Weak = WeakPoint.None; Storms++;   // (the water does nothing to him while it lasts)
                    CollisionMask = 0;
                    _stormPhase = 0; _stormT = 0; _stormStep = 0; _stormPack = 0; _stormBig = null; _stormBigDown = false; _spent = false;
                    _stormCurl = (Storms & 1) == 1 ? 1f : -1f;                        // (its arms curl one way, and the other way the next time)
                    StormBlotOff(); DropShadow();
                    if (ShowHints && !string.IsNullOrEmpty(HintStorm) && StormHintsSaid == 0) { StormHintsSaid++; _boxes.Enqueue(HintStorm); }
                    PlaySe(SpinSe, 0f, 0.8f);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM BEGINS (383; round {RoundNow}): from {GlobalPosition} to the cave's middle, {StormHeight:F1} m up");
                }
                float hold = Mathf.Clamp(StormHeight - HeightNow, -0.06f, 0.06f);     // (up to his storm's height, and held there)
                switch (_stormPhase)
                {
                    case 0:                                                           // to the cave's middle
                    {
                        Vector3 to = Flat(OnFloor(ArenaCentre) - FloorSpot);
                        float dist = to.Length(), step = StormFlySpeed * Haste / tps;
                        StormShown();                                                 // (the camera that looked up at his roar follows him to the middle; it lets go as the spiral begins)
                        if (dist > 0.3f) Turn(YawOf(to), 3f); else TurnToMario(3f);
                        if (dist > step) { _lin = new Vector3(to.X / dist * step, hold, to.Z / dist * step) * U; break; }
                        _lin = new Vector3(to.X, hold, to.Z) * U;
                        if (MathF.Abs(StormHeight - HeightNow) > 0.15f) break;
                        BeginSpiral();
                        break;
                    }
                    case 1:                                                           // 1, THE SPIRAL: he turns like a top and flings goop off himself in arms that curl
                    {
                        _lin = new Vector3(0f, hold, 0f) * U;
                        _yaw = Wrap360(_yaw + StormSpinDegPerSecond * Haste / tps);
                        // (the look of his spin: the wind's streaks round him, his leaves' smear, his rocking)
                        _whirlWind = 1f; _whirlSmear = 1f;
                        _spinWobble = Mathf.Wrap(_spinWobble + Mathf.Tau * SpinWobbleTurns / tps, 0f, Mathf.Tau);
                        _spinLean = new Vector3(MathF.Sin(_spinWobble), 0f, MathF.Cos(_spinWobble)) * SpinWobbleDeg;
                        int every = Math.Max(1, (int)(StormStepSeconds / Haste * tps)), steps = Math.Max(2, StormSteps);
                        if (_stormStep < steps && _stormT >= _stormStep * every) SpiralStep(_stormStep++);
                        _stormT++;
                        if (_stormStep < steps || _stormT < (steps - 1) * every + (int)(StormBeatSeconds / Haste * tps)) break;
                        _whirlWind = 0f; _whirlSmear = 0f;
                        if (StormPacks > 0) BeginPacks(); else if (StormBigOne) BeginBig(); else StormSink();
                        break;
                    }
                    case 2:                                                           // 2, THE PACKS: three balls at a spit, a clover of patches ahead of Mario's run
                    {
                        _lin = new Vector3(0f, hold, 0f) * U;
                        TurnToMario(3f);
                        float f = BckFrame();
                        if (!_spat && f >= SpitFrame) { _spat = true; _stormPack++; StormPack(); }
                        else if (_spat && _stormPack < StormPacks && f >= SpitAgainFrom) { SeekBck(SpitAgainTo); _spat = false; }
                        if (_stormPack < StormPacks || !_spat) break;
                        if (++_stormT < (int)(StormBeatSeconds / Haste * tps)) break;
                        if (StormBigOne) BeginBig(); else StormSink();
                        break;
                    }
                    case 3:                                                           // 3, THE BIG ONE, its tell: he rears back, and its great patch comes after Mario
                    {
                        _lin = new Vector3(0f, hold, 0f) * U;
                        TurnToMario(3f);
                        StormShown();                                                 // (the camera looks up at him again: he rears back, and the big one is seen leaving his mouth)
                        if (_mario != null && IsInstanceValid(_mario)) _stormBigAt = _stormBigAt.MoveToward(OnSand(_mario.GlobalPosition, StormBigMostOut), StormBigFollowSpeed * Haste / tps);
                        float ct = BckFrame() / 60f;                                  // (seconds into his roar's clip, which runs at the pace that makes its rearing back StormBigWindSeconds)
                        StormBlotShow(Mathf.Clamp(ct / CaveClipMarks.RoarOpenFrom, 0f, 1f));
                        if (ct < CaveClipMarks.RoarOpenFrom) break;
                        // IT LEAVES HIS MOUTH: its patch lies still from here, and is the ball's own
                        if (_anim != null && _stormWind > 0f) _anim.SpeedScale /= _stormWind;
                        StormBlotOff();
                        _stormBig = StormBall(MouthSpot(), _stormBigAt, StormBigSeconds / Haste, StormBigRadius, StormBigHurtRadius, StormBigPuddleUnits, true, false);
                        _stormPhase = 4; _stormT = 0;
                        PlaySe(RageSe, 3f, 0.72f); Shake(ShakeLand); RumblePad(2);
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM'S BIG ONE leaves his mouth for {_stormBigAt} ({StormBigSeconds / Haste:F2} s in the air; it hurts {StormBigHurtRadius:F1} m round)");
                        break;
                    }
                    case 4:                                                           // the big one in the air, and a beat after it is down
                    {
                        _lin = new Vector3(0f, hold, 0f) * U;
                        TurnToMario(2f);
                        if (!_stormBigDown && _stormBig != null && IsInstanceValid(_stormBig) && !_stormBig.Ended) { StormShown(); break; }   // (until it is down)
                        if (++_stormT < (int)(StormBeatSeconds / Haste * tps)) break;
                        StormSink();
                        break;
                    }
                    default:                                                          // SPENT: he sinks to his hover's height, and hangs there (NerveCaveHover, for StormSpentSeconds)
                    {
                        _lin = new Vector3(0f, Mathf.Clamp(HoverHeight - HeightNow, -StormSinkSpeed / tps, StormSinkSpeed / tps), 0f) * U;
                        TurnToMario(1.5f);
                        if (MathF.Abs(HoverHeight - HeightNow) > 0.05f) break;
                        _spent = StormSpentSeconds > 0f;
                        if (_spent && ShowHints && !string.IsNullOrEmpty(HintStormSpent) && StormSpentHintsSaid == 0) { StormSpentHintsSaid++; _boxes.Enqueue(HintStormSpent); }
                        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM IS OVER ({_time / tps:F1} s; {StormBallsThrown} ball(s) in all his storms, {StormBallHits} on Mario; big ones {StormBigLandings}, on Mario {StormBigHits}): he hangs SPENT {StormSpentSeconds:F1} s");
                        PushAfterCurrent(NerveCaveHover);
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
                    bool firstBox = ShowHints && !string.IsNullOrEmpty(HintHang) && HangHintsSaid == 0;
                    if (firstBox) { HangHintsSaid++; _boxes.Enqueue(HintHang); }
                    // (372: its second box, of what else the head is good for -- straight after the first while he watches the head to
                    // its end; 374: where he goes on with it still up, as his NEXT hang begins: the next attack's own box is due
                    // before two could be read)
                    if (ShowHints && HangStrikesHim && !string.IsNullOrEmpty(HintHangAtHim) && HangAtHimHintsSaid == 0 && HangHintsSaid > 0 && !(firstBox && HangStays))
                    { HangAtHimHintsSaid++; _boxes.Enqueue(HintHangAtHim); }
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
                if (HangUp)
                {
                    // 374, HIS ATTACKS OVERLAP: from round HangStaysFromRound he does not watch it to its end. It has gone by
                    // HangWatchSwings times -- the player has seen it and its line by itself -- and he goes STRAIGHT ON to his next
                    // attack; it swings on over Mario for the passes it has left (MoveObjectPre no longer calls it back for that)
                    if (!HangStays || _hang.Now != SmsPeteyHangHead.Phase.Swinging || _hang.Passes < HangWatchSwings) return false;
                    HangsLeftUp++; Chained++;
                    int next = NextAirAttack();
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HE GOES ON WITH HIS HANGING HEAD STILL UP (374): it has gone by {_hang.Passes} time(s) of {_hang.Swings}, and he goes straight into {NerveName(next)} (round {RoundNow})");
                    PushAfterCurrent(next);
                    return true;
                }
                PushAfterCurrent(NerveCaveFly);
                return true;
            }

            case NerveCaveRage:                                  // 375, THE ROUND'S ROAR: the hit before this ended a round -- up in the air he roars, arms wide, and the cave shakes
            {
                if (_time == 0)
                {
                    _rageDue = false; Rages++; RageShakes = 0; _rageShook = 0; _stoneWoken = 0;
                    // (379: the clip rage, his roar made for the air -- the roar of the sand opens his lower jaw down through his chest)
                    SetBckBlend(BckCaveRage, 0.12f); OffBinder(); Weak = WeakPoint.None;   // (the water does nothing to him while he roars)
                    PlaySe(RageSe, 3f, 0.72f);
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HE ROARS (375): round {RoundNow} begins, {_hp} hit point(s) left; {RoarSeconds:F1} s, the cave shakes {RoarShakes} time(s)");
                }
                TurnToMario(1.2f);
                // (he hangs a little higher while he roars)
                _lin = new Vector3(0f, Mathf.Clamp(HoverHeight + RageLift - HeightNow, -0.03f, 0.03f), 0f) * U;
                RoarShown();
                // THE CAVE SHAKES, RoarShakes times while his mouth is wide: the camera, the pad, and sand thrown up over the floor
                float t = _time / (float)SmsUnits.TicksPerSecond, from = CaveClipMarks.RoarOpenFrom, to = MathF.Max(from + 0.2f, RoarSeconds - 0.3f);
                int due = t < from ? 0 : Math.Min(RoarShakes, 1 + (int)((t - from) / MathF.Max(0.05f, (to - from) / Math.Max(1, RoarShakes))));
                while (_rageShook < due) { _rageShook++; RageShake(_rageShook); }
                // (386: in a round the stone heads open, THIS ROAR WAKES THEM, one after another while his mouth is wide)
                bool heads = StoneHeadsDue;
                if (heads) StoneHeadsWake(t);
                if (_time < (int)(RoarSeconds * SmsUnits.TicksPerSecond)) return false;
                if (heads) StoneHeadsWake(float.MaxValue);                           // (a roar cut short by its knob: those it has not come to wake now)
                // (383: straight from his roar into his storm. 386: or up over the cave's middle, the heads awake under him)
                PushAfterCurrent(heads ? NerveCaveStoneHeads : StormDue ? NerveCaveStorm : NerveCaveFly);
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
                    if (_hp == 0) { StopSmallFry(); ClearPiranhas(); MusicDrop(); }   // the game's PreDie: the goop's small fry go (368: and no more come), his own piranhas too, the music dips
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
                    StopSmallFry();                                                   // (368: and the goop breeds no more Goobles -- his end by the navel comes here without the squash)
                    FreeCages();                                                      // (353: his cages burst, and whoever was in them is free)
                    CloseHintBoxes(); HangOff(); _block = BlockKind.None; SetBuried(false);
                    StoneHeadsSleep();                                                     // (386: and the stone heads are stone again)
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
            OffBinder(); Weak = WeakPoint.None; _block = BlockKind.None; _solidPending = false;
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
                // (375: with a roar due he BURSTS out -- faster, in a bigger burst of sand, with his landing's shake on top)
                SandBurst(_rageDue ? 2.7f : 1.8f, _rageDue ? 240 : 150); Shake(ShakeGetUp); RumblePad(2); PlaySe(RiseSe);
                if (_rageDue) Shake(ShakeLand);
                if (StartsMusic && !_musicStarted) StartMusic();
            }
            SetBuried(false);
            SetBck(BckFlyStart);
            Rises++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: {(fromGround ? "TAKES OFF" : $"COMES UP out of the sand from {_riseFrom:F1} m")} at {GlobalPosition}");
        }
        if (IsBck(BckFlyStart) && BckEnded()) { SetBck(BckFly); SolidBody(false); }
        if (_rageDue) RoarShown();                              // (375: the camera is turning up to him before he roars)
        if (!fromGround || IsBck(BckFly))
        {
            float h = MathF.Min(HeightNow + (fromGround ? TakeOffSpeed : RiseSpeed * (_rageDue ? RoarRiseSpeedUp : 1f)) / SmsUnits.TicksPerSecond, HoverHeight);
            SetHeight(h);
            if (CollisionMask == 0 && h > 0.3f) CollisionMask = 1;
        }
        // (374: in a chain he does not fly to a new spot first: the hover, cut short, and his next attack from where he is.
        // 375: with a roar due -- the hit before this ended a round -- he roars first, up here)
        if (HeightNow >= HoverHeight - 0.001f && IsBck(BckFly)) { PushAfterCurrent(_rageDue ? NerveCaveRage : _chain ? NerveCaveHover : NerveCaveFly); return true; }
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
            PuddleUnits = BallPuddleUnits, Dark = _goopDark, Pale = _goopPale, Skin = _goopSkin, BackDrops = BallBackDrops, BackSeconds = BallBackSeconds / Haste };
        FxParent.AddChild(ball);
        ball.Fire(from, target, seconds);
        _lastBall = ball; _lastBallDrops = 0;
        BallsLaunched++; LastBallTarget = target;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS ball {BallsLaunched} from {from} at {target} ({seconds:F2} s; round {RoundNow})");
    }
    /// <summary>372: FLUDD's drops on a ball of his in the air (the ball tells him of each); the water has turned one round; and it has
    /// come back into his mouth: in the air, and not at another attack, HE CHOKES ON IT -- out of the air and into the sand,
    /// stuck and dazed, as when the hose alone brings him down (the volley is over: the balls he had left are not spat).</summary>
    public void BallDropsSeen(int drops) => _lastBallDrops = drops;
    /// <summary>374: a ball of his in the air has gone by a Mario who was within its reach but NOT over its patch (the ball tells him,
    /// once): no hit -- its patch is its tell.</summary>
    public void BallWentBy(SmsPeteyGoopBall ball)
    {
        BallsWentBy++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a ball goes by Mario in the air at {ball.GlobalPosition}, {Flat(ball.Target - (_mario != null ? _mario.GlobalPosition : ball.Target)).Length():F1} m from its patch (its patch reaches {BallHurtRadius:F1} m): no hit");
    }
    public void BallTurned(SmsPeteyGoopBall ball)
    {
        BallsBack++;
        PlaySe(BallSe, -3f, 1.6f);
        if (ball.MetSpray) BallsBackAtMario++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: FLUDD TURNS A BALL ROUND at {ball.GlobalPosition} ({(ball.MetSpray ? "it came down on Mario as he sprayed its way" : $"{ball.Drops} drops on it in the air")}): back it goes");
    }
    public void BallCameBack(SmsPeteyGoopBall ball, Vector3 at)
    {
        bool chokes = !_dead && (_cur == NerveCaveSpit || _cur == NerveCaveHover || _cur == NerveCaveFly);
        if (chokes)
        {
            BallChokes++;
            Weak = WeakPoint.None; _flyHits = 0;
            PlaySe(ChokeSe); Shake(ShakeLand); RumblePad(1);
            _stack.Clear(); SetNext(NerveCaveDrop);
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS OWN BALL COMES BACK into his mouth at {at}{(chokes ? " -- he CHOKES on it and falls" : " (he is not in the air to choke on it)")}");
    }
    /// <summary>A ball of his has ended (the ball calls this): on the sand, against stone, on Mario, or lost.</summary>
    public void BallEnded(Vector3 at, SmsPeteyGoopBall.Ending how, bool hurt, bool puddle, SmsPeteyGoopBall ball = null)
    {
        // 383: a ball of his storm -- its big one ends the storm's last stage (StormBigLanded); one of the others is counted
        if (ball != null && ball == _stormBig) StormBigLanded(at, how, hurt);
        else if (ball != null && hurt && _stormBalls.Contains(ball)) StormBallHits++;
        LastBallSpot = at; LastBallEnding = how.ToString();
        switch (how)
        {
            case SmsPeteyGoopBall.Ending.Sand: BallsLanded++; break;
            case SmsPeteyGoopBall.Ending.Stone: BallsBlocked++; break;
            case SmsPeteyGoopBall.Ending.Mario: BallsOnMario++; break;
            default: BallsLost++; break;
        }
        if (hurt) BallsHurt++;
        if (puddle) { Puddles++; SaySludge(); }
        if (how != SmsPeteyGoopBall.Ending.Lost) PlaySe(BallSe);
        // 368: one that came down on the sand and missed him plants a piranha in its puddle, as in his room the goop raises them
        // (383: of his storm's balls only those told to: one of each pack, and the big one -- not the spiral's twenty-one)
        bool planted = BallPiranhas && (ball == null || ball.Plants) && puddle && !hurt && how == SmsPeteyGoopBall.Ending.Sand && BallPiranhaFits(at) && PlantPiranha(at);
        if (planted) BallPiranhasPlanted++;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a ball ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}{(puddle ? ", a puddle" : "")}{(planted ? $", and piranha {PiranhasPlanted} is planted in it ({_piranhas.Count} in the cave)" : "")}");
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
        _slamHit = under;                                       // (372: a slam that missed leaves him on his back)
        if (under)
        {
            Vector3 away = off > 0.2f ? Flat(m - FloorSpot).Normalized() : Fwd;
            _mario.TakeDamage(FloorSpot, DamageProfile);
            _mario.SmsThrowMario(away * 1.2f + Vector3.Up, BiteThrowSpeed, this);
            SlamHits++;
        }
        // the wave: it starts beyond his body; Mario inside that (under him, or on him) is not its business
        _ringAt = FloorSpot; _ringTick0 = _tickCount; _ringSpeed = RingSpeed * Haste; _ringTo = RingToRadius; _ringOn = true; _ringDone = _mario == null || off < RingFromRadius - RingBand;
        if (SandFx) SmsCaveSandFx.Ring(FxParent, FloorSpot, RingFromRadius, RingToRadius, _ringSpeed);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SLAMS down at {FloorSpot}, Mario {off:F1} m off{(under ? " -- under him: HIT" : "")}; the wave runs out at {_ringSpeed:F1} m/s");
    }
    /// <summary>The wave, a tick: where its crest is; Mario within RingBand of it with his feet under RingClearHeight is hurt (once a wave) and
    /// knocked away from its middle; when it has passed him untouched it is counted as cleared -- he was over it (a jump, the ledge, a stone).</summary>
    private void RingTick()
    {
        if (!_ringOn) return;
        float r = RingRadiusNow;
        if (r >= _ringTo) { _ringOn = false; return; }                   // (382: a stomp's wave runs out less far than the slam's)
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
            case AirAttack.StompsOnly: return NerveCaveStomp;
            case AirAttack.StormOnly: return NerveCaveStorm;
            case AirAttack.StoneHeadsOnly: if (EnsureStoneHeads()) return NerveCaveStoneHeads; break;   // (a level with no stone heads: the round's others)
        }
        if (_rosterRound != RoundNow) { _rosterRound = RoundNow; _airAttacks = 0; }
        if (RoundNow >= CagesFromRound) EnsureCages();          // (made a hover before he first hauls them up)
        // 362: the round's way in comes first (the spin, or before round 3 the dive); his hanging head is the second thing he does
        int i = _airAttacks++, n = 0;
        Span<int> list = stackalloc int[7];
        bool hang = RoundNow >= HangFromRound;
        if (RoundNow >= SpinFromRound) { list[n++] = NerveCaveSpin; if (hang) { list[n++] = NerveCaveHang; hang = false; } }
        if (RoundNow >= CagesFromRound && CagesLeft > 0) list[n++] = NerveCaveCages;
        if (RoundNow >= DiveFromRound) { list[n++] = NerveCaveDive; if (hang) { list[n++] = NerveCaveHang; hang = false; } }
        if (RoundNow >= StompsFromRound) list[n++] = NerveCaveStomp;      // (382: after the round's way in and its dive, before the balls)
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
    /// <summary>A rock of his (358, 363; 366: out of the sand where his head has just met it). After his FRONT FLIPS they come out
    /// together, each lobbed onto a marked spot: the first where Mario is; the next few evenly round a ring RockSpreadRadius
    /// from that spot (the ring turned another way each dive); and the rest EVERYWHERE -- each to its own bearing from that
    /// spot, evenly round, RockWideFrom to RockWideTo from it. After a SAILOR DIVE it is THE ONE: bigger, and sent rolling
    /// fast along the sand at where Mario will be when it gets there.</summary>
    private void ThrowRock()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        Vector3 m = _mario.GlobalPosition, from = FloorSpot;
        var rock = new SmsPeteyRock { Name = "PeteyRock", Boss = this, Mario = _mario, FloorY = _floorY, Radius = _diveFlip ? RockRadius : AimedRockRadius, HurtRadius = RockHurtRadius, RoomCentre = ArenaCentre };
        // (371: the huge one does not crumble on the open sand after 44 m, as a small one does: it rolls on until it breaks against
        // the ledge or a stone -- the cave's floor is 72 m across)
        if (!_diveFlip && BigRockNow) rock.RollMetres = 80f;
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
                target = WideSpot(mid, dir, far);
                // 371: with nearly twice as many of them, one the wall has sent the other way can come down beside another's mark
                // (driven: two 3.9 m apart, their hurting edges 0.3 m). Between any two marks there is to be room to stand: such a
                // one is moved along its own bearing, farther or nearer by steps, to the first place MarkRoom clear of every mark
                // before it -- failing one, to the clearest place tried
                float apart = 2f * RockHurtRadius + MarkRoom, gap = NearestMark(target);
                for (int k = 1; k <= 14 && gap < apart; k++)
                {
                    float f = far + (k % 2 == 1 ? 1.5f : -1.5f) * ((k + 1) / 2);
                    if (f < RockWideFrom || f > MathF.Max(RockWideFrom, RockWideTo)) continue;
                    Vector3 other = WideSpot(mid, dir, f);
                    float g = NearestMark(other);
                    if (g > gap) { target = other; gap = g; }
                }
                target.Y = GroundUnder(target, MathF.Max(_spreadAt.Y, _floorY + LedgeAtMost));
            }
            float seconds = (RockLobSeconds + RockSecondsPerMetre * MathF.Max(0f, Flat(target - _spreadAt).Length() - RockSpreadRadius)) / Haste;
            // 369: ONE WEIGHT for all of them, that of the ones round Mario (RockLobHeight in RockLobSeconds): a rock longer in the
            // air goes higher, as a longer throw does -- half as high again at the most (the cave's trunks and roof)
            float ofNear = seconds * Haste / MathF.Max(0.3f, RockLobSeconds);
            rock.Lob(from, target, seconds, MathF.Min(1.5f * RockLobHeight, RockLobHeight * ofNear * ofNear));
            LastRockTarget = target;
        }
        else
        {
            float speed = RockRollSpeed * Haste;
            Vector3 lead = Flat(_mario.Velocity) * (Flat(m - from).Length() / speed * AimedRockLead);
            Vector3 aim = new Vector3(m.X + lead.X, _floorY, m.Z + lead.Z);
            Vector3 dir = Flat(aim - from);
            dir = dir.LengthSquared() > 0.04f ? dir.Normalized() : Fwd;
            rock.Bounces = RockBounces;                                   // (376: off the ledge it comes back -- led right, over him)
            rock.Roll(from, dir, speed);
            LastRockTarget = aim;
        }
        RocksThrown++; _rocksOfDive++; _rockTargets.Add(LastRockTarget);
        if (wide) RocksWide++;
        // (366: the flips' rocks come out together in the burst of his going in -- one sound for them all; the one has its own)
        // (371: the huge one heaves the sand up as his own landing does, and sounds deeper)
        if (!_diveFlip && BigRockNow) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, from, 2.2f, 170, false); Shake(ShakeLand); RumblePad(2); PlaySe(RockSe, 0f, 0.7f); }
        else if (!_diveFlip) { if (SandFx) SmsCaveSandFx.Sandy(FxParent, from, 1.3f, 90, false); Shake(ShakeTumble); RumblePad(1); PlaySe(RockSe); }
        else if (_rocksOfDive == 1) PlaySe(RockSe, -2f, 1.05f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: OUT OF THE SAND comes rock {RocksThrown} ({(!_diveFlip ? "the one, rolling" : wide ? "one of those that go everywhere" : _rocksOfDive == 1 ? "the one on Mario" : "one of the ring round him")}) from {from} at {LastRockTarget} (round {RoundNow})");
    }
    /// <summary>363: where one of the rocks that go everywhere comes down: <paramref name="far"/> metres from the spot Mario was on
    /// (<paramref name="mid"/>) along <paramref name="dir"/>. One the wall would stop is sent the other way; one the wall still
    /// brings in is slid round it, no nearer the middle mark than RockWideFrom.</summary>
    private Vector3 WideSpot(Vector3 mid, Vector3 dir, float far)
    {
        Vector3 want = mid + dir * far;
        if (Flat(want - ArenaCentre).Length() > CaveMostOut) want = mid - dir * far;
        Vector3 target = InCave(want);
        if (Flat(target - mid).Length() < RockWideFrom - 0.1f) target = OnWallAt(mid, RockWideFrom, want);
        return target;
    }
    /// <summary>371: how near <paramref name="p"/> the nearest mark of this dive's rocks so far is, level with the sand; and the room
    /// there is to be between the hurting edges of any two marks (metres).</summary>
    private float NearestMark(Vector3 p)
    {
        float least = float.MaxValue;
        foreach (Vector3 t in _rockTargets) least = MathF.Min(least, Flat(t - p).Length());
        return least;
    }
    private const float MarkRoom = 0.7f;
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
    /// line from Mario to it, its blocks side by side in the picture. 366: he comes down on its middle and leaps off it AT
    /// Mario (he no longer goes along it and off its end).</summary>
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
        float half = 0.5f * DiveBlockStep * (DiveBlocks - 1);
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
        Vector3 centre = from + way * far;
        _diveDir = new Vector3(way.Z, 0f, -way.X);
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
    /// knock-down's end, and a dive's -- either kind, 366 -- by NerveCaveDrop.)</summary>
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
    /// <summary>A wooden block comes up, the <paramref name="i"/>th of his row (the game's own wooden cube, DiveBlockSize to a side): it
    /// swells to its size with a few splinters and his leaves' swish. The level's child, not his: he puts it nowhere again.</summary>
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
    /// <summary>366: HE LEAPS OFF HIS ROW, AT MARIO. Every block of it bursts under his push. Where he will come down is settled here
    /// and marked on the sand from now on: on the way from the row to Mario, DiveLandShort short of where Mario stands now
    /// (AimedLandShort for the sailor dive), inside the room he flies in. The flips are ONE turning from the row to the sand: as
    /// long as he is in the air -- up, and down again under his own weight until his head meets the sand.</summary>
    private void LeapOff()
    {
        for (int i = 0; i < _blocks.Count; i++) BlockBurst(i);
        SetBckBlend(_diveFlip ? BckCaveTuck : BckCaveSailor, 0.1f);
        PlaySe(SpinSe, -2f, _diveFlip ? 1.25f : 0.85f);
        _leapFromH = HeightNow; _leapFrom = FloorSpot;
        Vector3 to = _mario != null && IsInstanceValid(_mario) ? Flat(_mario.GlobalPosition - FloorSpot) : Fwd * DiveBlockAway;
        float far = to.Length();
        Vector3 way = far > 0.2f ? to / far : Fwd;
        _landAt = InRoom(FloorSpot + way * MathF.Max(0f, far - (_diveFlip ? DiveLandShort : AimedLandShort)));
        float drop = MathF.Max(0.5f, _leapFromH + DiveLeapHeight - DiveHeadUnder);
        _flipAge = 0f; _flipSeconds = DiveLeapSeconds / Haste + MathF.Sqrt(2f * drop / MathF.Max(1f, DiveFallGravity * Haste * Haste));
        // (the sailor dive tips over until he points down the line he will come in on: straight down with nowhere to go along)
        _sailorPitch = 90f + Mathf.RadToDeg(MathF.Atan2(drop, MathF.Max(0.01f, (1f - DiveRiseShare) * Flat(_landAt - _leapFrom).Length())));
        DiveLandOffNow = -1f;
        DropShadow();
        _shadow = SmsCaveSandFx.Blot(FxParent, 0.3f);
        LandingPatch();
        // 371: the sailor dive's one rock is too big to jump: FLUDD says so the first time he leaves the row for it
        if (!_diveFlip && BigRockNow && ShowHints && BigRockHintsSaid == 0 && !string.IsNullOrEmpty(HintBigRock)) { BigRockHintsSaid++; _boxes.Enqueue(HintBigRock); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: LEAPS off his row at Mario ({(_diveFlip ? $"{DiveFlips} front flips and a half" : "the sailor dive")}, {_flipSeconds:F2} s to the sand) from {GlobalPosition}; he will come down at {_landAt}, {Flat(_landAt - _leapFrom).Length():F1} m on and {far - Flat(_landAt - _leapFrom).Length():F1} m short of Mario");
    }
    /// <summary>366: a tick of his way from the row to his patch, <paramref name="share"/> of it behind him now (0 on the row, 1 as his
    /// head meets the sand); he faces the way he goes, so that he turns over FORWARD.</summary>
    private void LeapAlong(float share)
    {
        _lin = Flat(_leapFrom.Lerp(_landAt, Mathf.Clamp(share, 0f, 1f)) - FloorSpot) * U;
        Vector3 way = Flat(_landAt - _leapFrom);
        if (way.LengthSquared() > 0.25f) Turn(YawOf(way), 6f);
    }
    /// <summary>366: the dark patch where he will come down, there from his leap on: its edge is how far round his head's meeting the
    /// sand it hurts (DiveLandRadius); darker the lower he is.</summary>
    private void LandingPatch()
    {
        if (!ShadowOn) return;
        float k = Mathf.Clamp(HeightNow / MathF.Max(1f, _leapFromH + DiveLeapHeight), 0f, 1f);
        _shadow.GlobalPosition = new Vector3(_landAt.X, _floorY + SmsCaveSandFx.BlotLift, _landAt.Z);
        _shadow.Scale = Vector3.One * (2f * DiveLandRadius / SmsCaveSandFx.BlotEdge * (1f - 0.1f * k));
        SmsCaveSandFx.BlotAlpha(_shadow, 0.97f - 0.25f * k);
    }
    /// <summary>366: HIS HEAD MEETS THE SAND (Jaysonn: "when he hits the groud the rocks come out not later"): the burst; a Mario under
    /// him is hurt and thrown clear; and THE ROCKS COME OUT of the sand there and then -- after the flips all of them at once,
    /// everywhere; after the sailor dive the one, rolling.</summary>
    private void DiveLanded()
    {
        DropShadow();
        SandBurst(_diveFlip ? 1.9f : 1.3f, _diveFlip ? 150 : 90); Shake(ShakeLand); RumblePad(2); PlaySe(PlungeSe);
        bool under = false;
        if (_mario != null && IsInstanceValid(_mario))
        {
            Vector3 m = _mario.GlobalPosition;
            float off = Flat(m - FloorSpot).Length();
            DiveLandOffNow = off;
            bool up = _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
            under = up && off <= DiveLandRadius && m.Y - _floorY < 3.5f;
            if (under)
            {
                Vector3 away = off > 0.2f ? Flat(m - FloorSpot).Normalized() : Fwd;
                _mario.TakeDamage(FloorSpot, DamageProfile);
                _mario.SmsThrowMario(away * 1.2f + Vector3.Up, BiteThrowSpeed, this);
                DiveLandHits++;
            }
        }
        RocksFromNow = FloorSpot;
        int rocks = !_diveFlip ? 1 : RoundNow >= 3 ? DiveRocksLast + DiveRocksWideLast : DiveRocks + DiveRocksWide;
        for (int i = 0; i < rocks; i++) ThrowRock();
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS HEAD MEETS THE SAND at {FloorSpot} ({Flat(FloorSpot - _landAt).Length():F2} m from his patch), Mario {DiveLandOffNow:F1} m off{(under ? " -- under him: HIT" : "")}; {rocks} rock(s) come out of it");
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
            case SmsPeteyRock.Ending.Boss: RocksOnHim++; break;           // (376: it came back onto his head where he lay dazed)
            default: RocksSpent++; break;
        }
        if (hurt) RocksHurt++;
        // (371: the huge one breaks with his own landing's thud and shake, whatever it breaks on)
        if (kind == SmsPeteyRock.Kind.Roll && BigRockNow) { PlaySe(RockBreakSe, -1f, 0.8f); Shake(ShakeLand); RumblePad(2); }
        else if (how != SmsPeteyRock.Ending.Spent || kind == SmsPeteyRock.Kind.Roll) PlaySe(RockBreakSe, -7f, 1.5f);
        if (how == SmsPeteyRock.Ending.Ground) { Shake(ShakeTumble); RumblePad(0); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: a rock ({kind}) ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}");
    }

    // ------------------------------------------------------------------------------------------------------------------ 376: the rock that works for you
    /// <summary>A rolled rock of his has BOUNCED (the rock calls this): its middle was at <paramref name="mid"/> as it met the face at
    /// <paramref name="touch"/>. Its thud -- the huge one's with his own landing's shake --, and FLUDD's line the first time.</summary>
    public void RockBounced(Vector3 mid, Vector3 touch, float radius)
    {
        RocksBounced++; LastRockBounceSpot = mid;
        bool big = SmsPeteyRock.ClearShare * radius > HeldJumpClears;
        PlaySe(RockBreakSe, big ? -3f : -8f, big ? 0.6f : 1.2f); Shake(big ? ShakeLand : ShakeTumble); RumblePad(big ? 2 : 0);
        if (ShowHints && RockBackHits && RockBackHintsSaid == 0 && !string.IsNullOrEmpty(HintRockBack)) { RockBackHintsSaid++; _boxes.Enqueue(HintRockBack); }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS ROCK BOUNCES off the face at {touch} (its middle at {mid}, {Flat(mid - FloorSpot).Length():F1} m from him) and rolls on");
    }
    /// <summary>What a rolled rock rolls over (the rock calls this each physics frame, with its middle <paramref name="centre"/>, how
    /// far to each side it catches at the sand -- <paramref name="reach"/>, its CatchHalf once it is up -- and how high
    /// its top is over the sand): the goop's Goobles that are out and his own piranhas that are up are FLATTENED -- each gone at
    /// once in a puff of goop and none left behind: a Gooble as the game clears a room of them, a piranha with its spot
    /// cleaned by the game's own stamp for a plant that is hit (as after its ducking).</summary>
    public void RockRollsOver(Vector3 centre, float reach, float top)
    {
        if (!RockFlattens || _dead) return;
        foreach (SmsSmallEnemy e in _fry)
        {
            if (e == null || !IsInstanceValid(e) || e.IsDead) continue;
            Vector3 p = e.GlobalPosition;
            if (Flat(p - centre).Length() > reach || p.Y - _floorY >= 0.5f * SmsPeteyRock.ClearShare * top) continue;   // (under it as Mario would be)
            // (GONE AT ONCE, and no goop left: the way the game clears a room of them, not its kill. A Gooble the kill has taken
            // is up to three seconds dying, not dead until then -- driven, two that lay under the rock for a dozen frames were
            // flattened 49 times -- and as it dies it bursts into a patch of goop six metres wide: driven, that lay on the spot
            // of the plant the same rock had just cleaned. A rock that left goop where it rolled would not be working for you)
            if (SandFx) SmsCaveSandFx.Burst(FxParent, p + Vector3.Up * 0.4f, 0.6f, 30, _goopDark, _goopPale, false, 2.2f);
            e.SmsKillByDemo(); GooblesFlattened++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS ROCK FLATTENS {e.Name} at {p} ({Flat(p - centre).Length():F1} m from its middle; it catches {reach:F1} m)");
        }
        for (int i = _piranhas.Count - 1; i >= 0; i--)
        {
            SmsStayPakkun p = _piranhas[i];
            if (p == null || !IsInstanceValid(p) || p.Hidden) continue;
            Vector3 at = p.GlobalPosition;
            if (Flat(at - centre).Length() > reach) continue;
            // (its spot is cleaned as the game cleans it under a plant that is hit -- the same stamp, here and not by making it
            // duck: a plant that is still rising out of its goop does not duck, and one flattened then left its goop behind. Driven)
            SmsPollutionMap.Clean(at, 32f * SmsStayPakkun.Prm.PolluteRange);
            if (SandFx) SmsCaveSandFx.Burst(FxParent, at + Vector3.Up * 0.8f, 0.8f, 40, _goopDark, _goopPale, false, 2.2f);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS ROCK FLATTENS {p.Name} at {at} ({Flat(at - centre).Length():F1} m from its middle; it catches {reach:F1} m)");
            // (its body is in the cave until this frame is over, and it is no longer one of his piranhas: driven, the rock's own ray
            // met it in the same frame and the rock BOUNCED OFF THE PLANT IT HAD JUST FLATTENED, back onto him. It meets nothing
            // from now on, and the rock's rays are told of it besides)
            p.CollisionLayer = 0; p.CollisionMask = 0;
            _flatRids.Add(p.GetRid()); _flatFrame = Engine.GetPhysicsFrames();
            p.QueueFree();
            _piranhas.RemoveAt(i); _piranhaIdle.RemoveAt(i);
            PiranhasCleared++; PiranhasFlattened++;
        }
    }
    /// <summary>A rolled rock that has bounced, its middle at <paramref name="centre"/> on its way (the rock calls this each physics
    /// frame): has it met HIS HEAD where it sticks out of the sand -- the ball Mario stands on, against the rock's own? 0 = no
    /// (he is up, or under, or on his back: nothing of him is in its way). 1 = it breaks on his head and that is all: he is
    /// awake, or RockBackHits is off. 2 = IT IS A HIT: he lay dazed, and it takes a hit point as a pound on his head does --
    /// felt as one (PoundFelt), squashed, and down he goes; the rock breaks on him.</summary>
    public int RockMeetsHim(Vector3 centre, float radius)
    {
        float reach = RockHeadReach(radius);
        if (_dead || reach <= 0f || Flat(centre - _headBlock.GlobalPosition).Length() > reach) return 0;
        if (!RockBackHits || _hp <= 0 || _cur != NerveCaveDazed)
        {
            RocksBrokenOnHim++;
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS ROCK BREAKS ON HIS HEAD at {centre} and that is all ({(RockBackHits ? "he is not dazed" : "RockBackHits is off")})");
            return 1;
        }
        int round = RoundNow;
        Vector3 cap = CapSpot;
        _hp = Math.Max(0, _hp - 1); _missedBurials = 0;
        _stack.Clear(); SetNext(NerveCaveSquash);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS OWN ROCK COMES BACK ONTO HIS HEAD at {centre} ({Flat(centre - cap).Length():F1} m from his cap; it meets it within {reach:F1} m) -- A HIT: hp {_hp}");
        PoundFelt(new Vector3(cap.X, _floorY + CapTop, cap.Z), round, "head, by his own rock");
        return 2;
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
        SaySludge();                                                  // (368: a seed's goop is goop of his as well)
        if (PlantPiranha(at) && DebugPrint) GD.Print($"[SMS petey cave] {Name}: a seed goes into the sand at {at}: piranha {PiranhasPlanted} is planted ({_piranhas.Count} in the cave)");
    }
    /// <summary>One of the game's fixed piranhas planted under the sand at <paramref name="at"/>, where goop of his has just been
    /// left (a seed's, or -- 368 -- a goop ball's): it comes up out of that goop when Mario is near. False when there are
    /// MaxPiranhas in the cave already, or he is at his end, or there is no piranha to plant.</summary>
    private bool PlantPiranha(Vector3 at)
    {
        if (_piranhas.Count >= MaxPiranhas || _dead || _hp <= 0) return false;
        PackedScene scene = PiranhaScene ?? (ResourceLoader.Exists(DefaultPiranha) ? GD.Load<PackedScene>(DefaultPiranha) : null);
        if (scene == null || scene.Instantiate() is not SmsStayPakkun piranha)
        {
            GD.PushWarning($"[SMS petey cave] {Name}: no piranha to plant (PiranhaScene is empty and {DefaultPiranha} is missing or is not a SmsStayPakkun)");
            return false;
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
        PiranhasPlanted++; LastPiranhaSpot = piranha.GlobalPosition;
        return true;
    }
    /// <summary>368: whether a goop ball's puddle at <paramref name="at"/> is a place for a piranha -- clear of Mario (it comes up
    /// solid), of his other piranhas and of where Petey himself is over the sand, and with room for its body among the cave's
    /// stones (a ball can come down on the sand right beside one).</summary>
    private bool BallPiranhaFits(Vector3 at)
    {
        if (_mario != null && IsInstanceValid(_mario) && Flat(at - _mario.GlobalPosition).Length() < BallPiranhaClear) return false;
        if (Flat(at - FloorSpot).Length() <= 6.5f) return false;
        foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p) && Flat(at - p.GlobalPosition).Length() < BallPiranhaApart) return false;
        var q = new PhysicsShapeQueryParameters3D { Shape = _piranhaRoom ??= new CylinderShape3D { Radius = 1.0f, Height = 2.0f },
            Transform = new Transform3D(Basis.Identity, new Vector3(at.X, _floorY + 1.3f, at.Z)), CollisionMask = 1, Exclude = NotTheMap() };
        return GetWorld3D().DirectSpaceState.IntersectShape(q, 1).Count == 0;
    }

    // ------------------------------------------------------------------------------------------------------------------ 368: the goop's small fry
    /// <summary>The level's goop spawners (the group sms_namekuri_manager: PeteyCave.tscn's GoopEnemies) and the Goobles of their
    /// pools, found once -- a spawner fills its pool a frame after it is ready. His body and a Gooble's pass through one another
    /// (one under him as he came down would have held him up, as his own piranhas did: 352), and the bodies' ids are kept for
    /// his rays and his projectiles' (SkipSmallFry). A level with no spawner: looked for for two seconds, then left alone.</summary>
    private void SmallFryTick()
    {
        if (_fryFound || _fryLooked > 120) return;
        _fryLooked++;
        var found = GetTree().GetNodesInGroup("sms_namekuri_manager");
        if (found.Count == 0) return;
        foreach (Node n in found) if (n is SmsPollutionSpawner w && w.EnemyScene != null && w.PoolCount == 0) return;   // (a pool not filled yet)
        foreach (Node n in found)
        {
            if (n is not SmsPollutionSpawner s) continue;
            _spawners.Add(s);
            foreach (SmsSmallEnemy e in s.Bodies)
            {
                if (e == null || !IsInstanceValid(e)) continue;
                _fry.Add(e); _fryRids.Add(e.GetRid());
                AddCollisionExceptionWith(e); e.AddCollisionExceptionWith(this);
            }
        }
        _fryFound = true;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: the goop's small fry: {_spawners.Count} spawner(s), {_fry.Count} Goobles in their pools (his body and theirs pass through one another)");
    }
    /// <summary>What a ray of his, or of a ball, a rock or a seed of his, is not to stop at besides the map's own exceptions: the
    /// Goobles' bodies -- and, for his balls and rocks (<paramref name="piranhas"/>), his piranhas' too (one of his plants is
    /// no shield from them; a seed still bursts on one, as it did).</summary>
    public void SkipSmallFry(Godot.Collections.Array<Rid> skip, bool piranhas)
    {
        foreach (Rid r in _fryRids) skip.Add(r);
        if (!piranhas) return;
        foreach (SmsStayPakkun p in _piranhas) if (p != null && IsInstanceValid(p)) skip.Add(p.GetRid());
        // (376: and the plants a rock has flattened in the last frames, whose bodies are not gone from the cave yet)
        if (_flatRids.Count > 0 && Engine.GetPhysicsFrames() > _flatFrame + 3) _flatRids.Clear();
        foreach (Rid r in _flatRids) skip.Add(r);
    }
    /// <summary>His last hit point gone: the goop's spawners are switched off and their Goobles go with him. (The game's PreDie
    /// kills the room's Goobles; here the goop that would breed more still lies on the sand, so the spawners stop as well.)</summary>
    private void StopSmallFry()
    {
        foreach (Node n in GetTree().GetNodesInGroup("sms_namekuri_manager"))
            if (n is SmsPollutionSpawner s) { s.Enabled = false; s.KillChildren(); }
        if (DebugPrint && !SmallFryStopped) GD.Print($"[SMS petey cave] {Name}: the goop's spawners are switched off and their Goobles go with him");
        SmallFryStopped = true;
    }
    /// <summary>The game's own line about his goop (the base's HintSludge: "Be careful of that sludge! Spray it!"), on FLUDD's
    /// balloon the first time goop of his lies on the sand: once a fight. From 368 the goop is worth a word -- Goobles and
    /// piranhas come up out of it.</summary>
    private void SaySludge()
    {
        if (!ShowHints || string.IsNullOrEmpty(HintSludge) || SludgeHintsSaid > 0) return;
        SludgeHintsSaid++; _boxes.Enqueue(HintSludge);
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
        foreach (Rid r in _fryRids) skip.Add(r);                 // (368: a Gooble in his way is not a wall to crash on)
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
            _crashNormal = (Vector3)hit["normal"];               // (385: the face he struck, for the bonk's puff to lie against)
            return true;
        }
        return false;
    }
    private Vector3 _crashNormal;
    /// <summary>His spin has met something upright: it is over, and the crash takes him (NerveCaveCrash, then the game's tumble).</summary>
    private void SpinCrash()
    {
        SpinEnd();
        SpinCrashes++; LastCrashSpot = _crashAt; _missedSpins = 0;
        _crashDownSeconds = SpinDownSeconds; _crashChips = true;
        _bonkDue = SpinBonk;                                     // (385: only his spin's crash; a cage that gives way and his hanging head are not)
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS SPIN MEETS STONE at {_crashAt} ({Flat(_crashAt - ArenaCentre).Length():F1} m from the cave's middle): he goes over onto his back");
        PushAfterCurrent(NerveCaveCrash);
    }
    // ------------------------------------------------------------------------------------------------------------------ 385: the bonk
    private const string BonkStarsPath = "res://assets/Sms/Fx/BonkStars.tscn", BonkPuffPath = "res://assets/Sms/Fx/EnemyWallHit.tscn";
    private SmsBonkStars _bonkStars;
    private PackedScene _bonkPuff;
    private bool _bonkLooked, _bonkDue, _dizzy;
    private int _dizzyT;
    /// <summary>For the drives: his spin's bonks; the freezes and the camera's kicks that were theirs (not the pounds'); the
    /// bursts of stars thrown off the stone, and the puffs; he sees stars now, and the bursts of them over his head so far.</summary>
    public int SpinBonks { get; private set; }
    public int SpinBonkFreezes => PoundFxUp ? _poundFx.Bonks : 0;
    public int SpinBonkKicks => PoundFxUp ? _poundFx.BonkKicks : 0;
    public int SpinBonkStarBursts { get; private set; }
    public int SpinBonkPuffs { get; private set; }
    public bool SpinDizzyNow => _dizzy;
    public int SpinDizzyBursts { get; private set; }
    public Vector3 SpinDizzySpotNow => DizzySpot();
    /// <summary>The game's two effects are found once: its bonk stars (a template that is copied for each burst) and its
    /// wall-hit puff. A scene that is not there is done without, and said.</summary>
    private void BonkLook()
    {
        if (_bonkLooked) return;
        _bonkLooked = true;
        PackedScene stars = SpinBonkStarsScene ?? (ResourceLoader.Exists(BonkStarsPath) ? GD.Load<PackedScene>(BonkStarsPath) : null);
        _bonkPuff = SpinBonkPuffScene ?? (ResourceLoader.Exists(BonkPuffPath) ? GD.Load<PackedScene>(BonkPuffPath) : null);
        if (stars?.Instantiate() is SmsBonkStars made) { made.Name = "PeteyBonkStars"; AddChild(made); _bonkStars = made; }
        else if (stars != null) GD.PushWarning($"[SMS petey cave] {Name}: SpinBonkStarsScene is not a BonkStars scene (its root is not an SmsBonkStars): no stars");
        if (_bonkStars == null || _bonkPuff == null) GD.PushWarning($"[SMS petey cave] {Name}: his spin's bonk is without its {(_bonkStars == null ? "stars" : "puff")} ({BonkStarsPath} / {BonkPuffPath})");
    }
    /// <summary>A burst of the game's bonk stars at <paramref name="at"/>, <paramref name="n"/> of them, SpinBonkScale times
    /// their size, going up and out as the game throws them. Their SIZE is the quad they are drawn on: the stars are loose in
    /// the world, so the emitter's own scale does not reach them (run d's pictures: at a scale of 3 they were Mario's stars
    /// still). Each burst is given a quad SpinBonkScale times the game's (its material the game's own, shared); how far they
    /// fly is the game's.</summary>
    private bool BonkStarsAt(Vector3 at, int n, float share = 1f)
    {
        BonkLook();
        if (_bonkStars == null || !IsInstanceValid(_bonkStars) || _bonkStars.Stars == null) return false;
        float scale = MathF.Max(0.1f, SpinBonkScale * share);
        Mesh quad = BonkStarQuad(scale);
        LastBonkStars = SmsUnboundBurst.Spawn(_bonkStars.Stars, FxParent, new Transform3D(Basis.FromScale(Vector3.One * scale), at),
            b => { b.Amount = Math.Max(1, n); if (quad != null) b.DrawPass1 = quad; });
        return LastBonkStars != null;
    }
    private readonly Dictionary<int, QuadMesh> _bonkStarQuads = new();
    /// <summary>The stars' quad at <paramref name="scale"/> times the game's (made once for a scale; null = the game's own
    /// quad is not a quad, and the stars stay as they are).</summary>
    private Mesh BonkStarQuad(float scale)
    {
        if (_bonkStars?.Stars?.DrawPass1 is not QuadMesh own) return null;
        int key = Mathf.RoundToInt(scale * 100f);
        if (_bonkStarQuads.TryGetValue(key, out QuadMesh made) && made != null) return made;
        made = (QuadMesh)own.Duplicate();
        made.Size = own.Size * scale;
        _bonkStarQuads[key] = made;
        return made;
    }
    /// <summary>For the drives: the last burst of stars (over his head), the handful off the stone he struck, and the last
    /// wall-hit puff (each frees itself when it is spent).</summary>
    public GpuParticles3D LastBonkStars { get; private set; }
    public GpuParticles3D LastBonkStoneStars { get; private set; }
    public Node3D LastBonkPuff { get; private set; }
    /// <summary>HIS SPIN HAS MET STONE at <paramref name="at"/>: the freeze with its burst, his shudder and the camera's kick;
    /// the game's wall-hit puff there; its stars up from over his head; and from now until he is up again he sees stars.</summary>
    private void BonkAt(Vector3 at)
    {
        BonkLook();
        SpinBonks++;
        // (a little out from the stone toward him and up off the sand: on the face he struck the burst would be half in it)
        Vector3 spot = at - _spinDir * 0.8f + Vector3.Up * 2.2f;
        if (PoundFxUp) _poundFx.Begin(spot, SpinBonkFreezeSeconds, SpinBonkBurstSize, 0f, PoundShudder, PoundKick, true);
        if (_bonkPuff?.Instantiate() is Node3D puff)
        {
            // (the game's frame for it, as its Stus have it: Z out of the face he struck -- failing that, back the way he came --
            // and Y up, so that the ring of puffs lies against the stone and not across it)
            Vector3 n = Flat(_crashNormal);
            if (n.LengthSquared() < 0.25f) n = -Flat(_spinDir);
            Basis frame = n.LengthSquared() > 1e-4f ? Basis.LookingAt(-n.Normalized(), Vector3.Up) : Basis.Identity;
            puff.Name = "PeteyBonkPuff"; puff.Transform = new Transform3D(frame * Basis.FromScale(Vector3.One * SpinBonkScale), spot);
            // (only its puffs: the effect's other half is the SPLAT a goop enemy leaves on the wall it dies against, in the
            // stage's goop colours -- he is neither goop nor dead. Run d's pictures had it 13 m across, pink, in the air)
            if (puff.GetNodeOrNull<Node>("Splat") is Node splat) { puff.RemoveChild(splat); splat.Free(); }
            FxParent.AddChild(puff);
            LastBonkPuff = puff;
            SpinBonkPuffs++;
        }
        // (a handful off the stone itself first, half as many and half the size: a Mario who stands on the ledge where he
        // strikes -- FLUDD's own advice -- has Petey's body filling his picture, and what goes up from over his head is over
        // its top. These go off before that Mario's feet)
        if (BonkStarsAt(spot, Math.Max(3, SpinBonkStars / 2), 0.5f)) LastBonkStoneStars = LastBonkStars;
        // (the stars are HIS, as Mario's are Mario's: they go up from over his head, where all the cave sees them. At the stone
        // he struck they were behind him for everyone but the wall -- run e's pictures had two of the fourteen in sight. Over
        // his MIDDLE at his head's height: his mouth is wherever the spin's last turn left it, 5 m to one side in run f)
        if (BonkStarsAt(new Vector3(FloorSpot.X, DizzySpot().Y, FloorSpot.Z), SpinBonkStars)) SpinBonkStarBursts++;
        _dizzy = SpinDizzySeconds > 0f; _dizzyT = 0;
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: BONK (385) at {at}: the game stops {SpinBonkFreezeSeconds:F2} s, the wall-hit puff {(_bonkPuff != null ? "goes off" : "is missing")}, {SpinBonkStars} star(s) up from over his head{(_dizzy ? $"; he sees stars every {SpinDizzySeconds:F2} s until he is up" : "")}");
    }
    /// <summary>Over his head, wherever his head is (on his back it lies on the sand): where the stars he sees go up from.</summary>
    private Vector3 DizzySpot() => MouthSpot() + Vector3.Up * 2.4f;
    /// <summary>Each tick: while he reels from his spin's crash and lies on his back he sees stars -- a few go up from over his
    /// head every SpinDizzySeconds -- and not a tick longer: pounded, getting up, or anything else, they stop.</summary>
    private void BonkTick()
    {
        if (!_dizzy) return;
        int at = NerveAt;
        if (at != NerveCaveCrash && at != NerveTumbleIn && at != NerveTumble) { _dizzy = false; return; }
        int every = Math.Max(1, (int)(SpinDizzySeconds * SmsUnits.TicksPerSecond));
        if (++_dizzyT < every) return;
        _dizzyT = 0;
        if (BonkStarsAt(DizzySpot(), Math.Max(3, SpinBonkStars / 3))) SpinDizzyBursts++;
    }

    // ------------------------------------------------------------------------------------------------------------------ 386: the stone heads
    private readonly List<SmsPeteyStoneHead> _stoneHeads = new();
    private bool _stoneLooked;
    private int _stonePhase, _stoneT, _stoneWoken;
    private bool _stoneByRoar;
    /// <summary>For the drives: the cave's stone heads he has found; the times he has gone to wake them; the times all were
    /// shut, and the times their time ran out; FLUDD's line said; the balls they have spat and the heads shut so far; the
    /// phase of it he is in (0 to the middle, 1 his roar, 2 they spit; -1 not at it), how many are awake, how long they have
    /// left, and a head by its number.</summary>
    public int StoneHeadsCount => _stoneHeads.Count;
    public int StoneHeadPieces { get; private set; }
    public int StoneHeadsAllShut { get; private set; }
    public int StoneHeadsTimedOut { get; private set; }
    public int StoneHintsSaid { get; private set; }
    public int StoneBalls { get; private set; }
    public int StoneHeadsShutEver { get; private set; }
    public int StoneHeadsPhaseNow => NerveAt == NerveCaveStoneHeads ? _stonePhase : -1;
    public int StoneHeadsAwakeNow { get { int n = 0; foreach (SmsPeteyStoneHead h in _stoneHeads) if (h != null && IsInstanceValid(h) && h.Awake) n++; return n; } }
    public float StoneHeadsLeftSeconds => NerveAt == NerveCaveStoneHeads && _stonePhase == 2 ? MathF.Max(0f, StoneHeadsSeconds - _stoneT / (float)SmsUnits.TicksPerSecond) : -1f;
    public SmsPeteyStoneHead StoneHeadOf(int i) => i >= 0 && i < _stoneHeads.Count && _stoneHeads[i] != null && IsInstanceValid(_stoneHeads[i]) ? _stoneHeads[i] : null;
    /// <summary>The cave's stone heads are found once -- each is the arena's node that carries a head's upper jaw (the group
    /// sms_cave_head_jaw: tools/cave/gen_petey_cave.gd), taken in the order of their names -- and a SmsPeteyStoneHead is made
    /// for each, in the goop's own colours. True when there is one at least: a level without them has no such attack.</summary>
    private bool EnsureStoneHeads()
    {
        if (!_stoneLooked)
        {
            _stoneLooked = true;
            var jaws = new List<Node3D>();
            foreach (Node n in GetTree().GetNodesInGroup("sms_cave_head_jaw")) if (n is Node3D j) jaws.Add(j);
            jaws.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            FindGoop();
            foreach (Node3D j in jaws)
            {
                var head = new SmsPeteyStoneHead { Name = "PeteyStoneHead" + _stoneHeads.Count, Boss = this, Jaw = j, Index = _stoneHeads.Count,
                    Axis = j.HasMeta("jaw_axis") ? j.GetMeta("jaw_axis").AsVector3().Normalized() : Vector3.Right,
                    Front = j.HasMeta("jaw_front") ? j.GetMeta("jaw_front").AsVector3().Normalized() : Vector3.Back,
                    Radius = j.HasMeta("jaw_radius") ? (float)j.GetMeta("jaw_radius").AsDouble() : 3f,
                    Dark = _goopDark, Pale = _goopPale, Skin = _goopSkin };
                FxParent.AddChild(head);
                _stoneHeads.Add(head);
            }
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: the cave's stone heads: {_stoneHeads.Count} found (the group sms_cave_head_jaw){(_stoneHeads.Count == 0 ? ": he has none to wake, and that attack is left out" : "")}");
        }
        _stoneHeads.RemoveAll(h => h == null || !IsInstanceValid(h));
        return _stoneHeads.Count > 0;
    }
    /// <summary>His roar wakes them: <paramref name="t"/> seconds into it, each head that is due by then -- the first as his
    /// mouth is wide, the next 0.4 s after it, and so on. A head's first ball comes a second and a half after it wakes, and
    /// the three are a third of their pace apart: one ball every three seconds among them. FLUDD's line as the first wakes
    /// (once a fight). It is the round's own roar (NerveCaveRage, StoneHeadsDue), or the one he makes over the cave's middle
    /// when the heads are his only attack.</summary>
    private void StoneHeadsWake(float t)
    {
        while (_stoneWoken < _stoneHeads.Count && t >= CaveClipMarks.RoarOpenFrom + 0.4f * _stoneWoken)
        {
            if (_stoneWoken == 0 && ShowHints && !string.IsNullOrEmpty(HintStoneHeads) && StoneHintsSaid == 0) { StoneHintsSaid++; _boxes.Enqueue(HintStoneHeads); }
            WakeStoneHead(_stoneHeads[_stoneWoken], 1.5f + StoneSpitSeconds / Math.Max(1, _stoneHeads.Count) * _stoneWoken);
            _stoneWoken++;
        }
    }
    /// <summary>One head woken by his roar: its pace and the water that shuts it are the knobs' as they stand now. (Its pace
    /// is the knob's in any round: the round's haste is his own, and the heads are the last round's.)</summary>
    private void WakeStoneHead(SmsPeteyStoneHead head, float firstSpitIn)
    {
        if (head == null || !IsInstanceValid(head)) return;
        head.SpitSeconds = StoneSpitSeconds; head.ShutDrops = StoneShutDrops; head.BallRadius = StoneBallRadius;
        head.Wake(firstSpitIn);
        PlaySe(StoneWakeSe, -2f, 1.25f); Shake(ShakeGetUp); RumblePad(1);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STONE HEAD {head.Index} WAKES at {head.Middle} (its mouth {head.MouthSpot}; its first ball in {firstSpitIn:F1} s, then every {head.SpitSeconds:F1} s; {head.ShutDrops} drops shut it)");
    }
    /// <summary>Told by a head as it snaps its mouth open: its ball, for the place Mario stands on -- the goop ball of his
    /// volleys at the heads' own size, StoneBallSeconds in the air from wherever the head is.</summary>
    public void StoneHeadSpits(SmsPeteyStoneHead head)
    {
        if (_dead || head == null || _mario == null || !IsInstanceValid(_mario)) return;
        Vector3 target = OnFloor(_mario.GlobalPosition);
        // (from where the bubble stood at its lips, and of the bubble's size: the bubble is the ball)
        SmsPeteyGoopBall ball = StormBall(head.SpitSpot, target, StoneBallSeconds, StoneBallRadius, StoneHurtRadius, StonePuddleUnits, false, false, 1f);
        if (ball != null) ball.Name = "HeadBall";
        StoneBalls++;
        PlaySe(StoneSpitSe, -1f, 0.85f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STONE HEAD {head.Index} SPITS ball {StoneBalls} from {head.SpitSpot} at {target} ({Flat(target - head.SpitSpot).Length():F1} m, {StoneBallSeconds:F1} s)");
    }
    /// <summary>Told by a head as the water shuts it.</summary>
    public void StoneHeadShut(SmsPeteyStoneHead head)
    {
        StoneHeadsShutEver++;
        PlaySe(StoneShutSe, 0f, 1.3f); Shake(ShakeGetUp); RumblePad(1);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STONE HEAD {head?.Index} IS SHUT by the water ({head?.Drops} drops); {StoneHeadsAwakeNow} still awake");
    }
    private void StoneHeadsSleep() { foreach (SmsPeteyStoneHead h in _stoneHeads) if (h != null && IsInstanceValid(h)) h.Sleep(); }
    /// <summary>For the drives: his attacks as the fight had them at pass <paramref name="pass"/> -- each attack that joined it
    /// later is switched off by its own knob (its FromRound set to 4: never). A drive written for an earlier fight calls
    /// this once, with the pass it was written for, and is not touched again as attacks are added.</summary>
    public void AttacksAsOf(int pass)
    {
        if (pass < 382) StompsFromRound = 4;
        if (pass < 383) StormFromRound = 4;
        if (pass < 386) StoneHeadsFromRound = 4;
    }
    /// <summary>Each tick: no head is awake outside the round's roar that wakes them and his hanging over them (whatever took
    /// him out of it). The heads the water
    /// SHUT STAY SHUT while he drops and lies in the sand for it -- the last of them claps its jaws together as the others did,
    /// and the three of them are what he is down for -- and are the stone they were carved as once he is out of the sand.
    /// (A first build let all three sleep the moment the last was shut: that one never shut its mouth at all.)</summary>
    private void StoneHeadsTick()
    {
        if (_stoneHeads.Count == 0 || NerveAt == NerveCaveStoneHeads || NerveAt == NerveCaveRage) return;
        bool down = NerveAt == NerveCaveDrop || _buried;
        foreach (SmsPeteyStoneHead h in _stoneHeads)
            if (h != null && IsInstanceValid(h) && (h.Awake || (h.IsShut && !down))) h.Sleep();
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
    /// <summary>385: the hop's or the swing's clip just set is played at CageSwingPace of its speed (the nerve reads its
    /// beats off the clip's own time, so they keep step with it).</summary>
    private float SwingPace => Mathf.Clamp(CageSwingPace, 0.3f, 1.5f);
    private void SwingPaced() { if (_anim != null) _anim.SpeedScale *= SwingPace; }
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
    private void HangCages(int but, float follow = 0.1f)
    {
        for (int i = 0; i < _cages.Length; i++) if (i != but && _cageUp[i] && _cageMode[i] == CageMode.Hung && CageAt(i) is SmsPeteyCage c && c.Now == SmsPeteyCage.State.Held) CageHang(i, follow);
    }
    private void CageStand(float blend = 0.12f)
    {
        _cagePhase = 2; _cageT = 0; _cageNow = -1;
        SetBckBlend(BckCaveCageHold, blend); Hasten();
    }

    // ------------------------------------------------------------------------------------------------------------------ 381: his cages swung
    /// <summary>The cage his next swing is made with: those he has, turn about, his right one first.</summary>
    private int SwingCage() => _cageSteps.Count > 0 ? _cageSteps[_swingN % _cageSteps.Count] : 0;
    /// <summary>381, HE GOES AFTER MARIO: a hop over the sand to where his cage's ring goes through the place Mario stands on now
    /// -- CageReach from Mario on the line between them: toward him if he is farther off, back from him if he is nearer -- no
    /// farther out from the cave's middle than CageHopMostOut, no farther than CageHopMetres in one hop, and where there is
    /// room for him (nearer where he stands, a metre at a time, if a stone or a trunk is there). With less than CageHopLeast
    /// to go he hops where he stands (382): every swing begins with a hop.</summary>
    private void BeginHop()
    {
        int i = SwingCage();
        Vector3 here = FloorSpot, want = here;
        if (_mario != null && IsInstanceValid(_mario) && CageHopMetres > 0f)
        {
            Vector3 m = OnFloor(_mario.GlobalPosition), from = Flat(here - m), mid = OnFloor(ArenaCentre);
            want = m + (from.LengthSquared() > 0.04f ? from.Normalized() : -Fwd) * CageReach;
            // (HE KEEPS CLEAR OF THE LEDGE, where his cage has the whole of its ring to run in. Driven: let out to 24 m, the
            // ledge's face stopped his sweeps short -- one before it began -- and a Mario with his back to the ledge would have
            // had it stop every one short of him. So: a place CageReach from Mario that is no farther out than
            // CageHopMostOut. If the straight one is: one of the two places that are CageReach from Mario AND that far out
            // -- where the two rings cross -- the nearer to where he stands. And for a Mario right by the ledge, where
            // there is none: the place nearest him -- he is in the cage's band still, up to the ledge's face)
            float most = CageHopMostOut;
            if (Flat(want - mid).Length() > most)
            {
                Vector3 toM = Flat(m - mid);
                float far0 = toM.Length();
                Vector3 u = far0 > 0.05f ? toM / far0 : Fwd, across = new Vector3(u.Z, 0f, -u.X);
                float along = far0 > 0.05f ? (most * most - CageReach * CageReach + far0 * far0) / (2f * far0) : most, h2 = most * most - along * along;
                if (far0 > 0.05f && h2 >= 0f)
                {
                    float h = MathF.Sqrt(h2);
                    Vector3 p1 = mid + u * along + across * h, p2 = mid + u * along - across * h;
                    want = Flat(p1 - here).LengthSquared() <= Flat(p2 - here).LengthSquared() ? p1 : p2;
                }
                else want = mid + u * most;
            }
            Vector3 step = Flat(want - here);
            if (step.Length() > CageHopMetres) want = here + step.Normalized() * CageHopMetres;
            for (int k = 0; k < 12 && !RoomForHim(want); k++) want = want.MoveToward(here, 1f);
        }
        want = OnFloor(want);
        float far = Flat(want - here).Length();
        if (CageHopMetres <= 0f) { BeginSweep(i); return; }              // (the knob: he never hops)
        // (382: with nowhere to go he HOPS WHERE HE STANDS. The hop is the first half of every swing's tell. Driven, with his
        // hanging head up: a swing that began with no hop began its wind-up while Mario was in the air over the head, and
        // he came down with a quarter of a second to get out of the band -- a tenth of a metre short)
        if (far < CageHopLeast) { want = here; far = 0f; }
        _cagePhase = 8; _cageT = 0; _cageNow = -1;
        SolidBody(false); _solidPending = false;                 // (382: not solid in the air, nor where he lands until Mario is clear: see BeginStomp)
        _hopFrom = here; _hopTo = want; _hopHigh = 2.2f + 0.16f * far;
        SetBckBlend(BckCaveCageHop, 0.1f); Hasten(); SwingPaced();
        CageHops++;
        PlaySe(CageHaulSe, -3f, 1.3f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HOPS AFTER Mario with his cages: {far:F1} m, from {here} to {want} ({Flat(OnFloor(MarioSpotNow) - want).Length():F1} m from where Mario is; {_swingsLeft} swing(s) to come)");
    }
    /// <summary>A place on the sand has room for him to come down on: nothing of the map stands in a ball of his body's width there.</summary>
    private bool RoomForHim(Vector3 spot)
    {
        var q = new PhysicsShapeQueryParameters3D { Shape = _hopRoom ??= new SphereShape3D { Radius = SpinBodyRadius },
            Transform = new Transform3D(Basis.Identity, OnFloor(spot) + Vector3.Up * (SpinBodyRadius + 0.6f)), CollisionMask = 1, Exclude = NotTheMap() };
        return GetWorld3D().DirectSpaceState.IntersectShape(q, 1).Count == 0;
    }
    /// <summary>Where a cage is in its sweep, <paramref name="deg"/> round from the way he faced as it began: CageReach from where he
    /// stands, just over the sand; and how it lies there -- along its vine, its knot to him.</summary>
    private Vector3 SweepPoint(float deg) => _sweepSpot + BearingFrom(_sweepYaw, deg) * CageReach + Vector3.Up * (SmsPeteyCage.Radius + CageSkim);
    private Vector3 SweepUp(float deg) => (-BearingFrom(_sweepYaw, deg) + Vector3.Up * 0.12f).Normalized();
    /// <summary>A swing begins with his i-th cage: where he stands and the way he faces are fixed from here (the mark on the sand
    /// does not move), and how far round the cage can go before something upright stops it is found now, so that the mark ends
    /// there. FLUDD says what to do the first time.</summary>
    private void BeginSweep(int i)
    {
        float s = CageSide(i);
        _cageNow = i; _cagePhase = 9; _cageT = 0; _sweepHit = false; _sweepCut = false;
        _sweepYaw = _yaw; _sweepSpot = FloorSpot;
        _sweepFrom = s * CaveClipMarks.SweepFrom; _sweepTo = s * CaveClipMarks.SweepTo;
        _sweepStop = SweepStopsAt(out _cutAt);
        _sweepWas = _sweepFrom;
        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
        SetBckBlend(BckCaveCageSwing + i, 0.12f); Hasten(); SwingPaced();
        if (_sweepMark == null || !IsInstanceValid(_sweepMark)) _sweepMark = SmsCaveSandFx.SweepMark(FxParent);
        _markStrength = 0f;
        CageSweeps++;
        if (ShowHints && !string.IsNullOrEmpty(HintSwing) && SwingHintsSaid == 0) { SwingHintsSaid++; _boxes.Enqueue(HintSwing); }
        PlaySe(SpinSe, -2f, 0.9f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: WINDS UP A SWING with his {(i == 0 ? "right" : "left")} cage at {_sweepSpot}, from {_sweepFrom:F0} to {_sweepStop:F0} degrees round (of {_sweepTo:F0}); Mario {Flat(MarioSpotNow - _sweepSpot).Length():F1} m from him");
    }
    /// <summary>How far round the sweep's cage can go: to its end, or to where something upright -- the ledge's face, a trunk, a stone
    /// -- stands within its reach (a ray every three degrees, a little over a metre up, from near his feet out to the band's
    /// rim), less the cage's own width. <paramref name="at"/>: where that is.</summary>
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
    /// <summary>The sweep's mark on the sand: the slice the cage will run through, to where it will stop. And its fading, once the
    /// cage has gone by.</summary>
    private void SweepMarkShow()
    {
        SmsCaveSandFx.SweepMarkSet(_sweepMark, _sweepSpot, _sweepYaw, CageReach + CageBandHalf, CageInner, CageReach - CageBandHalf, _sweepFrom, _sweepStop, _markStrength);
    }
    private void SweepMarkFade()
    {
        if (_markStrength <= 0f) return;
        _markStrength = MathF.Max(0f, _markStrength - 6f / SmsUnits.TicksPerSecond);
        SweepMarkShow();
    }
    /// <summary>The sweep goes by Mario: between <paramref name="was"/> and <paramref name="now"/> (degrees round) it has passed where
    /// he stands. Nearer than the band it is the VINE, low over the sand: it trips him unless his feet are CageVineClear over it.
    /// In the band it is the CAGE: only CageClear clears that. Not if he stands on something over it (the ledge, a stone).
    /// Hurt, he is thrown the way it was going. Once a sweep.</summary>
    private void SweepHitsMario(float was, float now)
    {
        if (_sweepHit || _mario == null || !IsInstanceValid(_mario)) return;
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition, to = Flat(m - _sweepSpot);
        float far = to.Length(), up = m.Y - _floorY;
        if (far < CageInner || far > CageReach + CageBandHalf) return;
        bool cage = far >= CageReach - CageBandHalf;
        float wide = Mathf.RadToDeg((cage ? SmsPeteyCage.Radius + 0.4f : 0.6f) / far), at = AngleDiff(YawOf(to), _sweepYaw);
        if (at < MathF.Min(was, now) - wide || at > MathF.Max(was, now) + wide) return;
        if (up >= (cage ? CageClear : CageVineClear) || (up > 1.2f && _mario.IsOnFloor())) return;   // it goes under him
        Vector3 along = BearingFrom(_sweepYaw, now + 90f * MathF.Sign(_sweepTo - _sweepFrom));
        int hp = _mario.SmsHP;
        _mario.TakeDamage(m - along, DamageProfile);
        if (_mario.SmsHP >= hp) return;                                               // (he cannot be hurt just now -- a hit a moment ago: it goes by him)
        _sweepHit = true;
        if (cage) CageHits++; else CageVineHits++;
        _mario.SmsThrowMario(along + Vector3.Up * 0.7f, CageThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THE {(cage ? "CAGE" : "VINE")} CATCHES Mario {far:F1} m from him, his feet {up:F2} m over the sand (HP {_mario.SmsHP})");
    }
    /// <summary>The furrow a cage ploughs as it runs along the sand, on or off.</summary>
    private void CageTrail(int i, bool on)
    {
        if (i < 0 || i >= _cageTrail.Length) return;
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

    // ------------------------------------------------------------------------------------------------------------------ 382: his stomps
    /// <summary>A leap begins: he sinks into his stem (the hop's clip, run at the pace that keeps him StompAirSeconds in the air).</summary>
    private void BeginStomp()
    {
        _stompPhase = 1; _stompT = 0;
        // (his body is not solid while he leaps, nor where he lands until Mario is clear of it -- the slam's rule. Driven: solid, he
        // came down on a Mario who lay where the leap before had thrown him and pushed him out through the cave's floor)
        SolidBody(false); _solidPending = false;
        SetBckBlend(BckCaveCageHop, 0.1f);
        if (_anim != null) _anim.SpeedScale *= Haste * (CaveClipMarks.HopDown - CaveClipMarks.HopUp) / MathF.Max(0.2f, StompAirSeconds);
        PlaySe(CageHaulSe, -2f, 1.15f);
    }
    /// <summary>He springs: he will come down where Mario stands now -- no farther off than StompMetres, on the open sand, and
    /// where there is room for him. His shadow is laid there.</summary>
    private void StompAim()
    {
        Vector3 here = FloorSpot, want = _mario != null && IsInstanceValid(_mario) ? OnFloor(_mario.GlobalPosition) : here + Fwd * 8f;
        Vector3 step = Flat(want - here);
        if (step.Length() > StompMetres) want = here + step.Normalized() * StompMetres;
        Vector3 mid = OnFloor(ArenaCentre), out0 = Flat(want - mid);
        float most = CageOpenSand - SlamRadius - 0.5f;
        if (out0.Length() > most) want = mid + out0.Normalized() * most;
        for (int k = 0; k < 12 && !RoomForHim(want); k++) want = want.MoveToward(here, 1f);
        _hopFrom = here; _hopTo = OnFloor(want); _hopHigh = StompHeight;
        DropShadow();
        _shadow = SmsCaveSandFx.Blot(FxParent, 0.3f);
        StompShadow(0f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: LEAPS to STOMP at {_hopTo} ({Flat(_hopTo - here).Length():F1} m; leap {_stompN + 1} of {Stomps})");
    }
    /// <summary>His shadow where he will land: its edge is where his body will hurt; it grows and darkens as he comes.</summary>
    private void StompShadow(float k)
    {
        if (!ShadowOn) return;
        _shadow.GlobalPosition = new Vector3(_hopTo.X, _floorY + SmsCaveSandFx.BlotLift, _hopTo.Z);
        _shadow.Scale = Vector3.One * (2f * SlamRadius / SmsCaveSandFx.BlotEdge * (0.8f + 0.2f * k));
        SmsCaveSandFx.BlotAlpha(_shadow, 0.78f + 0.19f * k);
    }
    /// <summary>He is down: the burst, Mario under him hurt and thrown clear, the wave sets off (the slam's, shorter), and his goop
    /// is shaken out of him onto the sand.</summary>
    private void StompLanded()
    {
        DropShadow();
        SandBurst(1.8f, 140); Shake(ShakeLand); RumblePad(2); PlaySe(CageLandSe, 0f, 0.95f);
        StompLandings++;
        _solidPending = true;
        Vector3 m = _mario != null ? _mario.GlobalPosition : Vector3.Zero;
        float off = Flat(m - FloorSpot).Length();
        bool up = _mario != null && _mario.stateOfMario != Mario.MarioState.hurt && _mario.stateOfMario != Mario.MarioState.dead;
        bool under = up && off <= SlamRadius && m.Y - _floorY < 3.5f;
        if (under)
        {
            Vector3 away = off > 0.2f ? Flat(m - FloorSpot).Normalized() : Fwd;
            int hp = _mario.SmsHP;
            _mario.TakeDamage(FloorSpot, DamageProfile);
            if (_mario.SmsHP < hp) { _mario.SmsThrowMario(away * 1.2f + Vector3.Up, BiteThrowSpeed, this); StompHits++; }
        }
        _ringAt = FloorSpot; _ringTick0 = _tickCount; _ringSpeed = RingSpeed * Haste; _ringTo = StompWaveMetres; _ringOn = true; _ringDone = _mario == null || off < RingFromRadius - RingBand;
        if (SandFx) SmsCaveSandFx.Ring(FxParent, FloorSpot, RingFromRadius, StompWaveMetres, _ringSpeed);
        if (StompPuddleUnits > 0f)
        {
            SmsPollutionMap.Pollute(new Vector3(FloorSpot.X, _floorY + 0.05f, FloorSpot.Z), StompPuddleUnits);
            if (SandFx) SmsCaveSandFx.Burst(FxParent, FloorSpot + Vector3.Up * 0.5f, 1.3f, 70, _goopDark, _goopPale, false, 2.2f);
            StompPuddles++; SaySludge();
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: STOMPS down at {FloorSpot}, Mario {off:F1} m off{(under ? " -- under him: HIT" : "")}; the wave runs out to {StompWaveMetres:F0} m at {_ringSpeed:F1} m/s");
    }

    // ------------------------------------------------------------------------------------------------------------------ 383: his storm
    /// <summary>A point of the sand no farther out from the cave's middle than <paramref name="most"/>.</summary>
    private Vector3 OnSand(Vector3 p, float most)
    {
        Vector3 mid = OnFloor(ArenaCentre), o = Flat(p - mid);
        return o.Length() > most ? mid + o.Normalized() * most : OnFloor(p);
    }
    /// <summary>A ball of his storm: the goop ball of his volleys (SmsPeteyGoopBall: its own dark patch, its burst, its puddle),
    /// of the size asked for, thrown from <paramref name="from"/> to come down at <paramref name="target"/>. It cannot be
    /// sprayed back. <paramref name="listed"/>: one of the spiral's or a pack's (its patch is among StormMarksNow).</summary>
    private SmsPeteyGoopBall StormBall(Vector3 from, Vector3 target, float seconds, float radius, float hurt, float puddle, bool plants, bool listed, float startScale = 0.6f)
    {
        FindGoop();
        var ball = new SmsPeteyGoopBall { Name = "StormBall", Boss = this, Mario = _mario, FloorY = _floorY, Radius = radius, HurtRadius = hurt,
            PuddleUnits = puddle, Dark = _goopDark, Pale = _goopPale, Skin = _goopSkin, BackDrops = 0, Plants = plants, StartScale = startScale };
        FxParent.AddChild(ball);
        ball.Fire(from, target, seconds);
        BallsLaunched++; LastBallTarget = target;
        if (listed) { _stormBalls.Add(ball); StormBallsThrown++; }
        return ball;
    }
    /// <summary>1, THE SPIRAL begins. He spins (his leaf spin's clip and its look, up in the air); where its rings will lie is
    /// fixed now: the ring nearest Mario's distance from the cave's middle has one arm's ball on the place he stands on.</summary>
    private void BeginSpiral()
    {
        _stormPhase = 1; _stormT = 0; _stormStep = 0;
        SetBckBlend(BckCaveSpin, 0.2f); Hasten();
        if (_spinWhirl == null || !IsInstanceValid(_spinWhirl)) _spinWhirl = SmsCaveSandFx.SpinWhirl(this);
        Vector3 toM = _mario != null && IsInstanceValid(_mario) ? Flat(_mario.GlobalPosition - OnFloor(ArenaCentre)) : Fwd * 12f;
        float far = toM.Length(), span = MathF.Max(0.1f, StormToMetres - StormFromMetres);
        int steps = Math.Max(2, StormSteps), aim = Math.Clamp((int)MathF.Round((far - StormFromMetres) / span * (steps - 1)), 0, steps - 1);
        _stormYaw0 = (far > 0.5f ? YawOf(toM) : _yaw) - _stormCurl * StormTwistDeg * aim;
        Shake(ShakeGetUp); RumblePad(1); PlaySe(SpinTurnSe, -2f, 0.9f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM, 1: THE SPIRAL -- {StormArms} arm(s) of {steps} ball(s), ring {aim + 1} laid through Mario ({far:F1} m from the cave's middle)");
    }
    /// <summary>The spiral's <paramref name="k"/>-th ring: a ball for each arm, flung off him the way it will go.</summary>
    private void SpiralStep(int k)
    {
        int steps = Math.Max(2, StormSteps), arms = Math.Max(1, StormArms);
        float r = StormFromMetres + (StormToMetres - StormFromMetres) * k / (steps - 1);
        Vector3 mid = OnFloor(ArenaCentre);
        for (int a = 0; a < arms; a++)
        {
            Vector3 way = BearingFrom(_stormYaw0, _stormCurl * StormTwistDeg * k + 360f * a / arms);
            StormBall(GlobalPosition + Vector3.Up * StormFlingUp + way * StormFlingOut, mid + way * r, StormFallSeconds / Haste, StormBallRadius, StormHurtRadius, StormPuddleUnits, false, true);
        }
        PlaySe(SpinTurnSe, -6f, 1.3f);
    }
    /// <summary>2, THE PACKS begin: the volley's clip, from where its spit winds up, at the pace that makes a pack every
    /// StormPackSeconds.</summary>
    private void BeginPacks()
    {
        _stormPhase = 2; _stormT = 0; _stormPack = 0; _spat = false;
        SetBck(BckFlyPollut); Hasten();
        if (_anim != null) _anim.SpeedScale *= (SpitAgainFrom - SpitAgainTo) / 60f / MathF.Max(0.3f, StormPackSeconds);
        SeekBck(SpitAgainTo);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM, 2: THE PACKS -- {StormPacks} of three");
    }
    /// <summary>A pack leaves his mouth: three balls for a clover of three patches round the place Mario will be when they land
    /// if he runs on as he is running (where he stands, if he stands) -- on the sand, or on what he stands on. One of the
    /// three may raise a piranha. (Half-way ahead of his run, as it was first written, a Mario at a sprint was outside the
    /// clover as it appeared and through it before it landed: worked out on paper, before any drive.)</summary>
    private void StormPack()
    {
        bool there = _mario != null && IsInstanceValid(_mario);
        Vector3 m = there ? _mario.GlobalPosition : FloorSpot + Fwd * 10f, from = MouthSpot();
        // (lobbed: StormPackFallSeconds in the air from any distance. At the pace of his volleys -- 0.45 s and 0.02 s a metre --
        // a pack spat straight down was on the sand in half a second: in the fight, a Mario who stood under him as the storm
        // began was hit by all three packs, with 5.2 m to run to be clear of the clover)
        float seconds = StormPackFallSeconds / Haste;
        Vector3 lead = there ? Flat(_mario.Velocity) * seconds : Vector3.Zero;
        Vector3 c = InCave(new Vector3(m.X + lead.X, there && _mario.IsOnFloor() ? MathF.Max(m.Y, _floorY) : _floorY, m.Z + lead.Z));
        float turn = Rand() * 360f;
        for (int j = 0; j < 3; j++)
            StormBall(from, c + BearingFrom(turn, 120f * j) * StormPackSpread, seconds, StormBallRadius, StormHurtRadius, StormPuddleUnits, j == 0, true);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: SPITS PACK {_stormPack} of {StormPacks} round {c} ({lead.Length():F1} m ahead of Mario; {seconds:F2} s in the air)");
    }
    /// <summary>3, THE BIG ONE begins: his roar's clip, slowed so that its rearing back takes StormBigWindSeconds, and a great
    /// dark patch on the sand where Mario stands -- it comes after him until the ball leaves his mouth.</summary>
    private void BeginBig()
    {
        _stormPhase = 3; _stormT = 0; _stormBig = null; _stormBigDown = false;
        SetBckBlend(BckCaveRage, 0.15f);
        _stormWind = CaveClipMarks.RoarOpenFrom / MathF.Max(0.2f, StormBigWindSeconds / Haste);
        if (_anim != null) _anim.SpeedScale *= _stormWind;
        _stormBigAt = _mario != null && IsInstanceValid(_mario) ? OnSand(_mario.GlobalPosition, StormBigMostOut) : OnSand(FloorSpot + Fwd * 10f, StormBigMostOut);
        StormBlotOff();
        _stormBigBlot = SmsCaveSandFx.Blot(FxParent, 0.3f);
        StormBlotShow(0f);
        PlaySe(RageSe, 0f, 0.6f); Shake(ShakeGetUp); RumblePad(1);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM, 3: THE BIG ONE -- he rears back {StormBigWindSeconds / Haste:F2} s; its patch comes after Mario at {StormBigFollowSpeed * Haste:F1} m a second");
    }
    /// <summary>The big one's patch while he rears back: as wide as the ball's own will be as it leaves him (that one grows as the
    /// ball comes, to where it hurts), and darker the nearer he is to spitting.</summary>
    private void StormBlotShow(float k)
    {
        if (_stormBigBlot == null || !IsInstanceValid(_stormBigBlot)) return;
        _stormBigBlot.GlobalPosition = new Vector3(_stormBigAt.X, _floorY + SmsCaveSandFx.BlotLift, _stormBigAt.Z);
        _stormBigBlot.Scale = Vector3.One * (2f * StormBigHurtRadius / SmsCaveSandFx.BlotEdge * 0.55f);
        // (as dark as a thrown cage's patch, and as the ball's own that takes its place: at 0.45 to 0.72 it was seen as a soft
        // shade on the sand whose edge could not be placed -- SmsCaveSandFx.Blot: 0.7 is faint, 0.85 is a shadow)
        SmsCaveSandFx.BlotAlpha(_stormBigBlot, 0.72f + 0.23f * Mathf.Clamp(k, 0f, 1f));
    }
    private void StormBlotOff()
    {
        if (_stormBigBlot != null && IsInstanceValid(_stormBigBlot)) _stormBigBlot.QueueFree();
        _stormBigBlot = null;
    }
    /// <summary>The big one has ended (BallEnded): the cave shakes, sand and goop fly, and where it came down on the sand the
    /// slam's wave runs out from there.</summary>
    private void StormBigLanded(Vector3 at, SmsPeteyGoopBall.Ending how, bool hurt)
    {
        _stormBigDown = true; StormBigLandings++;
        if (hurt) StormBigHits++;
        Vector3 c = OnFloor(at);
        Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
        bool onSand = how == SmsPeteyGoopBall.Ending.Sand || (how == SmsPeteyGoopBall.Ending.Mario && at.Y - _floorY < 5f);
        if (onSand && SandFx)
        {
            SmsCaveSandFx.Sandy(FxParent, c, 2.4f, 200);
            SmsCaveSandFx.Burst(FxParent, c + Vector3.Up * 0.6f, 3f, 150, _goopDark, _goopPale, false, 2.6f);
        }
        if (onSand && StormBigWaveMetres > RingFromRadius)
        {
            float off = _mario != null && IsInstanceValid(_mario) ? Flat(_mario.GlobalPosition - c).Length() : 0f;
            _ringAt = c; _ringTick0 = _tickCount; _ringSpeed = RingSpeed * Haste; _ringTo = StormBigWaveMetres; _ringOn = true; _ringDone = _mario == null || off < RingFromRadius - RingBand;
            if (SandFx) SmsCaveSandFx.Ring(FxParent, c, RingFromRadius, StormBigWaveMetres, _ringSpeed);
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS STORM'S BIG ONE ends {how} at {at}{(hurt ? ", Mario is hurt" : "")}{(onSand && StormBigWaveMetres > RingFromRadius ? $"; its wave runs out to {StormBigWaveMetres:F0} m" : "")}");
    }
    /// <summary>The storm is over: he sinks.</summary>
    private void StormSink()
    {
        _stormPhase = 5; _stormT = 0;
        StormBlotOff();
        ChangeBck(BckHovering);
    }
    /// <summary>Each tick, whatever he is at: he is spent only in the hover that follows his storm; the big one's patch does not
    /// outlive his rearing back for it; and the storm's balls that have ended are forgotten.</summary>
    private void StormTick()
    {
        int at = NerveAt;
        if (_spent && at != NerveCaveHover && at != NerveCaveStorm) _spent = false;
        if (at != NerveCaveStorm || _stormPhase != 3) StormBlotOff();
        for (int i = _stormBalls.Count - 1; i >= 0; i--)
        {
            SmsPeteyGoopBall b = _stormBalls[i];
            if (b == null || !IsInstanceValid(b) || b.Ended) _stormBalls.RemoveAt(i);
        }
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
        foreach (Rid r in _fryRids) skip.Add(r);                 // (368: nor the goop's Goobles)
        return skip;
    }
    /// <summary>365, A THROW begins with his i-th cage: he swings it up over him, and the sand is marked where it will come down -- on
    /// Mario for the first he throws; for one thrown after it AHEAD OF MARIO'S RUN.</summary>
    private void BeginThrow(int i)
    {
        _cageNow = i; _cagePhase = 3;
        _cageMode[i] = CageMode.Lifted;
        _cageFrom[i] = _cageAt[i]; _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
        _throwLead = _cageStep > 1;
        _throwAt = ThrowTarget(i);
        SetBckBlend(BckCaveCageThrow + i, 0.12f); Hasten();
        if (_throwBlot == null || !IsInstanceValid(_throwBlot)) _throwBlot = SmsCaveSandFx.Blot(FxParent, 0.3f);
        ThrowBlotShow(0f); ThrowLaneShow(0f, true);
        CageThrows++;
        if (ShowHints && !string.IsNullOrEmpty(HintThrow) && ThrowHintsSaid == 0) { ThrowHintsSaid++; _boxes.Enqueue(HintThrow); }
        PlaySe(SpinSe, 0f, 0.8f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: LIFTS his {(i == 0 ? "right" : "left")} cage to THROW it ({(_throwLead ? "ahead of Mario's run" : "at Mario")})");
    }
    /// <summary>Where the cage in his leaf is aimed: where Mario stands -- or, thrown after another, where he will be when it lands if he
    /// runs on as he is running (his speed over the sand, for as long as the cage flies). On the sand, clear of the ledge; no nearer
    /// Petey than CageLandNearest; not on top of another cage that is out of his leaf; and where there is room for it (nearer him,
    /// a metre at a time, if a stone or a trunk stands there).</summary>
    private Vector3 ThrowTarget(int i)
    {
        bool there = _mario != null && IsInstanceValid(_mario);
        Vector3 m = there ? _mario.GlobalPosition : FloorSpot + Fwd * 8f;
        Vector3 lead = _throwLead && there ? Flat(_mario.Velocity) * (CageFlySeconds / Haste) : Vector3.Zero;
        _throwLeadM = lead.Length();
        Vector3 p = OnFloor(m + lead), to = Flat(p - FloorSpot);
        if (to.Length() < CageLandNearest) p = FloorSpot + (to.LengthSquared() > 0.01f ? to.Normalized() : Fwd) * CageLandNearest;
        Vector3 out0 = Flat(p - ArenaCentre);
        if (out0.Length() > CageLandMostOut) p = ArenaCentre + out0.Normalized() * CageLandMostOut;
        for (int j = 0; j < _cages.Length; j++)
        {
            // (after the cave's rim, not before: under a Mario on the ledge the rim brings the patch in, onto a cage that stands there)
            if (j == i || CageAt(j) is not SmsPeteyCage other || _cageMode[j] == CageMode.Hung) continue;
            Vector3 mid = _cageMode[j] == CageMode.Flying ? _throwTo[j] : OnFloor(other.Centre), off = Flat(p - mid);
            if (off.Length() >= CageApart) continue;
            Vector3 dir = off.LengthSquared() > 0.01f ? off.Normalized() : Fwd;
            p = mid + dir * CageApart;
            if (Flat(p - ArenaCentre).Length() > CageLandMostOut) p = mid - dir * CageApart;      // (not out toward the ledge: its other side)
        }
        p = OnFloor(p);
        for (int k = 0; k < 8 && !RoomForCage(p); k++) p = p.MoveToward(FloorSpot, 1f);
        return p;
    }
    /// <summary>A place on the sand has room for a cage to come down on: nothing of the map stands in a ball of its width there.</summary>
    private bool RoomForCage(Vector3 spot)
    {
        var q = new PhysicsShapeQueryParameters3D { Shape = _cageRoom ??= new SphereShape3D { Radius = SmsPeteyCage.Radius * 0.9f },
            Transform = new Transform3D(Basis.Identity, spot + Vector3.Up * (SmsPeteyCage.Radius + 0.5f)), CollisionMask = 1, Exclude = NotTheMap() };
        return GetWorld3D().DirectSpaceState.IntersectShape(q, 1).Count == 0;
    }
    private SphereShape3D _cageRoom;
    /// <summary>The dark patch where the thrown cage will come down: it grows and darkens as the cage comes (as a lobbed rock's does);
    /// its edge is where it hurts.</summary>
    private void ThrowBlotShow(float k)
    {
        if (_throwBlot == null || !IsInstanceValid(_throwBlot)) return;
        k = Mathf.Clamp(k, 0f, 1f);
        _throwBlot.GlobalPosition = _throwAt + Vector3.Up * SmsCaveSandFx.BlotLift;
        _throwBlot.Scale = Vector3.One * (2f * CageLandRadius / SmsCaveSandFx.BlotEdge * (0.55f + 0.45f * k));
        SmsCaveSandFx.BlotAlpha(_throwBlot, 0.72f + 0.23f * k);
    }
    /// <summary>365, THE LANE of a cage thrown ahead of Mario's run: a long dark patch on the sand from Mario to where the cage will
    /// come down. (That patch is often out of the picture -- he runs toward the camera, and it lies some ten metres ahead of him:
    /// the lane begins at his feet, and he sees it run out ahead of him.) While he lifts the cage it follows Mario
    /// (<paramref name="follow"/>); from the moment the cage leaves his leaf it lies still. None for a cage thrown at where
    /// Mario stands, or with less than 3 m between him and the patch.</summary>
    private void ThrowLaneShow(float k, bool follow)
    {
        if (follow) _laneFrom = _mario != null && IsInstanceValid(_mario) ? OnFloor(_mario.GlobalPosition) : _throwAt;
        Vector3 along = Flat(_throwAt - _laneFrom);
        float len = along.Length();
        bool on = _throwLead && len > 3f;
        if (on && (_throwLane == null || !IsInstanceValid(_throwLane))) _throwLane = SmsCaveSandFx.Blot(FxParent, 0f);
        if (_throwLane == null || !IsInstanceValid(_throwLane)) return;
        _throwLane.Visible = on;
        if (!on) return;
        Vector3 z = along / len, x = Vector3.Up.Cross(z);
        _throwLane.GlobalTransform = new Transform3D(new Basis(x * (2f * CageLaneHalf / SmsCaveSandFx.BlotEdge), Vector3.Up, z * (len / SmsCaveSandFx.BlotEdge)),
            _laneFrom + along * 0.5f + Vector3.Up * SmsCaveSandFx.BlotLift);
        SmsCaveSandFx.BlotAlpha(_throwLane, 0.72f + 0.23f * Mathf.Clamp(k, 0f, 1f));     // (as dark as the patch it leads to: at 0.68 it was all but lost on the sand)
    }
    /// <summary>The cage leaves his leaf: from here its patch is fixed, and it flies to it (ThrownCagesTick).</summary>
    private void ReleaseCage(int i)
    {
        _cageMode[i] = CageMode.Flying;
        _throwFrom[i] = _cageAt[i]; _throwTo[i] = _throwAt; _throwT[i] = 0f;
        _cageUpFrom[i] = CageAt(i)?.UpAxis ?? Vector3.Up;
        _rollHit[i] = false; _landedOn[i] = false; _ranDown[i] = false; _rollStopped[i] = false; _rolled[i] = 0f;
        PlaySe(CageSwingSe, 0f, 0.8f); Shake(ShakeGetUp); RumblePad(1);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: THROWS his {(i == 0 ? "right" : "left")} cage at {_throwAt} ({Flat(_throwAt - FloorSpot).Length():F1} m from him{(_throwLead ? $", {_throwLeadM:F1} m ahead of Mario" : "")}; {CageFlySeconds / Haste:F2} s in the air)");
    }
    /// <summary>A cage tumbling end over end along <paramref name="way"/>, turned <paramref name="angle"/> from upright: the way its top
    /// points; and how high its middle is over the sand as it lies that way (upright, half its height; on its side, its radius; most
    /// on a rim).</summary>
    private static Vector3 TumbledUp(Vector3 way, float angle) => (Vector3.Up * MathF.Cos(angle) + way * MathF.Sin(angle)).Normalized();
    private static float LyingHeight(float angle) => SmsPeteyCage.Height * 0.5f * MathF.Abs(MathF.Cos(angle)) + SmsPeteyCage.Radius * MathF.Abs(MathF.Sin(angle));
    /// <summary>365, his cages out of his leaf, each tick of the attack. FLYING: along an arc from over him to its patch, turning end
    /// over end. Down (CageCameDown), it TUMBLES on at where Mario is, slowing to a stop in CageTumbleMetres, its way bending after
    /// him, its middle as high over the sand as a cage lying that way stands, hopping at first; it takes him if it meets him
    /// (RollHitsMario) and stops at anything upright (RollStopsAt). Stopped, it rights itself where it is, sinks in, and is FAST in
    /// the sand (CageSticks). Its vine runs to his leaf all the while.</summary>
    private void ThrownCagesTick()
    {
        float dt = 1f / SmsUnits.TicksPerSecond;
        for (int i = 0; i < _cages.Length; i++)
        {
            if (CageAt(i) is not SmsPeteyCage c || c.Now == SmsPeteyCage.State.Broken) { _cageMode[i] = CageMode.Hung; continue; }
            switch (_cageMode[i])
            {
                case CageMode.Flying:
                {
                    _throwT[i] = MathF.Min(1f, _throwT[i] + dt * Haste / MathF.Max(0.1f, CageFlySeconds));
                    float u = _throwT[i];
                    Vector3 way = Flat(_throwTo[i] - _throwFrom[i]);
                    float far = way.Length();
                    way = far > 0.05f ? way / far : Fwd;
                    _rollAngle[i] = Mathf.Tau * CageFlyTurns * u;
                    Vector3 down = _throwTo[i] + Vector3.Up * LyingHeight(_rollAngle[i]);
                    Vector3 p = _throwFrom[i].Lerp(down, u);
                    p.Y = Mathf.Lerp(_throwFrom[i].Y, down.Y, u * u) + (1.5f + 0.08f * far) * 4f * u * (1f - u);
                    _cageAt[i] = p;
                    c.Carry(p, _cageUpFrom[i].Slerp(TumbledUp(way, _rollAngle[i]), MathF.Min(1f, 4f * u)));
                    c.VineFrom(LeafTip(i), 0.6f);
                    ThrowBlotShow(0.6f + 0.4f * u); ThrowLaneShow(0.6f + 0.4f * u, false);
                    if (u >= 1f) CageCameDown(i, way);
                    break;
                }
                case CageMode.Tumbling:
                {
                    // how fast it goes now (it slows evenly to a stop in CageTumbleMetres), and its way: bent after Mario
                    float left = 1f - _rolled[i] / MathF.Max(0.5f, CageTumbleMetres);
                    float v = _rollFrom[i] * MathF.Sqrt(MathF.Max(0f, left));
                    Vector3 way = _rollWay[i], at = OnFloor(_cageAt[i]);
                    if (_mario != null && IsInstanceValid(_mario) && CageTumbleTurnDegPerSecond > 0f)
                    {
                        Vector3 toM = Flat(_mario.GlobalPosition - at);
                        float most = CageTumbleTurnDegPerSecond * dt;
                        if (toM.LengthSquared() > 1f) way = BearingFrom(YawOf(way), Mathf.Clamp(AngleDiff(YawOf(toM), YawOf(way)), -most, most));
                    }
                    float step = v * dt;
                    if (v >= CageRollStop && !RollStopsAt(i, at, way, step))
                    {
                        float was = _rolled[i];
                        _rollWay[i] = way; _rolled[i] += step; _rollAngle[i] += step / CageRollRadius;
                        float hop = 0.9f * left * MathF.Abs(MathF.Sin(MathF.PI * _rolled[i] / 3.4f));
                        _cageAt[i] = at + way * step + Vector3.Up * (LyingHeight(_rollAngle[i]) + hop);
                        c.Carry(_cageAt[i], c.UpAxis.Slerp(TumbledUp(way, _rollAngle[i]), 0.45f));
                        c.VineFrom(LeafTip(i), 0.4f);
                        if (SandFx && (int)(_rolled[i] / 1.7f) != (int)(was / 1.7f)) SmsCaveSandFx.Sandy(FxParent, OnFloor(_cageAt[i]), 0.6f, 28, false);
                        RollHitsMario(i, way);
                        break;
                    }
                    // it has stopped: it rights itself where it is, and sinks in
                    _cageMode[i] = CageMode.Planting; _plantT[i] = 0f;
                    _plantAt[i] = at; _cageFrom[i] = _cageAt[i];
                    _cageUpFrom[i] = c.UpAxis.Y < -0.95f ? (c.UpAxis + way * 0.3f).Normalized() : c.UpAxis;
                    if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: his {(i == 0 ? "right" : "left")} cage has TUMBLED {_rolled[i]:F1} m and stops at {at}");
                    break;
                }
                case CageMode.Planting:
                {
                    _plantT[i] = MathF.Min(1f, _plantT[i] + dt / CagePlantSeconds);
                    float k = _plantT[i], e = k * k * (3f - 2f * k);
                    Vector3 toHim = Flat(FloorSpot - _plantAt[i]);
                    Vector3 restUp = (Vector3.Up + (toHim.LengthSquared() > 1e-6f ? toHim.Normalized() * 0.16f : Vector3.Zero)).Normalized();
                    _cageAt[i] = _cageFrom[i].Lerp(_plantAt[i] + restUp * (SmsPeteyCage.Height * 0.5f) + Vector3.Down * SmsPeteyCage.RestSink, e);
                    c.Carry(_cageAt[i], _cageUpFrom[i].Slerp(restUp, e));
                    c.VineFrom(LeafTip(i), 0.3f);
                    if (k >= 1f) CageSticks(i);
                    break;
                }
                case CageMode.Fast:
                    if (c.Now != SmsPeteyCage.State.Stuck) { _cageMode[i] = CageMode.Hung; break; }
                    c.VineFrom(LeafTip(i), 0.25f);
                    break;
            }
        }
    }
    /// <summary>A thrown cage has come down on its patch: Mario under it is hurt and thrown clear, the sand flies, and it tumbles on -- at
    /// where Mario is now (straight on, if he is under it).</summary>
    private void CageCameDown(int i, Vector3 way)
    {
        Vector3 spot = _throwTo[i], roll = way;
        CageMarksOff();
        if (_mario != null && IsInstanceValid(_mario) && _mario.stateOfMario != Mario.MarioState.dead)
        {
            Vector3 m = _mario.GlobalPosition, off = Flat(m - spot);
            float far = off.Length();
            if (far > 1f) roll = off / far;
            bool under = far <= CageLandRadius && m.Y - _floorY < 2.6f;
            if (under && _mario.stateOfMario != Mario.MarioState.hurt)
            {
                int hp = _mario.SmsHP;
                _mario.TakeDamage(spot, DamageProfile);
                if (_mario.SmsHP < hp) { CageLandHits++; _rollHit[i] = true; _landedOn[i] = true; _mario.SmsThrowMario((far > 0.05f ? off / far : way) + Vector3.Up * 0.8f, CageThrowSpeed, this); }
            }
        }
        _cageMode[i] = CageMode.Tumbling;
        _rollWay[i] = roll; _rollFrom[i] = CageTumbleSpeed * Haste; _rolled[i] = 0f;
        if (SandFx) SmsCaveSandFx.Sandy(FxParent, spot, 1.7f, 130);
        PlaySe(CageLandSe); Shake(ShakeLand); Shake(ShakeTumbleIn); RumblePad(2);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS CAGE COMES DOWN at {spot} and tumbles on toward {OnFloor(spot + roll * CageTumbleMetres)} ({_rollFrom[i]:F1} m a second)");
    }
    /// <summary>Something upright is in a tumbling cage's way within its next step: the map's (the ledge's face, a trunk, a stone: three
    /// rays a little over a metre up, as far ahead as its own width), another of his cages on the sand, or he himself.</summary>
    private bool RollStopsAt(int i, Vector3 at, Vector3 way, float step)
    {
        var space = GetWorld3D().DirectSpaceState;
        var skip = NotTheMap();
        Vector3 across = way.Cross(Vector3.Up).Normalized(), next = at + way * step, met = Vector3.Zero;
        bool stops = false, stone = false;
        for (int k = -1; k <= 1 && !stops; k++)
        {
            Vector3 eye = at + Vector3.Up * 1.2f + across * (k * 0.8f * SmsPeteyCage.Radius);
            var ray = PhysicsRayQueryParameters3D.Create(eye, eye + way * (SmsPeteyCage.Radius + step + 0.15f), 1);
            ray.Exclude = skip;
            var hit = space.IntersectRay(ray);
            if (hit.Count == 0 || MathF.Abs(((Vector3)hit["normal"]).Y) >= 0.7f) continue;
            stops = true; stone = true; met = (Vector3)hit["position"];
        }
        float fromHim = Flat(next - FloorSpot).Length();
        if (!stops && fromHim < CageStopsAtHim && fromHim < Flat(at - FloorSpot).Length()) { stops = true; met = at + way * SmsPeteyCage.Radius; }
        for (int j = 0; j < _cages.Length && !stops; j++)
        {
            if (j == i || CageAt(j) is not SmsPeteyCage other || _cageMode[j] == CageMode.Hung || _cageMode[j] == CageMode.Lifted || _cageMode[j] == CageMode.Flying) continue;
            float will = Flat(next - other.Centre).Length();
            if (will < CageApart && will < Flat(at - other.Centre).Length()) { stops = true; met = at + way * SmsPeteyCage.Radius; }
        }
        if (!stops) return false;
        CageRollsStopped++; _rollStopped[i] = true;
        PlaySe(CrashSe, -3f, 1.15f); Shake(ShakeLand); RumblePad(1);
        if (SandFx && stone) SmsCaveSandFx.Burst(FxParent, met, 0.7f, 44, SmsPeteyRock.StoneDark, SmsPeteyRock.StonePale, false, 2.2f);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS CAGE MEETS {(stone ? "STONE" : "something of his")} at {met}: it tumbles no farther ({_rolled[i]:F1} m)");
        return true;
    }
    /// <summary>A tumbling cage meets Mario: within its width of its middle, his feet under CageClear over the sand (higher, it goes under
    /// him) and not standing on something over it (the ledge, a stone, a cage that is fast). He is hurt and thrown the way it goes.
    /// Once a throw, and not if it came down on him.</summary>
    private void RollHitsMario(int i, Vector3 way)
    {
        if (_rollHit[i] || _mario == null || !IsInstanceValid(_mario)) return;
        if (_mario.stateOfMario == Mario.MarioState.hurt || _mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = _mario.GlobalPosition;
        float up = m.Y - _floorY;
        if (Flat(m - _cageAt[i]).Length() > SmsPeteyCage.Radius + 0.45f || up >= CageClear || (up > 1.2f && _mario.IsOnFloor())) return;
        int hp = _mario.SmsHP;
        _mario.TakeDamage(m - way, DamageProfile);
        if (_mario.SmsHP >= hp) return;                                               // (he cannot be hurt just now -- a hit a moment ago: it goes by him)
        _rollHit[i] = true; _ranDown[i] = true; CageRollHits++;
        _mario.SmsThrowMario(way + Vector3.Up * 0.7f, CageThrowSpeed, this);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS TUMBLING CAGE RUNS Mario DOWN {_rolled[i]:F1} m from where it landed, his feet {up:F2} m over the sand (HP {_mario.SmsHP})");
    }
    /// <summary>He hauls at a cage that is fast in the sand: the next after <paramref name="after"/> (-1: the first), turn about, his
    /// own again if no other is. False: none is fast.</summary>
    private bool BeginHaul(int after)
    {
        for (int k = 1; k <= _cages.Length; k++)
        {
            int i = (after + k + _cages.Length) % _cages.Length;
            if (CageAt(i) is not SmsPeteyCage c || c.Now != SmsPeteyCage.State.Stuck) continue;
            bool first = _cagePhase != 6;
            if (first) { _cagePhase = 6; _cageT = 0; }
            _haulT = 0;
            if (first || i != _cageNow) { _cageNow = i; SetBckBlend(BckCaveCageTug + i, 0.2f); _tugWas = 0f; }
            return true;
        }
        return false;
    }
    /// <summary>A thrown cage has come to rest and righted itself: it is FAST in the sand -- solid, and on his vine: his to haul at
    /// (the opening). Mario is never left standing inside it. FLUDD says so the first time.</summary>
    private void CageSticks(int i)
    {
        if (CageAt(i) is not SmsPeteyCage c) return;
        Vector3 spot = _plantAt[i], toHim = Flat(FloorSpot - spot);
        if (_mario != null && IsInstanceValid(_mario) && _mario.stateOfMario != Mario.MarioState.dead)
        {
            Vector3 m = _mario.GlobalPosition, off = Flat(m - spot);
            float far = off.Length();
            if (far < SmsPeteyCage.Radius + 0.6f && m.Y - _floorY < SmsPeteyCage.Height) _mario.MoveAndCollide((far > 0.05f ? off / far : -toHim.Normalized()) * (SmsPeteyCage.Radius + 0.7f - far));
        }
        c.Stick(spot, toHim);
        _cageMode[i] = CageMode.Fast;
        CagesStuck++;
        if (SandFx) SmsCaveSandFx.Sandy(FxParent, spot, 1.2f, 80);
        PlaySe(CageStickSe, 2f, 0.8f); Shake(ShakeTumbleIn); RumblePad(1);
        if (!string.IsNullOrEmpty(HintCage) && (CageHintsSaid == 0 || (HintAgainAfterMisses > 0 && _missedCages >= HintAgainAfterMisses)))
        {
            CageHintsSaid++; _missedCages = 0;
            _boxes.Enqueue(HintCage);
        }
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS CAGE IS FAST IN THE SAND at {spot} ({toHim.Length():F1} m from him), its top {CageTopOf(i):F1} m up");
    }
    /// <summary>He lets his cages go: the sand takes every one that is out of it, and the patch goes.</summary>
    private void CageLetGo()
    {
        _cagePhase = 7; _cageT = 0; _cageNow = -1;
        CageMarksOff();
        TakeCagesBack();
        SetBckBlend(BckCaveCageHold, 0.2f);
    }
    private void TakeCagesBack()
    {
        for (int i = 0; i < _cages.Length; i++)
        {
            _cageMode[i] = CageMode.Hung;
            if (CageAt(i) is not SmsPeteyCage c) continue;
            if (c.Now == SmsPeteyCage.State.Held || c.Now == SmsPeteyCage.State.Stuck || c.Now == SmsPeteyCage.State.Lying || c.Now == SmsPeteyCage.State.Falling) { c.SinkAway(); CagesTakenBack++; }
            _cageUp[i] = false;
        }
    }
    private void CageMarksOff()
    {
        if (_throwBlot != null && IsInstanceValid(_throwBlot)) { _throwBlot.QueueFree(); }
        _throwBlot = null;
        if (_throwLane != null && IsInstanceValid(_throwLane)) { _throwLane.QueueFree(); }
        _throwLane = null;
        // (381: and the mark of a swing, and the furrows)
        if (_sweepMark != null && IsInstanceValid(_sweepMark)) { _sweepMark.QueueFree(); }
        _sweepMark = null; _markStrength = 0f;
        for (int i = 0; i < _cageTrail.Length; i++) CageTrail(i, false);
    }
    /// <summary>The cages, each physics frame. When he is no longer at them -- not in the attack, nor going over or lying on his back
    /// after one was burst under his hauling -- the sand takes back whatever of them is out of it. A cage that hangs from his leaf
    /// keeps Mario out of itself (he is moved aside as a body is; it does not hurt); one he is throwing or has thrown does not.</summary>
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
        // (only one that HANGS in his leaf: one he is throwing or has thrown is meant to come at Mario -- 353's drive found this rule
        // shoving a Mario who stood on a cage's mark 0.75 m aside in the cage's last three frames)
        for (int i = 0; i < _cages.Length; i++)
        {
            SmsPeteyCage c = _cages[i];
            if (_cageMode[i] != CageMode.Hung || c == null || !IsInstanceValid(c) || c.Now != SmsPeteyCage.State.Held || c.UpAxis.Y < 0.8f) continue;
            Vector3 mid = c.Centre, off = Flat(m - mid);
            float far = off.Length(), reach = SmsPeteyCage.Radius + CageKeepOff;
            if (far >= reach || m.Y > mid.Y + SmsPeteyCage.Height * 0.5f || m.Y + 2.1f < mid.Y - SmsPeteyCage.Height * 0.5f) continue;
            _mario.MoveAndCollide((far > 0.05f ? off / far : Fwd) * MathF.Min(reach - far, 0.25f));
        }
    }
    /// <summary>Mario's ground pound has landed on the top of a cage that stands in the sand: it BURSTS and whoever was in it is out.
    /// If it is one he threw in the attack he is at -- fast on his vine -- it gives way under him: he goes over backward onto his back
    /// (NerveCaveCrash, then the game's tumble with his navel open), and his other cage falls where it is.</summary>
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
            // (365: a thrown cage that is fast in the sand is on his vine for as long as the attack lasts -- while he still has his other
            // in his leaf, while he waits for them, and while he hauls: burst, it gives under him)
            bool hauling = _cur == NerveCaveCages && c.Now == SmsPeteyCage.State.Stuck;
            Vector3 spot = OnFloor(c.Foot);
            _mario.StompBounce();                               // off its top, as off anything he stomps
            BurstCage(i, true);
            if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: A POUND ON HIS CAGE at {spot}: it bursts{(hauling ? " on his vine -- he goes over onto his back" : "")}");
            if (!hauling) return;
            for (int j = 0; j < _cages.Length; j++)
            {
                if (j == i || CageAt(j) is not SmsPeteyCage other) continue;
                // (his other: in his leaf, in the air or tumbling, it falls where it is; fast in the sand, it stands there, off his vine)
                if (other.Now == SmsPeteyCage.State.Held) other.Drop(); else other.HideVine();
                _cageMode[j] = CageMode.Hung;
            }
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
        _cageMode[i] = CageMode.Hung;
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
    /// the level's child, it runs itself and tells him of each pass, each hit and its end). The line of its FIRST pass lies across
    /// the way from him to Mario, so that Mario sees it from the side and it goes by between the two of them; 370: every pass
    /// after it has its own line, chosen by the head itself at the top of its swing (at Mario; never through Petey).</summary>
    private void SpitBlock()
    {
        if (_mario == null || !IsInstanceValid(_mario)) return;
        Vector3 from = MouthSpot(), m = _mario.GlobalPosition, toMario = Flat(m - GlobalPosition);
        float yaw = Wrap360((toMario.LengthSquared() > 0.25f ? YawOf(toMario) : _yaw) + 90f);
        _hang = new SmsPeteyHangHead { Name = "PeteyHangHead", Boss = this, Mario = _mario, FloorY = _floorY, RoomCentre = ArenaCentre, BlockSize = HangBlockSize,
            PivotHeight = HangBlockHeight, HeadRadius = HangHeadRadius, HurtRadius = HangHurtRadius, Skim = HangSkim, SwingDeg = HangSwingDeg,
            SwingSeconds = HangSwingSeconds / Haste, FlySeconds = HangBlockSeconds / Haste, FollowSpeed = HangFollowSpeed * Haste,
            StepDeg = HangStepDeg,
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
        if (NerveAt != NerveCaveHang) HangPassesOver++;              // (374: while he is at his next attack)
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
    /// <summary>372: LED INTO HIM, his hanging head has struck him out of the air (it calls this as it bursts on him): he goes over
    /// ON HIS BACK the way it was going -- the spin's crash and then the game's own tumble, his navel open for HangDownSeconds.</summary>
    public void HangStruck(SmsPeteyHangHead head, Vector3 at, Vector3 way)
    {
        HangStrikes++;
        Weak = WeakPoint.None; _flyHits = 0;
        way = Flat(way);
        _spinDir = way.LengthSquared() > 0.01f ? -way.Normalized() : Fwd;     // (he faces where it came from, and goes over away from it)
        _crashAt = at; _crashChips = false; _crashDownSeconds = HangDownSeconds;
        if (SandFx) SmsCaveSandFx.Burst(FxParent, at, 0.9f, 60, SmsPeteyHangHead.RedDeep, SmsPeteyHangHead.White, false, 1.8f);
        _stack.Clear(); SetNext(NerveCaveCrash);
        if (DebugPrint) GD.Print($"[SMS petey cave] {Name}: HIS HANGING HEAD STRIKES HIM at {at} ({Flat(at - GlobalPosition).Length():F1} m from his middle, {at.Y - GlobalPosition.Y:F1} m over his feet), going {way}: he goes over on his back, his navel open for {HangDownSeconds:F1} s");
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
        CollisionMask = 0; OffBinder(); Weak = WeakPoint.None; _buried = false; _block = BlockKind.None; _solidPending = false;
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
        float want = SandMound && _buried && !(_cur == NerveCavePit && _pitPhase < 2) ? 1f : 0f;
        _moundNow = Mathf.MoveToward(_moundNow, want, dt * (want > _moundNow ? 2.2f : 3.5f));
        _mound.Visible = _moundNow > 0.01f;
        if (!_mound.Visible) return;
        float r = 4.4f * (0.55f + 0.45f * _moundNow);
        float h = 0.8f * _moundNow;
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
