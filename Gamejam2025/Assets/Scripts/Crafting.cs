using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Xml.Linq;
using Mono.Cecil.Cil;
using UnityEditor.PackageManager.Requests;
public class Crafting : MonoBehaviour
{
    public List<GameObject> m_orders;
    public List<GameObject> m_iron;
    public List<GameObject> m_wood;
    public GameObject pickaxe;
    public GameObject shovel;
    public GameObject sword;
    public GameObject smallFurnace;
    public GameObject collier;
    public GameObject miTable;
    public GameObject foreuse;
    public GameObject lamp;
    public GameObject armure;
    public GameObject anneau;
    public float timer = 10f;
    public bool loseState = false;
    public List<String> keyLogger;
    public String[] keys = { "z", "q", "s", "d" }; //zzz
    public Dictionary<String, Recipe> recipes;
    public Dictionary<String, int> resources = new(){
        {"iron",10},
        {"wood",10},
        {"dirt",10},
        {"diamond",10},
        {"gold",10},
        {"coal",10},
        {"mithril",10},
        {"bluestone",10},
    };


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyLogger = new List<String>();

        recipes = new Dictionary<string, Recipe> {
    {
        "zzz", ScriptableObject.CreateInstance<Recipe>().Init(pickaxe, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "wood", 1 }
        })
    },
    {
        "zzq", ScriptableObject.CreateInstance<Recipe>().Init(shovel, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "wood", 1 }
        })
    },
    {
        "zzs", ScriptableObject.CreateInstance<Recipe>().Init(sword, new Dictionary<string, int>
        {
            { "iron", 2 },
            { "wood", 1 }
        })
    },
    {
        "zzd", ScriptableObject.CreateInstance<Recipe>().Init(smallFurnace, new Dictionary<string, int>
        {
            { "dirt", 2 },
            { "coal", 1 }
        })
    },
    {
        "zqz", ScriptableObject.CreateInstance<Recipe>().Init(collier, new Dictionary<string, int>
        {
            { "diamond", 1 },
            { "gold", 1 },
            { "mithril", 1 }
        })
    },
    {
        "zqq", ScriptableObject.CreateInstance<Recipe>().Init(miTable, new Dictionary<string, int>
        {
            { "wood", 2 },
            { "coal", 1 }
        })
    },
    {
        "zqs", ScriptableObject.CreateInstance<Recipe>().Init(foreuse, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "diamond", 1 },
            { "bluestone", 1 }
        })
    },
    {
        "zqd", ScriptableObject.CreateInstance<Recipe>().Init(lamp, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "coal", 1 },
            { "bluestone", 1 }
        })
    },
    {
        "zsz", ScriptableObject.CreateInstance<Recipe>().Init(armure, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "gold", 1 },
            { "mithril", 1 }
        })
    },
    {
        "zsq", ScriptableObject.CreateInstance<Recipe>().Init(anneau, new Dictionary<string, int>
        {
            { "diamond", 1 },
            { "gold", 2 },
        })
    }
};
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Craft();
            keyLogger.Clear();
        }
        else if (Input.anyKey && keys.Contains(Input.inputString))
        {
            if (keyLogger.Count() == 3)
            {
                keyLogger.Remove(keyLogger.First());
            }
            // Debug.Log("i pressed " + Input.inputString);
            keyLogger.Add(Input.inputString); //check if stack is overridden
        }
        if (loseState) { Menu_Manager.Change_scene("Lose_Screen"); }
    }

    public void Craft()
    {
        String recipe = String.Join("", keyLogger);
        if (recipes.Keys.Contains(recipe))
        {
            var selectedRecipe = recipes.GetValueOrDefault(recipe);
            if (HasEnoughResourcesFor(selectedRecipe))
            {
                Debug.Log("craft");
                Instantiate(selectedRecipe.item);
                ConsumeResourcesFor(selectedRecipe);
            }
            // remove items
            Debug.Log("here");
        }
    }

    public bool HasEnoughResourcesFor(Recipe r)
    {
        foreach (var k in r.resourcesNeeded.Keys)
        {
            if (resources[k] < r.resourcesNeeded[k])
            {
                return false;
            }
        }
        return true;
    }

    public void ConsumeResourcesFor(Recipe r)
    {
        foreach (var k in r.resourcesNeeded.Keys)
        {
            resources[k] -= r.resourcesNeeded[k];

        }
    }

}
