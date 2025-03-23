using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;
using TMPro;
public class Crafting : MonoBehaviour
{
    public Animator animator;
    public List<Order> m_orders;
    public List<GameObject> m_objects;
    public List<GameObject> curObjects;
    public List<GameObject> m_iron;
    public List<GameObject> m_wood;
    public GameObject iron;
    public GameObject wood;
    public GameObject dirt;
    public GameObject diamond;
    public GameObject gold;
    public GameObject coal;
    public GameObject mithril;
    public GameObject bluestone;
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
    public float timer = 30f;
    public bool loseState = false;
    public List<String> keyLogger;
    public String[] keys = {"a","z","e","r","t","y","u","i"}; //zzz
    public Dictionary<String, Recipe> recipes;
    public static Dictionary<String, int> resources = new(){
        {"iron",10},
        {"wood",10},
        {"dirt",10},
        {"diamond",10},
        {"gold",10},
        {"coal",10},
        {"mithril",10},
        {"bluestone",10},
    };
    public float cooldown = 0.05f;
    public static UnityEngine.Object order;
    public static int score = 0;
    public int boredomScore = 10;
    public GameObject boredomGauge;
    public TextMeshProUGUI scoreText;
    public int multiplier = 1;
    public int phaseNumber = 1;
    public float realTime = 0.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerPrefs.DeleteAll();
        keyLogger = new List<string>();
        order = Resources.Load("Prefabs/Order");
        Debug.Log(order);
        recipes = new Dictionary<string, Recipe> {
    {
        "az", ScriptableObject.CreateInstance<Recipe>().Init(pickaxe,2, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "wood", 1 }
        })
    },
    {
        "za", ScriptableObject.CreateInstance<Recipe>().Init(shovel,2, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "wood", 1 }
        })
    },
    {
        "aaz", ScriptableObject.CreateInstance<Recipe>().Init(sword,1, new Dictionary<string, int>
        {
            { "iron", 2 },
            { "wood", 1 }
        })
    },
    {
        "eey", ScriptableObject.CreateInstance<Recipe>().Init(smallFurnace,1, new Dictionary<string, int>
        {
            { "dirt", 2 },
            { "coal", 1 }
        })
    },
    {
        "rtu", ScriptableObject.CreateInstance<Recipe>().Init(collier,-2, new Dictionary<string, int>
        {
            { "diamond", 1 },
            { "gold", 1 },
            { "mithril", 1 }
        })
    },
    {
        "zzy", ScriptableObject.CreateInstance<Recipe>().Init(miTable,-3, new Dictionary<string, int>
        {
            { "wood", 2 },
            { "coal", 1 }
        })
    },
    {
        "ari", ScriptableObject.CreateInstance<Recipe>().Init(foreuse,-2, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "diamond", 1 },
            { "bluestone", 1 }
        })
    },
    {
        "ayi", ScriptableObject.CreateInstance<Recipe>().Init(lamp,-1, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "coal", 1 },
            { "bluestone", 1 }
        })
    },
    {
        "atu", ScriptableObject.CreateInstance<Recipe>().Init(armure,3, new Dictionary<string, int>
        {
            { "iron", 1 },
            { "gold", 1 },
            { "mithril", 1 }
        })
    },
    {
        "rtt", ScriptableObject.CreateInstance<Recipe>().Init(anneau,-1, new Dictionary<string, int>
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
        if(!PauseMenu.pause){
            timer -=  Time.deltaTime;
            cooldown -= Time.deltaTime;
        }
        
        animator.SetInteger("Timer",(int)timer);
        //cooldown -= Time.deltaTime;
        scoreText.text = score.ToString();
        if (cooldown <= 0f && m_orders.Count < 6)
        {
            cooldown = 2.5f;
            int item = UnityEngine.Random.Range(0, m_objects.Count);
            Order order = Create(m_objects[item]);
            var renderer = order.GetComponent<SpriteRenderer>();
            //renderer.color = new Color(255 * item, 0, 0);
            m_orders.Add(order);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            string name = Craft();
            keyLogger.Clear();
            foreach (var item in curObjects)
            {
                Destroy(item);
            }
            curObjects.Clear();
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
                    score += 10 * multiplier * ((boredomScore - 10) * (boredomScore - 10) / 10 + 10);
                    break;
                }
            }
            if(Time.realtimeSinceStartup > 120){
                timer += 1f;
            }
            else if(Time.realtimeSinceStartup > 60){
                timer += 3f;
            }
            else{
                timer += 5f;
            }
        }
        else if (Input.anyKey && keys.Contains(Input.inputString))
        {
            switch(Input.inputString){
                case "a":
                if(resources.GetValueOrDefault("iron") > 0){
                    curObjects.Add(Instantiate(iron, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "z":
                if(resources.GetValueOrDefault("wood") > 0){
                    curObjects.Add(Instantiate(wood, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "e":
                if(resources.GetValueOrDefault("dirt") > 0){
                    curObjects.Add(Instantiate(dirt, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "r":
                if(resources.GetValueOrDefault("diamond") > 0){
                    curObjects.Add(Instantiate(diamond, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "t":
                if(resources.GetValueOrDefault("gold") > 0){
                    curObjects.Add(Instantiate(gold, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "y":
                if(resources.GetValueOrDefault("coal") > 0){
                    curObjects.Add(Instantiate(coal, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "u":
                if(resources.GetValueOrDefault("mithril") > 0){
                    curObjects.Add(Instantiate(mithril, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
                case "i":
                if(resources.GetValueOrDefault("bluestone") > 0){
                    curObjects.Add(Instantiate(bluestone, new Vector3(850 + UnityEngine.Random.Range(-11,11),360+ UnityEngine.Random.Range(-11,11),0), gameObject.transform.rotation));
                }
                break;
            }
                

            if (keyLogger.Count() == 3)
            {
                keyLogger.Remove(keyLogger.First());
            }
            // Debug.Log("i pressed " + Input.inputString);
            keyLogger.Add(Input.inputString); //check if stack is overridden
        }
        if(timer <= 0f){loseState = true;}
        if(loseState) {
            // score = 0;
            Menu_Manager.Change_scene("Lose_Screen");
        }
    }

    public string Craft()
    {
        string recipe = string.Join("", keyLogger);
        if (recipes.Keys.Contains(recipe))
        {
            var selectedRecipe = recipes.GetValueOrDefault(recipe);
            if (HasEnoughResourcesFor(selectedRecipe))
            {
                // Debug.Log("craft");
                curObjects.Add(Instantiate(selectedRecipe.item));
                ConsumeResourcesFor(selectedRecipe);
                boredomScore -= selectedRecipe.boredomValue;
                boredomScore = Math.Max(0,boredomScore);
                boredomScore = Math.Min(20,boredomScore);
                Gauge o = boredomGauge.GetComponent<Gauge>();
                o.Size = boredomScore / 20.0f;
                Debug.Log(o.Size);
                return selectedRecipe.item.name;
            }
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
        GameObject newObj = Instantiate(order, new Vector3(832, 344 + (m_orders.Count * 5), 0), Quaternion.Euler(0,0,UnityEngine.Random.Range(-10f,10f))) as GameObject;
        Order newOrder = newObj.GetComponent<Order>();
        newOrder.setItem(obj);
        return newOrder;
    }

    void OnDisable()
    {
        PlayerPrefs.SetFloat("timer",timer);
    }

    void OnEnable()
    {
        PlayerPrefs.GetFloat("timer");
    }

}
