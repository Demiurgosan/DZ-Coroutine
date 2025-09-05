using UnityEngine;

public class ValueDispayer : MonoBehaviour
{
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.ValueChanged += ShowInConsole;
    }

    private void OnDisable()
    {
        _counter.ValueChanged -= ShowInConsole;
    }

    private void ShowInConsole(int value)
    {
        Debug.Log(value);
    }
}
