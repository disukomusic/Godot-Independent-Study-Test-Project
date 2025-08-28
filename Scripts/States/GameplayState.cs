using Godot;
using System;
using System.Collections.Generic;

public partial class GameplayState : State
{
    public override void Enter()
    {
        Console.WriteLine("Entered Gameplay State");
        GetNode<Node3D>("GameplayScene").Visible = true;
    }

    public override void Exit()
    {
        GetNode<Node3D>("GameplayScene").Visible = false;
    }
    
}