using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneObj : MonoBehaviour
{
    public Material occlusionMaterial; // 在 Inspector 指定用的材質
    public OVRSceneManager sceneManager;
    void Start()
    {
        sceneManager.SceneModelLoadedSuccessfully += OnSceneLoaded;
    }

    void OnSceneLoaded()
    {
        foreach (var meshFilter in FindObjectsOfType<OVRSceneVolumeMeshFilter>())
        {
            GameObject meshObj = meshFilter.gameObject;
            var renderer = meshObj.GetComponent<MeshRenderer>();
            if (renderer != null && occlusionMaterial != null)
            {
                renderer.material = occlusionMaterial;
            }
        }
    }

}
