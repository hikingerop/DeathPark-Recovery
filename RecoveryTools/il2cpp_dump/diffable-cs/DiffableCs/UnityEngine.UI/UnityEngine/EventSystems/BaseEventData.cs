namespace UnityEngine.EventSystems;

[Token(Token = "0x2000098")]
public class BaseEventData : AbstractEventData
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002AE")]
	private readonly EventSystem m_EventSystem; //Field offset: 0x18

	[Token(Token = "0x1700018F")]
	public BaseInputModule currentInputModule
	{
		[Address(RVA = "0x1D02DF4", Offset = "0x1D02DF4", Length = "0x18")]
		[Token(Token = "0x60005F7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000190")]
	public GameObject selectedObject
	{
		[Address(RVA = "0x1D02E0C", Offset = "0x1D02E0C", Length = "0x18")]
		[Token(Token = "0x60005F8")]
		 get { } //Length: 24
		[Address(RVA = "0x1D02E24", Offset = "0x1D02E24", Length = "0x18")]
		[Token(Token = "0x60005F9")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x1D02DA8", Offset = "0x1D02DA8", Length = "0x28")]
	[Token(Token = "0x60005F6")]
	public BaseEventData(EventSystem eventSystem) { }

	[Address(RVA = "0x1D02DF4", Offset = "0x1D02DF4", Length = "0x18")]
	[Token(Token = "0x60005F7")]
	public BaseInputModule get_currentInputModule() { }

	[Address(RVA = "0x1D02E0C", Offset = "0x1D02E0C", Length = "0x18")]
	[Token(Token = "0x60005F8")]
	public GameObject get_selectedObject() { }

	[Address(RVA = "0x1D02E24", Offset = "0x1D02E24", Length = "0x18")]
	[Token(Token = "0x60005F9")]
	public void set_selectedObject(GameObject value) { }

}

