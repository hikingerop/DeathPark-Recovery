namespace Unity.Profiling.Memory;

[Token(Token = "0x2000031")]
public class MemorySnapshotMetadata
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000092")]
	private string <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000093")]
	private Byte[] <Data>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000015")]
	internal Byte[] Data
	{
		[Address(RVA = "0x19EF184", Offset = "0x19EF184", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public string Description
	{
		[Address(RVA = "0x19EF174", Offset = "0x19EF174", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000089")]
		 get { } //Length: 8
		[Address(RVA = "0x19EF17C", Offset = "0x19EF17C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19EF18C", Offset = "0x19EF18C", Length = "0x8")]
	[Token(Token = "0x600008C")]
	public MemorySnapshotMetadata() { }

	[Address(RVA = "0x19EF184", Offset = "0x19EF184", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008B")]
	internal Byte[] get_Data() { }

	[Address(RVA = "0x19EF174", Offset = "0x19EF174", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000089")]
	public string get_Description() { }

	[Address(RVA = "0x19EF17C", Offset = "0x19EF17C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008A")]
	public void set_Description(string value) { }

}

