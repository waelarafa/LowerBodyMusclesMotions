using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Meta.XR; // from Meta All-in-One SDK (needed for OVRPlugin)
using System.Collections;

public class QuestPassthroughChecker : MonoBehaviour
{
    [Header("Scene Names")]
    public string VRSceneName = "VRScene";
    public string MRSceneName = "MRScene";

    [Header("UI Elements")]
    public Button vrButton;
    public Button mrButton;
    public TMP_Text statusText;

    private bool isPassthroughSupported = false;

    private void Start()
    {
        // Disable MR button until check completes
        if (mrButton != null) mrButton.interactable = false;

        // Start checking for passthrough support
        StartCoroutine(CheckPassthroughSupport());
    }

    private IEnumerator CheckPassthroughSupport()
    {
        // Give the system a brief moment to initialize
        yield return new WaitForSeconds(0.5f);

#if UNITY_EDITOR
        // Simulate passthrough support in the Unity Editor
        isPassthroughSupported = true;
#else
        // Use Meta SDK (OVRPlugin) to check device capability
        isPassthroughSupported = OVRPlugin.IsInsightPassthroughSupported();
#endif

        Debug.Log($"[QuestPassthroughChecker] Passthrough supported: {isPassthroughSupported}");

        if (statusText != null)
            statusText.text = "Passthrough supported: " + isPassthroughSupported;

        // Enable MR button if supported
        if (mrButton != null)
            mrButton.interactable = isPassthroughSupported;

        // Hook up buttons
        if (vrButton != null)
            vrButton.onClick.AddListener(() => LoadScene(VRSceneName));

        if (mrButton != null && isPassthroughSupported)
            mrButton.onClick.AddListener(() => LoadScene(MRSceneName));
    }

    private void LoadScene(string sceneName)
    {
        Debug.Log($"[QuestPassthroughChecker] Loading scene: {sceneName}");
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
