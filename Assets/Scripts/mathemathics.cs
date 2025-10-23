using UnityEngine;
using TMPro;
public class mathemathics : MonoBehaviour
{

    public TextMeshProUGUI ourText;
    private int startingNumber = 10;
    private int currentNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ourText.text = startingNumber.ToString();
    }


    // Update is called once per frame
    void Update()
    {

    }

    public void addNumber(int numberToAdd)
    {
        numberToAdd = 20;
        currentNumber = currentNumber + numberToAdd;
        ourText.text = currentNumber.ToString();
    }

    public void subNumber(int numberToSub)
    {
        numberToSub = 10;
        currentNumber = currentNumber - numberToSub;
        ourText.text = currentNumber.ToString();
    }
}
