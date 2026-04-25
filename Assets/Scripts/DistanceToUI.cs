using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DistanceToUI : MonoBehaviour
{
    public TMP_Text distanceTo;

    void Update()
    {
        if (GameManager.Instance.player != null && GameManager.Instance.Dimond != null)
        {
            float distance = Vector3.Distance(GameManager.Instance.Dimond.gameObject.transform.position, GameManager.Instance.player.transform.position);
            distanceTo.text = $"Distance: {distance:F2}";
        }
    }
}
