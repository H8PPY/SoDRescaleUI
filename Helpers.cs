using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SoD_RescaleUI
{
    internal static class Helpers
    {
        /// <summary>
        /// Applies a local scale multiplier to all children of a transform.
        /// </summary>
        internal static void SetLocalScaleForChildren(this Transform parent, float scaleMultiplier)
        {
            if (parent == null) return;
            foreach (Transform child in parent)
                child.localScale = Vector3.one * scaleMultiplier;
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
    }
}
