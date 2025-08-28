using Godot;
using System;
using System.Collections.Generic;

public partial class UpgradeState : State
{
    [Export] public Window[] Windows { get; set; }

    public override void Enter()
    {
        Console.WriteLine("Entered Upgrade State");
        for (int i = 0; i < Windows.Length; i++)
        {
            Windows[i].Show();
        }
        GetNode<Button>("Button").Show();

    }

    public override void Exit()
    {
        for (int i = 0; i < Windows.Length; i++)
        {
            Windows[i].Hide();
        }
        GetNode<Button>("Button").Hide();
    }

    public void OnButtonClick()
    {
        Console.WriteLine("Entering GameplayState");
        fsm.TransitionTo("GameplayState");
    }
}