
// ASSIGNMENT 4 GAME VERSION!!
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ForYou4: MonoBehaviour
{
    [SerializeField] GameObject postPrefab;
    // stores the posts, their labels and topics
    GameObject[] posts = new GameObject[3];
    TextMeshPro[] labels = new TextMeshPro[3];
    int[] postTopics = { 0, 1, 2 };
    string[] contentTopics = { "Travel", "Food", "Brainrot" };

    Color[] colors = {
        new Color(0.32f, 0.5f, 0.7f),
        new Color(0.85f, 0.55f, 0.3f),
        new Color(0.6f, 0.35f, 0.8f)
    };

    float attentionLvl = 50;
    float timeLeft = 45;
    int favTopic;
    int lastTopic = -1;

    TextMeshPro score;
    TextMeshPro reaction;
    TextMeshPro instructions;
    TextMeshPro endMessage;
    TextMeshPro menu;
    TextMeshPro title;
    GameObject attentionBar;
    GameObject barBackground;
    GameControls controls;

    void Start()
    {
        // connects to the game controls singleton
        controls = GameControls.Instance;

        // setting up  camera
        Camera.main.transform.position = new Vector3(0, 0, -10);
        Camera.main.transform.rotation = Quaternion.identity;
        Camera.main.orthographic = true;
        Camera.main.orthographicSize = 6.5f;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.08f, 0.08f, 0.12f);

        // randomly picks user's fav topic
        favTopic = Random.Range(0, contentTopics.Length);

        title = MakeText("FOR YOU", new Vector3(0, 5.7f, 0), 8);
        score = MakeText("", new Vector3(0, 3.8f, 0), 5);
        reaction = MakeText("Find out what the user likes!", new Vector3(0, -4.6f, 0), 5);
        instructions = MakeText("1, 2 or 3 to recommend | ESC to pause", new Vector3(0, -5.6f, 0), 4);

        // makes the attention bar
        barBackground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barBackground.transform.position = new Vector3(0, 4.7f, 0);
        barBackground.transform.localScale = new Vector3(6, 0.25f, 0.1f);
        barBackground.GetComponent<Renderer>().material.color = Color.gray;

        attentionBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        attentionBar.GetComponent<Renderer>().material.color = new Color(0.4f, 0.8f, 0.6f);
        UpdateBar();

        // makes 3 posts from the prefab
        for (int i = 0; i < posts.Length; i++)
        {
            posts[i] = Instantiate(postPrefab);
            posts[i].transform.position = new Vector3((i - 1) * 3.2f, 1.5f - i, 0);
            labels[i] = MakeText("", Vector3.zero, 5);
        }
        ShufflePosts();

        // start screen
        menu = MakeText("FOR YOU\n\nKeep them scrolling.\n\nYou are the algorithm.\nReach 100% attention before time runs out.\nAvoid repeating the same topic.\n\nPress SPACE to play", Vector3.zero, 5);
        ShowGame(false);
    }

    void Update()
    {
        // waits for player to start the game
        if (!controls.gameStarted)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                controls.StartGame();
                menu.gameObject.SetActive(false);
                ShowGame(true);
            }
            return;
        }

        if (controls.gameOver) // lets player restart after winning/losing
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
            return;
        }

        // esc key pauses/ resumes the game
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            controls.PauseGame();
            ShowGame(!controls.gamePaused);
            menu.text = "PAUSED\n\nPress ESC to resume";
            menu.gameObject.SetActive(controls.gamePaused);
        }

        // stops timer + posts while paused
        if (controls.gamePaused)
            return;

        // attention + time left go down over time
        attentionLvl -= Time.deltaTime;
        timeLeft -= Time.deltaTime;

        // moves each post at slightly diff speed
        for (int i = 0; i < posts.Length; i++)
        {
            float speed = 0.8f + i * 0.2f;
            posts[i].transform.position += Vector3.down * speed * Time.deltaTime;

            if (posts[i].transform.position.y < -2.5f)
            {
                ResetPost(i);
            }

            labels[i].transform.position = posts[i].transform.position + new Vector3(0, 0, -0.3f);
        }

        // keys for choosing a post
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                Recommend(0);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
                Recommend(1);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame)
                Recommend(2);
        }

        attentionLvl = Mathf.Clamp(attentionLvl, 0, 100);
        score.text = "Attention: " + Mathf.RoundToInt(attentionLvl) + "%     Time: " + Mathf.CeilToInt(timeLeft) + "s";
        UpdateBar();

        // checks if the player won or lost
        if (attentionLvl >= 100)
            EndGame("YOU WIN!\nUser stayed engaged. :)");
        else if (attentionLvl <= 0)
            EndGame("YOU LOSE!\nUser closed the app. :(");
        else if (timeLeft <= 0)
            EndGame("YOU LOSE!\nTime ran out. :(");
    }

    void ShufflePosts()
    {
        // switches the topics around without making duplicates
        for (int i = 0; i < postTopics.Length; i++)
        {
            int random = Random.Range(0, postTopics.Length);
            // swaps 2 topics using temp variable
            int temp = postTopics[i];
            postTopics[i] = postTopics[random];
            postTopics[random] = temp;
        }

        // updates the colors and labels
        for (int i = 0; i < posts.Length; i++)
        {
            posts[i].GetComponent<Renderer>().material.color = colors[postTopics[i]];
            labels[i].text = contentTopics[postTopics[i]] + "\n\n" + (i + 1);
            labels[i].transform.position = posts[i].transform.position + new Vector3(0, 0, -0.3f);
        }
    }

    void ResetPost(int i)
    {
        // moves post back to top
        posts[i].transform.position = new Vector3((i - 1) * 3.2f, 1.5f, 0);
    }

    void Recommend(int i)
    {
        int topic = postTopics[i];

        // user gets bored of seeing the same topic
        if (topic == lastTopic)
        {
            attentionLvl -= 5;
            reaction.text = "Too much " + contentTopics[topic] + "! -5";
            reaction.color = Color.red;
        }
        else if (topic == favTopic)
        {
            attentionLvl += 25;
            reaction.text = "User loved " + contentTopics[topic] + "! +25";
            reaction.color = Color.green;
        }
        else
        {
            attentionLvl -= 3;
            reaction.text = "User skipped " + contentTopics[topic] + ". -3";
            reaction.color = Color.red;
        }
        lastTopic = topic;
        ResetPost(i);
        ShufflePosts();
    }

    void UpdateBar()
    {
        // changes the width of bar based on attention
        float width = 6 * attentionLvl / 100;
        attentionBar.transform.localScale = new Vector3(width, 0.25f, 0.1f);
        attentionBar.transform.position = new Vector3(-3 + width / 2, 4.7f, -0.2f);
    }

    void ShowGame(bool show)
    {
        // shows or hides the game depending on its status
        for (int i = 0; i < posts.Length; i++)
        {
            posts[i].SetActive(show);
            labels[i].gameObject.SetActive(show);
        }

        title.gameObject.SetActive(show);
        score.gameObject.SetActive(show);
        reaction.gameObject.SetActive(show);
        instructions.gameObject.SetActive(show);
        attentionBar.SetActive(show);
        barBackground.SetActive(show);
    }

    void EndGame(string message)
    {
        // tells game controls that the game ended
        controls.EndGame();

        // hides the posts when game ends
        for (int i = 0; i < posts.Length; i++)
        {
            posts[i].SetActive(false);
            labels[i].gameObject.SetActive(false);
        }
        reaction.text = "";
        endMessage = MakeText(message, Vector3.zero, 7);
        instructions.text = "Press R to restart";
    }

    void RestartGame()
    {
        // resets game
        attentionLvl = 50;
        timeLeft = 45;
        lastTopic = -1;
        controls.StartGame();

        // picks a new favorite topic
        favTopic = Random.Range(0, contentTopics.Length);
        Destroy(endMessage.gameObject);

        // brings the posts back
        for (int i = 0; i < posts.Length; i++)
        {
            ResetPost(i);
        }
        ShufflePosts();
        ShowGame(true);
        UpdateBar();

        reaction.text = "Find out what the user likes!";
        reaction.color = Color.white;
        instructions.text = "1, 2 or 3 to recommend | ESC to pause";
    }


    // makes text for the game
    TextMeshPro MakeText(string words, Vector3 position, float size)
    {
        GameObject obj = new GameObject("Text");
        obj.transform.position = position;

        TextMeshPro text = obj.AddComponent<TextMeshPro>();
        text.text = words;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.rectTransform.sizeDelta = new Vector2(18, 3);
        return text;
    }
}
