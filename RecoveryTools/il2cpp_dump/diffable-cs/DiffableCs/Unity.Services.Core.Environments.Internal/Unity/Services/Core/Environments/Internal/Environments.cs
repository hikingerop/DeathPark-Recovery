namespace Unity.Services.Core.Environments.Internal;

[Token(Token = "0x2000002")]
internal class Environments : IEnvironments, IServiceComponent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private string m_Current; //Field offset: 0x10

	[Token(Token = "0x17000001")]
	public internal override string Current
	{
		[Address(RVA = "0x199B35C", Offset = "0x199B35C", Length = "0x8")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 8
		[Address(RVA = "0x199B364", Offset = "0x199B364", Length = "0x8")]
		[Token(Token = "0x6000002")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x199B36C", Offset = "0x199B36C", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public Environments() { }

	[Address(RVA = "0x199B35C", Offset = "0x199B35C", Length = "0x8")]
	[Token(Token = "0x6000001")]
	public override string get_Current() { }

	[Address(RVA = "0x199B364", Offset = "0x199B364", Length = "0x8")]
	[Token(Token = "0x6000002")]
	internal void set_Current(string value) { }

}

