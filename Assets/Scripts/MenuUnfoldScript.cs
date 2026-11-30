using System.Collections;
using UnityEngine;

public class MenuUnfoldScript : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private float duration = 0.25f;

    private Coroutine activeAnimation;

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (panelRect == null)
            panelRect = GetComponent<RectTransform>();
    }

    public void OpenPanel()
    {
        if (panelRect == null || canvasGroup == null) return;

        gameObject.SetActive(true);

        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        activeAnimation = StartCoroutine(AnimateVerticalOpening());
    }

    public void ClosePanel()
    {
        if (!gameObject.activeInHierarchy) return;

        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (panelRect != null)
            panelRect.localScale = new Vector3(1f, 0f, 1f);

        gameObject.SetActive(false);
    }

    private IEnumerator AnimateVerticalOpening()
    {
        float time = 0f;

        Vector3 startScale = new Vector3(1f, 0f, 1f);
        Vector3 endScale = Vector3.one;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        panelRect.localScale = startScale;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float rawT = Mathf.Clamp01(time / duration);

            // Curva suave (Ease Out cúbico)
            float easedT = 1f - Mathf.Pow(1f - rawT, 3f);

            canvasGroup.alpha = Mathf.Lerp(0f, 1f, easedT);
            panelRect.localScale = Vector3.LerpUnclamped(startScale, endScale, easedT);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        panelRect.localScale = endScale;
        activeAnimation = null;
    }
}
