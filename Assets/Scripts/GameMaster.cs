using System;
using UnityEngine;

public class GameMaster : MonoBehaviour
{
    [Header("Progreso")]
    public int killCounter = 0;
    [Header("Dificultad")]
    [Header("Enemigos basicos")]
    [Range(0, 100f)]
    public int basicEnemiesDifficulty = 5;
    public int basicEnemiesKillIncrement = 10;

    [Header("Relaciones")] //no se como llamar a esto la verdad
    [SerializeField] PoweUPGenerator powerUpGenerator;
    [SerializeField] BossShipGenerator bossShipGenerator ;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void addKill(int killamount)
    {
        killCounter += killamount;
    }
    public void killAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach(GameObject enm in enemies)
        {
            Destroy(enm);
        }
        GameObject[] powerUps = GameObject.FindGameObjectsWithTag("PowerUp");
        foreach (GameObject pu in powerUps)
        {
            Destroy(pu);
        }
    }

    public void resetGame()
    {
        killAllEnemies();
        powerUpGenerator.restart();
        bossShipGenerator.resetGenerator();
        killCounter = 0;
    }
}
