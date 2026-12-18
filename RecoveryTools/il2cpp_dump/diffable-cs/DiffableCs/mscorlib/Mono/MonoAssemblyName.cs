namespace Mono;

[Token(Token = "0x200001F")]
internal struct MonoAssemblyName
{
	[CompilerGenerated]
	[Token(Token = "0x2000020")]
	[UnsafeValueType]
	internal struct <public_key_token>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000AA")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009D")]
	internal IntPtr name; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400009E")]
	internal IntPtr culture; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009F")]
	internal IntPtr hash_value; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A0")]
	internal IntPtr public_key; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FixedBuffer(typeof(byte), 17)]
	[Token(Token = "0x40000A1")]
	internal <public_key_token>e__FixedBuffer public_key_token; //Field offset: 0x20
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000A2")]
	internal uint hash_alg; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A3")]
	internal uint hash_len; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000A4")]
	internal uint flags; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A5")]
	internal ushort major; //Field offset: 0x40
	[FieldOffset(Offset = "0x42")]
	[Token(Token = "0x40000A6")]
	internal ushort minor; //Field offset: 0x42
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000A7")]
	internal ushort build; //Field offset: 0x44
	[FieldOffset(Offset = "0x46")]
	[Token(Token = "0x40000A8")]
	internal ushort revision; //Field offset: 0x46
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A9")]
	internal ushort arch; //Field offset: 0x48

}

