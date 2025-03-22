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
public class Crafting : MonoBehaviour
{
    public List<Order> m_orders;
    public List<GameObject> m_objects;
    public float timer = 10f;
    public bool loseState = false;
    public List<String> keyLogger;
    public String[] keys = { "z", "q", "s", "d" }; //zzz
    public Dictionary<String, Recipe> recipes;
    public Dictionary<String, int> resources = new(){
        {"wood",10},
        {"iron",10},
    };
    public float cooldown = 5f;
    public static UnityEngine.Object order;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keyLogger = new List<String>();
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
        if(cooldown <= 0f){
            int item =  UnityEngine.Random.Range(0,m_objects.Count);
            Order order = Create(m_objects[0]);
            m_orders.Add(order);
            cooldown = 5f;
        }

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
        if(m_orders.Count != 0){
            foreach (var item in m_orders)
            {
                item.checkOrderClear();
            }
        }

        if(loseState){Menu_Manager.Change_scene("Lose_Screen");}
    }

    public void Craft()
    {
        String recipe = String.Join("", keyLogger);
        if (recipes.Keys.Contains(recipe))
        {
            var selectedRecipe = recipes.GetValueOrDefault(recipe);
            if (HasEnoughResourcesFor(selectedRecipe)){
                Debug.Log("craft");
                Instantiate(selectedRecipe.item);
                ConsumeResourcesFor(selectedRecipe);
            }
            // remove items
            Debug.Log("here");
        }
    }

    public bool HasEnoughResourcesFor(Recipe r) {
        foreach (var k in r.resourcesNeeded.Keys) {
            if (resources[k] < r.resourcesNeeded[k]){
                return false;
            }
        }
        return true;
    }

    public void ConsumeResourcesFor(Recipe r) {
        foreach (var k in r.resourcesNeeded.Keys) {
            resources[k] -= r.resourcesNeeded[k];
            
        }
    }

    public Order Create(GameObject obj){
        GameObject newObj = Instantiate(order) as GameObject;
        Order newOrder = newObj.GetComponent<Order>();
        newOrder.setItem(obj);
        return newOrder;
    }

}
