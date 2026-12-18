namespace UnityEngine;

[NativeClass("Unity::Component")]
[NativeHeader("Runtime/Export/Scripting/Component.bindings.h")]
[RequiredByNativeCode]
[Token(Token = "0x200016B")]
public class Component : object
{

	[Token(Token = "0x170001AF")]
	public GameObject gameObject
	{
		[Address(RVA = "0x1A2EEA4", Offset = "0x1A2EEA4", Length = "0x94")]
		[FreeFunction("GetGameObject", HasExplicitThis = True)]
		[Token(Token = "0x60009F6")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170001B0")]
	public string tag
	{
		[Address(RVA = "0x1A2F468", Offset = "0x1A2F468", Length = "0x18")]
		[Token(Token = "0x6000A0B")]
		 get { } //Length: 24
		[Address(RVA = "0x1A2F5AC", Offset = "0x1A2F5AC", Length = "0x20")]
		[Token(Token = "0x6000A0C")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170001AE")]
	public Transform transform
	{
		[Address(RVA = "0x1A2EDD4", Offset = "0x1A2EDD4", Length = "0x94")]
		[FreeFunction("GetTransform", HasExplicitThis = True, ThrowsException = True)]
		[Token(Token = "0x60009F5")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1A2E778", Offset = "0x1A2E778", Length = "0x58")]
	[Token(Token = "0x6000A0F")]
	public Component() { }

	[Address(RVA = "0x1A2F768", Offset = "0x1A2F768", Length = "0x20")]
	[Token(Token = "0x6000A0E")]
	public bool CompareTag(string tag) { }

	[Address(RVA = "0x1A2EEA4", Offset = "0x1A2EEA4", Length = "0x94")]
	[FreeFunction("GetGameObject", HasExplicitThis = True)]
	[Token(Token = "0x60009F6")]
	public GameObject get_gameObject() { }

	[Address(RVA = "0x1A2EF38", Offset = "0x1A2EF38", Length = "0x3C")]
	[Token(Token = "0x6000A11")]
	private static IntPtr get_gameObject_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2F468", Offset = "0x1A2F468", Length = "0x18")]
	[Token(Token = "0x6000A0B")]
	public string get_tag() { }

	[Address(RVA = "0x1A2EDD4", Offset = "0x1A2EDD4", Length = "0x94")]
	[FreeFunction("GetTransform", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60009F5")]
	public Transform get_transform() { }

	[Address(RVA = "0x1A2EE68", Offset = "0x1A2EE68", Length = "0x3C")]
	[Token(Token = "0x6000A10")]
	private static IntPtr get_transform_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2EF74", Offset = "0x1A2EF74", Length = "0x20")]
	[Token(Token = "0x60009F7")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponent(Type type) { }

	[Address(RVA = "0xF07840", Offset = "0xF07840", Length = "0x15C")]
	[Token(Token = "0x60009F9")]
	public T GetComponent() { }

	[Address(RVA = "0x1A2F038", Offset = "0x1A2F038", Length = "0x90")]
	[FreeFunction(HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60009F8")]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A2F0C8", Offset = "0x1A2F0C8", Length = "0x54")]
	[Token(Token = "0x6000A12")]
	private static void GetComponentFastPath_Injected(IntPtr _unity_self, Type type, IntPtr oneFurtherThanResultValue) { }

	[Address(RVA = "0x1A2F1C8", Offset = "0x1A2F1C8", Length = "0x30")]
	[Token(Token = "0x60009FC")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponentInChildren(Type t, bool includeInactive) { }

	[Address(RVA = "0xF07AB8", Offset = "0xF07AB8", Length = "0x120")]
	[Token(Token = "0x60009FD")]
	public T GetComponentInChildren(bool includeInactive) { }

	[Address(RVA = "0xF0799C", Offset = "0xF0799C", Length = "0x11C")]
	[ExcludeFromDocs]
	[Token(Token = "0x60009FE")]
	public T GetComponentInChildren() { }

	[Address(RVA = "0xF07BD8", Offset = "0xF07BD8", Length = "0x11C")]
	[Token(Token = "0x6000A04")]
	public T GetComponentInParent() { }

	[Address(RVA = "0x1A2F2A4", Offset = "0x1A2F2A4", Length = "0x30")]
	[Token(Token = "0x6000A03")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public Component GetComponentInParent(Type t, bool includeInactive) { }

	[Address(RVA = "0x1A2F464", Offset = "0x1A2F464", Length = "0x4")]
	[Token(Token = "0x6000A09")]
	public void GetComponents(Type type, List<Component> results) { }

	[Address(RVA = "0xF07D3C", Offset = "0xF07D3C", Length = "0x6C")]
	[Token(Token = "0x6000A0A")]
	public void GetComponents(List<T> results) { }

	[Address(RVA = "0xF07CF4", Offset = "0xF07CF4", Length = "0x48")]
	[Token(Token = "0x6000A0D")]
	public T[] GetComponents() { }

	[Address(RVA = "0x1A2F380", Offset = "0x1A2F380", Length = "0x90")]
	[FreeFunction(HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000A08")]
	private void GetComponentsForListInternal(Type searchType, object resultList) { }

	[Address(RVA = "0x1A2F410", Offset = "0x1A2F410", Length = "0x54")]
	[Token(Token = "0x6000A13")]
	private static void GetComponentsForListInternal_Injected(IntPtr _unity_self, Type searchType, object resultList) { }

	[Address(RVA = "0xF07E34", Offset = "0xF07E34", Length = "0x44")]
	[Token(Token = "0x6000A02")]
	public void GetComponentsInChildren(List<T> results) { }

	[Address(RVA = "0xF07DA8", Offset = "0xF07DA8", Length = "0x3C")]
	[Token(Token = "0x6000A01")]
	public T[] GetComponentsInChildren() { }

	[Address(RVA = "0xF07E78", Offset = "0xF07E78", Length = "0x60")]
	[Token(Token = "0x6000A00")]
	public void GetComponentsInChildren(bool includeInactive, List<T> result) { }

	[Address(RVA = "0xF07DE4", Offset = "0xF07DE4", Length = "0x50")]
	[Token(Token = "0x60009FF")]
	public T[] GetComponentsInChildren(bool includeInactive) { }

	[Address(RVA = "0xF07F14", Offset = "0xF07F14", Length = "0x50")]
	[Token(Token = "0x6000A05")]
	public T[] GetComponentsInParent(bool includeInactive) { }

	[Address(RVA = "0xF07F64", Offset = "0xF07F64", Length = "0x60")]
	[Token(Token = "0x6000A06")]
	public void GetComponentsInParent(bool includeInactive, List<T> results) { }

	[Address(RVA = "0xF07ED8", Offset = "0xF07ED8", Length = "0x3C")]
	[Token(Token = "0x6000A07")]
	public T[] GetComponentsInParent() { }

	[Address(RVA = "0x1A2F5AC", Offset = "0x1A2F5AC", Length = "0x20")]
	[Token(Token = "0x6000A0C")]
	public void set_tag(string value) { }

	[Address(RVA = "0xF07FC4", Offset = "0xF07FC4", Length = "0x50")]
	[Token(Token = "0x60009FB")]
	public bool TryGetComponent(out T component) { }

	[Address(RVA = "0x1A2F11C", Offset = "0x1A2F11C", Length = "0x30")]
	[Token(Token = "0x60009FA")]
	[TypeInferenceRule(TypeInferenceRules::TypeReferencedByFirstArgument (0))]
	public bool TryGetComponent(Type type, out Component component) { }

}

