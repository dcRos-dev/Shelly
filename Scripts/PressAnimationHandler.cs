using UnityEngine;
using UnityEngine.UI;

public class PressAnimationHandler : MonoBehaviour
{
    public Animator anim;
    public ShellyHTTPHandler shellyHTTPHandler;
    public bool isAnimating { get; set; } = false;

    public GameObject Image_message;
    public GameObject nextPanel;

    private float holdTime = 0f;
    private bool isPressing = false;


    void Update()
    {

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
            StartPress();
        else if (Input.GetMouseButtonUp(0))
            EndPress();
        else if (isPressing)
            HoldUpdate();
#else
        if (Input.touchCount > 0 && isAnimating)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
                StartPress();
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                EndPress();
            else if (isPressing)
                HoldUpdate();
        }
#endif

    }

    void StartPress()
    {
        holdTime = 0f;
        isPressing = true;
        Image_message.gameObject.SetActive(false);
    }

    void EndPress()
    {
        isPressing = false;
        shellyHTTPHandler.SetBrightness(0);

        if (anim != null)
        {
            anim.Play("pressing", 0, 0f);
            anim.Update(0f);
            Image_message.gameObject.SetActive(true);
        }
    }

    void HoldUpdate()
    {
        holdTime += Time.deltaTime;

        int brightness = 30;

        if (holdTime >= 5.8)
            SetMaxBrightness();

        if (holdTime >= 2f)
            brightness = 60;

        shellyHTTPHandler.SetBrightness(brightness);

        if (anim != null)
        {
            float animTime = Mathf.Clamp01(holdTime / 5.983f); // da 0 a 1
            anim.Play("pressing", 0, animTime); // imposta la progressione
            anim.speed = 0f;
        }
    }


    public void SetMaxBrightness()
    {
        isAnimating = false;
        shellyHTTPHandler.SetBrightness(100);
        nextPanel.SetActive(true);
        this.enabled = false;
        gameObject.SetActive(false);

    }


}
