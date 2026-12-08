using System;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("Limites")]
    [SerializeField] private float limitRight;
    [SerializeField] private float limitLeft;

    [Header("Movimiento")]
    [SerializeField] private float speed;

    [Header("Referencias")]
    [SerializeField] private GameObject player;

    private SpriteRenderer sr;
    private Vector3 direction;

    void Start()
    {
        direction = Vector3.right;

        sr = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (player)
        {
            transform.position += direction * speed * Time.deltaTime;

            if (transform.position.x > limitRight || transform.position.x < limitLeft)
            {
                direction *= -1;
            }

            if (direction.x < 0f)
            {
                sr.flipX = false;
            }
            else
            {
                sr.flipX = true;
            }
        }
    }
}
