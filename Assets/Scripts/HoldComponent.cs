using UnityEngine;

public class HoldComponent : MonoBehaviour
{
    public HoldModel Data;

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) 
        {
            col.isTrigger = true;
        }
    }
}