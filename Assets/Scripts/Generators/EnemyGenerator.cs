using System.Collections;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] GameObject prefabEnemy;
    [SerializeField] float timeBetweenShips = 3f;
    [SerializeField] float timeRandomizer = 2f;
    [SerializeField] float killsSpawnIncrement = 100f;
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;

    GameMaster gamemaster;

    private void Awake()
    {
        gamemaster = FindFirstObjectByType<GameMaster>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Generate());
    }

    IEnumerator Generate()
    {
        yield return new WaitForSeconds((timeBetweenShips + timeRandomizer * Random.Range(0f, 1f)) / (1 + (gamemaster.killCounter / killsSpawnIncrement)));
        while (true)
        {
            //He añadido un randomizazdor para que no sea tan predecible el spawn de enemigos
            
            Vector3 position = Vector3.Lerp(top.position, bottom.position, Random.Range(0f, 1f));
            GameObject newEnemy = Instantiate(prefabEnemy, position, Quaternion.identity);
            newEnemy.GetComponent<EnemySpaceShipBlue>().setGameMaster(gamemaster);
            yield return new WaitForSeconds((timeBetweenShips + timeRandomizer * Random.Range(0f, 1f)) / (1 + (gamemaster.killCounter / killsSpawnIncrement)));



        }
    }
}
