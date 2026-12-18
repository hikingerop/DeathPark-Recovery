namespace System.ComponentModel.Design.Serialization;

[AttributeUsage(1028, AllowMultiple = True, Inherited = True)]
[Obsolete("This attribute has been deprecated. Use DesignerSerializerAttribute instead.  For example, to specify a root designer for CodeDom, use DesignerSerializerAttribute(...,typeof(TypeCodeDomSerializer)).  https://go.microsoft.com/fwlink/?linkid=14202")]
[Token(Token = "0x200017D")]
public sealed class RootDesignerSerializerAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005A0")]
	private string _typeId; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005A1")]
	private readonly bool <Reloadable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005A2")]
	private readonly string <SerializerTypeName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005A3")]
	private readonly string <SerializerBaseTypeName>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x170001CB")]
	public string SerializerBaseTypeName
	{
		[Address(RVA = "0x1742DEC", Offset = "0x1742DEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600092E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001CC")]
	public virtual object TypeId
	{
		[Address(RVA = "0x1742DF4", Offset = "0x1742DF4", Length = "0x8C")]
		[Token(Token = "0x600092F")]
		 get { } //Length: 140
	}

	[Address(RVA = "0x1742DB0", Offset = "0x1742DB0", Length = "0x3C")]
	[Token(Token = "0x600092D")]
	public RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable) { }

	[Address(RVA = "0x1742DEC", Offset = "0x1742DEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600092E")]
	public string get_SerializerBaseTypeName() { }

	[Address(RVA = "0x1742DF4", Offset = "0x1742DF4", Length = "0x8C")]
	[Token(Token = "0x600092F")]
	public virtual object get_TypeId() { }

}

