using System;
using GondrLib.Events;
using Unity.Cinemachine;
using UnityEngine;

namespace Works.CJW.Code.Combat
{
    public class BossBound : MonoBehaviour
    {
        [SerializeField] private CinemachineConfiner2D _confiner;
        [SerializeField] private Collider2D bossBound;
        [SerializeField] private Collider2D normalBound;

        private void Awake()
        {
            Bus<MapRotateEvent>.onEvent += HandleRotateEvent;
        }

        private void OnDestroy()
        {
            Bus<MapRotateEvent>.onEvent -= HandleRotateEvent;
        }

        private void HandleRotateEvent(MapRotateEvent evt)
        {
            if (evt.isBossStage)
                _confiner.BoundingShape2D = bossBound;
            else
                _confiner.BoundingShape2D = normalBound;
        }
    }
}