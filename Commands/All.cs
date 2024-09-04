using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BIM2Print
{
    [Transaction(TransactionMode.Manual)]
    public class ClickToThickAll : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            try
            {
                UIDocument uiDoc = commandData.Application.ActiveUIDocument;
                Document doc = uiDoc.Document;

                var selectedElementIds = uiDoc.Selection.GetElementIds();
                if (selectedElementIds.Count == 0)
                {
                    TaskDialog.Show("Error", "Please select your elements first.");
                    return Result.Cancelled;
                }

                // Retrieve current dimensions
                var dimensions = GetCurrentDimensions(doc, selectedElementIds);

                // Show the input dialog with current dimensions
                AllElementsDimensionInputDialog dialog = new AllElementsDimensionInputDialog(
                    dimensions.wallThickness,
                    dimensions.columnWidth,
                    dimensions.columnDepth,
                    dimensions.columnDiameter,
                    dimensions.foundationSlabThickness,
                    dimensions.roofThickness,
                    dimensions.floorThickness);

                if (dialog.ShowDialog() != true)
                {
                    return Result.Cancelled;
                }

                bool changesMade = false;

                using (Transaction t = new Transaction(doc, "Change Elements Dimensions"))
                {
                    t.Start();

                    // Update dimensions for selected elements
                    foreach (ElementId id in selectedElementIds)
                    {
                        Element element = doc.GetElement(id);
                        if (element is Wall && dialog.WallThicknessValue.HasValue)
                        {
                            if (UpdateWallThickness(doc, element as Wall, dialog.WallThicknessValue.Value))
                            {
                                changesMade = true;
                            }
                        }
                        else if (element is Floor foundationSlab && dialog.FoundationSlabThicknessValue.HasValue && IsFoundationSlab(foundationSlab))
                        {
                            if (UpdateFloorThickness(doc, foundationSlab, dialog.FoundationSlabThicknessValue.Value))
                            {
                                changesMade = true;
                            }
                        }
                        else if (element is RoofBase roof && dialog.RoofThicknessValue.HasValue)
                        {
                            if (UpdateRoofThickness(doc, roof, dialog.RoofThicknessValue.Value))
                            {
                                changesMade = true;
                            }
                        }
                        else if (element is Floor floorElement && dialog.FloorThicknessValue.HasValue && !IsFoundationSlab(floorElement))
                        {
                            if (UpdateFloorThickness(doc, floorElement, dialog.FloorThicknessValue.Value))
                            {
                                changesMade = true;
                            }
                        }
                        else if (element is FamilyInstance column && IsColumn(column))
                        {
                            if (UpdateColumnDimensions(doc, column, dialog))
                            {
                                changesMade = true;
                            }
                        }
                    }

                    if (changesMade)
                    {
                        t.Commit();
                        TaskDialog.Show("Success", "Element dimensions updated successfully.");
                    }
                    else
                    {
                        t.RollBack();
                        TaskDialog.Show("Error", "No changes were made to the selected elements.");
                        return Result.Failed;
                    }
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error", $"An error occurred: {ex.Message}\n{ex.StackTrace}");
                return Result.Failed;
            }
        }

        public static (List<double?> wallThickness, List<double?> columnWidth, List<double?> columnDepth, List<double?> columnDiameter,
                List<double?> foundationSlabThickness, List<double?> roofThickness, List<double?> floorThickness) GetCurrentDimensions(Document doc, ICollection<ElementId> elementIds)
        {
            List<double?> wallThickness = new List<double?>(), columnWidth = new List<double?>(), columnDepth = new List<double?>(), columnDiameter = new List<double?>();
            List<double?> foundationSlabThickness = new List<double?>(), roofThickness = new List<double?>(), floorThickness = new List<double?>();

            foreach (var elementId in elementIds)
            {
                Element element = doc.GetElement(elementId);

                if (element is Wall wall)
                {
                    wallThickness.Add(GetWallThickness(wall));
                }
                else if (element is Floor floor)
                {
                    if (IsFoundationSlab(floor))
                    {
                        foundationSlabThickness.Add(GetFloorThickness(floor));
                    }
                    else
                    {
                        floorThickness.Add(GetFloorThickness(floor));
                    }
                }
                else if (element is RoofBase roof)
                {
                    roofThickness.Add(GetRoofThickness(roof));
                }
                else if (element is FamilyInstance column && IsColumn(column))
                {
                    // Try to get the values with common parameter names
                    double? width = GetParameterValue(column, "Breite", "B", "Width");
                    double? depth = GetParameterValue(column, "Tiefe", "H", "Depth");
                    double? diameter = GetParameterValue(column, "Durchmesser", "Diameter");

                    // If not found, try alternative method by checking all parameters
                    if (width == null || depth == null || diameter == null)
                    {
                        (width, depth, diameter) = FindColumnDimensions(column);
                    }

                    columnWidth.Add(width);
                    columnDepth.Add(depth);
                    columnDiameter.Add(diameter);
                }
            }

            return (wallThickness, columnWidth, columnDepth, columnDiameter,
                    foundationSlabThickness, roofThickness, floorThickness);
        }

        private static double? GetWallThickness(Wall wall)
        {
            WallType wallType = wall.WallType;
            CompoundStructure structure = wallType.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    return UnitUtils.ConvertFromInternalUnits(structure.GetLayerWidth(coreLayerIndex), UnitTypeId.Centimeters);
                }
            }
            return null;
        }

        private static double? GetFloorThickness(Floor floor)
        {
            FloorType floorType = floor.Document.GetElement(floor.GetTypeId()) as FloorType;
            CompoundStructure structure = floorType?.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    return UnitUtils.ConvertFromInternalUnits(structure.GetLayerWidth(coreLayerIndex), UnitTypeId.Centimeters);
                }
            }
            return null;
        }

        private static double? GetRoofThickness(RoofBase roof)
        {
            RoofType roofType = roof.Document.GetElement(roof.GetTypeId()) as RoofType;
            CompoundStructure structure = roofType?.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    return UnitUtils.ConvertFromInternalUnits(structure.GetLayerWidth(coreLayerIndex), UnitTypeId.Centimeters);
                }
            }
            return null;
        }

        private static double? GetParameterValue(Element element, params string[] paramNames)
        {
            foreach (var paramName in paramNames)
            {
                Parameter param = element.LookupParameter(paramName);
                if (param == null)
                {
                    // Fallback to type parameter
                    param = element.Document.GetElement(element.GetTypeId())?.LookupParameter(paramName);
                }

                if (param != null && param.StorageType == StorageType.Double)
                {
                    return UnitUtils.ConvertFromInternalUnits(param.AsDouble(), UnitTypeId.Centimeters);
                }
            }
            return null;
        }

        private static (double? width, double? depth, double? diameter) FindColumnDimensions(FamilyInstance column)
        {
            double? width = null, depth = null, diameter = null;

            // First, try to get the instance parameters
            foreach (Parameter param in column.Parameters)
            {
                string paramName = param.Definition.Name;

                if (param.StorageType == StorageType.Double)
                {
                    double value = UnitUtils.ConvertFromInternalUnits(param.AsDouble(), UnitTypeId.Centimeters);

                    if (paramName.Equals("Width", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Breite", StringComparison.OrdinalIgnoreCase) || paramName.Equals("B"))
                    {
                        width = value;
                    }
                    else if (paramName.Equals("Depth", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Tiefe", StringComparison.OrdinalIgnoreCase) || paramName.Equals("H"))
                    {
                        depth = value;
                    }
                    else if (paramName.Equals("Diameter", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Durchmesser", StringComparison.OrdinalIgnoreCase))
                    {
                        diameter = value;
                    }
                }
            }

            // Check if the values are still null, meaning they might be in Type Parameters
            if (width == null || depth == null || diameter == null)
            {
                ElementType columnType = (ElementType)column.Document.GetElement(column.GetTypeId());

                foreach (Parameter param in columnType.Parameters)
                {
                    string paramName = param.Definition.Name;

                    if (param.StorageType == StorageType.Double)
                    {
                        double value = UnitUtils.ConvertFromInternalUnits(param.AsDouble(), UnitTypeId.Centimeters);

                        if (paramName.Equals("Width", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Breite", StringComparison.OrdinalIgnoreCase) || paramName.Equals("B"))
                        {
                            width = value;
                        }
                        else if (paramName.Equals("Depth", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Tiefe", StringComparison.OrdinalIgnoreCase) || paramName.Equals("H"))
                        {
                            depth = value;
                        }
                        else if (paramName.Equals("Diameter", StringComparison.OrdinalIgnoreCase) || paramName.Equals("Durchmesser", StringComparison.OrdinalIgnoreCase))
                        {
                            diameter = value;
                        }
                        else if (paramName.Equals("Height", StringComparison.OrdinalIgnoreCase))
                        {
                            // For rectangular columns, "Height" might be used instead of "Depth" or "Width"
                            if (depth == null)
                            {
                                depth = value;
                            }
                            else if (width == null)
                            {
                                width = value;
                            }
                        }
                        else if (paramName.Equals("Radius", StringComparison.OrdinalIgnoreCase))
                        {
                            // Radius might be used for round/cicular columns
                            diameter = value * 2; // Convert radius to diameter
                        }
                    }
                }
            }

            return (width, depth, diameter);
        }





        private static bool UpdateWallThickness(Document doc, Wall wall, double newThicknessCm)
        {
            double newThicknessFeet = UnitUtils.ConvertToInternalUnits(newThicknessCm, UnitTypeId.Centimeters);
            WallType wallType = wall.WallType;

            CompoundStructure structure = wallType.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                    wallType.SetCompoundStructure(structure);
                    return true;
                }
            }
            return false;
        }

        private static bool UpdateFloorThickness(Document doc, Floor floor, double newThicknessCm)
        {
            double newThicknessFeet = UnitUtils.ConvertToInternalUnits(newThicknessCm, UnitTypeId.Centimeters);
            FloorType floorType = floor.Document.GetElement(floor.GetTypeId()) as FloorType;

            CompoundStructure structure = floorType.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                    floorType.SetCompoundStructure(structure);
                    return true;
                }
            }
            return false;
        }

        private static bool UpdateRoofThickness(Document doc, RoofBase roof, double newThicknessCm)
        {
            double newThicknessFeet = UnitUtils.ConvertToInternalUnits(newThicknessCm, UnitTypeId.Centimeters);
            RoofType roofType = roof.Document.GetElement(roof.GetTypeId()) as RoofType;

            CompoundStructure structure = roofType.GetCompoundStructure();
            if (structure != null)
            {
                int coreLayerIndex = structure.GetFirstCoreLayerIndex();
                if (coreLayerIndex >= 0)
                {
                    structure.SetLayerWidth(coreLayerIndex, newThicknessFeet);
                    roofType.SetCompoundStructure(structure);
                    return true;
                }
            }
            return false;
        }

        private static bool UpdateColumnDimensions(Document doc, FamilyInstance column, AllElementsDimensionInputDialog dialog)
        {
            bool updated = false;
            if (dialog.ColumnWidthValue.HasValue)
            {
                updated |= SetParameter(column, dialog.ColumnWidthValue.Value, "Breite", "B", "Width");
            }
            if (dialog.ColumnDepthValue.HasValue)
            {
                updated |= SetParameter(column, dialog.ColumnDepthValue.Value, "Tiefe", "H", "Depth");
            }
            if (dialog.ColumnDiameterValue.HasValue)
            {
                updated |= SetParameter(column, dialog.ColumnDiameterValue.Value, "Durchmesser", "Diameter");
            }
            return updated;
        }

        private static bool SetParameter(FamilyInstance instance, double valueCm, params string[] paramNames)
        {
            foreach (var paramName in paramNames)
            {
                Parameter param = instance.LookupParameter(paramName);
                if (param == null)
                {
                    // Fallback to type parameter
                    param = instance.Document.GetElement(instance.GetTypeId())?.LookupParameter(paramName);
                }

                if (param != null && param.StorageType == StorageType.Double)
                {
                    double valueFeet = UnitUtils.ConvertToInternalUnits(valueCm, UnitTypeId.Centimeters);
                    param.Set(valueFeet);
                    return true;
                }
            }
            return false;
        }

        private static bool IsColumn(FamilyInstance instance)
        {
            BuiltInCategory bic = (BuiltInCategory)instance.Category.Id.IntegerValue;
            return bic == BuiltInCategory.OST_Columns || bic == BuiltInCategory.OST_StructuralColumns;
        }

        private static bool IsFoundationSlab(Floor floor)
        {
            return floor.FloorType != null && floor.FloorType.Name.ToLower().Contains("foundation");
        }
    }
}


//The above code has been tested and works with quoted items, anything else is out of scope.