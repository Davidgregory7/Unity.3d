using UnityEngine;

[DisallowMultipleComponent]
public class LevelData : MonoBehaviour
{
    [Header("Level Size (meters)")]
    public Vector3 levelSize = new Vector3(100f, 100f, 100f);

    [Header("Reference objects are children of this GameObject")]
    public Transform[] referenceObjects;

    private void OnValidate()
    {
        // optional: auto-populate children
        referenceObjects = GetComponentsInChildren<Transform>(true);
    }
}
