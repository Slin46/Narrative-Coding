using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Ritual.Tests
{
    public sealed class ButcherBucketRim : Image
    {
        private static readonly Vector2[] InnerLip =
        {
            new Vector2(0, 292), new Vector2(62, 297), new Vector2(84, 300),
            new Vector2(104, 347), new Vector2(132, 390), new Vector2(163, 418),
            new Vector2(197, 435), new Vector2(236, 444), new Vector2(279, 445),
            new Vector2(320, 438), new Vector2(355, 420), new Vector2(389, 397),
            new Vector2(416, 350), new Vector2(445, 293), new Vector2(465, 292),
            new Vector2(544, 292)
        };

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (sprite == null)
            {
                return;
            }

            Rect rect = GetPixelAdjustedRect();
            Vector4 uv = DataUtility.GetOuterUV(sprite);
            for (int i = 0; i < InnerLip.Length; i++)
            {
                float x = InnerLip[i].x / 544f;
                float y = 1f - InnerLip[i].y / 557f;
                float px = rect.xMin + rect.width * x;
                float u = Mathf.Lerp(uv.x, uv.z, x);
                mesh.AddVert(new Vector3(px, rect.yMin), color, new Vector2(u, uv.y));
                mesh.AddVert(new Vector3(px, rect.yMin + rect.height * y), color,
                    new Vector2(u, Mathf.Lerp(uv.y, uv.w, y)));
                if (i == 0)
                {
                    continue;
                }

                int index = i * 2;
                mesh.AddTriangle(index - 2, index - 1, index);
                mesh.AddTriangle(index, index - 1, index + 1);
            }
        }
    }
}
