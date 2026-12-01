namespace ArtworkPlacer;

// Las listas de nombres vienen de las reglas del equipo (QbiqStudio.team.json, "roomNames")
internal static class RoomWords
{
	private static RoomNameRules Names => TeamSettings.Current.RoomNames;

	public static string[] TvRooms => Names.TvRooms;

	public static string[] OpenSpaces => Names.OpenSpaces;

	public static string[] PrivateOffices => Names.PrivateOffices;

	public static string[] SharedSpaces => Names.SharedSpaces;

	public static string[] ServiceAnywhere => Names.ServiceAnywhere;

	public static string[] ServiceWords => Names.ServiceWords;

	public static string[] ServiceStarts => Names.ServiceStarts;

	public static string[] ZoneGeneral => Names.ZoneGeneral;

	public static string[] ZoneKitchen => Names.ZoneKitchen;

	public static string[] ZoneMeeting => Names.ZoneMeeting;

	public static string[] Reception => Names.ZoneReception;

	public static string[] Drywall => TeamSettings.Current.Walls.DrywallWords;
}
