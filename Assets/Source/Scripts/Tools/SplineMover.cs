using UnityEngine;
using UnityEngine.Splines;

namespace MiniIT.ARKANOID
{
    public class SplineMover : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private SplineContainer spline;

        [Header("Params")]
        [Range(0f, 1f)]
        [SerializeField] private float startPosition = 0;
        [SerializeField] private float speed = 2f;
        [SerializeField] private bool loop = true;

        private float distance;
        private float splineLength;

        private void Start()
        {
            splineLength = spline.CalculateLength();
            distance = splineLength * startPosition;
        }

        private void Update()
        {
            if (spline == null || spline.Splines.Count == 0)
                return;

            distance += speed * Time.deltaTime;

            if (loop)
            {
                distance %= splineLength;
            }
            else
            {
                distance = Mathf.Clamp(distance, 0, splineLength);
            }
            float t = distance / splineLength;

            Vector3 pos = spline.EvaluatePosition(t);

            transform.position = pos;
        }
    }
}
