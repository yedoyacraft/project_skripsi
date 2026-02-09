using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // --- Variabel Gerakan Dasar ---
    private CharacterController controller;
    private Vector3 direction;
    public float forwardSpeed;
    private int desiredLane = 1; // 0 = kiri, 1 = tengah, 2 = kanan
    public float laneDistance = 4; // Jarak antar lane
    public float JumpForce;
    public float Gravity = -20;
    public float laneChangeSpeed = 15f;
    private bool isDead = false;
    private Animator animator;

    // --- Variabel untuk Sliding & Stomp ---
    public float slideDuration = 1.0f;    // Durasi sliding di darat
    public float slideHeight = 0.5f;      // Tinggi collider saat slide atau stomp
    public float fastFallForce = 30f;     // Kekuatan untuk turun paksa dari udara
    private float originalHeight;         // Untuk menyimpan tinggi asli collider
    private bool isSliding = false;       // Penanda apakah sedang sliding
    private bool isStomping = false;      // Penanda apakah sedang turun paksa (stomp)

    // --- Variabel untuk TCP Server ---
    static TcpListener listener;
    static bool isRunning = false;
    static Thread serverThread;
    private readonly object laneLock = new object(); // Untuk thread-safety
    volatile bool jumpRequested = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        // DIHAPUS: Parameter "isRunning" tidak ada di Animator Anda.
        // State "Running" sudah menjadi default setelah "Entry", jadi baris ini tidak perlu.
        // animator.SetBool("isRunning", true);

        if (!isRunning)
        {
            isRunning = true;
            serverThread = new Thread(StartServer);
            serverThread.IsBackground = true;
            serverThread.Start();
            Debug.Log("Server started.");
        }
    }

    private void OnDestroy()
    {
        isRunning = false;
        listener?.Stop();
        if (serverThread != null && serverThread.IsAlive)
        {
            serverThread.Abort();
        }
        Debug.Log("PlayerController Destroyed, server stopped.");
    }

    void Update()
    {
        if (isDead) return;

        direction.z = forwardSpeed;

        // Nama parameter "IsGrounded" sudah benar sesuai di Animator.
        animator.SetBool("isGrounded", controller.isGrounded);

        // --- Logika Vertikal (Lompat, Gravitasi, Stomp) ---
        if (controller.isGrounded)
        {
            if (isStomping)
            {
                isStomping = false;
                controller.height = originalHeight;
                controller.center = Vector3.zero;
            }

            if (direction.y < 0)
                direction.y = -2f;

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
                Jump();
        }
        else // JIKA DI UDARA
        {
            if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) && !isStomping)
            {
                isStomping = true;
                direction.y = -fastFallForce;
                controller.height = slideHeight;
                controller.center = new Vector3(0, (slideHeight - originalHeight) / 2, 0);
            }
            else
            {
                direction.y += Gravity * Time.deltaTime;
            }
        }

        // --- Logika Horizontal (Pindah Jalur & Slide di Darat) ---
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeLane(1);
        }
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeLane(-1);
        }

        if ((Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) && !isSliding && controller.isGrounded)
        {
            StartCoroutine(DoSlide());
        }

        if (jumpRequested) { Jump(); jumpRequested = false; }

        Vector3 targetPosition = transform.position;
        float targetX = (desiredLane - 1) * laneDistance;
        targetPosition.x = Mathf.Lerp(targetPosition.x, targetX, laneChangeSpeed * Time.deltaTime);
        direction.x = (targetPosition.x - transform.position.x) / Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        controller.Move(direction * Time.fixedDeltaTime);
    }

    private void Jump()
    {
        // DIPERBAIKI: Menggunakan variabel boolean 'isSliding' (dengan 'is'), bukan 'sliding'.
        // Dan 'controller.isGrounded' (huruf 'i' kecil).
        if (controller.isGrounded && !isSliding)
        {
            // Nama parameter "Jump" sudah benar.
            animator.SetTrigger("Jump");
            direction.y = JumpForce;
        }
    }

    IEnumerator DoSlide()
    {
        isSliding = true;
        // Nama parameter "sliding" sudah benar.
        animator.SetBool("isSliding", true);

        controller.height = slideHeight;
        controller.center = new Vector3(0, (slideHeight - originalHeight) / 2, 0);

        yield return new WaitForSeconds(slideDuration);

        if (!isStomping)
        {
            controller.height = originalHeight;
            controller.center = Vector3.zero;
        }

        animator.SetBool("isSliding", false);
        isSliding = false;
    }

    private void ChangeLane(int laneDirection)
    {
        lock (laneLock)
        {
            desiredLane += laneDirection;
            desiredLane = Mathf.Clamp(desiredLane, 0, 2);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (isDead) return;
        if (!hit.gameObject.CompareTag("Obstacle")) return;

        isDead = true;
        forwardSpeed = 0;

        // PENTING: Anda harus menambahkan Trigger "Die" di Animator agar baris ini berfungsi!
        animator.SetTrigger("Die");

        PlayerPrefs.SetFloat("score", Time.timeSinceLevelLoad);
        StartCoroutine(GoToRetryScene());
    }

    IEnumerator GoToRetryScene()
    {
        yield return new WaitForSeconds(0);
        SceneManager.LoadScene("retry");
    }

    // --- Bagian TCP Server --- (Tidak diubah)
    void StartServer()
    {
        try
        {
            int port = 5005;
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            while (isRunning)
            {
                if (!listener.Pending())
                {
                    Thread.Sleep(100);
                    continue;
                }
                TcpClient client = listener.AcceptTcpClient();
                Debug.Log("Client connected.");
                Thread t = new Thread(() => HandleClient(client));
                t.IsBackground = true;
                t.Start();
            }
        }
        catch (ThreadAbortException)
        {
            Debug.Log("Server thread aborted.");
        }
        catch (Exception ex)
        {
            if (isRunning)
            {
                Debug.LogError("Server Error: " + ex.Message);
            }
        }
        finally
        {
            isRunning = false;
            listener?.Stop();
        }
    }

    void HandleClient(TcpClient client)
    {
        NetworkStream stream = null;
        try
        {
            stream = client.GetStream();
            byte[] buffer = new byte[1024];

            while (isRunning && client.Connected)
            {
                client.NoDelay = true;
                int byteCount = stream.Read(buffer, 0, buffer.Length);
                if (byteCount == 0) break;

                string message = Encoding.UTF8.GetString(buffer, 0, byteCount).Trim().ToLower();
                Debug.Log("Received: " + message);

                if (message == "right")
                {
                    ChangeLane(1);
                }
                else if (message == "left")
                {
                    ChangeLane(-1);
                }
                else if (message == "up")
                {
                    jumpRequested = true;
                }
            }
        }
        catch (System.IO.IOException)
        {
            Debug.Log("Client connection lost.");
        }
        catch (Exception ex)
        {
            Debug.Log("HandleClient Error: " + ex.Message);
        }
        finally
        {
            client.Close();
            Debug.Log("Client disconnected.");
        }
    }
}