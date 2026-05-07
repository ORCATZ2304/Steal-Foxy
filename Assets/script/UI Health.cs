using UnityEngine;
using UnityEngine.UI;

public class UIHealth : MonoBehaviour
{
    [SerializeField] private Image healthui;
    [SerializeField] private Player player;

    public static UIHealth instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        Updateuihealth();
    }

    public void Updateuihealth()
    {
        healthui.fillAmount = player.currHealth / player.maxHealth;
    }
}
