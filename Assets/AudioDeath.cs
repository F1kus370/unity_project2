using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioDeath : MonoBehaviour
{
    public GameObject player;
    AudioSource sound;
    // Start is called before the first frame update
    void Start()
    {
       sound = player.GetComponent<AudioSource>(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            sound.Play();
        }
    }
}
