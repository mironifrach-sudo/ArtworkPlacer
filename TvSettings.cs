using System.Collections.Generic;

namespace ArtworkPlacer;

public class TvSettings
{
	public string Filter = "tv";

	public string FactorText = TeamSettings.Current.Tv.RoomDepthFactor.ToString(System.Globalization.CultureInfo.InvariantCulture);

	public bool AutoSize = TeamSettings.Current.Tv.AutoSize;

	public bool UseBottom = true;

	public string BottomText;

	public string ClearText;

	public bool Preview = true;

	public HashSet<long> LastChecked = new HashSet<long>();
}
