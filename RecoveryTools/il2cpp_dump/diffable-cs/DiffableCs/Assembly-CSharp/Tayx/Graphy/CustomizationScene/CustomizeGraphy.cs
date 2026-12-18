namespace Tayx.Graphy.CustomizationScene;

[Token(Token = "0x2000282")]
public class CustomizeGraphy : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Header("Customize Graphy")]
	[SerializeField]
	[Token(Token = "0x4000A5F")]
	private G_CUIColorPicker m_colorPicker; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000A60")]
	private Toggle m_backgroundToggle; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000A61")]
	private Dropdown m_graphyModeDropdown; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000A62")]
	private Button m_backgroundColorButton; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000A63")]
	private Dropdown m_graphModulePositionDropdown; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Header("Fps")]
	[SerializeField]
	[Token(Token = "0x4000A64")]
	private Dropdown m_fpsModuleStateDropdown; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000A65")]
	private InputField m_goodInputField; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000A66")]
	private InputField m_cautionInputField; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000A67")]
	private Button m_goodColorButton; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000A68")]
	private Button m_cautionColorButton; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000A69")]
	private Button m_criticalColorButton; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000A6A")]
	private Slider m_timeToResetMinMaxSlider; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x4000A6B")]
	private Slider m_fpsGraphResolutionSlider; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x4000A6C")]
	private Slider m_fpsTextUpdateRateSlider; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Header("Memory")]
	[SerializeField]
	[Token(Token = "0x4000A6D")]
	private Dropdown m_ramModuleStateDropdown; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x4000A6E")]
	private Button m_reservedColorButton; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x4000A6F")]
	private Button m_allocatedColorButton; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x4000A70")]
	private Button m_monoColorButton; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x4000A71")]
	private Slider m_ramGraphResolutionSlider; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	[Token(Token = "0x4000A72")]
	private Slider m_ramTextUpdateRateSlider; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Header("Audio")]
	[SerializeField]
	[Token(Token = "0x4000A73")]
	private Dropdown m_audioModuleStateDropdown; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	[Token(Token = "0x4000A74")]
	private Button m_audioGraphColorButton; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	[Token(Token = "0x4000A75")]
	private Dropdown m_findAudioListenerDropdown; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x4000A76")]
	private Dropdown m_fttWindowDropdown; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x4000A77")]
	private Slider m_spectrumSizeSlider; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	[Token(Token = "0x4000A78")]
	private Slider m_audioGraphResolutionSlider; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	[Token(Token = "0x4000A79")]
	private Slider m_audioTextUpdateRateSlider; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Header("Advanced")]
	[SerializeField]
	[Token(Token = "0x4000A7A")]
	private Dropdown m_advancedModulePositionDropdown; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x4000A7B")]
	private Toggle m_advancedModuleToggle; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Header("Other")]
	[SerializeField]
	[Token(Token = "0x4000A7C")]
	private Button m_musicButton; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[Token(Token = "0x4000A7D")]
	private Button m_sfxButton; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Token(Token = "0x4000A7E")]
	private Slider m_musicVolumeSlider; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x4000A7F")]
	private Slider m_sfxVolumeSlider; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Token(Token = "0x4000A80")]
	private AudioSource m_musicAudioSource; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	[Token(Token = "0x4000A81")]
	private AudioSource m_sfxAudioSource; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	[Token(Token = "0x4000A82")]
	private List<AudioClip> m_sfxAudioClips; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000A83")]
	private GraphyManager m_graphyManager; //Field offset: 0x140

	[Address(RVA = "0xE92DAC", Offset = "0xE92DAC", Length = "0x7C")]
	[Token(Token = "0x6000DC3")]
	public CustomizeGraphy() { }

	[Address(RVA = "0xE92E28", Offset = "0xE92E28", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC4")]
	private void <SetupCallbacks>b__38_0(bool value) { }

	[Address(RVA = "0xE92E44", Offset = "0xE92E44", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC5")]
	private void <SetupCallbacks>b__38_1() { }

	[Address(RVA = "0xE93658", Offset = "0xE93658", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD2")]
	private void <SetupCallbacks>b__38_10(float value) { }

	[Address(RVA = "0xE93688", Offset = "0xE93688", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD3")]
	private void <SetupCallbacks>b__38_11(float value) { }

	[Address(RVA = "0xE936B8", Offset = "0xE936B8", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD4")]
	private void <SetupCallbacks>b__38_12(float value) { }

	[Address(RVA = "0xE936E8", Offset = "0xE936E8", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD5")]
	private void <SetupCallbacks>b__38_13(int value) { }

	[Address(RVA = "0xE93700", Offset = "0xE93700", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD6")]
	private void <SetupCallbacks>b__38_14() { }

	[Address(RVA = "0xE938A4", Offset = "0xE938A4", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD8")]
	private void <SetupCallbacks>b__38_15() { }

	[Address(RVA = "0xE93A48", Offset = "0xE93A48", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDA")]
	private void <SetupCallbacks>b__38_16() { }

	[Address(RVA = "0xE93BEC", Offset = "0xE93BEC", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDC")]
	private void <SetupCallbacks>b__38_17(float value) { }

	[Address(RVA = "0xE93C1C", Offset = "0xE93C1C", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDD")]
	private void <SetupCallbacks>b__38_18(float value) { }

	[Address(RVA = "0xE93C4C", Offset = "0xE93C4C", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDE")]
	private void <SetupCallbacks>b__38_19(int value) { }

	[Address(RVA = "0xE92FE8", Offset = "0xE92FE8", Length = "0xBC")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC7")]
	private void <SetupCallbacks>b__38_2(int value) { }

	[Address(RVA = "0xE93C64", Offset = "0xE93C64", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDF")]
	private void <SetupCallbacks>b__38_20() { }

	[Address(RVA = "0xE93E08", Offset = "0xE93E08", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE1")]
	private void <SetupCallbacks>b__38_21(int value) { }

	[Address(RVA = "0xE93E20", Offset = "0xE93E20", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE2")]
	private void <SetupCallbacks>b__38_22(int value) { }

	[Address(RVA = "0xE93E38", Offset = "0xE93E38", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE3")]
	private void <SetupCallbacks>b__38_23(float value) { }

	[Address(RVA = "0xE93E68", Offset = "0xE93E68", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE4")]
	private void <SetupCallbacks>b__38_24(float value) { }

	[Address(RVA = "0xE93E98", Offset = "0xE93E98", Length = "0x30")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE5")]
	private void <SetupCallbacks>b__38_25(float value) { }

	[Address(RVA = "0xE93EC8", Offset = "0xE93EC8", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE6")]
	private void <SetupCallbacks>b__38_26(int value) { }

	[Address(RVA = "0xE93EE0", Offset = "0xE93EE0", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE7")]
	private void <SetupCallbacks>b__38_27(bool value) { }

	[Address(RVA = "0xE93F04", Offset = "0xE93F04", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE8")]
	private void <SetupCallbacks>b__38_28(float value) { }

	[Address(RVA = "0xE93F28", Offset = "0xE93F28", Length = "0x24")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE9")]
	private void <SetupCallbacks>b__38_29(float value) { }

	[Address(RVA = "0xE930A4", Offset = "0xE930A4", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC8")]
	private void <SetupCallbacks>b__38_3(int value) { }

	[Address(RVA = "0xE92F28", Offset = "0xE92F28", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC6")]
	private void <SetupCallbacks>b__38_30(Color color) { }

	[Address(RVA = "0xE93250", Offset = "0xE93250", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCD")]
	private void <SetupCallbacks>b__38_31(Color color) { }

	[Address(RVA = "0xE933F4", Offset = "0xE933F4", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCF")]
	private void <SetupCallbacks>b__38_32(Color color) { }

	[Address(RVA = "0xE93598", Offset = "0xE93598", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD1")]
	private void <SetupCallbacks>b__38_33(Color color) { }

	[Address(RVA = "0xE937E4", Offset = "0xE937E4", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD7")]
	private void <SetupCallbacks>b__38_34(Color color) { }

	[Address(RVA = "0xE93988", Offset = "0xE93988", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD9")]
	private void <SetupCallbacks>b__38_35(Color color) { }

	[Address(RVA = "0xE93B2C", Offset = "0xE93B2C", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDB")]
	private void <SetupCallbacks>b__38_36(Color color) { }

	[Address(RVA = "0xE93D48", Offset = "0xE93D48", Length = "0xC0")]
	[CompilerGenerated]
	[Token(Token = "0x6000DE0")]
	private void <SetupCallbacks>b__38_37(Color color) { }

	[Address(RVA = "0xE930BC", Offset = "0xE930BC", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000DC9")]
	private void <SetupCallbacks>b__38_4(int value) { }

	[Address(RVA = "0xE930D4", Offset = "0xE930D4", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCA")]
	private void <SetupCallbacks>b__38_5(string value) { }

	[Address(RVA = "0xE93120", Offset = "0xE93120", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCB")]
	private void <SetupCallbacks>b__38_6(string value) { }

	[Address(RVA = "0xE9316C", Offset = "0xE9316C", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCC")]
	private void <SetupCallbacks>b__38_7() { }

	[Address(RVA = "0xE93310", Offset = "0xE93310", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DCE")]
	private void <SetupCallbacks>b__38_8() { }

	[Address(RVA = "0xE934B4", Offset = "0xE934B4", Length = "0xE4")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD0")]
	private void <SetupCallbacks>b__38_9() { }

	[Address(RVA = "0xE91E38", Offset = "0xE91E38", Length = "0x78")]
	[Token(Token = "0x6000DBF")]
	private void OnEnable() { }

	[Address(RVA = "0xE92CF8", Offset = "0xE92CF8", Length = "0xB4")]
	[Token(Token = "0x6000DC2")]
	private void PlayRandomSFX() { }

	[Address(RVA = "0xE91EB0", Offset = "0xE91EB0", Length = "0xE00")]
	[Token(Token = "0x6000DC0")]
	private void SetupCallbacks() { }

	[Address(RVA = "0xE92CB0", Offset = "0xE92CB0", Length = "0x48")]
	[Token(Token = "0x6000DC1")]
	private void ToggleMusic() { }

}

