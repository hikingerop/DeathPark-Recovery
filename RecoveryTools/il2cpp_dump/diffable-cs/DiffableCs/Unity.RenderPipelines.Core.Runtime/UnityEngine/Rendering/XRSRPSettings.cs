namespace UnityEngine.Rendering;

[Token(Token = "0x200021E")]
public class XRSRPSettings
{

	[Token(Token = "0x170001E6")]
	public static bool enabled
	{
		[Address(RVA = "0x195CAA8", Offset = "0x195CAA8", Length = "0x8")]
		[Token(Token = "0x6000EB2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001EA")]
	public static RenderTextureDescriptor eyeTextureDesc
	{
		[Address(RVA = "0x195CB3C", Offset = "0x195CB3C", Length = "0x24")]
		[Token(Token = "0x6000EB6")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170001EC")]
	public static int eyeTextureHeight
	{
		[Address(RVA = "0x195CB68", Offset = "0x195CB68", Length = "0x8")]
		[Token(Token = "0x6000EB8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001EB")]
	public static int eyeTextureWidth
	{
		[Address(RVA = "0x195CB60", Offset = "0x195CB60", Length = "0x8")]
		[Token(Token = "0x6000EB7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E7")]
	public static bool isDeviceActive
	{
		[Address(RVA = "0x195CAB0", Offset = "0x195CAB0", Length = "0x8")]
		[Token(Token = "0x6000EB3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E8")]
	public static string loadedDeviceName
	{
		[Address(RVA = "0x195CAB8", Offset = "0x195CAB8", Length = "0x40")]
		[Token(Token = "0x6000EB4")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170001EE")]
	public static int mirrorViewMode
	{
		[Address(RVA = "0x195CB7C", Offset = "0x195CB7C", Length = "0x8")]
		[Token(Token = "0x6000EBB")]
		 get { } //Length: 8
		[Address(RVA = "0x195CB84", Offset = "0x195CB84", Length = "0x4")]
		[Token(Token = "0x6000EBC")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170001ED")]
	public static float occlusionMeshScale
	{
		[Address(RVA = "0x195CB70", Offset = "0x195CB70", Length = "0x8")]
		[Token(Token = "0x6000EB9")]
		 get { } //Length: 8
		[Address(RVA = "0x195CB78", Offset = "0x195CB78", Length = "0x4")]
		[Token(Token = "0x6000EBA")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170001E9")]
	public static String[] supportedDevices
	{
		[Address(RVA = "0x195CAF8", Offset = "0x195CAF8", Length = "0x44")]
		[Token(Token = "0x6000EB5")]
		 get { } //Length: 68
	}

	[Address(RVA = "0x195CB88", Offset = "0x195CB88", Length = "0x8")]
	[Token(Token = "0x6000EBD")]
	public XRSRPSettings() { }

	[Address(RVA = "0x195CAA8", Offset = "0x195CAA8", Length = "0x8")]
	[Token(Token = "0x6000EB2")]
	public static bool get_enabled() { }

	[Address(RVA = "0x195CB3C", Offset = "0x195CB3C", Length = "0x24")]
	[Token(Token = "0x6000EB6")]
	public static RenderTextureDescriptor get_eyeTextureDesc() { }

	[Address(RVA = "0x195CB68", Offset = "0x195CB68", Length = "0x8")]
	[Token(Token = "0x6000EB8")]
	public static int get_eyeTextureHeight() { }

	[Address(RVA = "0x195CB60", Offset = "0x195CB60", Length = "0x8")]
	[Token(Token = "0x6000EB7")]
	public static int get_eyeTextureWidth() { }

	[Address(RVA = "0x195CAB0", Offset = "0x195CAB0", Length = "0x8")]
	[Token(Token = "0x6000EB3")]
	public static bool get_isDeviceActive() { }

	[Address(RVA = "0x195CAB8", Offset = "0x195CAB8", Length = "0x40")]
	[Token(Token = "0x6000EB4")]
	public static string get_loadedDeviceName() { }

	[Address(RVA = "0x195CB7C", Offset = "0x195CB7C", Length = "0x8")]
	[Token(Token = "0x6000EBB")]
	public static int get_mirrorViewMode() { }

	[Address(RVA = "0x195CB70", Offset = "0x195CB70", Length = "0x8")]
	[Token(Token = "0x6000EB9")]
	public static float get_occlusionMeshScale() { }

	[Address(RVA = "0x195CAF8", Offset = "0x195CAF8", Length = "0x44")]
	[Token(Token = "0x6000EB5")]
	public static String[] get_supportedDevices() { }

	[Address(RVA = "0x195CB84", Offset = "0x195CB84", Length = "0x4")]
	[Token(Token = "0x6000EBC")]
	public static void set_mirrorViewMode(int value) { }

	[Address(RVA = "0x195CB78", Offset = "0x195CB78", Length = "0x4")]
	[Token(Token = "0x6000EBA")]
	public static void set_occlusionMeshScale(float value) { }

}

