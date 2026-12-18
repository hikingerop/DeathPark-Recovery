namespace System.Runtime.Serialization;

[Token(Token = "0x20003BB")]
internal sealed class ValueTypeFixupInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E95")]
	private readonly long _containerID; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E96")]
	private readonly FieldInfo _parentField; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E97")]
	private readonly Int32[] _parentIndex; //Field offset: 0x20

	[Token(Token = "0x170003A5")]
	public long ContainerID
	{
		[Address(RVA = "0x11B8D04", Offset = "0x11B8D04", Length = "0x8")]
		[Token(Token = "0x6001D12")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A6")]
	public FieldInfo ParentField
	{
		[Address(RVA = "0x11B8D0C", Offset = "0x11B8D0C", Length = "0x8")]
		[Token(Token = "0x6001D13")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A7")]
	public Int32[] ParentIndex
	{
		[Address(RVA = "0x11B8D14", Offset = "0x11B8D14", Length = "0x8")]
		[Token(Token = "0x6001D14")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11B8BC0", Offset = "0x11B8BC0", Length = "0x144")]
	[Token(Token = "0x6001D11")]
	public ValueTypeFixupInfo(long containerID, FieldInfo member, Int32[] parentIndex) { }

	[Address(RVA = "0x11B8D04", Offset = "0x11B8D04", Length = "0x8")]
	[Token(Token = "0x6001D12")]
	public long get_ContainerID() { }

	[Address(RVA = "0x11B8D0C", Offset = "0x11B8D0C", Length = "0x8")]
	[Token(Token = "0x6001D13")]
	public FieldInfo get_ParentField() { }

	[Address(RVA = "0x11B8D14", Offset = "0x11B8D14", Length = "0x8")]
	[Token(Token = "0x6001D14")]
	public Int32[] get_ParentIndex() { }

}

