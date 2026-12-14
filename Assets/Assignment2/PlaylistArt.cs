
using UnityEngine;
using UnityEngine.InputSystem;

public class PlaylistArt : MonoBehaviour
{
    // attribute lets me adjust the size in the inspector
    [SerializeField] private float shapeSize = 2f;

    // static so all shapes use the same animation speed
    private static float speed = 30f;

    private GameObject circle;
    private GameObject square;
    private GameObject bar;

    void Start()
    {
        circle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        square = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar = GameObject.CreatePrimitive(PrimitiveType.Cube);

        circle.transform.localScale = Vector3.one * shapeSize;
        square.transform.localScale = Vector3.one * shapeSize;
        bar.transform.localScale = new Vector3(4f, 0.4f, 0.4f);

        circle.transform.position = new Vector3(-1f, 1f, -1f);
        square.transform.position = new Vector3(1f, -1f, 0f);
        bar.transform.position = new Vector3(0f, 0f, -2f);

        Camera.main.transform.position = new Vector3(0f, 0f, -10f);
        Camera.main.transform.rotation = Quaternion.identity;
        Camera.main.orthographic = true;
        Camera.main.orthographicSize = 4f;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;

        GettingReadyDay(); // start on day!
    }

    // update keeps  artwork moving in real time
    void Update()
    {
        square.transform.Rotate(0f, 0f, speed * Time.deltaTime);
        bar.transform.Rotate(0f, 0f, -speed * Time.deltaTime);

        if (Keyboard.current == null)
            return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            GettingReadyDay();
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            GoingOut();
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            NightUnwind();

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            circle.transform.position = new Vector3(
                Random.Range(-2f, 2f), Random.Range(-2f, 2f), -1f);
            square.transform.position = new Vector3(
                Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
        }
    }

    void SetColor(GameObject shape, Color color)
    {
        // generic method gets  renderer so I can change its color
        shape.GetComponent<Renderer>().material.color = color;
    }



    void GettingReadyDay()
    {
        Camera.main.backgroundColor = new Color(0.95f, 0.85f, 0.75f);
        SetColor(circle, new Color(0.9f, 0.4f, 0.6f));
        SetColor(square, new Color(1f, 0.5f, 0.2f));
        SetColor(bar, new Color(0.7f, 0.2f, 0.3f));
        speed = 30f;
    }

    void GoingOut()
    {
        Camera.main.backgroundColor = new Color(0.15f, 0.05f, 0.2f);
        SetColor(circle, new Color(0.9f, 0.1f, 0.3f));
        SetColor(square, new Color(0.6f, 0.2f, 0.9f));
        SetColor(bar, new Color(1f, 0.6f, 0.1f));
        speed = 80f;
    }

    void NightUnwind()
    {
        Camera.main.backgroundColor = new Color(0.05f, 0.1f, 0.25f);
        SetColor(circle, new Color(0.5f, 0.5f, 0.9f));
        SetColor(square, new Color(0.2f, 0.4f, 0.7f));
        SetColor(bar, new Color(0.7f, 0.8f, 0.9f));
        speed = 10f;
    }
}
