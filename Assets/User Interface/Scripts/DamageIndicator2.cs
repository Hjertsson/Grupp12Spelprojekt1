using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class DamageIndicator2 : MonoBehaviour
{
    private TextMeshProUGUI text;
    Vector3 velocity;
    float timer = 1f;
    float force = 200f;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    public void Setup(int damage, bool missed, bool player = false, string missText = "Attack Failed")
    {
        if (player)
        {
            text.color = Color.red;
            gameObject.transform.position = Camera.main.WorldToScreenPoint(new(-7.5f, -2.5f, 0));

        }
        if (missed)
        {
            text.text = missText;
        }
        else
        {
            text.text = "-" + damage;
        }
        velocity = Vector3.up * force + Vector3.right * Random.Range(-2f, 2f) * force;
        transform.Rotate(new(0, 0, Random.Range(-20, 20)));
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        transform.Rotate(-transform.eulerAngles * Time.deltaTime * 2);
        velocity.y -= 0.5f * Time.deltaTime * force;

        text.alpha = timer;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}
