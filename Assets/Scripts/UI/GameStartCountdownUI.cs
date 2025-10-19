using TMPro;
using UnityEngine;

public class GameStartCountdownUI : MonoBehaviour {

    private const string NUMBER_POP = "NumberPop";

    [SerializeField] private TextMeshProUGUI countdownwText;


    private Animator animator;
    private int privousCountNumber;


    private void Awake() {
        animator = GetComponent<Animator>();
    }


    private void Start() {
        GameManager.Instance.OnStateChange += GameManager_OnStateChange;
        Hide();
    }

    private void GameManager_OnStateChange(object sender, System.EventArgs e) {
        if (GameManager.Instance.IsCountdownToStartActive()) {
            Show();
        }
        else {
            Hide();
        }
    }

    private void Update() {
        int countdownNumber=Mathf.CeilToInt(GameManager .Instance .GetTheCountToStartTimer ());
        countdownwText.text = countdownNumber.ToString();

        if(privousCountNumber !=countdownNumber) {
            privousCountNumber = countdownNumber;
            animator.SetTrigger(NUMBER_POP);
            SoundManager.Instance.PlayCountdownSound();
        }
    }


    private void Hide() {
        gameObject.SetActive(false);
    }

    private void Show() {
        gameObject.SetActive(true);
    }



}

