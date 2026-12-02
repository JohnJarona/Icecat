using UnityEngine;

public class PanaramBG : MonoBehaviour
{
    [SerializeField] private float _pan = 0.1f;
    private Transform _camTr;
    public void Start()
    {
        _camTr = Camera.main.transform;
    }
    public void Update()
    {
        transform.position = _camTr.position * _pan;
    }
}
