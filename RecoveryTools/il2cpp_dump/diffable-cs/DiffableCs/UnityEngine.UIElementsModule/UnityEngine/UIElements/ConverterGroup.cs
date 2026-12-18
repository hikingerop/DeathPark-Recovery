namespace UnityEngine.UIElements;

[Token(Token = "0x2000025")]
public class ConverterGroup
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000050")]
	private readonly string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000051")]
	private readonly string <displayName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000052")]
	private readonly string <description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000053")]
	private readonly TypeConverterRegistry <registry>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x1700002A")]
	internal TypeConverterRegistry registry
	{
		[Address(RVA = "0x1B245CC", Offset = "0x1B245CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000B6")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1B245D4", Offset = "0x1B245D4", Length = "0x88")]
	[Token(Token = "0x60000B7")]
	public ConverterGroup(string id, string displayName = null, string description = null) { }

	[Address(RVA = "0x1B245CC", Offset = "0x1B245CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000B6")]
	internal TypeConverterRegistry get_registry() { }

	[Address(RVA = "0xF09FFC", Offset = "0xF09FFC", Length = "0x1C0")]
	[Token(Token = "0x60000B8")]
	public bool TryConvert(ref TSource source, out TDestination destination) { }

	[Address(RVA = "0xF0A1BC", Offset = "0xF0A1BC", Length = "0x2A0")]
	[Token(Token = "0x60000B9")]
	public bool TrySetValue(ref TContainer container, in PropertyPath path, TValue value, out VisitReturnCode returnCode) { }

}

