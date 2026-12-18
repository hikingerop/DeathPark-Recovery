namespace System.ComponentModel;

[Token(Token = "0x2000159")]
internal sealed class ReflectPropertyDescriptor : PropertyDescriptor
{
	[Token(Token = "0x4000539")]
	private static readonly Type[] argsNone; //Field offset: 0x0
	[Token(Token = "0x400053A")]
	private static readonly object noValue; //Field offset: 0x8
	[Token(Token = "0x400053B")]
	private static TraceSwitch PropDescCreateSwitch; //Field offset: 0x10
	[Token(Token = "0x400053C")]
	private static TraceSwitch PropDescUsageSwitch; //Field offset: 0x18
	[Token(Token = "0x400053D")]
	private static readonly int BitDefaultValueQueried; //Field offset: 0x20
	[Token(Token = "0x400053E")]
	private static readonly int BitGetQueried; //Field offset: 0x24
	[Token(Token = "0x400053F")]
	private static readonly int BitSetQueried; //Field offset: 0x28
	[Token(Token = "0x4000540")]
	private static readonly int BitShouldSerializeQueried; //Field offset: 0x2C
	[Token(Token = "0x4000541")]
	private static readonly int BitResetQueried; //Field offset: 0x30
	[Token(Token = "0x4000542")]
	private static readonly int BitChangedQueried; //Field offset: 0x34
	[Token(Token = "0x4000543")]
	private static readonly int BitIPropChangedQueried; //Field offset: 0x38
	[Token(Token = "0x4000544")]
	private static readonly int BitReadOnlyChecked; //Field offset: 0x3C
	[Token(Token = "0x4000545")]
	private static readonly int BitAmbientValueQueried; //Field offset: 0x40
	[Token(Token = "0x4000546")]
	private static readonly int BitSetOnDemand; //Field offset: 0x44
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000547")]
	private BitVector32 state; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000548")]
	private Type componentClass; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000549")]
	private Type type; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400054A")]
	private object defaultValue; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400054B")]
	private object ambientValue; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400054C")]
	private PropertyInfo propInfo; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400054D")]
	private MethodInfo getMethod; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400054E")]
	private MethodInfo setMethod; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400054F")]
	private MethodInfo shouldSerializeMethod; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000550")]
	private MethodInfo resetMethod; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000551")]
	private EventDescriptor realChangedEvent; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000552")]
	private Type receiverType; //Field offset: 0xD8

	[Token(Token = "0x170001A3")]
	private object AmbientValue
	{
		[Address(RVA = "0x172BE24", Offset = "0x172BE24", Length = "0x16C")]
		[Token(Token = "0x6000828")]
		private get { } //Length: 364
	}

	[Token(Token = "0x170001A4")]
	public virtual Type ComponentType
	{
		[Address(RVA = "0x172BF90", Offset = "0x172BF90", Length = "0x8")]
		[Token(Token = "0x6000829")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001A5")]
	private object DefaultValue
	{
		[Address(RVA = "0x172BF98", Offset = "0x172BF98", Length = "0x26C")]
		[Token(Token = "0x600082A")]
		private get { } //Length: 620
	}

	[Token(Token = "0x170001A6")]
	private MethodInfo GetMethodValue
	{
		[Address(RVA = "0x172C204", Offset = "0x172C204", Length = "0x424")]
		[Token(Token = "0x600082B")]
		private get { } //Length: 1060
	}

	[Token(Token = "0x170001A7")]
	private bool IsExtender
	{
		[Address(RVA = "0x172C628", Offset = "0x172C628", Length = "0x38")]
		[Token(Token = "0x600082C")]
		private get { } //Length: 56
	}

	[Token(Token = "0x170001A8")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x172C660", Offset = "0x172C660", Length = "0xF4")]
		[Token(Token = "0x600082D")]
		 get { } //Length: 244
	}

	[Token(Token = "0x170001A9")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x172CC28", Offset = "0x172CC28", Length = "0x8")]
		[Token(Token = "0x600082E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AA")]
	private MethodInfo ResetMethodValue
	{
		[Address(RVA = "0x172CC30", Offset = "0x172CC30", Length = "0x1DC")]
		[Token(Token = "0x600082F")]
		private get { } //Length: 476
	}

	[Token(Token = "0x170001AB")]
	private MethodInfo SetMethodValue
	{
		[Address(RVA = "0x172C754", Offset = "0x172C754", Length = "0x4D4")]
		[Token(Token = "0x6000830")]
		private get { } //Length: 1236
	}

	[Token(Token = "0x170001AC")]
	private MethodInfo ShouldSerializeMethodValue
	{
		[Address(RVA = "0x172CE0C", Offset = "0x172CE0C", Length = "0x1DC")]
		[Token(Token = "0x6000831")]
		private get { } //Length: 476
	}

	[Address(RVA = "0x172ECE4", Offset = "0x172ECE4", Length = "0x230")]
	[Token(Token = "0x6000840")]
	private static ReflectPropertyDescriptor() { }

	[Address(RVA = "0x172BD5C", Offset = "0x172BD5C", Length = "0xC8")]
	[Token(Token = "0x6000827")]
	public ReflectPropertyDescriptor(Type componentClass, string name, Type type, Type receiverType, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs) { }

	[Address(RVA = "0x172B9C4", Offset = "0x172B9C4", Length = "0x278")]
	[Token(Token = "0x6000825")]
	public ReflectPropertyDescriptor(Type componentClass, string name, Type type, Attribute[] attributes) { }

	[Address(RVA = "0x172BC3C", Offset = "0x172BC3C", Length = "0x120")]
	[Token(Token = "0x6000826")]
	public ReflectPropertyDescriptor(Type componentClass, string name, Type type, PropertyInfo propInfo, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs) { }

	[Address(RVA = "0x172CFF0", Offset = "0x172CFF0", Length = "0x248")]
	[Token(Token = "0x6000839")]
	public virtual bool CanResetValue(object component) { }

	[Address(RVA = "0x171E5A0", Offset = "0x171E5A0", Length = "0x274")]
	[Token(Token = "0x6000832")]
	internal bool ExtenderCanResetValue(IExtenderProvider provider, object component) { }

	[Address(RVA = "0x172CFE8", Offset = "0x172CFE8", Length = "0x8")]
	[Token(Token = "0x6000833")]
	internal Type ExtenderGetReceiverType() { }

	[Address(RVA = "0x171E938", Offset = "0x171E938", Length = "0x10")]
	[Token(Token = "0x6000834")]
	internal Type ExtenderGetType(IExtenderProvider provider) { }

	[Address(RVA = "0x171ED3C", Offset = "0x171ED3C", Length = "0x130")]
	[Token(Token = "0x6000835")]
	internal object ExtenderGetValue(IExtenderProvider provider, object component) { }

	[Address(RVA = "0x171EE8C", Offset = "0x171EE8C", Length = "0x494")]
	[Token(Token = "0x6000836")]
	internal void ExtenderResetValue(IExtenderProvider provider, object component, PropertyDescriptor notifyDesc) { }

	[Address(RVA = "0x171F344", Offset = "0x171F344", Length = "0x458")]
	[Token(Token = "0x6000837")]
	internal void ExtenderSetValue(IExtenderProvider provider, object component, object value, PropertyDescriptor notifyDesc) { }

	[Address(RVA = "0x171F7BC", Offset = "0x171F7BC", Length = "0x41C")]
	[Token(Token = "0x6000838")]
	internal bool ExtenderShouldSerializeValue(IExtenderProvider provider, object component) { }

	[Address(RVA = "0x172D238", Offset = "0x172D238", Length = "0xA44")]
	[Token(Token = "0x600083A")]
	protected virtual void FillAttributes(IList attributes) { }

	[Address(RVA = "0x172BE24", Offset = "0x172BE24", Length = "0x16C")]
	[Token(Token = "0x6000828")]
	private object get_AmbientValue() { }

	[Address(RVA = "0x172BF90", Offset = "0x172BF90", Length = "0x8")]
	[Token(Token = "0x6000829")]
	public virtual Type get_ComponentType() { }

	[Address(RVA = "0x172BF98", Offset = "0x172BF98", Length = "0x26C")]
	[Token(Token = "0x600082A")]
	private object get_DefaultValue() { }

	[Address(RVA = "0x172C204", Offset = "0x172C204", Length = "0x424")]
	[Token(Token = "0x600082B")]
	private MethodInfo get_GetMethodValue() { }

	[Address(RVA = "0x172C628", Offset = "0x172C628", Length = "0x38")]
	[Token(Token = "0x600082C")]
	private bool get_IsExtender() { }

	[Address(RVA = "0x172C660", Offset = "0x172C660", Length = "0xF4")]
	[Token(Token = "0x600082D")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x172CC28", Offset = "0x172CC28", Length = "0x8")]
	[Token(Token = "0x600082E")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x172CC30", Offset = "0x172CC30", Length = "0x1DC")]
	[Token(Token = "0x600082F")]
	private MethodInfo get_ResetMethodValue() { }

	[Address(RVA = "0x172C754", Offset = "0x172C754", Length = "0x4D4")]
	[Token(Token = "0x6000830")]
	private MethodInfo get_SetMethodValue() { }

	[Address(RVA = "0x172CE0C", Offset = "0x172CE0C", Length = "0x1DC")]
	[Token(Token = "0x6000831")]
	private MethodInfo get_ShouldSerializeMethodValue() { }

	[Address(RVA = "0x172DC7C", Offset = "0x172DC7C", Length = "0x2D0")]
	[Token(Token = "0x600083B")]
	public virtual object GetValue(object component) { }

	[Address(RVA = "0x172DF4C", Offset = "0x172DF4C", Length = "0xA0")]
	[Token(Token = "0x600083C")]
	protected virtual void OnValueChanged(object component, EventArgs e) { }

	[Address(RVA = "0x172DFEC", Offset = "0x172DFEC", Length = "0x400")]
	[Token(Token = "0x600083D")]
	public virtual void ResetValue(object component) { }

	[Address(RVA = "0x172E3EC", Offset = "0x172E3EC", Length = "0x5D8")]
	[Token(Token = "0x600083E")]
	public virtual void SetValue(object component, object value) { }

	[Address(RVA = "0x172E9C4", Offset = "0x172E9C4", Length = "0x320")]
	[Token(Token = "0x600083F")]
	public virtual bool ShouldSerializeValue(object component) { }

}

