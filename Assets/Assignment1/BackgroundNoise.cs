
using UnityEngine;
public class BackgroundNoise : MonoBehaviour
{
    private int noiseLevel = 0;

    // runs when scene begins
    void Start()
    {
        // polymorphism--both sounds Rain + Cafe use the same parent class
        Sound rain = new Rain();
        Sound cafe = new Cafe();

        // calling custom method with a parameter
        AddSound(rain);
        AddSound(cafe);

        // getting the noiseLevel field value + printing in console
        Debug.Log("Total noise level: " + noiseLevel);
    }

    void AddSound(Sound sound)
    {
        // updating total noiseLevel value
        noiseLevel += sound.GetNoiseLevel();
    }
}

public class Sound
{
    public virtual int GetNoiseLevel()
    {
        return 0;
    }
}

public class Rain : Sound
{
    // override parent method
    public override int GetNoiseLevel()
    {
        Debug.Log("Added rain: 10");
        return 10;
    }
}

public class Cafe : Sound
{
    // override parent method
    public override int GetNoiseLevel()
    {
        Debug.Log("Added cafe chatter: 25");
        return 25;
    }
}
