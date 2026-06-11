using UnityEngine;
using UnityEngine.SceneManagement;

public class TestSceneLoad : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadScene("Level_01_Tutorial");
    }
}