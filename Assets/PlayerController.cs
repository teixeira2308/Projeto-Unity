using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction m_moveAction, m_lookAction, m_jumpAction, m_sprintAction;
    private Vector2 m_moveVal, m_lookVal;

    public float walkSpeed = 6f;
    public float sprintSpeed = 12f;
    public float turnSpeed = 150.0f;
    public float verticalLookSpeed = 150f;

    public Animator animadorBracos;
    public Animator animadorSombra;

    public float jumpForce = 7.0f;
    public float gravityMultiplier = 2.5f;

    public Transform cameraTransform;
    private Rigidbody RB;

    private float comboSpeed;
    private float rotacaoX = 0f;
    private bool estaNoChao;

    void Awake()
    {
        m_moveAction = InputSystem.actions.FindAction("Move");
        m_lookAction = InputSystem.actions.FindAction("Look");
        m_jumpAction = InputSystem.actions.FindAction("Jump");
        m_sprintAction = InputSystem.actions.FindAction("Sprint");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody>();
        RB.interpolation = RigidbodyInterpolation.Interpolate;
    }

    // Update is called once per frame
    void Update()
    {
        m_lookVal = m_lookAction.ReadValue<Vector2>();

        float mouseY = m_lookVal.y * verticalLookSpeed * Time.deltaTime;
        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);

        float mouseX = m_lookVal.x * turnSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        if (m_sprintAction != null && m_sprintAction.IsPressed())
        {
            comboSpeed = sprintSpeed;
        }
        else
        {
            comboSpeed = walkSpeed;
        }

        if (m_jumpAction != null && m_jumpAction.WasPressedThisFrame() && estaNoChao)
        {
            RB.linearVelocity = new Vector3(RB.linearVelocity.x, jumpForce, RB.linearVelocity.z);
            estaNoChao = false;
        }

        if (animadorBracos != null)
        {
            Vector2 inputMovimento = m_moveAction.ReadValue<Vector2>();
            bool estaAMoverSe = inputMovimento.magnitude > 0.1f;

            float valorVelocidadeAnimator = 0f;

            if (estaAMoverSe)
            {
                if (comboSpeed == sprintSpeed)
                {
                    valorVelocidadeAnimator = 2f;
                }
                else
                {
                    valorVelocidadeAnimator = 1f;
                }
            }

            animadorBracos.SetFloat("Velocidade", valorVelocidadeAnimator);
            animadorSombra.SetFloat("Velocidade", valorVelocidadeAnimator);
        }
    }
    

    void FixedUpdate()
    {
        Vector2 moveInput = m_moveAction.ReadValue<Vector2>() * comboSpeed;
        Vector3 direcaoFinal = transform.forward * moveInput.y + transform.right * moveInput.x;

        RB.linearVelocity = new Vector3(direcaoFinal.x, RB.linearVelocity.y, direcaoFinal.z);

        RB.angularVelocity = Vector3.zero;

        if (!estaNoChao)
        {
            RB.AddForce(Vector3.up * Physics.gravity.y * (gravityMultiplier - 1f), ForceMode.Acceleration);

        }
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.6f)
            {
                estaNoChao = true;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        estaNoChao = false;
    }
}
