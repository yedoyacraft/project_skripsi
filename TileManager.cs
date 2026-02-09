using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    [Header("Array Prefab (0 = Start, 1+ = Jalur Generate)")]
    public GameObject[] tilePrefabs;

    [Header("Referensi Pemain")]
    public Transform playerTransform;

    [Header("Pengaturan")]
    public float tileLength = 99f;
    public int bufferTiles = 5;
    public float safeZone = 5f;

    [Header("Perlin Noise (tidak dominan)")]
    [Tooltip("Skala kecil agar pengaruh noise sangat lemah")]
    public float noiseScale = 0.1f;

    private float zSpawn = 0f;
    private readonly Queue<GameObject> active = new();
    private int tileCounter = 0;

    private float perlinSeed;
    private int lastTileIndex = -1; // Untuk menghindari duplikat

    private void Start()
    {
        perlinSeed = Random.Range(0f, 1000f);
        SpawnTile(0); // Start tile
    }

    private void Update()
    {
        if (playerTransform.position.z + safeZone > zSpawn - tileLength)
            SpawnTile(GetRandomTileIndexWithLightPerlin());

        if (active.Count > bufferTiles)
        {
            GameObject tileToDestroy = active.Dequeue();
            Debug.Log($"<color=orange>DESTROY:</color> Menghapus tile '{tileToDestroy.name}'.");
            Destroy(tileToDestroy);
        }
    }

    private int GetRandomTileIndexWithLightPerlin()
    {
        int minIndex = 1; // index tile yang boleh di-clone (bukan start)
        int maxIndex = tilePrefabs.Length - 1; // total tile terakhir

        int index;

        // Kombinasi acak ringan dan Perlin yang lemah
        float perlin = Mathf.PerlinNoise(tileCounter * noiseScale, perlinSeed);
        float randomBias = Random.Range(-0.3f, 0.3f);
        float mixedValue = Mathf.Clamp01(perlin + randomBias);

        // Petakan ke index tile (1 sampai maxIndex)
        index = Mathf.RoundToInt(Mathf.Lerp(minIndex, maxIndex, mixedValue));

        // Hindari tile yang sama berturut-turut
        if (index == lastTileIndex)
        {
            // Coba cari index baru berbeda
            int tries = 0;
            do
            {
                index = Random.Range(minIndex, maxIndex + 1);
                tries++;
            } while (index == lastTileIndex && tries < 10);
        }

        lastTileIndex = index;
        tileCounter++;

        return index;
    }


    private void SpawnTile(int index)
    {
        if (index < 0 || index >= tilePrefabs.Length)
        {
            Debug.LogError($"Indeks {index} di luar batas! Gunakan fallback index 1.");
            index = 1;
        }

        GameObject tile = Instantiate(
            tilePrefabs[index],
            Vector3.forward * zSpawn,
            tilePrefabs[index].transform.rotation);

        active.Enqueue(tile);
        zSpawn += tileLength;

        Debug.Log($"<color=green>GENERATE:</color> Cloning tile '{tile.name}' (Prefab Index: {index}) berhasil.");
    }
}
