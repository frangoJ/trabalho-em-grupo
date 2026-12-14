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
    private Vector2 inputMovimento;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
        }
    }

    private void FixedUpdate()
    {
        Vector3 direcao = new Vector3(inputMovimento.x, 0f, inputMovimento.y);
        rb.linearVelocity = new Vector3(direcao.x * velocidade, rb.linearVelocity.y, direcao.z * velocidade);

        // Vira o robô para o lado que ele está andando
        if (direcao.sqrMagnitude > 0.01f)
        {
            transform.forward = direcao.normalized;
        }
    }

    private bool EstaNoChao()
    {
        return Physics.CheckSphere(peDoRobo.position, 0.25f, layerChao);
    }
}