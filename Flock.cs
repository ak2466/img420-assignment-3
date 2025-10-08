using Godot;
using System;

public partial class Flock : Node2D
{
	[Export] public int NumberOfBoids = 5;
	[Export] public PackedScene BoidScene;
	
	[Export] public float Boid_MaxSpeed = 500.0f;
	[Export] public float Boid_SeparationWeight = 1.0f;
	[Export] public float Boid_AlignmentWeight = 1.0f;
	[Export] public float Boid_CohesionWeight = 0.0f;
	[Export] public float Boid_FollowWeight = 10.0f;
	[Export] public float Boid_FollowRadius = 20.0f;
	[Export] public float Boid_SeparationDistance = 10.0f;
	

	public override void _Ready()
	{
		if (BoidScene == null)
		{
			GD.PrintErr("BoidScene not set.");
			return;
		}

		for (int i = 0; i < NumberOfBoids; i++)
		{
			SpawnBoid();
		}
	}

	private void SpawnBoid()
	{
		Boid boid = BoidScene.Instantiate<Boid>();
		
		Node parentNode = GetParent();
		CharacterBody2D player = parentNode.GetNode<CharacterBody2D>("Player");
		
		boid.MaxSpeed = Boid_MaxSpeed;
		boid.SeparationWeight = Boid_SeparationWeight;
		boid.AlignmentWeight = Boid_AlignmentWeight;
		boid.CohesionWeight = Boid_CohesionWeight;
		boid.FollowWeight = Boid_FollowWeight;
		boid.FollowRadius = Boid_FollowRadius;
		boid.SeparationDistance = Boid_SeparationDistance;
		
		boid.SetTarget(player);
		AddChild(boid);
	}
}
