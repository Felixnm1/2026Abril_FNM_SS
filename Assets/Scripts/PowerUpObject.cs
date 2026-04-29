using System;
using UnityEngine;

public class PowerUpObject : MonoBehaviour
{
    public bool speed;
    public bool atack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public int[] getPowerUP()
    {
        return new int[] { speed ? 1 : 0, atack ? 1 : 0 };
    }
}
