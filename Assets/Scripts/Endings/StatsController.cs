using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StatsController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI portraitsCorrect;
    [SerializeField] TextMeshProUGUI cutleryLaid;
    [SerializeField] TextMeshProUGUI invitationsCorrect;
    [SerializeField] TextMeshProUGUI avgSliceWidth;

    private GameManager gameManager;

    void Awake()
    {
        this.gameManager = FindObjectOfType<GameManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        this.portraitsCorrect.text += this.gameManager.getStat(0);
        this.cutleryLaid.text += this.gameManager.getStat(1);
        this.invitationsCorrect.text += this.gameManager.getStat(2);
        this.avgSliceWidth.text += this.gameManager.getStat(3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void mainMenu() {
        SceneManager.LoadScene("Main Menu");
    }
}
