using System.Collections.Generic;
using UnityEngine;
using static MuseumPlan;

// The hub and workshop share zone 0. Only a straight line through open doors
// can reach another zone. Keep the room shells and the physics world intact.
internal sealed class RoomVisibility
{
    const int Count = AdditionalRooms + 2;
    const float Padding = .14f;
    const float Step = .05f;

    sealed class Item
    {
        public Renderer view;
        public RelicPiece piece;
        public Bounds bounds;
        public int seen;
        public bool hidden;
    }

    struct Door
    {
        public int to;
        public Vector3 forward, right;
        public Bounds bounds;
    }

    // An unnormalised plane through the eye. Test the corner furthest inside
    // each plane so that a partial overlap always errs on the side of drawing.
    readonly struct Edge
    {
        readonly Vector3 normal, absolute;
        public Edge(Vector3 n)
        {
            normal = n;
            absolute = new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z));
        }
        public bool Outside(Vector3 offset, Vector3 extents) =>
            Vector3.Dot(normal, offset) + Vector3.Dot(absolute, extents) < 0;
    }

    readonly List<Item>[] contents = new List<Item>[Count];
    readonly List<Door>[] exits = new List<Door>[Count];
    readonly Edge[] edges = new Edge[Count * 4];
    Vector3 eye;
    RelicPiece held;
    int zone = -1, pass;

    public RoomVisibility(Transform root, MuseumCampus campus)
    {
        for (int i = 0; i < Count; i++)
        {
            exits[i] = new List<Door>();
            contents[i] = new List<Item>();
        }
        for (int level = 0; level < 2; level++)
        for (int side = -1; side <= 1; side += 2)
        for (int row = 0; row < Rows; row++)
        {
            int id = Id(side, row, level);
            var center = Center(id);
            Connect(0, id, new Vector3(side * HalfNave, center.y, center.z), Vector3.right * side);
            if (row + 1 < Rows)
                Connect(id, Id(side, row + 1, level), center + Vector3.back * (Cell / 2), Vector3.back);
        }

        // Register after EnterMuseum lands the pieces and reveals all cleaning
        // spots. Never include the character, guide overlays or transient VFX.
        foreach (var r in root.GetComponentsInChildren<Renderer>())
        {
            if (campus.IsShell(r.transform)) continue;
            var box = r.bounds;
            r.TryGetComponent<RelicPiece>(out var piece);
            // At() splits the walking levels halfway up the stairs. A sign
            // over a ground-floor doorway can be higher than that threshold.
            Vector3 location = box.center;
            location.y = location.y >= Upper ? Upper : 0;
            int id = piece ? piece.Case.RoomId : At(location);
            contents[id == 1 ? 0 : id].Add(new Item {view = r, bounds = box, piece = piece});
        }
    }

    // RoomWall and WingFace have matching 4.60 x 4.38 m openings.
    void Connect(int a, int b, Vector3 floor, Vector3 direction)
    {
        var size = direction.x == 0 ? new Vector3(4.6f, 4.38f, 0) : new Vector3(0, 4.38f, 4.6f);
        var portal = new Door {
            to = b, forward = direction, right = Vector3.Cross(Vector3.up, direction),
            bounds = new Bounds(floor + Vector3.up * 2.19f, size + Vector3.one * (2 * Padding))
        };
        exits[a].Add(portal);
        portal.to = a;
        portal.forward = -direction;
        exits[b].Add(portal);
    }

    public void Update(Vector3 position, RelicPiece carried)
    {
        int id = At(position);
        if (id == 1) id = 0;
        // Visibility is omnidirectional. Turning in place cannot invalidate it.
        if (zone == id && held == carried && (position - eye).sqrMagnitude < Step * Step) return;
        zone = id;
        eye = position;
        held = carried;
        pass++;
        Visit(zone, 0, 0);
        foreach (var group in contents)
        foreach (var item in group)
        {
            bool hide = item.seen != pass;
            // A thrown piece may be in an entirely different room from its case.
            if (hide && item.piece != null && (item.piece == held || !item.piece.Body.isKinematic))
                hide = false;
            if (hide == item.hidden) continue;
            item.hidden = hide;
            if (item.view) item.view.forceRenderingOff = hide;
        }
    }

    bool Intersects(Bounds box, int count)
    {
        var offset = box.center - eye;
        var extent = box.extents;
        for (int i = count - 1; i >= 0; i--)
            if (edges[i].Outside(offset, extent)) return false;
        return true;
    }

    void Visit(int id, ulong path, int count)
    {
        path |= 1UL << id;
        foreach (var item in contents[id])
        {
            if (item.seen == pass) continue;
            if (count == 0 || Intersects(item.piece != null ? item.view.bounds : item.bounds, count))
                item.seen = pass;
        }
        foreach (var door in exits[id])
        {
            if ((path & (1UL << door.to)) != 0) continue;
            var delta = door.bounds.center - eye;
            var n = door.forward;
            float depth = Vector3.Dot(delta, n);
            if (depth < 0 || !Intersects(door.bounds, count)) continue;
            if (depth < Padding && door.bounds.Contains(eye))
            {
                Visit(door.to, path, count);
                continue;
            }
            // Retain the half-spaces of every previous opening along this path.
            float offset = Vector3.Dot(door.right, delta);
            const float w = 2.3f + Padding, h = 2.19f + Padding;
            edges[count]     = new Edge(n * (w + offset) - door.right * depth);
            edges[count + 1] = new Edge(n * (w - offset) + door.right * depth);
            edges[count + 2] = new Edge(n * (h + delta.y) - Vector3.up * depth);
            edges[count + 3] = new Edge(n * (h - delta.y) + Vector3.up * depth);
            Visit(door.to, path, count + 4);
        }
    }
}
