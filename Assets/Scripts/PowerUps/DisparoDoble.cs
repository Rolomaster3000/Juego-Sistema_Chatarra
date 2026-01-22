using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisparoDoble : MonoBehaviour
{
    public GameObject NavePlayer;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "poto")
        {
            NavePlayer.GetComponent<NavePlayer>().powerUps = 1;
            Destroy(gameObject);
        }
    }
}
