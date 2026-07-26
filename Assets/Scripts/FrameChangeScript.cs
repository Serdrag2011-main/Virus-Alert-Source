using UnityEngine;
using UnityEngine.UI;

public class FrameChangeScript : MonoBehaviour
{
    public GameObject newFrame;
    public Button changeBttn;
    public GameObject oldFrame;

    void Start()
    {
        changeBttn.onClick.AddListener(changeFrame);
    }

    void changeFrame()
    {
        oldFrame.SetActive(false);
        newFrame.SetActive(true);
    }
}
