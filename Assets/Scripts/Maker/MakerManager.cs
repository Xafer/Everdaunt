using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakerManager : MonoBehaviour
{
    public static MakerManager instance;

    private List<MakerCube> selection;

    [SerializeField] private GameObject gizmo;

    [SerializeField] private Mesh normalMesh;
    [SerializeField] private Mesh stretchedMesh;

    [SerializeField] private GameObject cubePrefab;

    private int selectedTexture = 0;

    [SerializeField] private List<MakerCube> allCubes;

    [SerializeField] private Color pickedColor;

    public void ListCube(MakerCube cube)
    {
        allCubes.Add(cube);
    }

    public void UnlistCube(MakerCube cube)
    {
        allCubes.Remove(cube);
    }

    public List<MakerCube> GetAllCubes()
    {
        return allCubes;
    }

    private void Awake()
    {
        instance = this;
        selection = new List<MakerCube>();
    }

    public Mesh GetCubeTypeMesh(MakerCube.CubeType type)
    {
        return type==MakerCube.CubeType.Normal ? normalMesh : stretchedMesh;
    }

    public List<MakerCube> GetSelection()
    {
        return selection;
    }

    public int GetSelectionCount()
    {
        return selection.Count;
    }

    public void SetSelection(MakerCube selected)
    {
        ClearSelection();

        selection.Add(selected);

        selected.ShowGhost(true);

        UpdateGizmoPosition();

        AddChildOfSelection(selected);
    }

    public void ClearSelectionParents()
    {
        foreach(MakerCube selected in selection)
        {
            selected.transform.parent = null;
        }
    }

    public void MakeSelectionChildOf(MakerCube parent)
    {
        if(selection.Contains(parent))
            return;

        foreach(MakerCube selected in selection)
        {
            MakerCube[] childrenOfSelected = selected.GetComponentsInChildren<MakerCube>();
            bool childIsParentParent = false;

            foreach (MakerCube child in childrenOfSelected)
            {
                if (child == parent)
                {
                    childIsParentParent = true;
                    break;
                }
            }

            if (childIsParentParent)
                continue;

            selected.transform.parent = parent.transform;
        }
    }

    public void ClearSelection()
    {
        foreach (MakerCube cube in selection)
        {
            cube.ShowGhost(false);
        }

        selection.Clear();

        UpdateGizmoPosition();
    }

    public void SelectAll()
    {
        ClearSelection();

        foreach(MakerCube cube in allCubes)
            AddToSelection(cube);
    }

    public void AddChildOfSelection(MakerCube selected)
    {
        MakerCube[] children = selected.GetComponentsInChildren<MakerCube>();

        foreach (MakerCube child in children)
        {
            if (child == selected)
                continue;
            child.ShowGhost(true);
            selection.Add(child);
        }
    }

    public void AddToSelection(MakerCube selected)
    {
        if(selection.Contains(selected) && !IsChildOfSelected(selected))
        {
            selected.ShowGhost(false);
            selection.Remove(selected);
            UpdateGizmoPosition();
            Debug.Log("Shried");
            return;
        }    

        selected.ShowGhost(true);

        selection.Add(selected);

        UpdateGizmoPosition();

        AddChildOfSelection(selected);
    }

    public void UpdateGizmoPosition()
    {
        MakerGizmoController mgc = gizmo.GetComponent<MakerGizmoController>();

        if(selection.Count == 0)
        {
            gizmo.gameObject.SetActive(false);
            return;
        }

        gizmo.gameObject.SetActive(true);

        if (selection.Count == 1)
        {
            gizmo.transform.position = selection[0].transform.position;
            gizmo.transform.rotation = mgc.GetGlobalOverride()?Quaternion.identity:selection[0].transform.rotation;
            return;
        }

        gizmo.transform.eulerAngles = Vector3.zero;

        Vector3 averagePosition = Vector3.zero;

        foreach(MakerCube cube in selection)
        {
            averagePosition += cube.transform.position;
        }

        gizmo.transform.position = averagePosition / selection.Count;
    }

    //axis in this case is 0:x, 1:y, 2:z
    public void MoveSelection(Vector3 movement)
    {
        gizmo.transform.position += gizmo.transform.rotation * movement;
        foreach(MakerCube cube in selection)
        {
            if (IsChildOfSelected(cube))
                continue;
            cube.transform.position += gizmo.transform.rotation * movement;
        }

    }

    public void RotateSelection(Quaternion rotation)
    {
        Quaternion relativeRotation = gizmo.transform.rotation;

        Quaternion gizmoTargetRotation = gizmo.transform.rotation * rotation;

        relativeRotation = gizmoTargetRotation * Quaternion.Inverse(relativeRotation);

        foreach(MakerCube cube in selection)
        {
            if (IsChildOfSelected(cube))
                continue;

            cube.transform.rotation = relativeRotation * cube.transform.rotation;
            Vector3 pos = cube.transform.position;
            pos = relativeRotation * (pos-gizmo.transform.position) + gizmo.transform.position;
            cube.transform.position = pos;
        }

        if(!gizmo.GetComponent<MakerGizmoController>().GetGlobalOverride())
            gizmo.transform.rotation = gizmoTargetRotation;
    }

    public void ScaleSelection(Vector3 scale)
    {
        foreach(MakerCube cube in selection)
        {
            cube.SetScale(cube.GetScale() + scale * 0.5f);
        }
    }

    public bool IsChildOfSelected(MakerCube cube)
    {
        MakerCube[] parentCubes = cube.GetComponentsInParent<MakerCube>();
        foreach (MakerCube parent in parentCubes)
            if (parent != cube && selection.Contains(parent))
            {
                return true;
            }
        return false;
    }

    public void SelectTexture(int textureIndex)
    {
        selectedTexture = textureIndex;
    }

    public void SetSelectionVertexColors()
    {
        foreach(MakerCube cube in selection)
        {
            cube.SetVertexColor(pickedColor);
        }
    }

    public void PaintSelection()
    {
        foreach(MakerCube cube in selection)
        {
            cube.SetTexture(selectedTexture);
        }
    }

    public void SetCubeTypeSelection(bool stretched)
    {
        foreach (MakerCube cube in selection)
        {
            cube.SetCubeType(stretched?MakerCube.CubeType.SideStretched:MakerCube.CubeType.Normal);
        }
    }

    public void AddCube()
    {
        Instantiate(cubePrefab);
    }

    public MakerCube AddCube(string data)
    {
        MakerCube cube = Instantiate(cubePrefab).GetComponent<MakerCube>();
        List<string> value = new List<string>(data.Split('|'));
        cube.transform.position = ParseVector3(value[2]);
        cube.transform.eulerAngles = ParseVector3(value[3]);
        cube.SetScale(ParseVector3(value[4]));

        Color parsedColor;

        if (ColorUtility.TryParseHtmlString('#'+value[5], out parsedColor))
            cube.SetVertexColor(parsedColor);

        cube.SetTexture(int.Parse(value[6]));

        return cube;
    }

    public Vector3 ParseVector3(string data)
    {
        string[] values = data.Split(",");

        return new Vector3(float.Parse(values[0]), float.Parse(values[1]), float.Parse(values[2]));
    }

    public void RemoveAll()
    {
        foreach (MakerCube cube in allCubes)
            Destroy(cube.gameObject);
        ClearSelection();
    }

    public void RemoveSelection()
    {
        foreach (MakerCube cube in selection)
            Destroy(cube.gameObject);

        ClearSelection();
    }

    public void DuplicateSelection()
    {
        foreach(MakerCube cube in selection)
        {
            MakerCube dupe = Instantiate(cubePrefab).GetComponent<MakerCube>();//cube.gameObject).GetComponent<MakerCube>();

            dupe.transform.position = cube.transform.position;
            dupe.transform.rotation = cube.transform.rotation;
            dupe.SetScale(cube.GetScale());
            dupe.SetTexture(cube.GetTexture());
            dupe.SetVertexColor(cube.GetVertexColor());

            //dupe.MakeCopyOfMesh();
            dupe.ShowGhost(false);
        }
    }

    public MakerController GetController()
    {
        return GetComponentInChildren<MakerController>();
    }

    public GameObject GetCubePrefab()
    {
        return cubePrefab;
    }

    public void SetPickedColor(Color color)
    {
        pickedColor = color;
    }

    public Color GetColorOfLastSelected()
    {
        if(selection.Count == 0)
            return pickedColor;

        return selection[selection.Count - 1].GetVertexColor();
    }
}
