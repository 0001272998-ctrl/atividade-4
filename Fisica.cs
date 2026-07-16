using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class ControleEco : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] private float velocidade = 5f;
    private float horizontal;

    // Exercício 4: Referência privada para o Rigidbody2D
    private Rigidbody2D rb;

    void Start()
    {
        // Exercício 4: Associação do componente no Start
        rb = GetComponent<Rigidbody2D>();

        // Exercício 1: Alterando a escala da gravidade para 2.5
        rb.gravityScale = 2.5f;

        // Exercício 10: Ativando a opção Freeze Rotation Z via código
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // Captura o input para o cálculo de velocidade
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    // Exercício 3: Toda a lógica de velocidade e física movida para o FixedUpdate()
    void FixedUpdate()
    {
        /* * Resposta Exercício 3: O FixedUpdate() roda em intervalos de tempo fixos (padrão 0.02s),
         * sincronizado com o motor de física. Mover a física para cá evita o efeito "jittering" 
         * (trepidação visual) que ocorre no Update(), pois o Update depende da taxa de quadros (FPS) 
         * flutuante do computador.
         */

        // Exercício 4: Movimento Físico Oficial substituindo o transform.Translate
        rb.velocity = new Vector2(horizontal * velocidade, rb.velocity.y);
    }

    // Exercício 11: Sistema de Dano (Hard Collision)
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Inimigo"))
        {
            Debug.Log("Eco sofreu impacto físico!");
        }
    }

    // Exercício 13: Coleta de Sementes (Trigger)
    private void OnTriggerEnter2D(Collider2D area)
    {
        if (area.CompareTag("Semente"))
        {
            Debug.Log("+10 Pontos");
            Destroy(area.gameObject);
        }
    }

    // Exercício 14: Área de Cura Contínua (Trigger Stay)
    private void OnTriggerStay2D(Collider2D area)
    {
        if (area.CompareTag("Agua"))
        {
            Debug.Log("Recuperando energia...");
        }
    }

    // Exercício 15: Fuga da Armadilha (Trigger Exit)
    private void OnTriggerExit2D(Collider2D area)
    {
        if (area.CompareTag("Agua"))
        {
            Debug.Log("Fora da água. Energia estabilizada.");
        }
    }
}