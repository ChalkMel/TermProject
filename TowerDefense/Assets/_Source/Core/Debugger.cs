using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
  public class Debugger : MonoBehaviour
  {
    [SerializeField] private GameObject test;
    
    private void Update()
    {
      if (Keyboard.current != null && Keyboard.current.dKey.wasPressedThisFrame)
        test.SetActive(!test.activeSelf);
    }
  }
}