using UnityEngine;
using System.Collections;

public class Mole : MonoBehaviour
{
    public Animator animator;
    public void jumpOut(){
        animator.SetBool("JumpOut", true);
    }
}
