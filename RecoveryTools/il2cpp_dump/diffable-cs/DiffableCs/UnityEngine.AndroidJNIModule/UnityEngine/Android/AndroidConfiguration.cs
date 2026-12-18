namespace UnityEngine.Android;

[NativeAsStruct]
[NativeType(Header = "Modules/AndroidJNI/Public/AndroidConfiguration.bindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000020")]
public sealed class AndroidConfiguration
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000060")]
	private int <colorMode>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000061")]
	private int <densityDpi>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000062")]
	private float <fontScale>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000063")]
	private int <fontWeightAdjustment>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000064")]
	private AndroidKeyboard <keyboard>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000065")]
	private AndroidHardwareKeyboardHidden <hardKeyboardHidden>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000066")]
	private AndroidKeyboardHidden <keyboardHidden>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000067")]
	private int <mobileCountryCode>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000068")]
	private int <mobileNetworkCode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000069")]
	private AndroidNavigation <navigation>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400006A")]
	private AndroidNavigationHidden <navigationHidden>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400006B")]
	private AndroidOrientation <orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400006C")]
	private int <screenHeightDp>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400006D")]
	private int <screenWidthDp>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400006E")]
	private int <smallestScreenWidthDp>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400006F")]
	private int <screenLayout>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000070")]
	private AndroidTouchScreen <touchScreen>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000071")]
	private int <uiMode>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000072")]
	private string <primaryLocaleCountry>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000073")]
	private string <primaryLocaleLanguage>k__BackingField; //Field offset: 0x60

	[Token(Token = "0x17000006")]
	private int colorMode
	{
		[Address(RVA = "0x19E2A7C", Offset = "0x19E2A7C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000236")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public AndroidColorModeHdr colorModeHdr
	{
		[Address(RVA = "0x19E2C14", Offset = "0x19E2C14", Length = "0xC")]
		[Token(Token = "0x600024B")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001C")]
	public AndroidColorModeWideColorGamut colorModeWideColorGamut
	{
		[Address(RVA = "0x19E2C20", Offset = "0x19E2C20", Length = "0xC")]
		[Token(Token = "0x600024C")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000007")]
	public int densityDpi
	{
		[Address(RVA = "0x19E2A84", Offset = "0x19E2A84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000237")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	public float fontScale
	{
		[Address(RVA = "0x19E2A8C", Offset = "0x19E2A8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000238")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public int fontWeightAdjustment
	{
		[Address(RVA = "0x19E2A94", Offset = "0x19E2A94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000239")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public AndroidHardwareKeyboardHidden hardKeyboardHidden
	{
		[Address(RVA = "0x19E2AA4", Offset = "0x19E2AA4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public AndroidKeyboard keyboard
	{
		[Address(RVA = "0x19E2A9C", Offset = "0x19E2A9C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public AndroidKeyboardHidden keyboardHidden
	{
		[Address(RVA = "0x19E2AAC", Offset = "0x19E2AAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public AndroidLocale[] locales
	{
		[Address(RVA = "0x19E2B1C", Offset = "0x19E2B1C", Length = "0xF8")]
		[Token(Token = "0x600024A")]
		 get { } //Length: 248
	}

	[Token(Token = "0x1700000D")]
	public int mobileCountryCode
	{
		[Address(RVA = "0x19E2AB4", Offset = "0x19E2AB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public int mobileNetworkCode
	{
		[Address(RVA = "0x19E2ABC", Offset = "0x19E2ABC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public AndroidNavigation navigation
	{
		[Address(RVA = "0x19E2AC4", Offset = "0x19E2AC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600023F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public AndroidNavigationHidden navigationHidden
	{
		[Address(RVA = "0x19E2ACC", Offset = "0x19E2ACC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000240")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public AndroidOrientation orientation
	{
		[Address(RVA = "0x19E2AD4", Offset = "0x19E2AD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000241")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	private string primaryLocaleCountry
	{
		[Address(RVA = "0x19E2B0C", Offset = "0x19E2B0C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000248")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	private string primaryLocaleLanguage
	{
		[Address(RVA = "0x19E2B14", Offset = "0x19E2B14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000249")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	public int screenHeightDp
	{
		[Address(RVA = "0x19E2ADC", Offset = "0x19E2ADC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000242")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	private int screenLayout
	{
		[Address(RVA = "0x19E2AF4", Offset = "0x19E2AF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000245")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public AndroidScreenLayoutDirection screenLayoutDirection
	{
		[Address(RVA = "0x19E2C2C", Offset = "0x19E2C2C", Length = "0xC")]
		[Token(Token = "0x600024D")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001E")]
	public AndroidScreenLayoutLong screenLayoutLong
	{
		[Address(RVA = "0x19E2C38", Offset = "0x19E2C38", Length = "0xC")]
		[Token(Token = "0x600024E")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001F")]
	public AndroidScreenLayoutRound screenLayoutRound
	{
		[Address(RVA = "0x19E2C44", Offset = "0x19E2C44", Length = "0xC")]
		[Token(Token = "0x600024F")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000020")]
	public AndroidScreenLayoutSize screenLayoutSize
	{
		[Address(RVA = "0x19E2C50", Offset = "0x19E2C50", Length = "0xC")]
		[Token(Token = "0x6000250")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000013")]
	public int screenWidthDp
	{
		[Address(RVA = "0x19E2AE4", Offset = "0x19E2AE4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000243")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public int smallestScreenWidthDp
	{
		[Address(RVA = "0x19E2AEC", Offset = "0x19E2AEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000244")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000016")]
	public AndroidTouchScreen touchScreen
	{
		[Address(RVA = "0x19E2AFC", Offset = "0x19E2AFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000246")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	private int uiMode
	{
		[Address(RVA = "0x19E2B04", Offset = "0x19E2B04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000247")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000021")]
	public AndroidUIModeNight uiModeNight
	{
		[Address(RVA = "0x19E2C5C", Offset = "0x19E2C5C", Length = "0xC")]
		[Token(Token = "0x6000251")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000022")]
	public AndroidUIModeType uiModeType
	{
		[Address(RVA = "0x19E2C68", Offset = "0x19E2C68", Length = "0xC")]
		[Token(Token = "0x6000252")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x19E2A7C", Offset = "0x19E2A7C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000236")]
	private int get_colorMode() { }

	[Address(RVA = "0x19E2C14", Offset = "0x19E2C14", Length = "0xC")]
	[Token(Token = "0x600024B")]
	public AndroidColorModeHdr get_colorModeHdr() { }

	[Address(RVA = "0x19E2C20", Offset = "0x19E2C20", Length = "0xC")]
	[Token(Token = "0x600024C")]
	public AndroidColorModeWideColorGamut get_colorModeWideColorGamut() { }

	[Address(RVA = "0x19E2A84", Offset = "0x19E2A84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000237")]
	public int get_densityDpi() { }

	[Address(RVA = "0x19E2A8C", Offset = "0x19E2A8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000238")]
	public float get_fontScale() { }

	[Address(RVA = "0x19E2A94", Offset = "0x19E2A94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000239")]
	public int get_fontWeightAdjustment() { }

	[Address(RVA = "0x19E2AA4", Offset = "0x19E2AA4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023B")]
	public AndroidHardwareKeyboardHidden get_hardKeyboardHidden() { }

	[Address(RVA = "0x19E2A9C", Offset = "0x19E2A9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023A")]
	public AndroidKeyboard get_keyboard() { }

	[Address(RVA = "0x19E2AAC", Offset = "0x19E2AAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023C")]
	public AndroidKeyboardHidden get_keyboardHidden() { }

	[Address(RVA = "0x19E2B1C", Offset = "0x19E2B1C", Length = "0xF8")]
	[Token(Token = "0x600024A")]
	public AndroidLocale[] get_locales() { }

	[Address(RVA = "0x19E2AB4", Offset = "0x19E2AB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023D")]
	public int get_mobileCountryCode() { }

	[Address(RVA = "0x19E2ABC", Offset = "0x19E2ABC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023E")]
	public int get_mobileNetworkCode() { }

	[Address(RVA = "0x19E2AC4", Offset = "0x19E2AC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600023F")]
	public AndroidNavigation get_navigation() { }

	[Address(RVA = "0x19E2ACC", Offset = "0x19E2ACC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000240")]
	public AndroidNavigationHidden get_navigationHidden() { }

	[Address(RVA = "0x19E2AD4", Offset = "0x19E2AD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000241")]
	public AndroidOrientation get_orientation() { }

	[Address(RVA = "0x19E2B0C", Offset = "0x19E2B0C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000248")]
	private string get_primaryLocaleCountry() { }

	[Address(RVA = "0x19E2B14", Offset = "0x19E2B14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000249")]
	private string get_primaryLocaleLanguage() { }

	[Address(RVA = "0x19E2ADC", Offset = "0x19E2ADC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000242")]
	public int get_screenHeightDp() { }

	[Address(RVA = "0x19E2AF4", Offset = "0x19E2AF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000245")]
	private int get_screenLayout() { }

	[Address(RVA = "0x19E2C2C", Offset = "0x19E2C2C", Length = "0xC")]
	[Token(Token = "0x600024D")]
	public AndroidScreenLayoutDirection get_screenLayoutDirection() { }

	[Address(RVA = "0x19E2C38", Offset = "0x19E2C38", Length = "0xC")]
	[Token(Token = "0x600024E")]
	public AndroidScreenLayoutLong get_screenLayoutLong() { }

	[Address(RVA = "0x19E2C44", Offset = "0x19E2C44", Length = "0xC")]
	[Token(Token = "0x600024F")]
	public AndroidScreenLayoutRound get_screenLayoutRound() { }

	[Address(RVA = "0x19E2C50", Offset = "0x19E2C50", Length = "0xC")]
	[Token(Token = "0x6000250")]
	public AndroidScreenLayoutSize get_screenLayoutSize() { }

	[Address(RVA = "0x19E2AE4", Offset = "0x19E2AE4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000243")]
	public int get_screenWidthDp() { }

	[Address(RVA = "0x19E2AEC", Offset = "0x19E2AEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000244")]
	public int get_smallestScreenWidthDp() { }

	[Address(RVA = "0x19E2AFC", Offset = "0x19E2AFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000246")]
	public AndroidTouchScreen get_touchScreen() { }

	[Address(RVA = "0x19E2B04", Offset = "0x19E2B04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000247")]
	private int get_uiMode() { }

	[Address(RVA = "0x19E2C5C", Offset = "0x19E2C5C", Length = "0xC")]
	[Token(Token = "0x6000251")]
	public AndroidUIModeNight get_uiModeNight() { }

	[Address(RVA = "0x19E2C68", Offset = "0x19E2C68", Length = "0xC")]
	[Token(Token = "0x6000252")]
	public AndroidUIModeType get_uiModeType() { }

	[Address(RVA = "0x19E2C74", Offset = "0x19E2C74", Length = "0x9B0")]
	[Preserve]
	[Token(Token = "0x6000253")]
	public virtual string ToString() { }

}

