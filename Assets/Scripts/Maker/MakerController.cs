using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakerController : MonoBehaviour
{
    [SerializeField] private Camera userCamera;
    [SerializeField] private MakerGizmoController mgc;

    private bool clickEnabled = true;
    private bool inputOverride = false;

    private bool makeNextClickChildOf = false;

    [SerializeField] private MakerCamerController mcc;

    void Update()
    {
        if (inputOverride)
            return;

        if(Input.GetMouseButtonDown(0) && clickEnabled)
        {
            Cursor.lockState = CursorLockMode.Confined;
            ClickLeft();
        }
        else if(Input.GetMouseButtonUp(0))
        {
            Cursor.lockState = CursorLockMode.None;
            UnclickLeft();
        }

        if(Input.GetMouseButtonDown(2) && clickEnabled)
        {
            Cursor.lockState = CursorLockMode.Confined;
            mcc.SetMoving(true);
        }
        else if(Input.GetMouseButtonUp(2))
        {
            Cursor.lockState = CursorLockMode.None;
            mcc.SetMoving(false);
        }

        if(Input.GetMouseButtonDown(1) && clickEnabled)
        {
            Cursor.lockState = CursorLockMode.Confined;
            mcc.SetRotating(true);
        }
        else if(Input.GetMouseButtonUp(1))
        {
            Cursor.lockState = CursorLockMode.None;
            mcc.SetRotating(false);
        }

        if(Input.mouseScrollDelta.y != 0)
            mcc.MoveCamera(-Input.mouseScrollDelta.y);

        if (Input.GetMouseButton(1))
            return;

        if (Input.GetKeyDown(KeyCode.B))
        {
            UIManager.instance.ClearAllMinimenus();
            UIManager.instance.ShowBlockCreationMinimenu(true);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            UIManager.instance.ClearAllMinimenus();
            UIManager.instance.ShowTextureSelection(true);
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            MakerGizmoController.instance.ToggleGlobalOverride();
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            makeNextClickChildOf=!makeNextClickChildOf;
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            UIManager.instance.ClearAllMinimenus();
            UIManager.instance.ShowSaveMinimenu(true);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            MakerManager.instance.SetSelectionVertexColors();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            MakerManager.instance.SelectAll();
        }
    }

    public void ClickLeft()
    {
        Ray ray = userCamera.ScreenPointToRay(Input.mousePosition);

        UIManager.instance.ClearAllMinimenus();

        if (mgc.RaycastGizmo(ray))
            return;

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 200, LayerMask.GetMask("Default")))
        {
            MakerCube clicked = hit.transform.GetComponent<MakerCube>();
            if (clicked != null && makeNextClickChildOf)
            {
                MakerManager.instance.MakeSelectionChildOf(clicked);

                makeNextClickChildOf = false;
                return;
            }
            makeNextClickChildOf = false;

            if (Input.GetKey(KeyCode.LeftShift))
                MakerManager.instance.AddToSelection(clicked);
            else
                MakerManager.instance.SetSelection(clicked);
        }
        else if (!Input.GetKey(KeyCode.LeftShift))
            MakerManager.instance.ClearSelection();
    }

    public void UnclickLeft()
    {
        mgc.ResetTransfromSelect();
    }

    public void SetClickEnabled(bool enabled)
    {
        clickEnabled = enabled;
    }

    public void OverrideInput(bool enabled)
    {
        inputOverride = enabled;
    }

    public void SetChildOfNext()
    {
        makeNextClickChildOf = true;
    }

    public bool GetClickEnabled()
    {
        return clickEnabled;
    }
}
