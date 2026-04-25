using UnityEngine;
using Works.CJW.Code.Input;
using EPOOutline;
using UnityEngine.Serialization;
using DG.Tweening;
using UnityEngine.InputSystem;

namespace Works.Hee.Code
{
    public class LanternController : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO playerInputSO;
        [SerializeField] private Transform lanternTrm;
        [SerializeField] private LayerMask whatIsEnemy;
        [SerializeField, ColorUsage(true,true)] private Color defaultColor;
        [SerializeField, ColorUsage(true,true)] private Color detectColor;
        [SerializeField, ColorUsage(true,true)] private Color detectDisabledColor;
        void Update()
        {
            lanternTrm.position = playerInputSO.GetMousePosition();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            BaseEnemy detectedEnemy;
            
            if (other == null) return;
            
            
            if ((whatIsEnemy.value & (1 << other.gameObject.layer)) == 0)
                return;
            if (other.TryGetComponent(out BaseEnemy ghostEnemy))
            {
                detectedEnemy = ghostEnemy;
                ghostEnemy.OnDetect();
                
                if (other.TryGetComponent<Outlinable>(out var outline))
                {
                    outline.enabled = true;
                    outline.OutlineParameters.DOColor(detectedEnemy.isDisabled ? detectDisabledColor : detectColor , 0.1f);
                    outline.OutlineParameters.DOFade(1, 0.1f);
                    outline.OutlineParameters.DODilateShift(1, 0.1f);


                }
            }
            
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if ((whatIsEnemy.value & (1 << other.gameObject.layer)) == 0)
                return;
            
            if (other == null) return;
            if (other.TryGetComponent<Outlinable>(out var outline))
            {
                outline.OutlineParameters.DOFade(0, 0.1f);
                outline.OutlineParameters.DODilateShift(0, 0.1f);
                outline.OutlineParameters.DOColor(defaultColor, 0.1f).OnComplete(() =>
                {
                    outline.enabled = false;
                });
            }
               
          
            
        }
    }
}