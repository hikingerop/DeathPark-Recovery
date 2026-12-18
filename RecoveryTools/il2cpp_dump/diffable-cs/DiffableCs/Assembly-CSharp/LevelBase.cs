//Type is in global namespace

[Token(Token = "0x20001A1")]
public abstract class LevelBase
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006B5")]
	private readonly LevelInfo <Level>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40006B6")]
	private readonly bool <DontUnload>k__BackingField; //Field offset: 0x14

	[Token(Token = "0x1700015D")]
	public bool DontUnload
	{
		[Address(RVA = "0xE59070", Offset = "0xE59070", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007F6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015C")]
	public LevelInfo Level
	{
		[Address(RVA = "0xE59068", Offset = "0xE59068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60007F5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015E")]
	public abstract List<SceneInfo> Scenes
	{
		[Token(Token = "0x60007F7")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xE589C4", Offset = "0xE589C4", Length = "0x2C")]
	[Token(Token = "0x60007F8")]
	protected LevelBase(LevelInfo level) { }

	[Address(RVA = "0xE58880", Offset = "0xE58880", Length = "0x30")]
	[Token(Token = "0x60007F9")]
	protected LevelBase(LevelInfo level, bool dontUnload) { }

	[Address(RVA = "0xE59070", Offset = "0xE59070", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007F6")]
	public bool get_DontUnload() { }

	[Address(RVA = "0xE59068", Offset = "0xE59068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60007F5")]
	public LevelInfo get_Level() { }

	[Token(Token = "0x60007F7")]
	public abstract List<SceneInfo> get_Scenes() { }

	[Address(RVA = "0xE594DC", Offset = "0xE594DC", Length = "0x2D4")]
	[Token(Token = "0x60007FB")]
	public static IList<LevelBase> GetAllLevels() { }

	[Address(RVA = "0xE59078", Offset = "0xE59078", Length = "0x24C")]
	[Token(Token = "0x60007FA")]
	public static LevelBase GetLevel(LevelInfo level) { }

}

