using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected GameObject explosionVFX;
    [SerializeField] public int hitPoints;
    [SerializeField] protected int scoreValue = 10;

    protected ScoreBoard scoreBoard;

    void Start()
    {
        scoreBoard = FindFirstObjectByType<ScoreBoard>();
    }

    private void OnParticleCollision(GameObject other)
    {
        ProcessHit();
    }

    protected virtual void ProcessHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            scoreBoard.IncreaseScore(scoreValue);
            Instantiate(explosionVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
