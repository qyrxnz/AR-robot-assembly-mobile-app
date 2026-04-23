using UnityEngine;

public class AssemblyStep : MonoBehaviour
{
    public Transform[] parts;
    public Transform controller;

    [Header("UI Icons")]
    public Sprite[] partIcons;

    [Header("Settings")]
    public float speed = 5f;
    public float explodeMultiplier = 2f;

    private Vector3[] originalLocalPos;
    private Vector3[] explodedLocalPos;
    private int step = -1;

    void Start()
    {
        if (controller == null) controller = transform;

        originalLocalPos = new Vector3[parts.Length];
        explodedLocalPos = new Vector3[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null) continue;

            originalLocalPos[i] = parts[i].localPosition;

            Vector3 worldOffset = parts[i].position - controller.position;

            if (worldOffset.sqrMagnitude < 0.0001f)
            {
                explodedLocalPos[i] = originalLocalPos[i];
                parts[i].gameObject.SetActive(false);
                continue;
            }

            Vector3 localDir = controller.InverseTransformDirection(worldOffset).normalized;

            float absX = Mathf.Abs(localDir.x);
            float absY = Mathf.Abs(localDir.y);
            float absZ = Mathf.Abs(localDir.z);

            Vector3 snappedDir = Vector3.zero;
            if (absX > absY && absX > absZ)
                snappedDir = new Vector3(Mathf.Sign(localDir.x), 0, 0);
            else if (absY > absX && absY > absZ)
                snappedDir = new Vector3(0, Mathf.Sign(localDir.y), 0);
            else
                snappedDir = new Vector3(0, 0, Mathf.Sign(localDir.z));

            Vector3 worldSnappedDir = controller.TransformDirection(snappedDir);

            Transform partParent = parts[i].parent;
            Vector3 localSnappedDir = (partParent != null)
                ? partParent.InverseTransformDirection(worldSnappedDir)
                : worldSnappedDir;

            explodedLocalPos[i] = originalLocalPos[i] + localSnappedDir * explodeMultiplier;

            parts[i].localPosition = explodedLocalPos[i];
            parts[i].gameObject.SetActive(false);
        }
    }

    void Update()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null) continue;

            bool shouldBeAssembled = (i <= step);
            bool isActive = parts[i].gameObject.activeSelf;

            if (shouldBeAssembled && !isActive)
                parts[i].gameObject.SetActive(true);

            if (!isActive) continue;

            Vector3 target = shouldBeAssembled ? originalLocalPos[i] : explodedLocalPos[i];
            parts[i].localPosition = Vector3.Lerp(parts[i].localPosition, target, Time.deltaTime * speed);

            if (!shouldBeAssembled)
            {
                if (Vector3.Distance(parts[i].localPosition, explodedLocalPos[i]) < 0.01f)
                    parts[i].gameObject.SetActive(false);
            }
        }
    }

    public void NextStep()
    {
        step = Mathf.Clamp(step + 1, -1, parts.Length - 1);
        if (step >= 0)
        {
            parts[step].gameObject.SetActive(true);
            parts[step].localPosition = explodedLocalPos[step];
            ApplyStepEffects(step);
        }
    }

    public void PrevStep()
    {
        if (step >= 0) RemoveStepEffects(step);
        step = Mathf.Clamp(step - 1, -1, parts.Length - 1);
    }

    public void RestartAssembly()
    {
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null) continue;
            RemoveStepEffects(i);
            parts[i].localPosition = explodedLocalPos[i];
            parts[i].gameObject.SetActive(false);
        }
        step = -1;
    }

    private void ApplyStepEffects(int s)
    {
        if (s < 0 || s >= parts.Length) return;
        foreach (var r in parts[s].GetComponentsInChildren<Renderer>())
        {
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", Color.cyan * 1.5f);
        }
    }

    private void RemoveStepEffects(int s)
    {
        if (s < 0 || s >= parts.Length) return;
        foreach (var r in parts[s].GetComponentsInChildren<Renderer>())
        {
            r.material.DisableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", Color.black);
        }
    }

    public int GetCurrentStep() => step;
    public int GetTotalSteps() => parts.Length;

    public Sprite GetCurrentComponentImage()
    {
        if (step >= 0 && step < partIcons.Length)
            return partIcons[step];
        return null;
    }
}
