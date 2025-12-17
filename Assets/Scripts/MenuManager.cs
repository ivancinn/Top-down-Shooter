using UnityEngine;
using UnityEngine.SceneManagement;


//El menu para poner play y el gameover
public class MenuManager : MonoBehaviour
{
   public void ChangeScene(string name)
    {
        SceneManager.LoadScene(name);
    }
    
}
