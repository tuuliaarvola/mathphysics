using UnityEngine;

public class AABB : MonoBehaviour
{
    public GameObject A;
    public GameObject B;

    private void OnDrawGizmos()
    {
        if (!CheckCollision())
        {
            A.GetComponent<BoundingBox>().DrawColor = Color.red;
            B.GetComponent<BoundingBox>().DrawColor = Color.red;
        }
        else
        {
            A.GetComponent<BoundingBox>().DrawColor = Color.green;
            B.GetComponent<BoundingBox>().DrawColor = Color.green;
        }
    }

    private bool CheckCollision()
    {
        Vector3 a = A.transform.position;  // Lower left hand corners
        Vector3 b = B.transform.position;
        BoundingBox boxA = A.GetComponent<BoundingBox>();  // Widths and heights
        BoundingBox boxB = B.GetComponent<BoundingBox>();

        float MinXA = a.x;
        float MinXB = b.x;
        float MinYA = a.y;
        float MinYB = b.y;

        float MaxXA = a.x + boxA.Width;
        float MaxXB = b.x + boxB.Width;
        float MaxYA = a.y + boxA.Height;
        float MaxYB = b.y + boxB.Height;

        float DiffX1 = MinXA - MaxXB;
        float DiffX2 = MinXB - MaxXA;
        float DiffY1 = MinYA - MaxYB;
        float DiffY2 = MinYB - MaxYA;

        Debug.Log("Differences:\n" + DiffX1 + "\n" + DiffX2 + "\n" + DiffY1 + "\n" + DiffY2);

        return (DiffX1 > 0f || DiffX2 > 0f || DiffY1 > 0f || DiffY2 > 0f);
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
