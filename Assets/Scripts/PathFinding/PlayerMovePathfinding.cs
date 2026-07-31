using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;
public class PlayerMovePathfinding : MonoBehaviour
{
    public Tilemap pathVisualTilemap;
    public PathfndingLopgic pathfindingLogic;
    public Tile tilemap;

    public Vector3 target;

    private float speedMove = 5f;
    private Coroutine moveCoroutine;
    private SpriteRenderer playerSprite;

    [Header("Animation")]
    private Animator anim;
    private bool isMoving = false;  

    private void Awake()
    {
        playerSprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            Vector3Int startPos = pathVisualTilemap.WorldToCell(transform.position);
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            target = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0f);
            Vector3Int targetPos = pathVisualTilemap.WorldToCell(target);
            List<Node> path = pathfindingLogic.FindPath(startPos, targetPos);
            Debug.Log($"Click từ ô Player: {startPos} đến ô Đích: {targetPos}");
            if (path != null)
            {
                FlipSpritePlayer(mouseWorldPos);
                DrawPathFinding(path);
                if (moveCoroutine != null)
                {
                    StopCoroutine(moveCoroutine);
                }
                moveCoroutine = StartCoroutine(MoveAlongPath(path));
            }
            else
            {
                Debug.LogWarning("Không tìm thấy đường đi hoặc click ra ngoài bản đồ!");
            }
        }
        Debug.Log(isMoving);
        MovingAnimation();
    }
    private IEnumerator MoveAlongPath(List<Node> path)
    {
        foreach(Node node in path)
        {
            Vector3 targetPos = pathVisualTilemap.GetCellCenterWorld(node.girdPosition);
            while(Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, speedMove * Time.deltaTime);
                isMoving = true;
                yield return null;
            }
            
            transform.position = targetPos;

            pathVisualTilemap.SetTile(node.girdPosition, null);

        }
        isMoving = false;
        pathVisualTilemap.ClearAllTiles();
    }
    private void FlipSpritePlayer(Vector3 target)
    {
        float direction = target.x - transform.position.x;
        if(direction > 0.01f)
        {
            playerSprite.flipX = false;
        }
        else if (direction < 0.01f)
        {
            playerSprite.flipX = true;
        }
    }
    private void DrawPathFinding(List<Node> path)
    {
        pathVisualTilemap.ClearAllTiles();
        foreach (Node node in path)
        {
            pathVisualTilemap.SetTile(node.girdPosition, tilemap);
        }
    }
    private void MovingAnimation()
    {
        if (isMoving)
        {
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }
}
