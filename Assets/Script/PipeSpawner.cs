using UnityEngine;
using System.Collections;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnInterval = 2f;
    public float spawnHeightMin = -1f;
    public float spawnHeightMax = 3f;

    void Start()
    {
        StartCoroutine(SpawnPipes());
    }

    IEnumerator SpawnPipes()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (pipePrefab != null)
            {
                float randomY = Random.Range(spawnHeightMin, spawnHeightMax);
                Vector3 spawnPosition = transform.position + Vector3.up * randomY;
                Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                Debug.LogWarning("pipePrefab belum di-assign di Inspector!");
            }
        }
    }
}
