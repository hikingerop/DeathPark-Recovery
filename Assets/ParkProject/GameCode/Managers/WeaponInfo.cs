// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/WeaponInfo.txt.
using System;
using System.Collections.Generic;

[Serializable]
public class WeaponInfo
{
    public WeaponType WeaponType
    {
        // VA 0xE46AA4
        get;
        // VA 0xE46AAC
        private set;
    }

    public int ShellsCount
    {
        // VA 0xE46AB4
        get;
        // VA 0xE46ABC
        set;
    }

    public Dictionary<WeaponParam, int> Parameters
    {
        // VA 0xE46AC4
        get;
    } = new Dictionary<WeaponParam, int>();

    // VA 0xE448E8
    public WeaponInfo(WeaponType weaponType, int shellsCount)
    {
        WeaponType = weaponType;
        ShellsCount = shellsCount;
    }

    // VA 0xE4497C
    public void AddParameter(WeaponParam param, int value)
    {
        Parameters.Add(param, value);
    }

    // VA 0xE46ACC
    public bool ParametersIsEqual(Dictionary<WeaponParam, int> parameters)
    {
        if (Parameters.Count == 0 && parameters.Count == 0)
        {
            return true;
        }
        if (Parameters.Count != parameters.Count)
        {
            return false;
        }
        foreach (KeyValuePair<WeaponParam, int> parameter in Parameters)
        {
            if (!parameters.ContainsKey(parameter.Key) || parameters[parameter.Key] != parameter.Value)
            {
                return false;
            }
        }
        return true;
    }
}
