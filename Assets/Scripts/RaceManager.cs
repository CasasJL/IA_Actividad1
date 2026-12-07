using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public Transform cat;
    public Transform[] dogs;
    public Transform goal;
    public float goalDistance = 1.5f;
    public float catchDistance = 1.2f;


    void Update()
    {
        if (Vector3.Distance(cat.position, goal.position) < goalDistance)
        {
            Time.timeScale = 0f;
            return;
        }

        foreach (Transform dog in dogs)
        {
            if (Vector3.Distance(cat.position, dog.position) < catchDistance) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
