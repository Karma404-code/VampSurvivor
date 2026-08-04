using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Animator am;
    PlayerMovement pm;
    SpriteRenderer sr;

    void Start()
    {
        am = GetComponent<Animator>();
        pm = GetComponent<PlayerMovement>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (pm.MoveDir.x != 0 || pm.MoveDir.y !=0)
        {
            am.SetBool("Move", true);
            SpriteDirectionChecker();
        } else
        {
            am.SetBool("Move", false);
        }
    }

    void SpriteDirectionChecker()
    {
        if (pm.LastHorizontalInput < 0) {
            sr.flipX = true;
        } else
        {
            sr.flipX = false;
        }
    }
}
