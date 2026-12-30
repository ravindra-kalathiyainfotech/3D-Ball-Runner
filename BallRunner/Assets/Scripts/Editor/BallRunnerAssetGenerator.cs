using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using BallRunner.Collectibles;
using BallRunner.Core;
using BallRunner.Gameplay;
using BallRunner.Player;
using UnityEditor;
using UnityEngine;

namespace BallRunner.EditorTools
{
    /// <summary>
    /// AAA-style visual redesign asset pipeline for BALL RUNNER.
    /// Generates custom multi-part low-poly .obj meshes, crisp procedural PBR albedo/normal/emission
    /// textures (cobblestone, wood grain, armored ball panels, Voronoi water caustics, cliff strata),
    /// multi-material URP Lit shaders, and layered prefabs.
    /// </summary>
    public static class BallRunnerAssetGenerator
    {
        public const string ModelsDir = "Assets/Art/Models";
        public const string TexturesDir = "Assets/Art/Textures";
        public const string MaterialsDir = "Assets/Art/Materials";
        public const string PrefabsDir = "Assets/Prefabs";

        [MenuItem("BallRunner/1. Generate Redesigned AAA Assets & Prefabs")]
        public static void GenerateAll()
        {
            EnsureDirs();
            GenerateTextures();
            GenerateObjModels();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            ConfigureNormalMapImporters();
            GenerateMaterials();
            AssetDatabase.SaveAssets();
            GeneratePrefabs();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BallRunner] Redesigned AAA low-poly assets, PBR normal maps, materials, and multi-part prefabs generated!");
        }

        private static void EnsureDirs()
        {
            string[] dirs = {
                ModelsDir, TexturesDir, MaterialsDir,
                $"{PrefabsDir}/Player", $"{PrefabsDir}/Platforms", $"{PrefabsDir}/Obstacles",
                $"{PrefabsDir}/Collectibles", $"{PrefabsDir}/Environment", $"{PrefabsDir}/UI"
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        // ---------------- HIGH-RES PBR TEXTURES + NORMAL MAPS ----------------
        private static void GenerateTextures()
        {
            // Cobblestone bridge deck + normal (Image 1!)
            GenerateCobblestone(512, 512, $"{TexturesDir}/tex_cobble_albedo.png", $"{TexturesDir}/tex_cobble_normal.png");
            // Beveled HD checker track + normal
            GenerateBeveledChecker(512, 512, 4, Palette.TrackBlue, Palette.TrackWhite, Palette.TrackSideTrim, $"{TexturesDir}/tex_track_checker.png", $"{TexturesDir}/tex_track_checker_normal.png");
            // Narrow track with vibrant hazard stripes
            WritePng($"{TexturesDir}/tex_track_narrow.png", BuildNarrowCheckerTex(512, 512, Palette.TrackBlue, Palette.TrackWhite, Palette.TrackNarrowAccent));
            // Wood planks + normal (Image 1 & 2!)
            GenerateWoodPlanks(512, 512, $"{TexturesDir}/tex_wood_albedo.png", $"{TexturesDir}/tex_wood_normal.png");
            // Armored Hero Ball panel albedo, normal, and glowing energy emission (Image 1!)
            GenerateArmoredBallMaps(512, 512);
            // Voronoi caustic tropical ocean water (Image 2!)
            WritePng($"{TexturesDir}/tex_water_caustics.png", BuildCausticWaterTex(512, 512));
            // Layered cliff strata rock (Image 2!)
            WritePng($"{TexturesDir}/tex_cliff_strata.png", BuildCliffStrataTex(256, 256));
            // Engraved coin star face + normal
            GenerateCoinMaps(256, 256);
            // Star cube HD (beveled frame + bright yellow star)
            WritePng($"{TexturesDir}/tex_star_cube.png", BuildStarCubeTex(512, 512, Palette.ObstaclePurple, Palette.ObstacleStarYellow));
            // Candy carnival stripes HD
            WritePng($"{TexturesDir}/tex_stripes_red.png", BuildStripeTex(256, 256, Palette.ObstacleRed, Palette.ObstacleWhite, 6));
            // Jump pad glowing energy chevrons
            WritePng($"{TexturesDir}/tex_jump_pad.png", BuildJumpPadTex(256, 256, Palette.JumpPadBase, Palette.JumpPadGlow));
            // Checkered finish banner
            WritePng($"{TexturesDir}/tex_finish_banner.png", BuildSimpleChecker(256, 128, 8, Palette.MetalDark, Palette.TrackWhite));
            // Vertical portal glow beam gradient
            WritePng($"{TexturesDir}/tex_portal_beam.png", BuildBeamTex(128, 256, Palette.PortalEmerald));
        }

        private static void ConfigureNormalMapImporters()
        {
            string[] normals = {
                "tex_cobble_normal.png", "tex_track_checker_normal.png",
                "tex_wood_normal.png", "tex_ball_normal.png", "tex_coin_normal.png"
            };
            foreach (var n in normals)
            {
                string path = $"{TexturesDir}/{n}";
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp != null && imp.textureType != TextureImporterType.NormalMap)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    imp.SaveAndReimport();
                }
            }
        }

        private static void WritePng(string path, Texture2D tex)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static Texture2D HeightToNormal(float[,] h, int w, int ht, float strength)
        {
            var tex = new Texture2D(w, ht, TextureFormat.RGBA32, false);
            for (int y = 0; y < ht; y++)
            {
                int y0 = (y - 1 + ht) % ht;
                int y1 = (y + 1) % ht;
                for (int x = 0; x < w; x++)
                {
                    int x0 = (x - 1 + w) % w;
                    int x1 = (x + 1) % w;
                    float dx = (h[x1, y] - h[x0, y]) * strength;
                    float dy = (h[x, y1] - h[x, y0]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
                }
            }
            tex.Apply();
            return tex;
        }

        private static void GenerateCobblestone(int w, int h, string albedoPath, string normalPath)
        {
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var height = new float[w, h];
            int rows = 4; int cols = 4;
            int cellH = h / rows; int cellW = w / cols;
            var rng = new System.Random(101);

            for (int r = 0; r < rows; r++)
            {
                int xShift = (r % 2 == 0) ? 0 : cellW / 2;
                for (int y = r * cellH; y < (r + 1) * cellH && y < h; y++)
                {
                    float ly = (y - r * cellH) / (float)cellH;
                    for (int x = 0; x < w; x++)
                    {
                        int sx = (x + xShift) % w;
                        int c = sx / cellW;
                        float lx = (sx - c * cellW) / (float)cellW;

                        float edgeX = Mathf.Min(lx, 1f - lx);
                        float edgeY = Mathf.Min(ly, 1f - ly);
                        float edge = Mathf.Min(edgeX, edgeY);
                        float stoneMask = Mathf.Clamp01((edge - 0.045f) * 14f);

                        float tint = 0.88f + (((r * 7 + c * 13) % 5) * 0.045f);
                        float grain = (Mathf.Sin(x * 0.12f) * Mathf.Cos(y * 0.15f)) * 0.03f;
                        Color mortar = Palette.Hex("#8D8070");
                        Color stone = Palette.Hex("#EBE1CE") * (tint + grain);
                        stone.a = 1f;
                        if (edge < 0.14f && edge >= 0.045f)
                            stone = Color.Lerp(stone, Color.white, 0.16f * (1f - (edge - 0.045f) / 0.095f));
                        albedo.SetPixel(x, y, Color.Lerp(mortar, stone, stoneMask));
                        height[x, y] = stoneMask * (0.85f + grain * 2f);
                    }
                }
            }
            albedo.Apply();
            WritePng(albedoPath, albedo);
            WritePng(normalPath, HeightToNormal(height, w, h, 3.8f));
        }

        private static void GenerateBeveledChecker(int w, int h, int cells, Color a, Color b, Color bevel, string albedoPath, string normalPath)
        {
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var height = new float[w, h];
            int cell = w / cells;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int cx = x / cell; int cy = y / cell;
                    bool isA = (cx + cy) % 2 == 0;
                    float lx = (x % cell) / (float)cell;
                    float ly = (y % cell) / (float)cell;
                    float edge = Mathf.Min(Mathf.Min(lx, 1f - lx), Mathf.Min(ly, 1f - ly));
                    float mask = Mathf.Clamp01((edge - 0.03f) * 16f);
                    Color baseCol = isA ? a : b;
                    float specShade = 0.94f + (lx + ly) * 0.06f;
                    Color tileCol = baseCol * specShade;
                    tileCol.a = 1f;
                    Color groove = Color.Lerp(baseCol, bevel, 0.55f);
                    albedo.SetPixel(x, y, Color.Lerp(groove, tileCol, mask));
                    height[x, y] = mask;
                }
            }
            albedo.Apply();
            WritePng(albedoPath, albedo);
            WritePng(normalPath, HeightToNormal(height, w, h, 3.2f));
        }

        private static void GenerateWoodPlanks(int w, int h, string albedoPath, string normalPath)
        {
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var height = new float[w, h];
            int planks = 4;
            int ph = h / planks;
            for (int y = 0; y < h; y++)
            {
                int p = y / ph;
                float ly = (y % ph) / (float)ph;
                float seam = Mathf.Clamp01((Mathf.Min(ly, 1f - ly) - 0.035f) * 18f);
                for (int x = 0; x < w; x++)
                {
                    float grain = Mathf.Sin((y + Mathf.Sin(x * 0.035f + p * 2f) * 9f) * 0.45f) * 0.07f;
                    float shade = 0.92f + ((p % 3) * 0.06f) + grain;
                    Color c = Color.Lerp(Palette.WoodDark, Palette.WoodRail * shade, seam);
                    c.a = 1f;
                    albedo.SetPixel(x, y, c);
                    height[x, y] = seam * (0.85f + grain * 1.4f);
                }
            }
            albedo.Apply();
            WritePng(albedoPath, albedo);
            WritePng(normalPath, HeightToNormal(height, w, h, 2.8f));
        }

        private static void GenerateArmoredBallMaps(int w, int h)
        {
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var emissive = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var height = new float[w, h];

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float panelU = Mathf.Repeat(u * 4f, 1f);
                    float panelV = Mathf.Repeat(v * 4f, 1f);
                    float seam = Mathf.Min(Mathf.Min(panelU, 1f - panelU), Mathf.Min(panelV, 1f - panelV));
                    float plateMask = Mathf.Clamp01((seam - 0.045f) * 16f);

                    // Subtle metallic brushed panel sheen
                    float brushed = Mathf.Sin(u * 120f) * 0.025f;
                    Color baseCol = Color.Lerp(new Color(0.28f, 0.34f, 0.44f, 1f), new Color(0.95f, 0.97f, 1f, 1f) * (0.94f + brushed), plateMask);

                    // Tiny armor rivets near corners of each plate
                    float rdx = Mathf.Min(Mathf.Abs(panelU - 0.14f), Mathf.Abs(panelU - 0.86f));
                    float rdy = Mathf.Min(Mathf.Abs(panelV - 0.14f), Mathf.Abs(panelV - 0.86f));
                    float rivet = (rdx * rdx + rdy * rdy < 0.0012f) ? 1f : 0f;
                    if (rivet > 0.5f) baseCol = Color.Lerp(baseCol, new Color(0.5f, 0.56f, 0.65f, 1f), 0.7f);

                    // Recessed glowing energy channels (Reference Image 1!)
                    bool eqBand = Mathf.Abs(v - 0.5f) < 0.048f && (panelU > 0.12f && panelU < 0.88f);
                    bool poleBand = Mathf.Abs(v - 0.24f) < 0.032f || Mathf.Abs(v - 0.76f) < 0.032f;
                    bool glow = eqBand || poleBand;

                    albedo.SetPixel(x, y, glow ? Color.white : baseCol);
                    emissive.SetPixel(x, y, glow ? Color.white : Color.black);
                    height[x, y] = glow ? 0.12f : (plateMask * 0.82f + rivet * 0.18f);
                }
            }
            albedo.Apply(); emissive.Apply();
            WritePng($"{TexturesDir}/tex_ball_pattern.png", albedo);
            WritePng($"{TexturesDir}/tex_ball_emissive.png", emissive);
            WritePng($"{TexturesDir}/tex_ball_normal.png", HeightToNormal(height, w, h, 4.5f));
        }

        private static Texture2D BuildCausticWaterTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            int pts = 26;
            var rng = new System.Random(42);
            var px = new float[pts]; var py = new float[pts];
            for (int i = 0; i < pts; i++) { px[i] = (float)rng.NextDouble(); py[i] = (float)rng.NextDouble(); }

            for (int y = 0; y < h; y++)
            {
                float fy = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float fx = x / (float)w;
                    float d1 = 9f, d2 = 9f;
                    for (int i = 0; i < pts; i++)
                    {
                        float dx = Mathf.Abs(fx - px[i]); if (dx > 0.5f) dx = 1f - dx;
                        float dy = Mathf.Abs(fy - py[i]); if (dy > 0.5f) dy = 1f - dy;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d < d1) { d2 = d1; d1 = d; }
                        else if (d < d2) { d2 = d; }
                    }
                    float edge = Mathf.Clamp01(1f - (d2 - d1) * 18f);
                    edge = Mathf.Pow(edge, 2.4f);
                    Color deep = Palette.WaterDeep;
                    Color mid = Palette.WaterTurquoise;
                    Color foam = Palette.Hex("#B8F9FF");
                    Color c = Color.Lerp(deep, mid, 0.55f + 0.45f * Mathf.Sin((fx + fy) * Mathf.PI * 4f));
                    c = Color.Lerp(c, foam, edge * 0.85f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildCliffStrataTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                float band = Mathf.Sin(v * Mathf.PI * 10f) * 0.5f + 0.5f;
                for (int x = 0; x < w; x++)
                {
                    float wave = Mathf.Sin((x / (float)w) * Mathf.PI * 6f + v * 5f) * 0.04f;
                    Color c = Color.Lerp(Palette.CliffShadow, Palette.CliffRock, Mathf.Clamp01(band * 0.72f + 0.25f + wave));
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static void GenerateCoinMaps(int w, int h)
        {
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var height = new float[w, h];
            Vector2 ctr = new Vector2(w * 0.5f, h * 0.5f);
            float maxR = w * 0.48f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x, y) - ctr;
                    float dist = p.magnitude / maxR;
                    bool rim = dist > 0.76f && dist < 0.96f;
                    float ang = Mathf.Atan2(p.y, p.x) - Mathf.PI * 0.5f;
                    float starA = Mathf.Repeat(ang / (Mathf.PI * 2f / 5f), 1f);
                    float starR = Mathf.Lerp(0.56f, 0.24f, Mathf.Abs(starA - 0.5f) * 2f);
                    bool star = dist < starR;
                    float hv = rim ? 1f : (star ? 0.95f : 0.45f);
                    Color c = rim ? Color.Lerp(Palette.CoinGold, Color.white, 0.22f)
                            : (star ? Color.Lerp(Palette.CoinGold, Color.white, 0.30f) : Palette.CoinEdge);
                    albedo.SetPixel(x, y, c);
                    height[x, y] = hv;
                }
            }
            albedo.Apply();
            WritePng($"{TexturesDir}/tex_coin_face.png", albedo);
            WritePng($"{TexturesDir}/tex_coin_normal.png", HeightToNormal(height, w, h, 3.6f));
        }

        private static Texture2D BuildSimpleChecker(int w, int h, int cells, Color a, Color b)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            int cell = w / cells;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, ((x / cell + y / cell) % 2 == 0) ? a : b);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildNarrowCheckerTex(int w, int h, Color a, Color b, Color edge)
        {
            var tex = BuildSimpleChecker(w, h, 4, a, b);
            int band = w / 9;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (x < band || x >= w - band)
                        tex.SetPixel(x, y, ((y / 28) % 2 == 0) ? edge : b);
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildStarCubeTex(int w, int h, Color bg, Color starColor)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Vector2 center = new Vector2(w * 0.5f, h * 0.5f);
            float outerR = w * 0.34f;
            float innerR = w * 0.15f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool frame = x < 28 || y < 28 || x >= w - 28 || y >= h - 28;
                    bool inner = x >= 28 && y >= 28 && x < w - 28 && y < h - 28 && (x < 40 || y < 40 || x >= w - 40 || y >= h - 40);
                    Color c = frame ? Palette.CoinGold : (inner ? Color.Lerp(bg, Color.white, 0.35f) : bg);
                    Vector2 p = new Vector2(x, y) - center;
                    float ang = Mathf.Atan2(p.y, p.x) - Mathf.PI * 0.5f;
                    float dist = p.magnitude;
                    float starA = Mathf.Repeat(ang / (Mathf.PI * 2f / 5f), 1f);
                    float starR = Mathf.Lerp(outerR, innerR, Mathf.Abs(starA - 0.5f) * 2f);
                    if (dist < starR) c = starColor;
                    else if (dist < starR + 14f) c = Color.Lerp(starColor, Color.white, 0.65f);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildStripeTex(int w, int h, Color a, Color b, int bands)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float t = (x / (float)w + y / (float)h) * bands;
                    tex.SetPixel(x, y, (Mathf.FloorToInt(t) % 2 == 0) ? a : b);
                }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildJumpPadTex(int w, int h, Color bg, Color glow)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float dx = Mathf.Abs(u - 0.5f);
                    bool border = u < 0.08f || u > 0.92f || v < 0.08f || v > 0.92f;
                    float chevV = (v * 3f) % 1f;
                    bool chev = dx < 0.34f && Mathf.Abs(chevV - (0.75f - dx * 1.4f)) < 0.14f;
                    tex.SetPixel(x, y, border ? Palette.CoinGold : (chev ? glow : bg));
                }
            }
            tex.Apply();
            return tex;
        }

        private static Texture2D BuildBeamTex(int w, int h, Color col)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                float fade = Mathf.Pow(1f - v, 1.55f);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float stripe = 0.65f + 0.35f * Mathf.Sin(u * Mathf.PI * 10f);
                    Color c = col;
                    c.a = fade * stripe * 0.72f;
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return tex;
        }

        // ---------------- OBJ MESH BUILDER ----------------
        private class ObjMesh
        {
            public List<Vector3> verts = new List<Vector3>();
            public List<Vector2> uvs = new List<Vector2>();
            public List<int> tris = new List<int>();

            public void AddBox(Vector3 center, Vector3 size, float uvScale = 0.25f)
            {
                Vector3 h = size * 0.5f;
                Vector3[] c = {
                    center + new Vector3(-h.x, -h.y, -h.z), center + new Vector3( h.x, -h.y, -h.z),
                    center + new Vector3( h.x,  h.y, -h.z), center + new Vector3(-h.x,  h.y, -h.z),
                    center + new Vector3(-h.x, -h.y,  h.z), center + new Vector3( h.x, -h.y,  h.z),
                    center + new Vector3( h.x,  h.y,  h.z), center + new Vector3(-h.x,  h.y,  h.z)
                };
                AddQuad(c[3], c[7], c[6], c[2], size.x * uvScale, size.z * uvScale);
                AddQuad(c[0], c[1], c[5], c[4], size.x * uvScale, size.z * uvScale);
                AddQuad(c[4], c[5], c[6], c[7], size.x * uvScale, size.y * uvScale);
                AddQuad(c[1], c[0], c[3], c[2], size.x * uvScale, size.y * uvScale);
                AddQuad(c[0], c[4], c[7], c[3], size.z * uvScale, size.y * uvScale);
                AddQuad(c[5], c[1], c[2], c[6], size.z * uvScale, size.y * uvScale);
            }

            public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float su = 1f, float sv = 1f)
            {
                int i = verts.Count;
                verts.Add(a); verts.Add(b); verts.Add(c); verts.Add(d);
                uvs.Add(new Vector2(0, 0)); uvs.Add(new Vector2(su, 0)); uvs.Add(new Vector2(su, sv)); uvs.Add(new Vector2(0, sv));
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
                tris.Add(i); tris.Add(i + 2); tris.Add(i + 3);
            }

            public void AddTri(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc)
            {
                int i = verts.Count;
                verts.Add(a); verts.Add(b); verts.Add(c);
                uvs.Add(ua); uvs.Add(ub); uvs.Add(uc);
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
            }

            public void AddCylinder(Vector3 center, float rTop, float rBot, float height, int segs, bool capped = true)
            {
                float hy = height * 0.5f;
                for (int i = 0; i < segs; i++)
                {
                    float a0 = (i / (float)segs) * Mathf.PI * 2f;
                    float a1 = ((i + 1) / (float)segs) * Mathf.PI * 2f;
                    Vector3 b0 = center + new Vector3(Mathf.Cos(a0) * rBot, -hy, Mathf.Sin(a0) * rBot);
                    Vector3 b1 = center + new Vector3(Mathf.Cos(a1) * rBot, -hy, Mathf.Sin(a1) * rBot);
                    Vector3 t0 = center + new Vector3(Mathf.Cos(a0) * rTop, hy, Mathf.Sin(a0) * rTop);
                    Vector3 t1 = center + new Vector3(Mathf.Cos(a1) * rTop, hy, Mathf.Sin(a1) * rTop);
                    int idx = verts.Count;
                    verts.Add(b0); verts.Add(t0); verts.Add(t1); verts.Add(b1);
                    float u0 = i / (float)segs; float u1 = (i + 1) / (float)segs;
                    uvs.Add(new Vector2(u0, 0)); uvs.Add(new Vector2(u0, 1)); uvs.Add(new Vector2(u1, 1)); uvs.Add(new Vector2(u1, 0));
                    tris.Add(idx); tris.Add(idx + 1); tris.Add(idx + 2);
                    tris.Add(idx); tris.Add(idx + 2); tris.Add(idx + 3);
                    if (capped)
                    {
                        AddTri(center + new Vector3(0, hy, 0), t1, t0, new Vector2(0.5f, 0.5f), new Vector2(u1, 1), new Vector2(u0, 1));
                        AddTri(center + new Vector3(0, -hy, 0), b0, b1, new Vector2(0.5f, 0.5f), new Vector2(u0, 0), new Vector2(u1, 0));
                    }
                }
            }

            public void AddSphere(Vector3 center, float radius, int slices, int stacks, float squY = 1f)
            {
                int baseIdx = verts.Count;
                for (int st = 0; st <= stacks; st++)
                {
                    float v = st / (float)stacks;
                    float phi = v * Mathf.PI;
                    for (int sl = 0; sl <= slices; sl++)
                    {
                        float u = sl / (float)slices;
                        float theta = u * Mathf.PI * 2f;
                        verts.Add(center + new Vector3(Mathf.Sin(phi) * Mathf.Cos(theta), Mathf.Cos(phi) * squY, Mathf.Sin(phi) * Mathf.Sin(theta)) * radius);
                        uvs.Add(new Vector2(u, v));
                    }
                }
                int row = slices + 1;
                for (int st = 0; st < stacks; st++)
                {
                    for (int sl = 0; sl < slices; sl++)
                    {
                        int a = baseIdx + st * row + sl;
                        int b = a + 1; int c = a + row; int d = c + 1;
                        tris.Add(a); tris.Add(b); tris.Add(d);
                        tris.Add(a); tris.Add(d); tris.Add(c);
                    }
                }
            }

            public void AddTorus(Vector3 center, float majorR, float minorR, int majSegs, int minSegs, bool axisX = false)
            {
                int baseIdx = verts.Count;
                for (int i = 0; i <= majSegs; i++)
                {
                    float u = i / (float)majSegs;
                    float theta = u * Mathf.PI * 2f;
                    float ct = Mathf.Cos(theta), st = Mathf.Sin(theta);
                    for (int j = 0; j <= minSegs; j++)
                    {
                        float v = j / (float)minSegs;
                        float phi = v * Mathf.PI * 2f;
                        float cp = Mathf.Cos(phi), sp = Mathf.Sin(phi);
                        float r = majorR + minorR * cp;
                        Vector3 p = axisX
                            ? new Vector3(minorR * sp, r * ct, r * st)
                            : new Vector3(r * ct, minorR * sp, r * st);
                        verts.Add(center + p);
                        uvs.Add(new Vector2(u, v));
                    }
                }
                int row = minSegs + 1;
                for (int i = 0; i < majSegs; i++)
                {
                    for (int j = 0; j < minSegs; j++)
                    {
                        int a = baseIdx + i * row + j;
                        int b = a + 1; int c = a + row; int d = c + 1;
                        tris.Add(a); tris.Add(c); tris.Add(d);
                        tris.Add(a); tris.Add(d); tris.Add(b);
                    }
                }
            }

            public void AddPyramid(Vector3 baseCenter, float width, float height, int sides = 4)
            {
                Vector3 apex = baseCenter + Vector3.up * height;
                float r = width * 0.5f;
                for (int i = 0; i < sides; i++)
                {
                    float a0 = (i / (float)sides) * Mathf.PI * 2f + Mathf.PI * 0.25f;
                    float a1 = ((i + 1) / (float)sides) * Mathf.PI * 2f + Mathf.PI * 0.25f;
                    Vector3 p0 = baseCenter + new Vector3(Mathf.Cos(a0) * r, 0, Mathf.Sin(a0) * r);
                    Vector3 p1 = baseCenter + new Vector3(Mathf.Cos(a1) * r, 0, Mathf.Sin(a1) * r);
                    AddTri(p0, apex, p1, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(1, 0));
                    AddTri(baseCenter, p0, p1, new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(1, 0));
                }
            }

            public void Save(string path, string name)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"# BallRunner AAA Low-Poly Mesh: {name}");
                sb.AppendLine($"o {name}");
                foreach (var v in verts)
                    sb.AppendLine($"v {F(-v.x)} {F(v.y)} {F(v.z)}");
                foreach (var uv in uvs)
                    sb.AppendLine($"vt {F(uv.x)} {F(uv.y)}");
                for (int i = 0; i < tris.Count; i += 3)
                {
                    int a = tris[i] + 1; int b = tris[i + 2] + 1; int c = tris[i + 1] + 1;
                    sb.AppendLine($"f {a}/{a} {b}/{b} {c}/{c}");
                }
                File.WriteAllText(path, sb.ToString());
            }

            private static string F(float val) => val.ToString("0.#####", CultureInfo.InvariantCulture);
        }

        // ---------------- REDESIGNED 3D MODELS ----------------
        private static void GenerateObjModels()
        {
            // A. Sleek Armored Hero Ball (smooth 36x24 sphere + flush glowing energy trim, zero protruding hubs!)
            var ballShell = new ObjMesh();
            ballShell.AddSphere(Vector3.zero, 0.50f, 36, 24);
            ballShell.Save($"{ModelsDir}/Ball_Hero.obj", "Ball_Hero");

            var ballAccent = new ObjMesh();
            ballAccent.AddTorus(Vector3.zero, 0.496f, 0.016f, 32, 8, true);
            ballAccent.AddTorus(Vector3.zero, 0.496f, 0.014f, 32, 8, false);
            ballAccent.Save($"{ModelsDir}/Ball_AccentRings.obj", "Ball_AccentRings");

            var ballGlow = new ObjMesh();
            ballGlow.AddTorus(Vector3.zero, 0.499f, 0.012f, 32, 8, true);
            ballGlow.AddTorus(new Vector3(0.28f, 0, 0), 0.412f, 0.012f, 24, 6, true);
            ballGlow.AddTorus(new Vector3(-0.28f, 0, 0), 0.412f, 0.012f, 24, 6, true);
            ballGlow.Save($"{ModelsDir}/Ball_GlowRings.obj", "Ball_GlowRings");

            // B. Platforms — separate TopDeck, SideRails, and UndersideStoneTrim for layered look!
            BuildLayeredPlatform("Straight", 4.0f, 10.0f);
            BuildLayeredPlatform("Wide", 6.8f, 10.0f);
            BuildLayeredPlatform("Narrow", 2.1f, 10.0f);
            BuildLayeredPlatform("Moving", 4.4f, 5.0f);
            BuildLayeredPlatform("JumpPad", 4.2f, 6.0f);
            BuildLayeredPlatform("Checkpoint", 5.2f, 6.0f);
            BuildFloatingSlabObj("Platform_Floating", 4.2f, 6.0f);
            BuildRampObj("Platform_Ramp", 4.2f, 8.0f, 1.7f);
            BuildPolygonPlatform("Hex", 6, 3.35f, 0.34f);
            BuildPolygonPlatform("Circle", 18, 3.65f, 0.34f);
            BuildCurvedBridge("CurveLeft", 4.2f, 9.0f, -2.8f);
            BuildCurvedBridge("CurveRight", 4.2f, 9.0f, 2.8f);

            // C. Collectibles
            var coinDisc = new ObjMesh();
            for (int i = 0; i < 20; i++)
            {
                float a0 = (i / 20f) * Mathf.PI * 2f;
                float a1 = ((i + 1) / 20f) * Mathf.PI * 2f;
                float r = 0.44f; float ht = 0.09f;
                Vector3 f0 = new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, ht);
                Vector3 f1 = new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, ht);
                Vector3 b0 = new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, -ht);
                Vector3 b1 = new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, -ht);
                Vector2 u0 = new Vector2(0.5f + Mathf.Cos(a0) * 0.48f, 0.5f + Mathf.Sin(a0) * 0.48f);
                Vector2 u1 = new Vector2(0.5f + Mathf.Cos(a1) * 0.48f, 0.5f + Mathf.Sin(a1) * 0.48f);
                coinDisc.AddTri(new Vector3(0, 0, ht), f1, f0, new Vector2(0.5f, 0.5f), u1, u0);
                coinDisc.AddTri(new Vector3(0, 0, -ht), b0, b1, new Vector2(0.5f, 0.5f), u0, u1);
                coinDisc.AddQuad(b0, f0, f1, b1);
            }
            coinDisc.Save($"{ModelsDir}/Collectible_Coin.obj", "Collectible_Coin");

            var coinRim = new ObjMesh();
            coinRim.AddTorus(Vector3.zero, 0.42f, 0.05f, 20, 8, false);
            coinRim.Save($"{ModelsDir}/Collectible_CoinRim.obj", "Collectible_CoinRim");

            var gem = new ObjMesh();
            gem.AddPyramid(Vector3.zero, 0.78f, 0.62f, 6);
            for (int i = 0; i < 6; i++)
            {
                float a0 = (i / 6f) * Mathf.PI * 2f + Mathf.PI * 0.25f;
                float a1 = ((i + 1) / 6f) * Mathf.PI * 2f + Mathf.PI * 0.25f;
                gem.AddTri(new Vector3(Mathf.Cos(a1) * 0.39f, 0, Mathf.Sin(a1) * 0.39f), new Vector3(0, -0.62f, 0), new Vector3(Mathf.Cos(a0) * 0.39f, 0, Mathf.Sin(a0) * 0.39f), Vector2.right, new Vector2(0.5f, 1), Vector2.zero);
            }
            gem.Save($"{ModelsDir}/Collectible_Gem.obj", "Collectible_Gem");

            var dia = new ObjMesh();
            dia.AddCylinder(new Vector3(0, 0.16f, 0), 0.36f, 0.55f, 0.30f, 8);
            for (int i = 0; i < 8; i++)
            {
                float a0 = (i / 8f) * Mathf.PI * 2f;
                float a1 = ((i + 1) / 8f) * Mathf.PI * 2f;
                dia.AddTri(new Vector3(Mathf.Cos(a1) * 0.55f, 0, Mathf.Sin(a1) * 0.55f), new Vector3(0, -0.66f, 0), new Vector3(Mathf.Cos(a0) * 0.55f, 0, Mathf.Sin(a0) * 0.55f), Vector2.right, new Vector2(0.5f, 1), Vector2.zero);
            }
            dia.Save($"{ModelsDir}/Collectible_Diamond.obj", "Collectible_Diamond");

            var crown = new ObjMesh();
            crown.AddCylinder(new Vector3(0, 0.0f, 0), 0.48f, 0.42f, 0.32f, 10);
            for (int i = 0; i < 5; i++)
            {
                float a = (i / 5f) * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a) * 0.42f, 0.16f, Mathf.Sin(a) * 0.42f);
                crown.AddPyramid(p, 0.28f, 0.42f, 4);
                crown.AddSphere(p + Vector3.up * 0.46f, 0.09f, 6, 4);
            }
            crown.Save($"{ModelsDir}/Collectible_Crown.obj", "Collectible_Crown");

            var star = new ObjMesh();
            for (int i = 0; i < 10; i++)
            {
                float r0 = (i % 2 == 0) ? 0.60f : 0.26f;
                float r1 = ((i + 1) % 2 == 0) ? 0.60f : 0.26f;
                float a0 = (i / 10f) * Mathf.PI * 2f + Mathf.PI * 0.5f;
                float a1 = ((i + 1) / 10f) * Mathf.PI * 2f + Mathf.PI * 0.5f;
                Vector3 p0f = new Vector3(Mathf.Cos(a0) * r0, Mathf.Sin(a0) * r0, 0.12f);
                Vector3 p1f = new Vector3(Mathf.Cos(a1) * r1, Mathf.Sin(a1) * r1, 0.12f);
                Vector3 p0b = new Vector3(Mathf.Cos(a0) * r0, Mathf.Sin(a0) * r0, -0.12f);
                Vector3 p1b = new Vector3(Mathf.Cos(a1) * r1, Mathf.Sin(a1) * r1, -0.12f);
                star.AddTri(new Vector3(0, 0, 0.20f), p1f, p0f, new Vector2(0.5f, 0.5f), Vector2.right, Vector2.zero);
                star.AddTri(new Vector3(0, 0, -0.20f), p0b, p1b, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.right);
                star.AddQuad(p0b, p0f, p1f, p1b);
            }
            star.Save($"{ModelsDir}/Collectible_Star.obj", "Collectible_Star");

            // D. Redesigned Mechanical Obstacles
            var gear = new ObjMesh();
            gear.AddCylinder(Vector3.zero, 1.05f, 1.05f, 0.34f, 16);
            for (int t = 0; t < 10; t++)
            {
                float a = (t / 10f) * Mathf.PI * 2f;
                Vector3 c = new Vector3(Mathf.Cos(a) * 1.18f, Mathf.Sin(a) * 1.18f, 0f);
                gear.AddBox(c, new Vector3(0.42f, 0.42f, 0.36f));
            }
            gear.Save($"{ModelsDir}/Env_BrassGear.obj", "Env_BrassGear");

            var barrier = new ObjMesh();
            barrier.AddBox(new Vector3(0, 0.65f, 0), new Vector3(2.25f, 1.25f, 0.52f), 0.5f);
            barrier.Save($"{ModelsDir}/Obstacle_Barrier.obj", "Obstacle_Barrier");

            var barrierFrame = new ObjMesh();
            barrierFrame.AddBox(new Vector3(-1.12f, 0.72f, 0), new Vector3(0.28f, 1.50f, 0.68f));
            barrierFrame.AddBox(new Vector3(1.12f, 0.72f, 0), new Vector3(0.28f, 1.50f, 0.68f));
            barrierFrame.AddBox(new Vector3(0, 1.38f, 0), new Vector3(2.55f, 0.24f, 0.68f));
            barrierFrame.Save($"{ModelsDir}/Obstacle_BarrierFrame.obj", "Obstacle_BarrierFrame");

            var spikesBase = new ObjMesh();
            spikesBase.AddBox(new Vector3(0, 0.14f, 0), new Vector3(2.2f, 0.28f, 1.05f));
            spikesBase.Save($"{ModelsDir}/Obstacle_SpikesBase.obj", "Obstacle_SpikesBase");

            var spikes = new ObjMesh();
            spikes.AddPyramid(new Vector3(-0.66f, 0.26f, 0), 0.56f, 1.02f, 4);
            spikes.AddPyramid(new Vector3(0.0f, 0.26f, 0), 0.58f, 1.24f, 4);
            spikes.AddPyramid(new Vector3(0.66f, 0.26f, 0), 0.56f, 1.02f, 4);
            spikes.Save($"{ModelsDir}/Obstacle_Spikes.obj", "Obstacle_Spikes");

            var rotBase = new ObjMesh();
            rotBase.AddCylinder(new Vector3(0, 0.62f, 0), 0.44f, 0.56f, 1.24f, 12);
            rotBase.AddTorus(new Vector3(0, 1.18f, 0), 0.44f, 0.08f, 16, 6, false);
            rotBase.Save($"{ModelsDir}/Obstacle_RotBase.obj", "Obstacle_RotBase");

            var rotBar = new ObjMesh();
            rotBar.AddBox(new Vector3(0, 0.78f, 0), new Vector3(4.3f, 0.42f, 0.44f), 0.45f);
            rotBar.Save($"{ModelsDir}/Obstacle_RotatingBar.obj", "Obstacle_RotatingBar");

            var malletHead = new ObjMesh();
            for (int i = 0; i < 12; i++)
            {
                float a0 = (i / 12f) * Mathf.PI * 2f;
                float a1 = ((i + 1) / 12f) * Mathf.PI * 2f;
                float r = 0.68f; float hz = 1.10f;
                Vector3 c0 = new Vector3(0, -4.15f, 0);
                Vector3 f0 = c0 + new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, hz);
                Vector3 f1 = c0 + new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, hz);
                Vector3 b0 = c0 + new Vector3(Mathf.Cos(a0) * r, Mathf.Sin(a0) * r, -hz);
                Vector3 b1 = c0 + new Vector3(Mathf.Cos(a1) * r, Mathf.Sin(a1) * r, -hz);
                malletHead.AddTri(c0 + new Vector3(0, 0, hz), f1, f0, new Vector2(0.5f, 0.5f), Vector2.right, Vector2.zero);
                malletHead.AddTri(c0 + new Vector3(0, 0, -hz), b0, b1, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.right);
                malletHead.AddQuad(b0, f0, f1, b1);
            }
            malletHead.Save($"{ModelsDir}/Obstacle_SwingingMallet.obj", "Obstacle_SwingingMallet");

            var malletPole = new ObjMesh();
            malletPole.AddCylinder(new Vector3(0, -2.0f, 0), 0.16f, 0.16f, 4.0f, 10);
            malletPole.AddSphere(Vector3.zero, 0.30f, 10, 6);
            malletPole.Save($"{ModelsDir}/Obstacle_MalletPole.obj", "Obstacle_MalletPole");

            var movBlock = new ObjMesh();
            movBlock.AddBox(Vector3.zero, new Vector3(1.85f, 1.85f, 1.85f), 1f / 1.85f);
            movBlock.Save($"{ModelsDir}/Obstacle_MovingBlock.obj", "Obstacle_MovingBlock");

            var movCorners = new ObjMesh();
            float q = 0.90f;
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        movCorners.AddBox(new Vector3(sx * q, sy * q, sz * q), new Vector3(0.28f, 0.28f, 0.28f));
            movCorners.Save($"{ModelsDir}/Obstacle_BlockCorners.obj", "Obstacle_BlockCorners");

            var barrel = new ObjMesh();
            barrel.AddCylinder(new Vector3(0, 0.58f, 0), 0.46f, 0.46f, 1.16f, 12);
            barrel.Save($"{ModelsDir}/Obstacle_Barrel.obj", "Obstacle_Barrel");

            var barrelHoops = new ObjMesh();
            barrelHoops.AddTorus(new Vector3(0, 0.94f, 0), 0.47f, 0.055f, 14, 6, false);
            barrelHoops.AddTorus(new Vector3(0, 0.22f, 0), 0.47f, 0.055f, 14, 6, false);
            barrelHoops.Save($"{ModelsDir}/Obstacle_BarrelHoops.obj", "Obstacle_BarrelHoops");

            var spinner = new ObjMesh();
            spinner.AddBox(new Vector3(0, 0.72f, 0), new Vector3(3.9f, 0.55f, 0.34f), 0.5f);
            spinner.AddBox(new Vector3(0, 0.72f, 0), new Vector3(0.34f, 0.55f, 3.9f), 0.5f);
            spinner.Save($"{ModelsDir}/Obstacle_Spinner.obj", "Obstacle_Spinner");

            var eBarBeams = new ObjMesh();
            eBarBeams.AddCylinder(new Vector3(0, 0.55f, 0), 0.10f, 0.10f, 2.4f, 8);
            eBarBeams.AddBox(new Vector3(0, 0.55f, 0), new Vector3(2.4f, 0.16f, 0.16f));
            eBarBeams.AddBox(new Vector3(0, 1.05f, 0), new Vector3(2.4f, 0.16f, 0.16f));
            eBarBeams.Save($"{ModelsDir}/Obstacle_EnergyBarrier.obj", "Obstacle_EnergyBarrier");

            var eBarPosts = new ObjMesh();
            eBarPosts.AddCylinder(new Vector3(-1.32f, 0.72f, 0), 0.18f, 0.26f, 1.44f, 8);
            eBarPosts.AddCylinder(new Vector3(1.32f, 0.72f, 0), 0.18f, 0.26f, 1.44f, 8);
            eBarPosts.Save($"{ModelsDir}/Obstacle_EnergyPosts.obj", "Obstacle_EnergyPosts");

            var ringGate = new ObjMesh();
            ringGate.AddTorus(new Vector3(0, 1.55f, 0), 1.65f, 0.16f, 24, 8, false);
            ringGate.AddBox(new Vector3(0, 1.55f, 0), new Vector3(3.15f, 0.24f, 0.24f), 0.5f);
            ringGate.Save($"{ModelsDir}/Obstacle_RingGate.obj", "Obstacle_RingGate");

            var ringStand = new ObjMesh();
            ringStand.AddBox(new Vector3(-1.75f, 0.8f, 0), new Vector3(0.32f, 1.6f, 0.45f));
            ringStand.AddBox(new Vector3(1.75f, 0.8f, 0), new Vector3(0.32f, 1.6f, 0.45f));
            ringStand.Save($"{ModelsDir}/Obstacle_RingStand.obj", "Obstacle_RingStand");

            // World-specific props: Crystal Cluster, Cyber Tower, Cloud Bank, Candy Lollipop
            var crystals = new ObjMesh();
            crystals.AddPyramid(new Vector3(0, 0, 0), 0.95f, 3.2f, 6);
            crystals.AddPyramid(new Vector3(-0.65f, 0, 0.35f), 0.65f, 2.2f, 5);
            crystals.AddPyramid(new Vector3(0.62f, 0, -0.30f), 0.70f, 2.4f, 5);
            crystals.Save($"{ModelsDir}/Env_CrystalCluster.obj", "Env_CrystalCluster");

            var cyberTower = new ObjMesh();
            cyberTower.AddPyramid(new Vector3(0, 1.6f, 0), 1.6f, 2.0f, 4);
            cyberTower.AddPyramid(new Vector3(0, 1.6f, 0), 1.6f, -1.6f, 4);
            cyberTower.AddTorus(new Vector3(0, 1.6f, 0), 1.35f, 0.12f, 18, 6, false);
            cyberTower.Save($"{ModelsDir}/Env_CyberTower.obj", "Env_CyberTower");

            var cloudBank = new ObjMesh();
            cloudBank.AddSphere(new Vector3(-2.6f, 0, 0), 2.1f, 10, 6, 0.55f);
            cloudBank.AddSphere(new Vector3(0f, 0.6f, 0.4f), 2.6f, 10, 6, 0.58f);
            cloudBank.AddSphere(new Vector3(2.7f, -0.1f, -0.2f), 2.0f, 10, 6, 0.52f);
            cloudBank.Save($"{ModelsDir}/Env_CloudBank.obj", "Env_CloudBank");

            var lollipop = new ObjMesh();
            lollipop.AddCylinder(new Vector3(0, 1.3f, 0), 0.14f, 0.16f, 2.6f, 8);
            lollipop.AddCylinder(new Vector3(0, 2.95f, 0), 0.95f, 0.95f, 0.34f, 16);
            lollipop.Save($"{ModelsDir}/Env_CandyLollipop.obj", "Env_CandyLollipop");

            // E. Lush Rounded Overhanging Floating Islands, Organic Rock Cliffs, Multi-Blob Trees & Arched Palms!
            var grassCap = new ObjMesh();
            grassCap.AddSphere(new Vector3(0f, 0.22f, 0f), 4.15f, 18, 8, 0.16f);
            grassCap.AddSphere(new Vector3(-1.45f, 0.26f, 0.95f), 2.35f, 14, 6, 0.22f);
            grassCap.AddSphere(new Vector3(1.55f, 0.24f, -0.85f), 2.15f, 14, 6, 0.21f);
            grassCap.Save($"{ModelsDir}/Env_IslandGrass.obj", "Env_IslandGrass");

            var cliffBase = new ObjMesh();
            cliffBase.AddCylinder(new Vector3(0, -1.05f, 0), 3.45f, 2.25f, 2.1f, 11);
            cliffBase.AddCylinder(new Vector3(0.25f, -2.55f, -0.15f), 2.15f, 0.92f, 1.45f, 9);
            cliffBase.AddPyramid(new Vector3(0.15f, -3.25f, 0f), 1.35f, -1.65f, 7);
            cliffBase.Save($"{ModelsDir}/Env_IslandCliff.obj", "Env_IslandCliff");

            var lgGrass = new ObjMesh();
            lgGrass.AddSphere(new Vector3(0f, 0.26f, 0f), 6.1f, 20, 8, 0.14f);
            lgGrass.AddSphere(new Vector3(-2.1f, 0.30f, 1.4f), 3.1f, 14, 6, 0.20f);
            lgGrass.AddSphere(new Vector3(2.2f, 0.28f, -1.2f), 2.9f, 14, 6, 0.19f);
            lgGrass.Save($"{ModelsDir}/Env_IslandLgGrass.obj", "Env_IslandLgGrass");

            var lgCliff = new ObjMesh();
            lgCliff.AddCylinder(new Vector3(0, -1.45f, 0), 5.15f, 3.25f, 2.8f, 12);
            lgCliff.AddCylinder(new Vector3(-0.3f, -3.45f, 0.2f), 3.05f, 1.15f, 1.9f, 9);
            lgCliff.AddPyramid(new Vector3(0, -4.4f, 0), 1.75f, -1.9f, 7);
            lgCliff.Save($"{ModelsDir}/Env_IslandLgCliff.obj", "Env_IslandLgCliff");

            var treeTrunk = new ObjMesh();
            treeTrunk.AddCylinder(new Vector3(0, 0.65f, 0), 0.30f, 0.44f, 1.3f, 8);
            treeTrunk.AddCylinder(new Vector3(0.08f, 1.65f, 0.04f), 0.22f, 0.30f, 1.1f, 8);
            treeTrunk.Save($"{ModelsDir}/Env_TreeTrunk.obj", "Env_TreeTrunk");

            // Fluffy 5-puff rounded canopy (Image 2!)
            var canopy = new ObjMesh();
            canopy.AddSphere(new Vector3(0, 2.65f, 0), 1.32f, 12, 8, 0.88f);
            canopy.AddSphere(new Vector3(-0.88f, 2.35f, 0.42f), 0.96f, 10, 7, 0.85f);
            canopy.AddSphere(new Vector3(0.90f, 2.45f, -0.38f), 0.98f, 10, 7, 0.85f);
            canopy.AddSphere(new Vector3(0.15f, 3.45f, 0.18f), 0.86f, 10, 7, 0.86f);
            canopy.AddSphere(new Vector3(-0.25f, 2.25f, -0.78f), 0.82f, 10, 7, 0.84f);
            canopy.Save($"{ModelsDir}/Env_TreeCanopy.obj", "Env_TreeCanopy");

            var palmTrunk = new ObjMesh();
            palmTrunk.AddCylinder(new Vector3(0, 0.7f, 0), 0.27f, 0.38f, 1.4f, 7);
            palmTrunk.AddCylinder(new Vector3(0.18f, 1.95f, 0.06f), 0.21f, 0.27f, 1.25f, 7);
            palmTrunk.AddCylinder(new Vector3(0.36f, 3.05f, 0.12f), 0.15f, 0.21f, 1.15f, 7);
            palmTrunk.Save($"{ModelsDir}/Env_PalmTrunk.obj", "Env_PalmTrunk");

            // Multi-segment arching palm fronds
            var palmLeaves = new ObjMesh();
            Vector3 pTop = new Vector3(0.42f, 3.62f, 0.12f);
            for (int f = 0; f < 7; f++)
            {
                float a = (f / 7f) * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                Vector3 side = new Vector3(-dir.z, 0, dir.x);
                Vector3 p1 = pTop + dir * 1.15f + Vector3.up * 0.28f;
                Vector3 p2 = pTop + dir * 2.35f + Vector3.down * 0.55f;
                palmLeaves.AddTri(pTop - side * 0.18f, p1 + side * 0.42f, p1 - side * 0.42f, Vector2.zero, Vector2.right, Vector2.up);
                palmLeaves.AddTri(pTop + side * 0.18f, p1 + side * 0.42f, pTop - side * 0.18f, Vector2.zero, Vector2.right, Vector2.up);
                palmLeaves.AddTri(p1 - side * 0.36f, p2, p1 + side * 0.36f, Vector2.zero, Vector2.right, Vector2.up);
            }
            palmLeaves.Save($"{ModelsDir}/Env_PalmLeaves.obj", "Env_PalmLeaves");

            // Sky Gazebo (Image 3!)
            var gazBase = new ObjMesh();
            gazBase.AddCylinder(new Vector3(0, 0.2f, 0), 1.65f, 1.75f, 0.4f, 8);
            for (int p = 0; p < 4; p++)
            {
                float a = (p / 4f) * Mathf.PI * 2f + Mathf.PI * 0.25f;
                gazBase.AddCylinder(new Vector3(Mathf.Cos(a) * 1.25f, 1.35f, Mathf.Sin(a) * 1.25f), 0.14f, 0.16f, 2.1f, 6);
            }
            gazBase.Save($"{ModelsDir}/Env_GazeboBase.obj", "Env_GazeboBase");

            var gazRoof = new ObjMesh();
            gazRoof.AddPyramid(new Vector3(0, 2.35f, 0), 3.6f, 1.45f, 8);
            gazRoof.Save($"{ModelsDir}/Env_GazeboRoof.obj", "Env_GazeboRoof");

            // Tiny flower cluster
            var flowers = new ObjMesh();
            flowers.AddSphere(new Vector3(-0.35f, 0.18f, 0.2f), 0.22f, 6, 4, 0.7f);
            flowers.AddSphere(new Vector3(0.30f, 0.22f, -0.2f), 0.20f, 6, 4, 0.7f);
            flowers.AddSphere(new Vector3(0.05f, 0.16f, 0.42f), 0.18f, 6, 4, 0.7f);
            flowers.Save($"{ModelsDir}/Env_Flowers.obj", "Env_Flowers");

            // Portal Finish Ring & Beam (Image 1!)
            var portalRing = new ObjMesh();
            portalRing.AddTorus(new Vector3(0, 0.22f, 0), 3.05f, 0.28f, 24, 10, false);
            portalRing.Save($"{ModelsDir}/Env_PortalRing.obj", "Env_PortalRing");

            var portalBeam = new ObjMesh();
            portalBeam.AddCylinder(new Vector3(0, 3.8f, 0), 2.75f, 2.95f, 7.6f, 20, false);
            portalBeam.Save($"{ModelsDir}/Env_PortalBeam.obj", "Env_PortalBeam");

            var cloud = new ObjMesh();
            cloud.AddSphere(new Vector3(-1.5f, 0f, 0f), 1.05f, 10, 6, 0.72f);
            cloud.AddSphere(new Vector3(0f, 0.42f, 0f), 1.50f, 10, 6, 0.76f);
            cloud.AddSphere(new Vector3(1.55f, -0.05f, 0.1f), 1.02f, 10, 6, 0.70f);
            cloud.AddSphere(new Vector3(-0.6f, -0.2f, 0.7f), 0.88f, 8, 5, 0.65f);
            cloud.Save($"{ModelsDir}/Env_Cloud.obj", "Env_Cloud");

            var rock = new ObjMesh();
            rock.AddSphere(Vector3.zero, 0.88f, 6, 4, 0.68f);
            rock.AddSphere(new Vector3(0.72f, -0.15f, 0.35f), 0.58f, 5, 4, 0.65f);
            rock.Save($"{ModelsDir}/Env_Rock.obj", "Env_Rock");

            var mountain = new ObjMesh();
            mountain.AddPyramid(Vector3.zero, 22f, 26f, 7);
            mountain.AddPyramid(new Vector3(7f, 0f, -4f), 14f, 16f, 6);
            mountain.Save($"{ModelsDir}/Env_Mountain.obj", "Env_Mountain");

            var gate = new ObjMesh();
            gate.AddCylinder(new Vector3(-2.7f, 2.1f, 0), 0.42f, 0.48f, 4.2f, 12);
            gate.AddCylinder(new Vector3(2.7f, 2.1f, 0), 0.42f, 0.48f, 4.2f, 12);
            gate.AddBox(new Vector3(0, 4.25f, 0), new Vector3(6.2f, 0.85f, 0.88f), 0.45f);
            gate.Save($"{ModelsDir}/Env_ArchGate.obj", "Env_ArchGate");

            var fence = new ObjMesh();
            fence.AddCylinder(new Vector3(-1.2f, 0.48f, 0), 0.10f, 0.12f, 0.96f, 6);
            fence.AddCylinder(new Vector3(1.2f, 0.48f, 0), 0.10f, 0.12f, 0.96f, 6);
            fence.AddBox(new Vector3(0, 0.70f, 0), new Vector3(2.5f, 0.12f, 0.10f));
            fence.AddBox(new Vector3(0, 0.36f, 0), new Vector3(2.5f, 0.12f, 0.10f));
            fence.Save($"{ModelsDir}/Env_Fence.obj", "Env_Fence");

            var water = new ObjMesh();
            water.AddQuad(new Vector3(-0.5f, 0, -0.5f), new Vector3(-0.5f, 0, 0.5f), new Vector3(0.5f, 0, 0.5f), new Vector3(0.5f, 0, -0.5f), 38f, 38f);
            water.Save($"{ModelsDir}/Env_WaterPlane.obj", "Env_WaterPlane");
        }

        private static void BuildLayeredPlatform(string suffix, float width, float length)
        {
            // Top deck slab (y: -0.26 .. 0.0)
            var top = new ObjMesh();
            top.AddBox(new Vector3(0, -0.13f, 0), new Vector3(width - 0.18f, 0.26f, length), 0.25f);
            top.Save($"{ModelsDir}/Platform_{suffix}_Top.obj", $"Platform_{suffix}_Top");

            // Raised beveled wood/accent side rails (Image 1!)
            var rails = new ObjMesh();
            float rx = width * 0.5f + 0.04f;
            rails.AddBox(new Vector3(-rx, -0.08f, 0), new Vector3(0.32f, 0.42f, length + 0.06f), 0.35f);
            rails.AddBox(new Vector3(rx, -0.08f, 0), new Vector3(0.32f, 0.42f, length + 0.06f), 0.35f);
            rails.Save($"{ModelsDir}/Platform_{suffix}_Rails.obj", $"Platform_{suffix}_Rails");

            // Underside carved stone block trim skirt
            var trim = new ObjMesh();
            trim.AddBox(new Vector3(0, -0.56f, 0), new Vector3(width - 0.36f, 0.62f, length - 0.12f), 0.28f);
            trim.Save($"{ModelsDir}/Platform_{suffix}_Trim.obj", $"Platform_{suffix}_Trim");
        }

        private static void BuildFloatingSlabObj(string name, float width, float length)
        {
            var m = new ObjMesh();
            m.AddBox(new Vector3(0, -0.35f, 0), new Vector3(width, 0.7f, length), 0.25f);
            m.AddPyramid(new Vector3(0, -0.7f, 0), Mathf.Min(width, length) * 0.85f, -2.0f, 6);
            m.Save($"{ModelsDir}/{name}.obj", name);
        }

        private static void BuildRampObj(string name, float width, float length, float height)
        {
            var m = new ObjMesh();
            float hw = width * 0.5f; float hl = length * 0.5f;
            Vector3 fl = new Vector3(-hw, 0, -hl), fr = new Vector3(hw, 0, -hl);
            Vector3 bl = new Vector3(-hw, height, hl), br = new Vector3(hw, height, hl);
            Vector3 bbl = new Vector3(-hw, 0, hl), bbr = new Vector3(hw, 0, hl);
            m.AddQuad(fl, bl, br, fr, width * 0.25f, length * 0.25f);
            m.AddQuad(fl, fr, bbr, bbl);
            m.AddQuad(bbl, bbr, br, bl);
            m.AddTri(fl, bbl, bl, Vector2.zero, Vector2.right, Vector2.up);
            m.AddTri(fr, br, bbr, Vector2.zero, Vector2.up, Vector2.right);
            m.Save($"{ModelsDir}/{name}.obj", name);
        }

        private static void BuildPolygonPlatform(string suffix, int sides, float radius, float thickness)
        {
            var top = new ObjMesh();
            top.AddCylinder(new Vector3(0, -thickness * 0.5f, 0), radius, radius * 0.96f, thickness, sides);
            top.Save($"{ModelsDir}/Platform_{suffix}_Top.obj", $"Platform_{suffix}_Top");

            var rim = new ObjMesh();
            rim.AddTorus(new Vector3(0, -0.06f, 0), radius * 0.98f, 0.16f, sides, 6, false);
            rim.Save($"{ModelsDir}/Platform_{suffix}_Rails.obj", $"Platform_{suffix}_Rails");

            var trim = new ObjMesh();
            trim.AddCylinder(new Vector3(0, -thickness - 0.55f, 0), radius * 0.86f, radius * 0.48f, 1.1f, sides);
            trim.Save($"{ModelsDir}/Platform_{suffix}_Trim.obj", $"Platform_{suffix}_Trim");
        }

        private static void BuildCurvedBridge(string suffix, float width, float length, float deltaX)
        {
            int steps = 6;
            float hw = width * 0.5f;
            var top = new ObjMesh();
            var rails = new ObjMesh();
            var trim = new ObjMesh();
            for (int i = 0; i < steps; i++)
            {
                float t0 = i / (float)steps;
                float t1 = (i + 1) / (float)steps;
                float z0 = (t0 - 0.5f) * length;
                float z1 = (t1 - 0.5f) * length;
                float x0 = EaseSmooth(t0) * deltaX - deltaX * 0.5f;
                float x1 = EaseSmooth(t1) * deltaX - deltaX * 0.5f;

                Vector3 fl = new Vector3(x0 - hw, 0, z0), fr = new Vector3(x0 + hw, 0, z0);
                Vector3 bl = new Vector3(x1 - hw, 0, z1), br = new Vector3(x1 + hw, 0, z1);
                top.AddQuad(fl, bl, br, fr, width * 0.25f, (length / steps) * 0.25f);
                top.AddQuad(fl + Vector3.down * 0.28f, fr + Vector3.down * 0.28f, br + Vector3.down * 0.28f, bl + Vector3.down * 0.28f);
                top.AddQuad(fl + Vector3.down * 0.28f, bl + Vector3.down * 0.28f, bl, fl);
                top.AddQuad(fr, br, br + Vector3.down * 0.28f, fr + Vector3.down * 0.28f);

                rails.AddBox(new Vector3((x0 + x1) * 0.5f - hw - 0.14f, -0.06f, (z0 + z1) * 0.5f), new Vector3(0.28f, 0.42f, length / steps + 0.18f), 0.35f);
                rails.AddBox(new Vector3((x0 + x1) * 0.5f + hw + 0.14f, -0.06f, (z0 + z1) * 0.5f), new Vector3(0.28f, 0.42f, length / steps + 0.18f), 0.35f);
                trim.AddBox(new Vector3((x0 + x1) * 0.5f, -0.52f, (z0 + z1) * 0.5f), new Vector3(width - 0.3f, 0.52f, length / steps + 0.1f), 0.28f);
            }
            top.Save($"{ModelsDir}/Platform_{suffix}_Top.obj", $"Platform_{suffix}_Top");
            rails.Save($"{ModelsDir}/Platform_{suffix}_Rails.obj", $"Platform_{suffix}_Rails");
            trim.Save($"{ModelsDir}/Platform_{suffix}_Trim.obj", $"Platform_{suffix}_Trim");
        }

        private static float EaseSmooth(float t) => t * t * (3f - 2f * t);

        // ---------------- PBR URP MATERIALS ----------------
        private static void GenerateMaterials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default");

            // Armored Hero Ball materials (Image 1!)
            MakeMat("Mat_BallHero", lit, Palette.BallSkins[0].Primary, "tex_ball_pattern.png", "tex_ball_normal.png", "tex_ball_emissive.png", Palette.BallSkins[0].Emission * 0.9f, 0.78f, 0.84f);
            MakeMat("Mat_BallAccent", lit, Palette.SteelDark, null, null, null, Color.black, 0.72f, 0.78f);
            MakeMat("Mat_BallGlow", lit, Palette.BallSkins[0].Emission, null, null, null, Palette.BallSkins[0].Emission * 1.9f, 0.1f, 0.9f);

            // Track decks, wood rails, stone underside trim
            MakeMat("Mat_TrackCobble", lit, Color.white, "tex_cobble_albedo.png", "tex_cobble_normal.png", null, Color.black, 0.05f, 0.36f);
            MakeMat("Mat_TrackChecker", lit, Color.white, "tex_track_checker.png", "tex_track_checker_normal.png", null, Color.black, 0.08f, 0.52f);
            MakeMat("Mat_TrackNarrow", lit, Color.white, "tex_track_narrow.png", null, null, Color.black, 0.05f, 0.48f);
            MakeMat("Mat_WoodRail", lit, Color.white, "tex_wood_albedo.png", "tex_wood_normal.png", null, Color.black, 0.04f, 0.32f);
            MakeMat("Mat_StoneTrim", lit, Palette.StoneTrim, "tex_cobble_albedo.png", "tex_cobble_normal.png", null, Color.black, 0.06f, 0.30f);
            MakeMat("Mat_BrassGear", lit, Palette.BrassGear, null, null, null, Palette.BrassGear * 0.15f, 0.82f, 0.76f);
            MakeMat("Mat_SteelDark", lit, Palette.SteelDark, null, null, null, Color.black, 0.78f, 0.68f);

            MakeMat("Mat_PlatformMoving", lit, Palette.PlatformMoving, "tex_track_checker.png", "tex_track_checker_normal.png", null, Palette.PlatformMoving * 0.15f, 0.15f, 0.62f);
            MakeMat("Mat_JumpPad", lit, Color.white, "tex_jump_pad.png", null, "tex_jump_pad.png", Palette.JumpPadGlow * 0.55f, 0.12f, 0.65f);
            MakeMat("Mat_Checkpoint", lit, Palette.CheckpointIdle, "tex_track_checker.png", null, null, Palette.CheckpointIdle * 0.65f, 0.18f, 0.68f);

            // Collectibles
            MakeMat("Mat_CoinGold", lit, Palette.Hex("#FFE045"), "tex_coin_face.png", "tex_coin_normal.png", null, Palette.CoinGold * 0.48f, 0.38f, 0.78f);
            MakeMat("Mat_GemCyan", lit, Palette.GemCyan, null, null, null, Palette.GemCyan * 0.88f, 0.22f, 0.94f);
            MakeMat("Mat_DiamondIce", lit, Palette.DiamondIce, null, null, null, Palette.GemCyan * 1.15f, 0.35f, 0.98f);
            MakeMat("Mat_RewardAmber", lit, Palette.RewardAmber, null, null, null, Palette.RewardAmber * 0.45f, 0.75f, 0.85f);

            // Obstacles
            MakeMat("Mat_StarCube", lit, Color.white, "tex_star_cube.png", null, "tex_star_cube.png", Palette.ObstacleStarYellow * 0.22f, 0.14f, 0.64f);
            MakeMat("Mat_StripesRed", lit, Color.white, "tex_stripes_red.png", null, null, Color.black, 0.12f, 0.58f);
            MakeMat("Mat_SpikesRed", lit, Palette.ObstacleRed, null, null, null, Palette.ObstacleRed * 0.18f, 0.38f, 0.74f);
            MakeMat("Mat_BarrelBlue", lit, Palette.ObstacleBlue, null, null, null, Color.black, 0.22f, 0.60f);

            // Environment (separate lush grass, cliff strata, tree canopy, coastal rock, wood, flowers, gazebo!)
            MakeMat("Mat_IslandGrass", lit, Palette.GrassTop, null, null, null, Color.black, 0f, 0.28f);
            MakeMat("Mat_CliffStrata", lit, Color.white, "tex_cliff_strata.png", null, null, Color.black, 0f, 0.18f);
            MakeMat("Mat_PalmGreen", lit, Palette.GrassDark, null, null, null, Color.black, 0f, 0.30f);
            MakeMat("Mat_Cloud", lit, Palette.CloudWhite, null, null, null, Palette.CloudWhite * 0.12f, 0f, 0.15f);
            MakeMat("Mat_Rock", lit, Palette.RockGrey, null, null, null, Color.black, 0f, 0.22f);
            MakeMat("Mat_Mountain", lit, Palette.Hex("#73AEE6"), null, null, null, Color.black, 0f, 0.18f);
            MakeMat("Mat_Wood", lit, Color.white, "tex_wood_albedo.png", "tex_wood_normal.png", null, Color.black, 0f, 0.26f);
            MakeMat("Mat_Water", lit, Color.white, "tex_water_caustics.png", null, null, Palette.WaterTurquoise * 0.12f, 0.18f, 0.88f);
            MakeMat("Mat_GazeboCream", lit, Palette.GazeboCream, null, null, null, Color.black, 0f, 0.28f);
            MakeMat("Mat_GazeboRoof", lit, Palette.GazeboRoof, null, null, null, Color.black, 0f, 0.34f);
            MakeMat("Mat_Flowers", lit, Palette.FlowerPink, null, null, null, Palette.FlowerPink * 0.2f, 0f, 0.35f);
            MakeMat("Mat_PortalEmerald", lit, Palette.PortalEmerald, null, null, null, Palette.PortalEmerald * 1.85f, 0.1f, 0.9f);
            MakeMat("Mat_EnergyCrimson", lit, Palette.ObstacleRed, null, null, null, Palette.ObstacleRed * 1.75f, 0.1f, 0.9f);
            MakeMat("Mat_CrystalPurple", lit, Palette.Hex("#C56CFF"), null, null, null, Palette.Hex("#B84DFF") * 1.25f, 0.25f, 0.94f);
            MakeMat("Mat_NeonCyan", lit, Palette.GemCyan, null, null, null, Palette.GemCyan * 1.45f, 0.25f, 0.94f);
            MakeMat("Mat_FinishBanner", lit, Color.white, "tex_finish_banner.png", null, null, Color.black, 0.05f, 0.42f);

            // Transparent glowing portal beam material
            string beamPath = $"{MaterialsDir}/Mat_PortalBeam.mat";
            var beamMat = AssetDatabase.LoadAssetAtPath<Material>(beamPath);
            if (beamMat == null)
            {
                beamMat = new Material(unlit);
                AssetDatabase.CreateAsset(beamMat, beamPath);
            }
            var beamTex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/tex_portal_beam.png");
            if (beamTex != null) beamMat.mainTexture = beamTex;
            beamMat.color = new Color(0.22f, 1f, 0.56f, 0.55f);
            beamMat.SetFloat("_Surface", 1f);
            beamMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            beamMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            beamMat.SetInt("_ZWrite", 0);
            beamMat.renderQueue = 3000;
            EditorUtility.SetDirty(beamMat);

            // Procedural Skybox
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                string skyPath = $"{MaterialsDir}/Mat_SkyProcedural.mat";
                var skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
                if (skyMat == null)
                {
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, skyPath);
                }
                if (skyMat.HasProperty("_SkyTint")) skyMat.SetColor("_SkyTint", Palette.SkyTop);
                if (skyMat.HasProperty("_GroundColor")) skyMat.SetColor("_GroundColor", Palette.SkyHorizon);
                if (skyMat.HasProperty("_AtmosphereThickness")) skyMat.SetFloat("_AtmosphereThickness", 0.72f);
                if (skyMat.HasProperty("_Exposure")) skyMat.SetFloat("_Exposure", 1.18f);
                EditorUtility.SetDirty(skyMat);
            }
        }

        private static Material MakeMat(string name, Shader shader, Color baseCol, string texFile, string normalFile, string emissiveFile, Color emissiveCol, float metallic, float smooth)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", baseCol);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smooth);
            if (!string.IsNullOrEmpty(texFile))
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{texFile}");
                if (tex != null) mat.SetTexture("_BaseMap", tex);
            }
            if (!string.IsNullOrEmpty(normalFile))
            {
                var ntex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{normalFile}");
                if (ntex != null)
                {
                    mat.EnableKeyword("_NORMALMAP");
                    mat.SetTexture("_BumpMap", ntex);
                    mat.SetFloat("_BumpScale", 0.9f);
                }
            }
            if (emissiveCol.maxColorComponent > 0.01f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissiveCol);
                if (!string.IsNullOrEmpty(emissiveFile))
                {
                    var etex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexturesDir}/{emissiveFile}");
                    if (etex != null) mat.SetTexture("_EmissionMap", etex);
                }
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ---------------- MULTI-PART PREFABS ----------------
        private static void GeneratePrefabs()
        {
            BuildBallPrefab();

            BuildLayeredPlatformPrefab("Straight", "Mat_TrackCobble", "Mat_WoodRail", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("Wide", "Mat_TrackCobble", "Mat_WoodRail", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("Narrow", "Mat_TrackNarrow", "Mat_WoodRail", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("Moving", "Mat_PlatformMoving", "Mat_BrassGear", "Mat_SteelDark");
            BuildLayeredPlatformPrefab("Hex", "Mat_TrackChecker", "Mat_BrassGear", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("Circle", "Mat_TrackCobble", "Mat_WoodRail", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("CurveLeft", "Mat_TrackCobble", "Mat_WoodRail", "Mat_StoneTrim");
            BuildLayeredPlatformPrefab("CurveRight", "Mat_TrackCobble", "Mat_WoodRail", "Mat_StoneTrim");
            BuildJumpPadPrefab();
            BuildCheckpointPrefab();
            BuildModelPrefab("Platform_Floating", $"{PrefabsDir}/Platforms", "Mat_TrackCobble", true, false);
            BuildModelPrefab("Platform_Ramp", $"{PrefabsDir}/Platforms", "Mat_TrackCobble", true, false);

            // Collectibles
            BuildCoinPrefab();
            BuildCollectiblePrefab("Collectible_Gem", "Mat_GemCyan", CollectibleType.Gem);
            BuildCollectiblePrefab("Collectible_Diamond", "Mat_DiamondIce", CollectibleType.Diamond);
            BuildCollectiblePrefab("Collectible_Crown", "Mat_RewardAmber", CollectibleType.Crown);
            BuildCollectiblePrefab("Collectible_Star", "Mat_CoinGold", CollectibleType.Star);

            // 6 Power-Up Pickups
            BuildPowerUpPrefab("PowerUp_Magnet", "Collectible_Star", "Mat_CoinGold", PowerUpType.Magnet);
            BuildPowerUpPrefab("PowerUp_Shield", "Env_PortalRing", "Mat_NeonCyan", PowerUpType.Shield);
            BuildPowerUpPrefab("PowerUp_SpeedBoost", "Collectible_Gem", "Mat_PortalEmerald", PowerUpType.SpeedBoost);
            BuildPowerUpPrefab("PowerUp_DoubleCoins", "Collectible_Coin", "Mat_RewardAmber", PowerUpType.DoubleCoins);
            BuildPowerUpPrefab("PowerUp_SlowMotion", "Collectible_Diamond", "Mat_CrystalPurple", PowerUpType.SlowMotion);
            BuildPowerUpPrefab("PowerUp_ExtraLife", "Collectible_Crown", "Mat_EnergyCrimson", PowerUpType.ExtraLife);

            // Multi-part Obstacles
            BuildObstaclePair("Obstacle_Barrier", "Mat_StripesRed", "Obstacle_BarrierFrame", "Mat_SteelDark", "Hit a Barrier!");
            BuildObstaclePair("Obstacle_Spikes", "Mat_SpikesRed", "Obstacle_SpikesBase", "Mat_SteelDark", "Hit Spikes!");
            BuildObstaclePair("Obstacle_RotatingBar", "Mat_StripesRed", "Obstacle_RotBase", "Mat_BrassGear", "Swept by Rotating Bar!");
            BuildObstaclePair("Obstacle_SwingingMallet", "Mat_StripesRed", "Obstacle_MalletPole", "Mat_BrassGear", "Hit by Swinging Mallet!");
            BuildObstaclePair("Obstacle_MovingBlock", "Mat_StarCube", "Obstacle_BlockCorners", "Mat_BrassGear", "Hit a Star Block!");
            BuildObstaclePair("Obstacle_Barrel", "Mat_BarrelBlue", "Obstacle_BarrelHoops", "Mat_SteelDark", "Hit a Barrel!");
            BuildObstaclePair("Obstacle_Spinner", "Mat_StripesRed", "Obstacle_RotBase", "Mat_SteelDark", "Hit by Spinner!");
            BuildObstaclePair("Obstacle_EnergyBarrier", "Mat_EnergyCrimson", "Obstacle_EnergyPosts", "Mat_SteelDark", "Hit Energy Barrier!");
            BuildObstaclePair("Obstacle_RingGate", "Mat_StripesRed", "Obstacle_RingStand", "Mat_BrassGear", "Hit Spinning Ring!");

            // Multi-part Environment
            BuildPairPrefab("Env_FloatingIsland", $"{PrefabsDir}/Environment", "Env_IslandGrass", "Mat_IslandGrass", "Env_IslandCliff", "Mat_CliffStrata", "Grass", "Cliff");
            BuildPairPrefab("Env_IslandLarge", $"{PrefabsDir}/Environment", "Env_IslandLgGrass", "Mat_IslandGrass", "Env_IslandLgCliff", "Mat_CliffStrata", "Grass", "Cliff");
            BuildPairPrefab("Env_TreeCube", $"{PrefabsDir}/Environment", "Env_TreeTrunk", "Mat_Wood", "Env_TreeCanopy", "Mat_IslandGrass", "Trunk", "Canopy");
            BuildPairPrefab("Env_TreePalm", $"{PrefabsDir}/Environment", "Env_PalmTrunk", "Mat_Wood", "Env_PalmLeaves", "Mat_PalmGreen", "Trunk", "Canopy");
            BuildPairPrefab("Env_Gazebo", $"{PrefabsDir}/Environment", "Env_GazeboBase", "Mat_GazeboCream", "Env_GazeboRoof", "Mat_GazeboRoof", "Base", "Roof");
            BuildFinishPortalPrefab();

            BuildModelPrefab("Env_BrassGear", $"{PrefabsDir}/Environment", "Mat_BrassGear", false, false);
            BuildModelPrefab("Env_Flowers", $"{PrefabsDir}/Environment", "Mat_Flowers", false, false);
            BuildModelPrefab("Env_CrystalCluster", $"{PrefabsDir}/Environment", "Mat_CrystalPurple", false, false);
            BuildModelPrefab("Env_CyberTower", $"{PrefabsDir}/Environment", "Mat_NeonCyan", false, false);
            BuildModelPrefab("Env_CloudBank", $"{PrefabsDir}/Environment", "Mat_Cloud", false, false);
            BuildModelPrefab("Env_CandyLollipop", $"{PrefabsDir}/Environment", "Mat_StripesRed", false, false);
            BuildModelPrefab("Env_Cloud", $"{PrefabsDir}/Environment", "Mat_Cloud", false, false);
            BuildModelPrefab("Env_Rock", $"{PrefabsDir}/Environment", "Mat_Rock", false, false);
            BuildModelPrefab("Env_Mountain", $"{PrefabsDir}/Environment", "Mat_Mountain", false, false);
            BuildModelPrefab("Env_ArchGate", $"{PrefabsDir}/Environment", "Mat_StripesRed", false, false);
            BuildModelPrefab("Env_Fence", $"{PrefabsDir}/Environment", "Mat_Wood", false, false);
            BuildModelPrefab("Env_WaterPlane", $"{PrefabsDir}/Environment", "Mat_Water", false, false);
        }

        private static void BuildBallPrefab()
        {
            var root = new GameObject("PlayerBall");
            root.tag = "Player";
            var rb = root.AddComponent<Rigidbody>(); rb.mass = 1.2f;
            var sc = root.AddComponent<SphereCollider>(); sc.radius = GameConstants.BallRadius;

            var vis = new GameObject("Visual");
            vis.transform.SetParent(root.transform, false);
            var shell = InstantiateObj("Ball_Hero", "Mat_BallHero", vis.transform); shell.name = "Shell";
            var accent = InstantiateObj("Ball_AccentRings", "Mat_BallAccent", vis.transform); accent.name = "Accent_Rings";
            var glow = InstantiateObj("Ball_GlowRings", "Mat_BallGlow", vis.transform); glow.name = "Glow_Core";

            var ptLight = new GameObject("HeroGlowLight");
            ptLight.transform.SetParent(root.transform, false);
            ptLight.transform.localPosition = new Vector3(0, 0.25f, 0);
            var l = ptLight.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = Palette.BallSkins[0].Emission;
            l.intensity = 1.6f;
            l.range = 4.2f;

            var trail = root.AddComponent<TrailRenderer>();
            trail.time = 0.28f;
            trail.startWidth = 0.56f;
            trail.endWidth = 0.04f;
            string trailMatPath = $"{MaterialsDir}/Mat_BallTrail.mat";
            var trailMat = AssetDatabase.LoadAssetAtPath<Material>(trailMatPath);
            if (trailMat == null)
            {
                var ts = Shader.Find("Sprites/Default");
                trailMat = new Material(ts) { color = Color.white };
                AssetDatabase.CreateAsset(trailMat, trailMatPath);
            }
            else
            {
                trailMat.shader = Shader.Find("Sprites/Default");
                trailMat.color = Color.white;
                EditorUtility.SetDirty(trailMat);
            }
            AssetDatabase.SaveAssets();
            trail.sharedMaterial = trailMat;

            root.AddComponent<BallVisualFX>();
            root.AddComponent<BallSkinApplier>();
            root.AddComponent<BallController>();

            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Player/PlayerBall.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildLayeredPlatformPrefab(string suffix, string topMat, string railMat, string trimMat)
        {
            var root = new GameObject($"Platform_{suffix}");
            var top = InstantiateObj($"Platform_{suffix}_Top", topMat, root.transform); top.name = "TopDeck";
            foreach (var mf in top.GetComponentsInChildren<MeshFilter>()) mf.gameObject.AddComponent<MeshCollider>();

            var rails = InstantiateObj($"Platform_{suffix}_Rails", railMat, root.transform); rails.name = "SideRails";
            foreach (var mf in rails.GetComponentsInChildren<MeshFilter>()) mf.gameObject.AddComponent<MeshCollider>();

            var trim = InstantiateObj($"Platform_{suffix}_Trim", trimMat, root.transform); trim.name = "StoneTrim";
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Platforms/Platform_{suffix}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildJumpPadPrefab()
        {
            var root = new GameObject("Platform_JumpPad");
            var top = InstantiateObj("Platform_JumpPad_Top", "Mat_JumpPad", root.transform); top.name = "TopDeck";
            foreach (var mf in top.GetComponentsInChildren<MeshFilter>()) mf.gameObject.AddComponent<MeshCollider>();
            InstantiateObj("Platform_JumpPad_Rails", "Mat_BrassGear", root.transform).name = "SideRails";
            InstantiateObj("Platform_JumpPad_Trim", "Mat_SteelDark", root.transform).name = "StoneTrim";
            var trig = root.AddComponent<BoxCollider>(); trig.isTrigger = true; trig.center = new Vector3(0, 0.35f, 0); trig.size = new Vector3(3.8f, 0.7f, 5.2f);
            root.AddComponent<JumpPad>();
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Platforms/Platform_JumpPad.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildCheckpointPrefab()
        {
            var root = new GameObject("Platform_Checkpoint");
            var top = InstantiateObj("Platform_Checkpoint_Top", "Mat_Checkpoint", root.transform); top.name = "TopDeck";
            foreach (var mf in top.GetComponentsInChildren<MeshFilter>()) mf.gameObject.AddComponent<MeshCollider>();
            InstantiateObj("Platform_Checkpoint_Rails", "Mat_BrassGear", root.transform).name = "SideRails";
            InstantiateObj("Platform_Checkpoint_Trim", "Mat_SteelDark", root.transform).name = "StoneTrim";
            var gate = InstantiateObj("Env_PortalRing", "Mat_PortalEmerald", root.transform);
            gate.name = "CheckpointRing";
            gate.transform.localScale = new Vector3(0.85f, 1f, 0.85f);
            gate.transform.localPosition = new Vector3(0, 0.1f, 0);
            var trig = root.AddComponent<BoxCollider>(); trig.isTrigger = true; trig.center = new Vector3(0, 1.5f, 0); trig.size = new Vector3(5.4f, 3.0f, 1.4f);
            root.AddComponent<Checkpoint>();
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Platforms/Platform_Checkpoint.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildCoinPrefab()
        {
            var root = new GameObject("Collectible_Coin");
            InstantiateObj("Collectible_Coin", "Mat_CoinGold", root.transform).name = "Disc";
            InstantiateObj("Collectible_CoinRim", "Mat_RewardAmber", root.transform).name = "Rim";
            var col = root.AddComponent<SphereCollider>(); col.isTrigger = true; col.radius = 0.65f;
            var item = root.AddComponent<CollectibleItem>(); item.type = CollectibleType.Coin;
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Collectibles/Collectible_Coin.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildCollectiblePrefab(string objName, string matName, CollectibleType type)
        {
            var root = new GameObject(objName);
            InstantiateObj(objName, matName, root.transform);
            var col = root.AddComponent<SphereCollider>(); col.isTrigger = true; col.radius = 0.66f;
            var item = root.AddComponent<CollectibleItem>(); item.type = type;
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Collectibles/{objName}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildPowerUpPrefab(string prefabName, string meshObj, string matName, PowerUpType type)
        {
            var root = new GameObject(prefabName);
            var core = InstantiateObj(meshObj, matName, root.transform);
            core.transform.localScale = meshObj.Contains("Ring") ? Vector3.one * 0.22f : Vector3.one * 1.15f;
            var halo = InstantiateObj("Ball_GlowRings", "Mat_BallGlow", root.transform);
            halo.transform.localScale = Vector3.one * 1.35f;
            var col = root.AddComponent<SphereCollider>(); col.isTrigger = true; col.radius = 0.78f;
            var pu = root.AddComponent<PowerUpItem>(); pu.type = type;
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Collectibles/{prefabName}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildObstaclePair(string mainObj, string mainMat, string partObj, string partMat, string failMsg)
        {
            var root = new GameObject(mainObj);
            var m = InstantiateObj(mainObj, mainMat, root.transform); m.name = "Body";
            var p = InstantiateObj(partObj, partMat, root.transform); p.name = "Frame";

            foreach (var mf in m.GetComponentsInChildren<MeshFilter>())
            {
                var mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.convex = true; mc.isTrigger = false;
                var h = mf.gameObject.AddComponent<HazardTrigger>(); h.failMessage = failMsg;
            }
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Obstacles/{mainObj}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildPairPrefab(string name, string folder, string aObj, string aMat, string bObj, string bMat, string aName, string bName)
        {
            var root = new GameObject(name);
            var a = InstantiateObj(aObj, aMat, root.transform); a.name = aName;
            var b = InstantiateObj(bObj, bMat, root.transform); b.name = bName;
            PrefabUtility.SaveAsPrefabAsset(root, $"{folder}/{name}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildFinishPortalPrefab()
        {
            var root = new GameObject("Env_FinishPortal");
            var grass = InstantiateObj("Env_IslandLgGrass", "Mat_IslandGrass", root.transform);
            grass.name = "Grass"; grass.transform.localPosition = new Vector3(0, -0.35f, 0);
            var cliff = InstantiateObj("Env_IslandLgCliff", "Mat_CliffStrata", root.transform);
            cliff.name = "Cliff"; cliff.transform.localPosition = new Vector3(0, -0.35f, 0);
            var gate = InstantiateObj("Env_ArchGate", "Mat_StripesRed", root.transform);
            gate.name = "Gate"; gate.transform.localScale = Vector3.one * 1.15f;
            var ring = InstantiateObj("Env_PortalRing", "Mat_PortalEmerald", root.transform);
            ring.name = "PortalRing";
            var gp = ring.AddComponent<GlowPulse>(); gp.baseColor = Palette.PortalEmerald;
            var beam = InstantiateObj("Env_PortalBeam", "Mat_PortalBeam", root.transform);
            beam.name = "PortalBeam";
            var lgo = new GameObject("PortalLight");
            lgo.transform.SetParent(root.transform, false);
            lgo.transform.localPosition = new Vector3(0, 2.2f, 0);
            var pl = lgo.AddComponent<Light>(); pl.type = LightType.Point; pl.color = Palette.PortalEmerald; pl.intensity = 3.2f; pl.range = 10f;
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabsDir}/Environment/Env_FinishPortal.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildModelPrefab(string objName, string folder, string matName, bool addMeshCollider, bool isTrigger)
        {
            var root = new GameObject(objName);
            var child = InstantiateObj(objName, matName, root.transform);
            if (addMeshCollider)
            {
                foreach (var mf in child.GetComponentsInChildren<MeshFilter>())
                {
                    var mc = mf.gameObject.AddComponent<MeshCollider>();
                    mc.convex = isTrigger; mc.isTrigger = isTrigger;
                }
            }
            PrefabUtility.SaveAsPrefabAsset(root, $"{folder}/{objName}.prefab");
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static GameObject InstantiateObj(string objName, string matName, Transform parent)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsDir}/{objName}.obj");
            var inst = asset != null ? (GameObject)PrefabUtility.InstantiatePrefab(asset) : new GameObject(objName);
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;

            var mat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsDir}/{matName}.mat");
            if (mat != null)
            {
                foreach (var r in inst.GetComponentsInChildren<Renderer>())
                    r.sharedMaterial = mat;
            }
            return inst;
        }
    }
}
