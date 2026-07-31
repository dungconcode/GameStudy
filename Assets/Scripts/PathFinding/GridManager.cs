using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [SerializeField] private Tilemap walkableTilemap;
    [SerializeField] private Tilemap unwalkableTilemap;
    public Dictionary<Vector3Int, Node> gridNodes = new Dictionary<Vector3Int, Node>();

    private void Start()
    {
        GenerateGrid();
    }
    private void GenerateGrid()
    {
        gridNodes.Clear();
        BoundsInt bounds = walkableTilemap.cellBounds;
        foreach (var pos in bounds.allPositionsWithin)
        {
            if (!walkableTilemap.HasTile(pos)) continue;
            bool isWalkable = !unwalkableTilemap.HasTile(pos);

            Node node = new Node(isWalkable, pos);
            gridNodes.Add(pos, node);
        }
    }
    public Node GetNodePos(Vector3Int gridPos)
    {
        if(gridNodes.TryGetValue(gridPos, out Node node))
        {
            return node;
        }
        return null;
    }
    public List<Node> GetNeighbours(Vector3Int node)
    {
        List<Node> neighbours = new List<Node>();
        Vector3Int[] directions = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0), // Right
            new Vector3Int(-1, 0, 0), // Left
            new Vector3Int(0, 1, 0), // Up
            new Vector3Int(0, -1, 0), // Down

            new Vector3Int(1, 1, 0),   // Phải - Trên
            new Vector3Int(1, -1, 0),  // Phải - Dưới
            new Vector3Int(-1, 1, 0),  // Trái - Trên
            new Vector3Int(-1, -1, 0)  // Trái - Dưới
        };
        foreach (Vector3Int direction in directions)
        {
            Vector3Int neighbourPos = node + direction;
            Node neighbourNode = GetNodePos(neighbourPos);
            if (neighbourNode != null && neighbourNode.isWalkable)
            {
                neighbours.Add(neighbourNode);
            }
        }
        return neighbours;
    }
}
