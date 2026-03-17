using UnityEngine;

public class Block : MonoBehaviour
{
    public void BreakJoints()
    {
        FixedJoint[] joints = GetComponents<FixedJoint>();

        foreach (FixedJoint joint in joints)
        {
            Destroy(joint);
        }
    }
}
