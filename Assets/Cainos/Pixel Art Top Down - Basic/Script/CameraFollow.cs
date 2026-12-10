using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    public class CameraFollow : MonoBehaviour
    {
        public GameObject cameraObject;
        public Transform target;
        public float lerpSpeed = 1.0f;

        private Vector3 offset;
        private Vector3 targetPos;
        private CameraEffects cameraEffects;

        private void Start()
        {
	    //cameraObject.transform.position = target.position;

            if (target == null) return;

            offset = transform.position - target.position;
            if (cameraObject != null)
                cameraObject.transform.position = target.position;
            
            // Получаем ссылку на CameraEffects
            cameraEffects = GetComponent<CameraEffects>();
            if (cameraEffects == null)
            {
                cameraEffects = Camera.main.GetComponent<CameraEffects>();
            }
        }

        private void Update()
        {
            if (target == null) return;

            targetPos = target.position + offset;
            
            // Добавляем смещение от тряски камеры
            Vector3 shakeOffset = Vector3.zero;
            if (cameraEffects != null)
            {
                shakeOffset = cameraEffects.GetShakeOffset();
            }
            
            transform.position = Vector3.Lerp(transform.position, targetPos + shakeOffset, lerpSpeed * Time.deltaTime);
        }
        
    }
}