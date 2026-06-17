using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AudioGuiCoin : MonoBehaviour
{
    public GameObject coin;
    AudioSource sound;
    public AudioSource clip;
    int coinScore = 0;
    // Start is called before the first frame update
    void Start()
    {
       sound = coin.GetComponent<AudioSource>();
        sound = coin.GetComponentAtIndex<AudioSource>(0);
    }

    // Update is called once per frame
    void Update()
    {


    }

  
}
