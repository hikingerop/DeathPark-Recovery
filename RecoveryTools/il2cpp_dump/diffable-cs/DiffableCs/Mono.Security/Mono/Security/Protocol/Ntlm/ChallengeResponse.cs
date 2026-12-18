namespace Mono.Security.Protocol.Ntlm;

[Obsolete("Use of this API is highly discouraged, it selects legacy-mode LM/NTLM authentication, which sends your password in very weak encryption over the wire even if the server supports the more secure NTLMv2 / NTLMv2 Session. You need to use the new `Type3Message (Type2Message)' constructor to use the more secure NTLMv2 / NTLMv2 Session authentication modes. These require the Type 2 message from the server to compute the response.")]
[Token(Token = "0x200001D")]
public class ChallengeResponse : IDisposable
{
	[Token(Token = "0x4000082")]
	private static Byte[] magic; //Field offset: 0x0
	[Token(Token = "0x4000083")]
	private static Byte[] nullEncMagic; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000084")]
	private bool _disposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000085")]
	private Byte[] _challenge; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000086")]
	private Byte[] _lmpwd; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000087")]
	private Byte[] _ntpwd; //Field offset: 0x28

	[Token(Token = "0x1700004D")]
	public Byte[] Challenge
	{
		[Address(RVA = "0x11051B8", Offset = "0x11051B8", Length = "0x120")]
		[Token(Token = "0x60000E8")]
		 set { } //Length: 288
	}

	[Token(Token = "0x1700004E")]
	public Byte[] LM
	{
		[Address(RVA = "0x110550C", Offset = "0x110550C", Length = "0x5C")]
		[Token(Token = "0x60000E9")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700004F")]
	public Byte[] NT
	{
		[Address(RVA = "0x1105844", Offset = "0x1105844", Length = "0x5C")]
		[Token(Token = "0x60000EA")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700004C")]
	public string Password
	{
		[Address(RVA = "0x1104DB0", Offset = "0x1104DB0", Length = "0x408")]
		[Token(Token = "0x60000E7")]
		 set { } //Length: 1032
	}

	[Address(RVA = "0x1105B04", Offset = "0x1105B04", Length = "0xD0")]
	[Token(Token = "0x60000F0")]
	private static ChallengeResponse() { }

	[Address(RVA = "0x1104D04", Offset = "0x1104D04", Length = "0x74")]
	[Token(Token = "0x60000E4")]
	public ChallengeResponse() { }

	[Address(RVA = "0x1104D78", Offset = "0x1104D78", Length = "0x38")]
	[Token(Token = "0x60000E5")]
	public ChallengeResponse(string password, Byte[] challenge) { }

	[Address(RVA = "0x1105364", Offset = "0x1105364", Length = "0x64")]
	[Token(Token = "0x60000EB")]
	public override void Dispose() { }

	[Address(RVA = "0x11058A0", Offset = "0x11058A0", Length = "0x6C")]
	[Token(Token = "0x60000EC")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x11052D8", Offset = "0x11052D8", Length = "0x8C")]
	[Token(Token = "0x60000E6")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x110550C", Offset = "0x110550C", Length = "0x5C")]
	[Token(Token = "0x60000E9")]
	public Byte[] get_LM() { }

	[Address(RVA = "0x1105844", Offset = "0x1105844", Length = "0x5C")]
	[Token(Token = "0x60000EA")]
	public Byte[] get_NT() { }

	[Address(RVA = "0x1105568", Offset = "0x1105568", Length = "0x2DC")]
	[Token(Token = "0x60000ED")]
	private Byte[] GetResponse(Byte[] pwd) { }

	[Address(RVA = "0x11053C8", Offset = "0x11053C8", Length = "0x144")]
	[Token(Token = "0x60000EF")]
	private Byte[] PasswordToKey(string password, int position) { }

	[Address(RVA = "0x110590C", Offset = "0x110590C", Length = "0x1F8")]
	[Token(Token = "0x60000EE")]
	private Byte[] PrepareDESKey(Byte[] key56bits, int position) { }

	[Address(RVA = "0x11051B8", Offset = "0x11051B8", Length = "0x120")]
	[Token(Token = "0x60000E8")]
	public void set_Challenge(Byte[] value) { }

	[Address(RVA = "0x1104DB0", Offset = "0x1104DB0", Length = "0x408")]
	[Token(Token = "0x60000E7")]
	public void set_Password(string value) { }

}

