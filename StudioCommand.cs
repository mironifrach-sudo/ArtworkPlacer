using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ArtworkPlacer;

[Transaction(TransactionMode.Manual)]
public class StudioCommand : IExternalCommand
{
	// Lo elegido en cada proyecto mientras Revit está abierto (también se guarda en el RVT)
	private static readonly Dictionary<string, StudioSettings> _projects = new Dictionary<string, StudioSettings>();

	// El último JSON escrito en (o leído de) cada RVT: si no cambió nada, no se toca el modelo
	private static readonly Dictionary<string, string> _stored = new Dictionary<string, string>();

	private static bool _teamWarned;

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		UIDocument uidoc = commandData.Application.ActiveUIDocument;
		if (uidoc == null || uidoc.Document.IsFamilyDocument)
		{
			TaskDialog.Show("Room Studio", "Open a project (not a family) to use Room Studio.");
			return Result.Cancelled;
		}
		Document doc = uidoc.Document;
		WarnIfTeamRulesBroken();
		string docKey = DocKey(doc);
		StudioSettings settings = SettingsFor(doc);
		DesignLayout layout = null;
		if (settings.DesignJson != null && File.Exists(settings.DesignJson))
		{
			layout = TryRead(settings.DesignJson);
		}
		try
		{
			// Cargar o quitar el JSON vuelve a armar el plano: se reabre la ventana con los rooms nuevos
			while (true)
			{
				RevitStudioHost host = new RevitStudioHost(uidoc, commandData.Application.Application.VersionNumber, layout);
				if (host.Levels.Count == 0)
				{
					TaskDialog.Show("Room Studio", "This model has no walls or rooms to plan on.");
					return Result.Cancelled;
				}
				ApplyTeamRules(settings, host);
				StudioWindow window = new StudioWindow(host, settings);
				// "Save to project" escribe en el RVT sin cerrar la ventana
				window.SaveToProject = () => Remember(doc, settings, out string error) ? null : error;
				// Ventana hija de Revit: flota delante del modelo y se centra sobre él
				new System.Windows.Interop.WindowInteropHelper(window).Owner = commandData.Application.MainWindowHandle;
				window.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
				bool? result = window.ShowDialog();
				// Place Logo usa el muro que se ve desde la entrada principal del JSON
				if (host.LogoTarget != null)
				{
					DesignMemory.LogoWalls[docKey] = host.LogoTarget;
				}
				else
				{
					DesignMemory.LogoWalls.Remove(docKey);
				}
				if (window.RequestedLayout != null)
				{
					DesignLayout read = TryRead(window.RequestedLayout);
					if (read != null)
					{
						layout = read;
						settings.DesignJson = window.RequestedLayout;
					}
					continue;
				}
				if (window.RequestedRevitRooms)
				{
					layout = null;
					settings.DesignJson = null;
					continue;
				}
				if (result != true)
				{
					return Result.Cancelled;
				}
				// Lo colocado ya está en el modelo: la próxima vez se ve como existente y el plan arranca vacío
				if (host.Place(window.Skipped))
				{
					settings.Plan = new PlanSnapshot { Source = settings.DesignJson ?? "" };
				}
				return Result.Succeeded;
			}
		}
		finally
		{
			if (!Remember(doc, settings, out string error))
			{
				TaskDialog.Show("Room Studio", "Room Studio couldn't save your plan and choices in this project, so they'll be lost when Revit closes.\n\n" + error);
			}
		}
	}

	// Primera vez en esta sesión: defaults del equipo, encima lo que el proyecto guardó en el RVT
	private static StudioSettings SettingsFor(Document doc)
	{
		string docKey = DocKey(doc);
		if (_projects.TryGetValue(docKey, out StudioSettings settings))
		{
			return settings;
		}
		ProjectDefaults defaults = TeamSettings.Current.Defaults;
		settings = new StudioSettings
		{
			DrywallOnly = defaults.DrywallOnly,
			ArtInOffices = defaults.AllowArtInOffices,
			PlaceLogo = defaults.PlaceLogo,
			AccentOnTv = defaults.AccentBehindTv,
			Amount = defaults.ArtworkAmount
		};
		string stored = ProjectStore.Read(doc);
		_stored[docKey] = stored;
		ProjectMemory.FromJson(stored)?.ApplyTo(settings);
		_projects[docKey] = settings;
		return settings;
	}

	// Las reglas del equipo se aplican en cada apertura: en Room Studio se ven pero no se editan
	private static void ApplyTeamRules(StudioSettings settings, RevitStudioHost host)
	{
		TeamSettings team = TeamSettings.Current;
		settings.Align = team.Artwork.Align;
		settings.HeightText = host.Cm(team.Artwork.HeightCm(team.Artwork.Align));
		settings.ClearText = host.Cm(team.Artwork.ClearanceCm);
		settings.GapText = host.Cm(team.Artwork.GapCm);
		settings.MaxText = team.Artwork.MaxPerWall.ToString(CultureInfo.InvariantCulture);
		settings.TvBottomText = host.Cm(team.Tv.BottomHeightCm);
		settings.TvAutoSize = team.Tv.AutoSize;
	}

	// Guarda en el RVT solo si algo cambió. false (con el motivo) si no se pudo: sigue en la sesión
	private static bool Remember(Document doc, StudioSettings settings, out string error)
	{
		error = null;
		if (!doc.IsValidObject)
		{
			return true;
		}
		string docKey = DocKey(doc);
		string json = ProjectMemory.From(settings).ToJson();
		if (_stored.TryGetValue(docKey, out string old) && old == json)
		{
			return true;
		}
		if (!ProjectStore.Write(doc, json, out error))
		{
			return false;
		}
		_stored[docKey] = json;
		return true;
	}

	private static void WarnIfTeamRulesBroken()
	{
		_ = TeamSettings.Current;
		if (_teamWarned || TeamSettings.LoadError == null)
		{
			return;
		}
		_teamWarned = true;
		TaskDialog.Show("Room Studio", "The team rules file couldn't be read, so Room Studio is using its built-in defaults.\n\n" + TeamSettings.FilePath + "\n" + TeamSettings.LoadError + "\n\nAsk whoever maintains " + TeamSettings.FileName + " to fix it, or reinstall the add-in.");
	}

	// El JSON del diseño que Room Studio usó en este proyecto (null si ninguno)
	internal static DesignLayout RememberedLayout(Document doc)
	{
		string path = SettingsFor(doc).DesignJson;
		return (path != null && File.Exists(path)) ? TryRead(path) : null;
	}

	public static string DocKey(Document doc)
	{
		return string.IsNullOrEmpty(doc.PathName) ? doc.Title : doc.PathName;
	}

	private static DesignLayout TryRead(string path)
	{
		try
		{
			return DesignLayout.Read(path);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Room Studio", "Couldn't read " + Path.GetFileName(path) + ": " + ex.Message);
			return null;
		}
	}
}
