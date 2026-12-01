using Unity.Cinemachine;
using UnityEngine;

public class AutofindPlayer : MonoBehaviour
{
    private void Start()
    {
        Player.Instance.RestorePlayerData();
    }
}
