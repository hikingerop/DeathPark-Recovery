namespace Mono.Security.Interface;

[Token(Token = "0x2000029")]
public class ValidationResult
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000CB")]
	private bool trusted; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40000CC")]
	private bool user_denied; //Field offset: 0x11
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000CD")]
	private int error_code; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000CE")]
	private Nullable<MonoSslPolicyErrors> policy_errors; //Field offset: 0x18

	[Token(Token = "0x1700005D")]
	public bool Trusted
	{
		[Address(RVA = "0x1108C24", Offset = "0x1108C24", Length = "0x8")]
		[Token(Token = "0x6000121")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700005E")]
	public bool UserDenied
	{
		[Address(RVA = "0x1108C2C", Offset = "0x1108C2C", Length = "0x8")]
		[Token(Token = "0x6000122")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1108BDC", Offset = "0x1108BDC", Length = "0x48")]
	[Token(Token = "0x6000120")]
	public ValidationResult(bool trusted, bool user_denied, int error_code, Nullable<MonoSslPolicyErrors> policy_errors) { }

	[Address(RVA = "0x1108C24", Offset = "0x1108C24", Length = "0x8")]
	[Token(Token = "0x6000121")]
	public bool get_Trusted() { }

	[Address(RVA = "0x1108C2C", Offset = "0x1108C2C", Length = "0x8")]
	[Token(Token = "0x6000122")]
	public bool get_UserDenied() { }

}

