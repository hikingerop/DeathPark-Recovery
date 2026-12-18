namespace System.IO;

[Token(Token = "0x2000627")]
public class EnumerationOptions
{
	[CompilerGenerated]
	[Token(Token = "0x4001885")]
	private static readonly EnumerationOptions <Compatible>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x4001886")]
	private static readonly EnumerationOptions <CompatibleRecursive>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[Token(Token = "0x4001887")]
	private static readonly EnumerationOptions <Default>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001888")]
	private bool <RecurseSubdirectories>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x4001889")]
	private bool <IgnoreInaccessible>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400188A")]
	private FileAttributes <AttributesToSkip>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400188B")]
	private MatchType <MatchType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400188C")]
	private MatchCasing <MatchCasing>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400188D")]
	private bool <ReturnSpecialDirectories>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x1700075C")]
	public FileAttributes AttributesToSkip
	{
		[Address(RVA = "0x1260EC0", Offset = "0x1260EC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2E")]
		 get { } //Length: 8
		[Address(RVA = "0x1260EC8", Offset = "0x1260EC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000758")]
	internal static EnumerationOptions Compatible
	{
		[Address(RVA = "0x1260DC8", Offset = "0x1260DC8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6002E27")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000759")]
	internal static EnumerationOptions Default
	{
		[Address(RVA = "0x1260E20", Offset = "0x1260E20", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6002E28")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x1700075B")]
	public bool IgnoreInaccessible
	{
		[Address(RVA = "0x1260EB0", Offset = "0x1260EB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2C")]
		 get { } //Length: 8
		[Address(RVA = "0x1260EB8", Offset = "0x1260EB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700075E")]
	public MatchCasing MatchCasing
	{
		[Address(RVA = "0x1260EE0", Offset = "0x1260EE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E32")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700075D")]
	public MatchType MatchType
	{
		[Address(RVA = "0x1260ED0", Offset = "0x1260ED0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E30")]
		 get { } //Length: 8
		[Address(RVA = "0x1260ED8", Offset = "0x1260ED8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E31")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700075A")]
	public bool RecurseSubdirectories
	{
		[Address(RVA = "0x1260EA0", Offset = "0x1260EA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2A")]
		 get { } //Length: 8
		[Address(RVA = "0x1260EA8", Offset = "0x1260EA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E2B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700075F")]
	public bool ReturnSpecialDirectories
	{
		[Address(RVA = "0x1260EE8", Offset = "0x1260EE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002E33")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1260EF0", Offset = "0x1260EF0", Length = "0xC8")]
	[Token(Token = "0x6002E34")]
	private static EnumerationOptions() { }

	[Address(RVA = "0x1260E78", Offset = "0x1260E78", Length = "0x28")]
	[Token(Token = "0x6002E29")]
	public EnumerationOptions() { }

	[Address(RVA = "0x1260EC0", Offset = "0x1260EC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2E")]
	public FileAttributes get_AttributesToSkip() { }

	[Address(RVA = "0x1260DC8", Offset = "0x1260DC8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6002E27")]
	internal static EnumerationOptions get_Compatible() { }

	[Address(RVA = "0x1260E20", Offset = "0x1260E20", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6002E28")]
	internal static EnumerationOptions get_Default() { }

	[Address(RVA = "0x1260EB0", Offset = "0x1260EB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2C")]
	public bool get_IgnoreInaccessible() { }

	[Address(RVA = "0x1260EE0", Offset = "0x1260EE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E32")]
	public MatchCasing get_MatchCasing() { }

	[Address(RVA = "0x1260ED0", Offset = "0x1260ED0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E30")]
	public MatchType get_MatchType() { }

	[Address(RVA = "0x1260EA0", Offset = "0x1260EA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2A")]
	public bool get_RecurseSubdirectories() { }

	[Address(RVA = "0x1260EE8", Offset = "0x1260EE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E33")]
	public bool get_ReturnSpecialDirectories() { }

	[Address(RVA = "0x1260EC8", Offset = "0x1260EC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2F")]
	public void set_AttributesToSkip(FileAttributes value) { }

	[Address(RVA = "0x1260EB8", Offset = "0x1260EB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2D")]
	public void set_IgnoreInaccessible(bool value) { }

	[Address(RVA = "0x1260ED8", Offset = "0x1260ED8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E31")]
	public void set_MatchType(MatchType value) { }

	[Address(RVA = "0x1260EA8", Offset = "0x1260EA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002E2B")]
	public void set_RecurseSubdirectories(bool value) { }

}

