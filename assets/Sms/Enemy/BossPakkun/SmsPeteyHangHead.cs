using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 362: THE HANGING HEAD of the cave's Petey (the remade fight, <see cref="SmsPeteyCaveBoss"/>). Jaysonn, with a picture of it from
/// Partners in Time: "i mean somthing like this where the head is hanging on a a block. you will need to make the model for the
/// little thing stuck to it" and, of the attack it belongs to, "in ours its just a obsticle t dodge". There Petey spits out a block;
/// a small piranha's head hangs from it by a pink cord and swings at the brothers, who knock it back with their hammers.
/// Here: Petey spits a WOODEN BLOCK up (the game's own wooden cube, as his dive's blocks are). It stops HIGH over the sand, over
/// Mario, and stays in the air. Under it hangs THE LITTLE THING STUCK TO IT -- a small piranha's head, hanging by its own long pink
/// TONGUE, which is stuck fast to the block's underside. It drops out and SWINGS: a pendulum, to and fro low over the sand under
/// the block, Swings times. The block drifts after Mario (FollowSpeed), and the line the head swings along is marked on the sand
/// by a long dark patch: where a Mario who stands on the sand is caught. It hurts Mario it meets and throws him the way it is going.
/// JUMP IT as it goes by (its top is 2.05 m over the sand at its lowest), or be off its line. Nothing knocks it back: an obstacle.
/// 370 (Jaysonn: "the swinging attack with the head should be able to swing in all directions"): IT SWINGS IN ALL DIRECTIONS.
/// 362 kept its line ACROSS the way from Petey to the block for every pass: to and fro on the one line. Now only its first pass
/// is that. At the end of each pass, at the top of its swing, THE LINE OF ITS NEXT PASS IS CHOSEN: through the spot under the
/// block and WHERE MARIO STANDS just then, so that it comes at him from whatever side he is on; with Mario under the block
/// (nothing to aim at) a step round from the line before (StepDeg), so that it still comes from a new side each time. The head
/// GOES ROUND at the top of its swing to the nearer end of that line -- a quarter turn at the most (380: as a whirled ball goes) -- and
/// comes down along it. The dark patch turns to the new line the moment it is chosen: the warning is the going round and half
/// a pass. Once chosen a line does not turn (it still drifts with the block): be off it, or jump the head as it goes by.
/// It never goes through Petey: a line whose swing would come within BossClear of him is turned aside by the least it takes
/// (right by him that is across, as 362 had it), so close before him is where it cannot come; and where he hovers in the
/// head's way round to a line, it goes the other way round, the long way, to that line's other end.
/// 372 (Jaysonn, of the fight: "kinda boring what else should we do?" -- every attack its own opening): IT CAN BE LED INTO HIM.
/// A pass AIMED AT MARIO that has Petey on its line -- on Mario's side of the block, within the head's reach -- is left
/// through him (LineAtBoss): the head goes round to the end away from the two of them, comes down at Mario, goes on, and
/// STRIKES PETEY out of the air (StrikeBoss: its middle within StrikeRadius of his); head and block burst there. So: run
/// toward him while it is up, so that it takes its next line after you, and jump it as it comes. A line that steps round,
/// or has him behind the block from Mario, is turned aside for him as before: it does not knock him down by luck.
/// When it has swung its swings -- or Petey is knocked out of the air first -- its tongue pulls it back up into the block, and
/// block and head burst.
/// 380 (Jaysonn, playtest 7: "the hanging head attack needs to feel more like phycisa swinging"): IT SWINGS AS A WEIGHT ON A CORD
/// SWINGS. What it does -- the lines, the passes, where it catches Mario, how it is led into Petey -- is as it was; how it MOVES
/// was a drawing of a swing: its angle a cosine of the clock, its tongue a straight pink rod, its head fixed in line with the
/// rod, its going round at the top a slide at a set speed, its block a thing nailed to the air. Now:
///   ITS SWING IS A PENDULUM'S. The tongue's angle is moved by the head's own weight (it falls back toward straight down by
///   the sine of its angle), step by step: slow at the top, fastest through the bottom, and no two moments of it the same
///   speed. The weight is reckoned from the knobs so that a pass still takes SwingSeconds (GOverL). What a pendulum loses
///   the block gives back: on its way down its speed is eased to what a full swing has there, so every pass reaches SwingDeg.
///   IT GOES ROUND AS A WHIRLED BALL GOES ROUND. At the top of its swing it goes round to the line of its next pass at the one
///   rate at which a ball on a cord hangs LEVEL at that angle (WhirlDegPerSecond: 139 degrees a second as the knobs stand --
///   370's 120 was a number), getting up to it and stopping in RoundRamp; and while it is slower than that it SAGS toward the
///   middle, as it would, and so comes down off its going round already falling.
///   IT IS THROWN OUT of the block (the phase Out): it flies as a thrown thing flies, out and down, its tongue paying out
///   loose behind it, to where the tongue is at its full length -- and there the tongue SNAPS taut: the block is jerked, and
///   what speed the head has across the tongue is the beginning of its first pass.
///   ITS TONGUE IS A CORD: a string of RopePieces pieces between the block and the head, each with its own weight and its own
///   way, that only pulls. It is a little longer than the straight line -- more when the head pulls on it least (the top of
///   the swing: it hangs in a bow) and next to nothing when it pulls hardest (the bottom: all but straight, bowed back by
///   its own drag) -- so it lags, whips and straightens with the swing.
///   ITS HEAD HANGS FROM THE END OF THE CORD by its mouth: it turns to the cord's last piece late, swings on past and settles
///   (a spring), and twists about the cord when it is sent round or meets Mario.
///   ITS BLOCK FEELS IT: pulled toward the head, it dips and tilts -- most at the bottom of each pass -- and is jerked by the
///   snap and by a hit.
/// Readouts for the drives: GOverL, WhirlDegPerSecond, SwingSpeedDeg, RoundRateNow, TautNow, CordSlackNow, CordBowNow,
/// HeadLagDeg, TwistDegNow, BlockDipNow, Snaps, SnapSpeed.
/// THE MODEL is built here: two red jaws with white spots (a picture painted here, round spots on a ball), white lips, teeth, the
/// dark inside of its mouth, four green leaves at the back of its head, and the tongue, a pink cord from the block to its mouth.
/// It hangs by its mouth, so its mouth is toward the block and the back of its head, leaves trailing, is what comes at Mario; it
/// chews on its tongue as it swings. <see cref="Model"/> gives the head alone (for a look at it).
/// Made and sent by SmsPeteyCaveBoss (SpitBlock), which is told of each pass, each hit and its end; it frees itself. It has no
/// body: it meets nothing of the map, and Mario by distance.
/// </summary>
public partial class SmsPeteyHangHead : Node3D
{
    /// <summary>The block on its way up from his mouth; the head coming out under it; swinging; pulled back up into the block; gone.</summary>
    public enum Phase { Flying, Out, Swinging, Back, Gone }
    private const string BlockModel = "res://models/Sms/Map/woodblockcube/woodblockcube.glb";
    private const float BlockModelUnits = 200f, BackSeconds = 0.3f, CordThick = 0.13f, MarioTall = 1.5f;
    private static readonly Color WoodDark = new(0.36f, 0.22f, 0.1f), WoodPale = new(0.74f, 0.54f, 0.3f);
    public static readonly Color Red = new(0.86f, 0.09f, 0.07f), RedDeep = new(0.55f, 0.04f, 0.05f), White = new(0.98f, 0.97f, 0.92f), Tongue = new(0.97f, 0.42f, 0.56f),
        Mouth = new(0.42f, 0.06f, 0.2f), MouthPale = new(0.66f, 0.16f, 0.34f), Leaf = new(0.16f, 0.6f, 0.14f), LeafPale = new(0.5f, 0.84f, 0.26f), LeafDeep = new(0.07f, 0.4f, 0.1f);

    public SmsPeteyCaveBoss Boss;
    public Mario Mario;
    /// <summary>The sand's height. The block: its size, and how high over the sand its underside hangs (where the tongue is stuck).
    /// The head: its radius; how near its middle Mario's body has to be to be hurt; how far over the sand its underside is at its
    /// lowest. The swing: how far to each side the tongue goes from straight down (degrees), and the seconds one pass takes, end
    /// to end. Seconds the block takes up from his mouth, and the head to come out. Metres a second the block drifts after Mario;
    /// 370: how far round from the line before the line of its next pass lies when Mario is under the block (degrees); how
    /// far from the room's middle the block goes at most; how hard a hit throws Mario (the game's units a tick, as his
    /// bite's throw). 380: the seconds its going round takes to get up to its rate, and to stop (the rate itself is the
    /// swing's own: WhirlDegPerSecond).</summary>
    public float FloorY, BlockSize = 2.2f, PivotHeight = 13f, HeadRadius = 0.9f, HurtRadius = 1.05f, Skim = 0.25f, SwingDeg = 58f, SwingSeconds = 1.9f,
        FlySeconds = 0.7f, OutSeconds = 0.5f, FollowSpeed = 4.5f, StepDeg = 60f, Room = 25f, ThrowSpeed = 30f, RoundRamp = 0.15f;
    /// <summary>380, THE CORD AND WHAT HANGS ON IT. The tongue's pieces, and how often a frame each is pulled back to its length.
    /// How much longer than the straight line it is when the head pulls on it least, and when it pulls hardest (a share of
    /// its length); the weight of its own pieces (metres a second squared) and how much of a piece's way is left after a
    /// frame (its drag). The head on the cord's end: how hard it is turned to the cord's last piece and how soon its swinging
    /// on past dies (a spring and its damping), and the same for its twisting about the cord. The block: how far the head
    /// pulls it at the most (metres) and tilts it (degrees), and its own spring and damping.</summary>
    public const int RopePieces = 12, RopeRounds = 10;
    public const float SlackLoose = 0.045f, SlackTight = 0.004f, RopeWeight = 30f, RopeDrag = 0.985f, HeadSpring = 90f, HeadDamp = 6.5f,
        TwistSpring = 14f, TwistDamp = 1.6f, BlockDip = 0.45f, BlockTiltDeg = 13f, BlockSpring = 120f, BlockDamp = 11f;
    /// <summary>370: how far from the spot under the block Mario has to be for a pass to be aimed at him (nearer, there is no way to
    /// him to speak of); and how far from Petey's middle the head's swing stays (his body, the head's own, and a little).
    /// 372: how near Petey's middle the head's own has to come to STRIKE him (his body's radius), and how tall he is from his
    /// feet (the head meets him anywhere between them and his crown).</summary>
    public const float AimBeyond = 1.5f, BossClear = 4.2f, StrikeRadius = 3.4f, BossTall = 10f;
    /// <summary>How many times it goes by before it is pulled back up.</summary>
    public int Swings = 4;
    public Vector3 RoomCentre;

    public Phase Now { get; private set; } = Phase.Flying;
    /// <summary>The spot on the sand under the block; the block's middle; the head's middle; how far the tongue is from straight
    /// down now (degrees, + and - to the two sides); the passes it has made; the times it has hurt Mario; the line it swings
    /// along (a direction on the sand, and as a yaw); the tongue's length now; and how far along that line, each way from the
    /// spot under the block, a Mario who stands on the sand is caught (the dark patch's half length).</summary>
    public Vector3 Foot => _foot;
    public Vector3 BlockSpot => _blockAt;
    public Vector3 HeadSpot => _headAt;
    public float AngleDeg => _angle;
    public int Passes { get; private set; }
    public int Hits { get; private set; }
    public Vector3 Way => new(MathF.Sin(Mathf.DegToRad(_yaw)), 0f, MathF.Cos(Mathf.DegToRad(_yaw)));
    public float WayYaw => _yaw;
    public float CordMetres => (Pivot - _headAt).Length();
    public float LaneHalf { get { float l = CordFull, h = PivotHeight - MarioTall - HurtRadius; return l > h ? MathF.Sqrt(l * l - h * h) : 0f; } }
    public bool MarkOn => _mark != null && IsInstanceValid(_mark) && _mark.Visible;
    /// <summary>370: THE LINE of the pass it is on, or is going round to (a direction on the sand, and as a yaw: the dark patch lies
    /// along it; Way is where the head itself hangs, which is between two lines while it goes round). The lines chosen so far
    /// (one at the end of each pass but the last), and how many of them the head had to go round to; whether it is going round
    /// now, and how far round the last choice sent it (degrees, signed). Whether the last line was aimed at Mario (not a step
    /// round); how far from him it passed as it was chosen (metres; -1 = none yet); whether it had to be turned aside for Petey.</summary>
    public Vector3 Line => new(MathF.Sin(Mathf.DegToRad(_lineYaw)), 0f, MathF.Cos(Mathf.DegToRad(_lineYaw)));
    public float LineYaw => _lineYaw;
    public int Aims { get; private set; }
    public int Rounds { get; private set; }
    public bool Rounding => _rounding;
    public float LastRoundDeg { get; private set; }
    public bool AimedAtMario { get; private set; }
    public float AimOff { get; private set; } = -1f;
    public bool TurnedForBoss { get; private set; }
    /// <summary>How far in all a chosen line has been turned aside for Petey as the block drifted toward him (degrees); and the
    /// times the head went the long way round to a line's other end, Petey being in the shorter way.</summary>
    public float GaveWay { get; private set; }
    public int LongWays { get; private set; }
    /// <summary>372: the pass it is on, or is going round to, was chosen THROUGH PETEY (aimed at Mario, with him on its line on
    /// Mario's side of the block): it is not turned aside for him, and the head strikes him if it gets there. And whether it
    /// has struck him (it bursts as it does).</summary>
    public bool LineAtBoss { get; private set; }
    public bool Struck { get; private set; }
    /// <summary>380, ITS SWING BY ITS OWN WEIGHT. What pulls it back toward straight down, over the tongue's length (1 / s squared):
    /// from the knobs, so that a pass from the top of its swing to the top on the other side, SwingDeg each way, takes
    /// SwingSeconds -- a pendulum that swings so wide is slower than a small one by the elliptic integral K. The rate at which
    /// a weight whirled on that cord hangs level at SwingDeg: the rate it goes round at (degrees a second). How fast its
    /// angle is changing now (degrees a second), and how fast it is going round now.</summary>
    public float GOverL { get { float w = 2f * EllipticK(MathF.Sin(0.5f * Mathf.DegToRad(SwingDeg))) / MathF.Max(0.2f, SwingSeconds); return w * w; } }
    public float WhirlDegPerSecond => Mathf.RadToDeg(MathF.Sqrt(GOverL / MathF.Max(0.2f, MathF.Cos(Mathf.DegToRad(SwingDeg)))));
    public float SwingSpeedDeg => Mathf.RadToDeg(_omega);
    public float RoundRateNow => _rounding ? _roundRate : 0f;
    /// <summary>380, THE CORD: how hard the head pulls on it now (0 = as at the top of a swing, 1 = as at its bottom); how much
    /// longer than the straight line it is now (a share); how far its middle is from the straight line between block and
    /// head at the most (metres: its bow). THE HEAD: how far its own up is from the cord's line (degrees: its swinging
    /// about its mouth), and how far it is twisted about the cord (degrees). THE BLOCK: how far it is pulled toward the
    /// head (metres). THE SNAP: how often the tongue has snapped taut (once, as the head comes out), and the head's speed
    /// along the tongue as it did (metres a second: what the jerk took).</summary>
    public float TautNow => _taut;
    public float CordSlackNow { get; private set; }
    public float CordBowNow { get; private set; }
    public float HeadLagDeg => _headSet && (_shownTop - _headAt).LengthSquared() > 1e-4f ? Mathf.RadToDeg(_headUp.AngleTo((_shownTop - _headAt).Normalized())) : 0f;
    public float TwistDegNow => Mathf.RadToDeg(_twist);
    public float BlockDipNow => _dip;
    public int Snaps { get; private set; }
    public float SnapSpeed { get; private set; }

    private Vector3 _foot, _from, _blockAt, _headAt, _headWas;
    private float _yaw, _angle, _t, _age, _len, _lenFrom, _angleFrom;
    // 370: the line of its next pass; its going round to it
    private float _lineYaw, _markYaw, _roundFrom, _roundBy;
    private bool _rounding;
    // 380: its swing (radians a second: how fast the tongue's angle changes), the tops of its swing behind it, whether it has been
    // through the bottom since the last; its going round (how far it has gone, and how fast: degrees, degrees a second)
    private float _omega, _roundGone, _roundRate;
    private int _ends;
    private bool _crossed;
    // 380: the cord's pieces (where each is, and was a frame ago), the pull on it, the snap's jerk dying away; the head on its
    // end (its own up, and that up's speed; its twist and that twist's speed); the block's dip toward the head
    private readonly Vector3[] _rope = new Vector3[RopePieces + 1], _ropeWas = new Vector3[RopePieces + 1], _ringU = new Vector3[RopePieces + 1], _ringV = new Vector3[RopePieces + 1];
    private bool _ropeSet, _headSet;
    private float _taut, _jerk, _twist, _twistVel, _dip, _dipVel;
    private Vector3 _headUp = Vector3.Up, _headUpVel, _shownTop;
    private ImmediateMesh _cordMesh;
    private static StandardMaterial3D _tubeMat;
    private const float MarkTurnDegPerSecond = 480f;
    private Node3D _block, _head, _jawA, _jawB;
    private readonly List<Node3D> _leaves = new();
    private MeshInstance3D _cord, _mark;

    /// <summary>The complete elliptic integral of the first kind (by the mean of means): how much longer a wide swing takes.</summary>
    private static float EllipticK(float k)
    {
        float a = 1f, b = MathF.Sqrt(MathF.Max(1e-6f, 1f - k * k));
        for (int i = 0; i < 12; i++) { float an = 0.5f * (a + b); b = MathF.Sqrt(a * b); a = an; }
        return MathF.PI / (2f * a);
    }
    private static PackedScene _blockScene;
    private static ArrayMesh _skinA, _skinB, _paintA, _paintB, _leafMesh;
    private static ImageTexture _spots;
    private static StandardMaterial3D _skinMat, _paintMat, _cordMat;

    private Vector3 Pivot => new(_foot.X, FloorY + PivotHeight, _foot.Z);
    /// <summary>The tongue's whole length: at its lowest the head's underside is Skim over the sand.</summary>
    private float CordFull => PivotHeight - HeadRadius - Skim;
    private float CordShort => 0.8f * HeadRadius;

    // ------------------------------------------------------------------------------------------------------------------ the model
    /// <summary>A mesh put together point by point: each with its own normal, colour and place in a picture. A face is given with
    /// the way it looks OUT, and its points are put in the order the engine wants (clockwise as it is looked at).</summary>
    private sealed class Shape
    {
        private readonly List<Vector3> _p = new(), _n = new();
        private readonly List<Color> _c = new();
        private readonly List<Vector2> _uv = new();
        private readonly List<int> _i = new();
        public int V(Vector3 p, Vector3 n, Color c, Vector2 uv = default) { _p.Add(p); _n.Add(n); _c.Add(c); _uv.Add(uv); return _p.Count - 1; }
        public void Tri(int a, int b, int c, Vector3 outward)
        {
            if ((_p[b] - _p[a]).Cross(_p[c] - _p[a]).Dot(outward) > 0f) (b, c) = (c, b);
            _i.Add(a); _i.Add(b); _i.Add(c);
        }
        public void Quad(int a, int b, int c, int d, Vector3 outward) { Tri(a, b, c, outward); Tri(a, c, d, outward); }
        public ArrayMesh Commit()
        {
            var st = new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.Triangles);
            for (int k = 0; k < _p.Count; k++) { st.SetNormal(_n[k]); st.SetColor(_c[k]); st.SetUV(_uv[k]); st.AddVertex(_p[k]); }
            foreach (int k in _i) st.AddIndex(k);
            return st.Commit();
        }
    }

    /// <summary>Where a direction from the head's middle is in the jaw's picture: across it by how far round from the jaw's own
    /// side (x, taken as its size: both jaws wear the one picture, mirrored), down it from the mouth (+y) to the back (-y).</summary>
    private static Vector2 SkinUv(Vector3 d) => new(MathF.Atan2(d.Z, MathF.Abs(d.X)) / MathF.PI + 0.5f, MathF.Acos(Mathf.Clamp(d.Y, -1f, 1f)) / MathF.PI);

    /// <summary>The head's skin: red, darker toward the back of the head, with round white spots. One jaw's half of the ball.</summary>
    private static ImageTexture Spots()
    {
        if (_spots != null) return _spots;
        // (where each spot is on the jaw's half, and how wide: its radius as an angle from the head's middle)
        (Vector3 at, float r)[] spots =
        {
            (new Vector3(1f, 0.08f, 0f), 0.44f), (new Vector3(0.45f, 0.42f, 0.8f), 0.27f), (new Vector3(0.45f, 0.42f, -0.8f), 0.27f),
            (new Vector3(0.55f, -0.62f, 0.56f), 0.25f), (new Vector3(0.55f, -0.62f, -0.56f), 0.25f), (new Vector3(0f, -0.2f, 1f), 0.24f),
            (new Vector3(0f, -0.2f, -1f), 0.24f), (new Vector3(0.62f, -0.78f, 0f), 0.2f),
        };
        const int size = 192;
        var img = Image.CreateEmpty(size, size, true, Image.Format.Rgb8);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size, v = (y + 0.5f) / size, a = MathF.PI * (u - 0.5f);
                var d = new Vector3(MathF.Sin(MathF.PI * v) * MathF.Cos(a), MathF.Cos(MathF.PI * v), MathF.Sin(MathF.PI * v) * MathF.Sin(a));
                Color c = Red.Lerp(RedDeep, Mathf.SmoothStep(-0.1f, 1f, -d.Y));
                foreach ((Vector3 at, float r) in spots)
                {
                    float ang = MathF.Acos(Mathf.Clamp(d.Dot(at.Normalized()), -1f, 1f));
                    c = c.Lerp(White, Mathf.SmoothStep(r + 0.025f, r - 0.025f, ang));
                }
                img.SetPixel(x, y, c);
            }
        img.GenerateMipmaps();
        return _spots = ImageTexture.CreateFromImage(img);
    }

    /// <summary>One jaw's skin: half a ball of radius 1 on the side <paramref name="s"/> (+1 or -1) of the plane its mouth opens along.</summary>
    private static ArrayMesh SkinMesh(float s)
    {
        const int across = 10, around = 28;
        var m = new Shape();
        for (int i = 0; i <= across; i++)
        {
            float a = 0.5f * MathF.PI * i / across;
            for (int j = 0; j < around; j++)
            {
                float b = MathF.Tau * j / around;
                var d = new Vector3(s * MathF.Cos(a), MathF.Sin(a) * MathF.Cos(b), MathF.Sin(a) * MathF.Sin(b));
                m.V(d, d, Colors.White, SkinUv(d));
            }
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < around; j++)
            {
                int a0 = i * around + j, a1 = i * around + (j + 1) % around, b0 = a0 + around, b1 = a1 + around;
                float mid = 0.5f * MathF.PI * (i + 0.5f) / across, bm = MathF.Tau * (j + 0.5f) / around;
                var outward = new Vector3(s * MathF.Cos(mid), MathF.Sin(mid) * MathF.Cos(bm), MathF.Sin(mid) * MathF.Sin(bm));
                m.Quad(a0, a1, b1, b0, outward);
            }
        return m.Commit();
    }

    /// <summary>What else one jaw has, painted point by point: the inside of the mouth (the flat face the half ball is cut along),
    /// the white lip along the mouth's edge, and its teeth. <paramref name="s"/> = the jaw's side (+1 or -1).</summary>
    private static ArrayMesh PaintMesh(float s)
    {
        var m = new Shape();
        var side = new Vector3(s, 0f, 0f);
        // the inside of the mouth: a disc a little in from the cut, darker at its rim
        const int rim = 26;
        const float inset = 0.03f;
        int centre = m.V(side * inset, -side, MouthPale);
        for (int j = 0; j < rim; j++)
        {
            float b = MathF.Tau * j / rim;
            m.V(new Vector3(s * inset, MathF.Cos(b), MathF.Sin(b)), -side, Mouth);
        }
        for (int j = 0; j < rim; j++) m.Tri(centre, centre + 1 + j, centre + 1 + (j + 1) % rim, -side);
        // the lip: a white roll along the edge of the mouth, from well down one side over the top to well down the other
        const int along = 22, round = 8;
        const float reach = 1.72f, thick = 0.16f;
        int lip = -1;
        for (int k = 0; k <= along; k++)
        {
            float f = (float)k / along, b = -reach + 2f * reach * f;
            var radial = new Vector3(0f, MathF.Cos(b), MathF.Sin(b));
            float t = thick * (0.45f + 0.55f * MathF.Sqrt(MathF.Sin(MathF.PI * f)));
            Vector3 mid = radial * 0.99f + side * (0.55f * t);
            for (int q = 0; q < round; q++)
            {
                float ang = MathF.Tau * q / round;
                Vector3 off = radial * MathF.Cos(ang) + side * MathF.Sin(ang);
                int v = m.V(mid + off * t, off, White);
                if (lip < 0) lip = v;
            }
        }
        for (int k = 0; k < along; k++)
            for (int q = 0; q < round; q++)
            {
                int a0 = lip + k * round + q, a1 = lip + k * round + (q + 1) % round, b0 = a0 + round, b1 = a1 + round;
                float f = (k + 0.5f) / along, b = -reach + 2f * reach * f, ang = MathF.Tau * (q + 0.5f) / round;
                m.Quad(a0, a1, b1, b0, new Vector3(0f, MathF.Cos(b), MathF.Sin(b)) * MathF.Cos(ang) + side * MathF.Sin(ang));
            }
        // the teeth: cones standing on the inside of the mouth near its edge, pointing at the other jaw (the two jaws' teeth
        // stand between one another)
        float[] at = s > 0f ? new[] { -1.15f, -0.58f, 0f, 0.58f, 1.15f } : new[] { -0.87f, -0.29f, 0.29f, 0.87f };
        const int facets = 7;
        foreach (float b in at)
        {
            var radial = new Vector3(0f, MathF.Cos(b), MathF.Sin(b));
            var tangent = new Vector3(0f, -MathF.Sin(b), MathF.Cos(b));
            Vector3 foot = side * inset + radial * 0.7f;
            int tip = m.V(foot - side * 0.36f + radial * 0.04f, -side, White);
            int ring = -1;
            for (int q = 0; q < facets; q++)
            {
                float ang = MathF.Tau * q / facets;
                Vector3 off = radial * MathF.Cos(ang) + tangent * MathF.Sin(ang);
                int v = m.V(foot + off * 0.12f, (off - side * 0.3f).Normalized(), White);
                if (ring < 0) ring = v;
            }
            for (int q = 0; q < facets; q++)
            {
                float ang = MathF.Tau * (q + 0.5f) / facets;
                m.Tri(tip, ring + q, ring + (q + 1) % facets, radial * MathF.Cos(ang) + tangent * MathF.Sin(ang) - side * 0.3f);
            }
        }
        return m.Commit();
    }

    /// <summary>A leaf, one long from its stalk (at 0) out along +x, lying in the x-y plane and drooping a little toward -z at its
    /// tip: a paler rib down its middle, darker at its edges.</summary>
    private static ArrayMesh LeafMesh()
    {
        if (_leafMesh != null) return _leafMesh;
        const int along = 9;
        float[] across = { -1f, -0.55f, 0f, 0.55f, 1f };
        var m = new Shape();
        for (int i = 0; i <= along; i++)
        {
            float u = (float)i / along, w = 0.36f * MathF.Pow(MathF.Sin(MathF.PI * MathF.Pow(u, 0.8f)), 0.85f);
            foreach (float c in across)
            {
                var p = new Vector3(u, c * w, -0.24f * u * u + 0.07f * MathF.Abs(c) * w / 0.36f);
                Color col = LeafPale.Lerp(Leaf, MathF.Min(1f, MathF.Abs(c) * 2.2f)).Lerp(LeafDeep, MathF.Max(0f, MathF.Abs(c) - 0.55f) * 1.6f);
                m.V(p, new Vector3(0.3f * u, -0.25f * c, 1f).Normalized(), col);
            }
        }
        int n = across.Length;
        for (int i = 0; i < along; i++)
            for (int j = 0; j < n - 1; j++)
            {
                int a0 = i * n + j, a1 = a0 + 1, b0 = a0 + n, b1 = b0 + 1;
                m.Quad(a0, a1, b1, b0, Vector3.Back);
            }
        return _leafMesh = m.Commit();
    }

    /// <summary>The head alone, its middle at the node's origin, <paramref name="radius"/> metres to its skin: its mouth is toward
    /// +y (where the tongue goes up to the block), its jaws part along x, the back of its head and its leaves are toward -y. The
    /// two jaws are the children "JawA" and "JawB" (turned about z at the hinge to open), the leaves "Leaf0" .. "Leaf3".</summary>
    public static Node3D Model(float radius)
    {
        _skinA ??= SkinMesh(1f); _skinB ??= SkinMesh(-1f);
        _paintA ??= PaintMesh(1f); _paintB ??= PaintMesh(-1f);
        _skinMat ??= new StandardMaterial3D { AlbedoTexture = Spots(), Roughness = 0.5f, MetallicSpecular = 0.35f, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            EmissionEnabled = true, Emission = new Color(0.16f, 0.02f, 0.02f) };
        _paintMat ??= new StandardMaterial3D { VertexColorUseAsAlbedo = true, Roughness = 0.6f, MetallicSpecular = 0.2f, CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            EmissionEnabled = true, Emission = new Color(0.07f, 0.07f, 0.06f) };
        var head = new Node3D { Name = "HangHead", Scale = Vector3.One * radius };
        // (the hinge: at the back of the mouth, a third of the way down from the head's middle)
        var hinge = new Vector3(0f, -0.35f, 0f);
        for (int k = 0; k < 2; k++)
        {
            var jaw = new Node3D { Name = k == 0 ? "JawA" : "JawB", Position = hinge };
            jaw.AddChild(new MeshInstance3D { Name = "Skin", Mesh = k == 0 ? _skinA : _skinB, MaterialOverride = _skinMat, Position = -hinge,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            jaw.AddChild(new MeshInstance3D { Name = "Paint", Mesh = k == 0 ? _paintA : _paintB, MaterialOverride = _paintMat, Position = -hinge,
                CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            head.AddChild(jaw);
        }
        // the leaves: four at the back of its head, two long ones out along the jaws' sides and two shorter between them
        for (int k = 0; k < 4; k++)
        {
            bool longOne = k < 2;
            var leaf = new MeshInstance3D { Name = "Leaf" + k, Mesh = LeafMesh(), MaterialOverride = _paintMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Position = new Vector3(0f, -0.82f, 0f), Scale = Vector3.One * (longOne ? 1.7f : 1.2f) };
            leaf.SetMeta("turn", k switch { 0 => 0f, 1 => 180f, 2 => 90f, _ => 270f });
            leaf.SetMeta("droop", longOne ? 22f : 45f);
            head.AddChild(leaf);
        }
        var cup = new MeshInstance3D { Name = "Cup", Mesh = new SphereMesh { Radius = 0.34f, Height = 0.4f, RadialSegments = 16, Rings = 8 }, Position = new Vector3(0f, -0.93f, 0f),
            MaterialOverride = new StandardMaterial3D { AlbedoColor = Leaf, Roughness = 0.7f, EmissionEnabled = true, Emission = Leaf * 0.12f },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        head.AddChild(cup);
        Pose(head, 40f, 0f);
        return head;
    }

    /// <summary>The model's moving parts: its jaws <paramref name="open"/> degrees apart, its leaves lifted <paramref name="lift"/>
    /// degrees from where they droop (the wind of its swing).</summary>
    public static void Pose(Node3D head, float open, float lift)
    {
        if (head == null) return;
        if (head.GetNodeOrNull<Node3D>("JawA") is Node3D a) a.Rotation = new Vector3(0f, 0f, -Mathf.DegToRad(0.5f * open));
        if (head.GetNodeOrNull<Node3D>("JawB") is Node3D b) b.Rotation = new Vector3(0f, 0f, Mathf.DegToRad(0.5f * open));
        for (int k = 0; k < 4; k++)
        {
            if (head.GetNodeOrNull<Node3D>("Leaf" + k) is not Node3D leaf) continue;
            float turn = Mathf.DegToRad((float)leaf.GetMeta("turn")), droop = Mathf.DegToRad((float)leaf.GetMeta("droop") - lift * (k % 2 == 0 ? 1f : 0.7f));
            // (out along its own way round the head, tipped down toward the back of the head by its droop, its face turned up)
            var outward = new Vector3(MathF.Cos(turn), 0f, MathF.Sin(turn));
            Vector3 x = (outward * MathF.Cos(droop) + Vector3.Down * MathF.Sin(droop)).Normalized();
            Vector3 z = (Vector3.Down * MathF.Cos(droop) - outward * MathF.Sin(droop)).Normalized();
            Vector3 scale = leaf.Scale;
            leaf.Basis = new Basis(x, z.Cross(x), z).Scaled(scale);
        }
    }

    // ------------------------------------------------------------------------------------------------------------------ its life
    /// <summary>The block leaves his mouth at <paramref name="from"/> for its place over <paramref name="foot"/> (a spot on the
    /// sand), the head tucked under it; the line it will swing along lies <paramref name="yaw"/> round. Call once, in the tree.</summary>
    public void Spit(Vector3 from, Vector3 foot, float yaw)
    {
        _from = from; _foot = InRoom(foot); _yaw = yaw; _lineYaw = yaw; _markYaw = yaw; _ends = 0; _crossed = false; _omega = 0f; _rounding = false; LineAtBoss = false;
        _ropeSet = false; _headSet = false; _taut = 0f; _jerk = 0f; _twist = 0f; _twistVel = 0f; _dip = 0f; _dipVel = 0f;
        _blockScene ??= ResourceLoader.Exists(BlockModel) ? GD.Load<PackedScene>(BlockModel) : null;
        _block = _blockScene?.Instantiate<Node3D>()
            ?? new MeshInstance3D { Mesh = new BoxMesh { Size = Vector3.One * BlockModelUnits }, MaterialOverride = new StandardMaterial3D { AlbedoColor = WoodPale, Roughness = 1f } };
        _block.Name = "HangBlock"; _block.TopLevel = true;
        AddChild(_block);
        _cordMat ??= new StandardMaterial3D { AlbedoColor = Tongue, Roughness = 0.45f, MetallicSpecular = 0.3f, EmissionEnabled = true, Emission = Tongue * 0.22f };
        // (where the tongue is stuck: a pink pad flat on the block's underside -- in the block's own units)
        _block.AddChild(new MeshInstance3D { Name = "Stuck", Mesh = new SphereMesh { Radius = 0.24f * BlockModelUnits, Height = 0.16f * BlockModelUnits, RadialSegments = 18, Rings = 8 },
            MaterialOverride = _cordMat, Position = new Vector3(0f, -0.5f * BlockModelUnits, 0f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        // (380: the tongue is a cord of pieces, drawn as one tube through them, made again every frame: DrawCord. Its points are in
        // the cave's own space, and it is seen from both sides: a tube bent on itself shows its inside)
        _tubeMat ??= (StandardMaterial3D)_cordMat.Duplicate();
        _tubeMat.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
        _cordMesh = new ImmediateMesh();
        _cord = new MeshInstance3D { Name = "Tongue", TopLevel = true, MaterialOverride = _tubeMat, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Mesh = _cordMesh };
        AddChild(_cord);
        _cord.GlobalTransform = Transform3D.Identity;
        _head = Model(HeadRadius);
        _head.TopLevel = true;
        AddChild(_head);
        _jawA = _head.GetNodeOrNull<Node3D>("JawA"); _jawB = _head.GetNodeOrNull<Node3D>("JawB");
        _len = CordShort; _angle = 0f; _t = 0f; _age = 0f;
        _blockAt = from; _headAt = from; _headWas = from;
        Now = Phase.Flying;
        Place(0.25f, 0f);
    }

    /// <summary>It is called back: its tongue pulls it up into the block, and both burst. (Still on its way up from his mouth, the
    /// block bursts where it is.)</summary>
    public void Recall()
    {
        if (Now == Phase.Back || Now == Phase.Gone) return;
        if (Now == Phase.Flying) { Burst(); return; }
        Now = Phase.Back; _t = 0f; _lenFrom = _len; _angleFrom = _angle;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Now == Phase.Gone || _block == null) return;
        float dt = (float)delta;
        _age += dt; _t += dt;
        _headWas = _headAt;
        float size = 1f;
        switch (Now)
        {
            case Phase.Flying:
            {
                float k = Mathf.Clamp(_t / MathF.Max(0.05f, FlySeconds), 0f, 1f), e = 1f - (1f - k) * (1f - k);
                Vector3 place = Pivot + Vector3.Up * (0.5f * BlockSize);
                _blockAt = _from.Lerp(place, e) + Vector3.Up * (1.2f * 4f * k * (1f - k));
                _headAt = _blockAt - Vector3.Up * (0.5f * BlockSize * (0.25f + 0.75f * e) + CordShort * e);
                size = 0.25f + 0.75f * e;
                if (k >= 1f) { Now = Phase.Out; _t = 0f; }
                break;
            }
            case Phase.Out:
            {
                Follow(dt);
                // 380: IT IS THROWN OUT of the block along its line: it flies as a thrown thing flies, by the weight it will swing
                // by, from under the block to where the tongue is at its full length at the top of its swing (in OutSeconds: the
                // throw is what gets it there then)
                float T = MathF.Max(0.05f, OutSeconds), t = MathF.Min(_t, T), g = GOverL * CordFull, a0 = Mathf.DegToRad(SwingDeg);
                var from2 = new Vector2(0f, -CordShort);                          // (out along its line, up) from where the tongue is stuck
                var to2 = new Vector2(CordFull * MathF.Sin(a0), -CordFull * MathF.Cos(a0));
                Vector2 v0 = (to2 - from2) / T + new Vector2(0f, 0.5f * g * T);
                Vector2 p = from2 + v0 * t + new Vector2(0f, -0.5f * g * t * t);
                _len = MathF.Max(CordShort, p.Length()); _angle = Mathf.RadToDeg(MathF.Atan2(p.X, -p.Y));
                if (_t >= T)
                {
                    // THE TONGUE SNAPS TAUT: what speed the head has along it is gone in the jerk (the block takes it); what it has
                    // across it is the beginning of its first pass
                    Vector2 v = v0 + new Vector2(0f, -g * T);
                    SnapSpeed = v.Dot(new Vector2(MathF.Sin(a0), -MathF.Cos(a0))); Snaps++;
                    _omega = v.Dot(new Vector2(MathF.Cos(a0), MathF.Sin(a0))) / CordFull;
                    _len = CordFull; _angle = SwingDeg;
                    _jerk = 1f; _dipVel += 0.35f * MathF.Max(0f, SnapSpeed); _twistVel += 2.5f;
                    Now = Phase.Swinging; _t = 0f; _ends = 0; _crossed = false; _rounding = false;
                }
                break;
            }
            case Phase.Swinging:
            {
                Follow(dt);
                _len = CordFull;
                float gl = GOverL;
                if (_rounding) { RoundStep(dt, gl); break; }
                // 380: IT SWINGS BY ITS OWN WEIGHT: pulled back toward straight down by the sine of its angle. (The speed first, then
                // the angle by the new speed: stepped so, a swing neither grows nor dies -- driven on paper, six passes of 1.900 s
                // each, each to 58.00 degrees.)
                float was = _angle, a = Mathf.DegToRad(_angle), full = Mathf.DegToRad(SwingDeg);
                _omega -= gl * MathF.Sin(a) * dt;
                // (what a pendulum loses the block gives back: on its way DOWN its speed is eased to what a full swing has at that
                // angle -- after its going round, which it comes off lower and slower than a full swing, and after the snap)
                if (_omega * a < 0f)
                {
                    float ideal = MathF.Sqrt(MathF.Max(0f, 2f * gl * (MathF.Cos(a) - MathF.Cos(full))));
                    _omega = MathF.Sign(_omega) * Mathf.Lerp(MathF.Abs(_omega), ideal, 1f - MathF.Exp(-5f * dt));
                }
                a += _omega * dt;
                _angle = Mathf.RadToDeg(a);
                if (!_crossed && was != 0f && MathF.Sign(_angle) != MathF.Sign(was))   // through the bottom: a pass
                {
                    _crossed = true;
                    if (Passes < Swings)
                    {
                        Passes++;
                        if (Boss != null && IsInstanceValid(Boss)) Boss.HangPassed(this);
                    }
                }
                else if (_crossed && _omega * _angle <= 0f)                           // it has stopped rising: the top of its swing, the end of a pass
                {
                    _crossed = false; _ends++;
                    _angle = MathF.Sign(_angle) * SwingDeg; _omega = 0f;             // (a hair's width, at the most: what the stepping left)
                    if (_ends >= Swings) { Now = Phase.Back; _t = 0f; _lenFrom = _len; _angleFrom = _angle; _jerk = 1f; }
                    else Aim();                                                    // (370: the line of the next one, and round to it)
                }
                break;
            }
            case Phase.Back:
            {
                float k = Mathf.Clamp(_t / BackSeconds, 0f, 1f), e = k * k;
                _len = Mathf.Lerp(_lenFrom, CordShort, e); _angle = Mathf.Lerp(_angleFrom, 0f, e);
                if (k >= 1f) { Hang(); Place(1f, dt); Burst(); return; }
                break;
            }
        }
        if (Now != Phase.Flying) Hang();
        Place(size, dt);
        if (Now == Phase.Out || Now == Phase.Swinging) Catch(dt);
        if (Now == Phase.Swinging && !_rounding && LineAtBoss) StrikeBoss();
    }

    /// <summary>372: on a pass chosen through him the head MEETS PETEY -- its middle within StrikeRadius of his, anywhere from his feet
    /// to his crown, while he is in the air and may be struck (SmsPeteyCaveBoss.HangMayStrike). He is told which way it was
    /// going (he goes over that way); head and block burst there.</summary>
    private void StrikeBoss()
    {
        if (Boss == null || !IsInstanceValid(Boss) || !Boss.HangMayStrike) return;
        Vector3 b = Boss.GlobalPosition;
        float flat = new Vector2(_headAt.X - b.X, _headAt.Z - b.Z).Length(), over = _headAt.Y - b.Y;
        if (flat > StrikeRadius || over < -HeadRadius || over > BossTall) return;
        Vector3 way = _headAt - _headWas; way.Y = 0f;
        way = way.LengthSquared() > 1e-6f ? way.Normalized() : Way;
        Struck = true;
        Boss.HangStruck(this, _headAt, way);
        Burst();
    }

    /// <summary>The block drifts after Mario over the sand, inside its room. 370: the line of a pass does not turn as it goes (it
    /// is chosen at the top of the swing: Aim) -- but it GIVES WAY TO PETEY. The spot under the block, which the head's lowest
    /// point is over, comes no nearer him than BossClear; and as the block drifts toward him a line that would now bring the
    /// swing within BossClear of him is turned aside by the least it takes, pass or no pass. (Driven: chosen clear of him, a
    /// line drifted with the block -- 4.5 m a second, after a Mario the head had thrown -- until the head went by a metre
    /// from Petey's middle.)</summary>
    private void Follow(float dt)
    {
        if (Mario != null && IsInstanceValid(Mario))
        {
            Vector3 to = InRoom(Mario.GlobalPosition);
            if (Boss != null && IsInstanceValid(Boss))
            {
                Vector3 off = to - Boss.GlobalPosition; off.Y = 0f;
                float far = off.Length();
                if (far < BossClear)
                {
                    Vector3 away = off;
                    if (far <= 0.1f) { away = _foot - Boss.GlobalPosition; away.Y = 0f; }     // (Mario right under him: the way the block is from him)
                    Vector3 out_ = away.LengthSquared() > 1e-4f ? away.Normalized() : Vector3.Forward;
                    to = InRoom(new Vector3(Boss.GlobalPosition.X, FloorY, Boss.GlobalPosition.Z) + out_ * BossClear);
                }
            }
            _foot = _foot.MoveToward(to, FollowSpeed * dt);
        }
        // (372: a line chosen through him does not give way to him, while he may be struck: it is meant for him)
        if (LineAtBoss && Boss != null && IsInstanceValid(Boss) && Boss.HangMayStrike) return;
        float keep = ClearOfBoss(_lineYaw, out bool turned);
        if (!turned) return;
        float d = Mathf.Wrap(keep - _lineYaw, -180f, 180f);
        if (d > 90f) d -= 180f; else if (d < -90f) d += 180f;
        _lineYaw = Mathf.Wrap(_lineYaw + d, 0f, 360f);
        if (_rounding) _roundBy += d; else _yaw = Mathf.Wrap(_yaw + d, 0f, 360f);
        GaveWay += MathF.Abs(d);
    }

    /// <summary>370, at the top of its swing: THE LINE OF ITS NEXT PASS. Through the spot under the block and where Mario stands now
    /// -- it comes at him, from whatever side he is on; with him under the block, a step round from the line before. Never
    /// through Petey (ClearOfBoss). The head is at one end of its old line: it goes round to the nearer end of the new one, a
    /// quarter turn at the most, before it comes down (Rounding) -- unless Petey hovers in that way round (PastBoss): then it
    /// goes the other way round, the long way, to the line's other end.</summary>
    private void Aim()
    {
        float want = _lineYaw + StepDeg;
        AimedAtMario = false; AimOff = -1f;
        bool live = Mario != null && IsInstanceValid(Mario);
        Vector3 to = live ? Mario.GlobalPosition - _foot : Vector3.Zero;
        to.Y = 0f;
        if (live && to.Length() > AimBeyond) { want = Mathf.RadToDeg(MathF.Atan2(to.X, to.Z)); AimedAtMario = true; }
        // 372: a line aimed at Mario that has Petey on it, on Mario's side of the block and within the head's reach, is LEFT
        // THROUGH HIM: led into him, the head strikes him out of the air. (Only such a line: one that steps round, or has him
        // behind the block from Mario, is turned aside for him as before -- it is not to knock him down by luck.)
        bool atBoss = AimedAtMario && BossOnLine(want);
        bool turned = false;
        if (!atBoss) want = ClearOfBoss(want, out turned);
        TurnedForBoss = turned; LineAtBoss = atBoss;
        _lineYaw = Mathf.Wrap(want, 0f, 360f);
        Aims++;
        if (live) AimOff = MathF.Abs(to.X * Line.Z - to.Z * Line.X);
        float end = _angle >= 0f ? _yaw : _yaw + 180f;          // (where the head hangs now, round from the block)
        float d;
        if (atBoss) d = Mathf.Wrap(_lineYaw + 180f - end, -180f, 180f);   // (to the end AWAY from Mario and him: it comes down at them)
        else
        {
            d = Mathf.Wrap(_lineYaw - end, -180f, 180f);
            if (d > 90f) d -= 180f; else if (d < -90f) d += 180f;   // (a line has two ends: the nearer)
        }
        if (MathF.Abs(d) >= 1.5f && PastBoss(end, d)) { d -= MathF.Sign(d) * (atBoss ? 360f : 180f); LongWays++; }   // (Petey is in that way: the other way round)
        LastRoundDeg = d;
        if (MathF.Abs(d) < 1.5f) { _yaw = Mathf.Wrap(_yaw + d, 0f, 360f); return; }
        _rounding = true; _roundFrom = _yaw; _roundBy = d; _roundGone = 0f; _roundRate = 0f;
        _twistVel += MathF.Sign(d) * 3.5f;                       // (380: sent round, it twists on its cord)
        Rounds++;
    }

    /// <summary>380, ITS GOING ROUND at the top of its swing, a frame of it: AS A WHIRLED BALL GOES ROUND. A weight on a cord hangs
    /// level at one angle only when it goes round at one rate -- the square root of (what pulls it down over the cord's length,
    /// over the cosine of the angle): WhirlDegPerSecond. It gets up to that rate in RoundRamp and comes down from it in as long
    /// (the block whips it round and checks it), stopping on the end of its next pass's line. And while it goes round slower
    /// than that it SAGS: its angle is moved, as in its swing, by its weight -- against what its going round lifts it by. It
    /// comes off its going round some degrees lower than the top of its swing and already falling, and its swing takes it
    /// from there.</summary>
    private void RoundStep(float dt, float gl)
    {
        float whirl = WhirlDegPerSecond, acc = whirl / MathF.Max(0.02f, RoundRamp);
        float left = MathF.Abs(_roundBy) - MathF.Abs(_roundGone);
        if (left <= _roundRate * _roundRate / (2f * acc) + 0.01f) _roundRate = MathF.Max(0f, _roundRate - acc * dt);
        else _roundRate = MathF.Min(whirl, _roundRate + acc * dt);
        float step = MathF.Min(left, MathF.Max(_roundRate, 0.06f * whirl) * dt);        // (it never stalls short of its line)
        _roundGone += MathF.Sign(_roundBy) * step;
        _yaw = Mathf.Wrap(_roundFrom + _roundGone, 0f, 360f);
        float side = _angle >= 0f ? 1f : -1f, a = Mathf.DegToRad(MathF.Abs(_angle)), w = _omega * side, rate = Mathf.DegToRad(_roundRate);
        w += (MathF.Sin(a) * MathF.Cos(a) * rate * rate - gl * MathF.Sin(a)) * dt;
        a += w * dt;
        // (no lower than two thirds of its swing, no higher than a little over it: it is going round, not swinging)
        float lo = Mathf.DegToRad(0.66f * SwingDeg), hi = Mathf.DegToRad(SwingDeg + 4f);
        if (a < lo) { a = lo; w = MathF.Max(w, 0f); } else if (a > hi) { a = hi; w = MathF.Min(w, 0f); }
        _angle = side * Mathf.RadToDeg(a); _omega = side * w;
        if (left - step > 0.01f) return;
        _rounding = false; _roundRate = 0f;
        _yaw = Mathf.Wrap(_roundFrom + _roundBy, 0f, 360f);
    }

    /// <summary>372: whether a line aimed at Mario, <paramref name="yaw"/> round from the block, has PETEY ON IT where the head can
    /// strike him: he may be struck now, he is on Mario's side of the block, no farther along the line than the head
    /// reaches, and no farther to the side of it than the head's middle has to come to his.</summary>
    private bool BossOnLine(float yaw)
    {
        if (Boss == null || !IsInstanceValid(Boss) || !Boss.HangMayStrike) return false;
        Vector3 p = Boss.GlobalPosition - _foot; p.Y = 0f;
        var l = new Vector3(MathF.Sin(Mathf.DegToRad(yaw)), 0f, MathF.Cos(Mathf.DegToRad(yaw)));
        float along = p.Dot(l), beside = MathF.Abs(p.X * l.Z - p.Z * l.X);
        return along > 0f && beside < StrikeRadius && along < CordFull * MathF.Sin(Mathf.DegToRad(SwingDeg)) + StrikeRadius;
    }

    /// <summary>370: whether the head, going round at the top of its swing from <paramref name="end"/> (where it hangs now, degrees
    /// round from the block) by <paramref name="by"/> degrees, would go PAST PETEY: he hovers that way round, and near enough
    /// the ring it goes round on (the tongue's reach to the side at the top of its swing) for it to come within BossClear of
    /// him. Both ends of a way round are ends of lines kept clear of him, so he is either between them or well aside. (Driven,
    /// before this was asked: a step round from a line 25 degrees to one side of him to a line 35 degrees to his other side
    /// took the head round through him, a metre from his middle.)</summary>
    private bool PastBoss(float end, float by)
    {
        if (Boss == null || !IsInstanceValid(Boss)) return false;
        Vector3 p = Boss.GlobalPosition - _foot; p.Y = 0f;
        float far = p.Length(), ring = CordFull * MathF.Sin(Mathf.DegToRad(SwingDeg));
        if (MathF.Abs(far - ring) >= BossClear) return false;
        float toHim = Mathf.Wrap(Mathf.RadToDeg(MathF.Atan2(p.X, p.Z)) - end, -180f, 180f);
        return by > 0f ? toHim > 0f && toHim < by : toHim < 0f && toHim > by;
    }

    /// <summary>370: the line <paramref name="yaw"/> round, turned aside by the least it takes for the head's whole swing along it
    /// to stay BossClear from Petey's middle (he hovers within its reach, and it is not to go through him). Right by him that is
    /// across the way from him to the block, as 362 had every pass.</summary>
    private float ClearOfBoss(float yaw, out bool turned)
    {
        turned = false;
        if (Boss == null || !IsInstanceValid(Boss)) return yaw;
        Vector3 p = Boss.GlobalPosition - _foot; p.Y = 0f;
        float far = p.Length(), reach = CordFull * MathF.Sin(Mathf.DegToRad(SwingDeg)) + HeadRadius;
        if (far < 0.5f || far > reach + BossClear) return yaw;
        float toHim = Mathf.RadToDeg(MathF.Atan2(p.X, p.Z));
        float off = Mathf.Wrap(yaw - toHim, -180f, 180f);
        if (off > 90f) off -= 180f; else if (off < -90f) off += 180f;             // (the line's angle from the way to him)
        float least = far <= BossClear ? 90f : Mathf.RadToDeg(MathF.Asin(BossClear / far));
        if (MathF.Abs(off) >= least) return yaw;
        turned = true;
        return toHim + (off >= 0f ? least : -least);
    }

    private Vector3 InRoom(Vector3 p)
    {
        var d = new Vector2(p.X - RoomCentre.X, p.Z - RoomCentre.Z);
        if (d.Length() > Room) d = d.Normalized() * Room;
        return new Vector3(RoomCentre.X + d.X, FloorY, RoomCentre.Z + d.Y);
    }

    /// <summary>Where the block and the head are, from the spot under the block, the tongue's length and its angle.</summary>
    private void Hang()
    {
        _blockAt = Pivot + Vector3.Up * (0.5f * BlockSize);
        float a = Mathf.DegToRad(_angle);
        _headAt = Pivot + Way * (_len * MathF.Sin(a)) + Vector3.Down * (_len * MathF.Cos(a));
    }

    /// <summary>The block, the head, the tongue between them and the mark on the sand are put where they are.</summary>
    private void Place(float size, float dt)
    {
        bool hangs = Now == Phase.Out || Now == Phase.Swinging || Now == Phase.Back;
        int n = RopePieces;
        // ---- 380: how hard the head pulls on its cord (0 = as at the top of a full swing, 1 = as at its bottom: its weight along
        // the cord, and what its swinging and its going round add), and the snap's jerk dying away
        float gl = GOverL, full = Mathf.DegToRad(SwingDeg), a = Mathf.DegToRad(_angle);
        if (Now == Phase.Swinging)
        {
            float round = _rounding ? Mathf.DegToRad(_roundRate) * MathF.Sin(MathF.Abs(a)) : 0f;
            float pull = gl * MathF.Cos(a) + _omega * _omega + round * round, pullLeast = gl * MathF.Cos(full), pullMost = gl * (3f - 2f * MathF.Cos(full));
            _taut = Mathf.Clamp((pull - pullLeast) / MathF.Max(1e-4f, pullMost - pullLeast), 0f, 1f);
        }
        else _taut = Now == Phase.Back ? 1f : 0f;
        _jerk = MathF.Max(0f, _jerk - dt / 0.35f);
        // ---- THE BLOCK FEELS IT: pulled toward the head by the cord -- it dips that way, and its top leans away from it (the cord
        // pulls at its underside) -- on a spring of its own
        Vector3 toHead = _headAt - Pivot;
        toHead = hangs && toHead.LengthSquared() > 0.01f ? toHead.Normalized() : Vector3.Down;
        if (dt > 0f)
        {
            float wantDip = hangs ? BlockDip * (0.2f + 0.8f * MathF.Max(_taut, _jerk)) : 0f;
            _dipVel += ((wantDip - _dip) * BlockSpring - _dipVel * BlockDamp) * dt;
            _dip = Mathf.Clamp(_dip + _dipVel * dt, -0.5f * BlockDip, 2f * BlockDip);
        }
        float turn = Now == Phase.Flying ? (1f - size) * 9f : 0f;
        Vector3 shown = _blockAt + toHead * _dip;
        float lean = Mathf.DegToRad(BlockTiltDeg) * Mathf.Clamp(_dip / BlockDip, -1f, 1.5f);
        Vector3 bUp = (Vector3.Up - new Vector3(toHead.X, 0f, toHead.Z) * MathF.Sin(lean)).Normalized(), axis = Vector3.Up.Cross(bUp);
        var turned = new Basis(Vector3.Up, Mathf.DegToRad(_yaw) + turn);
        if (axis.LengthSquared() > 1e-8f) turned = new Basis(axis.Normalized(), Vector3.Up.AngleTo(bUp)) * turned;
        _block.GlobalTransform = new Transform3D(turned.Scaled(Vector3.One * (size * BlockSize / BlockModelUnits)), shown);
        Vector3 top = shown - bUp * (0.5f * BlockSize * size), up = top - _headAt;
        _shownTop = top;
        float len = up.Length();
        // ---- ITS TONGUE IS A CORD: a little longer than the straight line -- least when the head pulls hardest -- and each of its
        // pieces goes its own way (RopeStep). Thrown out, it pays out ahead of the head and hangs loose until it snaps
        if (hangs && dt > 0f && len > 0.05f)
        {
            float slack = Mathf.Lerp(SlackLoose, SlackTight, MathF.Max(MathF.Sqrt(_taut), _jerk));
            float length = len * (1f + slack);
            if (Now == Phase.Out)
                length = MathF.Max(len * (1f + SlackTight), Mathf.Lerp(CordShort, CordFull * (1f + SlackLoose), MathF.Pow(Mathf.Clamp(_t / MathF.Max(0.05f, OutSeconds), 0f, 1f), 0.8f)));
            CordSlackNow = length / len - 1f;
            RopeStep(top, _headAt, length, dt);
        }
        else
        {
            for (int i = 0; i <= n; i++) _rope[i] = _ropeWas[i] = top.Lerp(_headAt, i / (float)n);
            _ropeSet = hangs; CordSlackNow = 0f;
        }
        float bow = 0f;
        if (len > 0.05f)
        {
            Vector3 along = up / len;
            for (int i = 1; i < n; i++) { Vector3 off = _rope[i] - _headAt; bow = MathF.Max(bow, (off - along * off.Dot(along)).Length()); }
        }
        CordBowNow = bow;
        // ---- ITS HEAD HANGS FROM THE CORD'S END by its mouth: it turns to the cord's last piece late, swings on past and settles;
        // and it twists about the cord
        Vector3 want = _rope[n - 1] - _rope[n];
        want = want.LengthSquared() > 1e-6f ? want.Normalized() : (len > 0.01f ? up / len : Vector3.Up);
        if (!_headSet || dt <= 0f || !hangs) { _headUp = want; _headUpVel = Vector3.Zero; _headSet = true; }
        else
        {
            _headUpVel += ((want - _headUp) * HeadSpring - _headUpVel * HeadDamp) * dt;
            _headUp = (_headUp + _headUpVel * dt).Normalized();
            _twistVel += (-TwistSpring * _twist - TwistDamp * _twistVel) * dt;
            _twist += _twistVel * dt;
        }
        Vector3 y = _headUp;
        Vector3 x = Way - y * Way.Dot(y);
        x = x.LengthSquared() > 1e-4f ? x.Normalized() : Vector3.Right;
        if (MathF.Abs(_twist) > 1e-4f) x = x.Rotated(y, _twist);
        _head.GlobalTransform = new Transform3D(new Basis(x, y, x.Cross(y)).Scaled(Vector3.One * (HeadRadius * size)), _headAt);
        // it chews on its tongue, wider as it comes down through the middle of its swing; its leaves lift in the wind of it
        float speed = (_headAt - _headWas).Length() * Engine.PhysicsTicksPerSecond;
        Pose(_head, 36f + 8f * MathF.Sin(_age * 13f) + MathF.Min(22f, speed * 1.1f), MathF.Min(34f, speed * 1.8f) + 5f * MathF.Sin(_age * 17f));
        _cord.Visible = len > 0.05f;
        if (_cord.Visible) DrawCord();
        bool marked = Now == Phase.Out || Now == Phase.Swinging;
        if (marked && (_mark == null || !IsInstanceValid(_mark))) _mark = SmsCaveSandFx.Blot(GetParent(), 0f);
        if (_mark == null || !IsInstanceValid(_mark)) return;
        _mark.Visible = marked;
        if (!marked) return;
        // (a long dark patch along the line of the swing: darker as the head comes down toward it. 370: along the line CHOSEN --
        // it swings round to the next pass's line the moment that is chosen, in an eighth of a second, while the head is still
        // going round to it up at the top of its swing)
        float md = Mathf.Wrap(_lineYaw - _markYaw, -180f, 180f);
        if (md > 90f) md -= 180f; else if (md < -90f) md += 180f;
        float most = MarkTurnDegPerSecond / Engine.PhysicsTicksPerSecond;
        _markYaw = Mathf.Wrap(_markYaw + Mathf.Clamp(md, -most, most), 0f, 360f);
        var turnTo = new Basis(Vector3.Up, Mathf.DegToRad(_markYaw));
        float near = 1f - MathF.Abs(_angle) / MathF.Max(1f, SwingDeg), grown = Now == Phase.Out ? Mathf.Clamp(_t / MathF.Max(0.05f, OutSeconds), 0f, 1f) : 1f;
        _mark.GlobalTransform = new Transform3D(new Basis(turnTo.X * (2f * (HurtRadius + 0.2f) / SmsCaveSandFx.BlotEdge), turnTo.Y,
            turnTo.Z * (2f * LaneHalf / SmsCaveSandFx.BlotEdge * (0.4f + 0.6f * grown))), new Vector3(_foot.X, FloorY + SmsCaveSandFx.BlotLift, _foot.Z));
        SmsCaveSandFx.BlotAlpha(_mark, (0.7f + 0.25f * near) * grown);
    }

    /// <summary>380, THE CORD, a frame of it: a string of RopePieces pieces from <paramref name="top"/> (where it is stuck under the
    /// block) to <paramref name="end"/> (the head), <paramref name="length"/> long in all. Its two ends are where the block and
    /// the head are; each piece between goes on the way it was going (less its drag), falls by its own weight, and is then
    /// pulled back to its length from its neighbours, RopeRounds times -- pulled, never pushed: a cord. So it lags the head,
    /// bows, whips round after it and straightens as the head pulls.</summary>
    private void RopeStep(Vector3 top, Vector3 end, float length, float dt)
    {
        int n = RopePieces;
        if (!_ropeSet)
        {
            for (int i = 0; i <= n; i++) _rope[i] = _ropeWas[i] = top.Lerp(end, i / (float)n);
            _ropeSet = true;
        }
        float piece = length / n;
        Vector3 fall = Vector3.Down * (RopeWeight * dt * dt);
        for (int i = 1; i < n; i++)
        {
            Vector3 p = _rope[i], go = (p - _ropeWas[i]) * RopeDrag;
            _ropeWas[i] = p;
            _rope[i] = p + go + fall;
        }
        _rope[0] = top; _rope[n] = end;
        for (int round = 0; round < RopeRounds; round++)
            for (int i = 0; i < n; i++)
            {
                Vector3 d = _rope[i + 1] - _rope[i];
                float far = d.Length();
                if (far <= piece || far < 1e-5f) continue;
                Vector3 fix = d * ((far - piece) / far);
                if (i == 0) { if (n > 1) _rope[1] -= fix; }
                else if (i + 1 == n) _rope[i] += fix;
                else { _rope[i] += fix * 0.5f; _rope[i + 1] -= fix * 0.5f; }
            }
    }

    /// <summary>380: the cord drawn, one tube through its pieces (made again each frame; its points are in the cave's own space).
    /// A little thicker where it is stuck to the block than at the head's mouth. Its rings are carried from piece to piece
    /// without turning about the cord, so the tube does not twist on itself where the cord bends.</summary>
    private void DrawCord()
    {
        int n = RopePieces;
        const int sides = 8;
        Vector3 first = _rope[1] - _rope[0];
        first = first.LengthSquared() > 1e-8f ? first.Normalized() : Vector3.Down;
        Vector3 u = first.Cross(MathF.Abs(first.Y) < 0.95f ? Vector3.Up : Vector3.Right).Normalized();
        for (int i = 0; i <= n; i++)
        {
            Vector3 t = i == 0 ? _rope[1] - _rope[0] : i == n ? _rope[n] - _rope[n - 1] : _rope[i + 1] - _rope[i - 1];
            t = t.LengthSquared() > 1e-8f ? t.Normalized() : first;
            u -= t * u.Dot(t);
            u = u.LengthSquared() > 1e-8f ? u.Normalized() : t.Cross(MathF.Abs(t.Y) < 0.95f ? Vector3.Up : Vector3.Right).Normalized();
            _ringU[i] = u; _ringV[i] = t.Cross(u);
        }
        _cordMesh.ClearSurfaces();
        _cordMesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
        for (int i = 0; i < n; i++)
        {
            float r0 = CordThick * (1.15f - 0.3f * i / n), r1 = CordThick * (1.15f - 0.3f * (i + 1) / n);
            for (int s = 0; s < sides; s++)
            {
                float a0 = MathF.Tau * s / sides, a1 = MathF.Tau * (s + 1) / sides;
                Vector3 n00 = _ringU[i] * MathF.Cos(a0) + _ringV[i] * MathF.Sin(a0), n01 = _ringU[i] * MathF.Cos(a1) + _ringV[i] * MathF.Sin(a1);
                Vector3 n10 = _ringU[i + 1] * MathF.Cos(a0) + _ringV[i + 1] * MathF.Sin(a0), n11 = _ringU[i + 1] * MathF.Cos(a1) + _ringV[i + 1] * MathF.Sin(a1);
                Vector3 p00 = _rope[i] + n00 * r0, p01 = _rope[i] + n01 * r0, p10 = _rope[i + 1] + n10 * r1, p11 = _rope[i + 1] + n11 * r1;
                _cordMesh.SurfaceSetNormal(n00); _cordMesh.SurfaceAddVertex(p00);
                _cordMesh.SurfaceSetNormal(n10); _cordMesh.SurfaceAddVertex(p10);
                _cordMesh.SurfaceSetNormal(n01); _cordMesh.SurfaceAddVertex(p01);
                _cordMesh.SurfaceSetNormal(n01); _cordMesh.SurfaceAddVertex(p01);
                _cordMesh.SurfaceSetNormal(n10); _cordMesh.SurfaceAddVertex(p10);
                _cordMesh.SurfaceSetNormal(n11); _cordMesh.SurfaceAddVertex(p11);
            }
        }
        _cordMesh.SurfaceEnd();
    }

    /// <summary>The head meets Mario: his body (from his feet to MarioTall over them) within HurtRadius of its middle. He is hurt
    /// and thrown the way it is going.</summary>
    private void Catch(float dt)
    {
        if (Mario == null || !IsInstanceValid(Mario)) return;
        if (Mario.stateOfMario == Mario.MarioState.hurt || Mario.stateOfMario == Mario.MarioState.dead) return;
        Vector3 m = Mario.GlobalPosition;
        var nearest = new Vector3(m.X, Mathf.Clamp(_headAt.Y, m.Y, m.Y + MarioTall), m.Z);
        if ((nearest - _headAt).Length() > HurtRadius) return;
        Vector3 way = _headAt - _headWas; way.Y = 0f;
        way = way.LengthSquared() > 1e-6f ? way.Normalized() : Way;
        int hp = Mario.SmsHP;
        Mario.TakeDamage(m - way, Mario.SmsDamageProfile.EnemyCommon);
        if (Mario.SmsHP >= hp) return;                          // (he cannot be hurt just now -- a hit a moment ago: it goes by him)
        Hits++;
        _twistVel += 4f; _dipVel += 1.6f; _headUpVel -= way * 2.2f;      // (380: it feels what it has met: it twists on its cord, rocks back, and the block is jerked)
        Mario.SmsThrowMario(way + Vector3.Up * 0.7f, ThrowSpeed, Boss);
        if (Boss != null && IsInstanceValid(Boss)) Boss.HangHit(this, m);
    }

    /// <summary>Block and head burst: splinters of the block's wood, and the head's own red and white.</summary>
    private void Burst()
    {
        Now = Phase.Gone;
        Node parent = GetParent();
        if (parent != null)
        {
            SmsCaveSandFx.Burst(parent, _blockAt, 0.55f + 0.3f * BlockSize, 60, WoodDark, WoodPale, false, 2.2f);
            SmsCaveSandFx.Burst(parent, _headAt, 0.4f + 0.4f * HeadRadius, 40, RedDeep, White, false, 1.8f);
        }
        if (Boss != null && IsInstanceValid(Boss)) Boss.HangEnded(this);
        if (_mark != null && IsInstanceValid(_mark)) _mark.QueueFree();
        _mark = null;
        QueueFree();
    }

    public override void _ExitTree()
    {
        if (_mark != null && IsInstanceValid(_mark)) _mark.QueueFree();   // (the level left with it still hanging)
    }
}
