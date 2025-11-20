using UnityEngine;

[System.Serializable]
public class Path
{
    public Transform[] waypoints;

    public Vector3 GetPoint(int index)
    {
        if (waypoints == null || waypoints.Length == 0) return Vector3.zero;
        return waypoints[Mathf.Clamp(index, 0, waypoints.Length - 1)].position;
    }

    public int Length => waypoints != null ? waypoints.Length : 0;
}
