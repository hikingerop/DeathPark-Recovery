namespace UnityEngine.ProBuilder;

[Extension]
[Token(Token = "0x200002A")]
internal static class InternalUtility
{
	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000090")]
		public string valid; //Field offset: 0x10

		[Address(RVA = "0x17FF6D8", Offset = "0x17FF6D8", Length = "0x8")]
		[Token(Token = "0x6000136")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x17FF6F4", Offset = "0x17FF6F4", Length = "0x18")]
		[Token(Token = "0x6000137")]
		internal bool <TryParseColor>b__0(char c) { }

	}


	[Address(RVA = "0x17FF378", Offset = "0x17FF378", Length = "0x104")]
	[Token(Token = "0x6000131")]
	public static string ControlKeyString(char character) { }

	[Address(RVA = "0xF2B2CC", Offset = "0xF2B2CC", Length = "0x48")]
	[Extension]
	[Token(Token = "0x6000133")]
	public static T DemandComponent(Component component) { }

	[Address(RVA = "0xF2B314", Offset = "0xF2B314", Length = "0x6C")]
	[Extension]
	[Token(Token = "0x6000134")]
	public static T DemandComponent(GameObject gameObject) { }

	[Address(RVA = "0x17FF174", Offset = "0x17FF174", Length = "0xE8")]
	[Token(Token = "0x600012E")]
	public static GameObject EmptyGameObjectWithTransform(Transform t) { }

	[Address(RVA = "0xF2B690", Offset = "0xF2B690", Length = "0x4C")]
	[Token(Token = "0x600012C")]
	public static T[] GetComponents(GameObject go) { }

	[Address(RVA = "0xF2B380", Offset = "0xF2B380", Length = "0x310")]
	[Extension]
	[Token(Token = "0x600012D")]
	public static T[] GetComponents(IEnumerable<Transform> transforms) { }

	[Address(RVA = "0x17FF6E0", Offset = "0x17FF6E0", Length = "0x14")]
	[Extension]
	[Token(Token = "0x6000135")]
	internal static int GetObjectId(object o) { }

	[Address(RVA = "0x17FF25C", Offset = "0x17FF25C", Length = "0x11C")]
	[Token(Token = "0x600012F")]
	public static GameObject MeshGameObjectWithTransform(string name, Transform t, Mesh mesh, Material mat, bool inheritParent) { }

	[Address(RVA = "0xF2B6DC", Offset = "0xF2B6DC", Length = "0x2D8")]
	[Extension]
	[Token(Token = "0x6000130")]
	public static T NextEnumValue(T current) { }

	[Address(RVA = "0x17FF47C", Offset = "0x17FF47C", Length = "0x25C")]
	[Token(Token = "0x6000132")]
	public static bool TryParseColor(string value, ref Color col) { }

}

