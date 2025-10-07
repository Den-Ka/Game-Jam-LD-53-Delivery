using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCinematic : MonoBehaviour
{
    public Camera cam;
    public List<GameObject> points;
    public int pIndex = 1;
    public AnimationCurve cameraCurve;

    void Start()
    {
        points = new List<GameObject>();
        foreach(Transform child in transform)
        {
            points.Add(child.gameObject);
        }
        cam.transform.position = points[0].transform.position;
        cam.transform.rotation = points[0].transform.rotation;
    }

    IEnumerator MoveCameraAtBeginig()
    {
        float[] distances = new float[points.Count - 1];
        for (int i = 0; i < distances.Length; i++)
        {
            distances[i] = Vector3.Distance(points[i].transform.position, points[i+1].transform.position);
        }
        float totalDist = 0;
        foreach(float d in distances)
        {
            totalDist += d;
        }

        float totalTime = 5f;

        Vector3 sPos, fPos;
        Quaternion sRot, fRot;

        for (int i = 0; i < distances.Length; i++)
        {
            float currentTime = totalTime * (distances[i] / totalDist);
            float time = 0f;

            sPos = points[i].transform.position;
            fPos = points[i+1].transform.position;
            sRot = points[i].transform.rotation;
            fRot = points[i+1].transform.rotation;

            while (time < currentTime)
            {
                float progress = cameraCurve.Evaluate(time/currentTime);

                cam.transform.position = Vector3.Lerp(sPos, fPos, progress);
                cam.transform.rotation = Quaternion.Lerp(sRot, fRot, progress);

                time += Time.deltaTime;
                yield return null;
            }
            if (i == distances.Length - 1)
            {
                cam.transform.position = fPos;
                cam.transform.rotation = fRot;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
