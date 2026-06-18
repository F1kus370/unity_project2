using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.WSA;

public class AudioGuiCoin : MonoBehaviour
{
    public GameObject coin;
    AudioSource sound;
    int coinScore = 0;
    // Start is called before the first frame update
    void Start()
    {
        sound = coin.GetComponent<AudioSource>();    }

    // Update is called once per frame
    void Update()
    {


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            sound.Play();
            Destroy(coin);
        }
    }

}
