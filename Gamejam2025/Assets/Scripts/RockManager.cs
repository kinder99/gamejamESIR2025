using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RockManager : MonoBehaviour
{
    [SerializeField] private Tilemap interactableMap;

    [SerializeField] private Tile empty;
    [SerializeField] private Tile iron;
    [SerializeField] private Tile dirt;

    public GameObject ironBlock;
    public GameObject dirtBlock;

    void Start()
    {
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            if (UnityEngine.Random.Range(1, 100) < 80)
            {
                Instantiate(dirtBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                interactableMap.SetTile(position, empty);
            }
            else
            {
                Instantiate(ironBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                interactableMap.SetTile(position, empty);
            }
        }
    }

    void Update()
    {
        foreach (var position in interactableMap.cellBounds.allPositionsWithin)
        {
            Boolean occupied = false;
            if (UnityEngine.Random.Range(1, 10000) <= 1)
            {
                GameObject[] irons = GameObject.FindGameObjectsWithTag("iron");
                GameObject[] dirts = GameObject.FindGameObjectsWithTag("dirt");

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

                if (occupied == false)
                {
                    Debug.Log(position - new Vector3(0.5f, 0.5f, 0));
                    if (UnityEngine.Random.Range(1, 100) < 80)
                    {
                        Instantiate(dirtBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        interactableMap.SetTile(position, empty);
                    }
                    else
                    {
                        Instantiate(ironBlock, new Vector3(position.x + 0.5f, position.y + 0.5f, 0), transform.rotation);
                        interactableMap.SetTile(position, empty);
                    }
                }
                else
                {
                    //Debug.Log("Occupied");
                }
            }
        }
    }

    public bool IsInteractable(Vector3Int position)
    {
        TileBase tile = interactableMap.GetTile(position);

        Debug.Log(position);

        if (tile != null)
        {
            Debug.Log(tile.name);
            if (tile.name == "empty")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        return false;
    }
}
