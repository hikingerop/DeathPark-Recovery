namespace System.Runtime.InteropServices;

[AttributeUsage(10496, Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x2000436")]
public sealed class MarshalAsAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400118D")]
	public string MarshalCookie; //Field offset: 0x10
	[ComVisible(True)]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400118E")]
	public string MarshalType; //Field offset: 0x18
	[ComVisible(True)]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400118F")]
	public Type MarshalTypeRef; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001190")]
	public Type SafeArrayUserDefinedSubType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001191")]
	private UnmanagedType utype; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4001192")]
	public UnmanagedType ArraySubType; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001193")]
	public VarEnum SafeArraySubType; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4001194")]
	public int SizeConst; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001195")]
	public int IidParameterIndex; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4001196")]
	public short SizeParamIndex; //Field offset: 0x44

	[Token(Token = "0x170003F0")]
	public UnmanagedType Value
	{
		[Address(RVA = "0x11DA0F8", Offset = "0x11DA0F8", Length = "0x8")]
		[Token(Token = "0x6001FEB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11DA0D0", Offset = "0x11DA0D0", Length = "0x28")]
	[Token(Token = "0x6001FEA")]
	public MarshalAsAttribute(UnmanagedType unmanagedType) { }

	[Address(RVA = "0x11DA100", Offset = "0x11DA100", Length = "0x64")]
	[Token(Token = "0x6001FEC")]
	internal MarshalAsAttribute Copy() { }

	[Address(RVA = "0x11DA0F8", Offset = "0x11DA0F8", Length = "0x8")]
	[Token(Token = "0x6001FEB")]
	public UnmanagedType get_Value() { }

}

