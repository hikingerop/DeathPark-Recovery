namespace UnityEngine;

[Token(Token = "0x200010F")]
public struct MipmapLimitDescriptor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000388")]
	private readonly bool <useMipmapLimit>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000389")]
	private readonly string <groupName>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x1700014E")]
	public string groupName
	{
		[Address(RVA = "0x1A1B8AC", Offset = "0x1A1B8AC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600072F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014D")]
	public bool useMipmapLimit
	{
		[Address(RVA = "0x1A1B8A4", Offset = "0x1A1B8A4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600072E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A1B8AC", Offset = "0x1A1B8AC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600072F")]
	public string get_groupName() { }

	[Address(RVA = "0x1A1B8A4", Offset = "0x1A1B8A4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600072E")]
	public bool get_useMipmapLimit() { }

}

