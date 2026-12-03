using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingSystem : MonoBehaviour
{
    public Camera playerCamera;
    public float shootDistance = 100f;
    public AudioSource audioSource;

    public void ShootRed(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        Shoot("Red");
    }

    public void ShootBlue(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        Shoot("Blue");
    }

    void Shoot(string colour)
    {
        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.gameOver)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, shootDistance))
        {
            if (colour == "Red" && hit.collider.CompareTag("RedTarget"))
            {
                audioSource.Play();
                GameManager.Instance.RedHit();
                Destroy(hit.collider.gameObject);
            }

            if (colour == "Blue" && hit.collider.CompareTag("BlueTarget"))
            {
                audioSource.Play();
                GameManager.Instance.BlueHit();
                Destroy(hit.collider.gameObject);
            }
        }
    }
}