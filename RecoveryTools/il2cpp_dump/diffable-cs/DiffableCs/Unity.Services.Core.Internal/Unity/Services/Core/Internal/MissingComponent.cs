namespace Unity.Services.Core.Internal;

[Token(Token = "0x200002B")]
internal class MissingComponent : IServiceComponent
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000033")]
	private readonly Type <IntendedType>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000010")]
	public Type IntendedType
	{
		[Address(RVA = "0x199FB84", Offset = "0x199FB84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x199FB8C", Offset = "0x199FB8C", Length = "0x28")]
	[Token(Token = "0x6000064")]
	internal MissingComponent(Type intendedType) { }

	[Address(RVA = "0x199FB84", Offset = "0x199FB84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000063")]
	public Type get_IntendedType() { }

}

