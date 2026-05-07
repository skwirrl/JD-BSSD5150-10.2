using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField]
    Text results;
    [SerializeField]
    Text computerChoice;

    string[] choices = {"Rock", "Paper", "Scissors"};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetGame();
    }

    public void RPSClicked(string userChoice)
    {
        int randomIndex = Random.Range(0, choices.Length); //select a random index in range of choice list
        string randomChoice = choices[randomIndex]; //get value at random index
        computerChoice.text = randomChoice; //assign random choice to computer
        checkWinner(userChoice, randomChoice); //pass choices to winner check function
    }

    private void checkWinner(string p1, string p2)
    {
        if (string.Equals(p1, p2))
        {
            results.text = "Draw";
        }

        else if (string.Equals(p1, "Rock"))
        {
            if (string.Equals(p2, "Paper"))
            {
                results.text = "Computer Wins";
            }
            else
            {
                results.text = "You Win!";
            }
        }

        else if (string.Equals(p1, "Paper"))
        {
            if (string.Equals(p2, "Scissors"))
            {
                results.text = "Computer Wins";
            }
            else
            {
                results.text = "You Win!";
            }
        }
        else if (string.Equals(p1, "Scissors"))
        {
            if (string.Equals(p2, "Rock"))
            {
                results.text = "Computer Wins";
            }
            else
            {
                results.text = "You Win!";
            }
        }
    }

    public void ResetGame()
    {
        computerChoice.text = "Ready";
        results.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
