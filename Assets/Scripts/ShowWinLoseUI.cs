using System.Collections;
using TMPro;
using UnityEngine;

public class ShowWinLoseUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI showWinLose;
    [SerializeField] ResetGameWorld reseter;
    public void ShowWin()
    {
        showWinLose.gameObject.SetActive(true);
        showWinLose.text = "KAZANDINIZ !";
        StartCoroutine(BekleVeKapat());
    }

    public void ShowLose()
    {
        showWinLose.gameObject.SetActive(true);
        showWinLose.text = "KAYBETTİNİZ !";
        StartCoroutine(BekleVeKapat());
    }

    IEnumerator BekleVeKapat()
    {
        yield return new WaitForSeconds(3f);
        showWinLose.gameObject.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        ShowWin();
        other.transform.position= TeleportsSpawn.specificPlaces["Spawn"];
        reseter.ResetWorld();
    }
}
