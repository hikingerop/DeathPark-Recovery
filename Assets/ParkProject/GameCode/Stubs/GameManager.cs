// STUB (owner: ChatGPT). Minimal declaration with the exact metadata names/signatures of the members
// used by the recovered code (owner: ChatGPT); other members and method bodies are NOT recovered.
// Only the fields used by the recovered code are declared (metadata offsets in comments).
public class GameManager : Singleton<GameManager>
{
    public AdsManager Ads; // 0x28

    public PlayerManager Player; // 0x38

    public InventoryManager Inventory; // 0x40

    public EnemyManager Enemy; // 0x48

    public AudioManager Audio; // 0x50

    public LevelManager Level; // 0x58

    public MusicManager Music; // 0x68

    public SoundManager HitSound; // 0x70

    public HintManager Hint; // 0x78

    public TargetManager Target; // 0x80

    public GoldManager Gold; // 0x88
}
