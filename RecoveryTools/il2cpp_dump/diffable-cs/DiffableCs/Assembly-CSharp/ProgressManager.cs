//Type is in global namespace

[Token(Token = "0x20001DC")]
public class ProgressManager
{
	[CompilerGenerated]
	[Token(Token = "0x400077C")]
	private static ProgressManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400077D")]
	private Dictionary<String, ProgressInfo> _inventoryObjects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400077E")]
	private Dictionary<String, ProgressInfo> _interactableObjects; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400077F")]
	private Dictionary<String, ProgressInfo> _screamers; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000780")]
	private Dictionary<String, ProgressInfo> _gold; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000781")]
	private PlayerProgress <PlayerInfo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000782")]
	private Dictionary<String, Int32> <ActivatedGolds>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000783")]
	private List<LevelInfo> <GoldFilledLevels>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x1700017F")]
	public private Dictionary<String, Int32> ActivatedGolds
	{
		[Address(RVA = "0xE6C2C4", Offset = "0xE6C2C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097B")]
		 get { } //Length: 8
		[Address(RVA = "0xE6C2CC", Offset = "0xE6C2CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000180")]
	public private List<LevelInfo> GoldFilledLevels
	{
		[Address(RVA = "0xE6C2D4", Offset = "0xE6C2D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097D")]
		 get { } //Length: 8
		[Address(RVA = "0xE6C2DC", Offset = "0xE6C2DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097E")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700017D")]
	public private static ProgressManager Instance
	{
		[Address(RVA = "0xE6C200", Offset = "0xE6C200", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000977")]
		 get { } //Length: 88
		[Address(RVA = "0xE6C258", Offset = "0xE6C258", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x6000978")]
		private set { } //Length: 92
	}

	[Token(Token = "0x1700017E")]
	public private PlayerProgress PlayerInfo
	{
		[Address(RVA = "0xE6C2B4", Offset = "0xE6C2B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000979")]
		 get { } //Length: 8
		[Address(RVA = "0xE6C2BC", Offset = "0xE6C2BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600097A")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE6C760", Offset = "0xE6C760", Length = "0x64")]
	[Token(Token = "0x600098F")]
	private static ProgressManager() { }

	[Address(RVA = "0xE6C2E4", Offset = "0xE6C2E4", Length = "0x1C")]
	[Token(Token = "0x600097F")]
	private ProgressManager() { }

	[Address(RVA = "0xE6C74C", Offset = "0xE6C74C", Length = "0x14")]
	[Token(Token = "0x600098B")]
	public void AddGoldObject(string name, ProgressInfo info) { }

	[Address(RVA = "0xE6C69C", Offset = "0xE6C69C", Length = "0x14")]
	[Token(Token = "0x6000986")]
	public void AddInteractableObject(string name, ProgressInfo info) { }

	[Address(RVA = "0xE6C5B4", Offset = "0xE6C5B4", Length = "0x14")]
	[Token(Token = "0x6000984")]
	public void AddInventoryObject(string name, ProgressInfo info) { }

	[Address(RVA = "0xE6C5C8", Offset = "0xE6C5C8", Length = "0xC4")]
	[Token(Token = "0x600098D")]
	private void AddProgressInfo(Dictionary<String, ProgressInfo> list, string name, ProgressInfo info) { }

	[Address(RVA = "0xE6C728", Offset = "0xE6C728", Length = "0x14")]
	[Token(Token = "0x6000989")]
	public void AddScreamerObject(string name, ProgressInfo info) { }

	[Address(RVA = "0xE6C2C4", Offset = "0xE6C2C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097B")]
	public Dictionary<String, Int32> get_ActivatedGolds() { }

	[Address(RVA = "0xE6C2D4", Offset = "0xE6C2D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097D")]
	public List<LevelInfo> get_GoldFilledLevels() { }

	[Address(RVA = "0xE6C200", Offset = "0xE6C200", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000977")]
	public static ProgressManager get_Instance() { }

	[Address(RVA = "0xE6C2B4", Offset = "0xE6C2B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000979")]
	public PlayerProgress get_PlayerInfo() { }

	[Address(RVA = "0xE6C73C", Offset = "0xE6C73C", Length = "0x10")]
	[Token(Token = "0x600098A")]
	public ProgressInfo GetGoldObject(string name) { }

	[Address(RVA = "0xE6C68C", Offset = "0xE6C68C", Length = "0x10")]
	[Token(Token = "0x6000985")]
	public ProgressInfo GetInteractableObject(string name) { }

	[Address(RVA = "0xE6C508", Offset = "0xE6C508", Length = "0x10")]
	[Token(Token = "0x6000983")]
	public ProgressInfo GetInventoryObject(string name) { }

	[Address(RVA = "0xE6C518", Offset = "0xE6C518", Length = "0x9C")]
	[Token(Token = "0x600098C")]
	private ProgressInfo GetProgressInfo(Dictionary<String, ProgressInfo> list, string name) { }

	[Address(RVA = "0xE6C718", Offset = "0xE6C718", Length = "0x10")]
	[Token(Token = "0x6000988")]
	public ProgressInfo GetScreamerObject(string name) { }

	[Address(RVA = "0xE6C300", Offset = "0xE6C300", Length = "0x178")]
	[Token(Token = "0x6000980")]
	private void Init() { }

	[Address(RVA = "0xE6C478", Offset = "0xE6C478", Length = "0x8C")]
	[Token(Token = "0x6000981")]
	public static void LoadProgress(ProgressManager progress) { }

	[Address(RVA = "0xE6C6B0", Offset = "0xE6C6B0", Length = "0x10")]
	[Token(Token = "0x6000987")]
	public void RemoveInteractableObject(string name) { }

	[Address(RVA = "0xE6C6C0", Offset = "0xE6C6C0", Length = "0x58")]
	[Token(Token = "0x600098E")]
	private void RemoveItem(Dictionary<String, ProgressInfo> list, string name) { }

	[Address(RVA = "0xE6C504", Offset = "0xE6C504", Length = "0x4")]
	[Token(Token = "0x6000982")]
	public void RestartGame() { }

	[Address(RVA = "0xE6C2CC", Offset = "0xE6C2CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097C")]
	private void set_ActivatedGolds(Dictionary<String, Int32> value) { }

	[Address(RVA = "0xE6C2DC", Offset = "0xE6C2DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097E")]
	private void set_GoldFilledLevels(List<LevelInfo> value) { }

	[Address(RVA = "0xE6C258", Offset = "0xE6C258", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x6000978")]
	private static void set_Instance(ProgressManager value) { }

	[Address(RVA = "0xE6C2BC", Offset = "0xE6C2BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600097A")]
	private void set_PlayerInfo(PlayerProgress value) { }

}

