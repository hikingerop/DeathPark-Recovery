namespace UnityEngine;

[Token(Token = "0x20000AE")]
[UsedByNativeCode]
public struct Plane : IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020A")]
	private Vector3 m_Normal; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400020B")]
	private float m_Distance; //Field offset: 0xC

	[Token(Token = "0x17000083")]
	public Vector3 normal
	{
		[Address(RVA = "0x19FE4A8", Offset = "0x19FE4A8", Length = "0xC")]
		[Token(Token = "0x60002E1")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x19FE4B4", Offset = "0x19FE4B4", Length = "0x110")]
	[Token(Token = "0x60002E2")]
	public Plane(Vector3 inNormal, Vector3 inPoint) { }

	[Address(RVA = "0x19FE4A8", Offset = "0x19FE4A8", Length = "0xC")]
	[Token(Token = "0x60002E1")]
	public Vector3 get_normal() { }

	[Address(RVA = "0x19FE5C4", Offset = "0x19FE5C4", Length = "0x24")]
	[Token(Token = "0x60002E3")]
	public float GetDistanceToPoint(Vector3 point) { }

	[Address(RVA = "0x19FE5E8", Offset = "0x19FE5E8", Length = "0x100")]
	[Token(Token = "0x60002E4")]
	public bool Raycast(Ray ray, out float enter) { }

	[Address(RVA = "0x19FE6E8", Offset = "0x19FE6E8", Length = "0x10")]
	[Token(Token = "0x60002E5")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FE6F8", Offset = "0x19FE6F8", Length = "0x188")]
	[Token(Token = "0x60002E6")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

