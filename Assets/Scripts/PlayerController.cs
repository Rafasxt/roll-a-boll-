// PlayerController.cs
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float speed = 20f;
    public Text countText;
    public AudioClip somDeColeta;

    // As variáveis para os limites do mapa voltam para cá
    public Vector2 limitesDeSpawnX = new Vector2(-9, 9);
    public Vector2 limitesDeSpawnZ = new Vector2(-9, 9);

    private Rigidbody m_Rigidbody;
    private AudioSource m_AudioSource;
    private Vector3 m_Movement;
    private int m_Count;

    void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Count = 0;

        m_AudioSource = GetComponent<AudioSource>();
        if (m_AudioSource == null)
        {
            m_AudioSource = gameObject.AddComponent<AudioSource>();
        }

        SetCountText();
    }

    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        m_Movement.Set(horizontal, 0f, vertical);
        m_Rigidbody.AddForce(m_Movement * speed);
    }

    // --- OnTriggerEnter reposicionar ---
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            // Toca o som
            if (somDeColeta != null)
            {
                m_AudioSource.PlayOneShot(somDeColeta);
            }

            // Incrementa a contagem e atualiza o texto
            m_Count++;
            SetCountText();

            // --- LÓGICA DE REPOSICIONAMENTO ---
            // Em vez de destruir, move a moeda para um novo lugar aleatório
            float novoX = Random.Range(limitesDeSpawnX.x, limitesDeSpawnX.y);
            float novoZ = Random.Range(limitesDeSpawnZ.x, limitesDeSpawnZ.y);
            other.gameObject.transform.position = new Vector3(novoX, 0.5f, novoZ);
        }
    }

    void SetCountText()
    {
        countText.text = "Moedas: " + m_Count.ToString();
    }

    public int GetScore()
    {
        return m_Count;
    }
}