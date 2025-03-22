using UnityEngine;

public class Gauge : MonoBehaviour
{

    public float Size = 0.5f ;
    public GameObject child;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void SetSize(float size){
        Size = size;
    }

    // Update is called once per frame
    void Update()
    {
        child.transform.localScale = new Vector3(Size,child.transform.localScale.y,child.transform.localScale.z);
        child.transform.localPosition = new Vector3(-0.5f+Size/2,child.transform.localPosition.y,child.transform.localPosition.z);
    }
}
