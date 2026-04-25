using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Interactable Dimond;
    public bool haveDimond = false;
    public GameObject player;
    public GameObject[] Alarms;
    public bool GameOverDead = false;
    public bool GameOverAlive = false;
    private FSM fsm;
    public Vector3 LotusPos;
    public GameObject Lotus;
    void Awake()
    {
        if (Instance != null )
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fsm = GetComponent<FSM>();

    }

    // Update is called once per frame
    void Update()
    {
        if (GameOverAlive)
        {
            GameOverAlive = false;
            fsm.GoToWinScreen();
        }
        if (GameOverDead)
        {
            GameOverDead = false;
            fsm.GoToLooseScreen();
        }
    }
    public void GoToMenu() {
        fsm.GoToMenu();
    }
    public void ResetGame() {
        if (LotusPos != Vector3.zero|| Lotus != null)
        {
            Instantiate(Lotus, LotusPos, Quaternion.identity);
            LotusPos = Vector3.zero;
        }
        

            haveDimond = false;
        GameOverAlive = false;
        GameOverDead = false;
        
       
    }
}
