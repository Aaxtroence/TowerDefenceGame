using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class WaveManager : MonoBehaviour
{
    public List<Wave> waves = new List<Wave>();
    public float timeBetweenWaves = 5f;
    public Path path;

    [SerializeField] private TMP_Text waveText;
    private int currentWave = 0;
    [SerializeField] private float startInterval;
    private float startTimer = 0f;
    private bool started = false;

    private void Update() 
    {  
        if (!started)
        {
            startTimer += Time.deltaTime;
            if (startTimer >= startInterval)
            {
                started = true;
                StartCoroutine(StartNextWave());
            }
        }
    }

    private IEnumerator StartNextWave()
    {
        while (currentWave < waves.Count)
        {
            Wave wave = waves[currentWave];
            PlayerMoney.Instance?.Add(wave.prize);
            waveText.text = $"Wave {currentWave + 1}";

            foreach (var enemyData in wave.enemies)
            {
                EnemySpawner.Instance.SpawnEnemy(enemyData, path);
                yield return new WaitForSeconds(wave.spawnInterval);
            }

            currentWave++;
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        yield return StartCoroutine(WaitForAllEnemiesDead());

        SceneManager.LoadScene("Win");
    }

    private IEnumerator WaitForAllEnemiesDead()
    {
        while (FindObjectsOfType<Enemy>().Length > 0)
        {
            yield return null;
        }
    }
}
