using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("Slow-Motion & Scenario Settings")]
    [Range(0.05f, 1f)]
    public float slowMotionScale = 0.1f;
    public float decisionDuration = 4f;
    public float stunDurationAfterEscape = 3f;
    public float escapePushbackDistance = 1.8f;
    public float startupGraceDuration = 1.5f;
    public string scenarioName = "Home Intruder";

    public bool isDecisionActive => deciding;
    public bool isGameEnded => ended;

    private IntruderAI current;
    private float timeLeft;
    private float levelElapsedUnscaled;
    private bool deciding, ended, won;
    private string debriefNote = "";

    private readonly List<MonoBehaviour> frozen = new List<MonoBehaviour>();
    private float baseFixedDeltaTime;
    private GUIStyle big, sub, btn;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        baseFixedDeltaTime = Time.fixedDeltaTime > 0f ? Time.fixedDeltaTime : 0.02f;
        levelElapsedUnscaled = 0f;
        SetTimeScale(1f);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDestroy()
    {
        if (I == this)
        {
            SetTimeScale(1f);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = scale > 0f ? baseFixedDeltaTime * scale : baseFixedDeltaTime;
    }

    // Freezes or unfreezes the player's own gameplay scripts (movement, camera look)
    void SetPlayerControl(bool on)
    {
        if (!on)
        {
            frozen.Clear();
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                foreach (MonoBehaviour s in p.GetComponentsInChildren<MonoBehaviour>())
                {
                    if (s == null || !s.enabled) continue;
                    if (s == this) continue;

                    string ns = s.GetType().Namespace;
                    if (ns != null && ns.StartsWith("UnityEngine.")) continue;

                    s.enabled = false;
                    frozen.Add(s);
                }
            }
        }
        else
        {
            foreach (MonoBehaviour s in frozen)
            {
                if (s != null) s.enabled = true;
            }
            frozen.Clear();
        }
    }

    public void StartDecision(IntruderAI who)
    {
        if (deciding || ended) return;
        if (levelElapsedUnscaled < startupGraceDuration) return;

        current = who;
        deciding = true;
        timeLeft = decisionDuration;
        debriefNote = "";
        SetTimeScale(slowMotionScale);
        SetPlayerControl(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        levelElapsedUnscaled += Time.unscaledDeltaTime;

        if (ended)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (Input.GetKeyDown(KeyCode.R)) Restart();
            if (won && Input.GetKeyDown(KeyCode.N)) LoadNextScene();
            return;
        }

        if (!deciding) return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        timeLeft -= Time.unscaledDeltaTime;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.Alpha1)) Choose(0);
        else if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.Alpha2)) Choose(1);
        else if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.Alpha3)) Choose(2);
        else if (timeLeft <= 0f) Lose("Ran out of time during the threat decision.");
    }

    // 0 = Pull straight back (wrong)
    // 1 = Twist toward thumb gap and break away (correct)
    // 2 = Freeze and wait (wrong)
    public void Choose(int option)
    {
        if (!deciding || ended) return;

        deciding = false;
        SetTimeScale(1f);

        if (option == 1)
        {
            SetPlayerControl(true);
            debriefNote = "Twisting toward the thumb gap weakens the hold so you can break free.";

            if (current != null)
            {
                Vector3 awayDir = current.transform.position - transform.position;
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                {
                    awayDir = current.transform.position - p.transform.position;
                }
                awayDir.y = 0f;
                if (awayDir.sqrMagnitude > 0.001f)
                {
                    current.transform.position += awayDir.normalized * escapePushbackDistance;
                }
                current.Stun(stunDurationAfterEscape);
            }
        }
        else if (option == 0)
        {
            Lose("Pulling straight back pulls against the strongest part of a wrist grip.");
        }
        else
        {
            Lose("Freezing lets the threat keep control without creating distance.");
        }
    }

    public void Win(string note = "You reached safety and completed the scenario.")
    {
        if (ended) return;

        ended = true;
        won = true;
        deciding = false;
        debriefNote = note;
        SetTimeScale(1f);
        SetPlayerControl(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Lose(string note = "You were caught by the threat.")
    {
        if (ended) return;

        ended = true;
        won = false;
        deciding = false;
        debriefNote = note;
        SetTimeScale(1f);
        SetPlayerControl(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        SetTimeScale(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        SetTimeScale(1f);
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Restart();
        }
    }

    void EnsureStyles()
    {
        int titleSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.045f), 22, 44);
        int subSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.026f), 15, 26);
        int buttonSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.028f), 16, 28);

        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label);
            big.alignment = TextAnchor.MiddleCenter;
            big.fontStyle = FontStyle.Bold;
            big.normal.textColor = Color.white;
        }
        big.fontSize = titleSize;

        if (sub == null)
        {
            sub = new GUIStyle(GUI.skin.label);
            sub.alignment = TextAnchor.MiddleCenter;
            sub.wordWrap = true;
            sub.normal.textColor = Color.white;
        }
        sub.fontSize = subSize;

        if (btn == null)
        {
            btn = new GUIStyle(GUI.skin.button);
            btn.wordWrap = true;
        }
        btn.fontSize = buttonSize;
    }

    void OnGUI()
    {
        EnsureStyles();

        float w = Screen.width;
        float h = Screen.height;

        if (deciding)
        {
            GUI.Box(new Rect(w * 0.15f, h * 0.06f, w * 0.7f, h * 0.72f), "");
            GUI.Label(new Rect(w * 0.18f, h * 0.09f, w * 0.64f, h * 0.08f), "THREAT GRAB! CHOOSE FAST!", big);
            GUI.Label(new Rect(w * 0.18f, h * 0.17f, w * 0.64f, h * 0.06f), timeLeft.ToString("0.0") + "s  (Press A/1, B/2, or C/3)", sub);

            float btnW = w * 0.5f;
            float btnH = Mathf.Max(54f, h * 0.09f);
            float btnX = (w - btnW) * 0.5f;

            if (GUI.Button(new Rect(btnX, h * 0.28f, btnW, btnH), "A) Pull straight back", btn)) Choose(0);
            if (GUI.Button(new Rect(btnX, h * 0.40f, btnW, btnH), "B) Twist toward thumb gap, break away", btn)) Choose(1);
            if (GUI.Button(new Rect(btnX, h * 0.52f, btnW, btnH), "C) Freeze and wait", btn)) Choose(2);
        }
        else if (ended)
        {
            GUI.Box(new Rect(w * 0.15f, h * 0.18f, w * 0.7f, h * 0.58f), "");
            GUI.Label(new Rect(w * 0.18f, h * 0.22f, w * 0.64f, h * 0.09f), won ? "YOU ESCAPED!" : "YOU WERE CAUGHT!", big);
            GUI.Label(new Rect(w * 0.2f, h * 0.32f, w * 0.6f, h * 0.12f), debriefNote, sub);

            float btnW = w * 0.32f;
            float btnH = Mathf.Max(54f, h * 0.085f);
            float btnX = (w - btnW) * 0.5f;

            if (GUI.Button(new Rect(btnX, h * 0.48f, btnW, btnH), "Restart (Press R)", btn)) Restart();

            if (won && SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings)
            {
                if (GUI.Button(new Rect(btnX, h * 0.59f, btnW, btnH), "Next Scenario (Press N)", btn)) LoadNextScene();
            }
        }
    }
}