using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 2f, 0);

    private void LateUpdate()
    {
        if (target == null) return;

        // Follow enemy
        transform.position = target.position + offset;

        // Face camera
        transform.LookAt(Camera.main.transform);
    }

    public void SetHealth(float normalizedValue)
    {
        slider.value = normalizedValue;
    }
}
