using System.Xml.Serialization;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private void Start()
    {
       Time.timeScale = 1.0f;
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
            Destroy(gameObject);
    }

    [SerializeField] private int Score;
    public void GetPoin(int scoreValue)
    {
        Score += scoreValue;
        score.instance.updateScore();
    }

    public int ReturnScore()
    {
        return Score;
    }
}
