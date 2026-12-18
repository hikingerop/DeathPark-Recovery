namespace UnityEngine.UIElements;

[Token(Token = "0x20004BE")]
public abstract class UxmlSerializedData
{
	[Flags]
	[Token(Token = "0x20004BF")]
	internal enum UxmlAttributeFlags
	{
		Ignore = 0,
		OverriddenInUxml = 1,
		DefaultValue = 2,
	}

	[Token(Token = "0x4000F71")]
	internal const string AttributeFlagSuffix = "_UxmlAttributeFlags"; //Field offset: 0x0
	[Token(Token = "0x4000F72")]
	private const UxmlAttributeFlags k_DefaultFlags = 1; //Field offset: 0x0
	[Token(Token = "0x4000F74")]
	private static UxmlAttributeFlags s_CurrentDeserializeFlags; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000F73")]
	[UxmlIgnore]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int uxmlAssetId; //Field offset: 0x10

	[Address(RVA = "0x1BB198C", Offset = "0x1BB198C", Length = "0x4C")]
	[Token(Token = "0x60022DA")]
	private static UxmlSerializedData() { }

	[Address(RVA = "0x1BB1984", Offset = "0x1BB1984", Length = "0x8")]
	[Token(Token = "0x60022D9")]
	protected UxmlSerializedData() { }

	[Token(Token = "0x60022D7")]
	public abstract object CreateInstance() { }

	[Token(Token = "0x60022D8")]
	public abstract void Deserialize(object obj) { }

}

