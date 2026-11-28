using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player_Charge : MonoBehaviour
{
    [Header("Configurações do Charge")]
    public float maxPullDistance = 300f;
    public float maxChargeForce = 50f;
    private AudioSource audioSource;

    [Header("Audio")]
    public AudioClip deathEnemyClip;
    public AudioClip runSound;
    public AudioClip chargeSound;

    [Header("Configurações da Arrancada")]
    public float arrancadaDeceleration = 30f;
    [Tooltip("Tag dos objetos que podem ser destruídos durante o Charge")]
    public string destructibleTag = "Destructible";

    [Header("Ui")]
    public Slider chargeSlider;
    public Image sliderFillImage;

    private float currentChargePercent;
    private float currentChargeForce;

    // Referências do GameObject
    private Movement movement;
    private CharacterController controller;
    private Player_AnimatorController animPlayer;
    private PlayerHealth playerHealth;

    [Header("Controle de Estados")]
    private Vector2 clickStartPosition;
    private bool isHoldingCharge = false;
    public bool isCharging = false;

    public bool dontInCharger;

    // Física Interna do Charge
    private Vector3 arrancadaDirection;
    private float verticalVelocity = -2f;

    // Outros scripts do player
    private PlayerDash playerdash;
    [Header ("CameraShake")] 
    private CinemachineImpulseSource impulseSource;

    [Header("PartycleSystem")]
    
    [SerializeField] private GameObject partycleSystem;

    void Start()
    {
        movement = GetComponent<Movement>();
        controller = GetComponent<CharacterController>();
        animPlayer = FindAnyObjectByType<Player_AnimatorController>();
        audioSource = GetComponent<AudioSource>();
        playerHealth = GetComponent<PlayerHealth>();

        // Referência ao script do Dash
        playerdash = GetComponent<PlayerDash>();

        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        HandleChargeInput(); // Botões do charge
        FillChangeColor();   // Atualiza a cor do slider

        if (isCharging)
        {
            UpdateArrancadaMovement();
        }

        if (isHoldingCharge)
        {
            dontInCharger = false; // Acoplamento 1
            chargeSlider.value = currentChargeForce;
        }
        else
        {
            dontInCharger = true; // Acoplamento 1
            chargeSlider.value = 0f;
        }
    }

    private void HandleChargeInput()
    {
        var mouse = Mouse.current;
        if (mouse == null || isCharging) return;

        // Quando o botão esquerdo do mouse é pressionado, inicia o Charge
        if (mouse.leftButton.wasPressedThisFrame && animPlayer.currentState != Player_AnimatorController.AnimState.Jump)
        {
            audioSource.PlayOneShot(chargeSound); // Toca o som de carregamento
            StartCharge(mouse.position.ReadValue());
        }

        // Seta o valor com base na puxada do mouse
        if (isHoldingCharge && mouse.leftButton.isPressed)
        {
            UpdateCharge(mouse.position.ReadValue());
        }

        // Ao soltar realiza a arrancada
        if (isHoldingCharge && mouse.leftButton.wasReleasedThisFrame)
        {
            audioSource.Stop(); // Para o som de carregamento
            ReleaseCharge();
        }
    }

    private void StartCharge(Vector2 mousePos)
    {
        isHoldingCharge = true;
        clickStartPosition = mousePos;

        // Desativa o Movement.cs para congelar o input padrão sem mexer no código dele
        if (movement != null) movement.enabled = false;

        // Libera o cursor para capturar o movimento do mouse na tela
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (animPlayer != null)
        {
            animPlayer.currentState = Player_AnimatorController.AnimState.Idle;
        }
    }

    private void UpdateCharge(Vector2 currentMousePos)
    {
        float pullDownDistance = clickStartPosition.y - currentMousePos.y;
        float clampedPull = Mathf.Clamp(pullDownDistance, 0f, maxPullDistance);

        currentChargePercent = clampedPull / maxPullDistance;
        currentChargeForce = currentChargePercent * maxChargeForce;

        // Mantém o player firme no chão enquanto carrega
        if (controller.isGrounded)
        {
            controller.Move(Vector3.down * 2f * Time.deltaTime);
        }
    }

    private void ReleaseCharge()
    {
        isHoldingCharge = false;

        // Trava o mouse de volta para o controle da câmera
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Só dispara se tiver carregado mais de 5%
        if (currentChargePercent > 0.05f)
        {
            StartArrancada(currentChargeForce);
        }
        else
        {
            // Se soltou sem carregar, devolve o controle imediatamente
            if (movement != null) movement.enabled = true;
        }

        currentChargePercent = 0f;
        currentChargeForce = 0f;
    }

    private void StartArrancada(float force)
    {
        isCharging = true;

        // Durante a arrancada o player fica invulnerável
        if (playerHealth != null) playerHealth.AddInvulnerability(this);

        audioSource.PlayOneShot(runSound); // Toca o som de corrida

        // Define a direção da arrancada
        arrancadaDirection = transform.forward * force;

        if (animPlayer != null)
        {
            animPlayer.currentState = Player_AnimatorController.AnimState.Run;
        }
    }

    private void UpdateArrancadaMovement()
    {
        // Reduz a velocidade da arrancada gradualmente
        arrancadaDirection = Vector3.MoveTowards(arrancadaDirection, Vector3.zero, arrancadaDeceleration * Time.deltaTime);

        // Seta a velocidade da animação
        if (animPlayer != null && movement != null)
        {
            animPlayer.SetRunAnimationSpeed(arrancadaDirection.magnitude, movement.maxSpeed);
        }

        if (controller.isGrounded)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity -= (movement != null ? movement.gravity : 20f) * Time.deltaTime;
        }

        // Move o CharacterController manualmente
        Vector3 finalMotion = arrancadaDirection + Vector3.up * verticalVelocity;
        controller.Move(finalMotion * Time.deltaTime);

        float normalMaxSpeed = (movement != null) ? movement.maxSpeed : 8f;
        if (arrancadaDirection.magnitude <= normalMaxSpeed) // Se a velocidade da arrancada for menor que a velocidade normal do player, encerra o charge
        {
            EndCharge();
        }
    }

    private void EndCharge()
    {
        isCharging = false;

        // Fim da invulnerabilidade do Charge
        if (playerHealth != null) playerHealth.RemoveInvulnerability(this);

        audioSource.Stop(); // Para o som de corrida

        // Reativa o script Movement.cs para devolver o controle normal ao jogador
        if (movement != null)
        {
            movement.enabled = true;
        }
    }

    private void FillChangeColor()
    {
        if (sliderFillImage != null)
        {
            sliderFillImage.color = Color.Lerp(Color.green, Color.red, currentChargePercent);
        }
    }

    // Chamado automaticamente pela Unity quando o CharacterController colide com algo durante o Move()
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Colisão com Objetos Destruíveis no Charge
        if (isCharging && hit.gameObject.CompareTag(destructibleTag))
        {
            audioSource.PlayOneShot(deathEnemyClip); // Toca o som de destruição
            CameraShakeManager.Instance.TremerCam(impulseSource);
            Instantiate(partycleSystem, hit.transform.position, Quaternion.identity); 
            Destroy(hit.gameObject);
           
        }

        // Colisão com Inimigos
        if (!hit.gameObject.CompareTag("Enemy")) return;
        
        // O shake é só efeito visual: se não existir CameraShakeManager na cena, não pode travar a lógica de morte
        if (CameraShakeManager.Instance != null)
        {
            CameraShakeManager.Instance.TremerCam(impulseSource);
        }

        if (isCharging)
        {
            // Em Charge: quem morre é o INIMIGO
            audioSource.PlayOneShot(deathEnemyClip); // Toca o som de destruição
            Instantiate(partycleSystem, hit.transform.position, Quaternion.identity); 

            KeyEnemy keyEnemy = hit.gameObject.GetComponent<KeyEnemy>();

            if (keyEnemy != null)
            {
                keyEnemy.Die();
            }
            else
            {
                Destroy(hit.gameObject);
            }
        }
        else
        {
            // Fora do Charge: quem morre é o PLAYER (respeita invulnerabilidade de outras fontes)
            if (playerHealth != null) playerHealth.Kill(hit.gameObject);
        }
        

    }

    // Getters públicos
    public float GetChargePercent() => currentChargePercent;
    public float GetChargeForce() => currentChargeForce;
    public bool IsCharging() => isHoldingCharge;
}