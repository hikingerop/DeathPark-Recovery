//Type is in global namespace

[Token(Token = "0x20001B2")]
public class GeneralProgressManager
{
	[CompilerGenerated]
	[Token(Token = "0x20001B3")]
	private sealed class <>c
	{
		[Token(Token = "0x4000704")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000705")]
		public static Func<WeaponInfo, Int32> <>9__29_1; //Field offset: 0x8

		[Address(RVA = "0xE5F13C", Offset = "0xE5F13C", Length = "0x5C")]
		[Token(Token = "0x6000882")]
		private static <>c() { }

		[Address(RVA = "0xE5F198", Offset = "0xE5F198", Length = "0x8")]
		[Token(Token = "0x6000883")]
		public <>c() { }

		[Address(RVA = "0xE5F1A0", Offset = "0xE5F1A0", Length = "0x14")]
		[Token(Token = "0x6000884")]
		internal int <GetShellsCount>b__29_1(WeaponInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B4")]
	private sealed class <>c__DisplayClass17_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000706")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0xE5E79C", Offset = "0xE5E79C", Length = "0x8")]
		[Token(Token = "0x6000885")]
		public <>c__DisplayClass17_0() { }

		[Address(RVA = "0xE5F1B4", Offset = "0xE5F1B4", Length = "0x14")]
		[Token(Token = "0x6000886")]
		internal bool <HasJack>b__0(string x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B5")]
	private sealed class <>c__DisplayClass26_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000707")]
		public WeaponInfo weapon; //Field offset: 0x10

		[Address(RVA = "0xE5ED98", Offset = "0xE5ED98", Length = "0x8")]
		[Token(Token = "0x6000887")]
		public <>c__DisplayClass26_0() { }

		[Address(RVA = "0xE5F1C8", Offset = "0xE5F1C8", Length = "0x2C")]
		[Token(Token = "0x6000888")]
		internal bool <AddWeapon>b__0(WeaponInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B6")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000708")]
		public WeaponInfo weapon; //Field offset: 0x10

		[Address(RVA = "0xE5EF20", Offset = "0xE5EF20", Length = "0x8")]
		[Token(Token = "0x6000889")]
		public <>c__DisplayClass27_0() { }

		[Address(RVA = "0xE5F1F4", Offset = "0xE5F1F4", Length = "0x48")]
		[Token(Token = "0x600088A")]
		internal bool <RemoveWeapon>b__0(WeaponInfo x) { }

		[Address(RVA = "0xE5F23C", Offset = "0xE5F23C", Length = "0x80")]
		[Token(Token = "0x600088B")]
		internal bool <RemoveWeapon>b__1(WeaponInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B7")]
	private sealed class <>c__DisplayClass29_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000709")]
		public WeaponType type; //Field offset: 0x10

		[Address(RVA = "0xE5EF30", Offset = "0xE5EF30", Length = "0x8")]
		[Token(Token = "0x600088C")]
		public <>c__DisplayClass29_0() { }

		[Address(RVA = "0xE5F2BC", Offset = "0xE5F2BC", Length = "0x20")]
		[Token(Token = "0x600088D")]
		internal bool <GetShellsCount>b__0(WeaponInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x40006FC")]
	private static GeneralProgressManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006FD")]
	private int _coins; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006FE")]
	private readonly List<String> _jacks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006FF")]
	private readonly Dictionary<DifficultyType, Boolean> _completedGames; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000700")]
	private readonly Dictionary<LevelInfo, Boolean> _openedEndings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000701")]
	private readonly Dictionary<PerkType, Int32> _perks; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000702")]
	private readonly List<WeaponInfo> _weapons; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000703")]
	private int _stunClownCount; //Field offset: 0x40

	[Token(Token = "0x1700016C")]
	public bool AllJacks
	{
		[Address(RVA = "0xE4F450", Offset = "0xE4F450", Length = "0x50")]
		[Token(Token = "0x600086B")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700016B")]
	public private static GeneralProgressManager Instance
	{
		[Address(RVA = "0xE5E40C", Offset = "0xE5E40C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000869")]
		 get { } //Length: 88
		[Address(RVA = "0xE5E464", Offset = "0xE5E464", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x600086A")]
		private set { } //Length: 92
	}

	[Address(RVA = "0xE5F0E4", Offset = "0xE5F0E4", Length = "0x58")]
	[Token(Token = "0x6000881")]
	private static GeneralProgressManager() { }

	[Address(RVA = "0xE5EF50", Offset = "0xE5EF50", Length = "0x194")]
	[Token(Token = "0x6000880")]
	public GeneralProgressManager() { }

	[Address(RVA = "0xE5E5F4", Offset = "0xE5E5F4", Length = "0x1C")]
	[Token(Token = "0x600086D")]
	public void AddCoins(int count) { }

	[Address(RVA = "0xE5E848", Offset = "0xE5E848", Length = "0xE4")]
	[Token(Token = "0x6000873")]
	public void AddCompletedGame(DifficultyType type) { }

	[Address(RVA = "0xE5E7A4", Offset = "0xE5E7A4", Length = "0x5C")]
	[Token(Token = "0x6000871")]
	public void AddJack(string name) { }

	[Address(RVA = "0xE5E9DC", Offset = "0xE5E9DC", Length = "0xE4")]
	[Token(Token = "0x6000875")]
	public void AddOpenedEnding(LevelInfo ending) { }

	[Address(RVA = "0xE5EB70", Offset = "0xE5EB70", Length = "0xD4")]
	[Token(Token = "0x6000877")]
	public void AddPerk(PerkType type, int level) { }

	[Address(RVA = "0xE5EF38", Offset = "0xE5EF38", Length = "0x10")]
	[Token(Token = "0x600087D")]
	public void AddStunClown() { }

	[Address(RVA = "0xE5EC4C", Offset = "0xE5EC4C", Length = "0x14C")]
	[Token(Token = "0x6000879")]
	public void AddWeapon(WeaponInfo weapon) { }

	[Address(RVA = "0xE5E800", Offset = "0xE5E800", Length = "0x48")]
	[Token(Token = "0x6000872")]
	public int CountJacks() { }

	[Address(RVA = "0xE4F450", Offset = "0xE4F450", Length = "0x50")]
	[Token(Token = "0x600086B")]
	public bool get_AllJacks() { }

	[Address(RVA = "0xE5E40C", Offset = "0xE5E40C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000869")]
	public static GeneralProgressManager get_Instance() { }

	[Address(RVA = "0xE5E6C0", Offset = "0xE5E6C0", Length = "0x8")]
	[Token(Token = "0x600086F")]
	public int GetCoins() { }

	[Address(RVA = "0xE5EC44", Offset = "0xE5EC44", Length = "0x8")]
	[Token(Token = "0x6000878")]
	public Dictionary<PerkType, Int32> GetPerks() { }

	[Address(RVA = "0xE584F4", Offset = "0xE584F4", Length = "0x1A8")]
	[Token(Token = "0x600087C")]
	public int GetShellsCount(WeaponType type) { }

	[Address(RVA = "0xE5EF48", Offset = "0xE5EF48", Length = "0x8")]
	[Token(Token = "0x600087E")]
	public int GetStunClown() { }

	[Address(RVA = "0xE5EF28", Offset = "0xE5EF28", Length = "0x8")]
	[Token(Token = "0x600087B")]
	public List<WeaponInfo> GetWeapons() { }

	[Address(RVA = "0xE5E6C8", Offset = "0xE5E6C8", Length = "0xD4")]
	[Token(Token = "0x6000870")]
	public bool HasJack(string name) { }

	[Address(RVA = "0xE5EAC0", Offset = "0xE5EAC0", Length = "0xB0")]
	[Token(Token = "0x6000876")]
	public bool IsCompletedEnding(LevelInfo ending) { }

	[Address(RVA = "0xE5E92C", Offset = "0xE5E92C", Length = "0xB0")]
	[Token(Token = "0x6000874")]
	public bool IsCompletedGame(DifficultyType type) { }

	[Address(RVA = "0xE5E4C0", Offset = "0xE5E4C0", Length = "0x134")]
	[Token(Token = "0x600086C")]
	public static void LoadProgress(GeneralProgressManager progress) { }

	[Address(RVA = "0xE5E6A4", Offset = "0xE5E6A4", Length = "0x1C")]
	[Token(Token = "0x600086E")]
	public void RemoveCoins(int count) { }

	[Address(RVA = "0xE5EDA0", Offset = "0xE5EDA0", Length = "0x180")]
	[Token(Token = "0x600087A")]
	public void RemoveWeapon(WeaponInfo weapon) { }

	[Address(RVA = "0xE5E610", Offset = "0xE5E610", Length = "0x94")]
	[Token(Token = "0x600087F")]
	private void SaveChanges() { }

	[Address(RVA = "0xE5E464", Offset = "0xE5E464", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x600086A")]
	private static void set_Instance(GeneralProgressManager value) { }

}

