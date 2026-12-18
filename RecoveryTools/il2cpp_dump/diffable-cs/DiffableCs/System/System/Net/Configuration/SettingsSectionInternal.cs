namespace System.Net.Configuration;

[Token(Token = "0x2000292")]
internal sealed class SettingsSectionInternal
{
	[Token(Token = "0x4000B10")]
	private static readonly SettingsSectionInternal instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B11")]
	internal readonly bool HttpListenerUnescapeRequestUrl; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B12")]
	internal readonly IPProtectionLevel IPProtectionLevel; //Field offset: 0x14

	[Token(Token = "0x170003C5")]
	internal bool Ipv6Enabled
	{
		[Address(RVA = "0x16C2578", Offset = "0x16C2578", Length = "0x8")]
		[Token(Token = "0x60010DE")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003C4")]
	internal static SettingsSectionInternal Section
	{
		[Address(RVA = "0x16C2520", Offset = "0x16C2520", Length = "0x58")]
		[Token(Token = "0x60010DD")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x16C2598", Offset = "0x16C2598", Length = "0x6C")]
	[Token(Token = "0x60010E0")]
	private static SettingsSectionInternal() { }

	[Address(RVA = "0x16C2580", Offset = "0x16C2580", Length = "0x18")]
	[Token(Token = "0x60010DF")]
	public SettingsSectionInternal() { }

	[Address(RVA = "0x16C2578", Offset = "0x16C2578", Length = "0x8")]
	[Token(Token = "0x60010DE")]
	internal bool get_Ipv6Enabled() { }

	[Address(RVA = "0x16C2520", Offset = "0x16C2520", Length = "0x58")]
	[Token(Token = "0x60010DD")]
	internal static SettingsSectionInternal get_Section() { }

}

