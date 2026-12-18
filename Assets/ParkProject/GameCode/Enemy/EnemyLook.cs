// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/EnemyLook.txt. EnemySettings virtual calls: slot 4 = LookDistance,
// slot 5 = LookAngle.
using UnityEngine;

public class EnemyLook : MonoBehaviour
{
    private Enemy _enemy;

    // .ctor VA 0xE20120: field initialisers below
    private int _lookRays = 2;

    public float deltaRayH = 12f;

    public float deltaRayV = 0.55f;

    public float deltaRayY = -0.5f;

    public Vector3 offsetLook;

    // VA 0xE1FA10
    private void Start()
    {
        _enemy = GetComponentInParent<Enemy>();
    }

    // VA 0xE1F180 (RayToScan inlined)
    public bool LookingAtPlayer()
    {
        if (_enemy.DistanceToPlayer < GetEnemyLookDistance() && PlayerInLookAngle())
        {
            return RayToScan();
        }
        return false;
    }

    // VA 0xE1FA70
    private float GetEnemyLookDistance()
    {
        return _enemy.Settings.LookDistance * PerkHelper.GetGlassesСoeff();
    }

    // VA 0xE1FAB4 (Vector3.Angle inlined; the doubled angle is compiled as angle + angle)
    private bool PlayerInLookAngle()
    {
        Vector3 direction = _enemy.PlayerPosition - _enemy.Position;
        // UNCERTAIN: written as "Angle * 2f"; the binary adds the angle to itself.
        float angle = Vector3.Angle(direction, transform.forward) * 2f;
        return angle <= _enemy.Settings.LookAngle;
    }

    // VA 0xE1FC4C
    private bool RayToScan()
    {
        bool horizontal = RayToScanHorizontal();
        bool vertical = RayToScanVertical();
        return horizontal || vertical;
    }

    // VA 0xE1FC7C (Vector3.Cross inlined)
    private bool RayToScanHorizontal()
    {
        float step = deltaRayH * Mathf.Deg2Rad / _enemy.DistanceToPlayer;
        Vector3 direction = _enemy.PlayerPosition - _enemy.Position - offsetLook;
        direction.y += deltaRayY;
        bool result = false;
        for (int i = 0; i < _lookRays; i++)
        {
            Vector3 offset = Vector3.Cross(direction, transform.up) * step * i;
            result |= GetRaycast(direction + offset);
            if (i != 0)
            {
                result |= GetRaycast(direction - offset);
            }
        }
        return result;
    }

    // VA 0xE1FDE0
    private bool RayToScanVertical()
    {
        Vector3 direction = _enemy.PlayerPosition - _enemy.Position - offsetLook;
        direction.y += deltaRayY;
        bool result = false;
        for (int i = 1; i < _lookRays; i++)
        {
            Vector3 offset = new Vector3(0f, deltaRayV * i, 0f);
            result |= GetRaycast(direction + offset) | GetRaycast(direction - offset);
        }
        return result;
    }

    // VA 0xE1FEEC
    private bool GetRaycast(Vector3 dir)
    {
        RaycastHit hit;
        Vector3 origin = transform.position + offsetLook;
        if (Physics.Raycast(origin, dir, out hit, GetEnemyLookDistance()))
        {
            if (hit.collider.tag == "Player")
            {
                Debug.DrawLine(origin, hit.point, Color.green);
                return true;
            }
            Debug.DrawLine(origin, hit.point, Color.blue);
            return false;
        }
        Debug.DrawRay(origin, dir * GetEnemyLookDistance(), Color.red);
        return false;
    }
}
