using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using XRDiscovery.Vocabulary;
using UnityEngine.Scripting.APIUpdating;

// Presents catalog items and accepts one selection per question. Startup belongs to VocabularyApp.
[MovedFrom(true, sourceNamespace: "", sourceAssembly: "XRDiscovery.Game", sourceClassName: "RandomObjectSpawner")]
public class VocabularyObjectPresenter : MonoBehaviour
{
    [Header("VR References")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform rightHandAnchor;
    [Header("Spawn Settings")]
    [SerializeField] private float spawnDistance = 1f;
    [SerializeField] private float objectSpacing = 0.5f;
    [SerializeField] private float heightBelowEyes = 0.25f;
    [Header("Study Display")]
    [SerializeField] private float studyDistance = 1.5f;
    [SerializeField] private float studyHeightBelowEyes = 0.13f;
    [Header("Legacy Scoreboard")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text targetText;

    private readonly List<GameObject> activeObjects = new();
    private readonly List<string> activeIds = new();
    private Transform presentationRoot;
    private bool acceptingHits;
    private float acceptAfter;
    private bool positioned;
    private bool presentationIsTest;
    private Vector3 displayPosition;
    private Quaternion displayRotation;
    private Vector3 placementOrigin;
    private Vector3 placementForward;
    public event Action<string> BoxSelected;
    public Transform PlayerCamera => playerCamera;
    public Transform RightHandAnchor => rightHandAnchor;
    public IReadOnlyList<GameObject> ActiveObjects => activeObjects;

    private readonly VocabularyPrefabProvider prefabs = new();

    public void Initialize(Transform cameraOverride = null, Transform rightHandOverride = null)
    {
        if (cameraOverride != null) playerCamera = cameraOverride;
        if (rightHandOverride != null) rightHandAnchor = rightHandOverride;
        if (playerCamera == null && Camera.main != null) playerCamera = Camera.main.transform;
        if (playerCamera == null)
        {
            throw new InvalidOperationException("Vocabulary requires a player camera.");
        }
        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (targetText != null) targetText.gameObject.SetActive(false);
    }

    public void ShowItems(IReadOnlyList<VocabularyEntry> entries, bool allowAnswers)
    {
        ClearObjects();
        if (playerCamera == null) throw new InvalidOperationException("Player camera is not assigned.");
        bool modeChanged = presentationIsTest != allowAnswers;
        presentationIsTest = allowAnswers;
        if (!positioned) Recenter();
        else if (modeChanged) UpdateDisplayPosition();
        presentationRoot = new GameObject("Vocabulary display").transform;
        presentationRoot.SetParent(transform, false);
        presentationRoot.SetPositionAndRotation(displayPosition, displayRotation);
        for (int i = 0; i < entries.Count; i++)
        {
            var prefab = prefabs.Load(entries[i]);
            if (prefab == null) throw new InvalidOperationException("Missing vocabulary box: " + entries[i].Name);
            var box = Instantiate(prefab, presentationRoot);
            box.name = entries[i].Name;
            box.transform.localPosition = Vector3.right * ((i - (entries.Count - 1) * .5f) * objectSpacing);
            box.transform.localRotation = Quaternion.identity;
            activeObjects.Add(box);
            activeIds.Add(entries[i].Id);
        }
        acceptingHits = allowAnswers;
        acceptAfter = Time.unscaledTime + .35f;
    }

    public void SelectBox(Collider hit)
    {
        if (!acceptingHits || hit == null || Time.unscaledTime < acceptAfter) return;
        for (int i = 0; i < activeObjects.Count; i++)
        {
            var box = activeObjects[i];
            if (box == null || !(hit.transform == box.transform || hit.transform.IsChildOf(box.transform))) continue;
            acceptingHits = false;
            BoxSelected?.Invoke(activeIds[i]);
            return;
        }
    }

    public void StopAcceptingHits() => acceptingHits = false;

    public void ShowAnswerFeedback(string id, bool correct)
    {
        int index = activeIds.IndexOf(id);
        if (index < 0) return;
        var visual = activeObjects[index].transform.Find("BoxVisual");
        var renderer = visual != null ? visual.GetComponent<Renderer>() : null;
        if (renderer == null || renderer.sharedMaterial == null) return;
        var material = renderer.sharedMaterial;
        string property = material.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
        if (!material.HasProperty(property)) return;
        Color color = correct ? new Color(.1f, .85f, .2f) : new Color(1f, .1f, .1f);
        color.a = material.GetColor(property).a;
        // Override only this box shell; models and shared materials keep their original colors.
        var properties = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(properties);
        properties.SetColor(property, color);
        renderer.SetPropertyBlock(properties);
        if (visual.TryGetComponent(out VocabularyGlassBreak glass))
            glass.Play(renderer, properties, color, correct);
    }

    public void Recenter()
    {
        if (playerCamera == null) return;
        var forward = Vector3.ProjectOnPlane(playerCamera.forward, Vector3.up).normalized;
        if (forward.sqrMagnitude < .001f) forward = Vector3.forward;
        Recenter(playerCamera.position, forward);
    }

    public void Recenter(Vector3 origin, Vector3 forward)
    {
        placementOrigin = origin;
        placementForward = Vector3.ProjectOnPlane(forward, Vector3.up).normalized;
        if (placementForward.sqrMagnitude < .001f) placementForward = Vector3.forward;
        UpdateDisplayPosition();
    }

    private void UpdateDisplayPosition()
    {
        displayPosition = placementOrigin + placementForward * (presentationIsTest ? spawnDistance : studyDistance)
            - Vector3.up * (presentationIsTest ? heightBelowEyes : studyHeightBelowEyes);
        displayRotation = Quaternion.LookRotation(placementForward, Vector3.up);
        positioned = true;
        if (presentationRoot != null) presentationRoot.SetPositionAndRotation(displayPosition, displayRotation);
    }

    public void ClearObjects()
    {
        acceptingHits = false;
        if (presentationRoot != null)
        {
            presentationRoot.gameObject.SetActive(false);
            Destroy(presentationRoot.gameObject);
            presentationRoot = null;
        }
        activeObjects.Clear();
        activeIds.Clear();
    }

    private void OnDestroy() => ClearObjects();
}
