using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class RoboMovimento3D : MonoBehaviour
{
    [SerializeField] private float velocidade = 7f;
    [SerializeField] private float forcaPulo = 7f;
    [SerializeField] private LayerMask layerChao;
    [SerializeField] private Transform peDoRobo;

    private Rigidbody rb;
    private Animator anim;
    private Vector2 inputMovimento;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    // Conecte à ação "Move" no PlayerInput
    public void OnMove(InputAction.CallbackContext context)
    {
        inputMovimento = context.ReadValue<Vector2>();
    }

    // Conecte à ação "Jump" no PlayerInput
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && EstaNoChao())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, forcaPulo, rb.linearVelocity.z);

            if (anim != null)
            {
                anim.SetTrigger("Pular");
            }
        }
    }

    private void Update()
    {
        // Atualiza o Animator no Update com suavização (dampTime) para eliminar qualquer engasgo/mancada
        if (anim != null)
        {
            float alvoVelocidade = inputMovimento.sqrMagnitude > 0.01f ? velocidade : 0f;
            anim.SetFloat("Velocidade", alvoVelocidade, 0.1f, Time.deltaTime);
            anim.SetBool("NoChao", EstaNoChao());
        }
    }

    private void FixedUpdate()
    {
        Vector3 direcao = CalcularDirecaoRelativaCamera();

        rb.linearVelocity = new Vector3(direcao.x * velocidade, rb.linearVelocity.y, direcao.z * velocidade);

        // Vira o robô para a direção do movimento
        if (direcao.sqrMagnitude > 0.01f)
        {
            transform.forward = direcao;
        }
    }

    private Vector3 CalcularDirecaoRelativaCamera()
    {
        if (inputMovimento.sqrMagnitude < 0.001f)
        {
            return Vector3.zero;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            return new Vector3(inputMovimento.x, 0f, inputMovimento.y).normalized;
        }

        // Projeta frente e direita da câmera no chão (Y = 0) para ignorar a inclinação vertical da câmera
        Vector3 frenteCam = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        Vector3 direitaCam = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;

        Vector3 direcao = frenteCam * inputMovimento.y + direitaCam * inputMovimento.x;
        return direcao.sqrMagnitude > 1f ? direcao.normalized : direcao;
    }

    private bool EstaNoChao()
    {
        if (peDoRobo == null) return true;
        return Physics.CheckSphere(peDoRobo.position, 0.25f, layerChao);
    }
}