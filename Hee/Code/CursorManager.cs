using System;
using UnityEngine;

namespace Works.Hee.Code
{
    public class CursorManager : MonoBehaviour
    {
        [SerializeField] private Texture2D cursorTexture;
        private void Awake()
        {
            Cursor.SetCursor(cursorTexture,Vector2.zero,CursorMode.Auto); 
            SoundManager.Instance.Play("BGM");
        }
    }
}