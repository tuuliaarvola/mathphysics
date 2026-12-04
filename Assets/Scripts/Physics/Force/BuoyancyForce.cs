using System;
using UnityEditor;
using UnityEngine;

public class BuoyancyForce : MonoBehaviour, IForce {

    public float Density = 1f;
    public float FluidLevel = 0f;
    public float Gravity = 9.81f;
    
    public Vector3 CalculateForce(PhysicsObject p) {

        float percentage = 0f;
        float level = p.GetPosition().y;
        if ( level < FluidLevel) {
            
            percentage = (FluidLevel - level) / p.Height;
            percentage = Mathf.Clamp01(percentage);
            // F = rho * V * g;            
            return Density * p.Volume * percentage * Gravity * Vector3.up; 
        }
        return Vector3.zero;
    }

    private void OnDrawGizmos() {
        Color myColor = Color.cornflowerBlue;
        myColor.a = 0.5f;
        Handles.DrawSolidRectangleWithOutline(new Rect(-100f, FluidLevel-10f, 200f, 10f), myColor, Color.dodgerBlue);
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
