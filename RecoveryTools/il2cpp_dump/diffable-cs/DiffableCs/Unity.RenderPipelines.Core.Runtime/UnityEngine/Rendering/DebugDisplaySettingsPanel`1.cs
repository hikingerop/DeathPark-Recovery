namespace UnityEngine.Rendering;

[Token(Token = "0x200006F")]
public abstract class DebugDisplaySettingsPanel : DebugDisplaySettingsPanel
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400015A")]
	internal T m_Data; //Field offset: 0x0

	[Token(Token = "0x1700004D")]
	public internal T data
	{
		[Address(RVA = "0xFB85D8", Offset = "0xFB85D8", Length = "0x3C")]
		[Token(Token = "0x6000516")]
		 get { } //Length: 60
		[Address(RVA = "0xFB8614", Offset = "0xFB8614", Length = "0xB0")]
		[Token(Token = "0x6000517")]
		internal set { } //Length: 176
	}

	[Address(RVA = "0xFB86C4", Offset = "0xFB86C4", Length = "0xCC")]
	[Token(Token = "0x6000518")]
	protected DebugDisplaySettingsPanel`1(T data) { }

	[Address(RVA = "0xFB85D8", Offset = "0xFB85D8", Length = "0x3C")]
	[Token(Token = "0x6000516")]
	public T get_data() { }

	[Address(RVA = "0xFB8614", Offset = "0xFB8614", Length = "0xB0")]
	[Token(Token = "0x6000517")]
	internal void set_data(T value) { }

}

