using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Windows;

public class MBS_Player : MonoBehaviour
{
    public float damage = 10f;
    public float Health = 100;
    public float maxHealth = 100f;
    public Slider healthBar;
    private Vector2 lastDirection = Vector2.right;
    private Animator anim;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");

    private Vector2 input;
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = maxHealth;
        UpdateHealthBar();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        bool moving = input != Vector2.zero;
        anim.SetBool(IsMoving, moving);

        if (moving)
        {
            if (input.x != 0)
            {
                anim.SetFloat(MoveX, Mathf.Sign(input.x));
                anim.SetFloat(MoveY, 0f);
            }
            else
            {
                anim.SetFloat(MoveX, 0f);
                anim.SetFloat(MoveY, Mathf.Sign(input.y));
            }
        }

        MovementInput();
        Move();

        if (input != Vector2.zero)
        {
            lastDirection = input.normalized;
        }

        AttackInput();

    }
    private void MovementInput()
    {
        input = Vector2.zero;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;

        input = input.normalized;
    }

    private void Move()
    {
        transform.position += (Vector3)(input * speed * Time.deltaTime);
    }

    private void AttackInput()
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 origin = (Vector2)transform.position + lastDirection * 0.8f;
            Vector2 size = Vector2.one * 0.8f;
            RaycastHit2D[] hit = Physics2D.BoxCastAll(origin, size, 0f, Vector2.zero, 0f);

            for (int i = 0; i < hit.Length; i++)
            {
                GameObject hitObject = hit[i].transform.gameObject;

                if (hitObject == gameObject)
                {
                    continue;
                }

                Health_Mob health = hitObject.GetComponent<Health_Mob>();
                if (health != null)
                {
                    health.TakeDamage(damage);
                }
            }
        }
    }

    private void UpdateHealthBar()
    {
        healthBar.value = Health / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        Health = Mathf.Max(Health, 0f);
        UpdateHealthBar();

        if (Health <= 0f)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

}
