using System;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class WarningAreaCircle : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer renderer;
        [SerializeField] private Transform subRenderer;

        private Action OnEndCallBack;

        private float _size;

        private float _time;
        private float _timer;

        private bool _isInit;

        public void DrawCircle(Vector2 center, float radius, float time, Action endCallBack = null)
        {
            _isInit = true;
            
            OnEndCallBack =  endCallBack;
            
            transform.position = center;
            transform.localScale = new Vector3(radius, radius, 1);
            
            subRenderer.localScale = new Vector3(0.5f, 0.5f, 1);
            _time =  time;
            _timer = 0;
            _size = radius;
        }

        private void Update()
        {
            if (!_isInit) return;

            _timer += Time.deltaTime / _time;
            
            float lerpValue = Mathf.Lerp(0.5f, 1, _timer);
            subRenderer.localScale = new Vector3(lerpValue, lerpValue, 1);

            if (_timer >= 1)
                DestroyCircle();
        }

        private void DestroyCircle()
        {
            OnEndCallBack?.Invoke();
            Destroy(gameObject);
        }
    }
}