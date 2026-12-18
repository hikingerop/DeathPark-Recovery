namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002CD")]
public sealed class CspParameters
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C2B")]
	public int ProviderType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C2C")]
	public string ProviderName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C2D")]
	public string KeyContainerName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C2E")]
	public int KeyNumber; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000C2F")]
	private int m_flags; //Field offset: 0x2C

	[Token(Token = "0x1700026C")]
	public CspProviderFlags Flags
	{
		[Address(RVA = "0x116E1D0", Offset = "0x116E1D0", Length = "0x8")]
		[Token(Token = "0x60017C1")]
		 get { } //Length: 8
		[Address(RVA = "0x116E1D8", Offset = "0x116E1D8", Length = "0xDC")]
		[Token(Token = "0x60017C2")]
		 set { } //Length: 220
	}

	[Address(RVA = "0x116E2B4", Offset = "0x116E2B4", Length = "0x2C")]
	[Token(Token = "0x60017C3")]
	public CspParameters() { }

	[Address(RVA = "0x116E324", Offset = "0x116E324", Length = "0x34")]
	[Token(Token = "0x60017C4")]
	public CspParameters(int dwTypeIn) { }

	[Address(RVA = "0x116E2E0", Offset = "0x116E2E0", Length = "0x44")]
	[Token(Token = "0x60017C5")]
	public CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn) { }

	[Address(RVA = "0x116E358", Offset = "0x116E358", Length = "0x50")]
	[Token(Token = "0x60017C6")]
	internal CspParameters(int providerType, string providerName, string keyContainerName, CspProviderFlags flags) { }

	[Address(RVA = "0x116E1D0", Offset = "0x116E1D0", Length = "0x8")]
	[Token(Token = "0x60017C1")]
	public CspProviderFlags get_Flags() { }

	[Address(RVA = "0x116E1D8", Offset = "0x116E1D8", Length = "0xDC")]
	[Token(Token = "0x60017C2")]
	public void set_Flags(CspProviderFlags value) { }

}

