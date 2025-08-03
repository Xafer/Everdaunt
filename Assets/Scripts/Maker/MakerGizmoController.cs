using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MakerGizmoController : MonoBehaviour
{
    public static MakerGizmoController instance;

    private enum GizmoTransform { None, MoveX, MoveY, MoveZ, ScaleX, ScaleY, ScaleZ, RotateX, RotateY, RotateZ }

    [SerializeField] private bool globalOverride;

    private GizmoTransform currentTransform = GizmoTransform.None;

    [SerializeField] private Camera eye; 

    private void Awake()
    {
        instance = this;
    }

    public bool RaycastGizmo(Ray ray)
    {
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, 200, LayerMask.GetMask("Gizmo")))
        {
            switch(hit.transform.name)
            {
                default: break;
                case "mx":
                    currentTransform = GizmoTransform.MoveX;
                    break;
                case "my":
                    currentTransform = GizmoTransform.MoveY;
                    break;
                case "mz":
                    currentTransform = GizmoTransform.MoveZ;
                    break;
                case "sx":
                    currentTransform = GizmoTransform.ScaleX;
                    break;
                case "sy":
                    currentTransform = GizmoTransform.ScaleY;
                    break;
                case "sz":
                    currentTransform = GizmoTransform.ScaleZ;
                    break;
                case "rx":
                    currentTransform = GizmoTransform.RotateX;
                    break;
                case "ry":
                    currentTransform = GizmoTransform.RotateY;
                    break;
                case "rz":
                    currentTransform = GizmoTransform.RotateZ;
                    break;
            }
            return true;
        }

        return false;
    }

    public void ResetTransfromSelect()
    {
        currentTransform = GizmoTransform.None;
    }

    private void Update()
    {
        transform.localScale = Vector3.one * (eye.transform.position - transform.position).magnitude / 9;

        float horizontal = Input.GetAxis("Mouse X");
        float vertical = Input.GetAxis("Mouse Y");

        if (horizontal == 0)
            return;

        Vector3 movement = Vector3.zero;
        Quaternion rotation = Quaternion.identity;
        Vector3 scaling = Vector3.zero;
        switch (currentTransform)
        {
            case GizmoTransform.None:break;
            case GizmoTransform.MoveX:
                movement = Vector3.right * horizontal;
                break;
            case GizmoTransform.MoveY:
                movement = Vector3.up * horizontal;
                break;
            case GizmoTransform.MoveZ:
                movement = Vector3.forward * horizontal;
                break;
            case GizmoTransform.ScaleX:
                scaling = Vector3.up * horizontal;
                break;
            case GizmoTransform.ScaleY:
                scaling = Vector3.right * horizontal;
                break;
            case GizmoTransform.ScaleZ:
                scaling = Vector3.forward * horizontal;
                break;
            case GizmoTransform.RotateX:
                rotation = Quaternion.Euler(horizontal, 0, 0);
                break;
            case GizmoTransform.RotateY:
                rotation = Quaternion.Euler(0, horizontal, 0);
                break;
            case GizmoTransform.RotateZ:
                rotation = Quaternion.Euler(0, 0, horizontal);
                break;
            default:break;
        }

        if(movement.magnitude > 0)
            MakerManager.instance.MoveSelection(movement);

        if(rotation !=  Quaternion.identity)
            MakerManager.instance.RotateSelection(rotation);

        if (scaling != Vector3.zero)
            MakerManager.instance.ScaleSelection(scaling);
    }

    public bool GetGlobalOverride()
    {
        return globalOverride;
    }

    public void SetGlobalOverride(bool globalOverride)
    {
        this.globalOverride = globalOverride;

        if (globalOverride)
            transform.rotation = Quaternion.identity;
        else if (MakerManager.instance.GetSelectionCount() == 1 )
            transform.rotation = MakerManager.instance.GetSelection()[0].transform.rotation;
    }

    public void ToggleGlobalOverride()
    {
        SetGlobalOverride(!globalOverride);
    }
}
