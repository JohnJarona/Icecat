using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private Transform _tailTr;
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _minRadius;
    [SerializeField] private float _pullStr = 1;
    [SerializeField] private Transform _visual;
    [SerializeField] private AnimationCurve _shakeCurve;
    [SerializeField] private GameObject _pullCircleObj;
    [SerializeField] private GameObject _pullArrowObj;
    [SerializeField] private Transform _pullArrowTr;
    [SerializeField] private SpriteRenderer _pullArrowSprRe;
    [SerializeField] private Color _colMinPull;
    [SerializeField] private Color _colMaxPull;
    public void SetWin()
    {
        _canPlay = false;
    }
    private bool _canPlay = true;
    private bool _isPullCircleShow;
    private bool _isDragging;
    public void Update()
    {
        Vector2 mpos = Mouse.current.position.ReadValue();
        Vector2 cmpos = Camera.main.ScreenToWorldPoint(mpos);
        if (!_isDragging)
        {
            if (Vector2.Distance(transform.position, cmpos) < _minRadius)
            {
                if (!_isPullCircleShow)
                {
                    _isPullCircleShow = true;
                    _pullCircleObj.SetActive(true);
                }
            }
            if (Vector2.Distance(transform.position, cmpos) >= _minRadius || !_canPlay)
            {
                if (_isPullCircleShow)
                {
                    _isPullCircleShow = false;
                    _pullCircleObj.SetActive(false);
                }
            }
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && _canPlay)
        {
            if (_isPullCircleShow)
            {
                _isDragging = true;
                _isPullCircleShow = false;
                _pullCircleObj.SetActive(false);
                _pullArrowObj.SetActive(true);
            }
        }
        if (_isDragging)
        {
            Vector2 pullPos = Vector2.ClampMagnitude((Vector2)transform.position - cmpos, 2);
            float pullMagn = Mathf.Max(1,  pullPos.magnitude / 2f + 1);
            float rngPullMagn = pullMagn + _shakeCurve.Evaluate(pullMagn - 1) * UnityEngine.Random.Range(-1f, 1f) / 10f;

            Vector3 angleOutMouse = new Vector3(0, 0, Vector2.SignedAngle(Vector2.right, pullPos));
            
            _pullArrowTr.eulerAngles = angleOutMouse;
            _pullArrowTr.localScale = new Vector3(1 * (pullMagn - 1), 1, 1);
            _pullArrowSprRe.color = Color.Lerp(_colMinPull, _colMaxPull, pullMagn-1f);
            _visual.eulerAngles = angleOutMouse;
            _visual.localScale = new Vector3(1 * rngPullMagn, 1 / rngPullMagn, 1);
            _tailTr.localEulerAngles = new Vector3(0, 0, Mathf.LerpAngle(_tailTr.localEulerAngles.z, 0, 1 - Mathf.Exp(-10 * Time.deltaTime)));
            if (Mouse.current.leftButton.wasReleasedThisFrame || !_canPlay)
            {
                _visual.localScale = Vector3.one;
                _visual.localEulerAngles = Vector3.zero;
                _rb.linearVelocity = pullPos * _pullStr;
                transform.eulerAngles = angleOutMouse;
                _isDragging = false;
                _pullArrowObj.SetActive(false);
            }
        }
        else
        {
            if (_rb.linearVelocity.magnitude > 0.1f)
            {
                float angle = Vector2.SignedAngle(Vector2.right, _rb.linearVelocity);
                _tailTr.eulerAngles = new Vector3(0, 0, Mathf.LerpAngle(_tailTr.eulerAngles.z, angle, 1 - Mathf.Exp(-10 * Time.deltaTime)));
            }
            else
            {
                _tailTr.localEulerAngles = new Vector3(0, 0, Mathf.LerpAngle(_tailTr.localEulerAngles.z, 0, 1 - Mathf.Exp(-10 * Time.deltaTime)));
            }
        }

    }
    public void Start()
    {
        _pullCircleObj.SetActive(false);    
        _pullArrowObj.SetActive(false);
    }
}
