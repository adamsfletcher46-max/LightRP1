namespace LightRP;

using Sandbox.UI;
using System;

public class LightRPChatTextEntry : TextEntry
{
	public Action OnSubmit;
	public Action OnToggleMode;
	public Action OnClose;

	public override void OnButtonTyped( ButtonEvent e )
	{
		if ( !e.Pressed )
			return;

		var button = e.Button.ToString().ToLower();

		if ( button.Contains( "enter" ) )
		{
			e.StopPropagation = true;
			OnSubmit?.Invoke();
			return;
		}

		if ( button.Contains( "tab" ) )
		{
			e.StopPropagation = true;
			OnToggleMode?.Invoke();
			return;
		}

		if ( button.Contains( "escape" ) )
		{
			e.StopPropagation = true;
			OnClose?.Invoke();
			return;
		}

		base.OnButtonTyped( e );
	}
}
