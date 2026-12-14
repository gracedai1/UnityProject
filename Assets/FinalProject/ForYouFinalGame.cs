
// FINAL PROJECT GAME VERSION!!
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ForYouFinalGame : MonoBehaviour
{
    [SerializeField] GameObject postPrefab;

    // stores the posts, labels and topics
    GameObject[] posts = new GameObject[3];
    TextMeshPro[] labels = new TextMeshPro[3];
    int[] postTopics = { -1, -1, -1 };

    string[] contentTopics = {
        "Asia Travel",
        "Food & Recipes",
        "Brainrot",
        "Music & DJing",
        "Gaming",
        "CS & Tech Satire",
        "Climbing & Hiking",
        "Fashion & Thrifting",
        "Chicago & Local Events",
        "Animals & Cute Content",
        "Productivity & Study",
        "Career & Internships",
        "Gym & Fitness",
        "Skincare & Beauty",
        "Crafts & DIY",
        "Design & Architecture",
        "Product Finds",
        "Anime & Manga"
    };

    string[] topicDescriptions = {
        "Travel vlogs, places to visit and trip itineraries",
        "Recipes, restaurant recs and food reviews",
        "Random memes, chronically online humor and internet trends",
        "Music recs, DJ sets, concerts and festivals",
        "Gameplay clips, edits and game recs",
        "Programming memes, CS humor and tech satire",
        "Bouldering, hiking trails and outdoor adventures",
        "Outfit inspo, thrift finds and styling ideas",
        "Cool spots, events and things to do in Chicago",
        "Cute animal videos and wholesome content",
        "Study vlogs, college life, routines and productivity tips",
        "Internship advice, job hunting and career tips",
        "Workout routines, gym content and fitness tips",
        "Skincare recs, makeup and hair tutorials",
        "Sewing projects, jewelry making, ceramics and other creative projects",
        "Room decor inspo, interiors and cool architecture",
        "Tech, gadgets, accessories and product recs",
        "Anime clips, edits and manga recs"
    };

    // colors for each content topic
    Color[] colors = {
        new Color(0.26f, 0.43f, 0.61f),
        new Color(0.68f, 0.44f, 0.26f),
        new Color(0.47f, 0.32f, 0.66f),
        new Color(0.64f, 0.30f, 0.47f),
        new Color(0.22f, 0.43f, 0.40f),
        new Color(0.27f, 0.33f, 0.47f),
        new Color(0.33f, 0.48f, 0.27f),
        new Color(0.59f, 0.44f, 0.31f),
        new Color(0.29f, 0.42f, 0.57f),
        new Color(0.64f, 0.49f, 0.26f),
        new Color(0.32f, 0.44f, 0.51f),
        new Color(0.40f, 0.39f, 0.56f),
        new Color(0.64f, 0.30f, 0.31f),
        new Color(0.69f, 0.42f, 0.57f),
        new Color(0.51f, 0.46f, 0.25f),
        new Color(0.38f, 0.49f, 0.47f),
        new Color(0.54f, 0.44f, 0.36f),
        new Color(0.46f, 0.36f, 0.62f)
    };

    string[] userTypes = {
        "The Tech Nerd",
        "The Creative",
        "The Explorer",
        "The Academic Weapon",
        "The Chronically Online",
        "The Pinterest Boarder"
    };

    string[] userDescriptions = {
        "Into programming, gaming, anime and cool tech finds.",
        "Enjoys making things, discovering music and finding inspiration for creative projects.",
        "Loves traveling, trying new food, being outdoors and exploring new places.",
        "Interested in studying, productivity, career advice and self-improvement.",
        "Mostly scrolls for entertainment, memes and internet culture.",
        "Loves outfit inspo, skincare, room decor and finding things to add to their wishlist."
    };




    // each row stores a user type's 4 main interests. numbers correspond to the contentTopics array
    int[,] favTopics = {
        { 5, 4, 17, 16 },
        { 14, 15, 3, 7 },
        { 0, 6, 8, 1 },
        { 10, 11, 5, 12 },
        { 2, 9, 17, 4 },
        { 13, 7, 15, 16 }
    };
    int[] userInterests = new int[18];
    int[] startingInterests = new int[18];
    int[] recentTopics = { -1, -1, -1 };
    float attentionLvl = 50;
    float frustrationLvl = 0;
    float timeLeft = 60;
    float cooldown = 0;
    int userType;
    int postsSent = 0;
    int guidePage = 0;

    TextMeshPro title;
    TextMeshPro score;
    TextMeshPro reaction;
    TextMeshPro instructions;
    TextMeshPro menu;

    // stores both bars and their backgrounds
    GameObject[] bars = new GameObject[2];
    GameObject[] barBackgrounds = new GameObject[2];

    FinalGameControls controls;

    void Start()
    {
        // connects to the game controls singleton
        controls = FinalGameControls.Instance;

        // setting up camera
        Camera.main.transform.position = new Vector3(0, 0, -10);
        Camera.main.transform.rotation = Quaternion.identity;
        Camera.main.orthographic = true;
        Camera.main.orthographicSize = 6.5f;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.08f, 0.08f, 0.12f);

        title = MakeText("<b>FOR YOU</b>", new Vector3(0, 5.8f, 0), 8);
        score = MakeText("", new Vector3(0, 4.85f, 0), 3.5f);
        reaction = MakeText("", new Vector3(0, -4.85f, 0), 4);
        instructions = MakeText("1 / 2 / 3 to recommend | ESC to pause", new Vector3(0, -5.8f, 0), 3.5f);

        // makes the attention and frustration bars
        for (int i = 0; i < bars.Length; i++)
        {
            float x = -2.8f + i * 5.6f;
            barBackgrounds[i] = MakeBar(x, new Color(0.25f, 0.25f, 0.3f));
            bars[i] = MakeBar(x, Color.white);
        }
        bars[0].GetComponent<Renderer>().material.color = new Color(0.4f, 0.8f, 0.6f);
        bars[1].GetComponent<Renderer>().material.color = new Color(0.85f, 0.35f, 0.4f);

        // makes 3 posts from the prefab
        for (int i = 0; i < posts.Length; i++)
        {
            posts[i] = Instantiate(postPrefab);
            labels[i] = MakeText("", Vector3.zero, 3.5f);
            labels[i].rectTransform.sizeDelta = new Vector2(2.3f, 3);
        }
        // reuses this text object for all menus
        menu = MakeText("", Vector3.zero, 4);
        menu.rectTransform.sizeDelta = new Vector2(15, 11);

        ShowGame(false);
        ShowMainMenu();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;
        if (!controls.gameStarted)  // waits for player to start the game
        {
            MenuInput();
            return;
        }
        if (controls.gameOver)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
                RestartGame();
            else if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                controls.gameStarted = false;
                ShowMainMenu();
            }
            return;
        }

        // esc key pauses/resumes the game
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            controls.PauseGame();
            ShowGame(!controls.gamePaused);
            if (controls.gamePaused)
                ShowMenu("<b>PAUSED</b>\n\nPress ESC to resume", 5);
        }

        if (controls.gamePaused)
            return;

        // attention and time go down over time
        attentionLvl -= Time.deltaTime;
        timeLeft -= Time.deltaTime;
        cooldown -= Time.deltaTime;

        // posts move faster as time goes on
        for (int i = 0; i < posts.Length; i++)
        {
            float speed = 0.8f + i * 0.2f + (60 - timeLeft) * 0.025f;
            posts[i].transform.position += Vector3.down * speed * Time.deltaTime;
            if (posts[i].transform.position.y < -2.5f)
                ResetPost(i);
            labels[i].transform.position = posts[i].transform.position + new Vector3(0, 0, -0.3f);
        }

        // short cooldown so player cant just spam recommendations
        if (cooldown <= 0)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
                Recommend(0);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame)
                Recommend(1);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame)
                Recommend(2);
        }

        attentionLvl = Mathf.Clamp(attentionLvl, 0, 100);
        frustrationLvl = Mathf.Clamp(frustrationLvl, 0, 100);
        timeLeft = Mathf.Max(timeLeft, 0);
        UpdateScore();

        // checks if the player won or lost
        if (frustrationLvl >= 100)
            EndGame("YOU LOSE!", "User got frustrated and closed the app >:/");
        else if (attentionLvl <= 0)
            EndGame("YOU LOSE!", "User lost interest :/");
        else if (attentionLvl >= 100)
            EndGame("YOU WIN!", "You kept them scrolling :)");
        else if (timeLeft <= 0)
            EndGame("YOU LOSE!", "Time ran out :(");
    }

    void PickUser()
    {
        userType = Random.Range(0, userTypes.Length); // randomly picks a user type
        for (int i = 0; i < userInterests.Length; i++) { // gives each topic a starting interest level
            userInterests[i] = Random.Range(20, 41);
        }
        for (int i = 0; i < 4; i++) {// gives higher interest levels to their fav topics
            userInterests[favTopics[userType, i]] = 90 - i * 5;
        }
        for (int i = 0; i < userInterests.Length; i++) { // saves their original interests for the end report
            startingInterests[i] = userInterests[i];
        }
    }

    void ResetPost(int i)
    {
        int topic = Random.Range(0, contentTopics.Length);
        if (Random.Range(0, 2) == 0)  // sometimes favors topics the user is more interested in
        {
            for (int j = 0; j < 3; j++)
            {
                int otherTopic = Random.Range(0, contentTopics.Length);
                if (userInterests[otherTopic] > userInterests[topic])
                    topic = otherTopic;
            }
        }

        // makes sure there arent duplicate topics
        while (topic == postTopics[0] ||
               topic == postTopics[1] ||
               topic == postTopics[2])
        {
            topic = Random.Range(0, contentTopics.Length);
        }
        postTopics[i] = topic;

        // moves post back to top and changes its content
        posts[i].transform.position = new Vector3((i - 1) * 3.2f, 1.5f, 0);
        posts[i].GetComponent<Renderer>().material.color = colors[topic];

        labels[i].text = "<b>" + contentTopics[topic] + "</b>\n\n" + (i + 1);
        labels[i].transform.position =
            posts[i].transform.position + new Vector3(0, 0, -0.3f);
    }

    void Recommend(int i)
    {
        int topic = postTopics[i];
        int interest = userInterests[topic];

        postsSent++;
        cooldown = 0.8f;

        // checks if the user has seen this topic recently
        bool repeated = false;
        for (int j = 0; j < recentTopics.Length; j++)
        {
            if (topic == recentTopics[j])
                repeated = true;
        }

        // user gets frustrated by repetitive content
        if (repeated) {
            attentionLvl -= 5;
            frustrationLvl += 20;
            reaction.text = "Too much " + contentTopics[topic] + "! -5";
            reaction.color = new Color(1f, 0.45f, 0.48f);
        }
        else if (interest >= 70) {
            attentionLvl += 12;
            frustrationLvl -= 5;
            reaction.text = "User loved " + contentTopics[topic] + "! +12";
            reaction.color = new Color(0.45f, 0.9f, 0.68f);
        }
        else if (interest >= 45) {
            attentionLvl += 5;
            frustrationLvl -= 3;
            reaction.text = "User liked " + contentTopics[topic] + ". +5";
            reaction.color = new Color(0.7f, 0.85f, 0.65f);
        }
        else {
            attentionLvl -= 4;
            frustrationLvl += 5;
            reaction.text = "User skipped " + contentTopics[topic] + ". -4";
            reaction.color = new Color(1f, 0.65f, 0.45f);
        }

        // interests change based on what the user sees
        for (int j = 0; j < userInterests.Length; j++) {
            if (j == topic)
                userInterests[j] = Mathf.Min(userInterests[j] + 8, 100);
            else
                userInterests[j] = Mathf.Max(userInterests[j] - 1, 0);
        }

        reaction.text += "\n<size=80%>Interest: " + interest + "% -> " + userInterests[topic] + "%</size>";

        // remembers the last 3 recommended topics
        recentTopics[2] = recentTopics[1];
        recentTopics[1] = recentTopics[0];
        recentTopics[0] = topic;
        ResetPost(i);
    }

    GameObject MakeBar(float x, Color color) {
        // makes a cube for the bar
        GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.transform.position = new Vector3(x, 4, 0);
        bar.transform.localScale = new Vector3(4.5f, 0.25f, 0.1f);
        bar.GetComponent<Renderer>().material.color = color;
        return bar;
    }

    void UpdateBar(int i, float level) {
        // changes width of the bar based on its level
        float width = 4.5f * level / 100;
        float x = barBackgrounds[i].transform.position.x;
        bars[i].transform.localScale = new Vector3(width, 0.25f, 0.1f);
        bars[i].transform.position = new Vector3(x - 2.25f + width / 2, 4, -0.2f);
    }

    void UpdateScore() {
        score.text = "Time: " + Mathf.CeilToInt(timeLeft) + "s     |     Posts sent: " + postsSent + "\n" + "Attention: " + Mathf.RoundToInt(attentionLvl) + "%          Frustration: " + Mathf.RoundToInt(frustrationLvl) + "%";
        UpdateBar(0, attentionLvl);
        UpdateBar(1, frustrationLvl);
    }

    void ShowGame(bool show) {
        // shows or hides the gameplay objects
        for (int i = 0; i < posts.Length; i++) {
            posts[i].SetActive(show);
            labels[i].gameObject.SetActive(show);
        }
        for (int i = 0; i < bars.Length; i++) {
            bars[i].SetActive(show);
            barBackgrounds[i].SetActive(show);
        }
        title.gameObject.SetActive(show);
        score.gameObject.SetActive(show);
        reaction.gameObject.SetActive(show);
        instructions.gameObject.SetActive(show);
        menu.gameObject.SetActive(!show);
    }

    // reuses the same text object for all menus
    void ShowMenu(string words, float size) {
        menu.text = words;
        menu.fontSize = size;
        menu.gameObject.SetActive(true);
    }

    void ShowMainMenu() {
        guidePage = 0;
        ShowGame(false);

        ShowMenu(
            "<size=180%><b>FOR YOU</b></size>\n" +
            "Keep them scrolling.\n\n" +
            "You are the algorithm behind someone's For You page\n\n" +
            "Figure out what they like and keep them scrolling,\n" +
            "Your recommendations will gradually change their interests,\n" +
            "But too much of the same thing will frustrate them.\n\n" +
            "<color=#80D5AB>Reach 100% attention in 60 seconds.</color>\n" +
            "Don't let frustration reach 100%.\n\n" +
            "SPACE to play\n" +
            "U for user guide | C for content guide", 4);
    }

    void MenuInput()
    {
        // keys for navigating the menus
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            ShowMainMenu();
        else if (Keyboard.current.spaceKey.wasPressedThisFrame && guidePage == 0)
            RestartGame();
        else if (Keyboard.current.uKey.wasPressedThisFrame) {
            guidePage = 1;
            ShowGuide();
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame){
            guidePage = 3;
            ShowGuide();
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame && (guidePage == 1 || guidePage == 3)) {
            guidePage++;
            ShowGuide();
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame && (guidePage == 2 || guidePage == 4)) {
            guidePage--;
            ShowGuide();
        }
    }

    void ShowGuide() {
        string words = "";
        int page;

        // shows 3 user types per page
        if (guidePage <= 2) {
            words = "<size=150%><b>MEET YOUR USERS</b></size>\n\n";
            int firstUser = (guidePage - 1) * 3;
            page = guidePage;

            for (int i = firstUser; i < firstUser + 3; i++)
            {
                words += "<color=#B0BDE7><b>" + userTypes[i] + "</b></color>\n";
                words += userDescriptions[i] + "\n";
                words += "Starting interests: ";

                for (int j = 0; j < 4; j++) {
                    words += contentTopics[favTopics[i, j]];
                    if (j < 3)
                        words += " / ";
                }
                words += "\n\n";
            }
        }
        // shows 9 content categories per page
        else {
            words = "<size=150%><b>CONTENT GUIDE</b></size>\n\n";
            int firstTopic = (guidePage - 3) * 9;
            page = guidePage - 2;
            for (int i = firstTopic; i < firstTopic + 9; i++) {
                words += "<color=#B0BDE7><b>" + contentTopics[i] + "</b></color>\n";
                words += topicDescriptions[i] + "\n";
            }
        }

        words += "\nLEFT / RIGHT to change page | ESC to return | " + page + "/2";
        ShowMenu(words, 3.2f);
    }

    void EndGame(string result, string message) {
        controls.EndGame();
        ShowGame(false);
        int startingFav = 0;
        int finalFav = 0;
        int biggestChange = 0;

        // compares the user's original and current interests
        for (int i = 0; i < userInterests.Length; i++) {
            if (startingInterests[i] > startingInterests[startingFav])
                startingFav = i;
            if (userInterests[i] > userInterests[finalFav])
                finalFav = i;
            if (userInterests[i] - startingInterests[i] >
                userInterests[biggestChange] - startingInterests[biggestChange])
                biggestChange = i;
        }
        string resultColor = "#ED8188";
        if (result == "YOU WIN!")
            resultColor = "#80D5AB";

        string report = "<size=180%><color=" + resultColor + "><b>" + result + "</b></color></size>\n" + message + "\n\n" +
            "Your user was: <b>" + userTypes[userType] + "</b>\n" + userDescriptions[userType] + "\n\n" +
            score.text + "\n\n" + "<color=#B0BDE7><b>HOW YOU SHAPED THEIR FEED</b></color>\n" +
            "Original fav: " + contentTopics[startingFav] + "\n" + "Current fav: " + contentTopics[finalFav] + "\n";
        if (userInterests[biggestChange] > startingInterests[biggestChange]) {
            report += "Biggest interest increase: " + contentTopics[biggestChange] +
                "\n" + startingInterests[biggestChange] + "% -> " +
                userInterests[biggestChange] + "%\n\n";
        }
        else {
            report += "No overall interest increase.\n\n";
        }

        report += "<size=85%>Your recommendations don't just reflect the user's interests. They can also shape them. As certain topics become more relevant, other topics can get pushed out of their feed. (This is a simplified example of how algorithmic feedback loops can create filter bubbles!)</size>\n\n" + "R to meet a new user | ESC for main menu";
        ShowMenu(report, 3.5f);
    }

    void RestartGame()
    {
        // resets the game
        attentionLvl = 50;
        frustrationLvl = 0;
        timeLeft = 60;
        cooldown = 0;
        postsSent = 0;

        controls.StartGame();
        PickUser();

        // clears previous topics and recommendations
        for (int i = 0; i < posts.Length; i++) {
            postTopics[i] = -1;
            recentTopics[i] = -1;
        }

        // resets the posts
        for (int i = 0; i < posts.Length; i++) {
            ResetPost(i);
            posts[i].transform.position += Vector3.down * i;
            labels[i].transform.position =
                posts[i].transform.position + new Vector3(0, 0, -0.3f);
        }
        reaction.text = "Find out what the user likes!";
        reaction.color = Color.white;
        ShowGame(true);
        UpdateScore();
    }

    // makes text for the game
    TextMeshPro MakeText(string words, Vector3 position, float size) {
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
