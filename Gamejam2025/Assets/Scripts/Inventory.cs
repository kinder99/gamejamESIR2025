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
        iron.text = "Iron : " + Crafting.resources["iron"];
        wood.text = "Wood : " + Crafting.resources["wood"];
        dirt.text = "Dirt : " + Crafting.resources["dirt"];
        diamond.text = "Diamond : " + Crafting.resources["diamond"];
        gold.text = "Gold : " + Crafting.resources["gold"];
        coal.text = "Coal : " + Crafting.resources["coal"];
        mithril.text = "Mithril : " + Crafting.resources["mithril"];
        bluestone.text = "Bluestone : " + Crafting.resources["bluestone"];
    }
}