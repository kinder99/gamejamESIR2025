using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Xml.Linq;
using Mono.Cecil.Cil;
using UnityEditor.PackageManager.Requests;
using Unity.Mathematics;
using Unity.VisualScripting;
using TreeEditor;
using UnityEngine.UI;
using TMPro;
public class Crafting : MonoBehaviour
{
    public List<Order> m_orders;
    public List<GameObject> m_objects;
    public GameObject candle;
    public float timer = 10f;
    public bool loseState = false;
    public List<string> keyLogger;
    public string[] keys = { "z", "q", "s", "d" }; //zzz
    public Dictionary<string, Recipe> recipes;
    public Dictionary<string, int> resources = new(){
        {"wood",10},
        {"iron",10},
    };
    public float cooldown = 0.05f;
    public static UnityEngine.Object order;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public int multiplier = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyLogger = new List<string>();
        order = Resources.Load("Prefabs/order");
        Debug.Log(order);

        recipes = new Dictionary<string, Recipe> { //follow google sheets for indexes of list cuz this is annoying
            {
                "zzz", ScriptableObject.CreateInstance<Recipe>().Init(m_objects[0], new Dictionary<string, int>
                {
                    { "iron", 1 },
                    { "wood", 1 }
                })
            },
            {
                "qzq", ScriptableObject.CreateInstance<Recipe>().Init(m_objects[1], new Dictionary<string, int>
                {
                    { "iron", 1 },
                    { "wood", 1 }
                })
            }
        };

    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        cooldown -= Time.deltaTime;
        scoreText.text = score.ToString();
        if (cooldown <= 0f && m_orders.Count <= 6)
        {
            cooldown = 5f;
            int item = UnityEngine.Random.Range(0, m_objects.Count);
            Order order = Create(m_objects[item]);
            var renderer = order.GetComponent<SpriteRenderer>();
            renderer.color = new Color(255 * item, 0, 0);
            m_orders.Add(order);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            string name = Craft();
            keyLogger.Clear();
            for (int i = 0; i < m_orders.Count; i++)
            {
                if (m_orders[i].wantedItem.name == name)
                {
                    for (int j = m_orders.Count - 1; j > i; j--)
                    {
                        m_orders[j].transform.position = m_orders[j - 1].transform.position;
                    }
                    m_orders[i].checkOrderClear(name);
                    m_orders.RemoveAt(i);
                    break;
                }
            }
            score += 10 * multiplier;
            timer += 5f;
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
        
        if(timer <= 0f){loseState = true;}
        if(loseState) { Menu_Manager.Change_scene("Lose_Screen"); }
    }

    public string Craft()
    {
        string recipe = string.Join("", keyLogger);
        if (recipes.Keys.Contains(recipe))
        {
            var selectedRecipe = recipes.GetValueOrDefault(recipe);
            if (HasEnoughResourcesFor(selectedRecipe))
            {
                Debug.Log("craft");
                Instantiate(selectedRecipe.item);
                ConsumeResourcesFor(selectedRecipe);
            }
            return selectedRecipe.item.name;
            // remove items
        }
        return "";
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

    public Order Create(GameObject obj)
    {
        GameObject newObj = Instantiate(order, new Vector3(833, 346 + (m_orders.Count * 5), 0), transform.rotation) as GameObject;
        Order newOrder = newObj.GetComponent<Order>();
        newOrder.setItem(obj);
        return newOrder;
    }

}
