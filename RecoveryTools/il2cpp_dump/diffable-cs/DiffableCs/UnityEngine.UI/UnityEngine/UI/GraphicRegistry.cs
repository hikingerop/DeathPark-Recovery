namespace UnityEngine.UI;

[Token(Token = "0x2000022")]
public class GraphicRegistry
{
	[Token(Token = "0x4000092")]
	private static GraphicRegistry s_Instance; //Field offset: 0x0
	[Token(Token = "0x4000095")]
	private static readonly List<Graphic> s_EmptyList; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000093")]
	private readonly Dictionary<Canvas, IndexedSet`1<Graphic>> m_Graphics; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000094")]
	private readonly Dictionary<Canvas, IndexedSet`1<Graphic>> m_RaycastableGraphics; //Field offset: 0x18

	[Token(Token = "0x1700004A")]
	public static GraphicRegistry instance
	{
		[Address(RVA = "0x1B1AC98", Offset = "0x1B1AC98", Length = "0xA0")]
		[Token(Token = "0x6000133")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x1B1AF74", Offset = "0x1B1AF74", Length = "0x8C")]
	[Token(Token = "0x600013C")]
	private static GraphicRegistry() { }

	[Address(RVA = "0x1B1AAF0", Offset = "0x1B1AAF0", Length = "0x1A8")]
	[Token(Token = "0x6000132")]
	protected GraphicRegistry() { }

	[Address(RVA = "0x1B17734", Offset = "0x1B17734", Length = "0x180")]
	[Token(Token = "0x6000138")]
	public static void DisableGraphicForCanvas(Canvas c, Graphic graphic) { }

	[Address(RVA = "0x1B1AD38", Offset = "0x1B1AD38", Length = "0x180")]
	[Token(Token = "0x6000139")]
	public static void DisableRaycastGraphicForCanvas(Canvas c, Graphic graphic) { }

	[Address(RVA = "0x1B1AC98", Offset = "0x1B1AC98", Length = "0xA0")]
	[Token(Token = "0x6000133")]
	public static GraphicRegistry get_instance() { }

	[Address(RVA = "0x1B1AEB8", Offset = "0x1B1AEB8", Length = "0xBC")]
	[Token(Token = "0x600013A")]
	public static IList<Graphic> GetGraphicsForCanvas(Canvas canvas) { }

	[Address(RVA = "0x1B1A318", Offset = "0x1B1A318", Length = "0xBC")]
	[Token(Token = "0x600013B")]
	public static IList<Graphic> GetRaycastableGraphicsForCanvas(Canvas canvas) { }

	[Address(RVA = "0x1B16E88", Offset = "0x1B16E88", Length = "0x1EC")]
	[Token(Token = "0x6000134")]
	public static void RegisterGraphicForCanvas(Canvas c, Graphic graphic) { }

	[Address(RVA = "0x1B1631C", Offset = "0x1B1631C", Length = "0x1EC")]
	[Token(Token = "0x6000135")]
	public static void RegisterRaycastGraphicForCanvas(Canvas c, Graphic graphic) { }

	[Address(RVA = "0x1B16AA4", Offset = "0x1B16AA4", Length = "0x1A4")]
	[Token(Token = "0x6000136")]
	public static void UnregisterGraphicForCanvas(Canvas c, Graphic graphic) { }

	[Address(RVA = "0x1B161A0", Offset = "0x1B161A0", Length = "0x17C")]
	[Token(Token = "0x6000137")]
	public static void UnregisterRaycastGraphicForCanvas(Canvas c, Graphic graphic) { }

}

