using System.Collections.Generic;

namespace ArtworkPlacer;

public class ArtCollection
{
	public string Name;

	public List<long> Ids;

	// Pieces in the section that can't go on a wall (their family isn't face-based or wall-hosted)
	public List<string> Unplaceable = new List<string>();
}
