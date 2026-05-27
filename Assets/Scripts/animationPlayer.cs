using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animationPlayer : MonoBehaviour
{
    public AnimationClip idleAnimationClip;
    public AnimationClip jumpAnimationClip;
    public AnimationClip runAnimationClip;

    private Animation animationComponent;
    // Stop current idle animation when jump or run animation starts playing
    // Resume idle animation when jump or run animation ends
    // stop run animation when jump animation starts playing
    // run continuously when movement keys are pressed
    //IDLe animation should continue playing when there is no run or jump animation playing
    // Start is called before the first frame update
    private string currentAnimation = "Idle";
    private bool isJumping = false;
    private bool isRunning = false;

    void Start()
    {
        animationComponent = GetComponent<Animation>();

        if (animationComponent == null)
        {
            animationComponent = gameObject.AddComponent<Animation>();

            Debug.Log("Animation component was missing and has been added.");

            animationComponent.AddClip(idleAnimationClip, "Idle");
            animationComponent.AddClip(jumpAnimationClip, "Jump");
            animationComponent.AddClip(runAnimationClip, "Run");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space) && isJumping == false)
        {
            isJumping = true;
            animationComponent.Play("Jump");
            Debug.Log("Jumping");
        }
        else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            if (!isRunning && !isJumping)
            {
                isRunning = true;
                animationComponent.Play("Run");
                Debug.Log("Running");
            }
        }
        else
        {
            if (isRunning && !isJumping)
            {
                isRunning = false;
                animationComponent.Play("Idle");
                Debug.Log("Stopped Running");
            }
        }
        while (animationComponent.isPlaying == false)
        {
            if (isJumping)
            {
                isJumping = false;
                Debug.Log("Landed");
            }
            if (isRunning)
            {
                isRunning = false;
            }
            if (!isJumping && !isRunning)
            {
                animationComponent.Play("Idle");
            }
        }
    }
}
