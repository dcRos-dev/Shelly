using UnityEngine;
using UnityEngine.UI;

public class HealthBarHandler : MonoBehaviour
{
    public Image fillImage;
    public Player player;

    private int maxHealth;
    private float targetFill = 1f;
    public float fillSpeed = 5f;

    private int MaxHealth;

    private void Start()
    {
    }

    void Update()
    {
        if (maxHealth == 0)
        {
            maxHealth = player.health;
            targetFill = 1f;
        }
        transform.forward = Camera.main.transform.forward;
        targetFill = Mathf.Clamp01((float)player.health / maxHealth);
        fillImage.rectTransform.localScale = new Vector3(targetFill, 1f, 1f);
    }
}
