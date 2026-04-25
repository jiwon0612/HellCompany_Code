using System;
using GondrLib.Events;
using UnityEngine;
using UnityEngine.UI;
using Works.CJW.Code.Boss;

namespace Works.CJW.Code.UI
{
    public class BossHealthUI : MonoBehaviour
    {
        [SerializeField] private Image healthUI;
        [SerializeField] private Image healthBar;
        [SerializeField] private BossEnemy bossEnemy;

        private void Awake()
        {
            Bus<MapRotateEvent>.onEvent += HandleRotateMap;
        }

        private void OnDestroy()
        {
            Bus<MapRotateEvent>.onEvent -= HandleRotateMap;
        }

        private void HandleRotateMap(MapRotateEvent evt)
        {
            healthUI.gameObject.SetActive(evt.isBossStage);
        }

        private void Update()
        {
            healthBar.fillAmount = (float)bossEnemy.hp / (float)bossEnemy.maxHp;
        }
    }
}