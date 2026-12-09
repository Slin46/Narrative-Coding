using UnityEngine;
using UnityEngine.UI;

namespace Ritual.Tests
{
    public sealed class ButcherBloodTrail : MaskableGraphic
    {
        private const float Spacing = 11f;
        private const int Capacity = 384;
        private const float DripInterval = .09f;
        private const float DropDuration = .23f;
        private const int Sides = 10;
        private static readonly Color32 Pool = new Color32(68, 5, 9, 240);
        private static readonly Color32 Fresh = new Color32(171, 19, 25, 246);
        private static readonly Color32 Glint = new Color32(240, 65, 53, 222);

        private struct Mark
        {
            public Vector2 point;
            public Vector2 direction;
            public int variant;
        }

        private struct Drop
        {
            public Vector2 origin;
            public Vector2 travel;
            public float age;

            public Vector2 PositionAt(float progress)
            {
                return origin + new Vector2(travel.x * progress, travel.y * progress * progress);
            }
        }

        private readonly Mark[] marks = new Mark[Capacity];
        private readonly Drop[] drops = new Drop[12];
        private ButcherBloodTrail dropLayer;
        private ButcherBloodTrail source;
        private int count;
        private int next;
        private int stroke;
        private int dropCount;
        private float distanceToNextDrop;
        private float dripTimer;
        private bool held;
        private Vector2 cut;

        public void SetFallingLayer(ButcherBloodTrail layer)
        {
            dropLayer = layer;
            layer.source = this;
        }

        public void BeginStroke(Vector2 point)
        {
            cut = point;
            held = true;
            distanceToNextDrop = Spacing;
            dripTimer = DripInterval;
            SpawnDrop(point, Vector2.zero);
        }

        public void ExtendStroke(Vector2 point)
        {
            Vector2 delta = point - cut;
            float distance = delta.magnitude;
            if (distance < .01f)
            {
                return;
            }

            Vector2 direction = delta / distance;
            while (distanceToNextDrop <= distance)
            {
                SpawnDrop(cut + direction * distanceToNextDrop, direction);
                distanceToNextDrop += Spacing;
            }
            distanceToNextDrop -= distance;
            cut = point;
        }

        public void EndStroke()
        {
            held = false;
        }

        private void Update()
        {
            if (dropLayer == null || (!held && dropCount == 0))
            {
                return;
            }

            float dt = Time.unscaledDeltaTime;
            if (held)
            {
                dripTimer -= dt;
                if (dripTimer <= 0f)
                {
                    SpawnDrop(cut, Vector2.zero);
                    dripTimer = DripInterval;
                }
            }

            for (int i = dropCount - 1; i >= 0; i--)
            {
                drops[i].age += dt;
                if (drops[i].age < DropDuration)
                {
                    continue;
                }

                Land(drops[i]);
                dropCount--;
                drops[i] = drops[dropCount];
            }
            dropLayer.SetVerticesDirty();
        }

        private void SpawnDrop(Vector2 origin, Vector2 direction)
        {
            if (dropCount == drops.Length)
            {
                Land(drops[0]);
                System.Array.Copy(drops, 1, drops, 0, dropCount - 1);
                dropCount--;
            }

            float sway = (stroke % 2 == 0 ? 1f : -1f) * (12f + stroke % 7 * 3f);
            drops[dropCount++] = new Drop
            {
                origin = origin,
                travel = new Vector2(sway + direction.x * 17f, -34f - (stroke % 5) * 7f)
            };
            stroke++;
            if (dropLayer != null)
            {
                dropLayer.SetVerticesDirty();
            }
        }

        private void Land(Drop drop)
        {
            Vector2 impact = drop.PositionAt(1f);
            Rect floor = rectTransform.rect;
            impact.x = Mathf.Clamp(impact.x, floor.xMin + 8f, floor.xMax - 8f);
            impact.y = Mathf.Clamp(impact.y, floor.yMin + 8f, floor.yMax - 8f);
            marks[next] = new Mark { point = impact, direction = drop.travel.normalized, variant = stroke++ };
            next = (next + 1) % Capacity;
            count = Mathf.Min(count + 1, Capacity);
            SetVerticesDirty();
        }

        public void Clear()
        {
            count = next = stroke = 0;
            dropCount = 0;
            held = false;
            SetVerticesDirty();
            if (dropLayer != null)
            {
                dropLayer.SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (source != null)
            {
                source.DrawDrops(mesh);
                return;
            }
            int first = (next - count + Capacity) % Capacity;
            for (int i = 0; i < count; i++)
            {
                Mark mark = marks[(first + i) % Capacity];
                Vector2 side = new Vector2(-mark.direction.y, mark.direction.x);
                float spread = 4f + (mark.variant % 5) * 1.3f;
                AddOval(mesh, mark.point, mark.direction, spread * 1.7f, spread, Pool);
                AddOval(mesh, mark.point + side * .7f, mark.direction, spread * 1.25f, spread * .61f, Fresh);
                AddOval(mesh, mark.point - mark.direction * (spread * .35f) + side * 1.5f,
                    mark.direction, spread * .34f, 1f, Glint);

                if (mark.variant % 3 != 0)
                {
                    continue;
                }

                Vector2 fleck = mark.point + side * 12f - mark.direction * 3f;
                AddOval(mesh, fleck, mark.direction, spread * .58f, spread * .35f, Fresh);
            }
        }

        private void DrawDrops(VertexHelper mesh)
        {
            for (int i = 0; i < dropCount; i++)
            {
                Drop drop = drops[i];
                float progress = Mathf.Clamp01(drop.age / DropDuration);
                Vector2 position = drop.PositionAt(progress);
                Vector2 direction = new Vector2(drop.travel.x, 2f * drop.travel.y * progress - 12f).normalized;
                float length = 4f + 6f * progress;
                AddOval(mesh, position, direction, length, 3.1f, Fresh);
                AddOval(mesh, position - direction * 2f, direction, length * .44f, 1.15f, Glint);
            }
        }

        private static void AddOval(VertexHelper mesh, Vector2 center, Vector2 direction, float length,
            float width, Color32 pigment)
        {
            int start = mesh.currentVertCount;
            Vector2 side = new Vector2(-direction.y, direction.x);
            mesh.AddVert(center, pigment, Vector2.zero);
            for (int i = 0; i < Sides; i++)
            {
                float angle = i * Mathf.PI * 2f / Sides;
                Vector2 edge = center + direction * (length * Mathf.Cos(angle)) + side * (width * Mathf.Sin(angle));
                mesh.AddVert(edge, pigment, Vector2.zero);
                mesh.AddTriangle(start, start + 1 + (i + 1) % Sides, start + 1 + i);
            }
        }
    }
}
