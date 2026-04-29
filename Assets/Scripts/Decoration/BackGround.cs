using UnityEngine;

public class BackGround : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    float width;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        width = (Camera.main.orthographicSize * 2f) * Camera.main.aspect;
    }



    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
        if(transform.position.x <= -width)
        {
            transform.position += Vector3.right * width * 2f;
        }
    }
}
