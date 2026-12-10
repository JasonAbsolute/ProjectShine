using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// SMS 326: the PAINTING TRAP's PICTURE FRAME -- the thing itself, made here (<see cref="SmsUltimatePainting"/> brings them out, holds them and
/// throws them). Jaysonn: "can you make sure all the graphics your making with the attacks look good? Like making sure the painting frame
/// has nice graphics on it? Like the oriole graphics giving a little glow maybe?" 322's frame was four plain gold bars with a round boss
/// at each corner. This one is a gilded frame:
///   its BARS are a moulding, not a box -- from its outside in: a round rope edge, a broad swelling band, a row of pearls, and a lip that
///     falls to the picture. PaintingFrame.gdshader carves them (the rope's twist, eggs and darts along the band, the pearls) and lights
///     the gold by where the camera is, so it reads as gold in the arena's low light; the picture's own light lies on the inner edge,
///     brightest down by the picture;
///   its OUTER WALL is a moulding too, all the way round: a round bead at its middle with a hollow either side of it;
///   at each CORNER a block (a neck under a plate) with a rosette on it (a boss and eight petals), and a spray of leaves running out
///     along both bars from it;
///   at the MIDDLE of each bar a crest: a boss between two leaves;
///   and a soft GLOW round its outside (PaintingGlow.gdshader, a sheet at the frame's back that shows only outside its outline: a frame
///     lying on the floor throws it on the floor), with a glint that crosses the gold every few seconds.
/// It lies in its own X (its long side) and Z, its face its +Y, and is the same on both faces; its outline is exactly Long x Short -- no
/// ornament stands out past it (the rectangle lit on the floor is the frame's outline, and that is what catches Mario).
/// </summary>
public partial class SmsPaintingFrame : Node3D
{
    /// <summary>The frame's make, metres: how wide its bars are and how deep it is (the picture lies at its back).</summary>
    public const float Bar = 0.9f, Deep = 0.5f;
    private const string GoldShaderPath = "res://assets/Sms/Rematch/PaintingFrame.gdshader", GlowShaderPath = "res://assets/Sms/Rematch/PaintingGlow.gdshader";
    private const string CanvasShaderPath = "res://assets/Sms/Rematch/PaintingCanvas.gdshader", NoisePath = "res://assets/Sms/Rematch/Sky/lm_gaku_fire01.png";
    // (the moulding, metres: the fillets' height over the frame's middle, the corner block's, and where the broad band's middle runs from the outer edge)
    private const float Fillet = 0.19f, Block = 0.34f, BandMid = 0.45f;
    // (the outer wall, metres: its middle bead's radius -- and how deep the hollow over it is --, how high the hollow ends, and how far in
    // from the frame's outline a corner block's neck stands)
    private const float WallBead = 0.045f, WallHollowTop = 0.15f, Neck = 0.05f;
    /// <summary>How high the picture lies in the frame, metres from its middle (it lies at the frame's back).</summary>
    public const float PictureY = -Deep * 0.5f + 0.06f;

    /// <summary>Its size, metres (its long side and its short); its gold and the brighter gold of its lights; the picture's colour and how
    /// bright that is.</summary>
    public float Long { get; set; } = 10f;
    public float Short { get; set; } = 7f;
    public Color Gold { get; set; } = new Color(0.95f, 0.66f, 0.16f);
    public Color Trim { get; set; } = new Color(1f, 0.86f, 0.42f);
    public Color CanvasTint { get; set; } = new Color(0.5f, 0.14f, 0.82f);
    public float CanvasGlow { get; set; } = 1f;
    /// <summary>How deep the carving reads (0 = smooth gold), how bright the glint that crosses it is (0 = none), how bright the glow round
    /// its outside is (0 = none) and how far out that reaches, metres.</summary>
    public float Carving { get; set; } = 1f;
    public float Sheen { get; set; } = 1f;
    public float Glow { get; set; } = 1f;
    public float GlowReach { get; set; } = 1.3f;
    /// <summary>What frames of one make share (left null: made here, for this one alone): the gold's mesh and material, the glow's.</summary>
    public ArrayMesh GoldMesh { get; set; }
    public Material GoldMaterial { get; set; }
    public Material GlowMaterial { get; set; }
    /// <summary>The picture's own material (its flash is set on it as it catches Mario); null with no shader for it.</summary>
    public ShaderMaterial Canvas { get; private set; }

    /// <summary>The frame put together: the gold, the picture lying at its back (seen from both sides), the glow round it. It throws no shadow:
    /// the light is low, and its shadow lay well to one side of where it was going to land.</summary>
    public void Build()
    {
        GoldMesh ??= BuildGold(Long, Short);
        GoldMaterial ??= MakeGold(Long, Short, Gold, Trim, CanvasTint, Carving, Sheen);
        AddChild(new MeshInstance3D { Name = "Gold", Mesh = GoldMesh, MaterialOverride = GoldMaterial, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        Vector2 size = new(Long - 2f * Bar + 0.06f, Short - 2f * Bar + 0.06f);
        var picture = new MeshInstance3D { Name = "Picture", Mesh = new QuadMesh { Size = size, Orientation = PlaneMesh.OrientationEnum.Y }, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        var shader = ResourceLoader.Exists(CanvasShaderPath) ? GD.Load<Shader>(CanvasShaderPath) : null;
        if (shader != null)
        {
            Canvas = new ShaderMaterial { Shader = shader };
            Canvas.SetShaderParameter("noise_tex", ResourceLoader.Exists(NoisePath) ? GD.Load<Texture2D>(NoisePath) : null);
            Canvas.SetShaderParameter("tint", new Vector3(CanvasTint.R, CanvasTint.G, CanvasTint.B)); Canvas.SetShaderParameter("size_m", size);
            Canvas.SetShaderParameter("glow", Mathf.Max(0.1f, CanvasGlow)); Canvas.SetShaderParameter("flash", 0f);
            picture.MaterialOverride = Canvas;
        }
        else picture.MaterialOverride = new StandardMaterial3D { ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, CullMode = BaseMaterial3D.CullModeEnum.Disabled, AlbedoColor = CanvasTint };
        AddChild(picture);
        picture.Position = new Vector3(0f, PictureY, 0f);
        if (Glow > 0.01f)
        {
            float reach = Mathf.Clamp(GlowReach, 0.3f, 4f);
            GlowMaterial ??= MakeGlow(Long, Short, reach, Trim, CanvasTint, Glow);
            if (GlowMaterial != null)
            {
                // (it lies at the frame's BACK, not at its middle: a frame on the floor throws its glow on the floor, and its own outer wall
                // stands in front of the glow -- at the frame's middle the glow lay over the lower half of that wall and washed it out)
                var glow = new MeshInstance3D { Name = "Glow", Mesh = new QuadMesh { Size = new Vector2(Long + 2f * reach, Short + 2f * reach), Orientation = PlaneMesh.OrientationEnum.Y }, MaterialOverride = GlowMaterial, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
                AddChild(glow);
                glow.Position = new Vector3(0f, -Deep * 0.5f + 0.03f, 0f);
            }
        }
    }

    /// <summary>The gold's material: the carving and the gold's own light (PaintingFrame.gdshader); with no shader, plain shining gold.</summary>
    public static Material MakeGold(float w, float h, Color gold, Color trim, Color canvas, float carving, float sheen)
    {
        var shader = ResourceLoader.Exists(GoldShaderPath) ? GD.Load<Shader>(GoldShaderPath) : null;
        if (shader == null)
        {
            GD.PushWarning($"[SMS painting frame] no {GoldShaderPath} -- the frames are plain gold");
            return new StandardMaterial3D { AlbedoColor = gold, Metallic = 0.4f, Roughness = 0.36f, MetallicSpecular = 0.7f, EmissionEnabled = true, Emission = gold, EmissionEnergyMultiplier = 0.4f, CullMode = BaseMaterial3D.CullModeEnum.Disabled };
        }
        var mat = new ShaderMaterial { Shader = shader };
        mat.SetShaderParameter("gold", new Vector3(gold.R, gold.G, gold.B)); mat.SetShaderParameter("trim", new Vector3(trim.R, trim.G, trim.B));
        mat.SetShaderParameter("inner_tint", new Vector3(canvas.R, canvas.G, canvas.B));
        mat.SetShaderParameter("carving", Mathf.Clamp(carving, 0f, 2f)); mat.SetShaderParameter("sheen", Mathf.Clamp(sheen, 0f, 3f));
        mat.SetShaderParameter("half_m", new Vector2(w * 0.5f, h * 0.5f)); mat.SetShaderParameter("picture_y", PictureY);
        return mat;
    }
    /// <summary>The glow's material (PaintingGlow.gdshader); null with no shader for it (no glow then).</summary>
    public static Material MakeGlow(float w, float h, float reach, Color trim, Color canvas, float strength)
    {
        var shader = ResourceLoader.Exists(GlowShaderPath) ? GD.Load<Shader>(GlowShaderPath) : null;
        if (shader == null) { GD.PushWarning($"[SMS painting frame] no {GlowShaderPath} -- the frames have no glow"); return null; }
        var mat = new ShaderMaterial { Shader = shader, RenderPriority = 1 };
        mat.SetShaderParameter("half_m", new Vector2(w * 0.5f, h * 0.5f)); mat.SetShaderParameter("reach", reach);
        mat.SetShaderParameter("color_a", new Vector3(trim.R, trim.G, trim.B)); mat.SetShaderParameter("color_b", new Vector3(canvas.R, canvas.G, canvas.B));
        mat.SetShaderParameter("strength", Mathf.Clamp(strength, 0f, 3f));
        return mat;
    }

    // ---- the gold's mesh ----
    /// <summary>A corner of the mesh: where, its normal, its place on a bar's face (UV: metres along the bar from its middle, and across it
    /// 0 at its outer edge to 1 at its inner) and what it is (COLOR: red 1 = a bar's carved face; green = how much of the picture's light
    /// lies on it, 1 at the inner edge).</summary>
    private readonly struct V
    {
        public readonly Vector3 P, N; public readonly Vector2 Uv; public readonly Color C;
        public V(Vector3 p, Vector3 n, Vector2 uv, Color c) { P = p; N = n; Uv = uv; C = c; }
    }
    private static void Tri(SurfaceTool st, in V a, in V b, in V c)
    {
        st.SetColor(a.C); st.SetUV(a.Uv); st.SetNormal(a.N); st.AddVertex(a.P);
        st.SetColor(b.C); st.SetUV(b.Uv); st.SetNormal(b.N); st.AddVertex(b.P);
        st.SetColor(c.C); st.SetUV(c.Uv); st.SetNormal(c.N); st.AddVertex(c.P);
    }
    private static void Quad(SurfaceTool st, in V a, in V b, in V c, in V d) { Tri(st, a, b, c); Tri(st, a, c, d); }
    private static readonly Color Plain = new(0f, 0f, 0f, 1f);

    /// <summary>A point of the moulding's section: how far in from the bar's outer edge and how high over the frame's middle, its normal in
    /// that section, whether it is carved, and how much of the picture's light lies on it.</summary>
    private readonly struct Pt
    {
        public readonly float O, Y, No, Ny, Carved, Inner;
        public Pt(float o, float y, float no, float ny, float carved, float inner) { O = o; Y = y; No = no; Ny = ny; Carved = carved; Inner = inner; }
    }
    private static Pt[] Line(float o0, float y0, float o1, float y1, float carved, float inner0 = 0f, float inner1 = 0f)
    {
        float d = MathF.Sqrt((o1 - o0) * (o1 - o0) + (y1 - y0) * (y1 - y0)), no = -(y1 - y0) / d, ny = (o1 - o0) / d;
        return new[] { new Pt(o0, y0, no, ny, carved, inner0), new Pt(o1, y1, no, ny, carved, inner1) };
    }
    private static Pt[] Arc(float co, float cy, float r, float deg0, float deg1, int steps, float carved)
    {
        var pts = new Pt[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float a = Mathf.DegToRad(Mathf.Lerp(deg0, deg1, i / (float)steps)), c = MathF.Cos(a), s = MathF.Sin(a);
            pts[i] = new Pt(co + r * c, cy + r * s, c, s, carved, 0f);
        }
        return pts;
    }
    /// <summary>A hollow scooped out of the outer wall: from `deep` in at the height `y0` out to the wall's face at `y1` (a quarter of an
    /// ellipse, its normals out of the gold: level at its foot, straight down under its top).</summary>
    private static Pt[] Hollow(float deep, float y0, float y1, int steps)
    {
        var pts = new Pt[steps + 1];
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps * MathF.PI * 0.5f, c = MathF.Cos(t), s = MathF.Sin(t), no = -c / deep, ny = -s / (y1 - y0), len = MathF.Sqrt(no * no + ny * ny);
            pts[i] = new Pt(deep * c, y0 + (y1 - y0) * s, no / len, ny / len, 0f, 0f);
        }
        return pts;
    }
    /// <summary>The OUTER WALL's section, from the frame's middle up: a round bead at its middle, a hollow over that, a fillet under the
    /// rope, and the ledge the corner blocks' necks stand on (along the bars it lies under the rope, unseen). It runs all the way round
    /// the frame, through its corners; nothing of it stands out past the frame's outline.</summary>
    private static List<Pt[]> Wall() => new()
    {
        Arc(WallBead, 0f, WallBead, 180f, 90f, 5, 0f),
        Hollow(WallBead, WallBead, WallHollowTop, 6),
        Line(0f, WallHollowTop, 0f, Fillet, 0f),
        Line(0f, Fillet, Neck + 0.01f, Fillet, 0f),
    };
    /// <summary>A bar's MOULDING, its section from the bar's outer edge in: the rope edge, a fillet, the broad band, a fillet, the row of
    /// pearls, the lip, the wall down to the picture.</summary>
    private static List<Pt[]> Moulding()
    {
        // (the broad band: an arc on a 0.44 m chord standing 0.14 m over the fillets)
        const float chord = 0.44f, rise = 0.14f;
        float r = (chord * chord * 0.25f + rise * rise) / (2f * rise), half = Mathf.RadToDeg(MathF.Asin(chord * 0.5f / r));
        return new List<Pt[]>
        {
            Arc(0.09f, Fillet, 0.09f, 180f, 0f, 8, 1f),
            Line(0.18f, Fillet, 0.23f, Fillet, 1f),
            Arc(BandMid, Fillet + rise - r, r, 90f + half, 90f - half, 10, 1f),
            Line(0.67f, Fillet, 0.72f, Fillet, 1f),
            Arc(0.79f, Fillet, 0.07f, 180f, 0f, 6, 1f),
            Line(0.86f, Fillet, Bar, 0.12f, 0f, 0.5f, 1f),
            Line(Bar, 0.12f, Bar, 0f, 0f, 1f, 1f),
        };
    }
    /// <summary>A section run along one side of the frame, on both faces. `inward`: the way from the side's outer edge to its inner;
    /// `along`: the way it runs; `edge`: how far its outer edge is from the frame's middle; `half`: half its length. `mitre`: its ends are
    /// cut on the corner's slant (each point of the section stops as far short of the end as it lies in from the edge), so two sides
    /// meet in a clean corner -- the outer wall; not mitred: its ends are cut square and shut -- a bar's moulding, between two blocks.</summary>
    private static void BarOf(SurfaceTool st, List<Pt[]> section, Vector3 inward, Vector3 along, float edge, float half, bool mitre = false)
    {
        for (int face = -1; face <= 1; face += 2)
            foreach (var piece in section)
                for (int i = 0; i + 1 < piece.Length; i++)
                {
                    Pt p = piece[i], q = piece[i + 1];
                    V At(in Pt t, int end)
                    {
                        float s = end * (mitre ? half - t.O : half);
                        return new(inward * (t.O - edge) + along * s + Vector3.Up * (face * t.Y), (inward * t.No + Vector3.Up * (face * t.Ny)).Normalized(),
                            new Vector2(s, t.O / Bar), new Color(t.Carved, t.Inner, 0f, 1f));
                    }
                    Quad(st, At(p, -1), At(q, -1), At(q, 1), At(p, 1));
                }
        if (mitre) return;
        // its two ends shut (they stand a touch inside the corner blocks)
        for (int end = -1; end <= 1; end += 2)
            foreach (var piece in section)
                for (int i = 0; i + 1 < piece.Length; i++)
                {
                    Pt p = piece[i], q = piece[i + 1];
                    V At(in Pt t, int face) => new(inward * (t.O - edge) + along * (end * half) + Vector3.Up * (face * t.Y), along * end, Vector2.Zero, Plain);
                    Quad(st, At(p, 1), At(q, 1), At(q, -1), At(p, -1));
                }
    }
    /// <summary>A box of plain gold (the corner blocks).</summary>
    private static void BoxOf(SurfaceTool st, Vector3 c, Vector3 half)
    {
        for (int axis = 0; axis < 3; axis++)
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 n = Vector3.Zero; n[axis] = s;
                Vector3 u = Vector3.Zero, v = Vector3.Zero; u[(axis + 1) % 3] = half[(axis + 1) % 3]; v[(axis + 2) % 3] = half[(axis + 2) % 3];
                Vector3 m = c + n * half[axis];
                Quad(st, new V(m - u - v, n, Vector2.Zero, Plain), new V(m + u - v, n, Vector2.Zero, Plain), new V(m + u + v, n, Vector2.Zero, Plain), new V(m - u + v, n, Vector2.Zero, Plain));
            }
    }
    /// <summary>A dome of gold standing on the frame's face (a boss, a petal, a leaf): its foot's middle (the height given is over the
    /// frame's middle, on the face `face`), the way its length lies (root to tip), and its half length, half width and height. `taper`:
    /// how much narrower its tip is than its middle (under 0: wider). `leaf`: it is a leaf or a petal -- the shader cuts a rib and veins
    /// in it (its UV: -1..1 along it and across it).</summary>
    private static void Dome(SurfaceTool st, float x, float y, float z, int face, Vector3 lengthways, float halfLong, float halfWide, float height, int segs = 14, int rings = 4, float taper = 0f, bool leaf = false)
    {
        Vector3 c = new(x, face * y, z), d1 = lengthways.Normalized(), d2 = Vector3.Up.Cross(d1).Normalized(), up = Vector3.Up * face;
        Color what = leaf ? new Color(0f, 0f, 1f, 1f) : Plain;
        V At(int ring, int seg)
        {
            float phi = ring / (float)rings * MathF.PI * 0.5f, th = seg / (float)segs * MathF.Tau;
            float cp = MathF.Cos(phi), sp = MathF.Sin(phi), a = cp * MathF.Cos(th), b = cp * MathF.Sin(th), wide = halfWide * (1f - taper * a);
            return new V(c + d1 * (halfLong * a) + d2 * (wide * b) + up * (height * sp), (d1 * (a / halfLong) + d2 * (b / wide) + up * (sp / height)).Normalized(), new Vector2(a, b), what);
        }
        for (int ring = 0; ring < rings; ring++)
            for (int seg = 0; seg < segs; seg++)
                Quad(st, At(ring, seg), At(ring, seg + 1), At(ring + 1, seg + 1), At(ring + 1, seg));
    }

    /// <summary>The frame's gold, one mesh for every frame of a size: the four bars, the corner blocks with their rosettes and sprays of
    /// leaves, the crests.</summary>
    public static ArrayMesh BuildGold(float w, float h)
    {
        float hx = w * 0.5f, hz = h * 0.5f;
        var st = new SurfaceTool(); st.Begin(Mesh.PrimitiveType.Triangles);
        var wall = Wall(); var moulding = Moulding();
        // the outer wall: all the way round the frame (the sides: +Z, -Z, +X, -X), mitred at its corners
        BarOf(st, wall, Vector3.Forward, Vector3.Right, hz, hx, true);
        BarOf(st, wall, Vector3.Back, Vector3.Right, hz, hx, true);
        BarOf(st, wall, Vector3.Left, Vector3.Back, hx, hz, true);
        BarOf(st, wall, Vector3.Right, Vector3.Back, hx, hz, true);
        // the bars' mouldings: between the corner blocks, and a touch into them (a bar's end lying in a block's face would flicker with it)
        float longHalf = hx - Bar + 0.02f, shortHalf = hz - Bar + 0.02f;
        BarOf(st, moulding, Vector3.Forward, Vector3.Right, hz, longHalf);
        BarOf(st, moulding, Vector3.Back, Vector3.Right, hz, longHalf);
        BarOf(st, moulding, Vector3.Left, Vector3.Back, hx, shortHalf);
        BarOf(st, moulding, Vector3.Right, Vector3.Back, hx, shortHalf);
        for (int face = -1; face <= 1; face += 2)
        {
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    float cx = sx * (hx - Bar * 0.5f), cz = sz * (hz - Bar * 0.5f);
                    // the block: a neck under a plate. The plate is the frame's outline; the neck stands on the outer wall's ledge, a little
                    // in from the outline on the block's two outer sides, and level with the plate on the two the bars run into
                    if (face > 0) BoxOf(st, new Vector3(cx - sx * Neck * 0.5f, 0f, cz - sz * Neck * 0.5f), new Vector3((Bar - Neck) * 0.5f, Block - 0.09f, (Bar - Neck) * 0.5f));
                    BoxOf(st, new Vector3(cx, face * (Block - 0.045f), cz), new Vector3(Bar * 0.5f, 0.045f, Bar * 0.5f));
                    // the rosette: a boss and eight petals round it
                    Dome(st, cx, Block - 0.02f, cz, face, Vector3.Right, 0.19f, 0.19f, 0.2f);
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 dir = new(MathF.Cos(k * MathF.Tau / 8f), 0f, MathF.Sin(k * MathF.Tau / 8f));
                        Dome(st, cx + dir.X * 0.29f, Block - 0.02f, cz + dir.Z * 0.29f, face, dir, 0.155f, 0.1f, 0.1f, 10, 3, -0.3f, true);
                    }
                    // the sprays: out along both bars from the corner -- a leaf, a smaller leaf, a pearl
                    float bandZ = sz * (hz - BandMid), bandX = sx * (hx - BandMid);
                    Spray(st, face, new Vector3(cx, 0f, bandZ), new Vector3(-sx, 0f, 0f), Bar * 0.5f, 1f);
                    Spray(st, face, new Vector3(bandX, 0f, cz), new Vector3(0f, 0f, -sz), Bar * 0.5f, 0.86f);
                }
            // the crests: at the middle of each bar a boss between two leaves (and, on the long bars, a pearl beyond each)
            for (int s = -1; s <= 1; s += 2)
            {
                Crest(st, face, new Vector3(0f, 0f, s * (hz - BandMid)), Vector3.Right, true);
                Crest(st, face, new Vector3(s * (hx - BandMid), 0f, 0f), Vector3.Back, false);
            }
        }
        return st.Commit();
    }
    /// <summary>A spray of leaves on a bar's band, running `dir` from `from` (a point on the band's middle line, level with the corner's
    /// middle): it begins `clear` out (the corner block's half), `k`: its size.</summary>
    private static void Spray(SurfaceTool st, int face, Vector3 from, Vector3 dir, float clear, float k)
    {
        float at = clear + 0.46f * k;
        Vector3 p = from + dir * at;
        Dome(st, p.X, 0.255f, p.Z, face, dir, 0.44f * k, 0.17f, 0.135f, 16, 4, 0.42f, true);
        at += (0.44f + 0.2f) * k; p = from + dir * at;
        Dome(st, p.X, 0.262f, p.Z, face, dir, 0.27f * k, 0.13f, 0.105f, 12, 3, 0.42f, true);
        at += (0.27f + 0.13f) * k; p = from + dir * at;
        Dome(st, p.X, 0.285f, p.Z, face, dir, 0.095f, 0.095f, 0.085f, 10, 3);
    }
    private static void Crest(SurfaceTool st, int face, Vector3 at, Vector3 dir, bool pearls)
    {
        Dome(st, at.X, 0.265f, at.Z, face, dir, 0.25f, 0.19f, 0.17f);
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 p = at + dir * (s * 0.6f);
            Dome(st, p.X, 0.26f, p.Z, face, dir * s, 0.32f, 0.145f, 0.115f, 12, 3, 0.42f, true);
            if (!pearls) continue;
            p = at + dir * (s * 1.04f);
            Dome(st, p.X, 0.285f, p.Z, face, dir, 0.09f, 0.09f, 0.08f, 10, 3);
        }
    }
}
