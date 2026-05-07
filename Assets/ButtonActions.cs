using UnityEngine;
using UnityEngine.UI;

public class ButtonActions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void diceButtonClicked()
    {
        // Debug.Log("You just clicked the dice roller.")
        // gameObject.GetComponentInChildren<Text>().text = "You did it!";
        Text score = GameObject.FindGameObjectWithTag("Score").GetComponent<Text>(); //find our score text using the tag
        int scoreVal = int.Parse(score.text); // turn text into int
        score.text = (scoreVal + 1).ToString(); // add one, convert back to string

    }
}
