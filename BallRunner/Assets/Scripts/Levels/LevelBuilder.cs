using BallRunner.Collectibles;
using BallRunner.Core;
using BallRunner.Gameplay;
using BallRunner.Player;
using UnityEngine;

namespace BallRunner.Levels
{
    /// <summary>
    /// Builds rich themed playable levels from our redesigned multi-material low-poly prefabs.
    /// Each of the 5 levels gets its own distinct color palette, track style, skybox, lighting,
    /// floating sky islands, trees, flowers, gazebos, rope fences, gears, and glowing portal goal!
    /// </summary>
    public class LevelBuilder : MonoBehaviour
    {
        [Header("Platform Prefabs")]
        public GameObject platformStraight;
        public GameObject platformWide;
        public GameObject platformNarrow;
        public GameObject platformHex;
        public GameObject platformCircle;
        public GameObject platformCurveLeft;
        public GameObject platformCurveRight;
        public GameObject platformFloating;
        public GameObject platformMoving;
        public GameObject platformJumpPad;
        public GameObject platformRamp;
        public GameObject platformCheckpoint;

        [Header("Obstacle Prefabs")]
        public GameObject obstacleBarrier;
        public GameObject obstacleEnergyBarrier;
        public GameObject obstacleSpikes;
        public GameObject obstacleRotatingBar;
        public GameObject obstacleRingGate;
        public GameObject obstacleSwingingMallet;
        public GameObject obstacleMovingBlock;
        public GameObject obstacleBarrel;
        public GameObject obstacleSpinner;

        [Header("Collectible Prefabs")]
        public GameObject collectibleCoin;
        public GameObject collectibleGem;
        public GameObject collectibleDiamond;
        public GameObject collectibleCrown;
        public GameObject collectibleStar;

        [Header("PowerUp Prefabs")]
        public GameObject powerUpMagnet;
        public GameObject powerUpShield;
        public GameObject powerUpSpeedBoost;
        public GameObject powerUpDoubleCoins;
        public GameObject powerUpSlowMotion;
        public GameObject powerUpExtraLife;

        [Header("Environment Prefabs")]
        public GameObject envFloatingIsland;
        public GameObject envIslandLarge;
        public GameObject envTreePalm;
        public GameObject envTreeCube;
        public GameObject envCloud;
        public GameObject envRock;
        public GameObject envMountain;
        public GameObject envArchGate;
        public GameObject envFence;
        public GameObject envWaterPlane;
        public GameObject envGazebo;
        public GameObject envFinishPortal;
        public GameObject envBrassGear;
        public GameObject envFlowers;
        public GameObject envCrystalCluster;
        public GameObject envCyberTower;
        public GameObject envCloudBank;
        public GameObject envCandyLollipop;

        [Header("Alternate Materials")]
        public Material matTrackCobble;
        public Material matTrackChecker;

        [Header("Scene References")]
        public BallController playerBall;
        public Transform levelContainer;
        public bool isMenuBackdrop = false;

        private void Start()
        {
            int levelNum = isMenuBackdrop ? 1 : GameManager.SelectedLevel;
            BuildLevel(levelNum);
        }

        public void BuildLevel(int levelNumber)
        {
            if (levelContainer != null)
            {
                for (int i = levelContainer.childCount - 1; i >= 0; i--)
                    Destroy(levelContainer.GetChild(i).gameObject);
            }
            else
            {
                var root = new GameObject("GeneratedLevel");
                levelContainer = root.transform;
            }

            LevelDefinition def = LevelDefinitions.GetLevel(levelNumber);
            int themeIdx = Mathf.Clamp(levelNumber - 1, 0, Palette.LevelThemes.Length - 1);
            Palette.LevelTheme theme = Palette.LevelThemes[themeIdx];

            ApplyThemeAtmosphere(theme);

            float cursorZ = 0f;
            float cursorY = 0f;
            float cursorX = 0f;

            // Stylized Start Gate (placed cleanly behind spawn so camera never clips)
            if (envArchGate != null)
            {
                var startGate = Instantiate(envArchGate, new Vector3(0f, cursorY, -0.8f), Quaternion.identity, levelContainer);
                startGate.name = "StartGate";
                startGate.transform.localScale = new Vector3(1.25f, 1.40f, 1.15f);
            }

            // Showcase hero ball on menu backdrop right on the start plaza
            if (isMenuBackdrop && playerBall != null)
            {
                playerBall.transform.position = new Vector3(0f, 0.56f, 3.8f);
            }

            for (int i = 0; i < def.segments.Count; i++)
            {
                SegmentDef s = def.segments[i];

                if (s.type == SegmentType.Gap)
                {
                    cursorZ += s.length;
                    continue;
                }

                float centerZ = cursorZ + s.length * 0.5f;
                float segX = cursorX + s.offsetX;
                if (s.type == SegmentType.CurveLeft || s.type == SegmentType.CurveRight)
                    segX = cursorX + s.curveDeltaX * 0.5f;

                Vector3 segPos = new Vector3(segX, cursorY, centerZ);

                if (s.type == SegmentType.BranchSplit)
                {
                    // Dual parallel routes: Left Wide/Safe + Right Narrow/Bonus Gems!
                    if (platformStraight != null)
                    {
                        var leftBranch = Instantiate(platformStraight, new Vector3(cursorX - 2.6f, cursorY, centerZ), Quaternion.identity, levelContainer);
                        leftBranch.name = $"Seg_{i:00}_BranchL";
                        ApplyThemeToPlatform(leftBranch, SegmentType.Straight, theme);
                    }
                    if (platformNarrow != null)
                    {
                        var rightBranch = Instantiate(platformNarrow, new Vector3(cursorX + 2.6f, cursorY, centerZ), Quaternion.identity, levelContainer);
                        rightBranch.name = $"Seg_{i:00}_BranchR";
                        ApplyThemeToPlatform(rightBranch, SegmentType.Narrow, theme);
                    }
                    if (collectibleGem != null)
                        Instantiate(collectibleGem, new Vector3(cursorX + 2.6f, cursorY + 1.3f, centerZ), Quaternion.identity, levelContainer);
                    if (collectibleCoin != null)
                    {
                        for (int c = 0; c < 3; c++)
                            Instantiate(collectibleCoin, new Vector3(cursorX - 2.6f, cursorY + 0.95f, cursorZ + 2f + c * 3f), Quaternion.identity, levelContainer);
                    }
                    SpawnScenery(centerZ, cursorY, i, theme, levelNumber, cursorX);
                    cursorZ += s.length;
                    continue;
                }

                GameObject prefab = s.type switch
                {
                    SegmentType.Wide => platformWide,
                    SegmentType.Narrow => platformNarrow,
                    SegmentType.Hex => platformHex ?? platformFloating,
                    SegmentType.Circle => platformCircle ?? platformWide,
                    SegmentType.CurveLeft => platformCurveLeft ?? platformStraight,
                    SegmentType.CurveRight => platformCurveRight ?? platformStraight,
                    SegmentType.Floating => platformFloating,
                    SegmentType.Moving => platformMoving,
                    SegmentType.JumpPad => platformJumpPad,
                    SegmentType.Ramp => platformRamp,
                    SegmentType.Checkpoint => platformCheckpoint,
                    _ => platformStraight
                };

                if (prefab != null)
                {
                    var go = Instantiate(prefab, segPos, Quaternion.identity, levelContainer);
                    go.name = $"Seg_{i:00}_{s.type}";
                    ApplyThemeToPlatform(go, s.type, theme);

                    if (envBrassGear != null && (s.type == SegmentType.Wide || s.type == SegmentType.Straight || s.type == SegmentType.Circle) && i % 2 == 1)
                    {
                        var gearL = Instantiate(envBrassGear, segPos + new Vector3(-2.3f, -1.0f, 0f), Quaternion.Euler(0f, 90f, 0f), levelContainer);
                        gearL.transform.localScale = Vector3.one * 0.95f;
                        var spinL = gearL.AddComponent<AmbientSpin>();
                        spinL.axis = Vector3.forward; spinL.speed = 38f;
                    }

                    if (s.type == SegmentType.Moving)
                    {
                        var mp = go.GetComponent<MovingPlatform>() ?? go.AddComponent<MovingPlatform>();
                        mp.moveAxis = Vector3.right;
                        mp.amplitude = s.movingAmp > 0f ? s.movingAmp : 2.2f;
                        mp.speed = s.movingSpeed > 0f ? s.movingSpeed : 1.6f;
                        mp.phaseOffset = i * 0.9f;
                    }
                    else if (s.type == SegmentType.JumpPad)
                    {
                        var jp = go.GetComponent<JumpPad>() ?? go.AddComponent<JumpPad>();
                        jp.upwardForce = 16.0f;
                        jp.forwardBoost = 2.8f;
                    }
                    else if (s.type == SegmentType.Checkpoint)
                    {
                        if (go.GetComponent<Checkpoint>() == null)
                            go.AddComponent<Checkpoint>();
                    }
                }

                // Spawn obstacle
                if (s.obstacle != ObstacleType.None && !isMenuBackdrop)
                {
                    float obsZ = cursorZ + s.length * Mathf.Clamp(s.obstacleZFrac, 0.2f, 0.8f);
                    float obsY = s.type == SegmentType.Ramp ? cursorY + s.heightDelta * 0.5f : cursorY;
                    SpawnObstacle(s.obstacle, new Vector3(segX + s.obstacleX, obsY, obsZ), s.movingAmp, s.movingSpeed, i);
                }

                // Spawn coins (skip segment 0 on menu backdrop so no giant coin blocks the camera/dock)
                if (s.coinLine && collectibleCoin != null && !(isMenuBackdrop && i == 0))
                {
                    int coinCount = Mathf.Max(2, Mathf.RoundToInt(s.length / 2.5f));
                    for (int c = 0; c < coinCount; c++)
                    {
                        float frac = (c + 0.5f) / coinCount;
                        float cz = cursorZ + s.length * frac;
                        float cx = (s.type == SegmentType.CurveLeft || s.type == SegmentType.CurveRight)
                            ? cursorX + (frac * frac * (3f - 2f * frac)) * s.curveDeltaX
                            : segX + s.coinX;
                        float arc = (s.type == SegmentType.JumpPad) ? Mathf.Sin(frac * Mathf.PI) * 1.1f : 0f;
                        float cy = cursorY + (s.type == SegmentType.Ramp ? s.heightDelta * frac : 0f) + 0.95f + arc;
                        var coin = Instantiate(collectibleCoin, new Vector3(cx, cy, cz), Quaternion.identity, levelContainer);
                        coin.name = $"Coin_{i}_{c}";
                    }
                }

                // Special collectibles
                float specZ = cursorZ + s.length * 0.5f;
                float specY = cursorY + (s.type == SegmentType.Ramp ? s.heightDelta * 0.5f : 0f) + 1.45f;
                if (s.hasGem && collectibleGem != null)
                    Instantiate(collectibleGem, new Vector3(segX, specY, specZ), Quaternion.identity, levelContainer);
                if (s.hasDiamond && collectibleDiamond != null)
                    Instantiate(collectibleDiamond, new Vector3(segX, specY + 0.3f, specZ + 1.4f), Quaternion.identity, levelContainer);
                if (s.hasCrown && collectibleCrown != null)
                    Instantiate(collectibleCrown, new Vector3(segX, specY + 0.25f, specZ), Quaternion.identity, levelContainer);
                if (s.hasStar && collectibleStar != null)
                    Instantiate(collectibleStar, new Vector3(segX, specY + 0.4f, specZ), Quaternion.identity, levelContainer);
                if (s.hasPowerUp && !isMenuBackdrop)
                {
                    GameObject puPrefab = s.powerUpType switch
                    {
                        PowerUpType.Magnet => powerUpMagnet,
                        PowerUpType.Shield => powerUpShield,
                        PowerUpType.SpeedBoost => powerUpSpeedBoost,
                        PowerUpType.DoubleCoins => powerUpDoubleCoins,
                        PowerUpType.SlowMotion => powerUpSlowMotion,
                        PowerUpType.ExtraLife => powerUpExtraLife,
                        _ => powerUpMagnet
                    };
                    if (puPrefab != null)
                        Instantiate(puPrefab, new Vector3(segX, specY + 0.1f, specZ + 1.2f), Quaternion.identity, levelContainer);
                }

                SpawnScenery(centerZ, cursorY, i, theme, levelNumber, segX);

                cursorZ += s.length;
                cursorY += s.heightDelta;
                cursorX += s.curveDeltaX;
            }

            // Grand Finish Line Portal Island
            Vector3 finishPos = new Vector3(cursorX, cursorY, cursorZ - 1.5f);
            if (envFinishPortal != null)
            {
                var finish = Instantiate(envFinishPortal, finishPos, Quaternion.identity, levelContainer);
                finish.name = "FinishPortal";
                finish.transform.localScale = Vector3.one * 1.1f;
                var trig = finish.AddComponent<BoxCollider>();
                trig.isTrigger = true;
                trig.center = new Vector3(0f, 2.0f, 0f);
                trig.size = new Vector3(8.5f, 5.5f, 2.0f);
                finish.AddComponent<FinishGate>();
            }
            else if (envArchGate != null)
            {
                var finish = Instantiate(envArchGate, finishPos, Quaternion.identity, levelContainer);
                finish.name = "FinishGate";
                finish.transform.localScale = Vector3.one * 1.45f;
                var trig = finish.AddComponent<BoxCollider>();
                trig.isTrigger = true;
                trig.center = new Vector3(0f, 2.0f, 0f);
                trig.size = new Vector3(8.5f, 5.0f, 1.5f);
                finish.AddComponent<FinishGate>();
            }

            // Vibrant animated caustic water sea
            if (envWaterPlane != null)
            {
                var water = Instantiate(envWaterPlane, new Vector3(0f, -10.8f, cursorZ * 0.5f), Quaternion.identity, levelContainer);
                water.name = "TropicalCausticSea";
                water.transform.localScale = new Vector3(260f, 1f, Mathf.Max(300f, cursorZ + 180f));
                var r = water.GetComponentInChildren<Renderer>();
                if (r != null && r.material != null && r.material.HasProperty("_BaseColor"))
                    r.material.SetColor("_BaseColor", theme.WaterColor);
                if (water.GetComponent<WaterScroll>() == null)
                    water.AddComponent<WaterScroll>();
            }

            // Distant stylized layered mountains far in horizon (soft framing, never blocking track!)
            if (envMountain != null)
            {
                for (int m = 0; m < 8; m++)
                {
                    float side = (m % 2 == 0) ? -1f : 1f;
                    float mx = side * (78f + (m % 3) * 22f);
                    float mz = 22f + m * (cursorZ / 6f);
                    var mt = Instantiate(envMountain, new Vector3(mx, -12f, mz), Quaternion.Euler(0f, m * 48f, 0f), levelContainer);
                    mt.transform.localScale = Vector3.one * (2.6f + (m % 3) * 0.7f);
                }
            }

            // Ambient drifting sky motes
            CreateAmbientSkyMotes(cursorZ * 0.5f, theme.AccentGlow);

            // Launch player
            if (!isMenuBackdrop && playerBall != null)
            {
                playerBall.forwardSpeed = def.forwardSpeed;
                playerBall.TeleportTo(new Vector3(0f, 1.15f, 0f));
                GameManager.Instance?.BeginGameplay(cursorZ - 1.5f, new Vector3(0f, 1.15f, 0f));
            }
        }

        private void ApplyThemeAtmosphere(Palette.LevelTheme theme)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 48f;
            RenderSettings.fogEndDistance = 175f;
            RenderSettings.fogColor = theme.FogColor;

            if (RenderSettings.skybox != null)
            {
                if (RenderSettings.skybox.HasProperty("_SkyTint"))
                    RenderSettings.skybox.SetColor("_SkyTint", theme.SkyTop);
                if (RenderSettings.skybox.HasProperty("_GroundColor"))
                    RenderSettings.skybox.SetColor("_GroundColor", theme.SkyHorizon);
            }

            var sun = FindAnyObjectByType<Light>();
            if (sun != null && sun.type == LightType.Directional)
            {
                sun.color = theme.SunColor;
                sun.intensity = theme.SunIntensity;
            }
        }

        private void ApplyThemeToPlatform(GameObject go, SegmentType type, Palette.LevelTheme theme)
        {
            if (type == SegmentType.JumpPad || type == SegmentType.Checkpoint || type == SegmentType.Moving) return;

            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                string n = r.gameObject.name;
                string pn = r.transform.parent != null ? r.transform.parent.name : string.Empty;
                if (n.Contains("Top") || n.Contains("Deck") || pn.Contains("TopDeck"))
                {
                    if (type != SegmentType.Narrow)
                    {
                        var targetMat = theme.UseCobbleTrack && matTrackCobble != null ? matTrackCobble : matTrackChecker;
                        if (targetMat != null) r.sharedMaterial = targetMat;
                    }
                    if (r.material.HasProperty("_BaseColor"))
                        r.material.SetColor("_BaseColor", theme.TrackTint);
                }
                else if (n.Contains("Rail") || n.Contains("Border") || pn.Contains("SideRails"))
                {
                    if (r.material.HasProperty("_BaseColor"))
                        r.material.SetColor("_BaseColor", theme.RailTint);
                }
            }
        }

        private void SpawnObstacle(ObstacleType type, Vector3 pos, float amp, float speed, int index)
        {
            GameObject prefab = type switch
            {
                ObstacleType.Barrier => obstacleBarrier,
                ObstacleType.EnergyBarrier => obstacleEnergyBarrier ?? obstacleBarrier,
                ObstacleType.Spikes => obstacleSpikes,
                ObstacleType.RotatingBar => obstacleRotatingBar,
                ObstacleType.RingGate => obstacleRingGate ?? obstacleRotatingBar,
                ObstacleType.SwingingMallet => obstacleSwingingMallet,
                ObstacleType.MovingBlock => obstacleMovingBlock,
                ObstacleType.Barrel => obstacleBarrel,
                ObstacleType.Spinner => obstacleSpinner,
                _ => null
            };
            if (prefab == null) return;

            Vector3 spawnPos = pos;
            if (type == ObstacleType.SwingingMallet)
                spawnPos += Vector3.up * 5.2f;
            else if (type == ObstacleType.MovingBlock)
                spawnPos += Vector3.up * 1.15f;

            var go = Instantiate(prefab, spawnPos, Quaternion.identity, levelContainer);
            go.name = $"Obs_{index:00}_{type}";

            if (type == ObstacleType.RotatingBar || type == ObstacleType.Spinner)
            {
                var rot = go.GetComponent<RotatingObstacle>() ?? go.AddComponent<RotatingObstacle>();
                rot.degreesPerSecond = Mathf.Abs(speed) > 15f ? speed : 95f;
            }
            else if (type == ObstacleType.RingGate)
            {
                var body = go.transform.Find("Body");
                var target = body != null ? body.gameObject : go;
                var rot = target.AddComponent<RotatingObstacle>();
                rot.spinAxis = Vector3.forward;
                rot.degreesPerSecond = Mathf.Abs(speed) > 15f ? speed : 95f;
            }
            else if (type == ObstacleType.SwingingMallet)
            {
                var sw = go.GetComponent<SwingingMallet>() ?? go.AddComponent<SwingingMallet>();
                sw.swingSpeed = speed > 0.5f && speed < 10f ? speed : 2.2f;
                sw.phaseOffset = index * 1.1f;
            }
            else if (type == ObstacleType.MovingBlock)
            {
                var mb = go.GetComponent<MovingBlock>() ?? go.AddComponent<MovingBlock>();
                mb.distance = amp > 0.2f ? amp : 2.2f;
                mb.speed = speed > 0.2f && speed < 10f ? speed : 2.1f;
                mb.phaseOffset = index * 0.8f;
            }
        }

        private void SpawnScenery(float z, float y, int idx, Palette.LevelTheme theme, int levelNum, float trackX)
        {
            float side = (idx % 2 == 0) ? -1f : 1f;
            float dist = 12.0f + (idx % 3) * 4.2f;
            Vector3 islandPos = new Vector3(trackX + side * dist, y - 1.6f + (idx % 2) * 1.8f, z);

            if (idx % 2 == 0 || idx % 3 == 0)
            {
                GameObject islandPrefab = (idx % 4 == 0 && envIslandLarge != null) ? envIslandLarge : envFloatingIsland;
                if (islandPrefab != null)
                {
                    var isl = Instantiate(islandPrefab, islandPos, Quaternion.Euler(0f, (idx * 37) % 360, 0f), levelContainer);
                    float sc = 0.88f + (idx % 3) * 0.24f;
                    isl.transform.localScale = Vector3.one * sc;

                    foreach (var r in isl.GetComponentsInChildren<Renderer>())
                    {
                        string rn = r.gameObject.name;
                        string rpn = r.transform.parent != null ? r.transform.parent.name : string.Empty;
                        if ((rn.Contains("Grass") || rpn.Contains("Grass")) && r.material.HasProperty("_BaseColor"))
                            r.material.SetColor("_BaseColor", theme.IslandTop);
                        else if ((rn.Contains("Cliff") || rpn.Contains("Cliff")) && r.material.HasProperty("_BaseColor"))
                            r.material.SetColor("_BaseColor", theme.IslandCliff);
                    }

                    // World-specific hero props!
                    if (levelNum == 3 && envCrystalCluster != null)
                    {
                        Instantiate(envCrystalCluster, islandPos + new Vector3(0.4f * side, 0.55f * sc, 0.3f), Quaternion.Euler(0f, idx * 44f, 0f), levelContainer);
                    }
                    else if (levelNum == 5 && envCyberTower != null)
                    {
                        var ct = Instantiate(envCyberTower, islandPos + new Vector3(0.3f * side, 0.6f * sc, 0.2f), Quaternion.identity, levelContainer);
                        ct.AddComponent<AmbientSpin>().speed = 48f;
                    }
                    else
                    {
                        GameObject treePrefab = (idx % 3 == 0 && envTreePalm != null) ? envTreePalm : envTreeCube;
                        if (treePrefab != null)
                        {
                            var tree = Instantiate(treePrefab, islandPos + new Vector3(0.45f * side, 0.55f * sc, 0.35f), Quaternion.Euler(0f, idx * 53f, 0f), levelContainer);
                            tree.transform.localScale = Vector3.one * (0.95f + (idx % 2) * 0.25f);
                            foreach (var r in tree.GetComponentsInChildren<Renderer>())
                            {
                                string tn = r.gameObject.name;
                                string tpn = r.transform.parent != null ? r.transform.parent.name : string.Empty;
                                if ((tn.Contains("Canopy") || tn.Contains("Leaves") || tpn.Contains("Canopy")) && r.material.HasProperty("_BaseColor"))
                                    r.material.SetColor("_BaseColor", theme.TreeFoliage);
                            }
                        }
                        if (levelNum == 1 && envCandyLollipop != null && idx % 4 == 0)
                            Instantiate(envCandyLollipop, islandPos + new Vector3(-0.9f * side, 0.55f * sc, -0.4f), Quaternion.identity, levelContainer);
                    }

                    if (envGazebo != null && idx % 6 == 0)
                    {
                        var gaz = Instantiate(envGazebo, islandPos + new Vector3(-1.3f * side, 0.55f * sc, -0.7f), Quaternion.Euler(0f, idx * 30f, 0f), levelContainer);
                        gaz.transform.localScale = Vector3.one * 0.85f;
                    }

                    if (envRock != null)
                        Instantiate(envRock, islandPos + new Vector3(-1.2f * side, 0.45f * sc, 0.9f), Quaternion.Euler(0f, idx * 29f, 0f), levelContainer);
                    if (envFlowers != null && idx % 2 == 0)
                        Instantiate(envFlowers, islandPos + new Vector3(1.1f * side, 0.52f * sc, -0.8f), Quaternion.Euler(0f, idx * 45f, 0f), levelContainer);
                }
            }

            if (levelNum == 4 && envCloudBank != null && idx % 2 == 0)
            {
                var bank = Instantiate(envCloudBank, new Vector3(trackX - side * (16f + (idx % 3) * 6f), y - 2.2f, z + 4f), Quaternion.identity, levelContainer);
                bank.AddComponent<CloudDrift>();
            }
            else if (envCloud != null && idx % 2 == 0)
            {
                float cloudSide = -side;
                var cloud = Instantiate(envCloud, new Vector3(trackX + cloudSide * (16f + (idx % 4) * 7f), y + 7.5f + (idx % 4) * 2.4f, z + 5f), Quaternion.identity, levelContainer);
                cloud.transform.localScale = Vector3.one * (1.05f + (idx % 3) * 0.42f);
                if (cloud.GetComponent<CloudDrift>() == null)
                    cloud.AddComponent<CloudDrift>();
            }
        }

        private void CreateAmbientSkyMotes(float midZ, Color tint)
        {
            var go = new GameObject("AmbientSkyMotes");
            go.transform.SetParent(levelContainer, false);
            go.transform.position = new Vector3(0f, 6f, midZ);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = true;
            main.loop = true;
            main.startLifetime = 4.5f;
            main.startSpeed = 0.55f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.30f);
            main.startColor = Color.Lerp(tint, Color.white, 0.55f);
            main.maxParticles = 45;
            var em = ps.emission;
            em.rateOverTime = 10f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(36f, 12f, Mathf.Max(60f, midZ * 2f));
            var r = ps.GetComponent<ParticleSystemRenderer>();
            var sh = Shader.Find("Sprites/Default");
            if (sh != null) r.material = new Material(sh);
            ps.Play();
        }
    }
}
