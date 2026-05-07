using UnityEngine;
using TMPro;

public class score : MonoBehaviour
{
    [SerializeField] private TMP_Text uiscore;
    public static score instance;

    private void Awake()
    {
        instance = this;
    }

    public void updateScore()
    {
        uiscore.text = GameManager.instance.ReturnScore().ToString();

    }
}
