//using System.Collections;
//using UnityEngine;

//public class DisplayDamage : MonoBehaviour
//{
//    // The Canvas on the Impact UI object (a Scene object).
//    [SerializeField] Canvas impactCanvas;
//    [SerializeField] float impactTime = 0.3f;

//    void Start()
//    {
//        impactCanvas.enabled = false;
//    }

//    public void ShowDamageImpact()
//    {
//        StartCoroutine(ShowSplatter());
//    }

//    // A coroutine can pause partway through: show the image, wait, then hide it.
//    IEnumerator ShowSplatter()
//    {
//        impactCanvas.enabled = true;
//        yield return new WaitForSeconds(impactTime);
//        impactCanvas.enabled = false;
//    }
//}
using System.Collections;
using UnityEngine;

public class DisplayDamage : MonoBehaviour
{
    [SerializeField] Canvas impactCanvas;
    [SerializeField] CanvasGroup impactGroup;
    [SerializeField] float impactTime = 1.5f;

    public void ShowDamageImpact()
    {
        StopAllCoroutines();
        StartCoroutine(ShowSplatter());
    }

    IEnumerator ShowSplatter()
    {
        impactCanvas.enabled = true;
        impactGroup.alpha = 1f;

        float timer = 0f;

        while (timer < impactTime)
        {
            timer += Time.deltaTime;
            impactGroup.alpha = 1f - (timer / impactTime);

            yield return null;
        }

        impactGroup.alpha = 0f;
        impactCanvas.enabled = false;
    }
}
