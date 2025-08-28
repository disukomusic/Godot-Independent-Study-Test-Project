using Godot;
using System;
using System.Collections.Generic;

public partial class MenuState : State
{
    public override void Enter()
    {
        Console.WriteLine("Entered Menu State");
        GetNode<Window>("MenuWindow").SetVisible(true);
    }

    public override void Exit()
    {
        GetNode<Window>("MenuWindow").SetVisible(false);
    }

    public void OnButtonClick()
    {
        Console.WriteLine("Entering Upgrade State");
        fsm.TransitionTo("UpgradeState");
    }
    
}