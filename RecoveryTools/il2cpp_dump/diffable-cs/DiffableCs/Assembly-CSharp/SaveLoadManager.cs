//Type is in global namespace

[Token(Token = "0x20001DD")]
public class SaveLoadManager
{
	[Token(Token = "0x20001E0")]
	internal class GeneralData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000796")]
		public GeneralProgressManager GeneralProgress; //Field offset: 0x10

		[Address(RVA = "0xE6E458", Offset = "0xE6E458", Length = "0x28")]
		[Token(Token = "0x60009AA")]
		public GeneralData(GeneralProgressManager generalProgress) { }

	}

	[Token(Token = "0x20001DE")]
	internal class SaveData
	{
		[CompilerGenerated]
		[Token(Token = "0x20001DF")]
		private sealed class <>c
		{
			[Token(Token = "0x4000791")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000792")]
			public static Func<KeyValuePair`2<String, Hint>, Boolean> <>9__9_0; //Field offset: 0x8
			[Token(Token = "0x4000793")]
			public static Func<KeyValuePair`2<String, Hint>, String> <>9__9_1; //Field offset: 0x10
			[Token(Token = "0x4000794")]
			public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__9_2; //Field offset: 0x18
			[Token(Token = "0x4000795")]
			public static Func<KeyValuePair`2<String, Boolean>, String> <>9__9_3; //Field offset: 0x20

			[Address(RVA = "0xE6F57C", Offset = "0xE6F57C", Length = "0x5C")]
			[Token(Token = "0x60009A4")]
			private static <>c() { }

			[Address(RVA = "0xE6F5D8", Offset = "0xE6F5D8", Length = "0x8")]
			[Token(Token = "0x60009A5")]
			public <>c() { }

			[Address(RVA = "0xE6F5E0", Offset = "0xE6F5E0", Length = "0xCC")]
			[Token(Token = "0x60009A6")]
			internal bool <.ctor>b__9_0(KeyValuePair<String, Hint> x) { }

			[Address(RVA = "0xE6F6AC", Offset = "0xE6F6AC", Length = "0xB8")]
			[Token(Token = "0x60009A7")]
			internal string <.ctor>b__9_1(KeyValuePair<String, Hint> s) { }

			[Address(RVA = "0xE6F764", Offset = "0xE6F764", Length = "0xC0")]
			[Token(Token = "0x60009A8")]
			internal bool <.ctor>b__9_2(KeyValuePair<String, Boolean> x) { }

			[Address(RVA = "0xE6F824", Offset = "0xE6F824", Length = "0xB8")]
			[Token(Token = "0x60009A9")]
			internal string <.ctor>b__9_3(KeyValuePair<String, Boolean> s) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000788")]
		public string Version; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000789")]
		public ProgressManager Progress; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400078A")]
		public List<String> Inventory; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400078B")]
		public PlayerLevel PlayerLevel; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400078C")]
		public List<String> UsedHints; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400078D")]
		public List<String> CompletedTargets; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400078E")]
		public DifficultyType Difficulty; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400078F")]
		public QualityType Quality; //Field offset: 0x44
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000790")]
		public bool ImageEffects; //Field offset: 0x48

		[Address(RVA = "0xE6CF7C", Offset = "0xE6CF7C", Length = "0x728")]
		[Token(Token = "0x60009A3")]
		public SaveData(ProgressManager progress, List<InventoryCell> inventory, PlayerStartPoint savePoint) { }

	}

	[Token(Token = "0x20001E1")]
	internal class SkinData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000797")]
		public List<SkinType> EnemySkins; //Field offset: 0x10

		[Address(RVA = "0xE6EE28", Offset = "0xE6EE28", Length = "0x28")]
		[Token(Token = "0x60009AB")]
		public SkinData(List<SkinType> enemySkins) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x4000787")]
	private static readonly SaveLoadManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000784")]
	private string _path; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000785")]
	private string _generalPath; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000786")]
	private string _skinPath; //Field offset: 0x20

	[Token(Token = "0x17000181")]
	public static SaveLoadManager Instance
	{
		[Address(RVA = "0xE6C7C4", Offset = "0xE6C7C4", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000990")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xE6F524", Offset = "0xE6F524", Length = "0x58")]
	[Token(Token = "0x60009A2")]
	private static SaveLoadManager() { }

	[Address(RVA = "0xE6C81C", Offset = "0xE6C81C", Length = "0x120")]
	[Token(Token = "0x6000991")]
	private SaveLoadManager() { }

	[Address(RVA = "0xE6DF00", Offset = "0xE6DF00", Length = "0x100")]
	[Token(Token = "0x6000995")]
	public void Delete() { }

	[Address(RVA = "0xE6E9B8", Offset = "0xE6E9B8", Length = "0xC")]
	[Token(Token = "0x600099D")]
	public bool ExistsGeneralProgressFile() { }

	[Address(RVA = "0xE6DD10", Offset = "0xE6DD10", Length = "0xC")]
	[Token(Token = "0x600099C")]
	public bool ExistsSaveFile() { }

	[Address(RVA = "0xE6F3D4", Offset = "0xE6F3D4", Length = "0xC")]
	[Token(Token = "0x600099E")]
	public bool ExistsSkinFile() { }

	[Address(RVA = "0xE6C7C4", Offset = "0xE6C7C4", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000990")]
	public static SaveLoadManager get_Instance() { }

	[Address(RVA = "0xE6F44C", Offset = "0xE6F44C", Length = "0x6C")]
	[Token(Token = "0x60009A0")]
	public string GetBase64GeneralProgressFile() { }

	[Address(RVA = "0xE6F3E0", Offset = "0xE6F3E0", Length = "0x6C")]
	[Token(Token = "0x600099F")]
	public string GetBase64SaveFile() { }

	[Address(RVA = "0xE6F4B8", Offset = "0xE6F4B8", Length = "0x6C")]
	[Token(Token = "0x60009A1")]
	public string GetBase64SkinFile() { }

	[Address(RVA = "0xE6D6A4", Offset = "0xE6D6A4", Length = "0x66C")]
	[Token(Token = "0x6000994")]
	public bool Load() { }

	[Address(RVA = "0xE6E61C", Offset = "0xE6E61C", Length = "0x39C")]
	[Token(Token = "0x6000998")]
	public bool LoadGeneral() { }

	[Address(RVA = "0xE6EFEC", Offset = "0xE6EFEC", Length = "0x3E8")]
	[Token(Token = "0x600099B")]
	public bool LoadSkin() { }

	[Address(RVA = "0xE6CAD8", Offset = "0xE6CAD8", Length = "0x4A4")]
	[Token(Token = "0x6000993")]
	public bool Save(PlayerStartPoint savePoint) { }

	[Address(RVA = "0xE6C93C", Offset = "0xE6C93C", Length = "0x19C")]
	[Token(Token = "0x6000992")]
	public bool Save(string base64) { }

	[Address(RVA = "0xE6E480", Offset = "0xE6E480", Length = "0x19C")]
	[Token(Token = "0x6000997")]
	public bool SaveGeneral(string base64) { }

	[Address(RVA = "0xE6E000", Offset = "0xE6E000", Length = "0x458")]
	[Token(Token = "0x6000996")]
	public bool SaveGeneral() { }

	[Address(RVA = "0xE6EE50", Offset = "0xE6EE50", Length = "0x19C")]
	[Token(Token = "0x600099A")]
	public bool SaveSkin(string base64) { }

	[Address(RVA = "0xE6E9C4", Offset = "0xE6E9C4", Length = "0x464")]
	[Token(Token = "0x6000999")]
	public bool SaveSkin() { }

}

