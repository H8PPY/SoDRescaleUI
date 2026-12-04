using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SoD_UITweaks
{
    internal static class Helpers
    {
        // Made to prevent 1x scaling (default) from making the UI inconsistent with non-modded gameplay
        private static List<Tuple<string, Vector3>> originalScales = new List<Tuple<string, Vector3>>();
        private static void StoreOriginalScale(Transform transform)
        {
            if (transform == null) return;
            originalScales.Add(new Tuple<string, Vector3>(transform.name, transform.localScale));
        }

        private static Vector3 FetchScaling(Transform transform)
        {
            if (transform == null) return Vector3.one;
            if (originalScales.FirstOrDefault(t => t.Item1 == transform.name) == null)
                StoreOriginalScale(transform);

            var originalScale = originalScales.FirstOrDefault(t => t.Item1 == transform.name);
            return originalScale.Item2;
        }


        /// <summary>
        /// Applies a local scale multiplier to all children of a transform.
        /// </summary>
        internal static void SetLocalScaleForChildren(this Transform parent, float scaleMultiplier)
        {
            if (parent == null) return;
            foreach (Transform child in parent)
                child.localScale = FetchScaling(child) * scaleMultiplier;
        }
        /// <summary>
        /// Applies a local scale multiplier of a transform to itself.
        /// </summary>
        internal static void SetLocalScale(this Transform parent, float scaleMultiplier)
        {
            if (parent == null) return;
            parent.localScale = FetchScaling(parent) * scaleMultiplier;
        }

        /// <summary>
        /// Changes the local scale of all children of a transform. (Vector3)
        /// </summary>
        internal static void SetLocalScaleForChildren(this Transform parent, Vector3 directScale)
        {
            if (parent == null) return;
            foreach (Transform child in parent)
                child.localScale = directScale;
        }
        /// <summary>
        /// Changes the local scale of the transform.
        /// </summary>
        internal static void SetLocalScale(this Transform parent, Vector3 directScale)
        {
            if (parent == null) return;
            parent.localScale = directScale;
        }
    }
}
