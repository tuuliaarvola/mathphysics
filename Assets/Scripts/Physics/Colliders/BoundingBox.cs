using UnityEditor;
using UnityEngine;

public class BoundingBox : MonoBehaviour
{

    public float Width = 1.0f;
    public float Height = 1.0f;
    public Color DrawColor = Color.green;

    private void OnDrawGizmos()
    {
        Handles.DrawSolidRectangleWithOutline(new Rect(transform.position.x, transform.position.y, Width, Height), 
                                                DrawColor, DrawColor);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
