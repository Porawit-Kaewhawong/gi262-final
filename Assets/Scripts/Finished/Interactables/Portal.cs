using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : Interactable
{
    public override void Interact(Player player)
    {
        if (!isInteractable || player == null) return;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}
