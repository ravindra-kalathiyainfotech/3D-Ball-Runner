using BallRunner.Core;
using UnityEngine;

namespace BallRunner.Levels
{
    /// <summary>
    /// Intentionally designed non-linear course layouts for all 5 themed worlds:
    /// sweeping S-curves, hexagonal stepping sequences, circular plazas, split branching routes,
    /// elevated ramps, fair jump gaps, and escalating mechanical/energy obstacles.
    /// </summary>
    public static class LevelDefinitions
    {
        public static LevelDefinition GetLevel(int levelNumber)
        {
            return Mathf.Clamp(levelNumber, 1, GameConstants.TotalLevels) switch
            {
                1 => BuildLevel1(),
                2 => BuildLevel2(),
                3 => BuildLevel3(),
                4 => BuildLevel4(),
                5 => BuildLevel5(),
                _ => BuildLevel1()
            };
        }

        private static LevelDefinition BuildLevel1()
        {
            var lvl = new LevelDefinition
            {
                levelNumber = 1,
                levelName = "CANDY SKY WORLD",
                subtitle = "Pastel Islands & Curves",
                forwardSpeed = 6.0f,
                skyTop = Palette.LevelThemes[0].SkyTop,
                skyHorizon = Palette.LevelThemes[0].SkyHorizon,
                fogTint = Palette.LevelThemes[0].FogColor
            };

            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.Magnet));
            lvl.segments.Add(Seg(SegmentType.CurveRight, 9f, curveDeltaX: 2.8f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, obstacle: ObstacleType.Barrier, obsX: -0.9f, coinLine: true, coinX: 1.0f));
            lvl.segments.Add(Seg(SegmentType.CurveLeft, 9f, curveDeltaX: -2.8f, coinLine: true, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.6f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.Shield));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.BranchSplit, 11f, gem: true, star: true));
            lvl.segments.Add(Seg(SegmentType.Ramp, 8f, heightDelta: 1.7f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, obstacle: ObstacleType.Barrel, obsX: 0.8f, coinLine: true, coinX: -0.8f));
            lvl.segments.Add(Seg(SegmentType.JumpPad, 6f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 3.8f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, crown: true));
            lvl.segments.Add(Seg(SegmentType.Wide, 8f));
            return lvl;
        }

        private static LevelDefinition BuildLevel2()
        {
            var lvl = new LevelDefinition
            {
                levelNumber = 2,
                levelName = "TROPICAL ADVENTURE",
                subtitle = "Lagoon Stepping Stones",
                forwardSpeed = 6.6f,
                skyTop = Palette.LevelThemes[1].SkyTop,
                skyHorizon = Palette.LevelThemes[1].SkyHorizon,
                fogTint = Palette.LevelThemes[1].FogColor
            };

            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.DoubleCoins));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: -1.3f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.3f));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: 1.3f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.3f));
            lvl.segments.Add(Seg(SegmentType.Wide, 10f, obstacle: ObstacleType.MovingBlock, movAmp: 1.9f, movSpeed: 2.0f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.CurveLeft, 9f, curveDeltaX: -2.6f, obstacle: ObstacleType.Spikes, obsX: 0.9f, coinLine: true, coinX: -0.9f));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.BranchSplit, 11f, gem: true));
            lvl.segments.Add(Seg(SegmentType.CurveRight, 9f, curveDeltaX: 2.6f, coinLine: true, star: true));
            lvl.segments.Add(Seg(SegmentType.Ramp, 8f, heightDelta: 1.7f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Floating, 6f, offsetX: -1.2f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.6f));
            lvl.segments.Add(Seg(SegmentType.Floating, 6f, offsetX: 1.2f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.6f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.EnergyBarrier, obsX: 0f, diamond: true));
            lvl.segments.Add(Seg(SegmentType.Wide, 8f));
            return lvl;
        }

        private static LevelDefinition BuildLevel3()
        {
            var lvl = new LevelDefinition
            {
                levelNumber = 3,
                levelName = "CRYSTAL FANTASY",
                subtitle = "Amethyst Rings & Bridges",
                forwardSpeed = 7.2f,
                skyTop = Palette.LevelThemes[2].SkyTop,
                skyHorizon = Palette.LevelThemes[2].SkyHorizon,
                fogTint = Palette.LevelThemes[2].FogColor
            };

            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.SlowMotion));
            lvl.segments.Add(Seg(SegmentType.Straight, 10f, obstacle: ObstacleType.RingGate, movSpeed: 95f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.CurveRight, 9f, curveDeltaX: 3.0f, obstacle: ObstacleType.RotatingBar, movSpeed: 95f, gem: true));
            lvl.segments.Add(Seg(SegmentType.JumpPad, 6f));
            lvl.segments.Add(Seg(SegmentType.Gap, 4.4f));
            lvl.segments.Add(Seg(SegmentType.Moving, 5f, movAmp: 2.2f, movSpeed: 1.5f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.4f));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.CurveLeft, 9f, curveDeltaX: -3.0f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.BranchSplit, 11f, diamond: true));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, obstacle: ObstacleType.SwingingMallet, movSpeed: 2.3f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Narrow, 10f, obstacle: ObstacleType.Spikes, obsX: 0.45f, coinLine: true, coinX: -0.45f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.Spinner, movSpeed: -115f, star: true));
            lvl.segments.Add(Seg(SegmentType.Ramp, 8f, heightDelta: 1.7f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Wide, 10f, coinLine: true, crown: true));
            return lvl;
        }

        private static LevelDefinition BuildLevel4()
        {
            var lvl = new LevelDefinition
            {
                levelNumber = 4,
                levelName = "CLOUD KINGDOM",
                subtitle = "Golden Sky Sanctuaries",
                forwardSpeed = 7.8f,
                skyTop = Palette.LevelThemes[3].SkyTop,
                skyHorizon = Palette.LevelThemes[3].SkyHorizon,
                fogTint = Palette.LevelThemes[3].FogColor
            };

            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.ExtraLife));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.8f));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: -1.8f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.8f));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: 1.8f, obstacle: ObstacleType.MovingBlock, movAmp: 1.5f, movSpeed: 2.2f));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.6f));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.CurveRight, 9f, curveDeltaX: 3.0f, obstacle: ObstacleType.RingGate, movSpeed: 110f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.Spinner, movSpeed: 120f, diamond: true));
            lvl.segments.Add(Seg(SegmentType.JumpPad, 6f));
            lvl.segments.Add(Seg(SegmentType.Gap, 4.6f));
            lvl.segments.Add(Seg(SegmentType.BranchSplit, 11f, star: true));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.CurveLeft, 9f, curveDeltaX: -3.0f, coinLine: true, gem: true));
            lvl.segments.Add(Seg(SegmentType.Moving, 5f, movAmp: 2.4f, movSpeed: 1.7f));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.6f));
            lvl.segments.Add(Seg(SegmentType.Straight, 10f, obstacle: ObstacleType.EnergyBarrier, obsX: -0.9f, star: true));
            lvl.segments.Add(Seg(SegmentType.Ramp, 8f, heightDelta: 1.7f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, crown: true));
            return lvl;
        }

        private static LevelDefinition BuildLevel5()
        {
            var lvl = new LevelDefinition
            {
                levelNumber = 5,
                levelName = "NEON FUTURE",
                subtitle = "Cyber Grid Overdrive",
                forwardSpeed = 8.4f,
                skyTop = Palette.LevelThemes[4].SkyTop,
                skyHorizon = Palette.LevelThemes[4].SkyHorizon,
                fogTint = Palette.LevelThemes[4].FogColor
            };

            lvl.segments.Add(Seg(SegmentType.Circle, 7f, coinLine: true, powerUp: true, puType: PowerUpType.SpeedBoost));
            lvl.segments.Add(Seg(SegmentType.CurveLeft, 9f, curveDeltaX: -2.8f, obstacle: ObstacleType.EnergyBarrier, obsX: 0f, coinLine: true, gem: true));
            lvl.segments.Add(Seg(SegmentType.Straight, 10f, obstacle: ObstacleType.RingGate, movSpeed: 120f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 3.2f));
            lvl.segments.Add(Seg(SegmentType.Moving, 5f, movAmp: 2.5f, movSpeed: 1.9f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 2.8f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.RotatingBar, movSpeed: 130f, diamond: true));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.BranchSplit, 11f, crown: true));
            lvl.segments.Add(Seg(SegmentType.CurveRight, 9f, curveDeltaX: 2.8f, obstacle: ObstacleType.MovingBlock, movAmp: 2.4f, movSpeed: 2.7f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.JumpPad, 6f, star: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 5.0f));
            lvl.segments.Add(Seg(SegmentType.Narrow, 10f, obstacle: ObstacleType.Spikes, obsX: 0.4f, coinLine: true, coinX: -0.45f));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.Spinner, movSpeed: -140f, gem: true));
            lvl.segments.Add(Seg(SegmentType.Checkpoint, 6f));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: -1.5f, diamond: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 3.0f));
            lvl.segments.Add(Seg(SegmentType.Hex, 5.5f, offsetX: 1.5f, coinLine: true));
            lvl.segments.Add(Seg(SegmentType.Gap, 3.0f));
            lvl.segments.Add(Seg(SegmentType.Straight, 10f, obstacle: ObstacleType.SwingingMallet, movSpeed: 2.8f, crown: true));
            lvl.segments.Add(Seg(SegmentType.Circle, 7f, obstacle: ObstacleType.RotatingBar, movSpeed: 125f, coinLine: true, crown: true));
            return lvl;
        }

        private static SegmentDef Seg(
            SegmentType type,
            float length,
            float offsetX = 0f,
            float curveDeltaX = 0f,
            float heightDelta = 0f,
            ObstacleType obstacle = ObstacleType.None,
            float obsZFrac = 0.5f,
            float obsX = 0f,
            bool coinLine = false,
            float coinX = 0f,
            bool gem = false,
            bool diamond = false,
            bool crown = false,
            bool star = false,
            bool powerUp = false,
            PowerUpType puType = PowerUpType.Magnet,
            float movAmp = 2.0f,
            float movSpeed = 1.8f)
        {
            return new SegmentDef
            {
                type = type,
                length = length,
                offsetX = offsetX,
                curveDeltaX = curveDeltaX,
                heightDelta = heightDelta,
                obstacle = obstacle,
                obstacleZFrac = obsZFrac,
                obstacleX = obsX,
                coinLine = coinLine,
                coinX = coinX,
                hasGem = gem,
                hasDiamond = diamond,
                hasCrown = crown,
                hasStar = star,
                hasPowerUp = powerUp,
                powerUpType = puType,
                movingAmp = movAmp,
                movingSpeed = movSpeed
            };
        }
    }
}
