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
            if (pm.MoveDir.y > 0)
            {
                am.SetBool("Up", true);
                am.SetBool("Down", false);
            }

            if (pm.MoveDir.y < 0 )
            {
                am.SetBool("Down", true);
                am.SetBool("Up", false);
            }

            if (pm.MoveDir. y == 0)
            {
                am.SetBool("Up", false);
                am.SetBool("Down", false);
            }
            am.SetBool("Move", true);
            SpriteDirectionChecker();
        } else
        {
            am.SetBool("Move", false);
            am.SetBool("Up", false);
            am.SetBool("Down", false);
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

    public void PlayerHurt(int val)
    {
        if (val == 1)
        {
            am.SetBool("Hurt", true);
        } else if (val == 0)
        {
            am.SetBool("Hurt", false);
        }

    }
}
