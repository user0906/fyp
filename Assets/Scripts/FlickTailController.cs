using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlickTailScript : MonoBehaviour
{
    public Color meshColor = new Color(1f, 0.843f, 0f, 1f);

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void setColor(bool isHolding)
    {
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (isHolding)
        {
            meshRenderer.material.color = new Color(meshColor.r, meshColor.g, meshColor.b, 0.7f);
        } else
        {
            meshRenderer.material.color = new Color(meshColor.r, meshColor.g, meshColor.b, 0.2f);
        }
    }

    public void setTail(float tailLength, float posDir)
    {
        Vector3 pos = transform.position;
        Vector3[] points = new Vector3[4]
        {
            new Vector3(-1f, 0, 0),
            new Vector3(1f, 0, 0),
            new Vector3(-1f + posDir, tailLength, 0),
            new Vector3(1f + posDir, tailLength, 0)
        };
        CreateParallelogram(points);
    }

    public void CreateParallelogram(Vector3[] points)
    {
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        meshRenderer.material.color = new Color(meshColor.r, meshColor.g, meshColor.b, 0.2f);


        MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
        Mesh mesh = new Mesh();

        mesh.vertices = points;
        int[] tris = new int[6]
        {
            // lower left triangle
            0, 2, 1,
            // upper right triangle
            2, 3, 1
        };
        mesh.triangles = tris;

        Vector3[] normals = new Vector3[4]
        {
            -Vector3.forward,
            -Vector3.forward,
            -Vector3.forward,
            -Vector3.forward
        };
        mesh.normals = normals;

        Vector2[] uv = new Vector2[4]
        {
            new Vector2(0, 0),
            new Vector2(1, 0),
            new Vector2(0, 1),
            new Vector2(1, 1)
        };
        mesh.uv = uv;

        meshFilter.mesh = mesh;
    }
}
