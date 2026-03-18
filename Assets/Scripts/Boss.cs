using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Boss : Enemy
{
    [SerializeField] GameObject mainExplosion;

    protected override void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            StartCoroutine(BossDefeated());
        }
    }

    IEnumerator BossDefeated()
    {
        for (int i = 0; i < 4; i++)
        {
            SpawnExplosion();
            yield return new WaitForSeconds(0.2f);
        }
        yield return new WaitForSeconds(0.5f);
        Instantiate(mainExplosion, transform.position, quaternion.identity);
        scoreBoard.IncreaseScore(scoreValue);
        Destroy(this.gameObject);
    }

    private void SpawnExplosion()
    {
        Vector3 offsetPosition = Random.Range(-1f,1f) * new Vector3(10f, 10f, 50f) + transform.position;
        Instantiate(explosionVFX, offsetPosition, Quaternion.identity);
    }
}