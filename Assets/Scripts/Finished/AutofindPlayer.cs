using Unity.Cinemachine;
using UnityEngine;

public class AutofindPlayer : MonoBehaviour
{
    CinemachineCamera cam;

    private void Awake()
    {
        Player player = FindAnyObjectByType<Player>();
        Player.Instance.RestorePlayerData();
    }
}
