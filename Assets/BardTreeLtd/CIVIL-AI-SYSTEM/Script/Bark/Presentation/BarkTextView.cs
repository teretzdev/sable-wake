using System.Collections;
using TMPro;
using UnityEngine;

namespace BardTreeLtd.CivilAiSystem.Bark
{
    public sealed class BarkTextView : MonoBehaviour
    {
        const float MinimumWidth = 0.01f;

        [SerializeField] TMP_Text text;
        [SerializeField] Renderer background;

        float maxWidth = 4f;
        Vector2 backgroundPadding;
        float fadeDuration;
        Coroutine fadeRoutine;
        Coroutine hideRoutine;

        public void Configure(TMP_Text textComponent, Renderer backgroundRenderer)
        {
            text = textComponent;
            background = backgroundRenderer;
        }

        public void ApplySettings(BarkModuleSettings settings)
        {
            if (settings == null)
                return;

            maxWidth = Mathf.Max(MinimumWidth, settings.textMaxWidth);
            backgroundPadding = settings.backgroundPadding;
            fadeDuration = settings.fadeDuration;

            if (text != null)
            {
                text.fontSize = settings.textFontSize;
                text.color = settings.textColor;
                text.textWrappingMode = TextWrappingModes.Normal;
                text.overflowMode = TextOverflowModes.Overflow;
            }

            if (background != null)
            {
                background.enabled = settings.showBackground;
                if (background.sharedMaterial != null)
                    background.sharedMaterial.color = settings.backgroundColor;
            }
        }

        public void Show(string value, float duration)
        {
            if (text == null)
                return;

            StopRoutines();

            text.text = value ?? string.Empty;
            FitToText();

            gameObject.SetActive(true);

            if (fadeDuration > 0f)
                fadeRoutine = StartCoroutine(FadeTo(1f, true));
            else
                SetAlpha(1f, 1f);

            if (duration > 0f)
                hideRoutine = StartCoroutine(HideAfter(duration));
        }

        public void Hide()
        {
            if (!gameObject.activeSelf)
                return;

            StopRoutines();

            if (fadeDuration <= 0f || !isActiveAndEnabled)
            {
                gameObject.SetActive(false);
                return;
            }

            fadeRoutine = StartCoroutine(FadeTo(0f, false));
        }

        public bool IsShowing => gameObject.activeSelf;

        public string CurrentText => text != null ? text.text : null;

        void StopRoutines()
        {
            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
                fadeRoutine = null;
            }

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
                hideRoutine = null;
            }
        }

        IEnumerator HideAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            hideRoutine = null;
            Hide();
        }

        void FitToText()
        {
            if (text == null)
                return;

            var height = Mathf.Max(0f, text.GetPreferredValues(text.text, maxWidth, 0f).y);

            var rectTransform = text.rectTransform;
            rectTransform.sizeDelta = new Vector2(maxWidth, height);
            rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, height * 0.5f, rectTransform.localPosition.z);

            if (background == null)
                return;

            var backgroundTransform = background.transform;
            backgroundTransform.localScale = new Vector3(
                maxWidth + backgroundPadding.x * 2f,
                height + backgroundPadding.y * 2f,
                1f);
            backgroundTransform.localPosition = new Vector3(backgroundTransform.localPosition.x, height * 0.5f, backgroundTransform.localPosition.z);
        }

        IEnumerator FadeTo(float target, bool activeWhenDone)
        {
            var duration = Mathf.Max(fadeDuration, 0.01f);
            var elapsed = 0f;
            var startTextAlpha = text != null ? text.color.a : 1f;
            var startBackgroundAlpha = background != null && background.sharedMaterial != null ? background.sharedMaterial.color.a : 1f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = elapsed / duration;
                SetAlpha(Mathf.Lerp(startTextAlpha, target, t), Mathf.Lerp(startBackgroundAlpha, target, t));
                yield return null;
            }

            SetAlpha(target, target);
            fadeRoutine = null;
            gameObject.SetActive(activeWhenDone);
        }

        void SetAlpha(float textAlpha, float backgroundAlpha)
        {
            if (text != null)
            {
                var color = text.color;
                color.a = textAlpha;
                text.color = color;
            }

            if (background != null && background.sharedMaterial != null)
            {
                var color = background.sharedMaterial.color;
                color.a = backgroundAlpha;
                background.sharedMaterial.color = color;
            }
        }

        void LateUpdate()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
                return;

            transform.forward = transform.position - mainCamera.transform.position;
        }
    }
}
