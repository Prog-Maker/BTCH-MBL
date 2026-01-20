using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
public class Move
{
    #region Properties

    public float TotalDuration => StartDelay + Duration;

    #endregion Properties

    #region Public Variables

    public AnimationType AnimationType = AnimationType.Undefined;
    public bool Enabled;
    public Vector3 From;
    public Vector3 To;
    public Vector3 By;
    public bool UseCustomFromAndTo;
    public int Vibrato;
    public float Elasticity;
    public int NumberOfLoops;
    public LoopType LoopType;
    public Direction Direction;
    public Vector3 CustomPosition;
    public EaseType EaseType;
    public Ease Ease;
    public AnimationCurve AnimationCurve;
    public float StartDelay;
    public float Duration;

    #endregion Public Variables

    #region Constructors

    public Move(AnimationType animationType)
    {
        Reset(animationType);
    }

    public Move(AnimationType animationType,
                bool enabled,
                Vector3 from, Vector3 to, Vector3 by,
                bool useCustomFromAndTo,
                int vibrato, float elasticity,
                int numberOfLoops, LoopType loopType,
                Direction direction,
                Vector3 customPosition,
                EaseType easeType, Ease ease, AnimationCurve animationCurve,
                float startDelay, float duration) : this(animationType)
    {
        AnimationType = animationType;
        Enabled = enabled;
        From = from;
        To = to;
        By = by;
        UseCustomFromAndTo = useCustomFromAndTo;
        Vibrato = vibrato;
        Elasticity = elasticity;
        NumberOfLoops = numberOfLoops;
        LoopType = loopType;
        Direction = direction;
        CustomPosition = customPosition;
        EaseType = easeType;
        Ease = ease;
        AnimationCurve = new AnimationCurve(animationCurve.keys);
        StartDelay = startDelay;
        Duration = duration;
    }

    #endregion Constructors

    #region Public Methods

    public void Reset(AnimationType animationType)
    {
        AnimationType = animationType;
        Enabled = UIAnimator.DefaultAnimationEnabledState;
        From = Vector3.zero;
        To = Vector3.zero;
        By = Vector3.zero;
        UseCustomFromAndTo = false;
        Vibrato = UIAnimator.DefaultVibrato;
        Elasticity = UIAnimator.DefaultElasticity;
        NumberOfLoops = UIAnimator.DefaultNumberOfLoops;
        LoopType = UIAnimator.DefaultLoopType;
        Direction = UIAnimator.DefaultDirection;
        CustomPosition = Vector3.zero;
        EaseType = UIAnimator.DefaultEaseType;
        Ease = UIAnimator.DefaultEase;
        AnimationCurve = new AnimationCurve();
        StartDelay = UIAnimator.DefaultStartDelay;
        Duration = UIAnimator.DefaultDuration;
    }

    public Move Copy()
    {
        return new Move(AnimationType)
        {
            AnimationType = AnimationType,
            Enabled = Enabled,
            From = From,
            To = To,
            By = By,
            UseCustomFromAndTo = UseCustomFromAndTo,
            Vibrato = Vibrato,
            Elasticity = Elasticity,
            NumberOfLoops = NumberOfLoops,
            LoopType = LoopType,
            Direction = Direction,
            CustomPosition = CustomPosition,
            EaseType = EaseType,
            Ease = Ease,
            AnimationCurve = new AnimationCurve(AnimationCurve.keys),
            StartDelay = StartDelay,
            Duration = Duration
        };
    }

    #endregion Public Methods
}

[Serializable]
public class Rotate
{
    #region Properties

    public float TotalDuration => StartDelay + Duration;

    #endregion Properties

    #region Public Variables

    public AnimationType AnimationType = AnimationType.Undefined;
    public bool Enabled;
    public Vector3 From;
    public Vector3 To;
    public Vector3 By;
    public bool UseCustomFromAndTo;
    public int Vibrato;
    public float Elasticity;
    public int NumberOfLoops;
    public LoopType LoopType;
    public RotateMode RotateMode;
    public EaseType EaseType;
    public Ease Ease;
    public AnimationCurve AnimationCurve;
    public float StartDelay;
    public float Duration;

    #endregion Public Variables

    #region Constructors

    public Rotate(AnimationType animationType)
    {
        Reset(animationType);
    }

    public Rotate(AnimationType animationType,
                  bool enabled,
                  Vector3 from, Vector3 to, Vector3 by,
                  bool useCustomFromAndTo,
                  int vibrato, float elasticity,
                  int numberOfLoops, LoopType loopType, RotateMode rotateMode,
                  EaseType easeType, Ease ease, AnimationCurve animationCurve,
                  float startDelay, float duration) : this(animationType)
    {
        AnimationType = animationType;
        Enabled = enabled;
        From = from;
        To = to;
        By = by;
        UseCustomFromAndTo = useCustomFromAndTo;
        Vibrato = vibrato;
        Elasticity = elasticity;
        NumberOfLoops = numberOfLoops;
        LoopType = loopType;
        RotateMode = rotateMode;
        EaseType = easeType;
        Ease = ease;
        AnimationCurve = new AnimationCurve(animationCurve.keys);
        StartDelay = startDelay;
        Duration = duration;
    }

    #endregion Constructors

    #region Public Methods

    public void Reset(AnimationType animationType)
    {
        AnimationType = animationType;
        Enabled = UIAnimator.DefaultAnimationEnabledState;
        From = Vector3.zero;
        To = Vector3.zero;
        By = Vector3.zero;
        UseCustomFromAndTo = false;
        Vibrato = UIAnimator.DefaultVibrato;
        Elasticity = UIAnimator.DefaultElasticity;
        NumberOfLoops = UIAnimator.DefaultNumberOfLoops;
        LoopType = UIAnimator.DefaultLoopType;
        RotateMode = UIAnimator.DefaultRotateMode;
        EaseType = UIAnimator.DefaultEaseType;
        Ease = UIAnimator.DefaultEase;
        AnimationCurve = new AnimationCurve();
        StartDelay = UIAnimator.DefaultStartDelay;
        Duration = UIAnimator.DefaultDuration;
    }

    public Rotate Copy()
    {
        return new Rotate(AnimationType)
        {
            AnimationType = AnimationType,
            Enabled = Enabled,
            From = From,
            To = To,
            By = By,
            UseCustomFromAndTo = UseCustomFromAndTo,
            Vibrato = Vibrato,
            Elasticity = Elasticity,
            NumberOfLoops = NumberOfLoops,
            LoopType = LoopType,
            RotateMode = RotateMode,
            EaseType = EaseType,
            Ease = Ease,
            AnimationCurve = new AnimationCurve(AnimationCurve.keys),
            StartDelay = StartDelay,
            Duration = Duration
        };
    }

    #endregion Public Methods
}

[Serializable]
public class Scale
{
    #region Properties

    public float TotalDuration => StartDelay + Duration;

    #endregion Properties

    #region Public Variables

    public AnimationType AnimationType = AnimationType.Undefined;
    public bool Enabled;
    public Vector3 From;
    public Vector3 To;
    public Vector3 By;
    public bool UseCustomFromAndTo;
    public int Vibrato;
    public float Elasticity;
    public int NumberOfLoops;
    public LoopType LoopType;
    public EaseType EaseType;
    public Ease Ease;
    public AnimationCurve AnimationCurve;
    public float StartDelay;
    public float Duration;

    #endregion Public Variables

    #region Constructors

    public Scale(AnimationType animationType)
    {
        Reset(animationType);
    }

    public Scale(AnimationType animationType,
                 bool enabled,
                 Vector3 from, Vector3 to, Vector3 by,
                 bool useCustomFromAndTo,
                 int vibrato, float elasticity,
                 int numberOfLoops, LoopType loopType,
                 EaseType easeType, Ease ease, AnimationCurve animationCurve,
                 float startDelay, float duration) : this(animationType)
    {
        AnimationType = animationType;
        Enabled = enabled;
        From = from;
        To = to;
        By = by;
        UseCustomFromAndTo = useCustomFromAndTo;
        Vibrato = vibrato;
        Elasticity = elasticity;
        NumberOfLoops = numberOfLoops;
        LoopType = loopType;
        EaseType = easeType;
        Ease = ease;
        AnimationCurve = new AnimationCurve(animationCurve.keys);
        StartDelay = startDelay;
        Duration = duration;
    }

    #endregion Constructors

    #region Public Methods

    public void Reset(AnimationType animationType)
    {
        AnimationType = animationType;
        Enabled = UIAnimator.DefaultAnimationEnabledState;
        From = Vector3.zero;
        To = Vector3.zero;
        By = Vector3.zero;
        UseCustomFromAndTo = false;
        Vibrato = UIAnimator.DefaultVibrato;
        Elasticity = UIAnimator.DefaultElasticity;
        NumberOfLoops = UIAnimator.DefaultNumberOfLoops;
        LoopType = UIAnimator.DefaultLoopType;
        EaseType = UIAnimator.DefaultEaseType;
        Ease = UIAnimator.DefaultEase;
        AnimationCurve = new AnimationCurve();
        StartDelay = UIAnimator.DefaultStartDelay;
        Duration = UIAnimator.DefaultDuration;
    }

    public Scale Copy()
    {
        return new Scale(AnimationType)
        {
            AnimationType = AnimationType,
            Enabled = Enabled,
            From = From,
            To = To,
            By = By,
            UseCustomFromAndTo = UseCustomFromAndTo,
            Vibrato = Vibrato,
            Elasticity = Elasticity,
            NumberOfLoops = NumberOfLoops,
            LoopType = LoopType,
            EaseType = EaseType,
            Ease = Ease,
            AnimationCurve = new AnimationCurve(AnimationCurve.keys),
            StartDelay = StartDelay,
            Duration = Duration
        };
    }

    #endregion Public Methods
}

[Serializable]
public class Fade
{
    #region Properties

    public float TotalDuration => StartDelay + Duration;

    #endregion Properties

    #region Public Variables

    public AnimationType AnimationType = AnimationType.Undefined;
    public bool Enabled;
    public float From;
    public float To;
    public float By;
    public bool UseCustomFromAndTo;
    public int NumberOfLoops;
    public LoopType LoopType;
    public EaseType EaseType;
    public Ease Ease;
    public AnimationCurve AnimationCurve;
    public float StartDelay;
    public float Duration;

    #endregion Public Variables

    #region Constructors

    public Fade(AnimationType animationType)
    {
        Reset(animationType);
    }

    public Fade(AnimationType animationType,
                bool enabled,
                float from, float to, float by,
                bool useCustomFromAndTo,
                int numberOfLoops, LoopType loopType,
                EaseType easeType, Ease ease, AnimationCurve animationCurve,
                float startDelay, float duration) : this(animationType)
    {
        AnimationType = animationType;
        Enabled = enabled;
        From = from;
        To = to;
        By = by;
        UseCustomFromAndTo = useCustomFromAndTo;
        NumberOfLoops = numberOfLoops;
        LoopType = loopType;
        EaseType = easeType;
        Ease = ease;
        AnimationCurve = new AnimationCurve(animationCurve.keys);
        StartDelay = startDelay;
        Duration = duration;
    }

    #endregion Constructors

    #region Public Methods

    public void Reset(AnimationType animationType)
    {
        AnimationType = animationType;
        Enabled = UIAnimator.DefaultAnimationEnabledState;
        From = 0f;
        To = 0f;
        By = 0.5f;
        UseCustomFromAndTo = false;
        NumberOfLoops = UIAnimator.DefaultNumberOfLoops;
        LoopType = UIAnimator.DefaultLoopType;
        EaseType = UIAnimator.DefaultEaseType;
        Ease = UIAnimator.DefaultEase;
        AnimationCurve = new AnimationCurve();
        StartDelay = UIAnimator.DefaultStartDelay;
        Duration = UIAnimator.DefaultDuration;
    }

    public Fade Copy()
    {
        return new Fade(AnimationType)
        {
            AnimationType = AnimationType,
            Enabled = Enabled,
            From = From,
            To = To,
            By = By,
            UseCustomFromAndTo = UseCustomFromAndTo,
            NumberOfLoops = NumberOfLoops,
            LoopType = LoopType,
            EaseType = EaseType,
            Ease = Ease,
            AnimationCurve = new AnimationCurve(AnimationCurve.keys),
            StartDelay = StartDelay,
            Duration = Duration
        };
    }

    #endregion Public Methods
}