using UnityEngine;
using Cinemachine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera overworldCam;
    [SerializeField] private CinemachineVirtualCamera battleCam;
    private int x = 3;

    public void overworldCamera()
    {
        overworldCam.Priority = x;
        battleCam.Priority = x-1;
    }
    public void battleCamera()
    {
        battleCam.Priority = x;
        overworldCam.Priority = x-1;
    }

    public void ChangeTarget(CinemachineVirtualCamera camera, Transform target)
    {
        camera.Follow = target;
    }
}
