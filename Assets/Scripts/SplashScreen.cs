using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SplashScreen : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string LoadSceneName = "QRScanner";

    [Header("Buttons")]
    public GameObject ScanButton;

    [Header("UI Elements - Logo & Branding")]
    [SerializeField] private Image logoImage;
    [SerializeField] private TextMeshProUGUI universityNameText;
    [SerializeField] private TextMeshProUGUI appTitleText;
    [SerializeField] private TextMeshProUGUI appSubtitleText;

    [Header("UI Elements - Animated")]
    [SerializeField] private RectTransform logoRect;
    [SerializeField] private CanvasGroup mainCanvasGroup;

    [Header("Colors")]
    [SerializeField] private Color bgColor = new Color(0.039f, 0f, 0.125f, 1f);         // #0A0020
    [SerializeField] private Color universityNameColor = new Color(0.965f, 0.620f, 0f, 1f); // #F59E0B gold
    [SerializeField] private Color titleColor = Color.white;
    [SerializeField] private Color subtitleColor = new Color(0.655f, 0.545f, 0.984f, 1f); // #A78BFA purple

    private Camera mainCam;

    void Awake()
    {
        mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = bgColor;
        }
    }

    void Start()
    {
        // Apply NavMate branding text
        if (universityNameText != null)
            universityNameText.text = "LAHORE COLLEGE FOR WOMEN UNIVERSITY";

        if (appTitleText != null)
        {
            appTitleText.text = "NavMate";
            appTitleText.color = titleColor;
        }

        if (appSubtitleText != null)
        {
            appSubtitleText.text = "AR CAMPUS NAVIGATOR";
            appSubtitleText.color = subtitleColor;
        }

        if (universityNameText != null)
            universityNameText.color = universityNameColor;

        // Hide scan button initially
        if (ScanButton != null)
            ScanButton.SetActive(false);

        // Start fade-in then show button
        if (mainCanvasGroup != null)
            StartCoroutine(FadeInAndShowButton());
        else
            Invoke("ShowScanButton", 2f);

        // Optional: logo pulse animation
        if (logoRect != null)
            StartCoroutine(PulseLogo());
    }

    // Fade in the whole screen smoothly
    private IEnumerator FadeInAndShowButton()
    {
        mainCanvasGroup.alpha = 0f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 1.2f;
            mainCanvasGroup.alpha = Mathf.Clamp01(t);
            yield return null;
        }
        mainCanvasGroup.alpha = 1f;

        // Wait then show the Get Started / Scan button
        yield return new WaitForSeconds(1.5f);
        ShowScanButton();
    }

    // Show the Get Started button with a pop animation
    private void ShowScanButton()
    {
        if (ScanButton != null)
        {
            ScanButton.SetActive(true);
            StartCoroutine(PopInButton(ScanButton.GetComponent<RectTransform>()));
        }
    }

    // Scale pop-in animation for the button
    private IEnumerator PopInButton(RectTransform btn)
    {
        if (btn == null) yield break;
        btn.localScale = Vector3.zero;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 4f;
            float scale = Mathf.SmoothStep(0f, 1f, t);
            btn.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }
        btn.localScale = Vector3.one;
    }

    // Gentle logo pulse
    private IEnumerator PulseLogo()
    {
        while (true)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * 1.5f;
                float s = 1f + 0.05f * Mathf.Sin(t * Mathf.PI);
                logoRect.localScale = new Vector3(s, s, s);
                yield return null;
            }
        }
    }

    // Called by the Get Started button's OnClick()
    public void OnLoadScene()
    {
        StartCoroutine(FadeOutAndLoad());
    }

    // Fade out before loading next scene
    private IEnumerator FadeOutAndLoad()
    {
        if (mainCanvasGroup != null)
        {
            float t = 1f;
            while (t > 0f)
            {
                t -= Time.deltaTime * 2f;
                mainCanvasGroup.alpha = Mathf.Clamp01(t);
                yield return null;
            }
        }
        SceneManager.LoadScene(LoadSceneName);
    }
}
