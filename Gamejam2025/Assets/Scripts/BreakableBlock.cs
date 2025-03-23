using UnityEngine;
using UnityEngine.Events;

public class BreakableBlock : MonoBehaviour
{
    [SerializeField] private UnityEvent _hit;

    public void destroy()
    {
        _hit?.Invoke();
    }
}
