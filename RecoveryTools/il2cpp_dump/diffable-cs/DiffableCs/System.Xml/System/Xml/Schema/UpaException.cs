namespace System.Xml.Schema;

[Token(Token = "0x200015D")]
internal class UpaException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000750")]
	private object particle1; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000751")]
	private object particle2; //Field offset: 0x98

	[Token(Token = "0x170003E1")]
	public object Particle1
	{
		[Address(RVA = "0x16919E0", Offset = "0x16919E0", Length = "0x8")]
		[Token(Token = "0x6000EE4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003E2")]
	public object Particle2
	{
		[Address(RVA = "0x16919E8", Offset = "0x16919E8", Length = "0x8")]
		[Token(Token = "0x6000EE5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1691970", Offset = "0x1691970", Length = "0x70")]
	[Token(Token = "0x6000EE3")]
	public UpaException(object particle1, object particle2) { }

	[Address(RVA = "0x16919E0", Offset = "0x16919E0", Length = "0x8")]
	[Token(Token = "0x6000EE4")]
	public object get_Particle1() { }

	[Address(RVA = "0x16919E8", Offset = "0x16919E8", Length = "0x8")]
	[Token(Token = "0x6000EE5")]
	public object get_Particle2() { }

}

