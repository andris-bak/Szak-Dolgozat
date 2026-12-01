using Godot;

public partial class DummyHurtBox : Area2D
{
	public override void _Ready()
	{
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area2D area)
	{
		if(area.Owner is Player player && player.TryHit())
		{
			GD.Print("Találat: ", area.Name);
		}
	}
}
