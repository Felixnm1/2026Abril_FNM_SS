
using System.Collections;
using UnityEngine;

public class PoweUPGenerator : MonoBehaviour
{
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;

    [Header("Power UPs")]
    [SerializeField] GameObject[] powerUps = new GameObject[1];

    [Header("Power UPs spawn rate")]
    [SerializeField] float timeSpawn = 30f;
    [SerializeField] float timeSpawndelay = 30f;


    Coroutine spawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner = StartCoroutine(powerUpSpawner());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void restart()
    {
        StopCoroutine(spawner);
        spawner = StartCoroutine(powerUpSpawner());
    }

    IEnumerator powerUpSpawner()
    {
        
        while (true)
        {
            yield return new WaitForSeconds(timeSpawn + (timeSpawndelay * Random.Range(0f, 1f)));
            Vector2 position = transform.position*Vector2.right + Vector2.Lerp(top.position, bottom.position, Random.Range(0f, 1f))*Vector2.up;
            Instantiate(powerUps[Random.Range(0, powerUps.Length)], position, Quaternion.identity);
        }
    }


}
