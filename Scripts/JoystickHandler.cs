using UnityEngine;
using UnityEngine.EventSystems;


public class joystickHandler : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private RectTransform joystickBG;
    private RectTransform joystickKnob;

    public Vector2 InputDirection { get; private set; }

    void Start()
    {
        joystickBG = GetComponent<RectTransform>();
        joystickKnob = transform.GetChild(0).GetComponent<RectTransform>();
        InputDirection = Vector2.zero;
        Debug.Log("Joystick initialized");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBG, eventData.position, eventData.pressEventCamera, out pos))
        {
            pos.x = (pos.x / joystickBG.sizeDelta.x);
            pos.y = (pos.y / joystickBG.sizeDelta.y);

            InputDirection = new Vector2(pos.x * 2, pos.y * 2);
            InputDirection = (InputDirection.magnitude > 1) ? InputDirection.normalized : InputDirection;

            joystickKnob.anchoredPosition = new Vector2(
                InputDirection.x * (joystickBG.sizeDelta.x / 2),
                InputDirection.y * (joystickBG.sizeDelta.y / 2));

        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("OnPointerDown");
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputDirection = Vector2.zero;
        joystickKnob.anchoredPosition = Vector2.zero;
        Debug.Log("OnPointerUp - InputDirection reset to zero");
    }
}

