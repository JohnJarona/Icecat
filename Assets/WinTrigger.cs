using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private PlayerControl _pc;
    [SerializeField] private GameObject _wonScreen;
    private bool _isWin;
    public void Update()
    {
        if (_isWin) return;
        if (_pc == null) return;
        if (_pc.transform.position.x > transform.position.x)
        {
            _wonScreen.SetActive(true);
            _pc.SetWin();
            _isWin = true;
        }
    }
    public void Start()
    {
        _wonScreen.SetActive(false);
    }
}
