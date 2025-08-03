using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MakerCube : MonoBehaviour
{
    [System.Serializable]
    public enum CubeType { Normal, SideStretched };

    [SerializeField] private GameObject cube;
    [SerializeField] private GameObject cubeGhost;
    private BoxCollider bc;

    private Mesh mesh;

    private Vector2[] originalUV;

    private int textureIndex;

    private CubeType type;

    private void Awake()
    {
        bc = GetComponent<BoxCollider>();
        MakeCopyOfMesh();
    }

    private void Start()
    {
        MakerManager.instance.ListCube(this);
    }

    public void MakeCopyOfMesh()
    {
        Mesh baseMesh = cube.GetComponent<MeshFilter>().mesh;

        mesh = new Mesh();

        CopyMesh(baseMesh, true);

        originalUV = mesh.uv;
    }

    public GameObject GetCubeMeshObject()
    {
        return cube;
    }

    private void OnDestroy()
    {
        MakerManager.instance.UnlistCube(this);
    }

    public void SetCubeType(CubeType type)
    {
        this.type = type;
        CopyMesh(MakerManager.instance.GetCubeTypeMesh(type));
    }

    public void CopyMesh(Mesh baseMesh, bool overrideIndex = false)
    {
        mesh.vertices = baseMesh.vertices;
        mesh.normals = baseMesh.normals;
        mesh.uv = baseMesh.uv;
        mesh.uv2 = baseMesh.uv2;
        if (overrideIndex)
            mesh.uv3 = baseMesh.uv3;
        mesh.triangles = baseMesh.triangles;
        mesh.tangents = baseMesh.tangents;

        cube.GetComponent<MeshFilter>().mesh = mesh;
        cubeGhost.GetComponent<MeshFilter>().mesh = mesh;
    }

    private void Update()
    {
        bc.size = cube.transform.localScale;
    }

    public void SetScale(Vector3 scale)
    {
        cube.transform.localScale = Vector3.Max(scale, Vector3.one / 20f);
        ScaleUVToCube();
    }

    public Vector3 GetScale()
    {
        return cube.transform.localScale;
    }

    public void SetTexture(int t)
    {
        textureIndex = t;

        float x = (0.5f + t % 8) / 8f;
        float y = -(t + (0.5f - t % 8)) / 64f;

        Vector2 indexUV = new Vector3(x, y);

        int uvCount = mesh.uv3.Length;

        Vector2[] uv = new Vector2[uvCount];

        for (int i = 0; i < uvCount; i++)
            uv[i] = indexUV;

        mesh.uv3 = uv;

        UpdateMesh();
    }

    public int GetTexture()
    {
        return textureIndex;
    }

    public void ShowGhost(bool show)
    {
        cubeGhost.SetActive(show);
    }

    public void SetVertexColor(Color color)
    {
        Color[] vertexColors = new Color[mesh.vertices.Length];

        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            vertexColors[i] = color;
        }

        //mesh.colors = vertexColors;
        mesh.colors = vertexColors;

        UpdateMesh();
    }

    public Color GetVertexColor()
    {
        return mesh.colors.Length>0 ? mesh.colors[0] : Color.white;
    }

    //0:x+
    //1:y-
    //2:x-
    //3:y+
    //4:z+
    //6:z-
    public void ScaleUVToCube()
    {
        Vector2[] uv = new Vector2[24];
        Vector3 scale = GetScale();

        for (int i = 0; i < uv.Length; i++)
        {
            int faceIndex = i / 4;
            switch (faceIndex)
            {
                default:
                    break;
                case 0:
                    uv[i] = new Vector3(originalUV[i].x * scale.z, originalUV[i].y * scale.y);
                    break;
                case 1:
                    uv[i] = new Vector3(originalUV[i].x * scale.x, originalUV[i].y * scale.z);
                    break;
                case 2:
                    uv[i] = new Vector3(originalUV[i].x * scale.z, originalUV[i].y * scale.y);
                    break;
                case 3:
                    uv[i] = new Vector3(originalUV[i].x * scale.x, originalUV[i].y * scale.z);
                    break;
                case 4:
                    uv[i] = new Vector3(originalUV[i].x * scale.x, originalUV[i].y * scale.y);
                    break;
                case 5:
                    uv[i] = new Vector3(originalUV[i].x * scale.x, originalUV[i].y * scale.y);
                    break;
            }
        }

        mesh.uv = uv;

        UpdateMesh();
    }

    public void UpdateMesh()
    {
        cube.GetComponent<MeshFilter>().mesh = mesh;
        cubeGhost.GetComponent<MeshFilter>().mesh = mesh;

        cube.GetComponent<MeshFilter>().mesh.RecalculateNormals();
        cubeGhost.GetComponent<MeshFilter>().mesh.RecalculateNormals();
    }
}
