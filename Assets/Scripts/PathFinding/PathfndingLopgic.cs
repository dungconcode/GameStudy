using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathfndingLopgic : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    private void Awake()
    {
        gridManager = GetComponent<GridManager>();
    }
    public List<Node> FindPath(Vector3Int startPos, Vector3Int targetPos)
    {
        Node startNode = gridManager.GetNodePos(startPos);
        Node targetNode = gridManager.GetNodePos(targetPos);
        List<Node> openList = new List<Node>();
        HashSet<Node> closedList = new HashSet<Node>();

        openList.Add(startNode);
        while(openList.Count > 0)
        {
            Node currentNode = openList[0];
            for(int i = 1; i < openList.Count; i++)
            {
                if(openList[i].fCost < currentNode.fCost || (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);
            if(currentNode == targetNode)
            {
                return RetractPath(startNode, targetNode);
            }
            foreach (Node neighbour in gridManager.GetNeighbours(currentNode.girdPosition))
            {
                if(!neighbour.isWalkable || closedList.Contains(neighbour))
                {
                    continue;
                }
                int newMovementCostToNeighbour = currentNode.gCost + DistanceNode(currentNode, neighbour);
                if(newMovementCostToNeighbour < neighbour.gCost || !openList.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = DistanceNode(neighbour, targetNode);
                    neighbour.parentNode = currentNode;
                    if(!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }
        return null;
    }
    private List<Node> RetractPath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;
        while(currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parentNode;
        }
        path.Reverse();
        return path;
    }
    private int DistanceNode(Node nodeA, Node nodeB)
    {
        int distanceX = Mathf.Abs((int)nodeA.girdPosition.x - (int)nodeB.girdPosition.x);
        int distanceY = Mathf.Abs((int)nodeA.girdPosition.y - (int)nodeB.girdPosition.y);
        if(distanceX > distanceY)
        {
            return 14 * distanceY + 10 * (distanceX - distanceY);
        }
        return 14 * distanceX + 10 * (distanceY - distanceX);
    }
}
