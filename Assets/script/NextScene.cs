using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextSceneLoader : MonoBehaviour
{
    [Header("Scene")]
    public string nextSceneName = "Level2";

    [Header("Click Method")]
    public bool clickAnywhere = true;   
    public bool useButton = false;        

    void Start()
    {
        // Auto-detect Button component
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(LoadNextScene);
            useButton = true;
        }
    }

    void Update()
    {
        if (clickAnywhere && Input.GetMouseButtonDown(0))
        {
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("NextSceneLoader: nextSceneName is empty! Set it in Inspector.");
        }
    }
}