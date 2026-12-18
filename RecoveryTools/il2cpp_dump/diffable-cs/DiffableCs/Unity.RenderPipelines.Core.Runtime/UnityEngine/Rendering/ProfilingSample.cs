namespace UnityEngine.Rendering;

[IgnoredByDeepProfiler]
[Obsolete("Please use ProfilingScope")]
[Token(Token = "0x20000D6")]
public struct ProfilingSample : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000293")]
	private readonly CommandBuffer m_Cmd; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000294")]
	private readonly string m_Name; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000295")]
	private bool m_Disposed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000296")]
	private CustomSampler m_Sampler; //Field offset: 0x18

	[Address(RVA = "0x18F9578", Offset = "0x18F9578", Length = "0x88")]
	[Token(Token = "0x6000713")]
	public ProfilingSample(CommandBuffer cmd, string name, CustomSampler sampler = null) { }

	[Address(RVA = "0x18F9600", Offset = "0x18F9600", Length = "0x3C")]
	[Token(Token = "0x6000714")]
	public ProfilingSample(CommandBuffer cmd, string format, object arg) { }

	[Address(RVA = "0x18F963C", Offset = "0x18F963C", Length = "0x3C")]
	[Token(Token = "0x6000715")]
	public ProfilingSample(CommandBuffer cmd, string format, Object[] args) { }

	[Address(RVA = "0x18F9678", Offset = "0x18F9678", Length = "0x8")]
	[Token(Token = "0x6000716")]
	public override void Dispose() { }

	[Address(RVA = "0x18F9680", Offset = "0x18F9680", Length = "0x8C")]
	[Token(Token = "0x6000717")]
	private void Dispose(bool disposing) { }

}

