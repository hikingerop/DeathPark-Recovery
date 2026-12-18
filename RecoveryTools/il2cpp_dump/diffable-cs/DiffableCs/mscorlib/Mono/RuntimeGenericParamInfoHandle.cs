namespace Mono;

[Token(Token = "0x2000015")]
internal struct RuntimeGenericParamInfoHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400008D")]
	private GenericParamInfo* value; //Field offset: 0x0

	[Token(Token = "0x17000008")]
	internal GenericParameterAttributes Attributes
	{
		[Address(RVA = "0x1127D98", Offset = "0x1127D98", Length = "0x18")]
		[Token(Token = "0x6000040")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000007")]
	internal Type[] Constraints
	{
		[Address(RVA = "0x1127C74", Offset = "0x1127C74", Length = "0x4")]
		[Token(Token = "0x600003F")]
		internal get { } //Length: 4
	}

	[Address(RVA = "0x1127C54", Offset = "0x1127C54", Length = "0x20")]
	[Token(Token = "0x600003E")]
	internal RuntimeGenericParamInfoHandle(IntPtr ptr) { }

	[Address(RVA = "0x1127D98", Offset = "0x1127D98", Length = "0x18")]
	[Token(Token = "0x6000040")]
	internal GenericParameterAttributes get_Attributes() { }

	[Address(RVA = "0x1127C74", Offset = "0x1127C74", Length = "0x4")]
	[Token(Token = "0x600003F")]
	internal Type[] get_Constraints() { }

	[Address(RVA = "0x1127C78", Offset = "0x1127C78", Length = "0x120")]
	[Token(Token = "0x6000041")]
	private Type[] GetConstraints() { }

	[Address(RVA = "0x1127DB0", Offset = "0x1127DB0", Length = "0x40")]
	[Token(Token = "0x6000042")]
	private int GetConstraintsCount() { }

}

