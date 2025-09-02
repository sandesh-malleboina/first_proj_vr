using UnityEngine;

public class looking : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Renderer rend;
    public Color normalColor = Color.white;      // Default color
    public Color highlightColor = Color.yellow;  // When gazed at

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    

    public void OnPointerEnter()
    {
        rend.material.color = highlightColor;
    }

    public void OnPointerExit()     
    {
        rend.material.color = normalColor;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
