using System.Collections;
using UnityEngine;

public class MouseTriggerCoroutine : MonoBehaviour
{
    [SerializeField] private float _tickDelay = 0.5f;

    private Coroutine _currentCoroutine;
    private int _currentValue = 0;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
                _currentCoroutine = null;
            }
            else
            {
                _currentCoroutine = StartCoroutine(Counter(_tickDelay));
            }
        }
    }

    private IEnumerator Counter(float delay)
    {
        var wait = new WaitForSeconds(delay);

        while (true)
        {
            Debug.Log(++_currentValue);
            yield return wait;
        }
    }
}