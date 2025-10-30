using UnityEngine;

public class Match3Item : MonoBehaviour
{
    public int itemType; // Set this to match prefab type (0, 1, 2, etc.)
    public Vector2Int gridPosition;
    public Match3Grid gridManager;
}