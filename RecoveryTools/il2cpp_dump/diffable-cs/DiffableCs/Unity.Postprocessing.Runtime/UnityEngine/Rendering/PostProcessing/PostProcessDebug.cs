namespace UnityEngine.Rendering.PostProcessing;

[AddComponentMenu("Rendering/Post-process Debug", 1002)]
[ExecuteAlways]
[Token(Token = "0x200005C")]
public sealed class PostProcessDebug : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000164")]
	public PostProcessLayer postProcessLayer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000165")]
	private PostProcessLayer m_PreviousPostProcessLayer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000166")]
	public bool lightMeter; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000167")]
	public bool histogram; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000168")]
	public bool waveform; //Field offset: 0x32
	[FieldOffset(Offset = "0x33")]
	[Token(Token = "0x4000169")]
	public bool vectorscope; //Field offset: 0x33
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400016A")]
	public DebugOverlay debugOverlay; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400016B")]
	private Camera m_CurrentCamera; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400016C")]
	private CommandBuffer m_CmdAfterEverything; //Field offset: 0x40

	[Address(RVA = "0x17C1148", Offset = "0x17C1148", Length = "0x8")]
	[Token(Token = "0x60000F8")]
	public PostProcessDebug() { }

	[Address(RVA = "0x17C1004", Offset = "0x17C1004", Length = "0x144")]
	[Token(Token = "0x60000F7")]
	private void DrawMonitor(ref Rect rect, Monitor monitor, bool enabled) { }

	[Address(RVA = "0x17C0AAC", Offset = "0x17C0AAC", Length = "0x8C")]
	[Token(Token = "0x60000F1")]
	private void OnDisable() { }

	[Address(RVA = "0x17C0A28", Offset = "0x17C0A28", Length = "0x84")]
	[Token(Token = "0x60000F0")]
	private void OnEnable() { }

	[Address(RVA = "0x17C0F10", Offset = "0x17C0F10", Length = "0xF4")]
	[Token(Token = "0x60000F6")]
	private void OnGUI() { }

	[Address(RVA = "0x17C0E1C", Offset = "0x17C0E1C", Length = "0xF4")]
	[Token(Token = "0x60000F5")]
	private void OnPostRender() { }

	[Address(RVA = "0x17C0D38", Offset = "0x17C0D38", Length = "0x60")]
	[Token(Token = "0x60000F3")]
	private void Reset() { }

	[Address(RVA = "0x17C0B38", Offset = "0x17C0B38", Length = "0x4")]
	[Token(Token = "0x60000F2")]
	private void Update() { }

	[Address(RVA = "0x17C0B3C", Offset = "0x17C0B3C", Length = "0x1FC")]
	[Token(Token = "0x60000F4")]
	private void UpdateStates() { }

}

