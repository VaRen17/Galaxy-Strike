using System.Collections;
using UnityEngine;

public class AllyShip : MonoBehaviour
{
    [SerializeField] GameObject laser;
    [SerializeField] float laserWaitTime = .5f;
    [SerializeField] GameObject[] targets;

    public void Cutscene()
    {
        StartCoroutine(ProcessShotsRoutine());
    }

    IEnumerator ProcessShotsRoutine()
    {
        foreach (GameObject target in targets)
        {
            ProcessRotation(target);
            yield return new WaitForSeconds(laserWaitTime);
        }
        
    }

    void ProcessRotation(GameObject target)
    {
            Vector3 fireDirection = target.transform.position - laser.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
    }
}
