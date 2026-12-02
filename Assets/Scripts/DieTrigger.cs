using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DieTrigger : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out PlayerControl pc)){
            GameObject.Destroy(pc.gameObject);
            Camera.main.GetComponent<CameraFollower>()._followTr = transform;
            StartCoroutine(CoRestart());
        }
    }
    public IEnumerator CoRestart()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(1);
    }
}
