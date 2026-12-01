using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace ArtworkPlacer;

// What one project chose in Room Studio (not the team rules). Saved inside the RVT by ProjectStore,
// so it travels with the model: whoever opens the project next gets the same setup.
public class ProjectMemory
{
	public const int CurrentVersion = 1;

	public string DesignJson;

	public string Client;

	public string Collection;

	public string LogoImage;

	public bool DrywallOnly;

	public bool ArtInOffices;

	public bool PlaceLogo;

	public bool AccentOnTv;

	public AccentMode AccentMode;

	public string AccentMaterial;

	public string AccentWallType;

	public int Amount;

	public Dictionary<long, RoomUse> Uses = new Dictionary<long, RoomUse>();

	public Dictionary<long, string> RoomCollections = new Dictionary<long, string>();

	public Dictionary<long, ArtZone> RoomZones = new Dictionary<long, ArtZone>();

	public HashSet<long> ArtChecked = new HashSet<long>();

	public HashSet<long> TvChecked = new HashSet<long>();

	public HashSet<long> PlantChecked = new HashSet<long>();

	public bool PlantsInOffices;

	public PlanSnapshot Plan;

	public string CameraPath;

	public bool ShowPath = true;

	public bool SuggestAlongPath = true;

	// Keys present in the stored JSON: only those overwrite the team defaults when loading
	private readonly HashSet<string> _present = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	public static ProjectMemory From(StudioSettings s)
	{
		return new ProjectMemory
		{
			DesignJson = s.DesignJson,
			Client = s.Client,
			Collection = s.Collection,
			LogoImage = s.LogoImage,
			DrywallOnly = s.DrywallOnly,
			ArtInOffices = s.ArtInOffices,
			PlaceLogo = s.PlaceLogo,
			AccentOnTv = s.AccentOnTv,
			AccentMode = s.AccentMode,
			AccentMaterial = s.AccentMaterial,
			AccentWallType = s.AccentWallType,
			Amount = s.Amount,
			Uses = new Dictionary<long, RoomUse>(s.Uses),
			RoomCollections = new Dictionary<long, string>(s.RoomCollections),
			RoomZones = new Dictionary<long, ArtZone>(s.RoomZones),
			ArtChecked = new HashSet<long>(s.ArtChecked),
			TvChecked = new HashSet<long>(s.TvChecked),
			PlantChecked = new HashSet<long>(s.PlantChecked),
			PlantsInOffices = s.PlantsInOffices,
			Plan = s.Plan,
			CameraPath = s.CameraPath,
			ShowPath = s.ShowPath,
			SuggestAlongPath = s.SuggestAlongPath
		};
	}

	public void ApplyTo(StudioSettings s)
	{
		if (Has("designJson")) s.DesignJson = DesignJson;
		if (Has("client")) s.Client = Client;
		if (Has("collection")) s.Collection = Collection;
		if (Has("logoImage")) s.LogoImage = LogoImage;
		if (Has("drywallOnly")) s.DrywallOnly = DrywallOnly;
		if (Has("artInOffices")) s.ArtInOffices = ArtInOffices;
		if (Has("placeLogo")) s.PlaceLogo = PlaceLogo;
		if (Has("accentOnTv")) s.AccentOnTv = AccentOnTv;
		if (Has("accentMode")) s.AccentMode = AccentMode;
		if (Has("accentMaterial")) s.AccentMaterial = AccentMaterial;
		if (Has("accentWallType")) s.AccentWallType = AccentWallType;
		if (Has("amount")) s.Amount = Math.Max(1, Math.Min(5, Amount));
		if (Has("uses")) s.Uses = new Dictionary<long, RoomUse>(Uses);
		if (Has("roomCollections")) s.RoomCollections = new Dictionary<long, string>(RoomCollections);
		if (Has("roomZones")) s.RoomZones = new Dictionary<long, ArtZone>(RoomZones);
		if (Has("artChecked")) s.ArtChecked = new HashSet<long>(ArtChecked);
		if (Has("tvChecked")) s.TvChecked = new HashSet<long>(TvChecked);
		if (Has("plantChecked")) s.PlantChecked = new HashSet<long>(PlantChecked);
		if (Has("plantsInOffices")) s.PlantsInOffices = PlantsInOffices;
		if (Has("plan") && Plan != null) s.Plan = Plan;
		if (Has("cameraPath")) s.CameraPath = CameraPath;
		if (Has("showPath")) s.ShowPath = ShowPath;
		if (Has("suggestAlongPath")) s.SuggestAlongPath = SuggestAlongPath;
	}

	private bool Has(string key)
	{
		return _present.Contains(key);
	}

	public string ToJson()
	{
		// Orden fijo de claves: el mismo contenido da siempre el mismo texto (así se sabe si cambió algo)
		Dictionary<string, object> d = new Dictionary<string, object>
		{
			["version"] = CurrentVersion,
			["designJson"] = DesignJson,
			["client"] = Client,
			["collection"] = Collection,
			["logoImage"] = LogoImage,
			["drywallOnly"] = DrywallOnly,
			["artInOffices"] = ArtInOffices,
			["placeLogo"] = PlaceLogo,
			["accentOnTv"] = AccentOnTv,
			["accentMode"] = AccentMode.ToString(),
			["accentMaterial"] = AccentMaterial,
			["accentWallType"] = AccentWallType,
			["amount"] = Amount,
			["uses"] = Uses.OrderBy((KeyValuePair<long, RoomUse> kv) => kv.Key).ToDictionary((KeyValuePair<long, RoomUse> kv) => Key(kv.Key), (KeyValuePair<long, RoomUse> kv) => (object)kv.Value.ToString()),
			["roomCollections"] = RoomCollections.OrderBy((KeyValuePair<long, string> kv) => kv.Key).ToDictionary((KeyValuePair<long, string> kv) => Key(kv.Key), (KeyValuePair<long, string> kv) => (object)kv.Value),
			["roomZones"] = RoomZones.OrderBy((KeyValuePair<long, ArtZone> kv) => kv.Key).ToDictionary((KeyValuePair<long, ArtZone> kv) => Key(kv.Key), (KeyValuePair<long, ArtZone> kv) => (object)kv.Value.ToString()),
			["artChecked"] = ArtChecked.OrderBy((long id) => id).ToArray(),
			["tvChecked"] = TvChecked.OrderBy((long id) => id).ToArray(),
			["plantChecked"] = PlantChecked.OrderBy((long id) => id).ToArray(),
			["plantsInOffices"] = PlantsInOffices,
			["plan"] = (Plan == null) ? null : PlanToJson(Plan),
			["cameraPath"] = CameraPath,
			["showPath"] = ShowPath,
			["suggestAlongPath"] = SuggestAlongPath
		};
		return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(d);
	}

	// null si no hay nada guardado o si no se puede leer (entonces se usan los defaults del equipo)
	public static ProjectMemory FromJson(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return null;
		}
		try
		{
			JavaScriptSerializer js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
			if (!(js.DeserializeObject(json) is Dictionary<string, object> d))
			{
				return null;
			}
			ProjectMemory m = new ProjectMemory();
			foreach (string key in d.Keys)
			{
				m._present.Add(key);
			}
			m.DesignJson = Str(d, "designJson");
			m.Client = Str(d, "client");
			m.Collection = Str(d, "collection");
			m.LogoImage = Str(d, "logoImage");
			m.DrywallOnly = Get(d, "drywallOnly") is bool dry && dry;
			m.ArtInOffices = Get(d, "artInOffices") is bool off && off;
			m.PlaceLogo = Get(d, "placeLogo") is bool logo && logo;
			m.AccentOnTv = Get(d, "accentOnTv") is bool acc && acc;
			if (!Enum.TryParse(Str(d, "accentMode") ?? "", out m.AccentMode))
			{
				m._present.Remove("accentMode");
			}
			m.AccentMaterial = Str(d, "accentMaterial");
			m.AccentWallType = Str(d, "accentWallType");
			object amount = Get(d, "amount");
			if (amount is int || amount is long || amount is decimal || amount is double)
			{
				m.Amount = Convert.ToInt32(amount, CultureInfo.InvariantCulture);
			}
			else
			{
				m._present.Remove("amount");
			}
			m.Uses = Map(d, "uses", (object v) => (v is string s && Enum.TryParse(s, out RoomUse u)) ? new RoomUse?(u) : null);
			m.RoomCollections = Map(d, "roomCollections", (object v) => v as string);
			m.RoomZones = Map(d, "roomZones", (object v) => (v is string s && Enum.TryParse(s, out ArtZone z)) ? new ArtZone?(z) : null);
			m.ArtChecked = Ids(d, "artChecked");
			m.TvChecked = Ids(d, "tvChecked");
			m.PlantChecked = Ids(d, "plantChecked");
			m.PlantsInOffices = Get(d, "plantsInOffices") is bool inOffices && inOffices;
			m.Plan = (Get(d, "plan") is Dictionary<string, object> plan) ? PlanFromJson(plan) : null;
			m.CameraPath = Str(d, "cameraPath");
			m.ShowPath = !(Get(d, "showPath") is bool show) || show;
			m.SuggestAlongPath = !(Get(d, "suggestAlongPath") is bool along) || along;
			return m;
		}
		catch
		{
			return null;
		}
	}

	private static Dictionary<string, object> PlanToJson(PlanSnapshot p)
	{
		return new Dictionary<string, object>
		{
			["source"] = p.Source ?? "",
			["on"] = p.On.Distinct().OrderBy((string k) => k, StringComparer.Ordinal).ToArray(),
			["suggested"] = p.Suggested.Distinct().OrderBy((string k) => k, StringComparer.Ordinal).ToArray(),
			["artRooms"] = p.ArtRooms.Distinct().OrderBy((long id) => id).ToArray(),
			["pins"] = p.Pins.OrderBy((KeyValuePair<string, double> kv) => kv.Key, StringComparer.Ordinal).ToDictionary((KeyValuePair<string, double> kv) => kv.Key, (KeyValuePair<string, double> kv) => (object)Math.Round(kv.Value, 4)),
			["manual"] = p.Manual.Where((KeyValuePair<string, List<double>> kv) => kv.Value.Count > 0).OrderBy((KeyValuePair<string, List<double>> kv) => kv.Key, StringComparer.Ordinal).ToDictionary((KeyValuePair<string, List<double>> kv) => kv.Key, (KeyValuePair<string, List<double>> kv) => (object)kv.Value.Select((double u) => Math.Round(u, 4)).ToArray()),
			["tvWalls"] = p.TvWalls.OrderBy((KeyValuePair<long, string> kv) => kv.Key).ToDictionary((KeyValuePair<long, string> kv) => Key(kv.Key), (KeyValuePair<long, string> kv) => (object)kv.Value),
			["accentOn"] = p.AccentOn.Distinct().OrderBy((string k) => k, StringComparer.Ordinal).ToArray(),
			["accentOff"] = p.AccentOff.Distinct().OrderBy((string k) => k, StringComparer.Ordinal).ToArray(),
			["logoOn"] = p.LogoOn.Distinct().OrderBy((string k) => k, StringComparer.Ordinal).ToArray(),
			["logoAutoOff"] = p.LogoAutoOff,
			["removeExisting"] = p.RemoveExisting.Distinct().OrderBy((long id) => id).ToArray(),
			["plants"] = p.Plants.ToArray(),
			["seed"] = p.Seed
		};
	}

	private static PlanSnapshot PlanFromJson(Dictionary<string, object> d)
	{
		PlanSnapshot p = new PlanSnapshot
		{
			Source = Str(d, "source") ?? "",
			On = Strings(d, "on"),
			Suggested = Strings(d, "suggested"),
			ArtRooms = Ids(d, "artRooms").ToList(),
			AccentOn = Strings(d, "accentOn"),
			AccentOff = Strings(d, "accentOff"),
			LogoOn = Strings(d, "logoOn"),
			LogoAutoOff = Get(d, "logoAutoOff") is bool off && off,
			RemoveExisting = Ids(d, "removeExisting").ToList(),
			TvWalls = Map(d, "tvWalls", (object v) => v as string),
			Plants = Strings(d, "plants"),
			Seed = IsNumber(Get(d, "seed")) ? Convert.ToInt32(Get(d, "seed"), CultureInfo.InvariantCulture) : 0
		};
		if (Get(d, "pins") is Dictionary<string, object> pins)
		{
			foreach (KeyValuePair<string, object> kv in pins)
			{
				if (IsNumber(kv.Value))
				{
					p.Pins[kv.Key] = Convert.ToDouble(kv.Value, CultureInfo.InvariantCulture);
				}
			}
		}
		if (Get(d, "manual") is Dictionary<string, object> manual)
		{
			foreach (KeyValuePair<string, object> kv in manual)
			{
				if (kv.Value is IEnumerable list && !(kv.Value is string))
				{
					List<double> us = list.Cast<object>().Where(IsNumber).Select((object v) => Convert.ToDouble(v, CultureInfo.InvariantCulture)).ToList();
					if (us.Count > 0)
					{
						p.Manual[kv.Key] = us;
					}
				}
			}
		}
		return p;
	}

	private static bool IsNumber(object v)
	{
		return v is int || v is long || v is decimal || v is double;
	}

	private static List<string> Strings(Dictionary<string, object> d, string key)
	{
		List<string> result = new List<string>();
		if (Get(d, key) is IEnumerable list && !(list is string))
		{
			result.AddRange(list.OfType<string>());
		}
		return result;
	}

	private static string Key(long id)
	{
		return id.ToString(CultureInfo.InvariantCulture);
	}

	private static object Get(Dictionary<string, object> d, string key)
	{
		return d.TryGetValue(key, out object v) ? v : null;
	}

	private static string Str(Dictionary<string, object> d, string key)
	{
		return Get(d, key) as string;
	}

	private static Dictionary<long, T> Map<T>(Dictionary<string, object> d, string key, Func<object, T?> convert) where T : struct
	{
		Dictionary<long, T> result = new Dictionary<long, T>();
		if (Get(d, key) is Dictionary<string, object> map)
		{
			foreach (KeyValuePair<string, object> kv in map)
			{
				T? value = convert(kv.Value);
				if (value.HasValue && long.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
				{
					result[id] = value.Value;
				}
			}
		}
		return result;
	}

	private static Dictionary<long, string> Map(Dictionary<string, object> d, string key, Func<object, string> convert)
	{
		Dictionary<long, string> result = new Dictionary<long, string>();
		if (Get(d, key) is Dictionary<string, object> map)
		{
			foreach (KeyValuePair<string, object> kv in map)
			{
				string value = convert(kv.Value);
				if (value != null && long.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
				{
					result[id] = value;
				}
			}
		}
		return result;
	}

	private static HashSet<long> Ids(Dictionary<string, object> d, string key)
	{
		HashSet<long> result = new HashSet<long>();
		if (Get(d, key) is IEnumerable list && !(list is string))
		{
			foreach (object v in list)
			{
				if (v is int || v is long || v is decimal || v is double)
				{
					result.Add(Convert.ToInt64(v, CultureInfo.InvariantCulture));
				}
			}
		}
		return result;
	}
}
