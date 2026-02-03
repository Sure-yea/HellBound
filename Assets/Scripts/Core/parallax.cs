/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{

    private float length, startpos;
    public GameObject cam;
    public float parallaxEffect;

    void Start()
    {
        startpos = transform.position.x;

        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float temp = (cam.transform.position.x * (1 - parallaxEffect));
        float dist = (cam.transform.position.x * parallaxEffect);

        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        if (temp > startpos + length) startpos += length;
        else if (temp < startpos - length) startpos -= length;
            }
}
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public GameObject cam;
    public float parallaxEffect;
    public float spawnOffsetFront = 2.3f; // How early to spawn in FRONT ⭐
    public float spawnOffsetBack = 2.3f;  // How early to spawn in BACK (bigger = faster!) 🔥
    
    private List<Transform> children = new List<Transform>();
    private float childWidth;
    private List<Vector3> childStartPos = new List<Vector3>();

    void Start()
    {
        // Get all child images
        foreach (Transform child in transform)
        {
            children.Add(child);
            childStartPos.Add(child.position);
        }
        
        // Get width of ONE child (assuming all are same size)
        if (children.Count > 0)
        {
            SpriteRenderer sprite = children[0].GetComponent<SpriteRenderer>();
            if (sprite != null)
            {
                childWidth = sprite.bounds.size.x;
            }
        }
    }

    void Update()
    {
        // Move each child with parallax effect
        for (int i = 0; i < children.Count; i++)
        {
            float dist = cam.transform.position.x * parallaxEffect;
            float newX = childStartPos[i].x + dist;
            children[i].position = new Vector3(newX, children[i].position.y, children[i].position.z);
        }
        
        // Check each child for repositioning (looping)
        for (int i = 0; i < children.Count; i++)
        {
            float distanceFromCam = children[i].position.x - cam.transform.position.x;
            
            // BACK teleport (when going LEFT) - uses spawnOffsetBack 🔥
            if (distanceFromCam < -childWidth * spawnOffsetBack)
            {
                childStartPos[i] += new Vector3(childWidth * children.Count, 0, 0);
            }
            // FRONT teleport (when going RIGHT) - uses spawnOffsetFront ⭐
            else if (distanceFromCam > childWidth * (children.Count - spawnOffsetFront))
            {
                childStartPos[i] -= new Vector3(childWidth * children.Count, 0, 0);
            }
        }
    }
}