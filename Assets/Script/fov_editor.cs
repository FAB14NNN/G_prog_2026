using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor (typeof (enm_fov))]
public class fov_editor : Editor{
    private void OnSceneGUI()
    {
        enm_fov fow = (enm_fov)target;
        Handles.color = Color.white;
        Handles.DrawWireArc(fow.transform.position, Vector3.up, Vector3.forward, 360, fow.viewRad);
        Vector3 viewAngleA = fow.DirFromAngle(-fow.Viewang / 2, false);
        Vector3 viewAngleB = fow.DirFromAngle(fow.Viewang / 2, false);

        Handles.DrawLine(fow.transform.position, fow.transform.position + viewAngleA * fow.viewRad);
        Handles.DrawLine(fow.transform.position, fow.transform.position + viewAngleB * fow.viewRad);

        Handles.color = Color.red;
        foreach (Transform visibleTarget in fow.visibleTargets)
        {
            Handles.DrawLine(fow.transform.position, visibleTarget.position);
        }
    }
}