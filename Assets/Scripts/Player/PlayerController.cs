using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Animator animator;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float groundCheckYoffset = 1.35f;


    private float gravity = -9.81f;
    private Vector3 movementVector;
    private bool IsGrounded = false;
    private bool hasBag = false;

    private bool canMove = true;

    private void Update()
    {
        CheckForInput();
    }

    private void CheckForInput()
    {
        MovePlayer();
        CheckForGround();
        AddGravity();
    }

    private void CheckForGround()
    {
        IsGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckYoffset);
    }

    private void AddGravity()
    {
        if (!IsGrounded)
        {
            transform.position += Vector3.up * gravity * Time.deltaTime;
        }

    }

    private void MovePlayer()
    {
        if (!canMove)
        {
            animator.SetFloat("SpeedX", 0);
            animator.SetFloat("SpeedY", 0);
            return;
        }
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 horizontalMovement = transform.right * horizontal;
        Vector3 verticalMovement = transform.forward * vertical;
        movementVector = (horizontalMovement + verticalMovement).normalized * movementSpeed;

        characterController.Move(movementVector * Time.deltaTime);
    }

    private void LateUpdate()
    {
        animator.SetFloat("SpeedX", movementVector.x);
        animator.SetFloat("SpeedY", movementVector.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        print("Triggered with: " + other.name);
        Bag bag = other.GetComponentInParent<Bag>();
        if(bag != null && !hasBag)
        {
            bag.gameObject.SetActive(false);
            hasBag = true;
        }

        FinishPoint finishPoint = other.GetComponent<FinishPoint>();

        if(hasBag && finishPoint != null)
        {
            Debug.Log("Level Completed!");

            MenuManager.Instance.SetMenu(MenuType.MissionComplete);
            canMove = false;
        }


        EnemySoldierAI enemy = other.GetComponent<EnemySoldierAI>();

        if(enemy != null)
        {
            Debug.Log("Caught by an enemy! Game Over.");
            MenuManager.Instance.SetMenu(MenuType.GameOver);

            canMove = false;
        }
    }
}
