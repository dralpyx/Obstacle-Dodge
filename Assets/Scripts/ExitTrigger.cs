using Unity.VisualScripting;
using UnityEngine;

public class DeactivateProjectiles : MonoBehaviour

{
    [SerializeField] GameObject projectile;
    [SerializeField] ShowWinLoseUI showWinLoseUI;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Scorer scorer = other.GetComponent<Scorer>();
            scorer.score = 1000;
            if(projectile != null){
                projectile.SetActive(false);
            }
            showWinLoseUI.ShowWin();
        }
    }
}
