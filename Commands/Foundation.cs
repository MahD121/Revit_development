using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickFoundationSlab : IExternalCommand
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
                TaskDialog.Show("Error", "Please select a foundation slab element.");
                return Result.Failed;
            }

            ElementId selectedId = selectedIds.FirstOrDefault();
            if (selectedId == null || selectedId == ElementId.InvalidElementId)
            {
                TaskDialog.Show("Error", "Please select a valid foundation slab element.");
                return Result.Failed;
            }

            Element selectedElement = doc.GetElement(selectedId);
            if (!(selectedElement is Floor))
            {
                TaskDialog.Show("Error", "The selected element is not a foundation slab.");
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

            using (Transaction t = new Transaction(doc, "Change Foundation Slab Thickness"))
            {
                t.Start();

                Floor foundationSlab = selectedElement as Floor;

                // Get the foundation slab type
                FloorType foundationSlabType = doc.GetElement(foundationSlab.GetTypeId()) as FloorType;

                // Access and modify the compound structure of the foundation slab type
                CompoundStructure structure = foundationSlabType.GetCompoundStructure();
                if (structure != null)
                {
                    int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                    if (coreLayerIndex >= 0)
                    {
                        // Set new thickness for the core layer
                        structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                        foundationSlabType.SetCompoundStructure(structure);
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

            TaskDialog.Show("Success", "Foundation slab thickness updated successfully.");
            return Result.Succeeded;
        }

        private double? PromptForThickness()
        {
            // Create and display a WPF dialog for input
            FoundationSlabDimensionInputDialog dialog = new FoundationSlabDimensionInputDialog();
            if (dialog.ShowDialog() == true)
            {
                return dialog.ThicknessValue;
            }

            return null;
        }
    }
}