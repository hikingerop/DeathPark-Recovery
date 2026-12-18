namespace System.Reflection;

[Token(Token = "0x20004D9")]
public abstract class TypeInfo : Type, IReflectableType
{

	[Token(Token = "0x170004A0")]
	public override IEnumerable<Type> ImplementedInterfaces
	{
		[Address(RVA = "0x11EA15C", Offset = "0x11EA15C", Length = "0x10")]
		[Token(Token = "0x60022D8")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x11E9B90", Offset = "0x11E9B90", Length = "0x34")]
	[Token(Token = "0x60022D6")]
	protected TypeInfo() { }

	[Address(RVA = "0x11EA15C", Offset = "0x11EA15C", Length = "0x10")]
	[Token(Token = "0x60022D8")]
	public override IEnumerable<Type> get_ImplementedInterfaces() { }

	[Address(RVA = "0x11EA158", Offset = "0x11EA158", Length = "0x4")]
	[Token(Token = "0x60022D7")]
	private override TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

}

