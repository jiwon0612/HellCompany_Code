using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class WarningAreaBox : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer renderer;
        [SerializeField] private Transform subRenderer;

        private Action OnEndCallback;

        private float _width;
        
        private float _time;
        private float _timer;

        private bool _isInit;
        
        public void DrawArea(Vector2 startPos, Vector2 endPos, float width, float time, Action onEndCallback = null)
        {
            //Debug.Log($"startPos: {startPos}, endPos: {endPos}");
            _isInit = true;
            
            OnEndCallback = onEndCallback;
            
            transform.position = startPos;
            transform.localScale = new Vector3(Vector2.Distance(startPos,endPos), width, 1);
            Vector2 dir = endPos - startPos;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            
            subRenderer.localScale = new Vector3(0.5f,1);
            
            _time = time;
            _timer = 0;
            _width = width;
        }

        private void Update()
        {
            if (!_isInit) return;
            
            _timer += Time.deltaTime / _time; 

            subRenderer.localScale = new Vector3(Mathf.Lerp(0.5f, 1, _timer), _width, 1);
            if (_timer >= 1)
            {
                DestroyArea();
            }
        }

        private void DestroyArea()
        {
            OnEndCallback?.Invoke();
            Destroy(gameObject);
        }
    }
}