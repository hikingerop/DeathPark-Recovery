namespace UnityEngine.UIElements;

[Token(Token = "0x200027B")]
public abstract class MouseManipulator : Manipulator
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009BC")]
	private List<ManipulatorActivationFilter> <activators>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000337")]
	public private List<ManipulatorActivationFilter> activators
	{
		[Address(RVA = "0x1CA2870", Offset = "0x1CA2870", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600113F")]
		 get { } //Length: 8
		[Address(RVA = "0x1CA2878", Offset = "0x1CA2878", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001140")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CA2880", Offset = "0x1CA2880", Length = "0x80")]
	[Token(Token = "0x6001141")]
	protected MouseManipulator() { }

	[Address(RVA = "0x1CA2870", Offset = "0x1CA2870", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600113F")]
	public List<ManipulatorActivationFilter> get_activators() { }

	[Address(RVA = "0x1CA2878", Offset = "0x1CA2878", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001140")]
	private void set_activators(List<ManipulatorActivationFilter> value) { }

}

