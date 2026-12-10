using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // declaramos as variáveis
    Health Health; // componente de vida
    [SerializeField] private float speed = 0.5f; // velocidade de movimento
    [SerializeField] private float jumpForce = 0.5f; // força do pulo
    [SerializeField] private float jumpOffset = 0.5f; // deslocamento do pulo
    [SerializeField] private Transform groundColl; // ponto de contato com o chão
    [SerializeField] private LayerMask[] groundMask; // camadas do chão
    private bool isGrounded; // estamos no chão?
    private bool isMoveUp; // estamos em movimento?

    public AudioSource soundKnight; // som do golpe da espada
    public AudioSource soundBow; // som da flecha

    private Animator anim; // componente Animator do objeto
    private Rigidbody2D rb;  // Rigidbody2D do objeto

    private Vector2 dir; // direção

    public bool Knight; // usa espada ou arco
    public Transform shotPos; // ponto de spawn da flecha
    public GameObject Bullet; // flecha
    [SerializeField]
    private float cooldowntime = 0; // tempo de recarga
    private float nextfire = 0; // próximo disparo

    // método chamado na criação da instância do objeto, mesmo se ele ainda não estiver ativo na cena
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); // inicializa o Rigidbody2D do objeto
        anim = GetComponent<Animator>(); // inicializa o componente Animator do objeto
        Health = GetComponent<Health>(); // inicializa o componente Health do objeto
    }

    // método chamado com intervalo fixo de tempo, independente da taxa de quadros
    private void FixedUpdate()
    {
        Move(); // chama o método de movimento
        isGrounded = Physics2D.OverlapCircle(groundColl.position, jumpOffset, groundMask[0]); // verifica se estamos no chão
        isMoveUp = Physics2D.OverlapCircle(groundColl.position, jumpOffset, groundMask[1]); // verifica se estamos em movimento vertical
    }

    // método executado a cada quadro
    private void Update()
    {
        if ((UiManager.play)) // se o nível estiver iniciado
        {
            MoveController(); // chama o controlador de movimento
            if (Knight) // se estivermos com espada
            {
                AttackKnight(); // chama o método de ataque com espada
            }
            else // caso contrário
            {
                AttackBow(); // chama o método de ataque com arco
            }
        }
    }

    // método executado ao colidir com o collider de outro objeto
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ( collision.CompareTag("Weapon")) // se o collider do objeto atingido tiver a tag Weapon
        {
            Health.TakeDamage(1); // aplica dano
        }
    }

    // método de controle do movimento do personagem
    private void MoveController()
    {
        dir.x = Input.GetAxis("Horizontal")* speed; // altera os valores na horizontal
        anim.SetBool("run", dir != Vector2.zero); // chama a animação de corrida

        dir.y =  Input.GetAxis("Vertical") * speed; // altera os valores na vertical

        if (Input.GetKeyDown(KeyCode.Space)) Jump(); // chama o método de pulo ao pressionar espaço
    }

    // método de rotação do personagem
    private void Flip()
    {
        if (dir.x < 0) // se a direção em x for menor que 0
        {
            transform.localScale = new Vector2(-1.5f, 1.5f); // vira o personagem

            Vector3 rotate = shotPos.transform.eulerAngles; 
            rotate.y = 180;
            shotPos.transform.rotation = Quaternion.Euler(rotate); // gira o ponto de spawn da flecha
        }
        else if (dir.x > 0) // se a direção em x for maior que 0
        {
            transform.localScale = new Vector2(1.5f, 1.5f); // vira o personagem

            Vector3 rotate = shotPos.transform.eulerAngles;
            rotate.y = 0;
            shotPos.transform.rotation = Quaternion.Euler(rotate); // gira o ponto de spawn da flecha

        } 
    }

    // método de controle da espada
    private void AttackKnight()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)) // se o botão esquerdo do mouse foi pressionado
        {
            anim.SetTrigger("attack"); // reproduz a animação de ataque
            soundKnight.Play(); // reproduz o som da espada
        }
    }

    // método de controle do arco
    private void AttackBow()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)) // se o botão esquerdo do mouse foi pressionado
        {
            if (Time.time > nextfire) // verifica se já passou o tempo do último disparo
            {
               Instantiate(Bullet, shotPos.transform.position, shotPos.transform.rotation); // gera a flecha
               nextfire = Time.time + cooldowntime; // define o próximo momento de disparo
               soundBow.Play(); // reproduz o som do arco
            }
        }
    }

    // método que altera a posição do personagem
    private void Move()
    {
        if (isMoveUp) // se estivermos em movimento
            rb.linearVelocity = new Vector2(dir.x, dir.y); // altera para a nova posição
        else
            rb.linearVelocity = new Vector2(dir.x , rb.linearVelocity.y); // altera apenas a posição no eixo x
        Flip(); // chama o método de rotação
    }

    // método de pulo do personagem
    private void Jump()
    {
        if(isGrounded) // se estivermos no chão
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // dá impulso para cima
    }

    // método de troca de arma
    public void BowClick()
    {
        Knight = !Knight; // alterna a arma
    }
}
