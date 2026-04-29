using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField]
    float speed = 3f;
    Rigidbody2D rg2D;
    private void Awake()
    {
        rg2D = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg2D.linearVelocity = Vector2.right * speed;
        Destroy(gameObject, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        
        Destroy(gameObject);

        
    }
    

}
