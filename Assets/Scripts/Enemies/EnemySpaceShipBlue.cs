using UnityEngine;

public class EnemySpaceShipBlue : MonoBehaviour
{
    [SerializeField] float speed = 3f;
    [SerializeField] float leftLimitCoordinate = -3f;
    [SerializeField] float rightScreenLimit = 3f;

    [SerializeField] Color[] levelColor = new Color[2];

    GameMaster gamemaster;

    bool isGoingLeft = true;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelUP();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = isGoingLeft ? Vector2.left : Vector2.right;
        transform.Translate(direction * speed * Time.deltaTime);
        if(isGoingLeft && (transform.position.x < leftLimitCoordinate)){
            isGoingLeft=false;
        }
        if(!isGoingLeft && (transform.position.x > rightScreenLimit))
        {
            Destroy(gameObject);
        }
        
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("PlayerShot") || collision.collider.CompareTag("Player"))
        {
            gamemaster.addKill(1);
            Destroy(gameObject);

        }
    }
    public void setGameMaster(GameMaster gm)
    {
        gamemaster = gm;
    }
    public void levelUP()
    {
        //aqui voy a calcular el nivel de dificultad de estas naves
        int level = gamemaster.killCounter/100;
        if(Random.Range(0f, 100f)< gamemaster.basicEnemiesDifficulty * ((int) gamemaster.killCounter/gamemaster.basicEnemiesKillIncrement))
        {
            level++;
        }

        if(level<= 0)
        {
            return;
        }

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        
        int levelNormalized = level > levelColor.Length ? levelColor.Length : level;
        sprite.color = levelColor[levelNormalized-1];
        speed *= levelNormalized + 1;

        
    }
}
