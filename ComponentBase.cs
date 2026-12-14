using Godot;
using System;
using System.Collections.Generic;

public partial class ComponentBase : GraphNode
{
	
	public List<Label> inputs = new List<Label>();
	public List<Label> outputs = new List<Label>();

	

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		int slotIndex = 0;
		foreach (Label input in inputs) { 
			base.AddChild(input);
			base.SetSlot(slotIndex, true, 0, Colors.White, false, 0, Colors.White);
			slotIndex++;
        }
		foreach (Label output in outputs)
        {
		   base.AddChild(output);
		   base.SetSlot(slotIndex, false, 0, Colors.White, true, 0, Colors.White);
		   slotIndex++;
        }
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
