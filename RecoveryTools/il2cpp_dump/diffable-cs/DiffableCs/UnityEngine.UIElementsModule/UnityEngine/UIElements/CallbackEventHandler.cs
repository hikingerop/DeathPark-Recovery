namespace UnityEngine.UIElements;

[Token(Token = "0x20001DB")]
public abstract class CallbackEventHandler : IEventHandler
{
	[Token(Token = "0x4000863")]
	internal const string HandleEventBubbleUpName = "HandleEventBubbleUp"; //Field offset: 0x0
	[Token(Token = "0x4000864")]
	internal const string HandleEventTrickleDownName = "HandleEventTrickleDown"; //Field offset: 0x0
	[Token(Token = "0x4000865")]
	internal const string ExecuteDefaultActionName = "ExecuteDefaultAction"; //Field offset: 0x0
	[Token(Token = "0x4000866")]
	internal const string ExecuteDefaultActionAtTargetName = "ExecuteDefaultActionAtTarget"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000861")]
	internal bool isIMGUIContainer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000862")]
	internal EventCallbackRegistry m_CallbackRegistry; //Field offset: 0x18

	[Address(RVA = "0x1C88978", Offset = "0x1C88978", Length = "0xC")]
	[Token(Token = "0x6000D9A")]
	protected CallbackEventHandler() { }

	[Address(RVA = "0xF0432C", Offset = "0xF0432C", Length = "0xE4")]
	[Token(Token = "0x6000D84")]
	private void AddEventCategories(TrickleDown useTrickleDown) { }

	[Address(RVA = "0x1C88780", Offset = "0x1C88780", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("Use HandleEventBubbleUp. Before proceeding, make sure you understand the latest changes to UIToolkit event propagation rules by visiting Unity's manual page https://docs.unity3d.com/Manual/UIE-Events-Dispatching.html")]
	[Token(Token = "0x6000D92")]
	protected override void ExecuteDefaultAction(EventBase evt) { }

	[Address(RVA = "0x1C88754", Offset = "0x1C88754", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("Use HandleEventBubbleUp. Before proceeding, make sure you understand the latest changes to UIToolkit event propagation rules by visiting Unity's manual page https://docs.unity3d.com/Manual/UIE-Events-Dispatching.html")]
	[Token(Token = "0x6000D8B")]
	protected override void ExecuteDefaultActionAtTarget(EventBase evt) { }

	[Address(RVA = "0x1C887A8", Offset = "0x1C887A8", Length = "0xC")]
	[Token(Token = "0x6000D97")]
	internal void ExecuteDefaultActionAtTargetInternal(EventBase evt) { }

	[Address(RVA = "0x1C88788", Offset = "0x1C88788", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("Use HandleEventBubbleUpDisabled.")]
	[Token(Token = "0x6000D94")]
	internal override void ExecuteDefaultActionDisabled(EventBase evt) { }

	[Address(RVA = "0x1C88784", Offset = "0x1C88784", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Obsolete("Use HandleEventBubbleUpDisabled.")]
	[Token(Token = "0x6000D93")]
	internal override void ExecuteDefaultActionDisabledAtTarget(EventBase evt) { }

	[Address(RVA = "0x1C887B4", Offset = "0x1C887B4", Length = "0x10")]
	[Token(Token = "0x6000D98")]
	internal void ExecuteDefaultActionDisabledAtTargetInternal(EventBase evt) { }

	[Address(RVA = "0x1C88798", Offset = "0x1C88798", Length = "0x10")]
	[Token(Token = "0x6000D96")]
	internal void ExecuteDefaultActionDisabledInternal(EventBase evt) { }

	[Address(RVA = "0x1C8878C", Offset = "0x1C8878C", Length = "0xC")]
	[Token(Token = "0x6000D95")]
	internal void ExecuteDefaultActionInternal(EventBase evt) { }

	[Address(RVA = "0x1C88758", Offset = "0x1C88758", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Token(Token = "0x6000D8C")]
	protected override void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1C8875C", Offset = "0x1C8875C", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Token(Token = "0x6000D8D")]
	internal override void HandleEventBubbleUpDisabled(EventBase evt) { }

	[Address(RVA = "0x1C88760", Offset = "0x1C88760", Length = "0xC")]
	[Token(Token = "0x6000D8E")]
	internal void HandleEventBubbleUpInternal(EventBase evt) { }

	[Address(RVA = "0x1C8876C", Offset = "0x1C8876C", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Token(Token = "0x6000D8F")]
	protected override void HandleEventTrickleDown(EventBase evt) { }

	[Address(RVA = "0x1C88770", Offset = "0x1C88770", Length = "0x4")]
	[EventInterest(EventInterestOptions::Inherit (0))]
	[Token(Token = "0x6000D90")]
	internal override void HandleEventTrickleDownDisabled(EventBase evt) { }

	[Address(RVA = "0x1C88774", Offset = "0x1C88774", Length = "0xC")]
	[Token(Token = "0x6000D91")]
	internal void HandleEventTrickleDownInternal(EventBase evt) { }

	[Address(RVA = "0x1C887C4", Offset = "0x1C887C4", Length = "0x1B4")]
	[Token(Token = "0x6000D99")]
	protected void NotifyPropertyChanged(in BindingId property) { }

	[Address(RVA = "0xF044FC", Offset = "0xF044FC", Length = "0xB8")]
	[Token(Token = "0x6000D86")]
	internal void RegisterCallback(EventCallback<TEventType> callback, InvokePolicy invokePolicy, TrickleDown useTrickleDown = 0) { }

	[Address(RVA = "0xF045B4", Offset = "0xF045B4", Length = "0x1D0")]
	[Token(Token = "0x6000D85")]
	public void RegisterCallback(EventCallback<TEventType, TUserArgsType> callback, TUserArgsType userArgs, TrickleDown useTrickleDown = 0) { }

	[Address(RVA = "0xF04410", Offset = "0xF04410", Length = "0xEC")]
	[Token(Token = "0x6000D83")]
	public void RegisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = 0) { }

	[Token(Token = "0x6000D8A")]
	internal abstract void SendEvent(EventBase e, DispatchMode dispatchMode) { }

	[Token(Token = "0x6000D89")]
	public abstract void SendEvent(EventBase e) { }

	[Address(RVA = "0xF04828", Offset = "0xF04828", Length = "0xA4")]
	[Token(Token = "0x6000D88")]
	public void UnregisterCallback(EventCallback<TEventType, TUserArgsType> callback, TrickleDown useTrickleDown = 0) { }

	[Address(RVA = "0xF04784", Offset = "0xF04784", Length = "0xA4")]
	[Token(Token = "0x6000D87")]
	public void UnregisterCallback(EventCallback<TEventType> callback, TrickleDown useTrickleDown = 0) { }

}

