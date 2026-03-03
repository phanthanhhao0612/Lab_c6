using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Animator anim;

    // Hash ID
    int speedHash;
    int attackHash;

    float currentSpeed = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();

        speedHash = Animator.StringToHash("Speed");
        attackHash = Animator.StringToHash("Attack");
    }

    void Update()
    {
        float move = Mathf.Abs(Input.GetAxis("Horizontal"));

        if (move != currentSpeed)
        {
            currentSpeed = move;
            anim.SetFloat(speedHash, currentSpeed);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger(attackHash);
        }
    }
}