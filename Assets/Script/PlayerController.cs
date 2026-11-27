using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;

    [Header("Impulso")]
    [SerializeField] private bool dashEnabled;
    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float dashDuration = 0.22f;
    [SerializeField] private float dashCooldown = 2.5f;
    private float dashEndsAt;
    private float dashReadyAt;
    private Vector2 dashDirection;

    public float DashSecondsRemaining => Mathf.Max(0f, dashReadyAt - Time.time);

    [Header("Disparo (Agua)")]
    public GameObject waterProjectilePrefab;
    public Transform firePoint;
    public float fireCooldown = 0.5f; // Tiempo de espera entre disparos (en segundos)
    private float nextFireTime = 0f;  // Temporizador interno
    private readonly List<RaycastResult> clickHits = new();

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movementInput;
    private Vector2 lastLookDirection = Vector2.down;

    // --- NUEVO: Referencia al script de audio ---
    private PlayerAudio playerAudio;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0f;

        // --- NUEVO: Obtenemos el componente PlayerAudio del mismo objeto ---
        playerAudio = GetComponent<PlayerAudio>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                input.y = 1f;
            else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                input.y = -1f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                input.x = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                input.x = 1f;
        }

        if (input.x != 0)
        {
            movementInput = new Vector2(input.x, 0);
        }
        else if (input.y != 0)
        {
            movementInput = new Vector2(0, input.y);
        }
        else
        {
            movementInput = Vector2.zero;
        }

        if (dashEnabled && Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame && Time.time >= dashReadyAt)
        {
            dashDirection = movementInput == Vector2.zero ? lastLookDirection : movementInput;
            dashEndsAt = Time.time + dashDuration;
            dashReadyAt = Time.time + dashCooldown;
        }

        // Variable para saber si se está moviendo (útil para el sonido de pasos)
        bool seEstaMoviendo = false;

        if (movementInput != Vector2.zero)
        {
            seEstaMoviendo = true;
            lastLookDirection = movementInput;

            animator.SetFloat("MoveX", movementInput.x);
            animator.SetFloat("MoveY", movementInput.y);
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }

        // --- NUEVO: Actualizamos el sonido de los pasos según el movimiento ---
        if (playerAudio != null)
        {
            playerAudio.ActualizarSonidoPasos(seEstaMoviendo);
        }

        if (Time.time < nextFireTime) return;

        bool fireKeyPressed = Keyboard.current?.fKey.wasPressedThisFrame == true;
        Mouse mouse = Mouse.current;
        bool fireClickPressed = mouse != null && mouse.leftButton.wasPressedThisFrame
            && !ClickOnButton(mouse.position.ReadValue());

        if (fireKeyPressed || fireClickPressed)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private bool ClickOnButton(Vector2 position)
    {
        EventSystem events = EventSystem.current;
        if (events == null) return false;

        // Comprueba el botón bajo el clic de este fotograma.
        var pointer = new PointerEventData(events) { position = position };
        events.RaycastAll(pointer, clickHits);
        bool overButton = clickHits.Count > 0
            && clickHits[0].gameObject.GetComponentInParent<Button>() != null;
        clickHits.Clear();
        return overButton;
    }

    void Shoot()
    {
        // --- NUEVO: Reproducimos el sonido de chorro de agua al disparar ---
        if (playerAudio != null)
        {
            playerAudio.ReproducirSonidoDisparo();
        }

        if (lastLookDirection.y > 0)
            animator.SetTrigger("ShootUp");
        else if (lastLookDirection.y < 0)
            animator.SetTrigger("ShootDown");
        else if (lastLookDirection.x > 0)
            animator.SetTrigger("ShootRight");
        else if (lastLookDirection.x < 0)
            animator.SetTrigger("ShootLeft");

        if (waterProjectilePrefab != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            GameObject water = Instantiate(waterProjectilePrefab, spawnPos, Quaternion.identity);

            Projectile proj = water.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.SetDirection(lastLookDirection);
            }
        }
    }

    void OnDisable()
    {
        if (playerAudio != null) playerAudio.ActualizarSonidoPasos(false);
    }

    void FixedUpdate()
    {
        Vector2 velocity = Time.time < dashEndsAt
            ? dashDirection * dashSpeed
            : movementInput * moveSpeed;
        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
    }
}