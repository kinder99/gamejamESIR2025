using System;
using System.Collections.Generic;
using TreeEditor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 4f;
    

    public Vector3 velocity;

    private Vector3 reference = Vector3.zero;
    public Vector3 facing;

    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public GameObject rockManager;
    public GameObject gnome_beta_4_11;

    private void Update()
    {
        // Movement
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector2(horizontal, vertical).normalized;

        //Vector3 targetVelocity = new Vector2(horizontal* moveSpeed * Time.fixedDeltaTime, vertical* moveSpeed * Time.fixedDeltaTime);

        velocity = Vector3.SmoothDamp(velocity, moveSpeed * Time.deltaTime * dir, ref reference, 0.05f);


        transform.position += velocity;

        //Animator
        if (Math.Abs(velocity.x) > Math.Abs(velocity.y))
        {
            if (velocity.x>0.001)
            {
                animator.SetBool("Right",true);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Idle",false);
                facing = new Vector3(1,0,0);
            } else if (velocity.x<-0.001){
                animator.SetBool("Right",false);animator.SetBool("Left",true);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Idle",false);
                facing = new Vector3(-1,0,0);
            } else {
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Idle",true);
            }
        } else {
            if (velocity.y>0.001)
            {
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",true);animator.SetBool("Down",false);animator.SetBool("Idle",false);
                facing = new Vector3(0,1,0);
            } else if (velocity.y<-0.001){
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",true);animator.SetBool("Idle",false);
                facing = new Vector3(0,-1,0);
            } else {
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Idle",true);
            }
        }


        //Interaction with rocks
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("space");
            //Mine the rock
            float posX = ((int)Math.Abs(transform.position.x)+0.5f) * transform.position.x/Math.Abs(transform.position.x);
            float posY = ((int)Math.Abs(transform.position.y-0.5f)+0.5f) * transform.position.y/Math.Abs(transform.position.y);

            Vector3 position = new Vector3(posX,posY,0);
            Vector3 hitPosition = position + facing;

            GameObject[] irons = GameObject.FindGameObjectsWithTag("iron");
            foreach (GameObject iron in irons )
            {
                if (iron.transform.position == hitPosition){
                    Debug.Log("Fer détruit");
                    Destroy(iron);
                    // AJOUTER UN AU COMPTEUR DE FER !!!!!!!!!
                }
            }

            GameObject[] dirts = GameObject.FindGameObjectsWithTag("dirt");
            foreach (GameObject dirt in dirts )
            {
                if (dirt.transform.position == hitPosition){
                    Debug.Log("Fer détruit");
                    Destroy(dirt);
                }
            }

            //Animator
            if (facing.x == 1)
            {
                animator.SetBool("Right",true);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Mining",true);
            } else if (facing.x == -1){
                animator.SetBool("Right",false);animator.SetBool("Left",true);animator.SetBool("Up",false);animator.SetBool("Down",false);animator.SetBool("Mining",true);
            } else if (facing.x == 1){
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",true);animator.SetBool("Down",false);animator.SetBool("Mining",true);
            } else {
                animator.SetBool("Right",false);animator.SetBool("Left",false);animator.SetBool("Up",false);animator.SetBool("Down",true);animator.SetBool("Mining",true);
            }
            StartCoroutine(waiter());
            
        }
    }
    IEnumerator waiter(){
        yield return new WaitForSeconds(0.4f);
        animator.SetBool("Mining",false);
    }
}
