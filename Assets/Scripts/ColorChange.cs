using UnityEngine;

public class ColorChange : MonoBehaviour
{
    public Material targetMaterial;
    public float interval = .2f;

    private float timer;

    void Start()
    {
        Update();
        timer = interval;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ChangeColor();
            timer = interval;
        }
    }

    void ChangeColor()
    {
        // Zufällige Farbe
        Color newColor = new Color(Random.value, Random.value, Random.value);
        targetMaterial.color = newColor;
    }
}