using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickFloor : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // Get selected element
            var selectedIds = uiDoc.Selection.GetElementIds();
            if (selectedIds.Count == 0)
            {
                TaskDialog.Show("Error", "Please select a floor element.");
                return Result.Failed;
            }

            ElementId selectedId = selectedIds.FirstOrDefault();
            if (selectedId == null || selectedId == ElementId.InvalidElementId)
            {
                TaskDialog.Show("Error", "Please select a valid floor element.");
                return Result.Failed;
            }

            Element selectedElement = doc.GetElement(selectedId);
            if (!(selectedElement is Floor))
            {
                TaskDialog.Show("Error", "The selected element is not a floor.");
                return Result.Failed;
            }

            // Prompt user for new thickness
            double? newThicknessCm = PromptForThickness();
            if (!newThicknessCm.HasValue)
            {
                TaskDialog.Show("Error", "Invalid or no thickness value entered.");
                return Result.Failed;
            }

            // Convert cm to Revit internal units (feet)
            double newThicknessFeet = UnitUtils.ConvertToInternalUnits(newThicknessCm.Value, UnitTypeId.Centimeters);

            using (Transaction t = new Transaction(doc, "Change Floor Thickness"))
            {
                t.Start();

                Floor floor = selectedElement as Floor;

                // Get the floor type
                FloorType floorType = doc.GetElement(floor.GetTypeId()) as FloorType;

                // Access and modify the compound structure of the floor type
                CompoundStructure structure = floorType.GetCompoundStructure();
                if (structure != null)
                {
                    int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                    if (coreLayerIndex >= 0)
                    {
                        // Set new thickness for the core layer
                        structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                        floorType.SetCompoundStructure(structure);
                    }
                    else
                    {
                        TaskDialog.Show("Error", "Core layer not found.");
                        t.RollBack();
                        return Result.Failed;
                    }
                }
                else
                {
                    TaskDialog.Show("Error", "Compound structure not found.");
                    t.RollBack();
                    return Result.Failed;
                }

                t.Commit();
            }

            TaskDialog.Show("Success", "Floor thickness updated successfully.");
            return Result.Succeeded;
        }

        private double? PromptForThickness()
        {
            // Create and display a WPF dialog for input
            FloorDimensionInputDialog dialog = new FloorDimensionInputDialog();
            if (dialog.ShowDialog() == true)
            {
                return dialog.ThicknessValue;
            }

            return null;
        }
    }
}