using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

namespace Works.Hee.Code
{
    public class CurrencyUIManager : MonoBehaviour
    {
        [SerializeField] private Sprite fullHealth;
        [SerializeField] private Sprite emptyHealth;
        [SerializeField] private List<Image> healths;
        [SerializeField] private TMP_Text soulText;
        
        public static CurrencyUIManager instance;

        private int _prevHealth = -1;
        public int _currentSoul = 5;

        private void Awake()
        {
            if (instance == null) instance = this;
            
            soulText.SetText("* " + _currentSoul.ToString());
            _prevHealth = healths.Count;
            RefreshHealth(_prevHealth);
        }

        public void AddSoul(int amount)
        {
            _currentSoul += amount;
            soulText.SetText("* " + _currentSoul.ToString());
        }
        public void RemoveSoul(int amount)
        {
            _currentSoul -= amount;
            if (_currentSoul < 0) _currentSoul = 0;
            soulText.SetText("* " + _currentSoul.ToString());
        }
        public void RefreshHealth(int health)
        {
            Debug.Log("RefreshUI " + health);

            for (int i = 0; i < healths.Count; i++)
            {
                if (healths[i] == null) continue;

                bool wasFull = i < _prevHealth;
                bool isNowEmpty = i >= health;

                if (wasFull && isNowEmpty)
                {
                    RectTransform rt = healths[i].rectTransform;
                    rt.DOKill();
                    rt.DOPunchAnchorPos(
                        Vector2.down * 15f,
                        0.25f,
                        10,
                        0.8f
                    );
                }

                healths[i].sprite = emptyHealth;
            }

            for (int i = 0; i < Mathf.Min(health, healths.Count); i++)
            {
                if (healths[i] == null) continue;
                healths[i].sprite = fullHealth;
            }

            _prevHealth = health;
        }
    }
}