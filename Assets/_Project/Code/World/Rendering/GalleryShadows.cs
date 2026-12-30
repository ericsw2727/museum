using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// One transparent mesh per room. The workshop has its own animated shadows.
internal sealed class GalleryShadows
{
    readonly Mesh mesh;
    readonly MeshRenderer renderer;
    readonly int[] indices;
    int visible;

    public GalleryShadows(Transform root, int id, List<RelicPiece> pieces, Material shadow, Mesh mesh)
    {
        this.mesh = mesh;
        var center = MuseumPlan.Center(id);
        var batch = new GameObject("바닥 그림자 " + id);
        batch.transform.SetParent(root, false);
        batch.transform.position = center;
        batch.AddComponent<MeshFilter>().sharedMesh = mesh;
        renderer = batch.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = shadow;
        renderer.shadowCastingMode = ShadowCastingMode.Off;

        var points = new Vector3[pieces.Count * 4];
        var uv = new Vector2[points.Length];
        indices = new int[pieces.Count * 6];
        for (int i = 0; i < pieces.Count; i++)
        {
            var piece = pieces[i];
            float w = Mathf.Clamp(piece.Radius * 2.72f, .48f, 1.83f) * .5f;
            float h = w * .88f;
            var p = piece.Home - center;
            p.y = .032f;
            int j = i * 4;
            points[j]     = p + new Vector3(-w, 0, -h);
            points[j + 1] = p + new Vector3( w, 0, -h);
            points[j + 2] = p + new Vector3(-w, 0,  h);
            points[j + 3] = p + new Vector3( w, 0,  h);
            uv[j] = Vector2.zero;
            uv[j + 1] = Vector2.right;
            uv[j + 2] = Vector2.up;
            uv[j + 3] = Vector2.one;
            int slot = i;
            piece.SetGalleryShadow = show => SetVisible(slot, show);
        }

        // All pieces start on their cases. Land() enables the individual quads.
        mesh.MarkDynamic();
        mesh.vertices = points;
        mesh.uv = uv;
        mesh.triangles = indices;
        mesh.RecalculateBounds();
        renderer.enabled = false;
    }

    void SetVisible(int slot, bool show)
    {
        int k = slot * 6, j = slot * 4;
        if ((indices[k + 1] != 0) == show) return;
        // Degenerate triangles leave every other piece's index range stable.
        indices[k] = indices[k + 3] = show ? j : 0;
        indices[k + 1] = show ? j + 2 : 0;
        indices[k + 2] = indices[k + 4] = show ? j + 3 : 0;
        indices[k + 5] = show ? j + 1 : 0;
        visible += show ? 1 : -1;
        mesh.SetTriangles(indices, 0, false);
        renderer.enabled = visible > 0;
    }
}
