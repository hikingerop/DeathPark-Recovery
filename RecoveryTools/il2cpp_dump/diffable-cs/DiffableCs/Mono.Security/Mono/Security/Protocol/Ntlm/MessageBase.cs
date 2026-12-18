namespace Mono.Security.Protocol.Ntlm;

[Token(Token = "0x200001F")]
public abstract class MessageBase
{
	[Token(Token = "0x400008A")]
	private static Byte[] header; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400008B")]
	private int _type; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400008C")]
	private NtlmFlags _flags; //Field offset: 0x14

	[Token(Token = "0x17000050")]
	public NtlmFlags Flags
	{
		[Address(RVA = "0x110709C", Offset = "0x110709C", Length = "0x8")]
		[Token(Token = "0x60000FC")]
		 get { } //Length: 8
		[Address(RVA = "0x11070A4", Offset = "0x11070A4", Length = "0x8")]
		[Token(Token = "0x60000FD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	public int Type
	{
		[Address(RVA = "0x11070AC", Offset = "0x11070AC", Length = "0x8")]
		[Token(Token = "0x60000FE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1107460", Offset = "0x1107460", Length = "0x94")]
	[Token(Token = "0x6000103")]
	private static MessageBase() { }

	[Address(RVA = "0x1107074", Offset = "0x1107074", Length = "0x28")]
	[Token(Token = "0x60000FB")]
	protected MessageBase(int messageType) { }

	[Address(RVA = "0x110734C", Offset = "0x110734C", Length = "0x114")]
	[Token(Token = "0x6000101")]
	protected bool CheckHeader(Byte[] message) { }

	[Address(RVA = "0x11071B4", Offset = "0x11071B4", Length = "0x198")]
	[Token(Token = "0x6000100")]
	protected override void Decode(Byte[] message) { }

	[Address(RVA = "0x110709C", Offset = "0x110709C", Length = "0x8")]
	[Token(Token = "0x60000FC")]
	public NtlmFlags get_Flags() { }

	[Address(RVA = "0x11070AC", Offset = "0x11070AC", Length = "0x8")]
	[Token(Token = "0x60000FE")]
	public int get_Type() { }

	[Token(Token = "0x6000102")]
	public abstract Byte[] GetBytes() { }

	[Address(RVA = "0x11070B4", Offset = "0x11070B4", Length = "0x100")]
	[Token(Token = "0x60000FF")]
	protected Byte[] PrepareMessage(int messageSize) { }

	[Address(RVA = "0x11070A4", Offset = "0x11070A4", Length = "0x8")]
	[Token(Token = "0x60000FD")]
	public void set_Flags(NtlmFlags value) { }

}

