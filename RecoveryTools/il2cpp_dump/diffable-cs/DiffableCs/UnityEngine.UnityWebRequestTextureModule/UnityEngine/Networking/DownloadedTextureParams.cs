namespace UnityEngine.Networking;

[Token(Token = "0x2000003")]
public struct DownloadedTextureParams
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000006")]
	public DownloadedTextureFlags flags; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000007")]
	public int mipmapCount; //Field offset: 0x4

	[Token(Token = "0x17000001")]
	public static DownloadedTextureParams Default
	{
		[Address(RVA = "0x1D1724C", Offset = "0x1D1724C", Length = "0x8")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public bool readable
	{
		[Address(RVA = "0x1D17254", Offset = "0x1D17254", Length = "0x10")]
		[Token(Token = "0x6000002")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1D1724C", Offset = "0x1D1724C", Length = "0x8")]
	[Token(Token = "0x6000001")]
	public static DownloadedTextureParams get_Default() { }

	[Address(RVA = "0x1D17254", Offset = "0x1D17254", Length = "0x10")]
	[Token(Token = "0x6000002")]
	public void set_readable(bool value) { }

	[Address(RVA = "0x1D17264", Offset = "0x1D17264", Length = "0x1C")]
	[Token(Token = "0x6000003")]
	private void SetFlags(DownloadedTextureFlags flgs, bool add) { }

}

