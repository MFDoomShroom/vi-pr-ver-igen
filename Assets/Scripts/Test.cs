using UnityEngine;

public class Test : MonoBehaviour
{

    public GameObject videoPanel;
    public GameObject mathPanel;
    public GameObject swordPanel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void changePanel(string nameOfPanel)
    {
        videoPanel.SetActive(nameOfPanel == "video");
        mathPanel.SetActive(nameOfPanel == "math");
        swordPanel.SetActive(nameOfPanel == "sword");
    }
}
