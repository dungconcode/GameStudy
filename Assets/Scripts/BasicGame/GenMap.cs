using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenMap : MonoBehaviour
{
    [Header("GetComponent")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject[] gameObjectPrefab;
    [SerializeField] private GameObject enemyPrefab;

    [Header("AddLevelData")]
    public LevelData levelData;

    [Header("GenMap")]
    private int width;
    private int height;
    public float spacing;
    [Header("ScaleMap")]
    private float scale = 1f;

    
    void Start()
    {
        CaculurSpacing();
        GenMapBackGround();
    }
    private void CaculurSpacing()
    {
        width = GameManager.instance.width;
        height = GameManager.instance.height;
        if (width > 3)
        {
            scale -= (width - 3) * 0.1f;
            spacing = scale - 0.037f;
        }
        else
        {
            spacing = scale - 0.037f;
        }
    }
    
    private void GenMapBackGround()
    {
        for(int i = 0; i < width; i++)
        {
            for(int j = 0; j < height; j++)
            {         
                GameObject cell = Instantiate(cellPrefab, new Vector3(i * spacing, j * spacing, 0), Quaternion.identity);
                cell.transform.localScale = new Vector3(scale, scale, 1);
                
            }
        }
        /*for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Instantiate(enemyPrefab, new Vector3(i * spacing, j * spacing, 0), Quaternion.identity);

            }
        }*/
    }
}
