using UnityEngine;
using DG.Tweening;

public class FloorBox : MonoBehaviour
{
    public void Shake(float duration, float strength = 0.3f, int vibrato = 20, System.Action onComplete = null)
    {
        Debug.Log(1);
        transform.DOShakePosition(duration, strength: strength, vibrato: vibrato)
                 .OnComplete(() => onComplete?.Invoke());
    }

    public void Fall(float depth, float duration, System.Action onComplete = null)
    {
        Debug.Log(2);

        transform.DOLocalMoveY(transform.position.y - depth, duration)
                 .SetEase(Ease.InQuad)
                 .OnComplete(() =>
                 {
                     gameObject.SetActive(false);
                     onComplete?.Invoke();
                 });
    }
}
