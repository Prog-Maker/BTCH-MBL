using System;
using DG.Tweening;
using TMPro;

namespace TopCore
{
    public interface IBattleTextAnimation
    {
        public Sequence Show(TMP_Text item, Action callback);
    }
}