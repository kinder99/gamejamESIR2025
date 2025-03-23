using System;
using UnityEngine;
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

    public bool moleImmunity;
    private void Update()
    {
        timer -= Time.deltaTime;
        Debug.Log(timer);
        if(timer <= 0f){loseState = true;}
        if(loseState) {
            Menu_Manager.Change_scene("Lose_Screen");
        }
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
        if (dir != Vector3.zero)
        {
            facing = dir;
        }

        velocity = Vector3.SmoothDamp(velocity, moveSpeed * Time.deltaTime * dir, ref reference, 0.05f);
        transform.position += velocity;

        animator.SetBool("Right", facing.x > 0);
        animator.SetBool("Left", facing.x < 0);
        animator.SetBool("Up", facing.y > 0);
        animator.SetBool("Down", facing.y < 0);
        animator.SetBool("Mining", false);
        animator.SetBool("Idle", dir == Vector3.zero);

        //Interaction with rocks
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Debug.Log("space");
            //Mine the rock
            float posX = ((int)Math.Abs(transform.position.x) + 0.5f) * transform.position.x / Math.Abs(transform.position.x);
            float posY = ((int)Math.Abs(transform.position.y - 0.5f) + 0.5f) * transform.position.y / Math.Abs(transform.position.y);

            Vector3 position = new Vector3(posX, posY, 0);
            Vector3 hitPosition = position + facing;

            GameObject[] irons = GameObject.FindGameObjectsWithTag("iron");
            foreach (GameObject iron in irons)
            {
                if (iron.transform.position == hitPosition){
                    iron.GetComponent<BreakableBlock>().destroy();
                    Destroy(iron);
                    // AJOUTER UN AU COMPTEUR DE FER !!!!!!!!!
                    Crafting.resources["iron"] += 1;
                    //Debug.Log("Iron : " + Crafting.resources["iron"]);

                }
            }

            GameObject[] dirts = GameObject.FindGameObjectsWithTag("dirt");
            foreach (GameObject dirt in dirts)
            {
                if (dirt.transform.position == hitPosition){
                    dirt.GetComponent<BreakableBlock>().destroy();
                    Destroy(dirt);
                    // Ajoute UN AU COMPTEUR DE TERRE !!!
                    Crafting.resources["dirt"] += 1;
                    //Debug.Log("Dirt : " + Crafting.resources["dirt"]);
                }
            }

            GameObject[] golds = GameObject.FindGameObjectsWithTag("gold");
            foreach (GameObject gold in golds)
            {
                if (gold.transform.position == hitPosition){
                    gold.GetComponent<BreakableBlock>().destroy();
                    Destroy(gold);
                    // AJOUTER UN AU COMPTEUR D'OR !!!!!!!!!
                    Crafting.resources["gold"] += 1;
                    //Debug.Log("Gold : " + Crafting.resources["gold"]);
                }
            }

            GameObject[] coals = GameObject.FindGameObjectsWithTag("coal");
            foreach (GameObject coal in coals)
            {
                if (coal.transform.position == hitPosition){
                    coal.GetComponent<BreakableBlock>().destroy();
                    Destroy(coal);
                    // AJOUTER UN AU COMPTEUR DE COAL !!!!!!!!!
                    Crafting.resources["coal"] += 1;
                    //Debug.Log("Coal : " + Crafting.resources["coal"]);
                }
            }

            GameObject[] diamonds = GameObject.FindGameObjectsWithTag("diamond");
            foreach (GameObject diamond in diamonds)
            {
                if (diamond.transform.position == hitPosition){
                    diamond.GetComponent<BreakableBlock>().destroy();
                    Destroy(diamond);
                    // AJOUTER UN AU COMPTEUR DE DIAMANT !!!!!!!!!
                    Crafting.resources["diamond"] += 1;
                    //Debug.Log("Diamond : " + Crafting.resources["diamond"]);
                }
            }

            GameObject[] mythrils = GameObject.FindGameObjectsWithTag("mythril");
            foreach (GameObject mythril in mythrils)
            {
                if (mythril.transform.position == hitPosition){
                    mythril.GetComponent<BreakableBlock>().destroy();
                    Destroy(mythril);
                    // AJOUTER UN AU COMPTEUR DE MYTHRIL !!!!!!!!!
                    Crafting.resources["mithril"] += 1;
                    //Debug.Log("Mithril : " + Crafting.resources["mithril"]);
                }
            }

            GameObject[] bluestones = GameObject.FindGameObjectsWithTag("bluestone");
            foreach (GameObject bluestone in bluestones)
            {
                if (bluestone.transform.position == hitPosition){
                    bluestone.GetComponent<BreakableBlock>().destroy();
                    Destroy(bluestone);
                    // AJOUTER UN AU COMPTEUR DE BLUESTONE !!!!!!!!!
                    Crafting.resources["bluestone"] += 1;
                    //Debug.Log("Bluestone : " + Crafting.resources["bluestone"]);
                }
            }

            GameObject[] trees = GameObject.FindGameObjectsWithTag("tree");
            foreach (GameObject tree in trees)
            {
                if (tree.transform.position == hitPosition){
                    //Debug.Log("Arbre détruit");
                    Destroy(tree);
                    // AJOUTER UN AU COMPTEUR DE BOIS !!!!!!!!!
                    Crafting.resources["wood"] += 1;
                    //Debug.Log("Wood : " + Crafting.resources["wood"]);
                }
            }
            
            animator.SetBool("Mining", true);
            StartCoroutine(waiter());

        }

        if (!moleImmunity){
            //Interaction with the moles
            GameObject[] moles = GameObject.FindGameObjectsWithTag("mole");
            float posiX = ((int)Math.Abs(transform.position.x) + 0.5f) * transform.position.x / Math.Abs(transform.position.x);
            float posiY = ((int)Math.Abs(transform.position.y - 0.5f) + 0.5f) * transform.position.y / Math.Abs(transform.position.y);
            Vector3 playerposition = new Vector3(posiX, posiY, 0);

            foreach (GameObject mole in moles)
                {
                    if (mole.transform.position == playerposition){
                        mole.GetComponent<Mole>().jumpOut();
                        // RETIRER UN OU DEUX RESSOURCES
                        //Debug.Log("JE TE RETIRE DES RESSOURCESSSSS");
                        int number = UnityEngine.Random.Range(1,10);
                        string[] biomes = new string[] { "iron", "coal", "dirt", "gold", "diamond", "mithril", "bluestone", "wood"};
                        string randomString = biomes[UnityEngine.Random.Range (0, biomes.Length)];
                        Crafting.resources[randomString] -= number;
                        if (Crafting.resources[randomString]<0){Crafting.resources[randomString] = 0;}
                        moleImmunity = true;
                        StartCoroutine(waiterbis(mole));
                    }
                }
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

    IEnumerator waiterbis(GameObject mole)
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(mole);
        moleImmunity = false;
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
