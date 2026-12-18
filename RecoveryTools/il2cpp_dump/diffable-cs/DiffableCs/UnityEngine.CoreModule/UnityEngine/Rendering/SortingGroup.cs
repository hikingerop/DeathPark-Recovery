namespace UnityEngine.Rendering;

[NativeType(Header = "Runtime/2D/Sorting/SortingGroup.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x20002C4")]
public sealed class SortingGroup : Behaviour
{

	[StaticAccessor("SortingGroup", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x17000266")]
	internal static int invalidSortingGroupID
	{
		[Address(RVA = "0x1A4CD2C", Offset = "0x1A4CD2C", Length = "0x28")]
		[Token(Token = "0x6000EB7")]
		internal get { } //Length: 40
	}

	[Token(Token = "0x17000267")]
	public int sortingLayerID
	{
		[Address(RVA = "0x1A4CDFC", Offset = "0x1A4CDFC", Length = "0x74")]
		[Token(Token = "0x6000EB9")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000268")]
	public int sortingOrder
	{
		[Address(RVA = "0x1A4CEAC", Offset = "0x1A4CEAC", Length = "0x74")]
		[Token(Token = "0x6000EBA")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1A4CD2C", Offset = "0x1A4CD2C", Length = "0x28")]
	[Token(Token = "0x6000EB7")]
	internal static int get_invalidSortingGroupID() { }

	[Address(RVA = "0x1A4CDFC", Offset = "0x1A4CDFC", Length = "0x74")]
	[Token(Token = "0x6000EB9")]
	public int get_sortingLayerID() { }

	[Address(RVA = "0x1A4CE70", Offset = "0x1A4CE70", Length = "0x3C")]
	[Token(Token = "0x6000EBC")]
	private static int get_sortingLayerID_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A4CEAC", Offset = "0x1A4CEAC", Length = "0x74")]
	[Token(Token = "0x6000EBA")]
	public int get_sortingOrder() { }

	[Address(RVA = "0x1A4CF20", Offset = "0x1A4CF20", Length = "0x3C")]
	[Token(Token = "0x6000EBD")]
	private static int get_sortingOrder_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A4CD54", Offset = "0x1A4CD54", Length = "0x6C")]
	[StaticAccessor("SortingGroup", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000EB8")]
	internal static SortingGroup GetSortingGroupByIndex(int index) { }

	[Address(RVA = "0x1A4CDC0", Offset = "0x1A4CDC0", Length = "0x3C")]
	[Token(Token = "0x6000EBB")]
	private static IntPtr GetSortingGroupByIndex_Injected(int index) { }

}

