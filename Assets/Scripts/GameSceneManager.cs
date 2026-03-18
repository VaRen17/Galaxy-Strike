using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] GameObject[] enemyWaves;
    [SerializeField] Vector3[] enemyPos;
    [SerializeField] Vector3[] enemyRot;
    [SerializeField] float bossAttackInterval = 1.5f;
    [SerializeField] Enemy boss;
    [SerializeField] TMP_Text scoreBoard;
    [SerializeField] DialogLines dialogues;

    PlayableDirector director;

    static double levelProgress = 0;
    static int score = 0;
    static int dialogueProgress = 0;

    void Awake()
    {
        scoreBoard.text = score.ToString();
        dialogues.currentLine = dialogueProgress;
    }

    void Start()
    {
        PlayableDirector[] playableDirectors = FindObjectsByType<PlayableDirector>(FindObjectsSortMode.None);
        foreach (PlayableDirector playableDirector in playableDirectors)
        {
            if (playableDirector.name == "Master timeline")
            {
                director = playableDirector;
            }
        }
        director.time = levelProgress;
        director.Evaluate();
        director.Play();
    }

    public void ReloadLevel()
    {
        StartCoroutine(ReloadLevelRoutine());
    }

    public void BossFight()
    {
        StartCoroutine(BossFightRoutine());
    }

    public void Checkpoint()
    {
        Debug.Log($"Checkpoint set to {director.time}");
        levelProgress = director.time;
        score = int.Parse(scoreBoard.text);
        dialogueProgress = dialogues.currentLine;
    }

    IEnumerator ReloadLevelRoutine()
    {
        yield return new WaitForSeconds(1f);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    IEnumerator BossFightRoutine()
    {
        director.Pause();
        while (boss.hitPoints >= 0 && director.time >= 60)
        {
            int randVal = Random.Range(0, enemyWaves.Length);
            Instantiate(enemyWaves[randVal], enemyPos[randVal], Quaternion.Euler(enemyRot[randVal]));
            if (boss.hitPoints >= 0)
                yield return new WaitForSeconds(bossAttackInterval);
        }
        director.Play();
    }

    public void ResetCheckpoint()
    {
        levelProgress = 0;
        score = 0;
        dialogueProgress = 0;
    }
}
