using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Lấy input trái phải
        float move = Input.GetAxis("Horizontal");

        // Gửi giá trị Speed
        anim.SetFloat("Speed", Mathf.Abs(move));

        // Nếu nhấn phím Space -> Attack
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("Attack");
        }
    }
}