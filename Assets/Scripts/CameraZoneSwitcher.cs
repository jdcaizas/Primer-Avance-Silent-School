using UnityEngine;
using Cinemachine;

public class CameraZoneSwitcher : MonoBehaviour
{
    public CinemachineConfiner2D confiner;
    public Collider2D newBounds;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            confiner.m_BoundingShape2D = newBounds;
            confiner.InvalidateCache();
        }
    }
}