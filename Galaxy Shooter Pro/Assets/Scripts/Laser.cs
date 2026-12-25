
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8.0f;

    private void Update()
    {
        transform.Translate(
            Vector3.up * _speed * Time.deltaTime
        );

        if (PlayAreaBounds.TryGetBounds(out Rect bounds))
        {
            float despawnY = bounds.yMax +
                PlayAreaBounds.OffscreenMargin;

            if (transform.position.y > despawnY)
            {
                Destroy(gameObject);
            }
        }
    }
}

