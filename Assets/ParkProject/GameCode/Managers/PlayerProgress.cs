// Stage37.2 game code recovery (RECOVERED from libil2cpp.so arm64 + global-metadata.dat v31, Assembly-CSharp).
// Translated from il2cpp_dump/readable/PlayerProgress.txt. "VA" = virtual address in libil2cpp.so.
using System;
using System.Collections.Generic;

[Serializable]
public class PlayerProgress
{
    public int Lives
    {
        // VA 0xE48320
        get;
        // VA 0xE48328
        set;
    }

    public int Saves
    {
        // VA 0xE48330
        get;
        // VA 0xE48338
        set;
    }

    public bool KnowsHorseCode
    {
        // VA 0xE48340
        get;
        // VA 0xE48348
        set;
    }

    public bool UsedHorseCode
    {
        // VA 0xE48350
        get;
        // VA 0xE48358
        set;
    }

    public bool SawAllSlides
    {
        // VA 0xE48360
        get;
        // VA 0xE48368
        set;
    }

    public bool UsedCodeFromSlides
    {
        // VA 0xE48370
        get;
        // VA 0xE48378
        set;
    }

    public bool SawClownInBedroom
    {
        // VA 0xE48380
        get;
        // VA 0xE48388
        set;
    }

    public bool PickedUpBoards
    {
        // VA 0xE48390
        get;
        // VA 0xE48398
        set;
    }

    public bool BrokeFence
    {
        // VA 0xE483A0
        get;
        // VA 0xE483A8
        set;
    }

    public bool TurnedOffFog
    {
        // VA 0xE483B0
        get;
        // VA 0xE483B8
        set;
    }

    public int TentLives
    {
        // VA 0xE483C0
        get;
        // VA 0xE483C8
        set;
    }

    public bool KilledClown
    {
        // VA 0xE483D0
        get;
        // VA 0xE483D8
        set;
    }

    public bool FinalBattleStart
    {
        // VA 0xE483E0
        get;
        // VA 0xE483E8
        set;
    }

    public bool UsedExtraLife
    {
        // VA 0xE483F0
        get;
        // VA 0xE483F8
        set;
    }

    public bool TrainingMode
    {
        // VA 0xE48400
        get;
        // VA 0xE48408
        set;
    }

    public Dictionary<PerkType, int> CurrentPerks
    {
        // VA 0xE48410
        get;
        // VA 0xE48418
        private set;
    }

    // VA 0xE48420
    public PlayerProgress()
    {
        Lives = DifficultySettings.GetPlayerLives();
        Saves = DifficultySettings.GetPlayerSaves();
        TrainingMode = true;
        CurrentPerks = new Dictionary<PerkType, int>();
    }
}
