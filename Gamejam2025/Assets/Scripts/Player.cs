using System;
using System.Collections.Generic;
using TreeEditor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;

public class Movement : MonoBehaviour
{
    public float moveSpeed = 4f;

    public float timer;
    private bool loseState;
    public Vector3 velocity;
    private Vector3 reference = Vector3.zero;
    public Vector3 facing;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public GameObject rockManager;
    public GameObject gnome_beta_4_11;

    void OnEnable()
    {
        timer = PlayerPrefs.GetFloat("timer");
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        Debug.Log(timer);
        if(timer <= 0f){loseState = true;}
        if(loseState) {
            Menu_Manager.Change_scene("Lose_Screen");
        }
        // Récupérer les inputs
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector2(horizontal, vertical).normalized;

        velocity = Vector3.SmoothDamp(velocity, moveSpeed * Time.deltaTime * dir, ref reference, 0.05f);
        transform.position += velocity;

        animator.SetBool("Right", dir.x > 0);
        animator.SetBool("Left", dir.x < 0);
        animator.SetBool("Up", dir.y > 0);
        animator.SetBool("Down", dir.y < 0);
        animator.SetBool("Mining", false);
        animator.SetBool("Idle", dir == Vector3.zero);

        //Interaction with rocks
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("space");
            //Mine the rock
            float posX = ((int)Math.Abs(transform.position.x) + 0.5f) * transform.position.x / Math.Abs(transform.position.x);
            float posY = ((int)Math.Abs(transform.position.y - 0.5f) + 0.5f) * transform.position.y / Math.Abs(transform.position.y);

            Vector3 position = new Vector3(posX, posY, 0);
            Vector3 hitPosition = position + dir;

            GameObject[] irons = GameObject.FindGameObjectsWithTag("iron");
            foreach (GameObject iron in irons)
            {
                if (iron.transform.position == hitPosition){
                    //Debug.Log("Fer détruit");
                    Destroy(iron);
                    // AJOUTER UN AU COMPTEUR DE FER !!!!!!!!!
                    Crafting.resources["iron"] += 1;
                    Debug.Log("Iron : " + Crafting.resources["iron"]);

                }
            }

            GameObject[] dirts = GameObject.FindGameObjectsWithTag("dirt");
            foreach (GameObject dirt in dirts)
            {
                if (dirt.transform.position == hitPosition){
                    //Debug.Log("Dirt détruit");
                    Destroy(dirt);
                    Crafting.resources["dirt"] += 1;

                    Debug.Log("Dirt : " + Crafting.resources["dirt"]);
                }
            }

            animator.SetBool("Mining", true);
            StartCoroutine(waiter());

        }

        //Escape the mines
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Menu_Manager.Change_scene("Games");
        }
    }
    IEnumerator waiter()
    {
        yield return new WaitForSeconds(0.4f);
        animator.SetBool("Mining", false);
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.DeleteAll();
    }
    void OnDisable()
    {
      PlayerPrefs.SetFloat("timer",timer);
    }
}
