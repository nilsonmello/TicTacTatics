using UnityEngine;

public class PostProcessingVolume : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
