using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickColumn : IExternalCommand
    {
        public Result Execute(
          ExternalCommandData commandData,
          ref string message,
          ElementSet elements)
        {
            try
            {
                // Get the current document
                UIDocument uidoc = commandData.Application.ActiveUIDocument;
                if (uidoc == null)
                {
                    TaskDialog.Show("Error", "Unable to access the active UIDocument.");
                    return Result.Failed;
                }

                Document doc = uidoc.Document;
                if (doc == null)
                {
                    TaskDialog.Show("Error", "Unable to access the active Document.");
                    return Result.Failed;
                }

                // Get the selected element
                ElementId selectedElementId = uidoc.Selection.GetElementIds().FirstOrDefault();
                if (selectedElementId == null || selectedElementId == ElementId.InvalidElementId)
                {
                    TaskDialog.Show("Error", "Please select a column.");
                    return Result.Failed;
                }

                Element element = doc.GetElement(selectedElementId);
                if (element == null || !(element is FamilyInstance))
                {
                    TaskDialog.Show("Error", "Selected element is not a valid column.");
                    return Result.Failed;
                }

                // Get the family symbol (type) of the selected element
                FamilyInstance familyInstance = element as FamilyInstance;
                FamilySymbol familySymbol = familyInstance.Symbol;

                // Determine if the column is circular or rectangular by checking for diameter/radius parameter existence
                bool isCircular = familySymbol.LookupParameter("Durchmesser") != null || familySymbol.LookupParameter("Radius") != null;

                // Prompt user for new dimensions
                var dialog = new DimensionInputDialog();
                if (dialog.ShowDialog() != true)
                {
                    TaskDialog.Show("Error", "Invalid or no dimension value entered.");
                    return Result.Failed;
                }

                // Start a transaction to modify the parameters
                using (Transaction trans = new Transaction(doc, "Modify Column Parameters"))
                {
                    trans.Start();

                    if (isCircular)
                    {
                        // Handle circular column
                        double newDiameterCm = dialog.DiameterValue;
                        double newDiameterFeet = UnitUtils.ConvertToInternalUnits(newDiameterCm, UnitTypeId.Centimeters);

                        // Set the parameter on the type level if not found in instance parameters
                        bool success = SetParameter(familyInstance, familySymbol, newDiameterFeet, "Durchmesser", "Diameter", "Radius");
                        if (!success)
                        {
                            TaskDialog.Show("Error", "Could not find or modify 'Durchmesser' or 'Diameter' parameter.");
                            trans.RollBack();
                            return Result.Failed;
                        }
                    }
                    else
                    {
                        // Handle rectangular column
                        double newWidthCm = dialog.WidthValue;
                        double newDepthCm = dialog.DepthValue;
                        double newWidthFeet = UnitUtils.ConvertToInternalUnits(newWidthCm, UnitTypeId.Centimeters);
                        double newDepthFeet = UnitUtils.ConvertToInternalUnits(newDepthCm, UnitTypeId.Centimeters);

                        // Set the parameter on the type level if not found in instance parameters
                        bool widthSuccess = SetParameter(familyInstance, familySymbol, newWidthFeet, "Breite", "Width", "B");
                        if (!widthSuccess)
                        {
                            TaskDialog.Show("Error", "Could not find or modify 'Breite' or 'B' parameter in Type Properties.");
                            trans.RollBack();
                            return Result.Failed;
                        }

                        bool depthSuccess = SetParameter(familyInstance, familySymbol, newDepthFeet, "Tiefe", "Depth", "H");
                        if (!depthSuccess)
                        {
                            TaskDialog.Show("Error", "Could not find or modify 'Tiefe' or 'H' parameter in Type Properties.");
                            trans.RollBack();
                            return Result.Failed;
                        }
                    }

                    trans.Commit();
                }

                TaskDialog.Show("Success", "Column parameters updated successfully.");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}\n{ex.StackTrace}");
                return Result.Failed;
            }
        }

        private bool SetParameter(FamilyInstance familyInstance, FamilySymbol familySymbol, double value, params string[] paramNames)
        {
            // First, try to set the instance parameter
            foreach (string paramName in paramNames)
            {
                Parameter param = familyInstance.LookupParameter(paramName);
                if (param != null && param.StorageType == StorageType.Double && !param.IsReadOnly)
                {
                    param.Set(value);
                    return true;
                }
            }

            // If instance parameter not found, try to set the type parameter
            foreach (string paramName in paramNames)
            {
                Parameter param = familySymbol.LookupParameter(paramName);
                if (param != null && param.StorageType == StorageType.Double && !param.IsReadOnly)
                {
                    param.Set(value);
                    return true;
                }
            }

            return false;
        }
    }
}



//please bear in mind that this code may encounter errors if the elements and parameters have not been designed as they should be! this means that the logic behind the script is to follow the defined basic Revit element modelling definition, anything out of order may cause errors!
//Bitte beachten Sie, dass dieser Code auf Fehler stoßen kann, wenn die Elemente und Parameter nicht so gestaltet sind, wie sie sein sollten! Das bedeutet, dass die Logik hinter dem Skript der definierten grundlegenden Revit-Modellierungsdefinition folgen muss, alles, was nicht in der richtigen Reihenfolge ist, kann Fehler verursachen!