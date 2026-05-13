using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using Newtonsoft.Json;

using System;
using System.IO;
using System.Threading;

namespace RevitWallPlugin
{
    public class WallEventHandler : IExternalEventHandler
    {
        private static bool isProcessing = false;

        public void Execute(UIApplication app)
        {
            if (isProcessing)
                return;

            isProcessing = true;

            try
            {
                if (app.ActiveUIDocument == null)
                {
                    TaskDialog.Show(
                        "ERROR",
                        "No active Revit document open");

                    isProcessing = false;
                    return;
                }

                Document doc =
                    app.ActiveUIDocument.Document;

                string path =
                    @"C:\Users\onkar\source\repos\RevitWallPlugin\RevitWallPlugin\MCP_Wall\wall.json";

                if (!File.Exists(path))
                {
                    TaskDialog.Show(
                        "ERROR",
                        "wall.json not found");

                    isProcessing = false;
                    return;
                }

                // wait briefly so python finishes writing
                Thread.Sleep(200);

                string json =
                    File.ReadAllText(path);

                if (string.IsNullOrWhiteSpace(json))
                {
                    TaskDialog.Show(
                        "ERROR",
                        "JSON file empty");

                    isProcessing = false;
                    return;
                }

                dynamic data =
                    JsonConvert.DeserializeObject(json);

                if (data == null)
                {
                    TaskDialog.Show(
                        "ERROR",
                        "JSON deserialize failed");

                    isProcessing = false;
                    return;
                }

                // prevent duplicate wall creation
                if ((bool)data.processed == true)
                {
                    isProcessing = false;
                    return;
                }

                double length =
                    (double)data.length;

                double height =
                    (double)data.height;

                TaskDialog.Show(
                    "DEBUG",
                    $"Creating wall\nLength: {length}\nHeight: {height}");

                using (Transaction t =
                    new Transaction(doc, "Create AI Wall"))
                {
                    t.Start();

                    Level level =
                        new FilteredElementCollector(doc)
                        .OfClass(typeof(Level))
                        .FirstElement() as Level;

                    if (level == null)
                    {
                        TaskDialog.Show(
                            "ERROR",
                            "No level found");

                        t.RollBack();

                        isProcessing = false;
                        return;
                    }

                    // convert mm -> feet
                    double revitLength =
                        length / 304.8;

                    double revitHeight =
                        height / 304.8;

                    XYZ start =
                        new XYZ(0, 0, 0);

                    XYZ end =
                        new XYZ(revitLength, 0, 0);

                    Curve curve =
                        Line.CreateBound(start, end);

                    TaskDialog.Show(
                        "DEBUG",
                        "Before Wall.Create");

                    Wall wall =
                        Wall.Create(
                            doc,
                            curve,
                            level.Id,
                            false);

                    TaskDialog.Show(
                        "DEBUG",
                        "After Wall.Create");

                    // set wall height
                    Parameter param =
                        wall.get_Parameter(
                            BuiltInParameter.WALL_USER_HEIGHT_PARAM);

                    if (param != null)
                    {
                        param.Set(revitHeight);
                    }

                    t.Commit();

                    doc.Regenerate();
                }

                // mark processed
                data.processed = true;

                File.WriteAllText(
                    path,
                    JsonConvert.SerializeObject(data));

                TaskDialog.Show(
                    "SUCCESS",
                    "Wall created successfully");
            }
            catch (Exception ex)
            {
                TaskDialog.Show(
                    "EXCEPTION",
                    ex.ToString());
            }

            isProcessing = false;
        }

        public string GetName()
        {
            return "Wall Event Handler";
        }
    }
}