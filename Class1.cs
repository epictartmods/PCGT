using BepInEx;
using System;
using UnityEngine;

namespace PCGT
{
    [BepInPlugin("com.epictart.mods.pcgt", "PCGT", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private bool isPcMovementOn = false;
        private float moveSpeed = 10f;
        private float mouseSensitivity = 2f;
        private float rotationX = 0f;
        private float rotationY = 0f;

        void Awake()
        {
            Logger.LogInfo("PCGT: PC Movement Mod Loaded");
        }

        [Obsolete]
        void Update()
        {
            
            if (Input.GetKeyDown("space"))
            {
                isPcMovementOn = !isPcMovementOn;
                Logger.LogInfo("PC Movement Active: " + isPcMovementOn);

                
                if (isPcMovementOn)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }

            
            if (!isPcMovementOn || GorillaLocomotion.GTPlayer.Instance == null) return;

            
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            rotationY += mouseX;
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            
            Transform mainCam = GorillaLocomotion.GTPlayer.Instance.turnParent.transform;
            mainCam.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);

            
            Vector3 moveDirection = Vector3.zero;

            if (Input.GetKey(KeyCode.W)) moveDirection += mainCam.forward;
            if (Input.GetKey(KeyCode.S)) moveDirection -= mainCam.forward;
            if (Input.GetKey(KeyCode.A)) moveDirection -= mainCam.right;
            if (Input.GetKey(KeyCode.D)) moveDirection += mainCam.right;

            
            if (Input.GetKey(KeyCode.E)) moveDirection += Vector3.up;
            if (Input.GetKey(KeyCode.Q)) moveDirection += Vector3.down;

           
            Rigidbody gorillaPhysics = GorillaLocomotion.GTPlayer.Instance.GetComponent<Rigidbody>();
            if (gorillaPhysics != null)
            {
                gorillaPhysics.velocity = moveDirection.normalized * moveSpeed;
            }
        }
    }
}

