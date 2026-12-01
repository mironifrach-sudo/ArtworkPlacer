using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace ArtworkPlacer;

// Team rules: one file for the whole 3D team (QbiqStudio.team.json), shipped next to the DLL and
// versioned in Git. Every value has a built-in default, so a missing key, a missing file or a broken
// file never stops the tools: they fall back to the defaults below and say so once.
public class TeamSettings
{
	public const string FileName = "QbiqStudio.team.json";

	public ArtworkRules Artwork = new ArtworkRules();

	public TvRules Tv = new TvRules();

	public LogoRules Logo = new LogoRules();

	public WallSettings Walls = new WallSettings();

	public ProjectDefaults Defaults = new ProjectDefaults();

	public RoomNameRules RoomNames = new RoomNameRules();

	public PlantRules Plants = new PlantRules();

	private static TeamSettings _current;

	// Where the rules came from: the file path, or a note that the built-in defaults are in use
	public static string Source { get; private set; }

	// Set when the file exists but couldn't be read; the tools then use the built-in defaults
	public static string LoadError { get; private set; }

	public static TeamSettings Current
	{
		get
		{
			if (_current == null)
			{
				_current = Load();
			}
			return _current;
		}
	}

	public static string FilePath => Path.Combine(Path.GetDirectoryName(typeof(TeamSettings).Assembly.Location) ?? "", FileName);

	public static TeamSettings Load()
	{
		LoadError = null;
		string path = FilePath;
		if (!File.Exists(path))
		{
			Source = "built-in defaults (" + FileName + " not found next to the add-in)";
			return new TeamSettings();
		}
		try
		{
			TeamSettings settings = Parse(File.ReadAllText(path));
			Source = path;
			return settings;
		}
		catch (Exception ex)
		{
			LoadError = ex.Message;
			Source = "built-in defaults (" + FileName + " couldn't be read)";
			return new TeamSettings();
		}
	}

	public static TeamSettings Parse(string json)
	{
		JavaScriptSerializer js = new JavaScriptSerializer();
		if (!(js.DeserializeObject(json) is Dictionary<string, object> root))
		{
			throw new FormatException("the file must contain one JSON object { ... }");
		}
		TeamSettings s = new TeamSettings();
		Json r = new Json(root);
		Json art = r.Obj("artwork");
		s.Artwork.Align = art.Enum("align", s.Artwork.Align);
		s.Artwork.CenterHeightCm = art.Num("centerHeightCm", s.Artwork.CenterHeightCm);
		s.Artwork.BottomHeightCm = art.Num("bottomHeightCm", s.Artwork.BottomHeightCm);
		s.Artwork.TopHeightCm = art.Num("topHeightCm", s.Artwork.TopHeightCm);
		s.Artwork.ClearanceCm = art.Num("clearanceCm", s.Artwork.ClearanceCm);
		s.Artwork.GapCm = art.Num("gapCm", s.Artwork.GapCm);
		s.Artwork.MaxPerWall = (int)Math.Round(art.Num("maxPerWall", s.Artwork.MaxPerWall));
		Json tv = r.Obj("tv");
		s.Tv.BottomHeightCm = tv.Num("bottomHeightCm", s.Tv.BottomHeightCm);
		s.Tv.ClearanceCm = tv.Num("clearanceCm", s.Tv.ClearanceCm);
		s.Tv.RoomDepthFactor = tv.Num("roomDepthFactor", s.Tv.RoomDepthFactor);
		s.Tv.AutoSize = tv.Bool("autoSize", s.Tv.AutoSize);
		s.Tv.DrywallOnly = tv.Bool("drywallOnly", s.Tv.DrywallOnly);
		s.Tv.SizeByDepth = tv.Steps("sizeByRoomDepth", s.Tv.SizeByDepth);
		s.Tv.MaxWallShare = tv.Num("maxWallShare", s.Tv.MaxWallShare);
		Json logo = r.Obj("logo");
		s.Logo.WidthCm = logo.Num("widthCm", s.Logo.WidthCm);
		s.Logo.CenterHeightCm = logo.Num("centerHeightCm", s.Logo.CenterHeightCm);
		Json walls = r.Obj("walls");
		s.Walls.CoreMinThicknessCm = walls.Num("coreMinThicknessCm", s.Walls.CoreMinThicknessCm);
		s.Walls.DrywallWords = walls.Words("drywallWords", s.Walls.DrywallWords);
		Json def = r.Obj("projectDefaults");
		s.Defaults.DrywallOnly = def.Bool("drywallOnly", s.Defaults.DrywallOnly);
		s.Defaults.AllowArtInOffices = def.Bool("allowArtInOffices", s.Defaults.AllowArtInOffices);
		s.Defaults.PlaceLogo = def.Bool("placeLogo", s.Defaults.PlaceLogo);
		s.Defaults.AccentBehindTv = def.Bool("accentBehindTv", s.Defaults.AccentBehindTv);
		s.Defaults.ArtworkAmount = (int)Math.Round(def.Num("artworkAmount", s.Defaults.ArtworkAmount));
		Json plants = r.Obj("plants");
		s.Plants.FamilyWords = plants.Words("familyWords", s.Plants.FamilyWords);
		s.Plants.Rooms = plants.Words("rooms", s.Plants.Rooms);
		s.Plants.PerRoom = plants.Counts("perRoom", s.Plants.PerRoom);
		s.Plants.CornerClearanceCm = plants.Num("cornerClearanceCm", s.Plants.CornerClearanceCm);
		s.Plants.DoorClearanceCm = plants.Num("doorClearanceCm", s.Plants.DoorClearanceCm);
		s.Plants.MinSpacingCm = plants.Num("minSpacingCm", s.Plants.MinSpacingCm);
		Json names = r.Obj("roomNames");
		RoomNameRules n = s.RoomNames;
		n.TvRooms = names.Words("tvRooms", n.TvRooms);
		n.OpenSpaces = names.Words("openSpaces", n.OpenSpaces);
		n.PrivateOffices = names.Words("privateOffices", n.PrivateOffices);
		n.SharedSpaces = names.Words("sharedSpaces", n.SharedSpaces);
		n.ServiceAnywhere = names.Words("serviceAnywhere", n.ServiceAnywhere);
		n.ServiceWords = names.Words("serviceWords", n.ServiceWords);
		n.ServiceStarts = names.Words("serviceStarts", n.ServiceStarts);
		Json zones = names.Obj("zones");
		n.ZoneGeneral = zones.Words("general", n.ZoneGeneral);
		n.ZoneKitchen = zones.Words("kitchen", n.ZoneKitchen);
		n.ZoneMeeting = zones.Words("meeting", n.ZoneMeeting);
		n.ZoneReception = zones.Words("reception", n.ZoneReception);
		s.Validate();
		return s;
	}

	private void Validate()
	{
		if (Artwork.MaxPerWall < 1)
		{
			throw new FormatException("artwork.maxPerWall must be 1 or more");
		}
		if (Artwork.ClearanceCm < 0.0 || Artwork.GapCm < 0.0 || Tv.ClearanceCm < 0.0)
		{
			throw new FormatException("clearances and gaps can't be negative");
		}
		if (Tv.RoomDepthFactor <= 0.0)
		{
			throw new FormatException("tv.roomDepthFactor must be more than 0");
		}
		if (Tv.MaxWallShare <= 0.0 || Tv.MaxWallShare > 1.0)
		{
			throw new FormatException("tv.maxWallShare must be more than 0 and at most 1");
		}
		for (int i = 1; i < Tv.SizeByDepth.Count; i++)
		{
			if (Tv.SizeByDepth[i].UpToM <= Tv.SizeByDepth[i - 1].UpToM || Tv.SizeByDepth[i].Inch <= Tv.SizeByDepth[i - 1].Inch)
			{
				throw new FormatException("tv.sizeByRoomDepth must go from small rooms to big rooms, with bigger TVs each step");
			}
		}
		if (Defaults.ArtworkAmount < 1 || Defaults.ArtworkAmount > 5)
		{
			throw new FormatException("projectDefaults.artworkAmount must be between 1 and 5");
		}
	}

	// Lectura tolerante: cada valor que falta se queda con su default; un valor del tipo equivocado es un error claro
	private class Json
	{
		private readonly Dictionary<string, object> _d;

		private readonly string _path;

		public Json(Dictionary<string, object> d, string path = "")
		{
			_d = d ?? new Dictionary<string, object>();
			_path = path;
		}

		private bool TryGet(string key, out object value)
		{
			foreach (KeyValuePair<string, object> kv in _d)
			{
				if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase))
				{
					value = kv.Value;
					return value != null;
				}
			}
			value = null;
			return false;
		}

		private string Name(string key)
		{
			return (_path.Length == 0) ? key : (_path + "." + key);
		}

		public Json Obj(string key)
		{
			if (!TryGet(key, out object v))
			{
				return new Json(null, Name(key));
			}
			if (!(v is Dictionary<string, object> d))
			{
				throw new FormatException(Name(key) + " must be an object { ... }");
			}
			return new Json(d, Name(key));
		}

		public double Num(string key, double fallback)
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (v is string || v is bool || v is IDictionary || v is IEnumerable)
			{
				throw new FormatException(Name(key) + " must be a number");
			}
			return Convert.ToDouble(v, CultureInfo.InvariantCulture);
		}

		public bool Bool(string key, bool fallback)
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (!(v is bool b))
			{
				throw new FormatException(Name(key) + " must be true or false");
			}
			return b;
		}

		public T Enum<T>(string key, T fallback) where T : struct
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (!(v is string text) || !System.Enum.TryParse(text, ignoreCase: true, out T result) || int.TryParse(text, out _))
			{
				throw new FormatException(Name(key) + " must be one of: " + string.Join(", ", System.Enum.GetNames(typeof(T))));
			}
			return result;
		}

		// [{"upToM2": 15, "count": 1}, ...]
		public List<PlantCount> Counts(string key, List<PlantCount> fallback)
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (v is string || !(v is IEnumerable list))
			{
				throw new FormatException(Name(key) + " must be a list like [{\"upToM2\": 15, \"count\": 1}, ...]");
			}
			List<PlantCount> steps = new List<PlantCount>();
			foreach (object item in list)
			{
				if (!(item is Dictionary<string, object> d))
				{
					throw new FormatException(Name(key) + " must contain steps like {\"upToM2\": 15, \"count\": 1}");
				}
				Json step = new Json(d, Name(key));
				double upTo = step.Num("upToM2", -1.0);
				int count = (int)Math.Round(step.Num("count", -1.0));
				if (upTo <= 0.0 || count < 0)
				{
					throw new FormatException(Name(key) + ": every step needs upToM2 (more than 0) and count (0 or more)");
				}
				steps.Add(new PlantCount { UpToM2 = upTo, Count = count });
			}
			if (steps.Count == 0)
			{
				throw new FormatException(Name(key) + " needs at least one step");
			}
			return steps.OrderBy((PlantCount c) => c.UpToM2).ToList();
		}

		// [{"upToM": 4.5, "inch": 55}, ...]
		public List<TvSizeStep> Steps(string key, List<TvSizeStep> fallback)
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (v is string || !(v is IEnumerable list))
			{
				throw new FormatException(Name(key) + " must be a list like [{\"upToM\": 4.5, \"inch\": 55}, ...]");
			}
			List<TvSizeStep> steps = new List<TvSizeStep>();
			foreach (object item in list)
			{
				if (!(item is Dictionary<string, object> d))
				{
					throw new FormatException(Name(key) + " must contain steps like {\"upToM\": 4.5, \"inch\": 55}");
				}
				Json step = new Json(d, Name(key));
				double upTo = step.Num("upToM", -1.0);
				int inch = (int)Math.Round(step.Num("inch", -1.0));
				if (upTo <= 0.0 || inch <= 0)
				{
					throw new FormatException(Name(key) + ": every step needs upToM and inch, both more than 0");
				}
				steps.Add(new TvSizeStep { UpToM = upTo, Inch = inch });
			}
			if (steps.Count == 0)
			{
				throw new FormatException(Name(key) + " needs at least one step");
			}
			return steps;
		}

		public string[] Words(string key, string[] fallback)
		{
			if (!TryGet(key, out object v))
			{
				return fallback;
			}
			if (v is string || !(v is IEnumerable list))
			{
				throw new FormatException(Name(key) + " must be a list of words [\"...\", \"...\"]");
			}
			List<string> words = new List<string>();
			foreach (object item in list)
			{
				if (!(item is string w))
				{
					throw new FormatException(Name(key) + " must contain only words in quotes");
				}
				if (w.Trim().Length > 0)
				{
					words.Add(w.Trim().ToLowerInvariant());
				}
			}
			return words.Distinct().ToArray();
		}
	}
}

public class ArtworkRules
{
	public HeightAlign Align = HeightAlign.Center;

	public double CenterHeightCm = 150.0;

	public double BottomHeightCm = 110.0;

	public double TopHeightCm = 200.0;

	public double ClearanceCm = 30.0;

	public double GapCm = 60.0;

	public int MaxPerWall = 2;

	// La altura que corresponde a la alineación (FamilyDefault no usa altura: se muestra la del centro)
	public double HeightCm(HeightAlign align)
	{
		switch (align)
		{
		case HeightAlign.Bottom:
			return BottomHeightCm;
		case HeightAlign.Top:
			return TopHeightCm;
		default:
			return CenterHeightCm;
		}
	}
}

public class TvRules
{
	public double BottomHeightCm = 100.0;

	public double ClearanceCm = 30.0;

	public double RoomDepthFactor = 4.5;

	public bool AutoSize = true;

	// false: a TV can go on any solid wall (concrete, block, the inside of the facade), not only drywall
	public bool DrywallOnly;

	// TV size from the room depth (TV wall to the opposite wall): the first step the room fits in
	public List<TvSizeStep> SizeByDepth = new List<TvSizeStep>
	{
		new TvSizeStep { UpToM = 4.5, Inch = 55 },
		new TvSizeStep { UpToM = 6.0, Inch = 75 },
		new TvSizeStep { UpToM = 7.5, Inch = 85 },
		new TvSizeStep { UpToM = 99.0, Inch = 100 }
	};

	// The TV is at most this share of its wall's length, so it never looks squeezed in
	public double MaxWallShare = 0.55;
}

// Plantas: qué familias son plantas, en qué rooms van, cuántas según el tamaño y con qué distancias
public class PlantRules
{
	public string[] FamilyWords = { "plant", "planter", "pot", "ficus", "monstera", "palm", "צמח", "עציץ" };

	public string[] Rooms = { "meeting", "conference", "boardroom", "board room", "open space", "open office", "open plan", "workstation", "lounge", "comfort", "reception", "lobby", "waiting", "corridor", "hall", "kitchen", "pantry", "break", "ישיבות", "ישיבה", "מסדרון", "לובי", "קבלה", "מטבח" };

	public List<PlantCount> PerRoom = new List<PlantCount>
	{
		new PlantCount { UpToM2 = 15.0, Count = 1 },
		new PlantCount { UpToM2 = 40.0, Count = 2 },
		new PlantCount { UpToM2 = 99999.0, Count = 3 }
	};

	public double CornerClearanceCm = 35.0;

	public double DoorClearanceCm = 120.0;

	public double MinSpacingCm = 150.0;

	public int CountFor(double m2)
	{
		return (PerRoom.FirstOrDefault((PlantCount c) => m2 <= c.UpToM2) ?? PerRoom.Last()).Count;
	}
}

public class PlantCount
{
	public double UpToM2;

	public int Count;
}

public class TvSizeStep
{
	public double UpToM;

	public int Inch;
}

public class LogoRules
{
	public double WidthCm = 120.0;

	public double CenterHeightCm = 150.0;
}

public class WallSettings
{
	public double CoreMinThicknessCm = 18.0;

	public string[] DrywallWords = { "drywall", "dry wall", "gypsum", "gyp", "plasterboard", "plaster board", "gwb", "sheetrock", "gips", "גבס" };
}

// Lo que cada proyecto puede cambiar; estos son solo los valores con los que arranca un proyecto nuevo
public class ProjectDefaults
{
	public bool DrywallOnly = true;

	public bool AllowArtInOffices;

	public bool PlaceLogo = true;

	public bool AccentBehindTv = true;

	public int ArtworkAmount = 3;
}

// Todas las listas de nombres de rooms en un solo lugar (antes estaban repetidas, y distintas, en varios archivos)
public class RoomNameRules
{
	// Rooms that start with a TV in Room Studio
	public string[] TvRooms = { "meeting", "conference", "boardroom", "board room", "ישיבות", "ישיבה" };

	// Rooms where Room Studio suggests artwork when it opens
	public string[] OpenSpaces = { "corridor", "hall", "lobby", "reception", "lounge", "waiting", "open space", "מסדרון", "לובי", "קבלה" };

	// Private offices: no artwork unless "Allow artwork in private offices" is ticked
	public string[] PrivateOffices = { "office", "private", "manager", "director", "ceo", "cfo", "משרד" };

	// Names that make a room shared even if it also matches an office or service word ("open office")
	public string[] SharedSpaces = { "open", "workstation", "work station", "desk", "lounge", "reception", "lobby", "corridor", "hall", "kitchen", "pantry" };

	// Service rooms when the word appears anywhere in the name, even in shared rooms
	public string[] ServiceAnywhere = { "שירותים", "מחסן", "מדרגות", "מעלית" };

	// Service rooms when a whole word of the name is exactly one of these (IT, WC, STR…)
	public string[] ServiceWords = { "it", "ict", "wc", "idf", "mdf", "ups", "jan", "str", "elec", "mech", "comms", "tel", "telecom" };

	// Service rooms when a word of the name starts with one of these (STOR., CLEA., toilet…)
	public string[] ServiceStarts = { "toilet", "restroom", "bath", "showe", "lavat", "stor", "clea", "janit", "server", "servic", "electr", "mechan", "shaft", "riser", "stair", "elevat", "lift", "phone", "booth", "archiv", "utilit", "plant", "locker" };

	// Client board zones (IWG HQ / Regus / Signature…): which pieces go in which rooms
	public string[] ZoneGeneral = { "general", "corridor", "hall", "open space", "open office", "open plan", "workstation", "work station", "desk", "circulation", "מסדרון" };

	public string[] ZoneKitchen = { "kitchen", "pantry", "cafe", "café", "canteen", "coffee", "break", "מטבח" };

	public string[] ZoneMeeting = { "meeting", "conference", "boardroom", "board room", "lounge", "club", "comfort", "collaboration", "ישיבות", "ישיבה" };

	// Also where Place Logo looks for the reception wall
	public string[] ZoneReception = { "reception", "lobby", "entrance", "entry", "welcome", "front desk", "קבלה", "לובי" };
}
