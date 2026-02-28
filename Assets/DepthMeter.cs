using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class DepthMeter : MonoBehaviour
{
    public Transform player;
    TextMeshProUGUI text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = Mathf.Round(player.position.y/50).ToString() + "m";
    }
}
