using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private Button upBtn;
    [SerializeField] private Button downBtn;
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void Start()
    {
        upBtn.onClick.AddListener(() =>
        {
            mainCam.transform.position = new Vector3(mainCam.transform.position.x, 7, mainCam.transform.position.z);
        });

        downBtn.onClick.AddListener(() =>
        {
            float lastFloorY = GameManager.GMInstance.LastFloor().position.y;
            mainCam.transform.position = new Vector3(mainCam.transform.position.x, lastFloorY, mainCam.transform.position.z);
        });
    }

    private void Update()
    {
        float moveY = Input.GetAxisRaw("Vertical") * Time.deltaTime * moveSpeed;
        Vector2 scrollInput = Input.mouseScrollDelta;

        mainCam.transform.position = new Vector3(mainCam.transform.position.x, mainCam.transform.position.y + moveY, mainCam.transform.position.z);
        mainCam.transform.position = new Vector3(mainCam.transform.position.x, mainCam.transform.position.y + scrollInput.y, mainCam.transform.position.z);
    }
}
