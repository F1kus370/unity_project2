using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyes : MonoBehaviour
{
    public GameObject[] enemy;
    Rigidbody2D rb;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        InvokeRepeating(nameof(Spawn), 3f, 3.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Spawn()
    {
        Vector3 pos = new Vector3(Random.Range(-10f, 10f), -2);
        GameObject t_enemyes = Instantiate(enemy[0], pos, Quaternion.identity);

        Destroy(t_enemyes, 5f);
    }
}
