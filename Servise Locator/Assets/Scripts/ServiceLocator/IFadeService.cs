using DG.Tweening;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public interface IFadeService
{
    void FadeIn(UnityEngine.UI.Image image, float duration);
    void FadeOut(UnityEngine.UI.Image image, float duration);
}