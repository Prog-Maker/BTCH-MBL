using UnityEngine;

public static class ObjectFactory
{
    public static T Create<T>(string aPrefabPath, Transform aParent = null)
    {
        var go = (GameObject)Object.Instantiate(Resources.Load(aPrefabPath));
        Debug.Assert(go != null, $"Can't create `{aPrefabPath}` prefab.");
        if (aParent != null)
        {
            go.transform.SetParent(aParent, false);
        }

        var result = go.GetComponent<T>() ?? go.GetComponentInChildren<T>();

        return result;
    }
}