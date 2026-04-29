using System.Collections;
using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    Vector2 top;
    Vector2 bottom;
    Vector2 front;
    [SerializeField] GameObject enemyShot;
    [SerializeField] GameObject[] shotPoints = new GameObject[3];
    [SerializeField] float speed = 3f;
    [SerializeField] float shootSpeed = 3f;
    [SerializeField] Color[] levelColor= new Color[3];
    int level = 0;
    [SerializeField] int lives = 10;
    [SerializeField] int liveIncrease = 5;
    int currentLives = 0;

    GameMaster gameMaster;
    Rigidbody2D rg2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rg2D = GetComponent<Rigidbody2D>();
        gameMaster = FindAnyObjectByType<GameMaster>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void spawn(Vector2 t, Vector2 b, Vector2 f, int l)
    {
        top = t;
        bottom = b;
        front = f;
        level = l>3? 3: l;
        if (level > 0)
        {
            GetComponent<SpriteRenderer>().color = levelColor[level-1];
        }
        currentLives = lives + liveIncrease * level;
        StartCoroutine(frontMovement());
        StartCoroutine(verticalMovement());
        StartCoroutine(shoot());

    }
    
    IEnumerator frontMovement()
    {
        rg2D.linearVelocityX = -(speed*(1+level));
        while (transform.position.x > front.x)
        {
            yield return null;
        }
        rg2D.linearVelocityX = 0;
    }
    IEnumerator verticalMovement()
    {
        rg2D.linearVelocityY = speed * (1+level);
        while (true)
        {
            yield return null;
            if((transform.position.y <= bottom.y && rg2D.linearVelocityY<0) || (transform.position.y >= top.y && rg2D.linearVelocityY>0))
            {
                rg2D.linearVelocityY *= -1;

            }
        }
    }

    IEnumerator shoot()
    {
        while (true)
        {
            yield return new WaitForSeconds(shootSpeed/ Mathf.Pow(2, level/3f));
            foreach(GameObject p in shotPoints)
            {
                Instantiate(enemyShot, p.transform.position, Quaternion.identity);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("PlayerShot") || collision.collider.CompareTag("Player"))
        {
            currentLives--;
            if(currentLives == 0)
            {
                gameMaster.addKill(lives + liveIncrease * level);
                Destroy(gameObject);
            }
            

        }
    }
}
