using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("ScriptableObject References")]
    public RuntimeReferences runtimeReferences;

    [Header("Game Events")]
    public GameEvent onSceneBeginLoading;
    public GameEvent onSceneFinishedLoading;

    [Header("Scene Loading Settings")]
    [SerializeField] private float loadDelay = 0.5f;

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(LoadSceneRoutine(sceneIndex));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        if (onSceneBeginLoading != null)
            onSceneBeginLoading.Raise();

        yield return new WaitForSeconds(loadDelay);

        runtimeReferences.ClearReferences();

        SceneManager.LoadScene(sceneName);

        if (onSceneFinishedLoading != null)
            onSceneFinishedLoading.Raise();
    }

    private IEnumerator LoadSceneRoutine(int sceneIndex)
    {
        if (onSceneBeginLoading != null)
            onSceneBeginLoading.Raise();

        yield return new WaitForSeconds(loadDelay);

        runtimeReferences.ClearReferences();

        SceneManager.LoadScene(sceneIndex);

        if (onSceneFinishedLoading != null)
            onSceneFinishedLoading.Raise();
    }
}