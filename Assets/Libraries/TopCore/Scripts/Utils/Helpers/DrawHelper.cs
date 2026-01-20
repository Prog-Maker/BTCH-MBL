// ReSharper disable UnusedMember.Global

using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     DrawHelper v.1.0.0 | 14.05.2024
    /// </summary>
    public static class DrawHelper
    {
        /// <summary>
        /// </summary>
        /// <param name="lineRenderer"></param>
        /// <param name="center"></param>
        /// <param name="resolution"></param>
        /// <param name="radius"></param>
        public static void DrawCircle(LineRenderer lineRenderer, Vector3 center, int resolution, float radius)
        {
            lineRenderer.loop = true; // Cela ferme le cercle
            lineRenderer.positionCount = resolution;

            float angle = 0f;

            for (int i = 0; i < resolution; i++)
            {
                float x = radius * Mathf.Cos(angle);
                float y = radius * Mathf.Sin(angle);

                lineRenderer.SetPosition(i, center + new Vector3(x, y, 0f));

                angle += 2f * Mathf.PI / resolution;
            }
        }
    }
}