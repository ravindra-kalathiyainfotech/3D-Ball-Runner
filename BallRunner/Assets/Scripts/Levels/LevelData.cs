using System;
using System.Collections.Generic;
using BallRunner.Core;
using UnityEngine;

namespace BallRunner.Levels
{
    public enum SegmentType
    {
        Straight,
        Wide,
        Narrow,
        Hex,
        Circle,
        CurveLeft,
        CurveRight,
        BranchSplit,
        Floating,
        Moving,
        JumpPad,
        Ramp,
        Checkpoint,
        Gap
    }

    public enum ObstacleType
    {
        None,
        Barrier,
        EnergyBarrier,
        Spikes,
        RotatingBar,
        RingGate,
        SwingingMallet,
        MovingBlock,
        Barrel,
        Spinner
    }

    [Serializable]
    public struct SegmentDef
    {
        public SegmentType type;
        public float length;
        public float width;
        public float offsetX;
        public float curveDeltaX;
        public float heightDelta;
        public ObstacleType obstacle;
        public float obstacleZFrac;
        public float obstacleX;
        public bool coinLine;
        public float coinX;
        public bool hasGem;
        public bool hasDiamond;
        public bool hasCrown;
        public bool hasStar;
        public bool hasPowerUp;
        public PowerUpType powerUpType;
        public float movingAmp;
        public float movingSpeed;
    }

    [Serializable]
    public class LevelDefinition
    {
        public int levelNumber;
        public string levelName;
        public string subtitle;
        public float forwardSpeed;
        public Color skyTop;
        public Color skyHorizon;
        public Color fogTint;
        public List<SegmentDef> segments = new List<SegmentDef>();
    }
}
