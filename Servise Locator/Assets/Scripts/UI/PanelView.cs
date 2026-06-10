using UnityEngine;
using UnityEngine.UI;
using System;

public class PanelView : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private UnityEngine.UI.Image panelImage; // полное имя

    public UnityEngine.UI.Image PanelImage => panelImage;

    private void Awake()
    {
        if (closeButton == null)
            closeButton = GetComponentInChildren<Button>();

        if (panelImage == null)
            panelImage = GetComponent<UnityEngine.UI.Image>();
    }

    public void SubscribeCloseButton(Action action)
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(() => action?.Invoke());
    }

    public void UnsubscribeCloseButton(Action action)
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(() => action?.Invoke());
    }
}