using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickWall : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            // Get the current document
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // Get the selected element
            ElementId selectedElementId = uidoc.Selection.GetElementIds().FirstOrDefault();
            if (selectedElementId == null)
            {
                TaskDialog.Show("Error", "Please select a wall element.");
                return Result.Failed;
            }

            // Get the selected element
            Element element = doc.GetElement(selectedElementId);
            if (element == null || !(element is Wall))
            {
                TaskDialog.Show("Error", "Selected element is not a valid wall.");
                return Result.Failed;
            }

            // Get the wall type (type) of the selected element
            Wall wall = element as Wall;
            WallType wallType = wall.WallType;

            // Prompt user for new thickness dimension
            double? newThicknessCm = PromptForThickness();
            if (!newThicknessCm.HasValue)
            {
                TaskDialog.Show("Error", "Invalid or no thickness value entered.");
                return Result.Failed;
            }

            // Convert cm to Revit internal units (feet)
            double newThicknessFeet = UnitUtils.ConvertToInternalUnits(newThicknessCm.Value, UnitTypeId.Centimeters);

            // Start a transaction to modify the wall structure
            using (Transaction trans = new Transaction(doc, "Modify Wall Thickness"))
            {
                trans.Start();

                CompoundStructure structure = wallType.GetCompoundStructure();
                if (structure != null)
                {
                    int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                    if (coreLayerIndex >= 0)
                    {
                        // Set new thickness for the core layer
                        structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                        wallType.SetCompoundStructure(structure);
                    }
                    else
                    {
                        TaskDialog.Show("Error", "Core layer not found.");
                        trans.RollBack();
                        return Result.Failed;
                    }
                }
                else
                {
                    TaskDialog.Show("Error", "Compound structure not found.");
                    trans.RollBack();
                    return Result.Failed;
                }

                trans.Commit();
            }

            TaskDialog.Show("Success", "Wall thickness updated successfully.");
            return Result.Succeeded;
        }

        private double? PromptForThickness()
        {
            // Create and display a WPF dialog for input
            ThicknessInputDialog dialog = new ThicknessInputDialog();
            if (dialog.ShowDialog() == true)
            {
                return dialog.ThicknessValue;
            }

            return null;
        }
    }
}


