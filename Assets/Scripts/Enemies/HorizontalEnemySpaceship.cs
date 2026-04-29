
using System.Collections;
using UnityEngine;

public class HorizontalEnemySpaceship : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] GameObject enemyShoot;
    [SerializeField] Transform shootingPoint;

    [SerializeField] Color[] levelColor = new Color[2];
    [SerializeField] float speed = 3f;
    [SerializeField] float shootSpeed = 2f;

    GameMaster gamemaster;


    Vector2 top;
    Vector2 bottom;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //speed = transform.position.y >0? speed*-1: speed;
        if (transform.position.y > 0)
        {
            speed *= -1;
        }
        StartCoroutine(shoot());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
        if(transform.position.y > top.y || transform.position.y < bottom.y)
        {
            Debug.Log("nave horizontal destruida");
            Destroy(gameObject);
        }
    }
    public void setGameMaster(GameMaster gm)
    {
        gamemaster = gm;
    }
    public void setTopBottom(Vector2 up, Vector2 down)
    {
        top = up; bottom = down;
    }
    public void levelUP(int killminimum)
    {
        int killCounter = (gamemaster.killCounter - killminimum);
        int level = killCounter / 100;
        if (Random.Range(0f, 100f) < gamemaster.basicEnemiesDifficulty * ((int)killCounter / gamemaster.basicEnemiesKillIncrement))
        {
            level++;
        }

        if (level <= 0)
        {
            return;
        }

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        int levelNormalized = level > levelColor.Length ? levelColor.Length : level;
        sprite.color = levelColor[levelNormalized - 1];
        speed *= levelNormalized + 1;
        shootSpeed *= 1/ levelNormalized +1;
    }


    IEnumerator shoot()
    {
        yield return new WaitForSeconds(shootSpeed*Random.Range(0f, 1f));
        while (true)
        {
            
            Instantiate(enemyShoot, shootingPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(shootSpeed);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("PlayerShot"))
        {
            gamemaster.addKill(2);
            Destroy(gameObject);
        }
    }
}
