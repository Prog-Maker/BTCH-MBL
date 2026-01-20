using System;
using UnityEngine;

[Serializable]
public class UIAnimation
{
    #region Properties

    public bool Enabled
    {
        get
        {
            switch (AnimationType)
            {
                case AnimationType.Undefined: return false;
                case AnimationType.Show: return Move.Enabled || Rotate.Enabled || Scale.Enabled || Fade.Enabled;
                case AnimationType.Hide: return Move.Enabled || Rotate.Enabled || Scale.Enabled || Fade.Enabled;
                case AnimationType.Loop: return Move.Enabled || Rotate.Enabled || Scale.Enabled || Fade.Enabled;
                case AnimationType.Punch: return Move.Enabled || Rotate.Enabled || Scale.Enabled;
                case AnimationType.State: return Move.Enabled || Rotate.Enabled || Scale.Enabled || Fade.Enabled;
                default: return false;
            }
        }
    }

    public float StartDelay
    {
        get
        {
            if (!Enabled)
            {
                return 0;
            }

            return Mathf.Min(Move.Enabled ? Move.StartDelay : 10000,
                             Rotate.Enabled ? Rotate.StartDelay : 10000,
                             Scale.Enabled ? Scale.StartDelay : 10000,
                             Fade.Enabled ? Fade.StartDelay : 10000);
        }
    }

    public float TotalDuration =>
        Mathf.Max(Move.Enabled ? Move.TotalDuration : 0,
                  Rotate.Enabled ? Rotate.TotalDuration : 0,
                  Scale.Enabled ? Scale.TotalDuration : 0,
                  Fade.Enabled ? Fade.TotalDuration : 0);

    #endregion Properties

    #region Public Variables

    public AnimationType AnimationType = AnimationType.Undefined;
    public Move Move;
    public Rotate Rotate;
    public Scale Scale;
    public Fade Fade;

    #endregion Public Variables

    #region Constructors

    public UIAnimation(AnimationType animationType)
    {
        Reset(animationType);
    }

    public UIAnimation(AnimationType animationType, Move move, Rotate rotate, Scale scale, Fade fade) : this(animationType)
    {
        Move = move;
        Rotate = rotate;
        Scale = scale;
        Fade = fade;
    }

    #endregion Constructors

    #region Public Methods

    public void Reset(AnimationType animationType)
    {
        AnimationType = animationType;
        Move = new Move(animationType);
        Rotate = new Rotate(animationType);
        Scale = new Scale(animationType);
        Fade = new Fade(animationType);
    }

    public UIAnimation Copy()
    {
        return new UIAnimation(AnimationType)
        {
            AnimationType = AnimationType,
            Move = Move.Copy(),
            Rotate = Rotate.Copy(),
            Scale = Scale.Copy(),
            Fade = Fade.Copy()
        };
    }

    #endregion Public Methods
}