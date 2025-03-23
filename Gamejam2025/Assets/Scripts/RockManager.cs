using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RockManager : MonoBehaviour
{
    [SerializeField] private Tilemap interactableMap;

    [SerializeField] private Tile empty;
    [SerializeField] private Tile toFill;
    [SerializeField] private Tile iron;
    [SerializeField] private Tile dirt;

    public GameObject ironBlock;
    public GameObject dirtBlock;
    public GameObject coalBlock;
    public GameObject goldBlock;
    public GameObject diamondBlock;
    public GameObject mythrilBlock;
    public GameObject bluestoneBlock;

    private int numberOfBlock;

    void Start()
    {
        numberOfBlock = 0;
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            if (interactableMap.GetTile(position) == toFill){
                int rand = UnityEngine.Random.Range(1, 100);
                if (rand > 65)
                {
                    Instantiate(dirtBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else if (rand > 50)
                {
                    Instantiate(coalBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else if (rand > 19)
                {
                    Instantiate(ironBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else if (rand > 11)
                {
                    Instantiate(goldBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else if (rand > 6)
                {
                    Instantiate(diamondBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else if (rand > 3)
                {
                    Instantiate(mythrilBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                else
                {
                    Instantiate(bluestoneBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                    interactableMap.SetTile(position, empty);
                }
                numberOfBlock += 1;
            }
        }
    }

    void Update()
    {
        int BlockExisting = 0;

        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            if (interactableMap.GetTile(position) == empty){
                Boolean occupied = false;
                GameObject[] irons = GameObject.FindGameObjectsWithTag("iron");
                GameObject[] dirts = GameObject.FindGameObjectsWithTag("dirt");
                GameObject[] coals = GameObject.FindGameObjectsWithTag("coal");
                GameObject[] golds = GameObject.FindGameObjectsWithTag("gold");
                GameObject[] diamonds = GameObject.FindGameObjectsWithTag("diamond");
                GameObject[] mythrils = GameObject.FindGameObjectsWithTag("mythril");
                GameObject[] bluestones = GameObject.FindGameObjectsWithTag("bluestone");
                BlockExisting = irons.Length+dirts.Length+coals.Length+golds.Length+diamonds.Length+mythrils.Length+bluestones.Length;

                if (UnityEngine.Random.Range(1, 40000) <= 1)
                {
                    foreach (GameObject dirt in dirts)
                    {
                        if (dirt.transform.position == (position + new Vector3(0.5f, 0.5f, 0)))
                        {
                            occupied = true;
                            break;
                        }
                    }

                    foreach (GameObject iron in irons)
                    { if (iron.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    foreach (GameObject coal in coals)
                    { if (coal.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    foreach (GameObject gold in golds)
                    { if (gold.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    foreach (GameObject diamond in diamonds)
                    { if (diamond.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    foreach (GameObject mythril in mythrils)
                    { if (mythril.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    foreach (GameObject bluestone in bluestones)
                    { if (bluestone.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                    if (occupied == false)
                    {
                        int rand = UnityEngine.Random.Range(1, 100);
                        if (rand > 65)
                        {
                            Instantiate(dirtBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else if (rand > 50)
                        {
                            Instantiate(coalBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else if (rand > 19)
                        {
                            Instantiate(ironBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else if (rand > 11)
                        {
                            Instantiate(goldBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else if (rand > 6)
                        {
                            Instantiate(diamondBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else if (rand > 3)
                        {
                            Instantiate(mythrilBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                        else
                        {
                            Instantiate(bluestoneBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        }
                    }
                }
            }
        }

        int temp = UnityEngine.Random.Range(1,5000);
        float x = (float)(numberOfBlock-BlockExisting)/(float)numberOfBlock*100;
        //Debug.Log((0.01f*x+0.1f*x*x)/100);
        //Debug.Log(temp);
        if ((0.01f*x+0.1f*x*x)/100 > temp){
            //Debug.Log("Ca s'ecroule");
            //CA SECROUUUUUUULLLLLLLLLLLLLLLLLLLLLLEEEEEEEEEEEEEEEEEEEEE
            string[] biomes = new string[] { "iron", "coal", "dirt", "gold", "diamond", "mithril", "bluestone", "wood"};
            foreach (string str in biomes){
                Crafting.resources[str] /= 2;
            }
            Menu_Manager.Change_scene("Games");
        }
    }
}
