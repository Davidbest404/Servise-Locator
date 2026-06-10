using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FadeService : IFadeService
{
    public void FadeIn(UnityEngine.UI.Image image, float duration)
    {
        if (image == null) return;

        Color color = image.color;
        color.a = 0;
        image.color = color;
        image.gameObject.SetActive(true);
        image.DOFade(1, duration).SetEase(Ease.OutQuad);
    }

    public void FadeOut(UnityEngine.UI.Image image, float duration)
    {
        if (image == null) return;

        image.DOFade(0, duration)
            .SetEase(Ease.InQuad)
            .OnComplete(() => image.gameObject.SetActive(false));
    }
}