using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class UiWheelMenu : MonoBehaviour
{
    [Serializable]
    public class WheelOption
    {
        public Button button;
        public GameObject targetObject;
    }

    [Header("Wheel")]
    [SerializeField] private RectTransform Wheel;              
    [SerializeField] private float RotateDur;
    [SerializeField] private Ease WheelEase;
    [SerializeField] private float AngleTarget; 

    [Header("Buttons")]
    [SerializeField] private List<WheelOption> options = new List<WheelOption>();
    static public int StartButton { get; set; }        
    [SerializeField] private bool LoopNav = false;   
    [SerializeField] private bool StartActive = true;

    [SerializeField] private float SelectScale;
    [SerializeField] private float UnScale;
    [SerializeField] private float ScaleTweenDur;

    private readonly List<float> baseAngles = new List<float>();
    private GameObject lastSelected;
    private bool isActive;

    private float targetZ;
    private float displayZ;
    private Tween Tween;

    [Header("Arrow")]
    [SerializeField] private RectTransform Pointer; 
    [SerializeField] private float ArrowMoveDur;
    [SerializeField] private Vector2 Offset;
    [SerializeField] InputInfo inputInfo;

    void Awake()
    {
        if (Wheel == null) Wheel = (RectTransform)transform;
        
        // Remove entradas vazias e ordena mantendo o par (Botão + GameObject) junto
        options.RemoveAll(o => o == null || o.button == null);
        options.Sort((a, b) => RelativeAngle(a.button).CompareTo(RelativeAngle(b.button)));
        
        baseAngles.Clear();
        foreach (WheelOption opt in options)
            baseAngles.Add(AngleOf(opt.button));
        inputInfo.SetUi();
        SetupNavigation();
    }
    private void OnDestroy()
    {
        inputInfo.SetGameplay();
    }

    private float AngleOf(Button b)
    {
        Vector2 p = b.transform.localPosition;
        float a = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
        return (a + 360f) % 360f;
    }

    private float RelativeAngle(Button b)
    {
        return Mathf.DeltaAngle(AngleTarget, AngleOf(b));
    }

    void Start()
    {
        if (!StartActive || options.Count == 0) return;

        int index = StartButton;
        if (index < 0)
        {
            float best = float.MaxValue;
            for (int i = 0; i < options.Count; i++)
            {
                float d = Mathf.Abs(RelativeAngle(options[i].button));
                if (d < best) { best = d; index = i; }
            }
        }

        Initialize(options[Mathf.Clamp(index, 0, options.Count - 1)].button.gameObject);
    }

    void Update()
    {
        if (!isActive) return;

        GameObject current = EventSystem.current.currentSelectedGameObject;
        if (current == null && lastSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(lastSelected);
            return;
        }
        if (current != lastSelected)
        {
            lastSelected = current;
            OnSelectionChanged(current, instant: false);
        }
    }

    void LateUpdate()
    {
        Quaternion upright = Quaternion.Euler(0f, 0f, -displayZ);
        foreach (WheelOption opt in options)
            opt.button.transform.localRotation = upright;
    }

    public void Initialize(GameObject firstSelected)
    {
        isActive = true;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelected);
        lastSelected = firstSelected;
        OnSelectionChanged(firstSelected, instant: true);
    }

    public void Initialize()
    {
        if (!StartActive || options.Count == 0) return;

        int index = StartButton;
        if (index < 0)
        {
            float best = float.MaxValue;
            for (int i = 0; i < options.Count; i++)
            {
                float d = Mathf.Abs(RelativeAngle(options[i].button));
                if (d < best) { best = d; index = i; }
            }
        }

        Initialize(options[Mathf.Clamp(index, 0, options.Count - 1)].button.gameObject);
    }

    public void Deactivate()
    {
        isActive = false;
        lastSelected = null;
    }

    private void OnSelectionChanged(GameObject selected, bool instant)
    {
        int index = IndexOf(selected);
        if (index < 0) return;

        RotateWheelTo(index, instant);
        MoveArrowTo(index, instant);
        UpdateScales(selected, instant);
        UpdateTargetObjects(index);
    }

    private void UpdateTargetObjects(int selectedIndex)
    {
        for (int i = 0; i < options.Count; i++)
        {
            if (options[i].targetObject != null)
                options[i].targetObject.SetActive(i == selectedIndex);
        }
    }

    private void RotateWheelTo(int index, bool instant)
    {
        float desired = AngleTarget - baseAngles[index];
        targetZ += Mathf.DeltaAngle(targetZ, desired);

        Tween?.Kill();

        if (instant)
        {
            displayZ = targetZ;
            Wheel.localRotation = Quaternion.Euler(0f, 0f, displayZ);
            return;
        }

        Tween = DOTween.To(() => displayZ, v => { displayZ = v; Wheel.localRotation = Quaternion.Euler(0f, 0f, v); }, targetZ, RotateDur)
            .SetUpdate(true)
            .SetEase(WheelEase);
    }

    private void UpdateScales(GameObject selected, bool instant)
    {
        foreach (WheelOption opt in options)
        {
            float s = (opt.button.gameObject == selected) ? SelectScale : UnScale;
            opt.button.transform.DOKill();
            if (instant) opt.button.transform.localScale = Vector3.one * s;
            else opt.button.transform.DOScale(Vector3.one * s, ScaleTweenDur).SetUpdate(true).SetEase(Ease.OutQuad);
        }
    }

    private int IndexOf(GameObject go)
    {
        for (int i = 0; i < options.Count; i++)
            if (options[i].button.gameObject == go) return i;
        return -1;
    }

    private void SetupNavigation()
    {
        int n = options.Count;
        for (int i = 0; i < n; i++)
        {
            int above = i - 1;
            int below = i + 1;
            if (LoopNav)
            {
                above = (i - 1 + n) % n;
                below = (i + 1) % n;
            }

            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnDown = (below < n) ? options[below].button : null;
            nav.selectOnUp = (above >= 0) ? options[above].button : null;
            options[i].button.navigation = nav;
        }
    }

    private void MoveArrowTo(int index, bool instant)
    {
        if (Pointer == null) return;

        Vector3 worldPos = GetFinalWorldPosition(index);

        Pointer.DOKill();
        if (instant) Pointer.position = worldPos;
        else Pointer.DOMove(worldPos, ArrowMoveDur).SetUpdate(true).SetEase(Ease.OutCubic);
    }

    private Vector3 GetFinalWorldPosition(int index)
    {
        Quaternion rot = Quaternion.Euler(0f, 0f, targetZ);
        Vector3 scaled = Vector3.Scale(options[index].button.transform.localPosition, Wheel.localScale);
        Vector3 inParent = Wheel.localPosition + rot * scaled + (Vector3)Offset;

        return Wheel.parent != null ? Wheel.parent.TransformPoint(inParent) : inParent;
    }
}