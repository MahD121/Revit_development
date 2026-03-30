using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;

namespace ReBIM121
{
    [Transaction(TransactionMode.Manual)]
    public class ExportToSTL : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIApplication uiApp = commandData.Application;
            UIDocument    uiDoc = uiApp.ActiveUIDocument;
            Document      doc   = uiDoc.Document;

            // ── Show options dialog ──────────────────────────────────────────
            ExportOptionsControl optionsControl = new ExportOptionsControl();
            Window window = new Window
            {
                Title                 = "Re-BIM 121 · STL Export",
                Content               = optionsControl,
                SizeToContent         = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode            = ResizeMode.NoResize
            };

            if (window.ShowDialog() != true)
                return Result.Cancelled;

            string format     = optionsControl.ExportFormat;
            string resolution = optionsControl.Resolution;
            string units      = optionsControl.Units;
            int    printScale = optionsControl.PrintScale;

            // ── Save-file dialog ─────────────────────────────────────────────
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter           = "STL files (*.stl)|*.stl",
                FileName         = $"{doc.Title}_1-{printScale}"
            };
            if (saveDialog.ShowDialog() != true)
                return Result.Cancelled;

            string outputPath = saveDialog.FileName;

            // ── Export ───────────────────────────────────────────────────────
            try
            {
                ExportSTL(doc, uiDoc, outputPath, format, resolution, units, printScale);
                TaskDialog.Show("Re-BIM 121 · Export Complete",
                    $"Model exported successfully.\n\nFile: {outputPath}\n" +
                    $"Scale: 1:{printScale}  |  Format: {format}  |  Resolution: {resolution}");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        // ── Core export logic ────────────────────────────────────────────────

        private void ExportSTL(Document doc, UIDocument uiDoc, string exportPath,
                               string format, string resolution, string units, int printScale)
        {
            // Revit internal unit → target unit conversion factor
            double unitFactor;
            switch (units)
            {
                case "Millimeters":           unitFactor = 304.8;   break;  // 1 ft = 304.8 mm
                case "Meters and centimeters": unitFactor = 0.3048; break;  // 1 ft = 0.3048 m
                case "Inches":                unitFactor = 12.0;    break;  // 1 ft = 12 in
                default:                      unitFactor = 304.8;   break;
            }

            // Combined scale factor: unit conversion ÷ print scale denominator
            double scaleFactor = unitFactor / printScale;

            // ── Collect elements ─────────────────────────────────────────────
            ICollection<ElementId> selectedIds = uiDoc.Selection.GetElementIds();
            FilteredElementCollector collector;

            if (selectedIds.Count > 0)
            {
                collector = new FilteredElementCollector(doc, selectedIds)
                                .WhereElementIsNotElementType();
            }
            else
            {
                collector = new FilteredElementCollector(doc, uiDoc.ActiveView.Id)
                                .WhereElementIsNotElementType()
                                .WhereElementIsViewIndependent();
            }

            // ── Tessellate options ───────────────────────────────────────────
            Options geomOptions = new Options
            {
                DetailLevel = resolution == "Fine"   ? ViewDetailLevel.Fine
                            : resolution == "Coarse" ? ViewDetailLevel.Coarse
                                                     : ViewDetailLevel.Medium
            };

            // ── Gather all triangles ─────────────────────────────────────────
            var triangles = new List<(XYZ normal, XYZ v0, XYZ v1, XYZ v2)>();

            foreach (Element element in collector)
            {
                if (!(element is FamilyInstance || element is Wall ||
                      element is Floor || element is RoofBase || element is HostObject))
                    continue;

                GeometryElement geomElement = element.get_Geometry(geomOptions);
                if (geomElement == null) continue;

                CollectTriangles(geomElement, triangles);
            }

            // ── Write STL ────────────────────────────────────────────────────
            if (format == "Binary")
                WriteBinarySTL(exportPath, triangles, scaleFactor);
            else
                WriteAsciiSTL(exportPath, triangles, scaleFactor);
        }

        // ── Geometry traversal ───────────────────────────────────────────────

        private void CollectTriangles(GeometryElement geomElement,
            List<(XYZ normal, XYZ v0, XYZ v1, XYZ v2)> triangles)
        {
            foreach (GeometryObject geomObj in geomElement)
            {
                if (geomObj is Solid solid)
                {
                    TessellateSolid(solid, triangles);
                }
                else if (geomObj is GeometryInstance geomInstance)
                {
                    CollectTriangles(geomInstance.GetInstanceGeometry(), triangles);
                }
            }
        }

        private void TessellateSolid(Solid solid,
            List<(XYZ normal, XYZ v0, XYZ v1, XYZ v2)> triangles)
        {
            foreach (Face face in solid.Faces)
            {
                Mesh mesh = face.Triangulate();
                for (int i = 0; i < mesh.NumTriangles; i++)
                {
                    MeshTriangle tri = mesh.get_Triangle(i);
                    XYZ v0 = tri.get_Vertex(0);
                    XYZ v1 = tri.get_Vertex(1);
                    XYZ v2 = tri.get_Vertex(2);
                    XYZ normal = (v1 - v0).CrossProduct(v2 - v0).Normalize();
                    triangles.Add((normal, v0, v1, v2));
                }
            }
        }

        // ── Binary STL writer ────────────────────────────────────────────────

        private void WriteBinarySTL(string path,
            List<(XYZ normal, XYZ v0, XYZ v1, XYZ v2)> triangles,
            double scaleFactor)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                // 80-byte header (ASCII, zero-padded)
                string headerText = "Re-BIM 121 | Printables — STL export by Mohammad Mahdi Jafari";
                byte[] header = new byte[80];
                byte[] headerBytes = Encoding.ASCII.GetBytes(headerText);
                Array.Copy(headerBytes, header, Math.Min(headerBytes.Length, 80));
                writer.Write(header);

                // Triangle count (uint32)
                writer.Write((uint)triangles.Count);

                // Per-triangle: normal (3×float), v0 (3×float), v1 (3×float), v2 (3×float), attr (uint16=0)
                foreach (var (normal, v0, v1, v2) in triangles)
                {
                    writer.Write((float)normal.X);
                    writer.Write((float)normal.Y);
                    writer.Write((float)normal.Z);

                    WriteVertex(writer, v0, scaleFactor);
                    WriteVertex(writer, v1, scaleFactor);
                    WriteVertex(writer, v2, scaleFactor);

                    writer.Write((ushort)0);  // attribute byte count
                }
            }
        }

        private static void WriteVertex(BinaryWriter writer, XYZ v, double scale)
        {
            writer.Write((float)(v.X * scale));
            writer.Write((float)(v.Y * scale));
            writer.Write((float)(v.Z * scale));
        }

        // ── ASCII STL writer ─────────────────────────────────────────────────

        private void WriteAsciiSTL(string path,
            List<(XYZ normal, XYZ v0, XYZ v1, XYZ v2)> triangles,
            double scaleFactor)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.ASCII))
            {
                writer.WriteLine("solid ReBIM121_Printables");

                foreach (var (normal, v0, v1, v2) in triangles)
                {
                    writer.WriteLine($"facet normal {normal.X:G6} {normal.Y:G6} {normal.Z:G6}");
                    writer.WriteLine("  outer loop");
                    WriteAsciiVertex(writer, v0, scaleFactor);
                    WriteAsciiVertex(writer, v1, scaleFactor);
                    WriteAsciiVertex(writer, v2, scaleFactor);
                    writer.WriteLine("  endloop");
                    writer.WriteLine("endfacet");
                }

                writer.WriteLine("endsolid ReBIM121_Printables");
            }
        }

        private static void WriteAsciiVertex(StreamWriter writer, XYZ v, double scale)
        {
            writer.WriteLine($"    vertex {v.X * scale:G6} {v.Y * scale:G6} {v.Z * scale:G6}");
        }
    }
}
