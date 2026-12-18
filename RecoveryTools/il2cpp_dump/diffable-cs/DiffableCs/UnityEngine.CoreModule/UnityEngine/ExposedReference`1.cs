namespace UnityEngine;

[Token(Token = "0x20000A1")]
[UsedByNativeCode(Name = "ExposedReference")]
public struct ExposedReference
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40001E4")]
	public PropertyName exposedName; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x40001E5")]
	public object defaultValue; //Field offset: 0x0

	[Address(RVA = "0xFE750C", Offset = "0xFE750C", Length = "0x144")]
	[Token(Token = "0x6000297")]
	public T Resolve(IExposedPropertyTable resolver) { }

}

