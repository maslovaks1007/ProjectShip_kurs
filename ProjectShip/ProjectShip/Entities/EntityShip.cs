namespace ProjectShip.Entities;

/// <summary>
/// Класс-сущность "Корабль" (базовый)
/// </summary>
public class EntityShip
{
	public int Speed { get; init; }
	public double Weight { get; init; }
	public Color BodyColor { get; init; }
	public Color BridgeColor { get; init; }
	public int DeckCount { get; init; }
	public double Step => Speed * 100 / Weight;

	public EntityShip(int speed, double weight, Color bridgeColor, int deckCount)
	{
		Speed = speed;
		Weight = weight;
		BodyColor = Color.Gray; 
		BridgeColor = bridgeColor;
		DeckCount = deckCount;
	}
}