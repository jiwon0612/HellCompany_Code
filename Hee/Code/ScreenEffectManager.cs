using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Works.Hee.Code
{
    public class ScreenEffectManager : MonoBehaviour
    {
        public static ScreenEffectManager instance;
        private void Awake()
        {
            if (instance == null) instance = this;
        }

        public void CameraShake(CinemachineImpulseSource source, float force)
        {
            source.GenerateImpulseWithForce(force);
        }
    }
}