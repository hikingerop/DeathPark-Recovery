namespace UnityEngine;

[Token(Token = "0x20000AF")]
public struct Ray : IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400020C")]
	private Vector3 m_Origin; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400020D")]
	private Vector3 m_Direction; //Field offset: 0xC

	[Token(Token = "0x17000085")]
	public Vector3 direction
	{
		[Address(RVA = "0x19FE990", Offset = "0x19FE990", Length = "0xC")]
		[Token(Token = "0x60002EA")]
		 get { } //Length: 12
		[Address(RVA = "0x19FE99C", Offset = "0x19FE99C", Length = "0xF0")]
		[Token(Token = "0x60002EB")]
		 set { } //Length: 240
	}

	[Token(Token = "0x17000084")]
	public Vector3 origin
	{
		[Address(RVA = "0x19FE978", Offset = "0x19FE978", Length = "0xC")]
		[Token(Token = "0x60002E8")]
		 get { } //Length: 12
		[Address(RVA = "0x19FE984", Offset = "0x19FE984", Length = "0xC")]
		[Token(Token = "0x60002E9")]
		 set { } //Length: 12
	}

	[Address(RVA = "0x19FE880", Offset = "0x19FE880", Length = "0xF8")]
	[Token(Token = "0x60002E7")]
	public Ray(Vector3 origin, Vector3 direction) { }

	[Address(RVA = "0x19FE990", Offset = "0x19FE990", Length = "0xC")]
	[Token(Token = "0x60002EA")]
	public Vector3 get_direction() { }

	[Address(RVA = "0x19FE978", Offset = "0x19FE978", Length = "0xC")]
	[Token(Token = "0x60002E8")]
	public Vector3 get_origin() { }

	[Address(RVA = "0x19FEA8C", Offset = "0x19FEA8C", Length = "0x28")]
	[Token(Token = "0x60002EC")]
	public Vector3 GetPoint(float distance) { }

	[Address(RVA = "0x19FE99C", Offset = "0x19FE99C", Length = "0xF0")]
	[Token(Token = "0x60002EB")]
	public void set_direction(Vector3 value) { }

	[Address(RVA = "0x19FE984", Offset = "0x19FE984", Length = "0xC")]
	[Token(Token = "0x60002E9")]
	public void set_origin(Vector3 value) { }

	[Address(RVA = "0x19FEAB4", Offset = "0x19FEAB4", Length = "0x10")]
	[Token(Token = "0x60002ED")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FEAC4", Offset = "0x19FEAC4", Length = "0x188")]
	[Token(Token = "0x60002EE")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

