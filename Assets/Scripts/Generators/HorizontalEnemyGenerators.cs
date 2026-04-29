
using System.Collections;
using UnityEngine;

public class HorizontalEnemyGenerators : MonoBehaviour
{
    [Header("Prefab del enemigo")]
    [SerializeField] GameObject prefabEnemy;

    [Header("Parametros para spawn")]
    [SerializeField] Transform up;
    [SerializeField] Transform down;
    [SerializeField] Transform left;
    [SerializeField] Transform right;

    [Header("Spawn rate")]
    [SerializeField] int minimumKillsToStart = 50;
    [SerializeField] float timeBetweenShips = 3f;
    [SerializeField] float timeRandomizer = 2f;
    [SerializeField] float killsSpawnIncrement = 100f;

    GameMaster gamemaster;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gamemaster = FindAnyObjectByType<GameMaster>();
        StartCoroutine(Generate());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator Generate()
    {
        
        while (true)
        {
            if (gamemaster.killCounter >= minimumKillsToStart)
            {
                //He añadido un randomizazdor para que no sea tan predecible el spawn de enemigos
                
                Vector3 position = new Vector2(Vector3.Lerp(right.position, left.position, Random.Range(0f, 1f)).x, Vector3.Lerp(up.position, down.position, Random.Range(0, 2)).y );
                Debug.Log("Vector2: "+position);
                HorizontalEnemySpaceship newEnemy = Instantiate(prefabEnemy, position, Quaternion.identity).GetComponent<HorizontalEnemySpaceship>();
                newEnemy.setGameMaster(gamemaster);
                newEnemy.setTopBottom(up.position, down.position);
                newEnemy.levelUP(minimumKillsToStart);
                yield return new WaitForSeconds((timeBetweenShips + timeRandomizer * Random.Range(0f, 1f)) / (1 + (gamemaster.killCounter / killsSpawnIncrement)));
            }
            else { yield return new WaitForSeconds(3f); }



        }
    }
}
