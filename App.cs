using System;
using System.IO;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace ArtworkPlacer;

public class App : IExternalApplication
{
	private const string TabName = "Qbiq Tools";

	public Result OnStartup(UIControlledApplication app)
	{
		try
		{
			app.CreateRibbonTab("Qbiq Tools");
		}
		catch (Exception)
		{
		}
		// Una sola entrada: Room Studio hace arte, TVs, accent walls y logo por pasos. Align Heights queda aparte
		// porque arregla lo que ya está colocado. (Place Artwork, Place TV y Place Logo siguen en el código, sin botón.)
		RibbonPanel panel = app.CreateRibbonPanel("Qbiq Tools", "Studio");
		AddButton(panel, "RoomStudio", "Room\nStudio", "ArtworkPlacer.StudioCommand", "RoomStudio.png", "Plan the whole room dressing on the floor plan, step by step, then place it in one go.", "1. Path & rooms: load the camera path and check the rooms.\n2. Artwork, 3. TVs, 4. Accent walls, 5. Plants, 6. Logo: each step shows only its own options.\nEverything shows on the plan first; Place in model puts it in as one Undo.");
		AddButton(panel, "AlignArtworkHeights", "Align\nHeights", "ArtworkPlacer.AlignHeightsCommand", "AlignHeights.png", "Moves artwork that is already placed up or down so all pieces share the same height.", "Select the pieces to fix, or select nothing to align all the artwork in the active view.\nAlign by center, bottom edge or top edge, measured from each wall's level.");
		return Result.Succeeded;
	}

	private static void AddButton(RibbonPanel panel, string name, string text, string className, string iconFile, string tooltip, string description)
	{
		PushButtonData pushButtonData = new PushButtonData(name, text, typeof(App).Assembly.Location, className)
		{
			ToolTip = tooltip,
			LongDescription = description
		};
		string text2 = Path.Combine(Path.GetDirectoryName(typeof(App).Assembly.Location), iconFile);
		if (File.Exists(text2))
		{
			BitmapImage image = (BitmapImage)(pushButtonData.LargeImage = new BitmapImage(new Uri(text2)));
			pushButtonData.Image = image;
		}
		panel.AddItem(pushButtonData);
	}

	public Result OnShutdown(UIControlledApplication app)
	{
		return Result.Succeeded;
	}
}
