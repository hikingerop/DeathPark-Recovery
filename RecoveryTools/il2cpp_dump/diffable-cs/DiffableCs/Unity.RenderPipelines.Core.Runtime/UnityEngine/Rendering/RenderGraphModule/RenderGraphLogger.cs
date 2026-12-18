namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000249")]
internal class RenderGraphLogger
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A49")]
	private Dictionary<String, StringBuilder> m_LogMap; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A4A")]
	private StringBuilder m_CurrentBuilder; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A4B")]
	private int m_CurrentIndentation; //Field offset: 0x20

	[Address(RVA = "0x196DEFC", Offset = "0x196DEFC", Length = "0x7C")]
	[Token(Token = "0x600100B")]
	public RenderGraphLogger() { }

	[Address(RVA = "0x196D9AC", Offset = "0x196D9AC", Length = "0x7C")]
	[Token(Token = "0x6001007")]
	public void DecrementIndentation(int value) { }

	[Address(RVA = "0x196DC2C", Offset = "0x196DC2C", Length = "0x2D0")]
	[Token(Token = "0x600100A")]
	public string GetAllLogs() { }

	[Address(RVA = "0x196DB8C", Offset = "0x196DB8C", Length = "0xA0")]
	[Token(Token = "0x6001009")]
	public string GetLog(string logName) { }

	[Address(RVA = "0x196D8D0", Offset = "0x196D8D0", Length = "0x70")]
	[Token(Token = "0x6001006")]
	public void IncrementIndentation(int value) { }

	[Address(RVA = "0x196DA28", Offset = "0x196DA28", Length = "0xE0")]
	[Token(Token = "0x6001005")]
	public void Initialize(string logName) { }

	[Address(RVA = "0x196DB08", Offset = "0x196DB08", Length = "0x84")]
	[Token(Token = "0x6001008")]
	public void LogLine(string format, Object[] args) { }

}

