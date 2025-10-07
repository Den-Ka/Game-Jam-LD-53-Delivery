using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquadPreset : MonoBehaviour
{
    public List<GameObject> Spots = new List<GameObject>();
    [Range(0, 1)] public float Scale = 1;

    const float _radius = 0.2f;

    private void OnValidate()
    {
        Spots.Clear();
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).name.Contains("Spot"))
            {
                Spots.Add(transform.GetChild(i).gameObject);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        foreach(GameObject spot in Spots)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(spot.transform.position, Scale * _radius);
        }
    }
}
