using UnityEngine;
using UnityEngine.AI;

public class AIBehavior : MonoBehaviour
{
    private NavMeshAgent agente;
    private Animator animator;

    public Transform alvoJogador;
    public float distanciaDetecao = 10f;

    public float raioPatrulha = 15f;
    public float tempoEsperaWander = 3f;
    private float cronometroWander;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (alvoJogador == null)
        {
            GameObject jogadorObjeto = GameObject.Find("Player");
            if (jogadorObjeto != null) alvoJogador = jogadorObjeto.transform;
        }
        cronometroWander = tempoEsperaWander;
    }

    // Update is called once per frame
    void Update()
    {
        if (alvoJogador == null) return;

        if (!agente.isActiveAndEnabled || !agente.isOnNavMesh) return;

        float distanciaAoJogador = Vector3.Distance(transform.position, alvoJogador.position);

        if (distanciaAoJogador <= distanciaDetecao)
        {
            animator.SetBool("estaAlerta", true);

            Vector3 direcaoParaJogador = (alvoJogador.position - transform.position).normalized;
            direcaoParaJogador.y = 0;
            float anguloParaJogador = Vector3.Angle(transform.forward, direcaoParaJogador);

            if (anguloParaJogador > 20f)
            {
                agente.speed = 0f;
                VirarParaOAlvo(direcaoParaJogador);
            }
            else
            {
                agente.speed = 4f;
                agente.SetDestination(alvoJogador.position);
            }
        }
        else  
        {
            agente.speed = 2f;
            animator.SetBool("estaAlerta", false); 
            LógicaWander();
        }

        Vector3 velocidadeLocal = transform.InverseTransformDirection(agente.velocity);

        float xBlend = agente.speed == 0 ? (Vector3.Dot(transform.right, (alvoJogador.position - transform.position).normalized)) : (velocidadeLocal.x / agente.speed);
        float yBlend = agente.speed == 0 ? 0f : (velocidadeLocal.z / agente.speed);

        animator.SetFloat("BlendX", Mathf.Clamp(xBlend, -1f, 1f));
        animator.SetFloat("BlendY", Mathf.Clamp(yBlend, -1f, 1f));
    }

    void VirarParaOAlvo(Vector3 direcao)
    {
        if (direcao == Vector3.zero) return;
        Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, Time.deltaTime * 5f);
    }

    void LógicaWander()
    {
        if (!agente.isOnNavMesh || !agente.hasPath)
        {
            cronometroWander += Time.deltaTime;
            if (cronometroWander >= tempoEsperaWander)
            {
                EscolherNovoPontoAleatorio();
            }
            return;
        }
        cronometroWander += Time.deltaTime;

        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.5f)
        {
            if (cronometroWander >= tempoEsperaWander)
            {
                EscolherNovoPontoAleatorio();
            }
        }
    }

    void EscolherNovoPontoAleatorio()
    {
        Vector3 direcaoAleatoria = Random.insideUnitSphere * raioPatrulha + transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(direcaoAleatoria, out hit, raioPatrulha, 1))
        {
            agente.SetDestination(hit.position);
        }
        cronometroWander = 0f;
    }

}
