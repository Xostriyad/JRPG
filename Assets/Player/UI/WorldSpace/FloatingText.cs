using Assets.Common;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class FloatingText : MonoBehaviour
{
    GameObject MainCamera;
    private void Awake()
    {
        MainCamera = GameObject.FindWithTag("MainCamera");
    }
    void LateUpdate()
    {
        transform.rotation = new Quaternion(0, 180, 0,0);
        //Vector3 direction = transform.position - MainCamera.transform.position;
        //direction.y = 0;
        //if (direction.sqrMagnitude < 0.0001f) return;
        //transform.rotation = Quaternion.LookRotation(direction);
    }
    public void SetText(string text)
    {
        GetComponent<UIDocument>().rootVisualElement.Q<Label>("floatingText").text = text;
        StartCoroutine(DisplayText());
    }
    IEnumerator DisplayText()
    {
        float counter = 0f;

        while (counter < 2f)
        {
            counter += Time.timeScale == 0 ? Time.unscaledDeltaTime : Time.deltaTime;

            yield return null;
        }
        Deactivate();
    }
    void Deactivate() => GameObjectBuffer.PushObject(gameObject);
}
