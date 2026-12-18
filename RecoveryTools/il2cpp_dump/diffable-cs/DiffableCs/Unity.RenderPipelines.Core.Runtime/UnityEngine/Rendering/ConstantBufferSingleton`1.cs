namespace UnityEngine.Rendering;

[Token(Token = "0x200002D")]
internal class ConstantBufferSingleton : ConstantBuffer<CBType>
{
	[Token(Token = "0x40000AE")]
	private static ConstantBufferSingleton<CBType> s_Instance; //Field offset: 0x0

	[Token(Token = "0x1700002A")]
	internal static ConstantBufferSingleton<CBType> instance
	{
		[Address(RVA = "0xFB62D8", Offset = "0xFB62D8", Length = "0x1CC")]
		[Token(Token = "0x60003EB")]
		internal get { } //Length: 460
		[Address(RVA = "0xFB64A4", Offset = "0xFB64A4", Length = "0x8C")]
		[Token(Token = "0x60003EC")]
		internal set { } //Length: 140
	}

	[Address(RVA = "0xFB6590", Offset = "0xFB6590", Length = "0x10")]
	[Token(Token = "0x60003EE")]
	public ConstantBufferSingleton`1() { }

	[Address(RVA = "0xFB62D8", Offset = "0xFB62D8", Length = "0x1CC")]
	[Token(Token = "0x60003EB")]
	internal static ConstantBufferSingleton<CBType> get_instance() { }

	[Address(RVA = "0xFB6530", Offset = "0xFB6530", Length = "0x60")]
	[Token(Token = "0x60003ED")]
	public virtual void Release() { }

	[Address(RVA = "0xFB64A4", Offset = "0xFB64A4", Length = "0x8C")]
	[Token(Token = "0x60003EC")]
	internal static void set_instance(ConstantBufferSingleton<CBType> value) { }

}

