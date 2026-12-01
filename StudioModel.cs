using System.Collections.Generic;
using System.Windows;

namespace ArtworkPlacer;

public enum RoomUse
{
	None,
	Artwork,
	Tv
}

public class PlanRoom
{
	public long Id;

	public string Name;

	public string Number;

	public string AreaText;

	public List<Point[]> Loops = new List<Point[]>();

	public Point Label;

	public RoomUse Use;

	public bool Selected;

	public string Problem;

	public string Collection;

	public ArtZone? Zone;

	public string Title => (Number.Length == 0) ? Name : (Name + " " + Number);
}

public class PlanWall
{
	public Point[] Path;

	public double Thickness;

	public bool Separator;

	// Muro cortina o de vidrio: la cámara ve a través
	public bool Glass;
}

public class PlanDoor
{
	public Point Center;

	public Vector Along;

	public Vector Facing;

	public double Width;

	public double Thickness;
}

// Un material o tipo de muro para elegir en una lista
public class NamedId
{
	public long Id;

	public string Name;

	public override string ToString()
	{
		return Name;
	}
}

public enum AccentMode
{
	Paint,
	WallType
}

public class PlanLevel
{
	public long Id;

	public string Name;

	// Altura del nivel (pies, desde el origen interno): elige en qué nivel se dibuja el recorrido de la cámara
	public double Elevation;

	public List<PlanRoom> Rooms = new List<PlanRoom>();

	public List<PlanWall> Walls = new List<PlanWall>();

	public List<PlanDoor> Doors = new List<PlanDoor>();

	public List<Point[]> Cores = new List<Point[]>();

	public Point? Entrance;

	public Vector EntranceOut;
}

public class PlanMarker
{
	public int Key;

	public long LevelId;

	public long RoomId;

	public RoomUse Use;

	public Point Center;

	public Vector Along;

	public Vector Normal;

	public double Width;

	public string Label;

	public bool Skipped;

	public bool CanMove;

	public bool Manual;

	// Ya está en el modelo (no lo planificó Room Studio). Skipped = se borra al colocar
	public bool Existing;

	// Una planta (un círculo en el piso, no una pieza en un muro)
	public bool Plant;
}

public class PlanFace
{
	public int Key;

	public long LevelId;

	public long RoomId;

	public Point A;

	public Point B;

	public Vector Normal;

	public string Title;

	public string WallType;

	public bool Allowed;

	public string Reason;

	public bool Core;

	public bool TvWall;

	public bool Logo;

	public bool Accent;

	public bool On;

	public bool Suggested;

	public string Problem;

	public Point? AddAt;
}

public class StudioRequest
{
	public Dictionary<long, RoomUse> Uses = new Dictionary<long, RoomUse>();

	// Plantas: los tipos marcados, y si también van en oficinas cerradas
	public List<long> PlantTypes = new List<long>();

	public bool PlantsInOffices;

	public bool DrywallOnly = true;

	public bool ArtInOffices;

	public bool PlaceLogo;

	public string LogoImage;

	// Accent wall: detrás de la TV en salas de reunión, pintado o cambiando el tipo de muro
	public bool AccentOnTv = true;

	public AccentMode AccentMode;

	public long AccentMaterial = -1L;

	public long AccentWallType = -1L;

	// Cantidad de arte: 1 (menos) a 5 (más), 3 = normal
	public int Amount = 3;

	public Dictionary<long, string> RoomCollections = new Dictionary<long, string>();

	public string Client;

	public Dictionary<long, ArtZone> RoomZones = new Dictionary<long, ArtZone>();

	public List<long> ArtTypes = new List<long>();

	public List<long> TvTypes = new List<long>();

	public double? ArtHeight;

	public HeightAlign ArtAlign;

	public double Clearance;

	public int MaxPerFace;

	public double Gap;

	public double? TvBottom;

	public bool TvAutoSize;
}

public class PreviewResult
{
	public List<PlanMarker> Markers = new List<PlanMarker>();

	public List<PlanFace> Faces = new List<PlanFace>();

	public Dictionary<long, RoomUse> Uses = new Dictionary<long, RoomUse>();

	public Dictionary<long, string> Problems = new Dictionary<long, string>();

	public string Message;
}

public interface IStudioHost
{
	List<PlanLevel> Levels { get; }

	long StartLevel { get; }

	List<TypeItem> ArtTypes { get; }

	List<TypeItem> TvTypes { get; }

	List<TypeItem> PlantTypes { get; }

	// Plantas: sugerir en las esquinas de los rooms que las llevan, borrar las sugeridas, o una donde se clicó
	PreviewResult SuggestPlants();

	PreviewResult ClearPlants();

	PreviewResult AddPlant(long levelId, Point at);

	// Otro orden al azar para repartir las piezas (y las plantas)
	PreviewResult Reshuffle();

	List<ArtCollection> Collections { get; }

	List<ClientBoard> Boards { get; }

	string StartNote { get; }

	string LayoutNote { get; }

	string DesignFolder { get; }

	bool HasLogoWall { get; }

	string LogoImage { get; }

	List<NamedId> Materials { get; }

	List<NamedId> AccentWallTypes { get; }

	long AccentMaterialDefault { get; }

	long AccentWallTypeDefault { get; }

	string AccentNote { get; }

	PreviewResult ToggleAccent(int faceKey);

	PreviewResult ToggleLogo(int faceKey);

	PreviewResult Resuggest();

	Thumb Thumb(long typeId);

	double? ParseLength(string text);

	void LoadFamilies(string[] paths);

	PreviewResult Plan(StudioRequest request);

	PreviewResult SetRoomUse(IEnumerable<long> roomIds, RoomUse use);

	PreviewResult ChangeFace(int faceKey);

	PreviewResult MoveTv(long roomId);

	// La TV del room al muro clicado (si cabe ahí)
	PreviewResult MoveTvTo(int faceKey);

	// El recorrido de la cámara (puntos del plano y hacia dónde mira, en un nivel). Con onlySeen, las
	// sugerencias de arte van solo a muros que la cámara ve. null = sin recorrido
	void SetCamera(List<Point> points, List<Vector> looks, long levelId, bool onlySeen);

	PreviewResult Suggest();

	PreviewResult SetRoomCollection(long roomId, string collection);

	PreviewResult SetRoomZone(long roomId, ArtZone? zone);

	PreviewResult MovePiece(int markerKey, Point center);

	PreviewResult AddPiece(int faceKey);

	PreviewResult RemovePiece(int markerKey);

	// Lo planificado, con claves que sobreviven a cerrar y abrir (se guarda en el proyecto)
	PlanSnapshot Snapshot();

	PreviewResult Restore(PlanSnapshot snapshot);

	PreviewResult StartOver();

	// Una pieza que ya está en el modelo: marcarla (o desmarcarla) para borrarla al colocar
	PreviewResult ToggleExisting(int markerKey);
}

// The plan as the user left it, with keys that survive closing Room Studio and Revit:
// faces by wall, side, room and where they start; TVs by wall and side; existing pieces by element id.
public class PlanSnapshot
{
	// Design JSON path the plan was made on ("" = Revit rooms). A plan made on other rooms isn't restored
	public string Source = "";

	// Faces with artwork picked by hand, and faces with artwork from the suggestions
	public List<string> On = new List<string>();

	public List<string> Suggested = new List<string>();

	// Rooms switched to Artwork by hand (also lets private offices hold artwork)
	public List<long> ArtRooms = new List<long>();

	// Dragged pieces: "face#index" -> position along the wall (feet)
	public Dictionary<string, double> Pins = new Dictionary<string, double>();

	// Pieces added with "+": face -> positions along the wall (feet)
	public Dictionary<string, List<double>> Manual = new Dictionary<string, List<double>>();

	// TV moved to another wall: room -> "wallId:side"
	public Dictionary<long, string> TvWalls = new Dictionary<long, string>();

	public List<string> AccentOn = new List<string>();

	public List<string> AccentOff = new List<string>();

	public List<string> LogoOn = new List<string>();

	public bool LogoAutoOff;

	// Pieces already in the model that are marked to be deleted when placing
	public List<long> RemoveExisting = new List<long>();

	// Plants: "levelId|x|y|typeId|manual" (feet), and the random order used to share out the pieces
	public List<string> Plants = new List<string>();

	public int Seed;
}

public class StudioSettings
{
	public HashSet<long> ArtChecked = new HashSet<long>();

	public HashSet<long> TvChecked = new HashSet<long>();

	public HashSet<long> PlantChecked = new HashSet<long>();

	public bool PlantsInOffices;

	public Dictionary<long, RoomUse> Uses = new Dictionary<long, RoomUse>();

	public HeightAlign Align;

	public string HeightText;

	public string ClearText;

	public string GapText;

	public string MaxText = "2";

	public string TvBottomText;

	public bool TvAutoSize = true;

	public bool DrywallOnly = true;

	public bool ArtInOffices;

	public bool PlaceLogo = true;

	public string LogoImage;

	public bool AccentOnTv = true;

	public AccentMode AccentMode;

	public string AccentMaterial;

	public string AccentWallType;

	public int Amount = 3;

	public string Collection;

	public Dictionary<long, string> RoomCollections = new Dictionary<long, string>();

	public string Client;

	public Dictionary<long, ArtZone> RoomZones = new Dictionary<long, ArtZone>();

	// El JSON del diseño de este proyecto (se guarda en el RVT con el resto de la memoria del proyecto)
	public string DesignJson;

	// Lo planificado en el plano (muros, piezas, TVs, accent, logo); null = nunca se planificó
	public PlanSnapshot Plan;

	// El recorrido de la cámara (.xml de Enscape) de este proyecto, y si se dibuja en el plano
	public string CameraPath;

	public bool ShowPath = true;

	// Sugerir arte solo donde la cámara ve (si hay recorrido)
	public bool SuggestAlongPath = true;

	// El paso en que quedó Room Studio (solo en la sesión)
	public int Stage;
}
