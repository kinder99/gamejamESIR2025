using System;
using System.Linq;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TreeManager : MonoBehaviour
{
    [SerializeField] private Tilemap interactableMap;

    [SerializeField] private Tile empty;

    public int treeSpawnRate = 1000;

    public GameObject tree;
    public GameObject mole;


    void Start()
    {
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            if (UnityEngine.Random.Range(1, 100) < 20)
            {
                Instantiate(tree, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                interactableMap.SetTile(position, empty);
            } else {
                interactableMap.SetTile(position, empty);
            }
        }
    }

    void Update()
    {

        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            Boolean occupied = false;
            GameObject[] trees = GameObject.FindGameObjectsWithTag("tree");
            GameObject[] moles = GameObject.FindGameObjectsWithTag("mole");

            if (UnityEngine.Random.Range(1, treeSpawnRate) <= 1)
            {
                foreach (GameObject tree in trees)
                {
                    if (tree.transform.position == (position + new Vector3(0.5f, 0.5f, 0)))
                    {
                        occupied = true;
                        break;
                    }
                }

                foreach (GameObject mole in moles)
                { if (mole.transform.position == (position + new Vector3(0.5f, 0.5f, 0))) { occupied = true; break; } }

                if (occupied == false)
                {
                    //Debug.Log(position - new Vector3(0.5f, 0.5f, 0));
                    //Debug.Log("Not occupied");
                    if (UnityEngine.Random.Range(1, 100) < 20)
                    {
                        Instantiate(tree, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        interactableMap.SetTile(position, empty);
                    }
                    else if (UnityEngine.Random.Range(1, 100) == 1)
                    {
                        Instantiate(mole, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        interactableMap.SetTile(position, empty);
                    }
                }
            }
        }
    }
}
