namespace UnityEngine;

[NativeClass("TextRenderingPrivate::TextMesh")]
[NativeHeader("Modules/TextRendering/Public/TextMesh.h")]
[RequireComponent(typeof(Transform), typeof(MeshRenderer))]
[Token(Token = "0x200000B")]
public sealed class TextMesh : Component
{

	[Token(Token = "0x17000009")]
	public Font font
	{
		[Address(RVA = "0x1B0A784", Offset = "0x1B0A784", Length = "0x94")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 148
		[Address(RVA = "0x1B0A854", Offset = "0x1B0A854", Length = "0xB4")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000008")]
	public string text
	{
		[Address(RVA = "0x1B0A434", Offset = "0x1B0A434", Length = "0x12C")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 300
		[Address(RVA = "0x1B0A5A4", Offset = "0x1B0A5A4", Length = "0x19C")]
		[Token(Token = "0x600002A")]
		 set { } //Length: 412
	}

	[Address(RVA = "0x1B0A784", Offset = "0x1B0A784", Length = "0x94")]
	[Token(Token = "0x600002B")]
	public Font get_font() { }

	[Address(RVA = "0x1B0A818", Offset = "0x1B0A818", Length = "0x3C")]
	[Token(Token = "0x600002F")]
	private static IntPtr get_font_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1B0A434", Offset = "0x1B0A434", Length = "0x12C")]
	[Token(Token = "0x6000029")]
	public string get_text() { }

	[Address(RVA = "0x1B0A560", Offset = "0x1B0A560", Length = "0x44")]
	[Token(Token = "0x600002D")]
	private static void get_text_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1B0A854", Offset = "0x1B0A854", Length = "0xB4")]
	[Token(Token = "0x600002C")]
	public void set_font(Font value) { }

	[Address(RVA = "0x1B0A908", Offset = "0x1B0A908", Length = "0x44")]
	[Token(Token = "0x6000030")]
	private static void set_font_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x1B0A5A4", Offset = "0x1B0A5A4", Length = "0x19C")]
	[Token(Token = "0x600002A")]
	public void set_text(string value) { }

	[Address(RVA = "0x1B0A740", Offset = "0x1B0A740", Length = "0x44")]
	[Token(Token = "0x600002E")]
	private static void set_text_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

}

