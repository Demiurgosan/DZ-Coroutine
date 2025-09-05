using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _tickDelay = 0.5f;

    private Coroutine _currentCoroutine;
    private int _currentValue = 0;
    private int _leftMouseIndex = 0;

    public event Action<int> ValueChanged;

    private void Update()
    {
        if (Input.GetMouseButtonDown(_leftMouseIndex))
        {
            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
                _currentCoroutine = null;
            }
            else
            {
                _currentCoroutine = StartCoroutine(ChangeValue(_tickDelay));
            }
        }
    }

    private IEnumerator ChangeValue(float delay)
    {
        var wait = new WaitForSeconds(delay);

        while (enabled)
        {
            ValueChanged?.Invoke(++_currentValue);
            yield return wait;
        }
    }
}