namespace UnityEngine.UI;

[Token(Token = "0x2000011")]
public static class DefaultControls
{
	[Token(Token = "0x2000013")]
	private class DefaultRuntimeFactory : IFactoryControls
	{
		[Token(Token = "0x400003B")]
		public static IFactoryControls Default; //Field offset: 0x0

		[Address(RVA = "0x1B1271C", Offset = "0x1B1271C", Length = "0x5C")]
		[Token(Token = "0x6000071")]
		private static DefaultRuntimeFactory() { }

		[Address(RVA = "0x1B12714", Offset = "0x1B12714", Length = "0x8")]
		[Token(Token = "0x6000070")]
		public DefaultRuntimeFactory() { }

		[Address(RVA = "0x1B126A8", Offset = "0x1B126A8", Length = "0x6C")]
		[Token(Token = "0x600006F")]
		public override GameObject CreateGameObject(string name, Type[] components) { }

	}

	[Token(Token = "0x2000012")]
	internal interface IFactoryControls
	{

		[Token(Token = "0x600006E")]
		public GameObject CreateGameObject(string name, Type[] components) { }

	}

	[Token(Token = "0x2000014")]
	internal struct Resources
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003C")]
		public Sprite standard; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003D")]
		public Sprite background; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003E")]
		public Sprite inputField; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003F")]
		public Sprite knob; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000040")]
		public Sprite checkmark; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000041")]
		public Sprite dropdown; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000042")]
		public Sprite mask; //Field offset: 0x30

	}

	[Token(Token = "0x4000031")]
	private static IFactoryControls m_CurrentFactory; //Field offset: 0x0
	[Token(Token = "0x4000032")]
	private const float kWidth = 160; //Field offset: 0x0
	[Token(Token = "0x4000033")]
	private const float kThickHeight = 30; //Field offset: 0x0
	[Token(Token = "0x4000034")]
	private const float kThinHeight = 20; //Field offset: 0x0
	[Token(Token = "0x4000035")]
	private static Vector2 s_ThickElementSize; //Field offset: 0x8
	[Token(Token = "0x4000036")]
	private static Vector2 s_ThinElementSize; //Field offset: 0x10
	[Token(Token = "0x4000037")]
	private static Vector2 s_ImageElementSize; //Field offset: 0x18
	[Token(Token = "0x4000038")]
	private static Color s_DefaultSelectableColor; //Field offset: 0x20
	[Token(Token = "0x4000039")]
	private static Color s_PanelColor; //Field offset: 0x30
	[Token(Token = "0x400003A")]
	private static Color s_TextColor; //Field offset: 0x40

	[Token(Token = "0x17000015")]
	public static IFactoryControls factory
	{
		[Address(RVA = "0x1B0DD2C", Offset = "0x1B0DD2C", Length = "0x58")]
		[Token(Token = "0x600005B")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1B125D0", Offset = "0x1B125D0", Length = "0xD8")]
	[Token(Token = "0x600006D")]
	private static DefaultControls() { }

	[Address(RVA = "0x1B0E920", Offset = "0x1B0E920", Length = "0x404")]
	[Token(Token = "0x6000063")]
	public static GameObject CreateButton(Resources resources) { }

	[Address(RVA = "0x1B10894", Offset = "0x1B10894", Length = "0x1210")]
	[Token(Token = "0x600006B")]
	public static GameObject CreateDropdown(Resources resources) { }

	[Address(RVA = "0x1B0EEC0", Offset = "0x1B0EEC0", Length = "0x128")]
	[Token(Token = "0x6000065")]
	public static GameObject CreateImage(Resources resources) { }

	[Address(RVA = "0x1B10254", Offset = "0x1B10254", Length = "0x640")]
	[Token(Token = "0x600006A")]
	public static GameObject CreateInputField(Resources resources) { }

	[Address(RVA = "0x1B0E334", Offset = "0x1B0E334", Length = "0x2C4")]
	[Token(Token = "0x6000062")]
	public static GameObject CreatePanel(Resources resources) { }

	[Address(RVA = "0x1B0EFE8", Offset = "0x1B0EFE8", Length = "0x128")]
	[Token(Token = "0x6000066")]
	public static GameObject CreateRawImage(Resources resources) { }

	[Address(RVA = "0x1B0F814", Offset = "0x1B0F814", Length = "0x4A0")]
	[Token(Token = "0x6000068")]
	public static GameObject CreateScrollbar(Resources resources) { }

	[Address(RVA = "0x1B11CBC", Offset = "0x1B11CBC", Length = "0x914")]
	[Token(Token = "0x600006C")]
	public static GameObject CreateScrollView(Resources resources) { }

	[Address(RVA = "0x1B0F110", Offset = "0x1B0F110", Length = "0x704")]
	[Token(Token = "0x6000067")]
	public static GameObject CreateSlider(Resources resources) { }

	[Address(RVA = "0x1B0ED24", Offset = "0x1B0ED24", Length = "0x19C")]
	[Token(Token = "0x6000064")]
	public static GameObject CreateText(Resources resources) { }

	[Address(RVA = "0x1B0FCB4", Offset = "0x1B0FCB4", Length = "0x5A0")]
	[Token(Token = "0x6000069")]
	public static GameObject CreateToggle(Resources resources) { }

	[Address(RVA = "0x1B0DD84", Offset = "0x1B0DD84", Length = "0x168")]
	[Token(Token = "0x600005C")]
	private static GameObject CreateUIElementRoot(string name, Vector2 size, Type[] components) { }

	[Address(RVA = "0x1B0DEEC", Offset = "0x1B0DEEC", Length = "0x128")]
	[Token(Token = "0x600005D")]
	private static GameObject CreateUIObject(string name, GameObject parent, Type[] components) { }

	[Address(RVA = "0x1B0DD2C", Offset = "0x1B0DD2C", Length = "0x58")]
	[Token(Token = "0x600005B")]
	public static IFactoryControls get_factory() { }

	[Address(RVA = "0x1B0E1F0", Offset = "0x1B0E1F0", Length = "0x60")]
	[Token(Token = "0x600005F")]
	private static void SetDefaultColorTransitionValues(Selectable slider) { }

	[Address(RVA = "0x1B0E114", Offset = "0x1B0E114", Length = "0xDC")]
	[Token(Token = "0x600005E")]
	private static void SetDefaultTextValues(Text lbl) { }

	[Address(RVA = "0x1B0E250", Offset = "0x1B0E250", Length = "0xE4")]
	[Token(Token = "0x6000061")]
	private static void SetLayerRecursively(GameObject go, int layer) { }

	[Address(RVA = "0x1B0E014", Offset = "0x1B0E014", Length = "0x100")]
	[Token(Token = "0x6000060")]
	private static void SetParentAndAlign(GameObject child, GameObject parent) { }

}

