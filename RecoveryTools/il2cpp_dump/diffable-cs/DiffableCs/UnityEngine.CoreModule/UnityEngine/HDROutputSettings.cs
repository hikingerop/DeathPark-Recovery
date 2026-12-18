namespace UnityEngine;

[NativeHeader("Runtime/GfxDevice/HDROutputSettings.h")]
[Token(Token = "0x20000C5")]
[UsedByNativeCode]
public class HDROutputSettings
{
	[Token(Token = "0x400023E")]
	public static HDROutputSettings[] displays; //Field offset: 0x0
	[Token(Token = "0x400023F")]
	private static HDROutputSettings _mainDisplay; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400023D")]
	private int m_DisplayIndex; //Field offset: 0x10

	[Token(Token = "0x170000B6")]
	public bool active
	{
		[Address(RVA = "0x1A04060", Offset = "0x1A04060", Length = "0x78")]
		[Token(Token = "0x60003C0")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B8")]
	public bool automaticHDRTonemapping
	{
		[Address(RVA = "0x1A041C8", Offset = "0x1A041C8", Length = "0x78")]
		[Token(Token = "0x60003C2")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B7")]
	public bool available
	{
		[Address(RVA = "0x1A04114", Offset = "0x1A04114", Length = "0x78")]
		[Token(Token = "0x60003C1")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B9")]
	public ColorGamut displayColorGamut
	{
		[Address(RVA = "0x1A0427C", Offset = "0x1A0427C", Length = "0x78")]
		[Token(Token = "0x60003C3")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000BA")]
	public GraphicsFormat graphicsFormat
	{
		[Address(RVA = "0x1A04330", Offset = "0x1A04330", Length = "0x78")]
		[Token(Token = "0x60003C4")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000BF")]
	public bool HDRModeChangeRequested
	{
		[Address(RVA = "0x1A046B4", Offset = "0x1A046B4", Length = "0x78")]
		[Token(Token = "0x60003C9")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000B5")]
	public static HDROutputSettings main
	{
		[Address(RVA = "0x1A04008", Offset = "0x1A04008", Length = "0x58")]
		[Token(Token = "0x60003BF")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000BC")]
	public int maxFullFrameToneMapLuminance
	{
		[Address(RVA = "0x1A04498", Offset = "0x1A04498", Length = "0x78")]
		[Token(Token = "0x60003C6")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000BD")]
	public int maxToneMapLuminance
	{
		[Address(RVA = "0x1A0454C", Offset = "0x1A0454C", Length = "0x78")]
		[Token(Token = "0x60003C7")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000BE")]
	public int minToneMapLuminance
	{
		[Address(RVA = "0x1A04600", Offset = "0x1A04600", Length = "0x78")]
		[Token(Token = "0x60003C8")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000BB")]
	public float paperWhiteNits
	{
		[Address(RVA = "0x1A043E4", Offset = "0x1A043E4", Length = "0x78")]
		[Token(Token = "0x60003C5")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A04768", Offset = "0x1A04768", Length = "0xE0")]
	[Token(Token = "0x60003D4")]
	private static HDROutputSettings() { }

	[Address(RVA = "0x1A03FEC", Offset = "0x1A03FEC", Length = "0x1C")]
	[Token(Token = "0x60003BE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal HDROutputSettings() { }

	[Address(RVA = "0x1A04060", Offset = "0x1A04060", Length = "0x78")]
	[Token(Token = "0x60003C0")]
	public bool get_active() { }

	[Address(RVA = "0x1A041C8", Offset = "0x1A041C8", Length = "0x78")]
	[Token(Token = "0x60003C2")]
	public bool get_automaticHDRTonemapping() { }

	[Address(RVA = "0x1A04114", Offset = "0x1A04114", Length = "0x78")]
	[Token(Token = "0x60003C1")]
	public bool get_available() { }

	[Address(RVA = "0x1A0427C", Offset = "0x1A0427C", Length = "0x78")]
	[Token(Token = "0x60003C3")]
	public ColorGamut get_displayColorGamut() { }

	[Address(RVA = "0x1A04330", Offset = "0x1A04330", Length = "0x78")]
	[Token(Token = "0x60003C4")]
	public GraphicsFormat get_graphicsFormat() { }

	[Address(RVA = "0x1A046B4", Offset = "0x1A046B4", Length = "0x78")]
	[Token(Token = "0x60003C9")]
	public bool get_HDRModeChangeRequested() { }

	[Address(RVA = "0x1A04008", Offset = "0x1A04008", Length = "0x58")]
	[Token(Token = "0x60003BF")]
	public static HDROutputSettings get_main() { }

	[Address(RVA = "0x1A04498", Offset = "0x1A04498", Length = "0x78")]
	[Token(Token = "0x60003C6")]
	public int get_maxFullFrameToneMapLuminance() { }

	[Address(RVA = "0x1A0454C", Offset = "0x1A0454C", Length = "0x78")]
	[Token(Token = "0x60003C7")]
	public int get_maxToneMapLuminance() { }

	[Address(RVA = "0x1A04600", Offset = "0x1A04600", Length = "0x78")]
	[Token(Token = "0x60003C8")]
	public int get_minToneMapLuminance() { }

	[Address(RVA = "0x1A043E4", Offset = "0x1A043E4", Length = "0x78")]
	[Token(Token = "0x60003C5")]
	public float get_paperWhiteNits() { }

	[Address(RVA = "0x1A040D8", Offset = "0x1A040D8", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetActive", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CA")]
	private static bool GetActive(int displayIndex) { }

	[Address(RVA = "0x1A04240", Offset = "0x1A04240", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetAutomaticHDRTonemapping", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CC")]
	private static bool GetAutomaticHDRTonemapping(int displayIndex) { }

	[Address(RVA = "0x1A0418C", Offset = "0x1A0418C", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetAvailable", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CB")]
	private static bool GetAvailable(int displayIndex) { }

	[Address(RVA = "0x1A042F4", Offset = "0x1A042F4", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetDisplayColorGamut", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CD")]
	private static ColorGamut GetDisplayColorGamut(int displayIndex) { }

	[Address(RVA = "0x1A043A8", Offset = "0x1A043A8", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetGraphicsFormat", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CE")]
	private static GraphicsFormat GetGraphicsFormat(int displayIndex) { }

	[Address(RVA = "0x1A0472C", Offset = "0x1A0472C", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetHDRModeChangeRequested", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003D3")]
	private static bool GetHDRModeChangeRequested(int displayIndex) { }

	[Address(RVA = "0x1A04510", Offset = "0x1A04510", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetMaxFullFrameToneMapLuminance", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003D0")]
	private static int GetMaxFullFrameToneMapLuminance(int displayIndex) { }

	[Address(RVA = "0x1A045C4", Offset = "0x1A045C4", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetMaxToneMapLuminance", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003D1")]
	private static int GetMaxToneMapLuminance(int displayIndex) { }

	[Address(RVA = "0x1A04678", Offset = "0x1A04678", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetMinToneMapLuminance", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003D2")]
	private static int GetMinToneMapLuminance(int displayIndex) { }

	[Address(RVA = "0x1A0445C", Offset = "0x1A0445C", Length = "0x3C")]
	[FreeFunction("HDROutputSettingsBindings::GetPaperWhiteNits", HasExplicitThis = False, ThrowsException = True)]
	[Token(Token = "0x60003CF")]
	private static float GetPaperWhiteNits(int displayIndex) { }

}

