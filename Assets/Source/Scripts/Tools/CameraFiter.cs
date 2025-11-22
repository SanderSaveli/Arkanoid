using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class CameraFiter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetSprite;

        [SerializeField] private Camera cam;

        private void Awake()
        {
            FitCameraToSprite();
        }

        public void FitCameraToSprite()
        {
            Bounds b = targetSprite.bounds;
            float spriteWidth = b.size.x;
            float spriteHeight = b.size.y;

            float screenRatio = (float)Screen.width / Screen.height;
            float spriteRatio = spriteWidth / spriteHeight;

            float orthoSize;

            if (screenRatio >= spriteRatio)
            {
                orthoSize = spriteHeight / 2f;
            }
            else
            {
                orthoSize = spriteWidth / (2f * screenRatio);
            }

            cam.orthographic = true;
            cam.orthographicSize = orthoSize;

            float camTop = cam.transform.position.y + cam.orthographicSize;

            float targetTop = b.max.y;
            float dy = targetTop - camTop;

            cam.transform.position += new Vector3(0, dy, 0);

            cam.transform.position = new Vector3(
                b.center.x,
                cam.transform.position.y,
                cam.transform.position.z
            );
        }
    }
}
