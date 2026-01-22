using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NavePlayer : MonoBehaviour
{
    //variables para el movimiento
    public float speed;
    private Rigidbody2D _rigidbody;
    private Vector2 movimiento;

    //powerups
    public int powerUps;

    private int vidaPlayer = 5;

    //variables para el disparo 
    public GameObject Laser;
    public Transform FirePoint;
    public Transform firePoints;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }
    

    void Update()
    {
        //movimiento de la nave con axis
        movimiento.x = Input.GetAxis("Horizontal");
        movimiento.y = Input.GetAxis("Vertical");

        
        if (Input.GetKeyDown(KeyCode.Space)||Input.GetButtonDown("Jump")||Input.GetMouseButtonDown(0))
        {
            if (powerUps == 0)
            {
                DisparoBasico();
            }
            else if (powerUps==1)
            {
                print("xupayini");
            }
        }
    }

    void FixedUpdate()
    {
        _rigidbody.velocity = movimiento * speed * Time.fixedDeltaTime;
        if (vidaPlayer==0)
        {
            print("te moristes wero");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        vidaPlayer--;
        print(vidaPlayer);
    }

    private void DisparoBasico()
    {
        Instantiate(Laser, FirePoint.position, Quaternion.identity);
    }
}
