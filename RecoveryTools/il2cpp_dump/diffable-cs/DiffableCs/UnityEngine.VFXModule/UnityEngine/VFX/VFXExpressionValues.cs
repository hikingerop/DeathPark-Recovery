namespace UnityEngine.VFX;

[NativeType(Header = "Modules/VFX/Public/VFXExpressionValues.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000004")]
public class VFXExpressionValues
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1D17A24", Offset = "0x1D17A24", Length = "0x8")]
	[Token(Token = "0x600000D")]
	private VFXExpressionValues() { }

	[Address(RVA = "0x1D17A2C", Offset = "0x1D17A2C", Length = "0x64")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000E")]
	internal static VFXExpressionValues CreateExpressionValuesWrapper(IntPtr ptr) { }

}

