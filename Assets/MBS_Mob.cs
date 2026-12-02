using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{

    public float speed = 1.0f;
    public int damage = 1;
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");

    private Animator anim;

    private MBS_Player player = null;
    private Rigidbody2D EnemyRigidbody = null;
    private Vector2 direction;


    private void Awake()
    {
        EnemyRigidbody = GetComponent<Rigidbody2D>();
        player = FindAnyObjectByType<MBS_Player>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {

        direction = Vector2.zero;

        Vector2 playerDirection = (player.transform.position - transform.position).normalized;

        EnemyRigidbody.MovePosition(EnemyRigidbody.position + playerDirection * (speed * Time.fixedDeltaTime));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        {
            if (collision.gameObject == player.gameObject)
            {
                player.TakeDamage(20);
                Destroy(gameObject);

            }
        }
    }

}

