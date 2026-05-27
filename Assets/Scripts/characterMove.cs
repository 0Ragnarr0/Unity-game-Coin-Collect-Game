using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class characterMove : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    // Start is called before the first frame update
    public float rotationSpeed = 720.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 moveDirection = new Vector3(horizontal,0,vertical);
        if (moveDirection.magnitude > 0.1f){
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
            Quaternion targetRotation =  Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
        }
        

    }
}
