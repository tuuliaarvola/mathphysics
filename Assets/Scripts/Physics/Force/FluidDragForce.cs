using UnityEngine;

public class FluidDragForce : MonoBehaviour, IForce
{
    public float DragCoefficient = 0.8f;
    public float FluidLevel = 0f;
    
    public Vector3 CalculateForce(PhysicsObject p) {
        if (p.GetPosition().y < FluidLevel)
            return -DragCoefficient * p.GetVelocity().sqrMagnitude * p.GetVelocity().normalized;

        return Vector3.zero;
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
