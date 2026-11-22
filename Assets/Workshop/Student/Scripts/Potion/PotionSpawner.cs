using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionSpawner : MonoBehaviour
{
    [Header("Potion Prefabs")]
    public GameObject bluePotionPrefab;
    public GameObject greenPotionPrefab;
    public GameObject redPotionPrefab;

    [Header("Spawn Settings")]
    public int blueCount = 5;
    public int greenCount = 2;
    public int redCount = 5;

    public BoxCollider2D spawnArea;
    public Solution.OOPMapGenerator mapGenerator;

    private List<GameObject> spawnedPotions =
        new List<GameObject>();

    private HashSet<Vector2Int> usedPositions =
        new HashSet<Vector2Int>();

    IEnumerator Start()
    {
        if (mapGenerator == null)
            yield break;

        yield return new WaitUntil(() => mapGenerator.IsMapReady);

        SpawnPotions();
    }


    void Update()
    {
        spawnedPotions.RemoveAll(p => p == null);

        if (spawnedPotions.Count == 0)
        {
            SpawnPotions();
        }
    }

    void SpawnPotions()
    {
        if (spawnArea == null) return;

        usedPositions.Clear();

        SpawnPotion(bluePotionPrefab, blueCount);
        SpawnPotion(greenPotionPrefab, greenCount);
        SpawnPotion(redPotionPrefab, redCount);
    }

    void SpawnPotion(GameObject prefab, int count)
    {
        if (prefab == null) return;

        Bounds bounds = spawnArea.bounds;

        int minX = Mathf.CeilToInt(bounds.min.x);
        int maxX = Mathf.FloorToInt(bounds.max.x);
        int minY = Mathf.CeilToInt(bounds.min.y);
        int maxY = Mathf.FloorToInt(bounds.max.y);

        if (mapGenerator != null)
        {
            minX = Mathf.Max(0, minX);
            minY = Mathf.Max(0, minY);
            maxX = Mathf.Min(mapGenerator.X - 1, maxX);
            maxY = Mathf.Min(mapGenerator.Y - 1, maxY);
        }

        int attempts = 0;
        int spawned = 0;

        while (spawned < count && attempts < 500)
        {
            attempts++;

            int x = Random.Range(minX, maxX + 1);
            int y = Random.Range(minY, maxY + 1);

            Vector2Int position = new Vector2Int(x, y);

            if (usedPositions.Contains(position))
                continue;

            if (mapGenerator != null &&
                mapGenerator.GetMapData(x, y) != null)
                continue;

            usedPositions.Add(position);

            GameObject potion = Instantiate(
                prefab,
                new Vector3(x, y, 0),
                Quaternion.identity
            );

            spawnedPotions.Add(potion);
            spawned++;
        }
    }
}