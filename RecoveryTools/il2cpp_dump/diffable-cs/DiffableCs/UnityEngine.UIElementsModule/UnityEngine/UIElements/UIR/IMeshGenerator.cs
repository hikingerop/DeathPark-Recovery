namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000536")]
internal interface IMeshGenerator
{

	[Token(Token = "0x1700098A")]
	public VisualElement currentElement
	{
		[Token(Token = "0x6002527")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700098B")]
	public TextJobSystem textJobSystem
	{
		[Token(Token = "0x6002528")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600252C")]
	public void DrawBorder(BorderParams borderParams) { }

	[Token(Token = "0x600252B")]
	public void DrawRectangle(RectangleParams rectParams) { }

	[Token(Token = "0x600252D")]
	public void DrawRectangleRepeat(RectangleParams rectParams, Rect totalRect, float scaledPixelsPerPoint) { }

	[Token(Token = "0x6002529")]
	public void DrawText(List<NativeSlice`1<Vertex>> vertices, List<NativeSlice`1<UInt16>> indices, List<Texture2D> atlases, List<GlyphRenderMode> renderModes, List<Single> sdfScales) { }

	[Token(Token = "0x600252A")]
	public void DrawText(List<NativeSlice`1<Vertex>> vertices, List<NativeSlice`1<UInt16>> indices, List<Material> materials, List<GlyphRenderMode> renderModes) { }

	[Token(Token = "0x6002528")]
	public TextJobSystem get_textJobSystem() { }

	[Token(Token = "0x600252E")]
	public void ScheduleJobs(MeshGenerationContext mgc) { }

	[Token(Token = "0x6002527")]
	public void set_currentElement(VisualElement value) { }

}

