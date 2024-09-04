using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickRoof : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // Get selected element
            ElementId selectedId = uiDoc.Selection.GetElementIds().FirstOrDefault();
            if (selectedId == null || selectedId == ElementId.InvalidElementId)
            {
                TaskDialog.Show("Error", "Please select a roof element.");
                return Result.Failed;
            }

            Element selectedElement = doc.GetElement(selectedId);
            if (selectedElement == null)
            {
                TaskDialog.Show("Error", "Selected element could not be found.");
                return Result.Failed;
            }

            if (!(selectedElement is RoofBase))
            {
                TaskDialog.Show("Error", "The selected element is not a roof.");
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

            using (Transaction t = new Transaction(doc, "Change Roof Thickness"))
            {
                t.Start();

                RoofBase roof = selectedElement as RoofBase;

                // Get the roof type
                RoofType roofType = doc.GetElement(roof.GetTypeId()) as RoofType;

                // Access and modify the compound structure of the roof type
                CompoundStructure structure = roofType.GetCompoundStructure();
                if (structure != null)
                {
                    int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                    if (coreLayerIndex >= 0)
                    {
                        // Set new thickness for the core layer
                        structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                        roofType.SetCompoundStructure(structure);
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

            TaskDialog.Show("Success", "Roof thickness updated successfully.");
            return Result.Succeeded;
        }

        private double? PromptForThickness()
        {
            // Create and display a WPF dialog for input
            RoofDimensionInputDialog dialog = new RoofDimensionInputDialog();
            if (dialog.ShowDialog() == true)
            {
                return dialog.ThicknessValue;
            }

            return null;
        }
    }
}
