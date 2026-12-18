namespace Tayx.Graphy.Fps;

[Token(Token = "0x2000024")]
public class G_FpsMonitor : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000E2")]
	private int m_averageSamples; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000E3")]
	private GraphyManager m_graphyManager; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000E4")]
	private float m_currentFps; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000E5")]
	private float m_avgFps; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000E6")]
	private float m_minFps; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000E7")]
	private float m_maxFps; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000E8")]
	private List<Single> m_averageFpsSamples; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000E9")]
	private int m_timeToResetMinMaxFps; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40000EA")]
	private float m_timeToResetMinFpsPassed; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000EB")]
	private float m_timeToResetMaxFpsPassed; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x40000EC")]
	private float unscaledDeltaTime; //Field offset: 0x54

	[Token(Token = "0x17000035")]
	public float AverageFPS
	{
		[Address(RVA = "0x179C4C4", Offset = "0x179C4C4", Length = "0x8")]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000034")]
	public float CurrentFPS
	{
		[Address(RVA = "0x179C4BC", Offset = "0x179C4BC", Length = "0x8")]
		[Token(Token = "0x60000CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000037")]
	public float MaxFPS
	{
		[Address(RVA = "0x179C4D4", Offset = "0x179C4D4", Length = "0x8")]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public float MinFPS
	{
		[Address(RVA = "0x179C4CC", Offset = "0x179C4CC", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x179C774", Offset = "0x179C774", Length = "0x18")]
	[Token(Token = "0x60000D3")]
	public G_FpsMonitor() { }

	[Address(RVA = "0x179C4DC", Offset = "0x179C4DC", Length = "0x4")]
	[Token(Token = "0x60000CF")]
	private void Awake() { }

	[Address(RVA = "0x179C4C4", Offset = "0x179C4C4", Length = "0x8")]
	[Token(Token = "0x60000CC")]
	public float get_AverageFPS() { }

	[Address(RVA = "0x179C4BC", Offset = "0x179C4BC", Length = "0x8")]
	[Token(Token = "0x60000CB")]
	public float get_CurrentFPS() { }

	[Address(RVA = "0x179C4D4", Offset = "0x179C4D4", Length = "0x8")]
	[Token(Token = "0x60000CE")]
	public float get_MaxFPS() { }

	[Address(RVA = "0x179C4CC", Offset = "0x179C4CC", Length = "0x8")]
	[Token(Token = "0x60000CD")]
	public float get_MinFPS() { }

	[Address(RVA = "0x179C4E0", Offset = "0x179C4E0", Length = "0xCC")]
	[Token(Token = "0x60000D2")]
	private void Init() { }

	[Address(RVA = "0x179C5AC", Offset = "0x179C5AC", Length = "0x1C8")]
	[Token(Token = "0x60000D0")]
	private void Update() { }

	[Address(RVA = "0x179C3A8", Offset = "0x179C3A8", Length = "0x1C")]
	[Token(Token = "0x60000D1")]
	public void UpdateParameters() { }

}

