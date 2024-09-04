using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class LocationLine : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            Document doc = uiApp.ActiveUIDocument.Document;

            // Retrieve the selected elements as ElementIds
            var selectedIds = uiApp.ActiveUIDocument.Selection.GetElementIds();

            if (selectedIds.Count == 0)
            {
                TaskDialog.Show("Error", "Please select a Wall element before running this command.");
                return Result.Failed;
            }

            using (Transaction trans = new Transaction(doc, "Wall Location Line"))
            {
                trans.Start();

                bool hasWalls = false;
                bool hasNonWalls = false;

                foreach (var id in selectedIds)
                {
                    Element ele = doc.GetElement(id);

                    if (ele is Wall wall)
                    {
                        hasWalls = true;
                        // Set the wall location line to Finish Face Exterior
                        wall.get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM).Set(2);
                    }
                    else
                    {
                        hasNonWalls = true;
                    }
                }

                trans.Commit();

                if (hasWalls)
                {
                    TaskDialog.Show("Success", "Wall location lines updated successfully.");
                }

                if (hasNonWalls)
                {
                    TaskDialog.Show("Error", "Some selected elements are not walls.");
                }
            }

            return Result.Succeeded;
        }
    }
}
