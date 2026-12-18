namespace Tayx.Graphy.Audio;

[Token(Token = "0x2000028")]
public class G_AudioMonitor : MonoBehaviour
{
	[Token(Token = "0x4000111")]
	private const float m_refValue = 1; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000112")]
	private GraphyManager m_graphyManager; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000113")]
	private AudioListener m_audioListener; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000114")]
	private LookForAudioListener m_findAudioListenerInCameraIfNull; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000115")]
	private FFTWindow m_FFTWindow; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000116")]
	private int m_spectrumSize; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000117")]
	private Single[] m_spectrum; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000118")]
	private Single[] m_spectrumHighestValues; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000119")]
	private float m_maxDB; //Field offset: 0x50

	[Token(Token = "0x1700003A")]
	public float MaxDB
	{
		[Address(RVA = "0x179DD98", Offset = "0x179DD98", Length = "0x8")]
		[Token(Token = "0x60000ED")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public Single[] Spectrum
	{
		[Address(RVA = "0x179DD88", Offset = "0x179DD88", Length = "0x8")]
		[Token(Token = "0x60000EB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public bool SpectrumDataAvailable
	{
		[Address(RVA = "0x179CDE8", Offset = "0x179CDE8", Length = "0x60")]
		[Token(Token = "0x60000EE")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000039")]
	public Single[] SpectrumHighestValues
	{
		[Address(RVA = "0x179DD90", Offset = "0x179DD90", Length = "0x8")]
		[Token(Token = "0x60000EC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x179E1EC", Offset = "0x179E1EC", Length = "0x1C")]
	[Token(Token = "0x60000F8")]
	public G_AudioMonitor() { }

	[Address(RVA = "0x179DDA0", Offset = "0x179DDA0", Length = "0x4")]
	[Token(Token = "0x60000EF")]
	private void Awake() { }

	[Address(RVA = "0x179D50C", Offset = "0x179D50C", Length = "0x14")]
	[Token(Token = "0x60000F4")]
	public float dBNormalized(float db) { }

	[Address(RVA = "0x179E07C", Offset = "0x179E07C", Length = "0xA8")]
	[Token(Token = "0x60000F5")]
	private AudioListener FindAudioListener() { }

	[Address(RVA = "0x179DD98", Offset = "0x179DD98", Length = "0x8")]
	[Token(Token = "0x60000ED")]
	public float get_MaxDB() { }

	[Address(RVA = "0x179DD88", Offset = "0x179DD88", Length = "0x8")]
	[Token(Token = "0x60000EB")]
	public Single[] get_Spectrum() { }

	[Address(RVA = "0x179CDE8", Offset = "0x179CDE8", Length = "0x60")]
	[Token(Token = "0x60000EE")]
	public bool get_SpectrumDataAvailable() { }

	[Address(RVA = "0x179DD90", Offset = "0x179DD90", Length = "0x8")]
	[Token(Token = "0x60000EC")]
	public Single[] get_SpectrumHighestValues() { }

	[Address(RVA = "0x179DDA4", Offset = "0x179DDA4", Length = "0xF8")]
	[Token(Token = "0x60000F7")]
	private void Init() { }

	[Address(RVA = "0x179D4D8", Offset = "0x179D4D8", Length = "0x34")]
	[Token(Token = "0x60000F3")]
	public float lin2dB(float linear) { }

	[Address(RVA = "0x179E124", Offset = "0x179E124", Length = "0xA4")]
	[Token(Token = "0x60000F1")]
	private void OnDestroy() { }

	[Address(RVA = "0x179E1C8", Offset = "0x179E1C8", Length = "0x24")]
	[Token(Token = "0x60000F6")]
	private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode) { }

	[Address(RVA = "0x179DE9C", Offset = "0x179DE9C", Length = "0x1E0")]
	[Token(Token = "0x60000F0")]
	private void Update() { }

	[Address(RVA = "0x179DBD4", Offset = "0x179DBD4", Length = "0xD4")]
	[Token(Token = "0x60000F2")]
	public void UpdateParameters() { }

}

