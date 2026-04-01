using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    [SerializeField]
    Transform reference = null;

    private void LateUpdate()
    {
        var camera = Camera.main.transform;
        var facing = Mathf.Sign(camera.InverseTransformDirection(reference.forward).x); //gives another vector3; mathf normalizes aka + = 1, - = -1
        var angle = Vector2.Dot(reference.forward.Flatten().normalized, camera.forward.Flatten().normalized);
        var direction = (angle * -.5f + .5f) * facing;
        //print(direction);
        GetComponentInParent<Animator>()?.SetFloat("direction", direction);
        transform.LookAt(transform.position + Camera.main.transform.forward, Vector3.up);
    }
}
