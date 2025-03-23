using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public TextMeshProUGUI iron;
    public TextMeshProUGUI wood;
    public TextMeshProUGUI dirt;
    public TextMeshProUGUI diamond;
    public TextMeshProUGUI gold;
    public TextMeshProUGUI coal;
    public TextMeshProUGUI mithril;
    public TextMeshProUGUI bluestone;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        iron.text = "Iron (a) : " + Crafting.resources["iron"];
        wood.text = "Wood (z) : " + Crafting.resources["wood"];
        dirt.text = "Dirt (e) : " + Crafting.resources["dirt"];
        diamond.text = "Diamond (r) : " + Crafting.resources["diamond"];
        gold.text = "Gold (t) : " + Crafting.resources["gold"];
        coal.text = "Coal (y) : " + Crafting.resources["coal"];
        mithril.text = "Mithril (u) : " + Crafting.resources["mithril"];
        bluestone.text = "Bluestone (i) : " + Crafting.resources["bluestone"];
    }
}