using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class autoscroller : MonoBehaviour
{
    public float scrollspeed;
    [SerializeField] private MeshRenderer mesh;
    void Update()
    {
        Vector2 offset = new Vector2(0, Time.time * scrollspeed);
        mesh.material.mainTextureOffset = offset;
    }
}
