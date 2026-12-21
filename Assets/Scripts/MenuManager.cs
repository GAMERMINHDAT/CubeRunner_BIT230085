using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("Bat dau Level1");
        SceneManager.LoadScene("Level1");
    }
}
