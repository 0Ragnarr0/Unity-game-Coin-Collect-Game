using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other){
        
        if (other.gameObject.CompareTag("Player")){
            Destroy(this.gameObject);
            GameManager.Instance.AddScore(1);
            Debug.Log("コインを取りました");
        }
        
    }
}
