using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tự động sinh ra quái vật theo chu kỳ thời gian tại các vị trí chỉ định
/// hoặc trong một khu vực ngẫu nhiên.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Cài đặt Spawn Quái")]
    [Tooltip("Prefab quái vật cần sinh ra")]
    [SerializeField] private GameObject enemyPrefab;

    [Tooltip("Thời gian giữa các lần sinh quái (giây)")]
    [SerializeField] private float spawnInterval = 5f;

    [Tooltip("Số lượng quái tối đa tồn tại cùng lúc")]
    [SerializeField] private int maxEnemiesAlive = 6;

    [Header("Vị trí Sinh Quái")]
    [Tooltip("Danh sách các vị trí xuất hiện của quái vật")]
    [SerializeField] private Transform[] spawnPoints;

    [Tooltip("Nếu không có danh sách điểm, quái sẽ sinh trong bán kính này")]
    [SerializeField] private float randomSpawnRadius = 8f;

    // Danh sách theo dõi các quái vật đang sống
    private List<GameObject> activeEnemies = new List<GameObject>();
    private float timer = 0f;

    private void Update()
    {
        // Dọn dẹp danh sách những quái đã bị tiêu diệt (null)
        activeEnemies.RemoveAll(item => item == null);

        // Đếm ngược thời gian sinh quái
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Nếu số quái hiện tại chưa đạt giới hạn thì sinh tiếp
            if (activeEnemies.Count < maxEnemiesAlive)
            {
                SpawnEnemy();
            }
        }
    }

    /// <summary>
    /// Sinh một quái vật mới
    /// </summary>
    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        Vector3 spawnPosition = transform.position;

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            // Chọn ngẫu nhiên một trong các Spawn Points
            int randomIndex = Random.Range(0, spawnPoints.Length);
            if (spawnPoints[randomIndex] != null)
            {
                spawnPosition = spawnPoints[randomIndex].position;
            }
        }
        else
        {
            // Chọn ngẫu nhiên một điểm trong bán kính hình tròn
            Vector2 randomCircle = Random.insideUnitCircle * randomSpawnRadius;
            spawnPosition = transform.position + new Vector3(randomCircle.x, randomCircle.y, 0f);
        }

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        activeEnemies.Add(newEnemy);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, randomSpawnRadius);
    }
}

