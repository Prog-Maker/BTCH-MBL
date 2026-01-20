using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class FlexibleUI : MonoBehaviour
{
    public FlexibleUIData skinData;

    [Button]
    protected void ApplySkin()
    {
        OnSkinUI();
    }
    protected virtual void OnSkinUI()
    {

    }

    public virtual void Awake()
    {
        OnSkinUI();
    }


}
