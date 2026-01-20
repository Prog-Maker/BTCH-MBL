using UnityEngine;

// ReSharper disable UnusedMember.Global
/// <summary>
///     ColliderExtensions v.1.0.0 | 01.01.2022
/// </summary>
public static class ColliderExtensions
{
    public static Vector3 GetRandomPointInBounds(this Collider collider)
    {
        return new Vector3(
            Random.Range(collider.bounds.min.x, collider.bounds.max.x),
            Random.Range(collider.bounds.min.y, collider.bounds.max.y),
            Random.Range(collider.bounds.min.z, collider.bounds.max.z)
        );
    }

    public static Vector3 GetRandomPointInBounds(this BoxCollider collider)
    {
        return new Vector3(
            Random.Range(collider.bounds.min.x, collider.bounds.max.x),
            Random.Range(collider.bounds.min.y, collider.bounds.max.y),
            Random.Range(collider.bounds.min.z, collider.bounds.max.z)
        );
    }

    public static Vector2 GetRandomPointInBounds(this BoxCollider2D collider)
    {
        var correctBounds = new Bounds((Vector2)collider.transform.position + collider.offset, collider.size);
        return new Vector2(
            Random.Range(correctBounds.min.x, correctBounds.max.x),
            Random.Range(correctBounds.min.y, correctBounds.max.y));
    }
}