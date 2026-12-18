using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ClickDebugger : MonoBehaviour
{
    public RectTransform resumeButtonRect;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse clicked at: " + Input.mousePosition);

            if (resumeButtonRect != null)
            {
                Vector3[] corners = new Vector3[4];
                resumeButtonRect.GetWorldCorners(corners);
                Debug.Log("ResumeButton world corners: BL=" + corners[0] + " TR=" + corners[2]);
            }

            PointerEventData pointerData = new PointerEventData(EventSystem.current);
            pointerData.position = Input.mousePosition;

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerData, results);

            if (results.Count == 0)
            {
                Debug.Log("Raycast hit NOTHING at all.");
            }

            foreach (RaycastResult result in results)
            {
                Debug.Log("Hit: " + result.gameObject.name);
            }
        }
    }
}