using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField] private GameObject textureSelection;
    [SerializeField] private GameObject showTextureSelectionBtn;
    [SerializeField] private GameObject hideTextureSelectionBtn;

    [SerializeField] private UIMinimenu blockCreationMinimenu;
    [SerializeField] private UIMinimenu saveMinimenu;

    private void Awake()
    {
        instance = this;
    }

    public void ClearAllMinimenus()
    {
        ShowTextureSelection(false);
        ShowBlockCreationMinimenu(false);
        ShowSaveMinimenu(false);
    }

    public void ShowTextureSelection(bool show)
    {
        bool s = show;
        if (textureSelection.gameObject.activeSelf && show)
            s = false;
        textureSelection.SetActive(s);
        //showTextureSelectionBtn.SetActive(!show);
        //hideTextureSelectionBtn.SetActive(show);
    }

    public void ShowBlockCreationMinimenu(bool show)
    {
        bool s = show;

        if (blockCreationMinimenu.gameObject.activeSelf && show)
            s = false;

        blockCreationMinimenu.gameObject.SetActive(s);
    }

    public void ShowSaveMinimenu(bool show)
    {
        saveMinimenu.gameObject.SetActive(show);
    }
}
