using UnityEngine;

public class UIMenu: MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject le2; 
    [SerializeField] GameObject le1; 
    [SerializeField] GameObject ce; 
    [SerializeField] GameObject re1; 
    [SerializeField] GameObject re2; 


/* 
pos1 -380 -180
    +190  +35
pos2 -190 -145
    +190  +45
pos3 0 -100
    +190  -45
pos4 190 -145
    +190  -35
pos5 380 -180





    public Vector3 startPos = Vector3.zero;
    public Vector3 endPos = new Vector3(0, 2, 0);
    public float duration = 1f;

    private Coroutine _coroutine;

    // Uses the values set in the Inspector
    public void Play() => Play(startPos, endPos, duration);

    // Animate from current position to a target position
    public void MoveTo(Vector3 target, float time) => Play(transform.position, target, time);

    // Full control from code
    public void Play(Vector3 from, Vector3 to, float time)
    {
        Stop();

        if (time <= 0f)
        {
            transform.position = to;
            return;
        }

        _coroutine = StartCoroutine(Move(from, to, time));
    }

    public void Stop()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator Move(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            transform.position = Vector3.Lerp(from, to, t);

            yield return null;
        }

        // Make sure it ends exactly on the target position
        transform.position = to;
    }

*/
}
