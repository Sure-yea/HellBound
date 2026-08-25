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


/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public GameObject cam;
    public float parallaxEffect;
    public float parallaxEffectY = 0f; // Y-axis parallax! ⭐
    public float spawnOffsetFront = 2.3f;
    public float spawnOffsetBack = 2.3f;
    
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
        // Move each child with parallax effect (X and Y!)
        for (int i = 0; i < children.Count; i++)
        {
            float distX = cam.transform.position.x * parallaxEffect;
            float distY = cam.transform.position.y * parallaxEffectY; // Y parallax! ⭐
            
            float newX = childStartPos[i].x + distX;
            float newY = childStartPos[i].y + distY; // Y parallax! ⭐
            
            children[i].position = new Vector3(newX, newY, children[i].position.z);
        }
        
        // Check each child for repositioning (looping)
        for (int i = 0; i < children.Count; i++)
        {
            float distanceFromCam = children[i].position.x - cam.transform.position.x;
            
            // BACK teleport (when going LEFT)
            if (distanceFromCam < -childWidth * spawnOffsetBack)
            {
                childStartPos[i] += new Vector3(childWidth * children.Count, 0, 0);
            }
            // FRONT teleport (when going RIGHT)
            else if (distanceFromCam > childWidth * (children.Count - spawnOffsetFront))
            {
                childStartPos[i] -= new Vector3(childWidth * children.Count, 0, 0);
            }
        }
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
    public float parallaxEffectY = 0f;
    public float spawnOffsetFront = 2.3f;
    public float spawnOffsetBack = 2.3f;
    
    private List<Transform> children = new List<Transform>();
    private float childWidth;
    private List<Vector3> childStartPos = new List<Vector3>();
    private float camStartX; // Camera's starting X! ⭐
    private float camStartY; // Camera's starting Y! ⭐

    void Start()
    {
        // Save camera's starting position! ⭐
        camStartX = cam.transform.position.x;
        camStartY = cam.transform.position.y;
        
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
        // Move each child with parallax effect (X and Y relative!)
        for (int i = 0; i < children.Count; i++)
        {
            float distX = (cam.transform.position.x - camStartX) * parallaxEffect; // Relative X! ⭐
            float distY = (cam.transform.position.y - camStartY) * parallaxEffectY; // Relative Y! ⭐
            
            float newX = childStartPos[i].x + distX;
            float newY = childStartPos[i].y + distY;
            
            children[i].position = new Vector3(newX, newY, children[i].position.z);
        }
        
        // Check each child for repositioning (looping)
        for (int i = 0; i < children.Count; i++)
        {
            // Use camera's current position for looping check
            float distanceFromCam = children[i].position.x - cam.transform.position.x;
            
            // BACK teleport (when going LEFT)
            if (distanceFromCam < -childWidth * spawnOffsetBack)
            {
                childStartPos[i] += new Vector3(childWidth * children.Count, 0, 0);
            }
            // FRONT teleport (when going RIGHT)
            else if (distanceFromCam > childWidth * (children.Count - spawnOffsetFront))
            {
                childStartPos[i] -= new Vector3(childWidth * children.Count, 0, 0);
            }
        }
    }
}