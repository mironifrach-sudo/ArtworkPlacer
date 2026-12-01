using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml.Linq;

namespace ArtworkPlacer;

// One keyframe of the video path, as Enscape writes it: meters, Y pointing up
public class CameraKey
{
	public double X;

	public double Y;

	public double Z;

	public double LookX;

	public double LookY;

	public double LookZ;

	public double? Seconds;
}

// An Enscape video path (.xml). Enscape is Y-up and in meters, measured from Revit's internal origin,
// so on the plan (feet, Z-up): plan X = x, plan Y = -z. The camera height (y) picks the level it's on.
public class CameraPath
{
	private const double FeetPerMeter = 1.0 / 0.3048;

	public string File;

	public List<CameraKey> Keys = new List<CameraKey>();

	public string Name => System.IO.Path.GetFileNameWithoutExtension(File ?? "");

	// Length along the path, in meters
	public double Meters
	{
		get
		{
			double total = 0.0;
			for (int i = 1; i < Keys.Count; i++)
			{
				double dx = Keys[i].X - Keys[i - 1].X;
				double dz = Keys[i].Z - Keys[i - 1].Z;
				total += Math.Sqrt(dx * dx + dz * dz);
			}
			return total;
		}
	}

	// The last timestamp in the file (Enscape only writes some), or null
	public double? Seconds => Keys.Where((CameraKey k) => k.Seconds.HasValue).Select((CameraKey k) => k.Seconds).LastOrDefault();

	// Camera height above the internal origin, in feet (the median, so one odd keyframe doesn't move it)
	public double HeightFeet
	{
		get
		{
			List<double> ys = Keys.Select((CameraKey k) => k.Y).OrderBy((double y) => y).ToList();
			return (ys.Count == 0) ? 0.0 : ys[ys.Count / 2] * FeetPerMeter;
		}
	}

	public static Point PlanPoint(CameraKey k)
	{
		return new Point(k.X * FeetPerMeter, (0.0 - k.Z) * FeetPerMeter);
	}

	// Where the camera looks, flattened onto the plan (zero if it looks straight up or down)
	public static Vector PlanLook(CameraKey k)
	{
		Vector v = new Vector(k.LookX, 0.0 - k.LookZ);
		if (v.Length < 1E-06)
		{
			return new Vector(0.0, 0.0);
		}
		v.Normalize();
		return v;
	}

	public List<Point> PlanPoints()
	{
		return Keys.Select(PlanPoint).ToList();
	}

	public static CameraPath Load(string file)
	{
		XDocument doc;
		try
		{
			doc = XDocument.Load(file);
		}
		catch (Exception ex)
		{
			throw new FormatException("it isn't a readable XML file (" + ex.Message + ")");
		}
		XElement root = doc.Root;
		if (root == null || root.Name.LocalName != "VideoPath")
		{
			throw new FormatException("it isn't an Enscape video path (no <VideoPath>)");
		}
		CameraPath path = new CameraPath { File = file };
		List<Tuple<int, CameraKey>> keys = new List<Tuple<int, CameraKey>>();
		int index = 0;
		foreach (XElement k in root.Descendants().Where((XElement e) => e.Name.LocalName == "Keyframe"))
		{
			XElement pos = k.Elements().FirstOrDefault((XElement e) => e.Name.LocalName == "Position");
			XElement look = k.Elements().FirstOrDefault((XElement e) => e.Name.LocalName == "LookAt");
			if (pos == null)
			{
				continue;
			}
			CameraKey key = new CameraKey
			{
				X = Num(pos, "x"),
				Y = Num(pos, "y"),
				Z = Num(pos, "z"),
				LookX = (look != null) ? Num(look, "x") : 0.0,
				LookY = (look != null) ? Num(look, "y") : 0.0,
				LookZ = (look != null) ? Num(look, "z") : 0.0,
				Seconds = TryNum(k, "timestampSeconds")
			};
			int order = (int?)TryNum(k, "order") ?? index;
			keys.Add(Tuple.Create(order, key));
			index++;
		}
		path.Keys = keys.OrderBy((Tuple<int, CameraKey> t) => t.Item1).Select((Tuple<int, CameraKey> t) => t.Item2).ToList();
		if (path.Keys.Count < 2)
		{
			throw new FormatException("it has fewer than 2 keyframes");
		}
		return path;
	}

	private static double Num(XElement e, string attribute)
	{
		double? v = TryNum(e, attribute);
		if (!v.HasValue)
		{
			throw new FormatException("a keyframe is missing its " + attribute + " value");
		}
		return v.Value;
	}

	private static double? TryNum(XElement e, string attribute)
	{
		string text = e.Attribute(attribute)?.Value;
		return (text != null && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) ? new double?(v) : null;
	}
}
