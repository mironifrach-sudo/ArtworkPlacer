using System;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace ArtworkPlacer;

// Guarda la memoria del proyecto (un texto JSON) dentro del RVT, en un DataStorage invisible.
// Viaja con el modelo: quien abra el proyecto después encuentra lo mismo.
internal static class ProjectStore
{
	// No cambiar: es la identidad del dato guardado en todos los proyectos
	private static readonly Guid SchemaGuid = new Guid("4f6b2c1e-8a3d-4b7e-9f20-3c5d7e1a9b46");

	private const string SchemaName = "QbiqRoomStudioMemory";

	private const string FieldName = "Json";

	public static string Read(Document doc)
	{
		try
		{
			Schema schema = Schema.Lookup(SchemaGuid);
			if (schema == null)
			{
				return null;
			}
			DataStorage storage = Find(doc, schema);
			return storage?.GetEntity(schema).Get<string>(FieldName);
		}
		catch (Exception)
		{
			return null;
		}
	}

	// false (con el motivo) si el modelo no se pudo modificar, por ejemplo si es de solo lectura
	public static bool Write(Document doc, string json, out string error)
	{
		error = null;
		if (doc.IsReadOnly)
		{
			error = "the model is read-only";
			return false;
		}
		try
		{
			Schema schema = GetOrCreateSchema();
			using (Transaction t = new Transaction(doc, "Room Studio: remember project choices"))
			{
				t.Start();
				DataStorage storage = Find(doc, schema) ?? DataStorage.Create(doc);
				Entity entity = new Entity(schema);
				entity.Set(FieldName, json ?? "");
				storage.SetEntity(entity);
				t.Commit();
			}
			return true;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	private static DataStorage Find(Document doc, Schema schema)
	{
		return new FilteredElementCollector(doc).OfClass(typeof(DataStorage)).Cast<DataStorage>()
			.FirstOrDefault((DataStorage ds) => ds.GetEntity(schema).IsValid());
	}

	private static Schema GetOrCreateSchema()
	{
		Schema schema = Schema.Lookup(SchemaGuid);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder builder = new SchemaBuilder(SchemaGuid);
		builder.SetSchemaName(SchemaName);
		builder.SetDocumentation("Room Studio choices for this project (JSON): design file, client, rooms, accent walls.");
		builder.SetReadAccessLevel(AccessLevel.Public);
		builder.SetWriteAccessLevel(AccessLevel.Public);
		builder.AddSimpleField(FieldName, typeof(string));
		return builder.Finish();
	}
}
