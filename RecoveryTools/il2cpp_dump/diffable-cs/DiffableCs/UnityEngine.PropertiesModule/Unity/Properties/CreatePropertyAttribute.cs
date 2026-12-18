namespace Unity.Properties;

[AttributeUsage(384)]
[Token(Token = "0x200000A")]
public class CreatePropertyAttribute : RequiredMemberAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000015")]
	private bool <ReadOnly>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000002")]
	public bool ReadOnly
	{
		[Address(RVA = "0x1AACFD0", Offset = "0x1AACFD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		 get { } //Length: 8
		[Address(RVA = "0x1AACFD8", Offset = "0x1AACFD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AACFE0", Offset = "0x1AACFE0", Length = "0xC")]
	[Token(Token = "0x600001B")]
	public CreatePropertyAttribute() { }

	[Address(RVA = "0x1AACFD0", Offset = "0x1AACFD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000019")]
	public bool get_ReadOnly() { }

	[Address(RVA = "0x1AACFD8", Offset = "0x1AACFD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001A")]
	public void set_ReadOnly(bool value) { }

}

