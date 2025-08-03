using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class MakerSaveManager : MonoBehaviour
{
    public static MakerSaveManager instance;

    [SerializeField] private TMP_InputField saveNameInputField;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        CheckDirectory();
    }

    public string CompileModelData()
    {
        string data = "";

        List<MakerCube> cubes = MakerManager.instance.GetAllCubes();

        int i = 0;

        foreach (MakerCube cube in cubes)
        {
            data += "c|" + i.ToString() + "|" +
                cube.transform.position.x + "," + cube.transform.position.y + "," + cube.transform.position.z + "|" +
                cube.transform.eulerAngles.x + "," + cube.transform.eulerAngles.y + "," + cube.transform.eulerAngles.z + "|" +
                cube.GetScale().x + "," + cube.GetScale().y + "," + cube.GetScale().z + "|" +
                ColorUtility.ToHtmlStringRGBA(cube.GetVertexColor()) + "|"+//cube.GetVertexColor().r + "," + cube.GetVertexColor().g + "," + cube.GetVertexColor().b + "|" +
                cube.GetTexture() + "|";
            i++;
            if (cube.transform.parent == null)
            {
                data += "-1\n";
                continue;
            }

            MakerCube parent = cube.transform.parent.GetComponent<MakerCube>();

            if (parent != null)
                data += cubes.IndexOf(parent) + "\n";
        }

        return data;
    }

    public bool LoadData(List<string> data)
    {
        List<MakerCube> cubes = new List<MakerCube> ();

        foreach(string s in data)
        {
            if (s[0] == 'c')
                cubes.Add(MakerManager.instance.AddCube(s));
        }

        int i = 0;
        
        foreach (string s in data)
        {
            MakerCube cube = cubes[i];

            int parentIndex = int.Parse(s.Split('|')[7]);

            if(parentIndex >= 0)
                cube.transform.parent = cubes[parentIndex].transform;
            i++;
        }

        return false;
    }

    public void  SaveModelWithInputName()
    {
        SaveModel(saveNameInputField.text);
    }

    public void  LoadModelWithInputName()
    {
        LoadModel(saveNameInputField.text);
        MakerManager.instance.RemoveAll();
    }

    public void SaveModel(string name)
    {
        string data = CompileModelData();

        File.WriteAllText(Application.persistentDataPath + "/models/"+name+".txt", data);
    }

    public void LoadModel(string name)
    {
        string filepath = Application.persistentDataPath + "/models/" + name + ".txt";
        if (File.Exists(filepath))
        {
            List<string> data = new List<string>(File.ReadAllLines(filepath));
            LoadData(data);
            return;
        }
        
    }

    public void CheckDirectory()
    {
        if (!Directory.Exists(Application.persistentDataPath + "/models"))
            Directory.CreateDirectory(Application.persistentDataPath + "/models");
    }
}
