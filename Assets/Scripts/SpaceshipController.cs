using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpaceshipController : MonoBehaviour
{ 
    [Header("GameMaster")]
    public GameMaster gamemaster;
    #region definicion de controles
    [Header("Controls")]
    public InputActionReference move;
    public InputActionReference powerUp;
    public InputActionReference shoot;
    #endregion
    [Header("Parameters")]
    [SerializeField] int lives = 3;
    [SerializeField] float linearVelocity = 3f;
    int speedPowerUp = 0;
    [SerializeField] float shootCooldown = 0.7f;
    int attackPowerUp = 0;
    float cooldowntimer = 0f;
    Vector2 spawn;
   


    [SerializeField] GameObject prefabShoot;
    [SerializeField] Transform shootingPoint;
    Rigidbody2D rg2D;
    Animator animator;
    Coroutine animation;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rg2D = GetComponent<Rigidbody2D>();
        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;
        shoot.action.started += OnShoot;
        spawn = transform.position;

    }

    

    private void OnEnable()
    {
        move.action.Enable();
        powerUp.action.Enable();
        shoot.action.Enable();
    }
    private void OnDisable()
    {
        move.action.Disable();
        powerUp.action.Disable();
        shoot.action.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldowntimer > 0)
        {
            cooldowntimer-= Time.deltaTime;
        }
        rg2D.linearVelocity = rawMove * linearVelocity * (1 + speedPowerUp/3f);
    }
    Vector2 rawMove = Vector2.zero;
    void OnMove(InputAction.CallbackContext context)
    {
        
        rawMove = context.action.ReadValue < Vector2>();
        animator.SetBool("Left", rawMove.y > 0);
        animator.SetBool("Right", rawMove.y < 0);
    }
    private void OnShoot(InputAction.CallbackContext context)
    {
        if (cooldowntimer <= 0 && lives>0)
        {
            cooldowntimer = shootCooldown * (1 / Mathf.Pow(2f, (attackPowerUp / 3f)));
            
            Instantiate(prefabShoot, shootingPoint.position, Quaternion.identity);
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy") && animation==null){
            lives--;
            if(lives == 0)
            {
                animator.SetTrigger("Dead");
                animation = StartCoroutine(deadAnimation());
                
                
            }
            else
            {
                animation = StartCoroutine(hitAnimation());
            }
        }else if (collision.collider.CompareTag("PowerUp"))
        {
            int[] arrPU = collision.collider.GetComponent<PowerUpObject>().getPowerUP();
            speedPowerUp += arrPU[0];
            attackPowerUp += arrPU[1];

        }
    }
    IEnumerator hitAnimation()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color copyColor = sr.color;
        copyColor.a *= 0.5f;
        (sr.color, copyColor) = (copyColor, sr.color);
        for(int i = 0; i<5; i++)
        {
            yield return new WaitForSeconds(0.15f);
            sr.enabled = false;
            yield return new WaitForSeconds(0.15f);
            sr.enabled = true;
        }
        sr.color = copyColor;
        yield return new WaitForSeconds(0.3f);
        animation = null;
    }
    IEnumerator deadAnimation()
    {
        yield return null;
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        resetPlayer();
        gamemaster.resetGame();
        animation = null;
    }
    private void resetPlayer()
    {
        transform.position = spawn;
        lives = 3;
        speedPowerUp = 0;
        attackPowerUp = 0;
    }
}
