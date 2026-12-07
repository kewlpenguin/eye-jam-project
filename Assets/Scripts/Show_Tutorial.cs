using UnityEngine;

public class Show_Tutorial : MonoBehaviour
{
    public GameObject Tutorial_1;
    public GameObject Tutorial_2;
    public GameObject Tutorial_3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {






    }



    private void OnMouseDown()
    {
        if (!Tutorial_1.activeInHierarchy)
        {
            Tutorial_1.SetActive(true);
            Tutorial_2.SetActive(true);
            Tutorial_3.SetActive(true);
        }
    }
}