using System.Collections;
using UnityEngine;

public class BossShipGenerator : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;
    [SerializeField] Transform front;
    [Header("Requisitos de spawn")]
    [SerializeField] int kills = 100;
    float killcounter = 0;
    int spawncount = 0;

    [Header("Nave del boss")]
    [SerializeField] GameObject boss;



    GameMaster gameMaster;
    Coroutine coroutine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameMaster = FindAnyObjectByType<GameMaster>();
        coroutine = StartCoroutine(spawnBoss());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator spawnBoss()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            if(gameMaster.killCounter -killcounter >= kills)
            {
                BossEnemy lastBoss = FindAnyObjectByType<BossEnemy>();
                if (lastBoss != null)
                {
                    Destroy(lastBoss.gameObject); //asi evito mas de un boss, seria injusto
                }
                killcounter = gameMaster.killCounter;
                BossEnemy newBoss =Instantiate(boss, transform.position, Quaternion.identity).GetComponent<BossEnemy>();
                newBoss.spawn(top.position, bottom.position, front.position, spawncount);
                spawncount++;
            }
        }
    }

    public void resetGenerator()
    {
        killcounter = 0;
        spawncount = 0;
        StopCoroutine(coroutine);
        coroutine = StartCoroutine(spawnBoss());
    }
}
