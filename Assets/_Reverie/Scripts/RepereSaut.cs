using UnityEngine;

public class RepereSaut : MonoBehaviour
{
    public Transform repere;
    public float distanceSaut = 3f;

    void Update()
    {
        Vector3 point = transform.position + transform.forward * distanceSaut + Vector3.up;
        bool sol = Physics.Raycast(point, Vector3.down, out RaycastHit hit, 5f,
            ~0, QueryTriggerInteraction.Ignore);

        repere.gameObject.SetActive(sol);
        if (sol) repere.position = hit.point + Vector3.up * 0.02f;
    }
}