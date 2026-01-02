using UnityEditor;
using UnityEngine;

public class AddMeshCollidersToMap:MonoBehaviour
{
/*    [MenuItem("Tools/Add MeshColliders To Map Children")]
*/    static void AddMeshColliders()
    {
        GameObject map = GameObject.FindWithTag("Map");
        if (map == null)
        {
            Debug.LogError("Select Map parent first.");
            return;
        }

        MeshFilter[] meshes = map.GetComponentsInChildren<MeshFilter>(true);
        int added = 0;

        foreach (MeshFilter mf in meshes)
        {
            GameObject go = mf.gameObject;

            if (go.GetComponent<Collider>() != null)
                continue;

            MeshCollider mc = go.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = false;

            added++;
        }

        Debug.Log($"Added MeshColliders to {added} objects ");
    }
}
