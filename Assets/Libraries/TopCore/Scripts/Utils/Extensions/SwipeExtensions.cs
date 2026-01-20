// ReSharper disable UnusedMember.Global
using UnityEngine;

/// <summary>
///     SwipeExtensions v.1.0.0 | 18.01.2024
/// </summary>
public static class SwipeExtensions
{
    public static SwipeDirection GetSwipeDirection(this Vector2 currentSwipe, float swipeOffset = 0.5f)
    {
        currentSwipe.Normalize();

        switch (currentSwipe.y)
        {
            //swipe upwards
            case > 0 when currentSwipe.x > -swipeOffset && currentSwipe.x < swipeOffset:
                return SwipeDirection.Up;
            //swipe down
            case < 0 when currentSwipe.x > -swipeOffset && currentSwipe.x < swipeOffset:
                return SwipeDirection.Down;
        }

        return currentSwipe.x switch
        {
            //swipe left
            < 0 when currentSwipe.y > -swipeOffset && currentSwipe.y < swipeOffset => SwipeDirection.Left,
            //swipe right
            > 0 when currentSwipe.y > -swipeOffset && currentSwipe.y < swipeOffset => SwipeDirection.Right,
            _ => SwipeDirection.None
        };
    }

    public static Vector2 GetVector(this SwipeDirection swipeDirection)
    {
        return swipeDirection switch
        {
            SwipeDirection.None => Vector2.zero,
            SwipeDirection.All => Vector2.zero,
            SwipeDirection.Left => Vector2.left,
            SwipeDirection.Right => Vector2.right,
            SwipeDirection.Up => Vector2.up,
            SwipeDirection.Down => Vector2.down,
            _ => Vector2.zero
        };
    }
}

public enum SwipeDirection
{
    None = 0,
    All = 1,
    Left = 2,
    Right = 3,
    Up = 4,
    Down = 5
}