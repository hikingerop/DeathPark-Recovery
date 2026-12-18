namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextLib.h")]
[Token(Token = "0x2000056")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements.PlayModeTests"})]
internal class TextLib
{
	[Token(Token = "0x2000057")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1B01240", Offset = "0x1B01240", Length = "0x14")]
		[Token(Token = "0x6000244")]
		public static IntPtr ConvertToNative(TextLib textLib) { }

	}

	[Token(Token = "0x400033E")]
	public static Func<TextAsset> GetICUAssetEditorDelegate; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400033D")]
	private readonly IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1B00534", Offset = "0x1B00534", Length = "0x30")]
	[Token(Token = "0x6000239")]
	public TextLib(Byte[] icuData) { }

	[Address(RVA = "0x1B011B4", Offset = "0x1B011B4", Length = "0x48")]
	[NativeMethod(Name = "TextLib::FindIntersectingLink")]
	[Token(Token = "0x600023F")]
	public static int FindIntersectingLink(Vector2 point, IntPtr textGenerationInfo) { }

	[Address(RVA = "0x1B011FC", Offset = "0x1B011FC", Length = "0x44")]
	[Token(Token = "0x6000243")]
	private static int FindIntersectingLink_Injected(in Vector2 point, IntPtr textGenerationInfo) { }

	[Address(RVA = "0x1B00670", Offset = "0x1B00670", Length = "0x9C")]
	[Token(Token = "0x600023B")]
	public NativeTextInfo GenerateText(NativeTextGenerationSettings settings, IntPtr textGenerationInfo) { }

	[Address(RVA = "0x1B0070C", Offset = "0x1B0070C", Length = "0x80")]
	[NativeMethod(Name = "TextLib::GenerateTextMesh", IsThreadSafe = True)]
	[Token(Token = "0x600023D")]
	private NativeTextInfo GenerateTextInternal(NativeTextGenerationSettings settings, IntPtr textGenerationInfo) { }

	[Address(RVA = "0x1B01084", Offset = "0x1B01084", Length = "0x5C")]
	[Token(Token = "0x6000241")]
	private static void GenerateTextInternal_Injected(IntPtr _unity_self, in NativeTextGenerationSettings settings, IntPtr textGenerationInfo, out NativeTextInfo ret) { }

	[Address(RVA = "0x1B00564", Offset = "0x1B00564", Length = "0xD0")]
	[Token(Token = "0x600023A")]
	private static IntPtr GetInstance(Byte[] icuData) { }

	[Address(RVA = "0x1B00634", Offset = "0x1B00634", Length = "0x3C")]
	[Token(Token = "0x6000240")]
	private static IntPtr GetInstance_Injected(ref ManagedSpanWrapper icuData) { }

	[Address(RVA = "0x1B010E0", Offset = "0x1B010E0", Length = "0x78")]
	[NativeMethod(Name = "TextLib::MeasureText")]
	[Token(Token = "0x600023E")]
	public Vector2 MeasureText(NativeTextGenerationSettings settings, IntPtr textGenerationInfo) { }

	[Address(RVA = "0x1B01158", Offset = "0x1B01158", Length = "0x5C")]
	[Token(Token = "0x6000242")]
	private static void MeasureText_Injected(IntPtr _unity_self, in NativeTextGenerationSettings settings, IntPtr textGenerationInfo, out Vector2 ret) { }

	[Address(RVA = "0x1B0078C", Offset = "0x1B0078C", Length = "0x8F8")]
	[Token(Token = "0x600023C")]
	public void ProcessMeshInfos(NativeTextInfo textInfo, NativeTextGenerationSettings settings) { }

}

