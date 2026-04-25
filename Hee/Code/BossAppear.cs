using System;
using DG.Tweening;
using GondrLib.Events;
using UnityEngine;

namespace Works.Hee.Code
{
    public class BossAppear : MonoBehaviour
    {
        [SerializeField] private GameObject boss;
        [SerializeField] private SpriteRenderer bossVisual;
        [SerializeField] private Transform bossPos;
        private void Start()
        {
            SoundManager.Instance.Play("APPEAR");
            bossVisual.DOFade(1, 1);
            boss.transform.DOMove(bossPos.position, 2f).SetEase(Ease.InSine).OnComplete((() =>
            {
                MapRotateEvent mapRotateEvent = new MapRotateEvent(true);
                Bus<MapRotateEvent>.Raise(mapRotateEvent);
            }));
        }
    }
}