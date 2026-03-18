using UnityEngine;
using UnityEngine.InputSystem;

public class Exit : MonoBehaviour
{
    public void OnExit()
    {
        Debug.Log("Quitting");
        Application.Quit();
    }
}
