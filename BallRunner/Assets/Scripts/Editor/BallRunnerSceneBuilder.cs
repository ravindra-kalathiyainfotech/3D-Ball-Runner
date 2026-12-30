using System.Collections.Generic;
using BallRunner.Camera;
using BallRunner.Core;
using BallRunner.Levels;
using BallRunner.Player;
using BallRunner.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace BallRunner.EditorTools
{
    /// <summary>
    /// Builds all 5 complete, playable, visually polished scenes (MainMenu, LevelSelection,
    /// Gameplay, GameOver, LevelComplete), configures URP lighting/post-processing,
    /// registers scenes in Build Settings, and configures PC/Android player defaults.
    /// </summary>
    public static class BallRunnerSceneBuilder
    {
        private const string ScenesDir = "Assets/Scenes";

        [MenuItem("BallRunner/BUILD EVERYTHING (Assets + 5 Scenes)")]
        public static void BuildEverything()
        {
            BallRunnerAssetGenerator.GenerateAll();
            BallRunnerAudioGenerator.GenerateAll();
            BuildAllScenes();
            ConfigureProjectSettings();
            ConfigureUrpQuality();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BallRunner] Complete game built successfully! Open Assets/Scenes/MainMenu.unity to play.");
        }

        [MenuItem("BallRunner/2. Build All 5 Scenes")]
        public static void BuildAllScenes()
        {
            BuildMainMenuScene();
            BuildLevelSelectionScene();
            BuildGameplayScene();
            BuildGameOverScene();
            BuildLevelCompleteScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene($"{ScenesDir}/{GameConstants.SceneMainMenu}.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/{GameConstants.SceneLevelSelection}.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/{GameConstants.SceneGameplay}.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/{GameConstants.SceneGameOver}.unity", true),
                new EditorBuildSettingsScene($"{ScenesDir}/{GameConstants.SceneLevelComplete}.unity", true),
            };
        }

        private static void ConfigureUrpQuality()
        {
            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp != null)
            {
                urp.msaaSampleCount = 4;
                urp.shadowDistance = 75f;
                urp.shadowCascadeCount = 2;
                urp.supportsHDR = true;
                EditorUtility.SetDirty(urp);
            }
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadows = UnityEngine.ShadowQuality.All;
            QualitySettings.shadowDistance = 75f;
        }

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "BallRunnerStudio";
            PlayerSettings.productName = "BALL RUNNER";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.runInBackground = true;
        }

        private static void SetupLightingAndVolume(bool addPostProcessing = true)
        {
            var sky = AssetDatabase.LoadAssetAtPath<Material>($"{BallRunnerAssetGenerator.MaterialsDir}/Mat_SkyProcedural.mat");
            if (sky != null) RenderSettings.skybox = sky;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.AmbientSky;
            RenderSettings.ambientEquatorColor = Palette.AmbientEquator;
            RenderSettings.ambientGroundColor = Palette.AmbientGround;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 42f;
            RenderSettings.fogEndDistance = 155f;
            RenderSettings.fogColor = Palette.FogTint;

            // Warm key directional light
            var lightGo = new GameObject("Directional Light");
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = Palette.SunWarm;
            l.intensity = 1.25f;
            l.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

            // Configure main camera for URP post-processing
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();

            var urpData = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpData.renderPostProcessing = addPostProcessing;

            if (addPostProcessing)
            {
                var volGo = new GameObject("Global Volume");
                var vol = volGo.AddComponent<Volume>();
                vol.isGlobal = true;
                var profilePath = "Assets/Settings/BallRunnerPostProfile.asset";
                var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
                if (profile == null)
                {
                    profile = ScriptableObject.CreateInstance<VolumeProfile>();
                    AssetDatabase.CreateAsset(profile, profilePath);
                }
                EnsureVolumeOverrides(profile);
                vol.sharedProfile = profile;

                // Reflection probe for crisp metallic highlights on Hero Ball & Gold Coins
                var probeGo = new GameObject("SkyReflectionProbe");
                probeGo.transform.position = new Vector3(0, 4.5f, 12f);
                var probe = probeGo.AddComponent<ReflectionProbe>();
                probe.mode = ReflectionProbeMode.Realtime;
                probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
                probe.size = new Vector3(90, 40, 140);
                probe.resolution = 128;
            }
        }

        private static void EnsureVolumeOverrides(VolumeProfile profile)
        {
            if (!profile.TryGet<Tonemapping>(out var tm))
            {
                tm = profile.Add<Tonemapping>(true);
                tm.mode.Override(TonemappingMode.ACES);
            }
            if (!profile.TryGet<Bloom>(out var bloom))
            {
                bloom = profile.Add<Bloom>(true);
            }
            bloom.threshold.Override(1.02f);
            bloom.intensity.Override(0.45f);
            if (!profile.TryGet<Vignette>(out var vig))
            {
                vig = profile.Add<Vignette>(true);
            }
            vig.intensity.Override(0.18f);
            if (!profile.TryGet<ColorAdjustments>(out var ca))
            {
                ca = profile.Add<ColorAdjustments>(true);
            }
            ca.saturation.Override(15f);
            ca.contrast.Override(8f);
            EditorUtility.SetDirty(profile);
        }

        private static void CreateEventSystem()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static LevelBuilder AttachLevelBuilder(bool menuBackdrop, BallController ball)
        {
            var go = new GameObject("LevelBuilder");
            var lb = go.AddComponent<LevelBuilder>();
            lb.isMenuBackdrop = menuBackdrop;
            lb.playerBall = ball;

            lb.platformStraight = LoadPrefab("Platforms/Platform_Straight");
            lb.platformWide = LoadPrefab("Platforms/Platform_Wide");
            lb.platformNarrow = LoadPrefab("Platforms/Platform_Narrow");
            lb.platformHex = LoadPrefab("Platforms/Platform_Hex");
            lb.platformCircle = LoadPrefab("Platforms/Platform_Circle");
            lb.platformCurveLeft = LoadPrefab("Platforms/Platform_CurveLeft");
            lb.platformCurveRight = LoadPrefab("Platforms/Platform_CurveRight");
            lb.platformFloating = LoadPrefab("Platforms/Platform_Floating");
            lb.platformMoving = LoadPrefab("Platforms/Platform_Moving");
            lb.platformJumpPad = LoadPrefab("Platforms/Platform_JumpPad");
            lb.platformRamp = LoadPrefab("Platforms/Platform_Ramp");
            lb.platformCheckpoint = LoadPrefab("Platforms/Platform_Checkpoint");

            lb.obstacleBarrier = LoadPrefab("Obstacles/Obstacle_Barrier");
            lb.obstacleEnergyBarrier = LoadPrefab("Obstacles/Obstacle_EnergyBarrier");
            lb.obstacleSpikes = LoadPrefab("Obstacles/Obstacle_Spikes");
            lb.obstacleRotatingBar = LoadPrefab("Obstacles/Obstacle_RotatingBar");
            lb.obstacleRingGate = LoadPrefab("Obstacles/Obstacle_RingGate");
            lb.obstacleSwingingMallet = LoadPrefab("Obstacles/Obstacle_SwingingMallet");
            lb.obstacleMovingBlock = LoadPrefab("Obstacles/Obstacle_MovingBlock");
            lb.obstacleBarrel = LoadPrefab("Obstacles/Obstacle_Barrel");
            lb.obstacleSpinner = LoadPrefab("Obstacles/Obstacle_Spinner");

            lb.collectibleCoin = LoadPrefab("Collectibles/Collectible_Coin");
            lb.collectibleGem = LoadPrefab("Collectibles/Collectible_Gem");
            lb.collectibleDiamond = LoadPrefab("Collectibles/Collectible_Diamond");
            lb.collectibleCrown = LoadPrefab("Collectibles/Collectible_Crown");
            lb.collectibleStar = LoadPrefab("Collectibles/Collectible_Star");

            lb.powerUpMagnet = LoadPrefab("Collectibles/PowerUp_Magnet");
            lb.powerUpShield = LoadPrefab("Collectibles/PowerUp_Shield");
            lb.powerUpSpeedBoost = LoadPrefab("Collectibles/PowerUp_SpeedBoost");
            lb.powerUpDoubleCoins = LoadPrefab("Collectibles/PowerUp_DoubleCoins");
            lb.powerUpSlowMotion = LoadPrefab("Collectibles/PowerUp_SlowMotion");
            lb.powerUpExtraLife = LoadPrefab("Collectibles/PowerUp_ExtraLife");

            lb.envFloatingIsland = LoadPrefab("Environment/Env_FloatingIsland");
            lb.envIslandLarge = LoadPrefab("Environment/Env_IslandLarge");
            lb.envTreePalm = LoadPrefab("Environment/Env_TreePalm");
            lb.envTreeCube = LoadPrefab("Environment/Env_TreeCube");
            lb.envCloud = LoadPrefab("Environment/Env_Cloud");
            lb.envRock = LoadPrefab("Environment/Env_Rock");
            lb.envMountain = LoadPrefab("Environment/Env_Mountain");
            lb.envArchGate = LoadPrefab("Environment/Env_ArchGate");
            lb.envFence = LoadPrefab("Environment/Env_Fence");
            lb.envWaterPlane = LoadPrefab("Environment/Env_WaterPlane");
            lb.envGazebo = LoadPrefab("Environment/Env_Gazebo");
            lb.envFinishPortal = LoadPrefab("Environment/Env_FinishPortal");
            lb.envBrassGear = LoadPrefab("Environment/Env_BrassGear");
            lb.envFlowers = LoadPrefab("Environment/Env_Flowers");
            lb.envCrystalCluster = LoadPrefab("Environment/Env_CrystalCluster");
            lb.envCyberTower = LoadPrefab("Environment/Env_CyberTower");
            lb.envCloudBank = LoadPrefab("Environment/Env_CloudBank");
            lb.envCandyLollipop = LoadPrefab("Environment/Env_CandyLollipop");
            lb.matTrackCobble = AssetDatabase.LoadAssetAtPath<Material>($"{BallRunnerAssetGenerator.MaterialsDir}/Mat_TrackCobble.mat");
            lb.matTrackChecker = AssetDatabase.LoadAssetAtPath<Material>($"{BallRunnerAssetGenerator.MaterialsDir}/Mat_TrackChecker.mat");
            return lb;
        }

        private static GameObject LoadPrefab(string rel)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>($"{BallRunnerAssetGenerator.PrefabsDir}/{rel}.prefab");
        }

        private static Slider CreateStyledSlider(Transform parent, string name, Vector2 pos, float width)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, 36f);
            rt.anchoredPosition = pos;
            var slider = go.AddComponent<Slider>();

            var bg = UITheme.CreatePanel(go.transform, "BG", Palette.UiPanelDark, new Vector2(width, 20f), true);
            bg.anchorMin = new Vector2(0f, 0.5f); bg.anchorMax = new Vector2(1f, 0.5f); bg.sizeDelta = new Vector2(0f, 20f);

            var fillArea = new GameObject("FillArea");
            fillArea.transform.SetParent(go.transform, false);
            var fart = fillArea.AddComponent<RectTransform>();
            fart.anchorMin = new Vector2(0f, 0.5f); fart.anchorMax = new Vector2(1f, 0.5f); fart.sizeDelta = new Vector2(-16f, 20f);

            var fill = UITheme.CreatePanel(fillArea.transform, "Fill", Palette.UiAccentGreen, Vector2.zero, true);
            fill.anchorMin = Vector2.zero; fill.anchorMax = Vector2.one; fill.sizeDelta = Vector2.zero;

            var handleArea = new GameObject("HandleArea");
            handleArea.transform.SetParent(go.transform, false);
            var hart = handleArea.AddComponent<RectTransform>();
            hart.anchorMin = Vector2.zero; hart.anchorMax = Vector2.one; hart.offsetMin = Vector2.zero; hart.offsetMax = Vector2.zero;

            var handle = UITheme.CreatePanel(handleArea.transform, "Handle", Palette.UiAccentGold, new Vector2(44f, 44f), true);

            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.7f;
            return slider;
        }

        // ---------------- 1. MAIN MENU ----------------
        private static void BuildMainMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndVolume(true);

            var cam = UnityEngine.Camera.main;
            var follow = cam.gameObject.AddComponent<RunnerCameraFollow>();
            follow.orbitMode = true;
            follow.orbitPingPong = true;
            follow.orbitBaseAngle = 14f;
            follow.orbitAmplitude = 16f;
            follow.orbitCenter = new Vector3(0f, 0.72f, 6.2f);
            follow.orbitDistance = 5.4f;
            follow.orbitHeight = 2.35f;
            follow.orbitSpeedDeg = 4.5f;

            var menuBallPrefab = LoadPrefab("Player/PlayerBall");
            var menuBallGo = menuBallPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(menuBallPrefab) : null;
            BallController menuBallCtrl = null;
            if (menuBallGo != null)
            {
                menuBallGo.transform.position = new Vector3(0f, 0.58f, 6.2f);
                menuBallCtrl = menuBallGo.GetComponent<BallController>();
                var rb = menuBallGo.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            AttachLevelBuilder(true, menuBallCtrl);
            CreateEventSystem();

            var canvas = CreateCanvas("MainMenuCanvas");
            var ui = canvas.gameObject.AddComponent<MainMenuUI>();

            // 1. Top Safe-Area HUD: Settings Gear (left) + Coin & Gem Icon Pills (right)
            ui.settingsButton = UITheme.CreateIconCircleButton(canvas.transform, "SettingsBtn", UITheme.GearIconSprite, Palette.UiAccentGold, Palette.UiAccentGoldDark, 78f);
            var setBtnRt = ui.settingsButton.GetComponent<RectTransform>();
            setBtnRt.anchorMin = new Vector2(0.5f, 1f); setBtnRt.anchorMax = new Vector2(0.5f, 1f);
            setBtnRt.anchoredPosition = new Vector2(-415f, -116f);

            var coinPill = UITheme.CreateCurrencyPill(canvas.transform, "CoinsPill", UITheme.CoinIconSprite, out ui.totalCoinsText, Palette.UiAccentGoldDark, new Vector2(275f, 64f));
            coinPill.anchorMin = new Vector2(0.5f, 1f); coinPill.anchorMax = new Vector2(0.5f, 1f);
            coinPill.anchoredPosition = new Vector2(-130f, -116f);

            var gemPill = UITheme.CreateCurrencyPill(canvas.transform, "GemsPill", UITheme.GemIconSprite, out ui.totalGemsText, Palette.UiAccentBlueDark, new Vector2(255f, 64f));
            gemPill.anchorMin = new Vector2(0.5f, 1f); gemPill.anchorMax = new Vector2(0.5f, 1f);
            gemPill.anchoredPosition = new Vector2(180f, -116f);

            // 2. Layered Arcade Crest Logo ("BALL" + "RUNNER" + Ribbon)
            var logoRoot = new GameObject("LogoCrest");
            logoRoot.transform.SetParent(canvas.transform, false);
            var logo = logoRoot.AddComponent<RectTransform>();
            logo.anchorMin = new Vector2(0.5f, 1f); logo.anchorMax = new Vector2(0.5f, 1f);
            logo.sizeDelta = new Vector2(780f, 190f);
            logo.anchoredPosition = new Vector2(0f, -275f);
            ui.titleLogo = logo;

            var logoBack = UITheme.CreatePanel(logo, "BackGlow", new Color(0.05f, 0.14f, 0.34f, 0.86f), new Vector2(720f, 138f), true);
            logoBack.anchoredPosition = new Vector2(0f, 10f);
            var logoGoldRim = UITheme.CreatePanel(logoBack, "GoldRim", Palette.UiAccentGold, Vector2.zero, true);
            UITheme.Stretch(logoGoldRim, 5f);
            var logoFace = UITheme.CreatePanel(logoGoldRim, "Face", new Color(0.07f, 0.18f, 0.44f, 1f), Vector2.zero, true);
            UITheme.Stretch(logoFace, 5f);

            var ballWord = UITheme.CreateText(logoFace, "BallWord", "BALL", 68, Color.white);
            ballWord.rectTransform.anchorMin = new Vector2(0.05f, 0f); ballWord.rectTransform.anchorMax = new Vector2(0.42f, 1f);
            ballWord.rectTransform.offsetMin = Vector2.zero; ballWord.rectTransform.offsetMax = Vector2.zero;
            UITheme.AddTextStroke(ballWord, new Color(0.03f, 0.08f, 0.22f, 1f), new Vector2(3f, -3f), Palette.UiAccentBlueDark, new Vector2(0f, -6f));

            var runnerWord = UITheme.CreateText(logoFace, "RunnerWord", "RUNNER", 70, Palette.CoinGold);
            runnerWord.rectTransform.anchorMin = new Vector2(0.40f, 0f); runnerWord.rectTransform.anchorMax = new Vector2(0.96f, 1f);
            runnerWord.rectTransform.offsetMin = Vector2.zero; runnerWord.rectTransform.offsetMax = Vector2.zero;
            UITheme.AddTextStroke(runnerWord, new Color(0.28f, 0.08f, 0.02f, 1f), new Vector2(3f, -3f), Palette.UiAccentRedDark, new Vector2(0f, -6f));

            var subRibbon = UITheme.CreatePanel(logo, "SubRibbon", Palette.UiAccentBlue, new Vector2(360f, 44f), true);
            subRibbon.anchoredPosition = new Vector2(0f, -66f);
            var subRibbonSh = subRibbon.gameObject.AddComponent<Shadow>();
            subRibbonSh.effectColor = new Color(0f, 0f, 0f, 0.45f); subRibbonSh.effectDistance = new Vector2(0f, -4f);
            var sub = UITheme.CreateText(subRibbon, "Subtitle", "SKY ARCADE 3D", 22, Color.white);
            UITheme.Stretch(sub.rectTransform);
            UITheme.AddTextStroke(sub, Palette.UiPanelDark, new Vector2(1.5f, -1.5f), new Color(0f, 0f, 0f, 0.35f), new Vector2(0f, -2f));

            // 3. Center-Lower Stage & Equipped Skin Status Pill (leaves 3D Hero Ball unobstructed!)
            var stagePill = UITheme.CreatePanel(canvas.transform, "StagePill", new Color(0.05f, 0.12f, 0.28f, 0.84f), new Vector2(740f, 54f), true);
            stagePill.anchorMin = new Vector2(0.5f, 0f); stagePill.anchorMax = new Vector2(0.5f, 0f);
            stagePill.anchoredPosition = new Vector2(0f, 382f);
            ui.currentStageText = UITheme.CreateText(stagePill, "StageTxt", "STAGE 1  •  TROPICAL SKY RUN", 23, Palette.GemCyan);
            ui.currentStageText.rectTransform.anchorMin = new Vector2(0.04f, 0f); ui.currentStageText.rectTransform.anchorMax = new Vector2(0.64f, 1f);
            ui.currentStageText.rectTransform.offsetMin = Vector2.zero; ui.currentStageText.rectTransform.offsetMax = Vector2.zero;
            ui.currentStageText.alignment = TextAnchor.MiddleLeft;

            var skinChip = UITheme.CreatePanel(stagePill, "SkinChip", Palette.UiAccentPurpleDark, new Vector2(236f, 40f), true);
            skinChip.anchorMin = new Vector2(1f, 0.5f); skinChip.anchorMax = new Vector2(1f, 0.5f);
            skinChip.anchoredPosition = new Vector2(-126f, 0f);
            ui.activeSkinBadgeText = UITheme.CreateText(skinChip, "SkinTxt", "CLASSIC BALL", 19, Color.white);
            UITheme.Stretch(ui.activeSkinBadgeText.rectTransform);

            // 4. Floating Bottom Action Dock (Hero PLAY button + 3 Icon-Tile Nav Buttons)
            ui.playButton = UITheme.CreateArcadeButton(canvas.transform, "PlayBtn", "   PLAY NOW", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(740f, 122f), 46);
            var playRt = ui.playButton.GetComponent<RectTransform>();
            playRt.anchorMin = new Vector2(0.5f, 0f); playRt.anchorMax = new Vector2(0.5f, 0f);
            playRt.anchoredPosition = new Vector2(0f, 272f);
            var playIconGo = new GameObject("PlayIcon");
            playIconGo.transform.SetParent(ui.playButton.transform.Find("Face"), false);
            var playIconImg = playIconGo.AddComponent<Image>();
            playIconImg.sprite = UITheme.PlayIconSprite;
            playIconImg.preserveAspect = true;
            playIconImg.raycastTarget = false;
            var pirt = playIconImg.rectTransform;
            pirt.anchorMin = new Vector2(0.5f, 0.5f); pirt.anchorMax = new Vector2(0.5f, 0.5f);
            pirt.sizeDelta = new Vector2(46f, 46f);
            pirt.anchoredPosition = new Vector2(-150f, 0f);

            ui.levelsButton = UITheme.CreateIconTileButton(canvas.transform, "LevelsBtn", "LEVELS", UITheme.LevelsIconSprite, Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(236f, 118f));
            var lvlRt = ui.levelsButton.GetComponent<RectTransform>();
            lvlRt.anchorMin = new Vector2(0.5f, 0f); lvlRt.anchorMax = new Vector2(0.5f, 0f);
            lvlRt.anchoredPosition = new Vector2(-252f, 128f);

            ui.skinsButton = UITheme.CreateIconTileButton(canvas.transform, "SkinsBtn", "BALL SHOP", UITheme.SkinIconSprite, Palette.UiAccentPurple, Palette.UiAccentPurpleDark, new Vector2(236f, 118f));
            var sknRt = ui.skinsButton.GetComponent<RectTransform>();
            sknRt.anchorMin = new Vector2(0.5f, 0f); sknRt.anchorMax = new Vector2(0.5f, 0f);
            sknRt.anchoredPosition = new Vector2(0f, 128f);

            ui.missionsButton = UITheme.CreateIconTileButton(canvas.transform, "MissionsBtn", "MISSIONS", UITheme.TrophyIconSprite, Palette.UiAccentRed, Palette.UiAccentRedDark, new Vector2(236f, 118f));
            var misRt = ui.missionsButton.GetComponent<RectTransform>();
            misRt.anchorMin = new Vector2(0.5f, 0f); misRt.anchorMax = new Vector2(0.5f, 0f);
            misRt.anchoredPosition = new Vector2(252f, 128f);

            // Ball & Animation Shop Modal (10 Skins + 4 Animations + Double Jump Ability)
            var skinScrim = UITheme.CreatePanel(canvas.transform, "SkinModal", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(skinScrim);
            var skinCard = UITheme.CreateGameDialog(skinScrim, "Card", "BALL SHOP", Palette.UiAccentPurple, new Vector2(880, 1020), out var closeSkinX, true);
            ui.shopCoinsText = UITheme.CreateText(skinCard, "ShopCoins", "COINS: 0   •   GEMS: 0", 28, Palette.CoinGold);
            ui.shopCoinsText.rectTransform.anchoredPosition = new Vector2(0, 380);
            ui.skinNameText = UITheme.CreateText(skinCard, "Selected", "Classic Ball  •  Classic Roll", 24, Palette.GemCyan);
            ui.skinNameText.rectTransform.anchoredPosition = new Vector2(0, 338);

            UITheme.CreateText(skinCard, "SkinHdr", "10 BALL SKINS (COINS & GEMS)", 22, Palette.UiTextMuted).rectTransform.anchoredPosition = new Vector2(0, 292);
            ui.skinButtons = new Button[Palette.BallSkins.Length];
            for (int i = 0; i < Palette.BallSkins.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                var skin = Palette.BallSkins[i];
                var btn = UITheme.CreateArcadeButton(skinCard, $"Skin_{skin.Name}", skin.Name.ToUpper(), skin.Primary, Color.Lerp(skin.Primary, Color.black, 0.45f), new Vector2(360, 70), 18);
                btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(col == 0 ? -192 : 192, 232 - row * 78);
                ui.skinButtons[i] = btn;
            }

            UITheme.CreateText(skinCard, "AnimHdr", "ROLL ANIMATIONS & ABILITIES", 22, Palette.UiTextMuted).rectTransform.anchoredPosition = new Vector2(0, -148);
            ui.animButtons = new Button[Palette.BallAnims.Length];
            Color[] animColors = { Palette.UiAccentBlue, Palette.UiAccentPurple, Palette.UiAccentGold, Palette.UiAccentGreen };
            for (int i = 0; i < Palette.BallAnims.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                var anim = Palette.BallAnims[i];
                Color ac = animColors[i % animColors.Length];
                var btn = UITheme.CreateArcadeButton(skinCard, $"Anim_{anim.Name}", anim.Name.ToUpper(), ac, Color.Lerp(ac, Color.black, 0.42f), new Vector2(360, 68), 18);
                btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(col == 0 ? -192 : 192, -200 - row * 76);
                ui.animButtons[i] = btn;
            }

            ui.doubleJumpButton = UITheme.CreateArcadeButton(skinCard, "DoubleJumpBtn", "DOUBLE JUMP (120 COINS)", Palette.UiAccentRed, Palette.UiAccentRedDark, new Vector2(480, 68), 20);
            ui.doubleJumpButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -356);

            ui.closeSkinsButton = UITheme.CreateArcadeButton(skinCard, "CloseSkins", "DONE", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(280, 72), 28);
            ui.closeSkinsButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -438);
            closeSkinX?.onClick.AddListener(() => skinScrim.gameObject.SetActive(false));
            skinScrim.gameObject.SetActive(false);
            ui.skinModal = skinScrim.gameObject;

            // Missions, Achievements & Daily Challenge Modal
            var misScrim = UITheme.CreatePanel(canvas.transform, "MissionsModal", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(misScrim);
            var misCard = UITheme.CreateGameDialog(misScrim, "Card", "MISSIONS & REWARDS", Palette.UiAccentRed, new Vector2(860, 1020), out var closeMisX, true);

            ui.dailyChallengeButton = UITheme.CreateArcadeButton(misCard, "DailyBtn", "DAILY CHALLENGE", Palette.UiAccentGold, Palette.UiAccentGoldDark, new Vector2(740, 74), 22);
            ui.dailyChallengeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 355);

            UITheme.CreateText(misCard, "MisHdr", "MISSIONS", 22, Palette.CoinGold).rectTransform.anchoredPosition = new Vector2(0, 290);
            ui.missionButtons = new Button[BallRunner.SaveSystem.ProgressionManager.Missions.Length];
            for (int i = 0; i < ui.missionButtons.Length; i++)
            {
                var btn = UITheme.CreateArcadeButton(misCard, $"Mis_{i}", "", Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(740, 60), 19);
                btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 232 - i * 68);
                ui.missionButtons[i] = btn;
            }

            UITheme.CreateText(misCard, "AchHdr", "ACHIEVEMENTS", 22, Palette.GemCyan).rectTransform.anchoredPosition = new Vector2(0, -108);
            ui.achievementButtons = new Button[BallRunner.SaveSystem.ProgressionManager.Achievements.Length];
            for (int i = 0; i < ui.achievementButtons.Length; i++)
            {
                int col = i % 2;
                int row = i / 2;
                var btn = UITheme.CreateArcadeButton(misCard, $"Ach_{i}", "", Palette.UiPanelLight, Palette.UiPanelDark, new Vector2(360, 58), 15);
                btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(col == 0 ? -190 : 190, -162 - row * 64);
                ui.achievementButtons[i] = btn;
            }

            ui.closeMissionsButton = UITheme.CreateArcadeButton(misCard, "CloseMis", "CLOSE", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(280, 72), 28);
            ui.closeMissionsButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -438);
            closeMisX?.onClick.AddListener(() => misScrim.gameObject.SetActive(false));
            misScrim.gameObject.SetActive(false);
            ui.missionsModal = misScrim.gameObject;

            // Settings Modal (Music, SFX, Sensitivity, Vibration, Touch Mode, 4 Quality Tiers)
            var setScrim = UITheme.CreatePanel(canvas.transform, "SettingsModal", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(setScrim);
            var setCard = UITheme.CreateGameDialog(setScrim, "Card", "SETTINGS", Palette.UiAccentBlue, new Vector2(820, 960), out var closeSetX, true);

            var rMus = UITheme.CreatePanel(setCard, "RowMusic", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(700, 78), true);
            rMus.anchoredPosition = new Vector2(0, 310);
            UITheme.CreateText(rMus, "MusicLbl", "MUSIC", 26, Palette.UiTextLight).rectTransform.anchoredPosition = new Vector2(-220, 0);
            ui.musicSlider = CreateStyledSlider(rMus, "MusicSlider", new Vector2(95, 0), 360);

            var rSfx = UITheme.CreatePanel(setCard, "RowSfx", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(700, 78), true);
            rSfx.anchoredPosition = new Vector2(0, 215);
            UITheme.CreateText(rSfx, "SfxLbl", "SOUND FX", 26, Palette.UiTextLight).rectTransform.anchoredPosition = new Vector2(-210, 0);
            ui.sfxSlider = CreateStyledSlider(rSfx, "SfxSlider", new Vector2(95, 0), 360);

            var rSens = UITheme.CreatePanel(setCard, "RowSens", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(700, 78), true);
            rSens.anchoredPosition = new Vector2(0, 120);
            UITheme.CreateText(rSens, "SensLbl", "SENSITIVITY", 24, Palette.UiTextLight).rectTransform.anchoredPosition = new Vector2(-205, 0);
            ui.sensitivitySlider = CreateStyledSlider(rSens, "SensSlider", new Vector2(95, 0), 360);

            var rCtrl = UITheme.CreatePanel(setCard, "RowCtrl", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(700, 148));
            rCtrl.anchoredPosition = new Vector2(0, -10);
            ui.controlStatusText = UITheme.CreateText(rCtrl, "CtrlStat", "Touch Mode: Buttons", 24, Palette.GemCyan);
            ui.controlStatusText.rectTransform.anchoredPosition = new Vector2(-120, 42);
            ui.vibrationStatusText = UITheme.CreateText(rCtrl, "VibStat", "Vibration: ON", 24, Palette.CoinGold);
            ui.vibrationStatusText.rectTransform.anchoredPosition = new Vector2(160, 42);

            ui.controlButtonsToggle = UITheme.CreateArcadeButton(rCtrl, "BtnMode", "BUTTONS", Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(205, 68), 22);
            ui.controlButtonsToggle.GetComponent<RectTransform>().anchoredPosition = new Vector2(-220, -24);
            ui.controlSwipeToggle = UITheme.CreateArcadeButton(rCtrl, "SwipeMode", "SWIPE", Palette.UiAccentPurple, Palette.UiAccentPurpleDark, new Vector2(205, 68), 22);
            ui.controlSwipeToggle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -24);
            ui.vibrationToggle = UITheme.CreateArcadeButton(rCtrl, "VibBtn", "VIBRATE", Palette.UiAccentGold, Palette.UiAccentGoldDark, new Vector2(205, 68), 22);
            ui.vibrationToggle.GetComponent<RectTransform>().anchoredPosition = new Vector2(220, -24);

            var rQual = UITheme.CreatePanel(setCard, "RowQual", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(700, 128));
            rQual.anchoredPosition = new Vector2(0, -170);
            UITheme.CreateText(rQual, "QualLbl", "GRAPHICS QUALITY", 22, Palette.UiTextMuted).rectTransform.anchoredPosition = new Vector2(0, 36);
            ui.qualityLowBtn = UITheme.CreateArcadeButton(rQual, "QLow", "LOW", Palette.UiPanelLight, Palette.UiPanelDark, new Vector2(150, 62), 20);
            ui.qualityLowBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-240, -18);
            ui.qualityMedBtn = UITheme.CreateArcadeButton(rQual, "QMed", "MED", Palette.UiPanelLight, Palette.UiPanelDark, new Vector2(150, 62), 20);
            ui.qualityMedBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-80, -18);
            ui.qualityHighBtn = UITheme.CreateArcadeButton(rQual, "QHigh", "HIGH", Palette.UiPanelLight, Palette.UiPanelDark, new Vector2(150, 62), 20);
            ui.qualityHighBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(80, -18);
            ui.qualityUltraBtn = UITheme.CreateArcadeButton(rQual, "QUltra", "ULTRA", Palette.UiAccentPurple, Palette.UiAccentPurpleDark, new Vector2(150, 62), 20);
            ui.qualityUltraBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(240, -18);

            ui.closeSettingsButton = UITheme.CreateArcadeButton(setCard, "CloseSet", "SAVE & CLOSE", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(340, 82), 30);
            ui.closeSettingsButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -395);
            closeSetX?.onClick.AddListener(() => setScrim.gameObject.SetActive(false));
            setScrim.gameObject.SetActive(false);
            ui.settingsModal = setScrim.gameObject;

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{GameConstants.SceneMainMenu}.unity");
        }

        // ---------------- 2. LEVEL SELECTION ----------------
        private static void BuildLevelSelectionScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndVolume(false);
            UnityEngine.Camera.main.transform.position = new Vector3(0, 6, -12);
            UnityEngine.Camera.main.transform.LookAt(new Vector3(0, 2, 10));
            var menuBallPrefab = LoadPrefab("Player/PlayerBall");
            var menuBallGo = menuBallPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(menuBallPrefab) : null;
            BallController menuBallCtrl = null;
            if (menuBallGo != null)
            {
                menuBallGo.transform.position = new Vector3(0f, 0.58f, 6.2f);
                menuBallCtrl = menuBallGo.GetComponent<BallController>();
                var rb = menuBallGo.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            AttachLevelBuilder(true, menuBallCtrl);
            CreateEventSystem();

            var canvas = CreateCanvas("LevelSelectionCanvas");
            var ui = canvas.gameObject.AddComponent<LevelSelectionUI>();
            var scrim = UITheme.CreatePanel(canvas.transform, "BG", new Color(0.06f, 0.13f, 0.28f, 0.65f), Vector2.zero);
            UITheme.Stretch(scrim);

            var hdr = UITheme.CreateText(canvas.transform, "Title", "SELECT LEVEL", 64, Palette.CoinGold);
            hdr.rectTransform.anchoredPosition = new Vector2(0, 640);

            ui.levelButtons = new Button[GameConstants.TotalLevels];
            ui.levelLabels = new Text[GameConstants.TotalLevels];
            ui.starLabels = new Text[GameConstants.TotalLevels];

            Color[] btnColors = { Palette.UiAccentGreen, Palette.UiAccentBlue, Palette.UiAccentGold, Palette.UiAccentPurple, Palette.UiAccentRed };
            for (int i = 0; i < GameConstants.TotalLevels; i++)
            {
                float y = 410 - i * 195;
                var c = btnColors[i % btnColors.Length];
                var btn = UITheme.CreateArcadeButton(canvas.transform, $"Lvl_{i + 1}", "", c, Color.Lerp(c, Color.black, 0.42f), new Vector2(680, 152), 34);
                btn.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, y);

                var lbl = btn.GetComponentInChildren<Text>();
                lbl.rectTransform.anchoredPosition = new Vector2(0, 22);
                lbl.fontSize = 36;
                var sl = UITheme.CreateText(btn.transform.Find("Face"), "Stars", "0/3 STARS", 24, Palette.UiTextLight, TextAnchor.MiddleCenter);
                sl.rectTransform.anchoredPosition = new Vector2(0, -34);

                ui.levelButtons[i] = btn;
                ui.levelLabels[i] = lbl;
                ui.starLabels[i] = sl;
            }

            ui.backButton = UITheme.CreateArcadeButton(canvas.transform, "BackBtn", "BACK", Palette.UiPanelMid, Palette.UiPanelDark, new Vector2(320, 96), 36);
            ui.backButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -640);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{GameConstants.SceneLevelSelection}.unity");
        }

        // ---------------- 3. GAMEPLAY ----------------
        private static void BuildGameplayScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndVolume(true);

            var gmGo = new GameObject("GameManager");
            gmGo.AddComponent<GameManager>();

            var ballPrefab = LoadPrefab("Player/PlayerBall");
            var ballGo = (GameObject)PrefabUtility.InstantiatePrefab(ballPrefab);
            ballGo.transform.position = new Vector3(0f, 1.15f, 0f);
            var ball = ballGo.GetComponent<BallController>();

            var cam = UnityEngine.Camera.main;
            var follow = cam.gameObject.AddComponent<RunnerCameraFollow>();
            follow.target = ballGo.transform;
            follow.SnapToTarget();

            AttachLevelBuilder(false, ball);
            CreateEventSystem();

            var canvas = CreateCanvas("GameplayCanvas");
            var hud = canvas.gameObject.AddComponent<GameplayHUD>();
            hud.playerBall = ball;

            // Top HUD bar
            var topBar = UITheme.CreatePanel(canvas.transform, "TopHUD", Palette.UiPanelDark, new Vector2(980, 108), true);
            topBar.anchorMin = new Vector2(0.5f, 1f); topBar.anchorMax = new Vector2(0.5f, 1f);
            topBar.anchoredPosition = new Vector2(0, -76);

            hud.levelText = UITheme.CreateText(topBar, "LvlText", "LVL 1", 32, Palette.UiTextLight);
            hud.levelText.rectTransform.anchoredPosition = new Vector2(-380, 0);

            hud.coinText = UITheme.CreateText(topBar, "CoinText", "COIN 0", 30, Palette.CoinGold);
            hud.coinText.rectTransform.anchoredPosition = new Vector2(-190, 0);

            hud.gemText = UITheme.CreateText(topBar, "GemText", "GEM 0", 30, Palette.GemCyan);
            hud.gemText.rectTransform.anchoredPosition = new Vector2(-20, 0);

            hud.scoreText = UITheme.CreateText(topBar, "ScoreText", "0", 34, Palette.AccentGlowLime);
            hud.scoreText.rectTransform.anchoredPosition = new Vector2(170, 0);

            hud.livesText = UITheme.CreateText(topBar, "LivesText", "HP 3", 30, Palette.ObstacleRed);
            hud.livesText.rectTransform.anchoredPosition = new Vector2(315, 0);

            hud.pauseButton = UITheme.CreateArcadeButton(topBar, "PauseBtn", "II", Palette.UiAccentGold, Palette.UiAccentGoldDark, new Vector2(82, 74), 32);
            hud.pauseButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(430, 0);

            // Distance progress bar under top HUD
            var pBg = UITheme.CreatePanel(canvas.transform, "ProgressBG", Palette.UiPanelDark, new Vector2(680, 24), true);
            pBg.anchorMin = new Vector2(0.5f, 1f); pBg.anchorMax = new Vector2(0.5f, 1f);
            pBg.anchoredPosition = new Vector2(0, -155);
            var pFillGo = new GameObject("Fill");
            pFillGo.transform.SetParent(pBg, false);
            var pFill = pFillGo.AddComponent<Image>();
            pFill.sprite = UITheme.PillSprite;
            pFill.color = Palette.AccentGlowLime;
            pFill.type = Image.Type.Filled;
            pFill.fillMethod = Image.FillMethod.Horizontal;
            pFill.fillAmount = 0f;
            UITheme.Stretch(pFill.rectTransform, 4f);
            hud.progressFill = pFill;

            // Combo & Active Power-Up Pills under progress bar
            hud.comboText = UITheme.CreateText(canvas.transform, "ComboText", "x2 COMBO!", 32, Palette.CoinGold);
            hud.comboText.rectTransform.anchorMin = new Vector2(0.5f, 1f); hud.comboText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            hud.comboText.rectTransform.anchoredPosition = new Vector2(0, -198);
            hud.comboText.gameObject.SetActive(false);

            hud.powerUpText = UITheme.CreateText(canvas.transform, "PowerUpText", "", 26, Palette.GemCyan);
            hud.powerUpText.rectTransform.anchorMin = new Vector2(0.5f, 1f); hud.powerUpText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            hud.powerUpText.rectTransform.anchoredPosition = new Vector2(0, -238);
            hud.powerUpText.gameObject.SetActive(false);

            // Android Touch Controls Group
            var touchGroup = new GameObject("TouchControls");
            touchGroup.transform.SetParent(canvas.transform, false);
            var tgrt = touchGroup.AddComponent<RectTransform>();
            UITheme.Stretch(tgrt);
            hud.touchButtonsGroup = touchGroup;

            var leftBtn = UITheme.CreateCircularTouchButton(touchGroup.transform, "LeftBtn", "◀", new Color(0.14f, 0.56f, 0.98f, 0.88f), Palette.UiPanelDark, 148f, 52);
            leftBtn.GetComponent<RectTransform>().anchorMin = Vector2.zero; leftBtn.GetComponent<RectTransform>().anchorMax = Vector2.zero;
            leftBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(115, 130);
            var lHold = leftBtn.gameObject.AddComponent<TouchHoldButton>(); lHold.ball = ball; lHold.moveValue = -1f;

            var rightBtn = UITheme.CreateCircularTouchButton(touchGroup.transform, "RightBtn", "▶", new Color(0.14f, 0.56f, 0.98f, 0.88f), Palette.UiPanelDark, 148f, 52);
            rightBtn.GetComponent<RectTransform>().anchorMin = Vector2.zero; rightBtn.GetComponent<RectTransform>().anchorMax = Vector2.zero;
            rightBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(290, 130);
            var rHold = rightBtn.gameObject.AddComponent<TouchHoldButton>(); rHold.ball = ball; rHold.moveValue = 1f;

            var jumpBtn = UITheme.CreateCircularTouchButton(touchGroup.transform, "JumpBtn", "▲", new Color(0.16f, 0.86f, 0.44f, 0.92f), Palette.UiAccentGreenDark, 174f, 60);
            jumpBtn.GetComponent<RectTransform>().anchorMin = new Vector2(1, 0); jumpBtn.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0);
            jumpBtn.GetComponent<RectTransform>().anchoredPosition = new Vector2(-135, 140);
            var jHold = jumpBtn.gameObject.AddComponent<TouchHoldButton>(); jHold.ball = ball; jHold.isJump = true;

            // Pause Modal (Commercial Game Dialog)
            var pScrim = UITheme.CreatePanel(canvas.transform, "PauseModal", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(pScrim);
            var pCard = UITheme.CreateGameDialog(pScrim, "Card", "PAUSED", Palette.UiAccentGold, new Vector2(740, 800), out var closePauseX, true);

            hud.resumeButton = UITheme.CreateArcadeButton(pCard, "ResumeBtn", "RESUME", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(440, 102), 40);
            hud.resumeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 200);
            hud.restartButton = UITheme.CreateArcadeButton(pCard, "RestartBtn", "RESTART LEVEL", Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(440, 96), 34);
            hud.restartButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 80);
            hud.menuButton = UITheme.CreateArcadeButton(pCard, "MenuBtn", "MAIN MENU", Palette.UiAccentRed, Palette.UiAccentRedDark, new Vector2(440, 96), 34);
            hud.menuButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -40);

            var pMus = UITheme.CreatePanel(pCard, "RowMus", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(620, 84), true);
            pMus.anchoredPosition = new Vector2(0, -165);
            UITheme.CreateText(pMus, "MusLbl", "MUSIC", 26, Palette.UiTextLight).rectTransform.anchoredPosition = new Vector2(-195, 0);
            hud.musicSlider = CreateStyledSlider(pMus, "MusicSlider", new Vector2(85, 0), 320);

            var pSfx = UITheme.CreatePanel(pCard, "RowSfx", new Color(0.05f, 0.11f, 0.28f, 0.55f), new Vector2(620, 84), true);
            pSfx.anchoredPosition = new Vector2(0, -265);
            UITheme.CreateText(pSfx, "SfxLbl", "SFX", 26, Palette.UiTextLight).rectTransform.anchoredPosition = new Vector2(-195, 0);
            hud.sfxSlider = CreateStyledSlider(pSfx, "SfxSlider", new Vector2(85, 0), 320);

            closePauseX?.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            pScrim.gameObject.SetActive(false);
            hud.pausePanel = pScrim.gameObject;

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{GameConstants.SceneGameplay}.unity");
        }

        // ---------------- 4. GAME OVER ----------------
        private static void BuildGameOverScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndVolume(false);
            CreateEventSystem();
            var menuBallPrefab = LoadPrefab("Player/PlayerBall");
            var menuBallGo = menuBallPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(menuBallPrefab) : null;
            BallController menuBallCtrl = null;
            if (menuBallGo != null)
            {
                menuBallGo.transform.position = new Vector3(0f, 0.58f, 6.2f);
                menuBallCtrl = menuBallGo.GetComponent<BallController>();
                var rb = menuBallGo.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            AttachLevelBuilder(true, menuBallCtrl);

            var canvas = CreateCanvas("GameOverCanvas");
            var ui = canvas.gameObject.AddComponent<GameOverUI>();
            var scrim = UITheme.CreatePanel(canvas.transform, "BG", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(scrim);

            var card = UITheme.CreateGameDialog(canvas.transform, "Card", "GAME OVER", Palette.UiAccentRed, new Vector2(780, 820), out _, false);
            ui.reasonText = UITheme.CreateText(card, "Reason", "Try Again!", 32, Palette.UiTextMuted);
            ui.reasonText.rectTransform.anchoredPosition = new Vector2(0, 220);

            UITheme.CreateStatBadge(card, "ScoreBadge", "SCORE", out ui.scoreText, Palette.UiAccentGoldDark, new Vector2(560, 82)).anchoredPosition = new Vector2(0, 115);
            UITheme.CreateStatBadge(card, "CoinsBadge", "COINS", out ui.coinsText, Palette.UiAccentBlueDark, new Vector2(560, 82)).anchoredPosition = new Vector2(0, 15);
            UITheme.CreateStatBadge(card, "GemsBadge", "GEMS", out ui.gemsText, Palette.UiAccentPurpleDark, new Vector2(560, 82)).anchoredPosition = new Vector2(0, -85);

            ui.retryButton = UITheme.CreateArcadeButton(card, "RetryBtn", "PLAY AGAIN", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(440, 108), 40);
            ui.retryButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -205);
            ui.menuButton = UITheme.CreateArcadeButton(card, "MenuBtn", "MAIN MENU", Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(440, 94), 34);
            ui.menuButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -320);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{GameConstants.SceneGameOver}.unity");
        }

        // ---------------- 5. LEVEL COMPLETE ----------------
        private static void BuildLevelCompleteScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupLightingAndVolume(true);
            CreateEventSystem();
            var menuBallPrefab = LoadPrefab("Player/PlayerBall");
            var menuBallGo = menuBallPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(menuBallPrefab) : null;
            BallController menuBallCtrl = null;
            if (menuBallGo != null)
            {
                menuBallGo.transform.position = new Vector3(0f, 0.58f, 6.2f);
                menuBallCtrl = menuBallGo.GetComponent<BallController>();
                var rb = menuBallGo.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            AttachLevelBuilder(true, menuBallCtrl);

            var canvas = CreateCanvas("LevelCompleteCanvas");
            var ui = canvas.gameObject.AddComponent<LevelCompleteUI>();
            var scrim = UITheme.CreatePanel(canvas.transform, "BG", Palette.UiScrim, Vector2.zero);
            UITheme.Stretch(scrim);

            var card = UITheme.CreateGameDialog(canvas.transform, "VictoryCard", "LEVEL COMPLETE!", Palette.UiAccentGreen, new Vector2(800, 860), out _, false);
            ui.bannerTransform = card;
            ui.titleText = card.Find("TitleRibbon/Face/Header").GetComponent<Text>();

            var starPill = UITheme.CreatePanel(card, "StarPill", Palette.UiPanelDark, new Vector2(420, 118), true);
            starPill.anchoredPosition = new Vector2(0, 215);
            ui.starsText = UITheme.CreateText(starPill, "Stars", "★★★", 76, Palette.CoinGold);
            UITheme.Stretch(ui.starsText.rectTransform);

            UITheme.CreateStatBadge(card, "ScoreBadge", "SCORE", out ui.scoreText, Palette.UiAccentGoldDark, new Vector2(560, 84)).anchoredPosition = new Vector2(0, 75);
            UITheme.CreateStatBadge(card, "RewardsBadge", "REWARDS", out ui.rewardsText, Palette.UiAccentPurpleDark, new Vector2(560, 84)).anchoredPosition = new Vector2(0, -30);

            ui.nextLevelButton = UITheme.CreateArcadeButton(card, "NextBtn", "NEXT LEVEL", Palette.UiAccentGreen, Palette.UiAccentGreenDark, new Vector2(460, 114), 42);
            ui.nextLevelButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -180);
            ui.menuButton = UITheme.CreateArcadeButton(card, "MenuBtn", "MAIN MENU", Palette.UiAccentBlue, Palette.UiAccentBlueDark, new Vector2(420, 94), 34);
            ui.menuButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -305);

            EditorSceneManager.SaveScene(scene, $"{ScenesDir}/{GameConstants.SceneLevelComplete}.unity");
        }
    }
}
